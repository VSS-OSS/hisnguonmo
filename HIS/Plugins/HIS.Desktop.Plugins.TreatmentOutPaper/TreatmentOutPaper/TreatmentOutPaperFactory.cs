using Inventec.Core;
using System;

namespace HIS.Desktop.Plugins.TreatmentOutPaper.TreatmentOutPaper
{
    class TreatmentOutPaperFactory
    {
        internal static ITreatmentOutPaper MakeIControl(CommonParam param, object[] data)
        {
            ITreatmentOutPaper result = null;
            try
            {
                result = new TreatmentOutPaperBehavior(param, data);
                if (result == null) throw new NullReferenceException();
            }
            catch (NullReferenceException ex)
            {
                Inventec.Common.Logging.LogSystem.Error(
                    "Factory không khởi tạo được đối tượng."
                    + (data != null ? data.GetType().ToString() : "")
                    + Inventec.Common.Logging.LogUtil.TraceData(
                        Inventec.Common.Logging.LogUtil.GetMemberName(() => data), data), ex);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
            return result;
        }
    }
}
