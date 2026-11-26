using HIS.Desktop.Plugins.Library.PrintTreatmentFinish;
using MOS.EFMODEL.DataModels;
using System;

namespace HIS.Desktop.Plugins.TreatmentOutPaper.TreatmentOutPaper
{
    public partial class frmTreatmentOutPaper
    {
        /// <summary>Print type code of the discharge paper template.</summary>
        private const string PRINT_TYPE_CODE__GIAY_RA_VIEN = "Mps000008";

        /// <summary>
        /// Print Mps000008 through the shared library. The library re-loads the treatment from the server,
        /// so the separate paper values are applied through OverrideTreatmentForMps000008 on that fresh copy
        /// (print only, nothing is saved to HIS_TREATMENT). CLINICAL_NOTE / SUBCLINICAL_RESULT are not
        /// printed: the Mps000008 template has no field for them.
        /// </summary>
        private void PrintOutPaper()
        {
            try
            {
                string treatmentMethod = GetText(txtTreatmentMethod);
                string advise = GetText(txtAdvise);
                string surgery = GetText(txtSurgery);

                long? roomId = this.currentModule != null ? (long?)this.currentModule.RoomId : null;
                // Same call as TreatmentFinish (FormTreatmentFinish_Print.cs): pass the loaded treatment object.
                // The library loads treatment and patient on parallel threads; with only the treatment id the
                // patient thread finds no treatment yet and prints an empty patient (no name, gender, age...).
                PrintTreatmentFinishProcessor processor = new PrintTreatmentFinishProcessor(this.currentTreatment, roomId);
                processor.OverrideTreatmentForMps000008 = (HIS_TREATMENT treatment) =>
                {
                    treatment.TREATMENT_METHOD = treatmentMethod;
                    treatment.ADVISE = advise;
                    treatment.SURGERY = surgery;
                };
                processor.Print(PRINT_TYPE_CODE__GIAY_RA_VIEN, false);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }
    }
}
