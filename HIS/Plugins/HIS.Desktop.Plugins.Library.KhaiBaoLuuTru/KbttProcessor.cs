/* IVT
 * @Project : hisnguonmo
 * Copyright (C) 2026 INVENTEC
 *
 * This program is free software: you can redistribute it and/or modify
 * it under the terms of the GNU General Public License as published by
 * the Free Software Foundation, either version 3 of the License, or
 * (at your option) any later version.
 */
using HIS.Desktop.ApiConsumer;
using HIS.Desktop.Plugins.Library.KhaiBaoLuuTru.ADO;
using HIS.Desktop.Plugins.Library.KhaiBaoLuuTru.Api;
using HIS.Desktop.Plugins.Library.KhaiBaoLuuTru.Config;
using HIS.Desktop.Plugins.Library.KhaiBaoLuuTru.Map;
using Inventec.Common.Adapter;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.Filter;
using MOS.SDO;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Windows.Forms;

namespace HIS.Desktop.Plugins.Library.KhaiBaoLuuTru
{
    /// <summary>
    /// Khai báo lưu trú BN nội trú lên hệ thống Bộ Công an (TN-263).
    /// Gọi từ máy trạm; trạng thái lần gửi cuối lưu trên HIS_TREATMENT (KBTT_*) qua api/HisTreatment/UpdateKbttResult.
    /// </summary>
    public class KbttProcessor
    {
        /// <summary>HIS_TREATMENT.KBTT_RESULT: 1 = đã khai báo thành công, 2 = khai báo lỗi, null = chưa gửi.</summary>
        public const short RESULT__SUCCESS = 1;
        public const short RESULT__FAIL = 2;

        private const int STAY_DAYS = 7;              // ngày đi dự kiến / thời hạn tạm trú = ngày đến + 7 ngày (chốt 16/12/2026)
        private const long LY_DO_CU_TRU__CHUA_BENH = 18;
        private const long NOI_CU_TRU__THUONG_TRU = 1;
        private const long GIAY_TO__CCCD = 1;
        private const long GIAY_TO__CMND = 2;
        private const long GIAY_TO__HO_CHIEU = 4;
        private const string DATE_TIME_FORMAT = "yyyy-MM-dd HH:mm:ss";
        private const string UPDATE_RESULT_URI = "api/HisTreatment/UpdateKbttResult";

        /// <summary>Viện có dùng khai báo lưu trú (đã khai báo tài khoản cơ sở lưu trú).</summary>
        public static bool IsConfigured()
        {
            return KbttConfig.IsConfigured();
        }

        /// <summary>Hồ sơ đủ điều kiện hiện ô tích: điều trị nội trú.</summary>
        public static bool IsInpatient(HIS_TREATMENT treatment)
        {
            return treatment != null && treatment.TDL_TREATMENT_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_TREATMENT_TYPE.ID__DTNOITRU;
        }

        public static bool IsSent(HIS_TREATMENT treatment)
        {
            return treatment != null && treatment.KBTT_RESULT == RESULT__SUCCESS;
        }

        /// <summary>Mốc ngày đến = thời gian vào điều trị nội trú (CLINICAL_IN_TIME), thiếu thì lấy IN_TIME.</summary>
        public static long? GetArrivalTime(HIS_TREATMENT treatment)
        {
            if (treatment == null) return null;
            return treatment.CLINICAL_IN_TIME ?? (treatment.IN_TIME > 0 ? (long?)treatment.IN_TIME : null);
        }

        /// <summary>Bộ Công an chỉ nhận ngày đến là hôm nay hoặc hôm qua.</summary>
        public static bool IsInDeclarableWindow(long? arrivalTime)
        {
            DateTime? den = ToDateTime(arrivalTime);
            return den.HasValue && den.Value.Date >= DateTime.Today.AddDays(-1) && den.Value.Date <= DateTime.Today;
        }

