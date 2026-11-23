using HIS.Desktop.Plugins.TreatmentOutPaper.TreatmentOutPaper;
using Inventec.Core;
using Inventec.Desktop.Common.Modules;
using Inventec.Desktop.Core;
using System;

namespace HIS.Desktop.Plugins.TreatmentOutPaper
{
    /// <summary>
    /// Separate discharge paper (task 57943): edit / save / print a discharge paper stored in
    /// HIS_TREATMENT_OUT_PAPER without touching HIS_TREATMENT, so XML130 and treatment finish are not affected.
    /// Args: long treatmentId (required), Module.
    /// </summary>
    [ExtensionOf(typeof(DesktopRootExtensionPoint),
        "HIS.Desktop.Plugins.TreatmentOutPaper",
        "Giấy ra viện",
        "Bussiness",
        4,
        "newitem_32x32.png",
        "A",
        Module.MODULE_TYPE_ID__FORM,
        true,
        true)]
    public class TreatmentOutPaperProcessor : ModuleBase, IDesktopRoot
    {
        CommonParam param;

        public TreatmentOutPaperProcessor()
        {
            param = new CommonParam();
        }

        public TreatmentOutPaperProcessor(CommonParam paramBusiness)
        {
            param = (paramBusiness != null ? paramBusiness : new CommonParam());
        }

        object IDesktopRoot.Run(object[] args)
        {
            object result = null;
            try
            {
                ITreatmentOutPaper behavior = TreatmentOutPaperFactory.MakeIControl(param, args);
                result = behavior != null ? behavior.Run() : null;
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                result = null;
            }
            return result;
        }

        public override bool IsEnable()
        {
            return true;
        }
    }
}
