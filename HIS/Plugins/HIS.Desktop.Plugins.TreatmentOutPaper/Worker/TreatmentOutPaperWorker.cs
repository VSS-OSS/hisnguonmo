using HIS.Desktop.ApiConsumer;
using Inventec.Common.Adapter;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.Filter;
using MOS.SDO;
using System;
using System.Collections.Generic;
using System.Linq;

namespace HIS.Desktop.Plugins.TreatmentOutPaper.Worker
{
    /// <summary>
    /// Backend calls of the discharge paper screen. The form never calls the API directly.
    /// </summary>
    internal class TreatmentOutPaperWorker
    {
        internal static HIS_TREATMENT GetTreatment(long treatmentId, CommonParam param)
        {
            HIS_TREATMENT result = null;
            try
            {
                HisTreatmentFilter filter = new HisTreatmentFilter();
                filter.ID = treatmentId;
                List<HIS_TREATMENT> data = new BackendAdapter(param).Get<List<HIS_TREATMENT>>(
                    HisRequestUriStore.MOSHIS_TREATMENT_GET, ApiConsumers.MosConsumer, filter, param);
                result = data != null ? data.FirstOrDefault() : null;
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
            return result;
        }

        internal static HIS_TREATMENT_EXT GetTreatmentExt(long treatmentId, CommonParam param)
        {
            HIS_TREATMENT_EXT result = null;
            try
            {
                HisTreatmentExtFilter filter = new HisTreatmentExtFilter();
                filter.TREATMENT_ID = treatmentId;
                List<HIS_TREATMENT_EXT> data = new BackendAdapter(param).Get<List<HIS_TREATMENT_EXT>>(
                    HisRequestUriStore.MOSHIS_TREATMENT_EXT_GET, ApiConsumers.MosConsumer, filter, param);
                result = data != null ? data.FirstOrDefault() : null;
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
            return result;
        }

        /// <summary>Returns null when the treatment has no separate discharge paper yet.</summary>
        internal static HIS_TREATMENT_OUT_PAPER GetOutPaper(long treatmentId, CommonParam param)
        {
            HIS_TREATMENT_OUT_PAPER result = null;
            try
            {
                HisTreatmentOutPaperFilter filter = new HisTreatmentOutPaperFilter();
                filter.TREATMENT_ID = treatmentId;
                List<HIS_TREATMENT_OUT_PAPER> data = new BackendAdapter(param).Get<List<HIS_TREATMENT_OUT_PAPER>>(
                    HisRequestUriStore.MOSHIS_TREATMENT_OUT_PAPER_GET, ApiConsumers.MosConsumer, filter, param);
                result = data != null ? data.FirstOrDefault() : null;
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
            return result;
        }

        internal static HIS_TREATMENT_OUT_PAPER Save(HisTreatmentOutPaperSDO sdo, CommonParam param)
        {
            HIS_TREATMENT_OUT_PAPER result = null;
            try
            {
                Inventec.Common.Logging.LogSystem.Debug(
                    Inventec.Common.Logging.LogUtil.TraceData(
                        Inventec.Common.Logging.LogUtil.GetMemberName(() => sdo), sdo));
                result = new BackendAdapter(param).Post<HIS_TREATMENT_OUT_PAPER>(
                    HisRequestUriStore.MOSHIS_TREATMENT_OUT_PAPER_SAVE, ApiConsumers.MosConsumer, sdo, param);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
            return result;
        }
    }
}