        public static HIS_TREATMENT GetTreatment(long treatmentId)
        {
            List<HIS_TREATMENT> list = LoadTreatments(new List<long> { treatmentId });
            return list.FirstOrDefault();
        }

        /// <summary>
        /// Gửi khai báo cho các hồ sơ, mỗi hồ sơ 1 lần gọi API để ghi đúng trạng thái từng hồ sơ.
        /// Hồ sơ thiếu thông tin không gọi API, ghi lỗi kèm tên trường thiếu. Luôn lưu trạng thái về HIS.
        /// </summary>
        public static List<KbttResultADO> Send(List<KbttInputADO> inputs)
        {
            return Send(inputs, null);
        }

        /// <summary>
        /// Như <see cref="Send(List{KbttInputADO})"/>, báo tiến trình (số hồ sơ đã xử lý, tổng số) qua <paramref name="progress"/> — gọi từ luồng gửi, không phải luồng giao diện.
        /// Gửi song song tối đa <see cref="KbttApiClient.MAX_CONNECTIONS"/> hồ sơ; cổng lỗi kết nối <see cref="MAX_CONNECTION_FAILS"/> lần liên tiếp thì dừng,
        /// hồ sơ chưa gửi đánh dấu "Chưa gửi" và không ghi trạng thái vào hồ sơ để gửi lại sau.
        /// </summary>
        public static List<KbttResultADO> Send(List<KbttInputADO> inputs, Action<int, int> progress)
        {
            List<KbttResultADO> results = new List<KbttResultADO>();
            if (inputs == null || inputs.Count == 0) return results;
            try
            {
                KbttConfig config = KbttConfig.Get();
                List<long> treatmentIds = inputs.Select(o => o.TreatmentId).Distinct().ToList();
                Dictionary<long, HIS_TREATMENT> dicTreatment = LoadTreatments(treatmentIds).ToDictionary(o => o.ID);
                List<long> patientIds = dicTreatment.Values.Select(o => o.PATIENT_ID).Distinct().ToList();
                Dictionary<long, HIS_PATIENT> dicPatient = LoadPatients(patientIds).ToDictionary(o => o.ID);
                KbttCatalogMap.EnsureLoaded();
                KbttApiClient client = (config != null) ? new KbttApiClient(config) : null;
                List<SendJob> jobs = new List<SendJob>();

                foreach (KbttInputADO input in inputs.GroupBy(o => o.TreatmentId).Select(g => g.Last()))
                {
                    KbttResultADO result = new KbttResultADO();
                    result.TreatmentId = input.TreatmentId;
                    result.RoomName = input.RoomName;
                    results.Add(result);

                    HIS_TREATMENT treatment;
                    if (!dicTreatment.TryGetValue(input.TreatmentId, out treatment))
                    {
                        result.Message = "Không tải được hồ sơ điều trị.";
                        continue;
                    }
                    result.TreatmentCode = treatment.TREATMENT_CODE;
                    result.PatientName = treatment.TDL_PATIENT_NAME;

                    if (client == null)
                    {
                        result.Message = "Chưa cấu hình tài khoản cơ sở lưu trú (" + KbttConfig.CONNECTION_INFO_KEY + ").";
                        continue;
                    }
                    HIS_PATIENT patient;
                    if (!dicPatient.TryGetValue(treatment.PATIENT_ID, out patient))
                    {
                        result.Message = "Không tải được thông tin bệnh nhân.";
                        continue;
                    }

                    string path;
                    string error;
                    object record = BuildRecord(treatment, patient, input.RoomName, out path, out error);
                    if (record == null)
                    {
                        result.Message = error;
                        continue;
                    }
                    jobs.Add(new SendJob { Result = result, Path = path, Record = record });
                }

                SendJobs(client, jobs, results.Count, progress);
                SaveResults(results);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                foreach (KbttResultADO r in results.Where(o => string.IsNullOrEmpty(o.Message)))
                    r.Message = "Lỗi khai báo lưu trú: " + ex.Message;
            }
            return results;
        }

