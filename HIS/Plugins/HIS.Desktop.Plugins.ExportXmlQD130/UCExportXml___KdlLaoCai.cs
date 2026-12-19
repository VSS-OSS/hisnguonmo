/* IVT
 * @Project : hisnguonmo
 * Copyright (C) 2026 INVENTEC
 *
 * This program is free software: you can redistribute it and/or modify
 * it under the terms of the GNU General Public License as published by
 * the Free Software Foundation, either version 3 of the License, or
 * (at your option) any later version.
 */
using DevExpress.XtraEditors;
using His.Bhyt.ExportXml.XML130;
using HIS.Desktop.ApiConsumer;
using HIS.Desktop.LocalStorage.BackendData;
using HIS.Desktop.LocalStorage.LocalData;
using HIS.Desktop.Plugins.ExportXmlQD130.ADO;
using HIS.Desktop.Plugins.ExportXmlQD130.Base;
using HIS.Desktop.Utility;
using Inventec.Common.Logging;
using Inventec.Core;
using Inventec.Desktop.Common.Message;
using MOS.EFMODEL.DataModels;
using MOS.Filter;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HIS.Desktop.Plugins.ExportXmlQD130
{
    /// <summary>
    /// Viec 62218/62313 - Gui du lieu kham benh, chua benh len Kho du lieu dung chung tinh Lao Cai.
    /// Ban dau chi XML8 (22 truong); viec TN-217 mo rong du 16 data-type muc I.1 (Check-in, XML1-XML15).
    ///
    /// NUT RIENG, luong RIENG (chot 26/11/2026): khong di qua menu "Gui" / ProcessSyncTreatment,
    /// khong dung bo du lieu theo lo cua man hinh -> khong anh huong gui cong BHYT, CSDL 4750,
    /// Gui tu dong. Tu nap 3 nhom du lieu XML8 can (ho so, dien doi tuong, tre so sinh).
    /// Chi tao nut khi da khai khoa HIS.KDL_LAOCAI.CONNECTION_INFO (vien khac khong thay doi gi).
    /// </summary>
    public partial class UCExportXml : HIS.Desktop.Utility.UserControlBase
    {
        private SimpleButton btnSendKdlLaoCai;
        private bool isSendingKdlLaoCai = false;

        /// <summary>Goi trong Load cua man hinh. Chua khai khoa -> khong tao control nao.</summary>
        internal void InitKdlLaoCai()
        {
            try
            {
                if (string.IsNullOrWhiteSpace(HisConfigCFG.KDL_LAOCAI__CONNECTION_INFO))
                {
                    return;
                }

                this.btnSendKdlLaoCai = new SimpleButton();
                this.btnSendKdlLaoCai.Name = "btnSendKdlLaoCai";
                this.btnSendKdlLaoCai.Text = "Gửi Kho DL Lào Cai";
                this.btnSendKdlLaoCai.ToolTip = "Gửi dữ liệu khám bệnh, chữa bệnh (Check-in, XML1–XML15, KSK, đơn thuốc, sổ sức khỏe, danh mục và giá) của các hồ sơ đang chọn lên Kho dữ liệu dùng chung tỉnh Lào Cai";
                this.btnSendKdlLaoCai.Click += btnSendKdlLaoCai_Click;

                this.layoutControl1.SuspendLayout();
                try
                {
                    //Chen vao cuoi hang nut (ben phai nut Gui) - cung cach nut MdInsight, khong them hang moi
                    DevExpress.XtraLayout.LayoutControlItem lci =
                        this.layoutControl1.AddItem(
                            string.Empty, this.btnSendKdlLaoCai, this.layoutControlItem26,
                            DevExpress.XtraLayout.Utils.InsertType.Right);
                    SetFixedSize(lci, 115);
                }
                finally
                {
                    this.layoutControl1.ResumeLayout(true);
                }
                LogSystem.Info("KdlLaoCai - Da tao nut Gui Kho DL Lao Cai tai man Xuat XML 130.");
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
        }

        private async void btnSendKdlLaoCai_Click(object sender, EventArgs e)
        {
            if (this.isSendingKdlLaoCai) return;
            try
            {
                KdlLaoCaiConfig config = new KdlLaoCaiConfig(HisConfigCFG.KDL_LAOCAI__CONNECTION_INFO);
                if (!config.IsValid)
                {
                    XtraMessageBox.Show("Cấu hình " + HisConfigCFG.HIS_KDL_LAOCAI__CONNECTION_INFO + " không hợp lệ: " + config.Error + "." + Environment.NewLine
                        + "Định dạng: ClientID;ClientSecret|MaCoSo;IdNguonDuLieu;ApiKey|MaCoSo;IdNguonDuLieu;ApiKey...",
                        Resources.ResourceMessageLang.ThongBao);
                    return;
                }

                List<V_HIS_TREATMENT_1> selected = this.listSelection != null ? this.listSelection.ToList() : new List<V_HIS_TREATMENT_1>();
                if (selected.Count == 0)
                {
                    XtraMessageBox.Show(Resources.ResourceMessageLang.BanChuaChonHoSoDeDongBo, Resources.ResourceMessageLang.ThongBao);
                    return;
                }

                string confirm = string.Format("Gửi dữ liệu (Check-in, XML1–XML15, KSK, đơn thuốc, sổ sức khỏe, danh mục và giá) của {0} hồ sơ đã chọn lên Kho dữ liệu dùng chung tỉnh Lào Cai?", selected.Count)
                    + Environment.NewLine + "(Cơ sở đã khai báo: " + string.Join(", ", config.Facilities.Keys) + ")";
                if (XtraMessageBox.Show(confirm, Resources.ResourceMessageLang.ThongBao, MessageBoxButtons.YesNo) != DialogResult.Yes)
                {
                    return;
                }

                this.isSendingKdlLaoCai = true;
                this.btnSendKdlLaoCai.Enabled = false;
                List<KdlLaoCaiResultADO> results = null;
                try
                {
                    WaitingManager.Show();
                    results = await SendKdlLaoCaiAsync(config, selected);
                }
                finally
                {
                    WaitingManager.Hide();
                    this.isSendingKdlLaoCai = false;
                    this.btnSendKdlLaoCai.Enabled = true;
                }

                if (results != null)
                {
                    using (frmKdlLaoCaiResult frm = new frmKdlLaoCaiResult(results))
                    {
                        frm.ShowDialog(this.ParentForm);
                    }
                }
            }
            catch (Exception ex)
            {
                WaitingManager.Hide();
                this.isSendingKdlLaoCai = false;
                if (this.btnSendKdlLaoCai != null) this.btnSendKdlLaoCai.Enabled = true;
                LogSystem.Error(ex);
            }
        }

        /// <summary>
        /// Nap du lieu, dung du lieu tung bang va gui tuan tu tung ho so. Chay ngoai luong giao dien.
        /// Moi ho so gui toi da 16 data-type muc I.1 (Check-in, XML1-XML15); moi data-type 1 dong ket qua.
        /// </summary>
        private Task<List<KdlLaoCaiResultADO>> SendKdlLaoCaiAsync(KdlLaoCaiConfig config, List<V_HIS_TREATMENT_1> selected)
        {
            bool is3176 = ReadXml3176CheckedSafe();
            return Task.Run(async () =>
            {
                List<KdlLaoCaiResultADO> results = new List<KdlLaoCaiResultADO>();
                KdlLaoCaiWorker worker = new KdlLaoCaiWorker(config);

                //Thu vien dung tep XML 130 doc cau hinh tu truong NewConfig cua man hinh (BuildInputAdoForXml)
                this.NewConfig = GetNewConfig();
                string[] qd130 = ReadQd130ConnectionParts();

                List<V_HIS_TREATMENT_1> distinct = selected.GroupBy(o => o.ID).Select(g => g.First()).ToList();
                for (int skip = 0; skip < distinct.Count; skip += GlobalVariables.MAX_REQUEST_LENGTH_PARAM)
                {
                    List<V_HIS_TREATMENT_1> limit = distinct.Skip(skip).Take(GlobalVariables.MAX_REQUEST_LENGTH_PARAM).ToList();

                    //Nap du lieu lo vao ban giu RIENG (khong dung bo truong du lieu cua man hinh) - cung ham
                    //luong Gui tu dong / xuat XML 48h dung, de tep sinh ra giong het tep gui cong BHYT.
                    List<V_HIS_TREATMENT_12> loaded;
                    XmlBuildContextADO ctx = LoadXmlBatchDataIsolated(limit, null, qd130[1], qd130[2], qd130[0], qd130[4], qd130[5], out loaded);
                    Dictionary<long, V_HIS_TREATMENT_12> dicTreatment = (loaded ?? new List<V_HIS_TREATMENT_12>())
                        .GroupBy(o => o.ID).ToDictionary(g => g.Key, g => g.First());
                    Dictionary<long, V_HIS_TREATMENT_3> dicTreatment3 = LoadKdlTreatment3(limit.Select(o => o.ID).ToList());

                    foreach (V_HIS_TREATMENT_1 sel in limit)
                    {
                        try
                        {
                            V_HIS_TREATMENT_12 treatment;
                            if (ctx == null || !dicTreatment.TryGetValue(sel.ID, out treatment) || treatment == null)
                            {
                                results.Add(KdlRow(sel, null, KdlLaoCaiResultADO.STATUS__FAILED, "Không tải được thông tin hồ sơ điều trị"));
                                continue;
                            }
                            if (!treatment.OUT_TIME.HasValue)
                            {
                                results.Add(KdlRow(sel, null, KdlLaoCaiResultADO.STATUS__SKIPPED, "Hồ sơ chưa ra viện (chưa có ngày ra viện)"));
                                continue;
                            }
                            if (string.IsNullOrWhiteSpace(treatment.HEIN_MEDI_ORG_CODE))
                            {
                                results.Add(KdlRow(sel, null, KdlLaoCaiResultADO.STATUS__FAILED, "Hồ sơ chưa có mã cơ sở khám chữa bệnh"));
                                continue;
                            }
                            KdlLaoCaiFacility facility = config.GetFacility(treatment.HEIN_MEDI_ORG_CODE);
                            if (facility == null)
                            {
                                results.Add(KdlRow(sel, null, KdlLaoCaiResultADO.STATUS__FAILED, "Chưa khai báo kết nối Kho cho cơ sở " + treatment.HEIN_MEDI_ORG_CODE.Trim()));
                                continue;
                            }

                            V_HIS_TREATMENT_3 treatment3;
                            dicTreatment3.TryGetValue(sel.ID, out treatment3);
                            await SendKdlTreatmentAsync(worker, facility, ctx, treatment, treatment3, sel, is3176, results);
                        }
                        catch (Exception ex)
                        {
                            LogSystem.Error(ex);
                            results.Add(KdlRow(sel, null, KdlLaoCaiResultADO.STATUS__FAILED, ex.Message));
                        }
                    }
                }

                LogSystem.Info(string.Format("KdlLaoCai - Ket thuc gui. Ho so: {0}; dong ket qua: {1}; thanh cong: {2}; loi: {3}; bo qua: {4}",
                    distinct.Count, results.Count,
                    results.Count(o => o.Status == KdlLaoCaiResultADO.STATUS__SUCCESS),
                    results.Count(o => o.Status == KdlLaoCaiResultADO.STATUS__FAILED),
                    results.Count(o => o.Status == KdlLaoCaiResultADO.STATUS__SKIPPED)));
                return results;
            });
        }

        /// <summary>
        /// Gui cac data-type muc I.1 cua 1 ho so:
        /// - XML8: luong cu (RunXml8Ado), khong doi;
        /// - XML1-7, XML9-15: tep XML 130 cua thu vien (RunPreliminary - dieu kien nhu ho so da ra vien,
        ///   khong bat buoc khoa vien phi), XML12 qua RunXml12 khi ho so co giam dinh y khoa;
        /// - Check-in: thu vien His.Bhyt.ExportXml (RunQd130CheckInPlus).
        /// Bang nao thu vien khong sinh (ho so khong co du lieu) thi khong gui, khong ghi dong ket qua.
        /// </summary>
        private async Task SendKdlTreatmentAsync(KdlLaoCaiWorker worker, KdlLaoCaiFacility facility, XmlBuildContextADO ctx,
            V_HIS_TREATMENT_12 treatment, V_HIS_TREATMENT_3 treatment3, V_HIS_TREATMENT_1 sel, bool is3176, List<KdlLaoCaiResultADO> results)
        {
            List<V_HIS_PATIENT_TYPE_ALTER> ptas = (ctx.DicPatientTypeAlter != null && ctx.DicPatientTypeAlter.ContainsKey(treatment.ID))
                ? ctx.DicPatientTypeAlter[treatment.ID] : new List<V_HIS_PATIENT_TYPE_ALTER>();
            List<V_HIS_BABY> babies = (ctx.DicBaby != null && ctx.DicBaby.ContainsKey(treatment.ID))
                ? ctx.DicBaby[treatment.ID] : new List<V_HIS_BABY>();

            Dictionary<string, KdlLaoCaiTable> tables = new Dictionary<string, KdlLaoCaiTable>(StringComparer.Ordinal);
            Dictionary<string, KdlLaoCaiResultADO> notSent = new Dictionary<string, KdlLaoCaiResultADO>(StringComparer.Ordinal);

            //1. Check-in
            try
            {
                string checkInError;
                KdlLaoCaiTable checkIn = BuildKdlCheckIn(treatment, treatment3, ptas, ctx, facility, out checkInError);
                if (checkIn != null) tables[checkIn.DataType] = checkIn;
                else notSent[KdlLaoCaiXmlReader.DATA_TYPE_CHECKIN] = KdlRow(sel, KdlLaoCaiXmlReader.DATA_TYPE_CHECKIN, KdlLaoCaiResultADO.STATUS__SKIPPED,
                    "Không sinh được dữ liệu Check-in" + (string.IsNullOrWhiteSpace(checkInError) ? "" : ": " + checkInError));
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                notSent[KdlLaoCaiXmlReader.DATA_TYPE_CHECKIN] = KdlRow(sel, KdlLaoCaiXmlReader.DATA_TYPE_CHECKIN, KdlLaoCaiResultADO.STATUS__FAILED, ex.Message);
            }

            //2. XML1-7, XML9-15
            try
            {
                bool sendXml12;
                InputADO ado = BuildInputAdoForXml(ctx, treatment, out sendXml12);
                if (ado == null)
                {
                    KdlLaoCaiResultADO noService = KdlRow(sel, "XML1-XML15", KdlLaoCaiResultADO.STATUS__SKIPPED, "Hồ sơ không có dòng dịch vụ nên không sinh được bảng XML1-XML15 (trừ XML8)");
                    noService.NotApplicable = true;
                    notSent["XML1-XML15"] = noService;
                }
                else
                {
                    ado.IS_3176 = is3176;
                    //Kho can du cac bang: khong gioi han theo danh sach loai XML gui cong BHYT
                    ado.serverInfo = new ServerInfo();

                    string error = "";
                    CreateXmlProcessor processor = new CreateXmlProcessor(ado);
                    MemoryStream stream = processor.RunPreliminary(ref error);
                    if (stream == null || stream.Length == 0)
                    {
                        List<string> reasons = null;
                        try { reasons = processor.CheckHoSoPreliminary(); }
                        catch (Exception exCheck) { LogSystem.Warn(exCheck); }
                        string detail = (reasons != null && reasons.Count > 0) ? string.Join("; ", reasons) : error;
                        notSent["XML1-XML15"] = KdlRow(sel, "XML1-XML15", KdlLaoCaiResultADO.STATUS__FAILED,
                            "Không sinh được tệp XML 130" + (string.IsNullOrWhiteSpace(detail) ? "" : ": " + detail));
                    }
                    else
                    {
                        foreach (KdlLaoCaiTable t in KdlLaoCaiXmlReader.ReadGiamDinh(stream.ToArray(), facility.MaCoSo, treatment.TREATMENT_CODE))
                            tables[t.DataType] = t;
                    }

                    if (ado.ListMedicalAssessment != null && ado.ListMedicalAssessment.Count > 0)
                    {
                        string error12 = "";
                        MemoryStream stream12 = new CreateXmlProcessor(ado).RunXml12(ref error12);
                        if (stream12 != null && stream12.Length > 0)
                        {
                            foreach (KdlLaoCaiTable t in KdlLaoCaiXmlReader.ReadGiamDinh(stream12.ToArray(), facility.MaCoSo, treatment.TREATMENT_CODE))
                                tables[t.DataType] = t;
                        }
                        else
                        {
                            notSent["YT_kcb_giamdinhyk"] = KdlRow(sel, "YT_kcb_giamdinhyk", KdlLaoCaiResultADO.STATUS__FAILED,
                                "Không sinh được XML12 (giám định y khoa)" + (string.IsNullOrWhiteSpace(error12) ? "" : ": " + error12));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                notSent["XML1-XML15"] = KdlRow(sel, "XML1-XML15", KdlLaoCaiResultADO.STATUS__FAILED, ex.Message);
            }

            //3. Gui theo thu tu Check-in, XML1..XML15
            foreach (string dataType in KdlLaoCaiXmlReader.SEND_ORDER)
            {
                if (dataType == KdlLaoCaiWorker.DATA_TYPE)
                {
                    results.Add(await SendKdlXml8Async(worker, facility, treatment, ptas, babies, sel, is3176));
                    continue;
                }

                KdlLaoCaiResultADO pending;
                if (notSent.TryGetValue(dataType, out pending))
                {
                    results.Add(pending);
                    continue;
                }
                if (dataType == "YT_kcb_tonghop" && notSent.TryGetValue("XML1-XML15", out pending))
                {
                    results.Add(pending);
                    continue;
                }

                KdlLaoCaiTable table;
                if (!tables.TryGetValue(dataType, out table) || table.Records == null || table.Records.Count == 0) continue;

                KdlLaoCaiPushResult push = await worker.PushRecordsAsync(facility, dataType, table.Records, treatment.MODIFY_TIME, treatment.TREATMENT_CODE);
                KdlLaoCaiResultADO row = KdlRow(sel, dataType, push.Success ? KdlLaoCaiResultADO.STATUS__SUCCESS : KdlLaoCaiResultADO.STATUS__FAILED, push.Message);
                row.IdBanGhi = push.IdBanGhi;
                results.Add(row);
            }

            //4. 28 data-type muc I.2 - VI (KSK, don thuoc, so suc khoe, danh muc, chi phi, dich vu + gia)
            KdlLaoCaiBuildContext buildContext = new KdlLaoCaiBuildContext();
            buildContext.Facility = facility;
            buildContext.Treatment = treatment;
            buildContext.Treatment3 = treatment3;
            buildContext.PatientTypeAlters = ptas;
            buildContext.SereServs = (ctx.DicSereServ != null && ctx.DicSereServ.ContainsKey(treatment.ID)) ? ctx.DicSereServ[treatment.ID] : null;
            buildContext.Branch = BackendDataWorker.Get<HIS_BRANCH>().FirstOrDefault(o => o.ID == treatment.BRANCH_ID);

            List<KeyValuePair<string, Func<KdlLaoCaiBuildContext, List<KdlLaoCaiTable>>>> builders = new List<KeyValuePair<string, Func<KdlLaoCaiBuildContext, List<KdlLaoCaiTable>>>>
            {
                new KeyValuePair<string, Func<KdlLaoCaiBuildContext, List<KdlLaoCaiTable>>>("Khám sức khỏe", KdlLaoCaiKskBuilder.Build),
                new KeyValuePair<string, Func<KdlLaoCaiBuildContext, List<KdlLaoCaiTable>>>("Đơn thuốc", KdlLaoCaiPrescriptionBuilder.Build),
                new KeyValuePair<string, Func<KdlLaoCaiBuildContext, List<KdlLaoCaiTable>>>("Sổ sức khỏe", KdlLaoCaiHealthBookBuilder.Build),
                new KeyValuePair<string, Func<KdlLaoCaiBuildContext, List<KdlLaoCaiTable>>>("Danh mục, chi phí, dịch vụ và giá", KdlLaoCaiCatalogBuilder.Build),
            };
            foreach (KeyValuePair<string, Func<KdlLaoCaiBuildContext, List<KdlLaoCaiTable>>> builder in builders)
            {
                List<KdlLaoCaiTable> groupTables;
                try
                {
                    groupTables = builder.Value(buildContext) ?? new List<KdlLaoCaiTable>();
                }
                catch (Exception ex)
                {
                    LogSystem.Error(ex);
                    results.Add(KdlRow(sel, builder.Key, KdlLaoCaiResultADO.STATUS__FAILED, "Không dựng được dữ liệu nhóm " + builder.Key + ": " + ex.Message));
                    continue;
                }

                foreach (KdlLaoCaiTable table in groupTables)
                {
                    if (table == null || table.Records == null || table.Records.Count == 0) continue;
                    KdlLaoCaiPushResult push = await worker.PushRecordsAsync(facility, table.DataType, table.Records, treatment.MODIFY_TIME, treatment.TREATMENT_CODE);
                    KdlLaoCaiResultADO row = KdlRow(sel, table.DataType, push.Success ? KdlLaoCaiResultADO.STATUS__SUCCESS : KdlLaoCaiResultADO.STATUS__FAILED, push.Message);
                    row.IdBanGhi = push.IdBanGhi;
                    results.Add(row);
                }
            }
        }

        /// <summary>XML8 - giu nguyen cach dung du lieu cua ban da chay (RunXml8Ado).</summary>
        private async Task<KdlLaoCaiResultADO> SendKdlXml8Async(KdlLaoCaiWorker worker, KdlLaoCaiFacility facility, V_HIS_TREATMENT_12 treatment,
            List<V_HIS_PATIENT_TYPE_ALTER> ptas, List<V_HIS_BABY> babies, V_HIS_TREATMENT_1 sel, bool is3176)
        {
            try
            {
                //Dung input8 y nhu thu vien XML130 dung (His.Bhyt.ExportXml.XML130/HoSoProcessor.cs - XML8)
                His.Bhyt.ExportXml.XML130.XML8.Base.InputADO input8 = new His.Bhyt.ExportXml.XML130.XML8.Base.InputADO();
                input8.HisConfig = this.NewConfig;
                input8.vTreatment12 = treatment;
                input8.HisBabys = babies;
                input8.HisPatientTypeAlters = ptas;
                input8.Employees = BackendDataWorker.Get<HIS_EMPLOYEE>();
                input8.IS_3176 = is3176;
                His.Bhyt.ExportXml.XML130.XML8.QD130.XML.XML8Data xml8 = new His.Bhyt.ExportXml.XML130.XML8.CreateXmlMain(input8).RunXml8Ado();
                if (xml8 == null)
                {
                    KdlLaoCaiResultADO notXml8 = KdlRow(sel, KdlLaoCaiWorker.DATA_TYPE, KdlLaoCaiResultADO.STATUS__SKIPPED,
                        "Không thuộc diện dữ liệu tóm tắt hồ sơ bệnh án (XML8): chỉ áp dụng điều trị nội trú, nội trú ban ngày, ngoại trú (không gồm bệnh mạn tính)");
                    notXml8.NotApplicable = true;
                    return notXml8;
                }

                KdlLaoCaiPushResult push = await worker.PushAsync(facility, xml8, treatment.MODIFY_TIME, treatment.TREATMENT_CODE);
                KdlLaoCaiResultADO row = KdlRow(sel, KdlLaoCaiWorker.DATA_TYPE, push.Success ? KdlLaoCaiResultADO.STATUS__SUCCESS : KdlLaoCaiResultADO.STATUS__FAILED, push.Message);
                row.IdBanGhi = push.IdBanGhi;
                return row;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                return KdlRow(sel, KdlLaoCaiWorker.DATA_TYPE, KdlLaoCaiResultADO.STATUS__FAILED, ex.Message);
            }
        }

        /// <summary>Check-in QD 130 bang thu vien His.Bhyt.ExportXml (cung ham sinh tep Check-in hien co).</summary>
        private KdlLaoCaiTable BuildKdlCheckIn(V_HIS_TREATMENT_12 treatment, V_HIS_TREATMENT_3 treatment3, List<V_HIS_PATIENT_TYPE_ALTER> ptas,
            XmlBuildContextADO ctx, KdlLaoCaiFacility facility, out string error)
        {
            error = null;
            if (treatment3 == null)
            {
                error = "không tải được thông tin hồ sơ (V_HIS_TREATMENT_3)";
                return null;
            }

            His.Bhyt.ExportXml.Base.InputADO input = new His.Bhyt.ExportXml.Base.InputADO();
            input.Treatment = treatment3;
            input.ListPatientTypeAlter = ptas;
            input.PatientTypeAlter = (ptas != null && ptas.Count > 0) ? ptas.OrderByDescending(o => o.LOG_TIME).ThenByDescending(o => o.ID).First() : null;
            input.Branch = BackendDataWorker.Get<HIS_BRANCH>().FirstOrDefault(o => o.ID == treatment.BRANCH_ID);
            input.ListHeinMediOrg = BackendDataWorker.Get<HIS_MEDI_ORG>();
            input.TotalIcdData = BackendDataWorker.Get<HIS_ICD>();
            input.ConfigData = this.NewConfig;
            if (ctx.DicSereServ != null && ctx.DicSereServ.ContainsKey(treatment.ID))
                input.ListSereServ = ctx.DicSereServ[treatment.ID];

            string message = "";
            string fileName = "";
            MemoryStream stream = new His.Bhyt.ExportXml.CreateXmlMain(input).RunQd130CheckInPlus(ref message, ref fileName);
            if (stream == null || stream.Length == 0)
            {
                error = message;
                return null;
            }
            return KdlLaoCaiXmlReader.ReadCheckIn(stream.ToArray(), facility.MaCoSo, treatment.TREATMENT_CODE);
        }

        private Dictionary<long, V_HIS_TREATMENT_3> LoadKdlTreatment3(List<long> ids)
        {
            Dictionary<long, V_HIS_TREATMENT_3> result = new Dictionary<long, V_HIS_TREATMENT_3>();
            try
            {
                CommonParam param = new CommonParam();
                HisTreatmentView3Filter filter = new HisTreatmentView3Filter();
                filter.IDs = ids;
                List<V_HIS_TREATMENT_3> list = new Inventec.Common.Adapter.BackendAdapter(param).Get<List<V_HIS_TREATMENT_3>>("api/HisTreatment/GetView3", ApiConsumers.MosConsumer, filter, param);
                if (list != null)
                {
                    foreach (V_HIS_TREATMENT_3 t in list) result[t.ID] = t;
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
            return result;
        }

        private static KdlLaoCaiResultADO KdlRow(V_HIS_TREATMENT_1 sel, string dataType, int status, string message)
        {
            KdlLaoCaiResultADO row = new KdlLaoCaiResultADO();
            row.TreatmentCode = sel.TREATMENT_CODE;
            row.PatientName = sel.TDL_PATIENT_NAME;
            row.DataType = dataType;
            row.Status = status;
            row.Message = message;
            return row;
        }
    }
}
