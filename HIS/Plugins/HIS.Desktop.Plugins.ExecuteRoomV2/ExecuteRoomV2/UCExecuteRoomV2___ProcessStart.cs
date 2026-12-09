/* IVT
 * @Project : hisnguonmo
 * Copyright (C) 2017 INVENTEC
 *
 * This program is free software: you can redistribute it and/or modify
 * it under the terms of the GNU General Public License as published by
 * the Free Software Foundation, either version 3 of the License, or
 * (at your option) any later version.
 *
 * This program is distributed in the hope that it will be useful,
 * but WITHOUT ANY WARRANTY; without even the implied warranty of
 * MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.See the
 * GNU General Public License for more details.
 *
 * You should have received a copy of the GNU General Public License
 * along with this program. If not, see <http://www.gnu.org/licenses/>.
 */
using EMR.Filter;
using HIS.Desktop.ApiConsumer;
using HIS.Desktop.Controls.Session;
using HIS.Desktop.LocalStorage.BackendData;
using HIS.Desktop.LocalStorage.LocalData;
using HIS.Desktop.Plugins.ExecuteRoomV2.ADO;
using HIS.Desktop.Plugins.ExecuteRoomV2.Resources;
using Inventec.Common.Adapter;
using Inventec.Core;
using Inventec.Desktop.Common.LanguageManager;
using Inventec.Desktop.Common.Message;
using MOS.EFMODEL.DataModels;
using MOS.Filter;
using MOS.SDO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Windows.Forms;

namespace HIS.Desktop.Plugins.ExecuteRoomV2.ExecuteRoomV2
{
    /// <summary>
    /// Start of a service request (api/HisServiceReq/Start) with the selected secretary.
    /// Copied from HIS.Desktop.Plugins.ExecuteRoom\UCExecuteRoom___Process.cs (StartEvent).
    /// </summary>
    public partial class UCExecuteRoomV2
    {
        private const string EMR_DOCUMENT_COUNT_BY_HIS_CODE = "api/EmrDocument/CountByHisCode";
        private const string HIS_SERVICE_REQ_REQUEST_ORDER = "api/HisServiceReq/RequestOrder";
        private const string HIS_CARD_GET = "api/HisCard/Get";
        private const string HIS_TRANSACTION_EPAYMENT_DEPOSIT = "api/HisTransaction/EpaymentDeposit";
        private const string MESSAGE_CODE__LACK_OF_FEE = "HisServiceReq_KhongChoPhepBatDauKhiThieuVienPhi";