        /// <summary>Cổng Bộ Công an lỗi kết nối (từ chối, quá thời gian chờ) liên tiếp bấy nhiêu hồ sơ thì dừng gửi các hồ sơ còn lại.</summary>
        public const int MAX_CONNECTION_FAILS = 3;

        private class SendJob
        {
            internal KbttResultADO Result;
            internal string Path;
            internal object Record;
        }

        /// <summary>
        /// Gửi các bản khai báo đã dựng, song song tối đa <see cref="KbttApiClient.MAX_CONNECTIONS"/> hồ sơ.
        /// Hồ sơ bị dừng (chưa gọi API) đánh dấu IsNotSent. Tiến trình tính cả hồ sơ bị chặn trước khi gửi (thiếu thông tin).
        /// </summary>
        private static void SendJobs(KbttApiClient client, List<SendJob> jobs, int total, Action<int, int> progress)
        {
            object sync = new object();
            int done = total - jobs.Count;
            int connectionFailStreak = 0;
            bool stopped = false;
            int inFlight = 0;
            int next = -1;
            ReportProgress(progress, done, total);

            ThreadStart worker = () =>
            {
                while (true)
                {
                    int index = Interlocked.Increment(ref next);
                    if (index >= jobs.Count) return;
                    SendJob job = jobs[index];
                    lock (sync)
                    {
                        if (stopped)
                        {
                            MarkNotSent(job.Result);
                            done++;
                            ReportProgress(progress, done, total);
                            continue;
                        }
                        inFlight++;
                    }

                    KbttSendResult sent = client.Send(job.Path, job.Record);
                    lock (sync)
                    {
                        inFlight--;
                        job.Result.IsSuccess = sent.Success;
                        job.Result.Message = sent.Success ? "Khai báo thành công." : sent.Message;
                        connectionFailStreak = sent.IsConnectionError ? connectionFailStreak + 1 : 0;
                        if (connectionFailStreak >= MAX_CONNECTION_FAILS && !stopped)
                        {
                            stopped = true;
                            Inventec.Common.Logging.LogSystem.Warn("KBTT: " + MAX_CONNECTION_FAILS + " ho so lien tiep khong ket noi duoc cong Bo Cong an, dung gui cac ho so con lai");
                        }
                        done++;
                        ReportProgress(progress, done, total);
                        Monitor.PulseAll(sync);

                        // Vừa lỗi kết nối: chờ các hồ sơ đang gửi dở về hết rồi mới lấy hồ sơ mới.
                        // Cổng treo thì các hồ sơ đang dở cũng hết giờ gần như cùng lúc → đủ số lỗi để dừng,
                        // không mở thêm yêu cầu mới phải chờ thêm 1 lượt hết giờ nữa.
                        while (sent.IsConnectionError && inFlight > 0 && !stopped)
                            Monitor.Wait(sync);
                    }
                }
            };

            int threadCount = Math.Min(KbttApiClient.MAX_CONNECTIONS, jobs.Count);
            List<Thread> threads = new List<Thread>();
            for (int i = 0; i < threadCount; i++)
            {
                Thread t = new Thread(worker);
                t.IsBackground = true;
                t.Start();
                threads.Add(t);
            }
            foreach (Thread t in threads)
                t.Join();
        }

        private static void MarkNotSent(KbttResultADO result)
        {
            result.IsSuccess = false;
            result.IsNotSent = true;
            result.Message = "Chưa gửi: không kết nối được hệ thống khai báo lưu trú Bộ Công an nên đã dừng gửi. Gửi lại sau ở Danh sách khai báo lưu trú.";
        }

        private static void ReportProgress(Action<int, int> progress, int done, int total)
        {
            if (progress == null) return;
            try { progress(done, total); }
            catch (Exception ex) { Inventec.Common.Logging.LogSystem.Warn(ex); }
        }

