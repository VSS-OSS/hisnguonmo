using HIS.Desktop.ApiConsumer;
using Inventec.Common.Adapter;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.Filter;
using System;
using System.Collections.Generic;
using System.Linq;

namespace HIS.Desktop.Plugins.TreatmentFinish
{
    public partial class FormTreatmentFinish
    {
        /// <summary>
        /// Task 57943: when the separate discharge paper (HIS_TREATMENT_OUT_PAPER) was created before the
        /// treatment is finished, use it as default values of the 5 matching fields.
        /// Only applies when the treatment is not finished yet (IS_PAUSE != 1) and the treatment's own column
        /// is still empty, so finished / temporarily saved data is never replaced. Nothing is saved here:
        /// the user still reviews and saves with the normal finish flow.
        /// </summary>
        private void PrefillFromOutPaper()
        {
            try
            {
                if (this.currentHisTreatment == null || this.currentHisTreatment.ID <= 0) return;
                if (this.currentHisTreatment.IS_PAUSE == IMSys.DbConfig.HIS_RS.COMMON.IS_ACTIVE__TRUE) return;

                HisTreatmentOutPaperFilter filter = new HisTreatmentOutPaperFilter();
                filter.TREATMENT_ID = this.currentHisTreatment.ID;
                List<HIS_TREATMENT_OUT_PAPER> papers = new BackendAdapter(new CommonParam()).Get<List<HIS_TREATMENT_OUT_PAPER>>(
                    "api/HisTreatmentOutPaper/Get", ApiConsumers.MosConsumer, filter, null);
                HIS_TREATMENT_OUT_PAPER paper = papers != null ? papers.FirstOrDefault() : null;
                if (paper == null) return;

                if (String.IsNullOrWhiteSpace(this.currentHisTreatment.TREATMENT_METHOD) && !String.IsNullOrWhiteSpace(paper.TREATMENT_METHOD))
                    txtMethod.Text = paper.TREATMENT_METHOD;
                if (String.IsNullOrWhiteSpace(this.currentHisTreatment.ADVISE) && !String.IsNullOrWhiteSpace(paper.ADVISE))
                    txtAdvised.Text = paper.ADVISE;
                if (String.IsNullOrWhiteSpace(this.currentHisTreatment.SURGERY) && !String.IsNullOrWhiteSpace(paper.SURGERY))
                    txtSurgery.Text = paper.SURGERY;

                bool extClinicalNoteEmpty = this.currentTreatmentExt == null || String.IsNullOrWhiteSpace(this.currentTreatmentExt.CLINICAL_NOTE);
                if (extClinicalNoteEmpty && !String.IsNullOrWhiteSpace(paper.CLINICAL_NOTE))
                    txtDauHieuLamSang.Text = paper.CLINICAL_NOTE;
                bool extSubclinicalEmpty = this.currentTreatmentExt == null || String.IsNullOrWhiteSpace(this.currentTreatmentExt.SUBCLINICAL_RESULT);
                if (extSubclinicalEmpty && !String.IsNullOrWhiteSpace(paper.SUBCLINICAL_RESULT))
                    txtKetQuaXetNghiem.Text = paper.SUBCLINICAL_RESULT;
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }
    }
}
