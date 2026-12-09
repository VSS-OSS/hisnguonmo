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
namespace HIS.Desktop.Plugins.ExecuteRoomV2
{
    /// <summary>
    /// Status of one service row (column "Trang thai", the four cards).
    /// </summary>
    public enum RowStatus
    {
        /// <summary>Service request is not processed yet.</summary>
        Wait = 1,
        /// <summary>Service request is being processed and the service has no "processed" mark.</summary>
        Doing = 2,
        /// <summary>Service has the "processed" mark, or the service request is finished.</summary>
        Done = 3
    }

    /// <summary>
    /// Icon of the status column: index in imageListStatus, the image list of the old screen
    /// (UCExecuteRoom.imageListIcon, columns TRANGTHAI_IMG and BUSY_COUNT_DISPLAY).
    /// </summary>
    public enum StatusIcon
    {
        /// <summary>Not processed: white circle.</summary>
        Wait = 0,
        /// <summary>Being processed: yellow circle.</summary>
        Doing = 1,
        /// <summary>Finished: black circle.</summary>
        Done = 4,
        /// <summary>Examination being processed, waiting for its paraclinical results: blue triangle.</summary>
        WaitChild = 6,
        /// <summary>Examination being processed, all its paraclinical results are back: triangle.</summary>
        HaveResultChild = 9
    }

    /// <summary>
    /// Colour of the patient type tag in the patient chip (column "Ten benh nhan"), from the patient type of the service.
    /// </summary>
    public enum PatientTag
    {
        /// <summary>Other patient types (hospital fee...): grey.</summary>
        Other = 0,
        /// <summary>Health insurance (MOS.HIS_PATIENT_TYPE.PATIENT_TYPE_CODE.BHYT): blue.</summary>
        Bhyt = 1,
        /// <summary>Health check (MOS.HIS_PATIENT_TYPE.PATIENT_TYPE_CODE.KSK): green.</summary>
        Ksk = 2
    }

    /// <summary>
    /// Values of the status filter combo.
    /// </summary>
    public enum StatusFilter
    {
        /// <summary>Wait + Doing (default).</summary>
        NotFinished = 1,
        All = 2,
        Wait = 3,
        Doing = 4,
        Done = 5,
        /// <summary>Service request not processed and already called at least once.</summary>
        MissCall = 6
    }

    /// <summary>
    /// Values of the time type combo.
    /// </summary>
    public enum TimeType
    {
        Date = 1,
        Month = 2,
        Range = 3
    }

    /// <summary>
    /// The quick filter cards above the grid.
    /// </summary>
    public enum CardFilter
    {
        All = 0,
        Wait = 1,
        Doing = 2,
        Done = 3
    }
    /// <summary>
    /// Values of the "Dien dieu tri" filter (empty: all). Mapped to HIS_TREATMENT_TYPE in BuildServiceReqFilter.
    /// </summary>
    public enum TreatmentTypeFilter
    {
        /// <summary>Examination (HIS_TREATMENT_TYPE.ID__KHAM).</summary>
        Exam = 1,
        /// <summary>Inpatient treatment (HIS_TREATMENT_TYPE.ID__DTNOITRU).</summary>
        InPatient = 2,
        /// <summary>Outpatient treatment (HIS_TREATMENT_TYPE.ID__DTNGOAITRU).</summary>
        OutPatient = 3
    }

    /// <summary>
    /// HIS_SERVICE_REQ.EXAM_END_TYPE: how the examination ended ("TT xu tri"), values used by the old screen.
    /// </summary>
    public enum ExamEndType
    {
        /// <summary>Examination in another room ("Kham them").</summary>
        AddExam = 1,
        /// <summary>Hospitalized ("Nhap vien").</summary>
        Hospitalize = 2,
        /// <summary>Treatment ended at the examination ("Ket thuc dieu tri").</summary>
        EndTreatment = 3,
        /// <summary>Examination ended ("Ket thuc kham").</summary>
        EndExam = 4
    }

    /// <summary>
    /// Values of the "No vien phi" filter (empty: all).
    /// </summary>
    public enum DebtFilter
    {
        /// <summary>Not in debt (IS_NOT_IN_DEBT = true).</summary>
        NotInDebt = 1,
        /// <summary>In debt (IS_NOT_IN_DEBT = false).</summary>
        InDebt = 2
    }

    /// <summary>
    /// Values of the "Da ke don CLS" filter (empty: all).
    /// </summary>
    public enum SubclinicalPresFilter
    {
        /// <summary>Medicines / materials of the paraclinical services not fully prescribed (IS_ENOUGH_SUBCLINICAL_PRES = false).</summary>
        NotEnough = 1,
        /// <summary>Fully prescribed (IS_ENOUGH_SUBCLINICAL_PRES = true).</summary>
        Enough = 2
    }

    /// <summary>Icon of the service chip: barcode of the accession number, print of the service form.</summary>
    public enum ServiceChipAction
    {
        /// <summary>No icon.</summary>
        None = 0,
        /// <summary>Barcode of the accession number.</summary>
        Barcode = 1,
        /// <summary>Print of the service form (Mps000503).</summary>
        Print = 2
    }
}