        /// <summary>
        /// Start the service request. isStart is true when the request is now being processed.
        /// </summary>
        private void StartEvent(ref bool isStart, L_HIS_SERVICE_REQ serviceReqInput)
        {
            try
            {
                if (!CheckSignWarningBeforeStart(serviceReqInput)) return;

                WaitingManager.Show();
                CommonParam param = new CommonParam();
                HisServiceReqStartSecretarySDO startSdo = new HisServiceReqStartSecretarySDO();
                startSdo.ID = serviceReqInput.ID;
                startSdo.SECRETARY_LOGINNAME = GetSecretaryLoginName();
                startSdo.SECRETARY_USERNAME = GetSecretaryUserName();
                L_HIS_SERVICE_REQ serviceReqResult = new BackendAdapter(param)
                    .Post<L_HIS_SERVICE_REQ>(HIS.Desktop.ApiConsumer.HisRequestUriStore.HIS_SERVICE_REQ_START, ApiConsumers.MosConsumer, startSdo, param);
                WaitingManager.Hide();
                Inventec.Common.Logging.LogSystem.Debug(Inventec.Common.Logging.LogUtil.TraceData(Inventec.Common.Logging.LogUtil.GetMemberName(() => param), param));

                SendToExtWhenStart(serviceReqInput);

                if (serviceReqResult == null)
                {
                    bool isShowMessErr = true;
                    if (param.MessageCodes != null && param.MessageCodes.Contains(MESSAGE_CODE__LACK_OF_FEE))
                    {
                        serviceReqResult = PayByCardThenStart(serviceReqInput, startSdo, ref param, ref isShowMessErr);
                    }
                    if (isShowMessErr)
                    {
                        MessageManager.Show(this.ParentForm, param, false);
                        SessionManager.ProcessTokenLost(param);
                        Inventec.Common.Logging.LogSystem.Warn("StartEvent fail, SERVICE_REQ_ID = " + serviceReqInput.ID);
                        return;
                    }
                }

                if (serviceReqResult != null)
                {
                    Inventec.Common.Mapper.DataObjectMapper.Map<L_HIS_SERVICE_REQ>(serviceReqInput, serviceReqResult);
                    isStart = true;
                }
            }
            catch (Exception ex)
            {
                WaitingManager.Hide();
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        /// <summary>
        /// Configuration SignWarningOption (requests other than examination, EMR connected):
        /// "1" blocks a request without a signed document, "2" asks to continue.
        /// </summary>
        private bool CheckSignWarningBeforeStart(L_HIS_SERVICE_REQ serviceReqInput)
        {
            try
            {
                string option = HisConfigCFG.SignWarningOption;
                if (serviceReqInput.SERVICE_REQ_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_TYPE.ID__KH
                    || (option != OPTION__ONE && option != OPTION__TWO)
                    || !HisConfigCFG.IsHasConnectionEmr)
                {
                    return true;
                }

                EmrDocumentCountByHisCodeFilter documentCountFilter = new EmrDocumentCountByHisCodeFilter();
                documentCountFilter.TreatmentCodeExact = serviceReqInput.TDL_TREATMENT_CODE;
                documentCountFilter.HisCode = HIS_CODE__SERVICE_REQ_CODE_PREFIX + serviceReqInput.SERVICE_REQ_CODE;
                documentCountFilter.HasSigner = true;
                documentCountFilter.NotReject = true;
                long? count = new BackendAdapter(new CommonParam()).Get<long?>(EMR_DOCUMENT_COUNT_BY_HIS_CODE, ApiConsumers.EmrConsumer, documentCountFilter, null);
                if (count != null && count > 0) return true;

                if (option == OPTION__ONE)
                {
                    MessageBox.Show(ResourceMessage.YLenhChuaCoVanBan, GetProcessMessageCaption());
                    return false;
                }
                return MessageBox.Show(ResourceMessage.YLenhChuaCoVanBanQues, GetProcessMessageCaption(), MessageBoxButtons.YesNo) != DialogResult.No;
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                return false;
            }
        }

        /// <summary>
        /// Paraclinical/surgery requests of a room listed in SendToExtWhenStartOption:
        /// send the order to the external system in a background thread.
        /// </summary>
        private void SendToExtWhenStart(L_HIS_SERVICE_REQ serviceReqInput)
        {
            try
            {
                long[] excludedTypeIds = new long[]
                {
                    IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_TYPE.ID__KH,
                    IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_TYPE.ID__DONDT,
                    IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_TYPE.ID__DONM,
                    IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_TYPE.ID__DONTT,
                    IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_TYPE.ID__G,
                    IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_TYPE.ID__AN
                };
                string sendToExt = HisConfigCFG.SendToExtWhenStart;
                if (excludedTypeIds.Contains(serviceReqInput.SERVICE_REQ_TYPE_ID) || String.IsNullOrEmpty(sendToExt)) return;

                long roomId = GetRoomId();
                V_HIS_ROOM currentRoom = BackendDataWorker.Get<V_HIS_ROOM>().FirstOrDefault(o => o.ID == roomId);
                if (currentRoom == null
                    || !sendToExt.Split('|').Any(o => o.Equals(currentRoom.ROOM_CODE, StringComparison.OrdinalIgnoreCase)))
                {
                    return;
                }

                long serviceReqId = serviceReqInput.ID;
                Thread thread = new Thread(() => SendServiceReq(serviceReqId));
                thread.IsBackground = true;
                thread.Start();
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }

        /// <summary>Background thread: no UI access here.</summary>
        private void SendServiceReq(long serviceReqId)
        {
            try
            {
                CommonParam param = new CommonParam();
                bool success = new BackendAdapter(param).Post<bool>(HIS_SERVICE_REQ_REQUEST_ORDER, ApiConsumers.MosConsumer, serviceReqId, param);
                if (!success)
                {
                    Inventec.Common.Logging.LogSystem.Debug("RequestOrder fail, SERVICE_REQ_ID = " + serviceReqId
                        + Inventec.Common.Logging.LogUtil.TraceData(Inventec.Common.Logging.LogUtil.GetMemberName(() => param), param));
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }

        /// <summary>
        /// The start was refused for lack of fee. When the room collects by card (MOS.EPAYMENT.IS_USING_EXECUTE_ROOM_PAYMENT,
        /// deposit book and default cashier room set) and the patient has an active card: offer to pay,
        /// print the deposit receipt and start again. Returns the started request, null otherwise.
        /// isShowMessErr is false when the user was asked (the refusal message was already shown in the question).
        /// </summary>
        private L_HIS_SERVICE_REQ PayByCardThenStart(L_HIS_SERVICE_REQ serviceReqInput, HisServiceReqStartSecretarySDO startSdo, ref CommonParam param, ref bool isShowMessErr)
        {
            L_HIS_SERVICE_REQ result = null;
            try
            {
                if (!HisConfigCFG.IsUsingExecuteRoomPayment) return result;

                long roomId = GetRoomId();
                V_HIS_ROOM currentRoom = BackendDataWorker.Get<V_HIS_ROOM>().FirstOrDefault(o => o.ID == roomId);
                if (currentRoom == null || currentRoom.DEPOSIT_ACCOUNT_BOOK_ID == null || currentRoom.DEFAULT_CASHIER_ROOM_ID == null) return result;

                HisCardFilter filter = new HisCardFilter();
                filter.IS_ACTIVE = IMSys.DbConfig.HIS_RS.COMMON.IS_ACTIVE__TRUE;
                filter.PATIENT_ID = serviceReqInput.TDL_PATIENT_ID;
                List<HIS_CARD> cards = new BackendAdapter(new CommonParam()).Get<List<HIS_CARD>>(HIS_CARD_GET, ApiConsumers.MosConsumer, filter, new CommonParam());
                if (cards == null || cards.Count == 0) return result;

                isShowMessErr = false;
                if (DevExpress.XtraEditors.XtraMessageBox.Show(
                    String.Format(ResourceMessage.BanCoMuonDongTienKhong, param.GetMessage()),
                    GetProcessMessageCaption(),
                    MessageBoxButtons.YesNo) != DialogResult.Yes)
                {
                    return result;
                }

                WaitingManager.Show();
                EpaymentDepositSD sd = new EpaymentDepositSD();
                sd.RequestRoomId = roomId;
                sd.ServiceReqIds = new List<long>() { serviceReqInput.ID };
                sd.CardServiceCode = null;
                sd.IncludeAttachment = serviceReqInput.SERVICE_REQ_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_TYPE.ID__KH;
                CommonParam paramEpay = new CommonParam();
                this.epaymentDepositResultSDO = new BackendAdapter(paramEpay).Post<EpaymentDepositResultSDO>(HIS_TRANSACTION_EPAYMENT_DEPOSIT, ApiConsumers.MosConsumer, sd, paramEpay);
                WaitingManager.Hide();

                if (this.epaymentDepositResultSDO == null)
                {
                    MessageManager.Show(this.ParentForm, paramEpay, false);
                    SessionManager.ProcessTokenLost(paramEpay);
                    return result;
                }

                this.epaymentTreatmentId = serviceReqInput.TREATMENT_ID;
                Inventec.Common.RichEditor.RichEditorStore richEditorMain = new Inventec.Common.RichEditor.RichEditorStore(
                    ApiConsumers.SarConsumer,
                    HIS.Desktop.LocalStorage.ConfigSystem.ConfigSystems.URI_API_SAR,
                    LanguageManager.GetLanguage(),
                    GlobalVariables.TemnplatePathFolder);
                richEditorMain.RunPrintTemplate(PRINT_TYPE_CODE__MPS000102, ProcessPrintMps000102);

                param = new CommonParam();
                result = new BackendAdapter(param)
                    .Post<L_HIS_SERVICE_REQ>(HIS.Desktop.ApiConsumer.HisRequestUriStore.HIS_SERVICE_REQ_START, ApiConsumers.MosConsumer, startSdo, param);
                if (result == null)
                {
                    // The second start failed too: show its message
                    isShowMessErr = true;
                }
            }
            catch (Exception ex)
            {
                WaitingManager.Hide();
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
            return result;
        }
    }
}
