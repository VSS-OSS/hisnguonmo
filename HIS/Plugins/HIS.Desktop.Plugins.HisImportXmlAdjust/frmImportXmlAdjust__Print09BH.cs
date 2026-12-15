using DevExpress.XtraEditors;
using HIS.Desktop.Plugins.HisImportXmlAdjust.ADO;
using Inventec.Desktop.Common.Message;
using MOS.EFMODEL.DataModels;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace HIS.Desktop.Plugins.HisImportXmlAdjust
{
    /// <summary>
    /// Nút "Xem": in Bảng kê chi tiết điều chỉnh (Mẫu số 09/BH) từ dữ liệu đã Import, mở màn Xem trước khi in
    /// có Ký / Tạo văn bản EMR - cùng cách làm với nút In ở danh sách báo cáo MRS
    /// (Inventec.UC.ListReports, Template3Plus_Button.btnPrintReport_ButtonClick).
    /// Không đụng tới luồng Import / Xuất TT12 / Đẩy cổng.
    /// </summary>
    public partial class frmImportXmlAdjust
    {
        const string PRINT_TEMPLATE_09BH = "BANG_KE_09BH.xlsx";
        const string PRINT_DATA_KEY_09BH = "Data";
        // Văn bản ngoài hồ sơ điều trị: mã hồ sơ = mã văn bản (như báo cáo MRS truyền REPORT_TYPE_CODE cho cả hai)
        const string EMR_DOCUMENT_CODE_09BH = "09BH";
        const string PRINT_DATE_FORMAT_09BH = "yyyyMMddHHmm";

        private void btnPrintSign_Click(object sender, EventArgs e)
        {
            try
            {
                if (_XmlAdjustAdos == null || _XmlAdjustAdos.Count == 0)
                {
                    XtraMessageBox.Show("Chưa có dữ liệu. Hãy Import file Excel trước.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (_XmlAdjustAdos.Exists(o => !string.IsNullOrEmpty(o.ERROR)))
                {
                    XtraMessageBox.Show("Dữ liệu còn dòng lỗi. Hãy bấm \"Dòng lỗi\" để xem và sửa file Excel trước khi in bảng kê.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string templateFile = Path.Combine(Application.StartupPath + "\\Tmp\\Exp", PRINT_TEMPLATE_09BH);
                if (!File.Exists(templateFile))
                {
                    XtraMessageBox.Show("Không tìm thấy file mẫu in: " + templateFile, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                WaitingManager.Show();
                MemoryStream stream = CreatePrintStream09BH(templateFile);
                if (stream == null || stream.Length == 0)
                {
                    WaitingManager.Hide();
                    XtraMessageBox.Show("Không tạo được bảng kê từ file mẫu " + PRINT_TEMPLATE_09BH + ". Kiểm tra file mẫu có đang mở hoặc sai thẻ dữ liệu.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string documentName = string.Format("Bảng kê chi tiết điều chỉnh (Mẫu số 09/BH) ngày {0}", DateTime.Now.ToString("dd/MM/yyyy HH:mm"));
                Inventec.Common.SignLibrary.ADO.InputADO inputADO = new HIS.Desktop.Plugins.Library.EmrGenerate.EmrGenerateProcessor()
                    .GenerateInputADO(EMR_DOCUMENT_CODE_09BH, EMR_DOCUMENT_CODE_09BH, documentName, this.currentModule != null ? this.currentModule.RoomId : 0);
                WaitingManager.Hide();

                stream.Position = 0;
                var print = new Inventec.Common.FlexCelPrint.frmSetupPrintPreview(stream, "", "", 1, false, false, inputADO);
                print.Show();
            }
            catch (Exception ex)
            {
                WaitingManager.Hide();
                Inventec.Common.Logging.LogSystem.Error(ex);
                XtraMessageBox.Show("Có lỗi xảy ra khi in bảng kê 09/BH!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private MemoryStream CreatePrintStream09BH(string templateFile)
        {
            MemoryStream result = null;
            try
            {
                Inventec.Common.FlexCellExport.Store store = new Inventec.Common.FlexCellExport.Store(true);
                if (!store.ReadTemplate(Path.GetFullPath(templateFile)) || string.IsNullOrEmpty(store.TemplatePath))
                {
                    Inventec.Common.Logging.LogSystem.Warn("[IN_09BH] Không đọc được file mẫu in: " + templateFile);
                    return null;
                }

                store.SetCommonFunctions();
                Inventec.Common.FlexCellExport.ProcessSingleTag singleTag = new Inventec.Common.FlexCellExport.ProcessSingleTag();
                Inventec.Common.FlexCellExport.ProcessObjectTag objectTag = new Inventec.Common.FlexCellExport.ProcessObjectTag();
                foreach (var item in GetPrintSingleValues09BH())
                {
                    singleTag.AddSingleKey(store, item.Key, item.Value);
                }
                objectTag.AddObjectData(store, PRINT_DATA_KEY_09BH, BuildPrintRows09BH());

                result = store.OutStream();
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                result = null;
            }
            return result;
        }

        /// <summary>
        /// Phần đầu và chân biểu - lấy cùng nguồn với thẻ TT_MAU của XML gửi cổng (BuildHoSoList).
        /// </summary>
        private Dictionary<string, object> GetPrintSingleValues09BH()
        {
            string organizationName = "";
            string mediOrgCode = "";
            string thuTruongDV = "";
            var branch = HIS.Desktop.LocalStorage.BackendData.BackendDataWorker.Get<HIS_BRANCH>().FirstOrDefault(o => o.ID == HIS.Desktop.LocalStorage.LocalData.WorkPlace.GetBranchId());
            if (branch != null)
            {
                organizationName = branch.BRANCH_NAME ?? "";
                mediOrgCode = branch.HEIN_MEDI_ORG_CODE ?? "";
                thuTruongDV = branch.DIRECTOR_USERNAME ?? "";
            }

            string nguoiLapBieu = "";
            try
            {
                nguoiLapBieu = Inventec.UC.Login.Base.ClientTokenManagerStore.ClientTokenManager.GetUserName() ?? "";
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }

            DateTime now = DateTime.Now;
            var result = new Dictionary<string, object>();
            result["ORGANIZATION_NAME"] = organizationName.ToUpper();
            result["MEDI_ORG_CODE"] = mediOrgCode;
            result["NGUOI_LAP_BIEU"] = nguoiLapBieu;
            result["THU_TRUONG_DV"] = thuTruongDV;
            result["CREATE_DAY"] = now.Day.ToString();
            result["CREATE_MONTH"] = now.Month.ToString();
            result["CREATE_YEAR"] = now.Year.ToString();
            return result;
        }

        /// <summary>
        /// Các dòng của bảng kê theo đúng thứ tự trong file Excel. Cột "Trạng thái" (1) in đúng giá trị thẻ TRANGTHAI
        /// đưa vào XML: dòng chi phí (số bảng 2, 3) = TRANGTHAI của CHIPHI (cột Trạng thái), dòng hành chính
        /// (số bảng 1 hoặc bỏ trống) = TRANGTHAI của hồ sơ, tính như GetTrangThaiXml1 khi dựng XML.
        /// </summary>
        private List<Print09BHRDO> BuildPrintRows09BH()
        {
            var result = new List<Print09BHRDO>();
            if (_XmlAdjustAdos == null) return result;

            bool fileHasStatusXml1 = _XmlAdjustAdos.Exists(o => !string.IsNullOrEmpty(o.STATUS_XML1));
            var trangThaiHoSo = new Dictionary<XmlAdjustADO, string>();
            foreach (var linkGroup in _XmlAdjustAdos.GroupBy(o => o.LINK_CODE ?? ""))
            {
                foreach (var hoSo in SplitByXml1Id(linkGroup))
                {
                    string trangThai = GetTrangThaiXml1(hoSo, fileHasStatusXml1);
                    foreach (var item in hoSo)
                    {
                        trangThaiHoSo[item] = trangThai;
                    }
                }
            }

            foreach (var item in _XmlAdjustAdos.OrderBy(o => o.ID))
            {
                string status;
                if (IsXml1AdjustRow(item))
                    status = trangThaiHoSo.ContainsKey(item) ? trangThaiHoSo[item] : "";
                else
                    status = item.STATUS ?? "";

                result.Add(new Print09BHRDO
                {
                    XML1_ID = item.XML1_ID ?? "",
                    EXPENSE_ID = item.EXPENSE_ID ?? "",
                    XML_TABLE_NUMBER = item.XML_TABLE_NUMBER ?? "",
                    LINK_CODE = item.LINK_CODE ?? "",
                    XML_ORDER = item.XML_ORDER ?? "",
                    PATIENT_CODE = item.PATIENT_CODE ?? "",
                    PATIENT_NAME = item.PATIENT_NAME ?? "",
                    HEIN_CARD_NUMBER = item.HEIN_CARD_NUMBER ?? "",
                    IN_DATE = FormatPrintDate09BH(item.IN_DATE, item.IN_DATE_STR),
                    OUT_DATE = FormatPrintDate09BH(item.OUT_DATE, item.OUT_DATE_STR),
                    ORDER_DATE = FormatPrintDate09BH(item.ORDER_DATE, item.ORDER_DATE_STR),
                    ORIGINAL_FIELD = item.ORIGINAL_FIELD ?? "",
                    ORIGINAL_VALUE = item.ORIGINAL_VALUE ?? "",
                    ORIGINAL_REASON = item.ORIGINAL_REASON ?? "",
                    REJECT_REASON = item.REJECT_REASON ?? "",
                    ADJUST_FIELD = item.ADJUST_FIELD ?? "",
                    ADJUST_VALUE = item.ADJUST_VALUE ?? "",
                    ADJUST_REASON = item.ADJUST_REASON ?? "",
                    STATUS = status.Trim()
                });
            }
            return result;
        }

        private static string FormatPrintDate09BH(DateTime? value, string raw)
        {
            if (value.HasValue) return value.Value.ToString(PRINT_DATE_FORMAT_09BH);
            return (raw ?? "").Trim();
        }
    }
}