        /// <summary>
        /// Gửi trên luồng nền, hiện hộp tiến trình "Đang gửi x/y" (giao diện không bị treo), xong trả kết quả.
        /// Dùng cho gửi nhiều hồ sơ; gửi 1 hồ sơ thì gọi <see cref="Send(List{KbttInputADO})"/>.
        /// </summary>
        public static List<KbttResultADO> SendWithProgress(IWin32Window owner, List<KbttInputADO> inputs)
        {
            List<KbttResultADO> results = null;
            using (frmKbttProgress frm = new frmKbttProgress())
            {
                frm.Shown += (s, e) =>
                {
                    Thread t = new Thread(() =>
                    {
                        try
                        {
                            results = Send(inputs, (done, total) => frm.SetProgress(done, total));
                        }
                        catch (Exception ex)
                        {
                            Inventec.Common.Logging.LogSystem.Error(ex);
                        }
                        finally
                        {
                            frm.Finish();
                        }
                    });
                    t.IsBackground = true;
                    t.Start();
                };
                if (owner != null) frm.ShowDialog(owner);
                else frm.ShowDialog();
            }
            return results ?? new List<KbttResultADO>();
        }

        /// <summary>Bảng kết quả gửi (thành công/lỗi từng hồ sơ).</summary>
        public static void ShowResult(IWin32Window owner, List<KbttResultADO> results)
        {
            try
            {
                using (frmKbttResult frm = new frmKbttResult(results))
                {
                    if (owner != null) frm.ShowDialog(owner);
                    else frm.ShowDialog();
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }

        private static object BuildRecord(HIS_TREATMENT treatment, HIS_PATIENT patient, string roomName, out string path, out string error)
        {
            path = null;
            error = null;
            List<string> missing = new List<string>();
            List<string> invalid = new List<string>();
            // Thông tin BN lấy theo hồ sơ điều trị (TDL_PATIENT_*), trường nào trống mới lấy từ HIS_PATIENT
            string nationalCode = Pick(treatment.TDL_PATIENT_NATIONAL_CODE, patient.NATIONAL_CODE);
            bool isVietnamese = KbttCatalogMap.IsVietnamese(nationalCode);

            string hoTen = Pick(treatment.TDL_PATIENT_NAME, patient.VIR_PATIENT_NAME, (patient.LAST_NAME ?? "") + " " + (patient.FIRST_NAME ?? ""));
            if (string.IsNullOrEmpty(hoTen)) missing.Add("Họ tên");

            long genderId = treatment.TDL_PATIENT_GENDER_ID > 0 ? treatment.TDL_PATIENT_GENDER_ID : patient.GENDER_ID;
            string gioiTinh = null;
            if (genderId == IMSys.DbConfig.HIS_RS.HIS_GENDER.ID__MALE) gioiTinh = "M";
            else if (genderId == IMSys.DbConfig.HIS_RS.HIS_GENDER.ID__FEMALE) gioiTinh = "F";
            else invalid.Add("Giới tính phải là Nam hoặc Nữ");

            bool dobFromTreatment = treatment.TDL_PATIENT_DOB > 0;
            DateTime? dob = ToDateTime(dobFromTreatment ? treatment.TDL_PATIENT_DOB : patient.DOB);
            bool onlyYear = (dobFromTreatment ? treatment.TDL_PATIENT_IS_HAS_NOT_DAY_DOB : patient.IS_HAS_NOT_DAY_DOB) == 1;
            string cccd = Pick(treatment.TDL_PATIENT_CCCD_NUMBER, patient.CCCD_NUMBER);
            string cmnd = Pick(treatment.TDL_PATIENT_CMND_NUMBER, patient.CMND_NUMBER);
            string passport = Pick(treatment.TDL_PATIENT_PASSPORT_NUMBER, patient.PASSPORT_NUMBER);
            if (!dob.HasValue) missing.Add("Ngày sinh");
            string ngaySinh = dob.HasValue ? (onlyYear ? dob.Value.Year.ToString("0000") + "-01-01" : dob.Value.ToString("yyyy-MM-dd")) : null;

            if (string.IsNullOrWhiteSpace(roomName)) missing.Add("Buồng bệnh (số phòng)");

            DateTime? den = ToDateTime(GetArrivalTime(treatment));
            if (!den.HasValue)
                missing.Add("Thời gian vào điều trị");
            else if (!IsInDeclarableWindow(GetArrivalTime(treatment)))
                invalid.Add("Ngày vào điều trị " + den.Value.ToString("dd/MM/yyyy HH:mm") + " đã quá hạn: Bộ Công an chỉ nhận ngày đến là hôm nay hoặc hôm qua");
            string ngayDen = den.HasValue ? den.Value.ToString(DATE_TIME_FORMAT, CultureInfo.InvariantCulture) : null;
            string ngayDi = den.HasValue ? den.Value.AddDays(STAY_DAYS).ToString(DATE_TIME_FORMAT, CultureInfo.InvariantCulture) : null;

            Dictionary<string, object> r = new Dictionary<string, object>();
            if (isVietnamese)
            {
                long loaiGiayTo = 0;
                string soGiayTo = null;
                if (!string.IsNullOrEmpty(cccd)) { loaiGiayTo = GIAY_TO__CCCD; soGiayTo = cccd; }
                else if (!string.IsNullOrEmpty(cmnd)) { loaiGiayTo = GIAY_TO__CMND; soGiayTo = cmnd; }
                else if (!string.IsNullOrEmpty(passport)) { loaiGiayTo = GIAY_TO__HO_CHIEU; soGiayTo = passport; }
                else missing.Add("Số giấy tờ (CCCD/CMND/hộ chiếu)");

                if (missing.Count > 0 || invalid.Count > 0)
                {
                    error = BuildError(missing, invalid);
                    return null;
                }

                r["hoTen"] = hoTen;
                r["gioiTinh"] = gioiTinh;
                string phone = Pick(treatment.TDL_PATIENT_MOBILE, treatment.TDL_PATIENT_PHONE, patient.MOBILE, patient.PHONE);
                if (!string.IsNullOrEmpty(phone)) r["soDienThoai"] = phone;
                r["ngayThangNamSinhStr"] = ngaySinh;
                r["ghiChu"] = "";

                // Địa chỉ thường trú: đối chiếu được cả tỉnh + xã thì gửi mã + địa chỉ chi tiết,
                // chỉ được tỉnh thì gửi mã tỉnh + địa chỉ đầy đủ, không được thì chỉ gửi địa chỉ đầy đủ. Không chặn vì địa chỉ.
                // Bộ địa chỉ lấy trọn từ một nguồn để tỉnh/xã khớp nhau: hồ sơ có mã tỉnh thì theo hồ sơ
                // (TDL_PATIENT_ADDRESS là địa chỉ đầy đủ), không thì theo HIS_PATIENT (ADDRESS là số nhà/đường).
                bool addrFromTreatment = !string.IsNullOrWhiteSpace(treatment.TDL_PATIENT_PROVINCE_CODE);
                string fullAddress = addrFromTreatment ? Pick(treatment.TDL_PATIENT_ADDRESS) : Pick(patient.VIR_ADDRESS, patient.ADDRESS);
                string maTT = KbttCatalogMap.GetProvince(addrFromTreatment ? treatment.TDL_PATIENT_PROVINCE_CODE : patient.PROVINCE_CODE);
                string maPX = KbttCatalogMap.GetCommune(maTT, addrFromTreatment ? treatment.TDL_PATIENT_COMMUNE_CODE : patient.COMMUNE_CODE);
                r["noiCuTru"] = NOI_CU_TRU__THUONG_TRU;
                string diaChi = fullAddress;
                if (!string.IsNullOrEmpty(maTT))
                {
                    r["maTT"] = maTT;
                    if (!string.IsNullOrEmpty(maPX))
                    {
                        r["maPX"] = maPX;
                        if (!addrFromTreatment && !string.IsNullOrWhiteSpace(patient.ADDRESS)) diaChi = patient.ADDRESS.Trim();
                    }
                }
                if (!string.IsNullOrEmpty(diaChi)) r["diaChi"] = diaChi;
                r["ngayDenCsltStr"] = ngayDen;
                r["ngayDiDuKienStr"] = ngayDi;
                r["soPhong"] = roomName.Trim();
                r["lyDoCuTru"] = LY_DO_CU_TRU__CHUA_BENH;
                r["lyDoChiTiet"] = "";
                r["loaiGiayTo"] = loaiGiayTo;
                r["soGiayTo"] = soGiayTo;
                path = KbttApiClient.PATH_VIETNAM;
            }
            else
            {
                string quocTich = KbttCatalogMap.GetNational(nationalCode);
                if (string.IsNullOrEmpty(quocTich)) invalid.Add("Quốc tịch \"" + nationalCode + "\" chưa đối chiếu được sang danh mục Bộ Công an");
                if (string.IsNullOrEmpty(passport)) missing.Add("Số hộ chiếu");

                if (missing.Count > 0 || invalid.Count > 0)
                {
                    error = BuildError(missing, invalid);
                    return null;
                }

                r["hoTen"] = hoTen;
                r["quocTich"] = quocTich;
                r["soHoChieu"] = passport;
                r["gioiTinh"] = gioiTinh;
                r["loaiNgayThangNamSinh"] = onlyYear ? "Y" : "D";
                r["ngayThangNamSinhStr"] = ngaySinh;
                r["ngayDenCsltStr"] = ngayDen;
                r["ngayDiDuKienStr"] = ngayDi;
                r["soPhong"] = roomName.Trim();
                // HIS không lưu thị thực/thời hạn tạm trú -> mặc định ngày đến + 7 ngày (chốt 16/12/2026)
                r["thoiHanTamTruStr"] = ngayDi;
                path = KbttApiClient.PATH_FOREIGN;
            }
            return r;
        }

        /// <summary>Giá trị khác rỗng đầu tiên (đã cắt khoảng trắng), không có thì null.</summary>
        private static string Pick(params string[] values)
        {
            foreach (string v in values)
            {
                if (!string.IsNullOrWhiteSpace(v)) return v.Trim();
            }
            return null;
        }

        private static string BuildError(List<string> missing, List<string> invalid)
        {
            List<string> parts = new List<string>();
            if (missing.Count > 0) parts.Add("Thiếu thông tin: " + string.Join(", ", missing));
            parts.AddRange(invalid);
            return string.Join(". ", parts) + ".";
        }

        private static void SaveResults(List<KbttResultADO> results)
        {
            List<KbttResultADO> toSave = results.Where(o => o.TreatmentId > 0 && !string.IsNullOrEmpty(o.TreatmentCode) && !o.IsNotSent).ToList();
            for (int i = 0; i < toSave.Count; i += 200)
            {
                List<KbttResultADO> batch = toSave.Skip(i).Take(200).ToList();
                List<HisTreatmentKbttResultSDO> data = batch.Select(o => new HisTreatmentKbttResultSDO
                {
                    TreatmentId = o.TreatmentId,
                    IsSuccess = o.IsSuccess,
                    Description = o.IsSuccess ? null : o.Message
                }).ToList();
                CommonParam param = new CommonParam();
                bool saved = false;
                try
                {
                    saved = new BackendAdapter(param).Post<bool>(UPDATE_RESULT_URI, ApiConsumers.MosConsumer, data, param);
                }
                catch (Exception ex)
                {
                    Inventec.Common.Logging.LogSystem.Error(ex);
                }
                if (!saved)
                {
                    Inventec.Common.Logging.LogSystem.Warn("KBTT: luu trang thai that bai " + Inventec.Common.Logging.LogUtil.TraceData("param", param));
                    foreach (KbttResultADO r in batch)
                        r.Message = (r.Message ?? "") + " (Chưa lưu được trạng thái khai báo vào hồ sơ.)";
                }
            }
        }

        /// <summary>Hồ sơ điều trị (có các cột KBTT_*) theo danh sách ID, chia lô 100.</summary>
        public static List<HIS_TREATMENT> GetTreatments(List<long> ids)
        {
            return LoadTreatments(ids ?? new List<long>());
        }

        // Cột hồ sơ cần cho Danh sách khai báo lưu trú (tải nhẹ hơn nhiều so với cả bản ghi HIS_TREATMENT)
        private static readonly List<string> LIST_COLUMNS = new List<string> {
            "ID", "PATIENT_ID", "TREATMENT_CODE", "TDL_PATIENT_CODE", "TDL_PATIENT_NAME", "TDL_PATIENT_DOB", "TDL_PATIENT_IS_HAS_NOT_DAY_DOB",
            "TDL_PATIENT_GENDER_NAME", "TDL_TREATMENT_TYPE_ID", "IN_TIME", "CLINICAL_IN_TIME",
            "KBTT_RESULT", "KBTT_TIME", "KBTT_USERNAME", "KBTT_DESC" };

        /// <summary>Hồ sơ cho màn danh sách: chỉ lấy các cột cần hiển thị (api/HisTreatment/GetDynamic), chia lô 100 ID.</summary>
        public static List<HIS_TREATMENT> GetTreatmentsForList(List<long> ids)
        {
            List<HIS_TREATMENT> result = new List<HIS_TREATMENT>();
            if (ids == null) return result;
            for (int i = 0; i < ids.Count; i += 100)
            {
                CommonParam param = new CommonParam();
                HisTreatmentFilter filter = new HisTreatmentFilter();
                filter.IDs = ids.Skip(i).Take(100).ToList();
                filter.ColumnParams = LIST_COLUMNS;
                List<HIS_TREATMENT> batch = new BackendAdapter(param).Get<List<HIS_TREATMENT>>("api/HisTreatment/GetDynamic", ApiConsumers.MosConsumer, filter, param);
                if (batch != null) result.AddRange(batch);
            }
            return result;
        }

        private static List<HIS_TREATMENT> LoadTreatments(List<long> ids)
        {
            List<HIS_TREATMENT> result = new List<HIS_TREATMENT>();
            for (int i = 0; i < ids.Count; i += 100)
            {
                CommonParam param = new CommonParam();
                HisTreatmentFilter filter = new HisTreatmentFilter();
                filter.IDs = ids.Skip(i).Take(100).ToList();
                List<HIS_TREATMENT> batch = new BackendAdapter(param).Get<List<HIS_TREATMENT>>("api/HisTreatment/Get", ApiConsumers.MosConsumer, filter, param);
                if (batch != null) result.AddRange(batch);
            }
            return result;
        }

        private static List<HIS_PATIENT> LoadPatients(List<long> ids)
        {
            List<HIS_PATIENT> result = new List<HIS_PATIENT>();
            for (int i = 0; i < ids.Count; i += 100)
            {
                CommonParam param = new CommonParam();
                HisPatientFilter filter = new HisPatientFilter();
                filter.IDs = ids.Skip(i).Take(100).ToList();
                List<HIS_PATIENT> batch = new BackendAdapter(param).Get<List<HIS_PATIENT>>("api/HisPatient/Get", ApiConsumers.MosConsumer, filter, param);
                if (batch != null) result.AddRange(batch);
            }
            return result;
        }

        internal static DateTime? ToDateTime(long? timeNumber)
        {
            if (!timeNumber.HasValue || timeNumber.Value <= 0) return null;
            DateTime dt;
            string s = timeNumber.Value.ToString();
            if (s.Length == 14 && DateTime.TryParseExact(s, "yyyyMMddHHmmss", CultureInfo.InvariantCulture, DateTimeStyles.None, out dt))
                return dt;
            return null;
        }
    }
}
