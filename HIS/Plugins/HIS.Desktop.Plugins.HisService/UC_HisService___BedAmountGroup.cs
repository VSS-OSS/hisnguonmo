using DevExpress.XtraEditors.Controls;
using HIS.Desktop.Plugins.HisService.ADO;
using Inventec.Common.Controls.EditorLoader;
using Inventec.Desktop.Common.LanguageManager;
using System;
using System.Collections.Generic;

namespace HIS.Desktop.Plugins.HisService
{
    /// <summary>
    /// TK-609: combobox "Nhóm dv" (HIS_SERVICE.BED_AMOUNT_GROUP), only for bed services
    /// </summary>
    public partial class UC_HisService
    {
        /// <summary>Smallest value of HIS_SERVICE.BED_AMOUNT_GROUP</summary>
        private const long BED_AMOUNT_GROUP__MIN = 1;
        /// <summary>Largest value of HIS_SERVICE.BED_AMOUNT_GROUP</summary>
        private const long BED_AMOUNT_GROUP__MAX = 3;

        private void InitComboBedAmountGroup()
        {
            try
            {
                string itemFormat = GetLangValue("UC_HisService.cboBedAmountGroup.ItemText");
                if (String.IsNullOrWhiteSpace(itemFormat) || !itemFormat.Contains("{0}"))
                {
                    itemFormat = "{0}";
                }
                List<BedAmountGroupADO> data = new List<BedAmountGroupADO>();
                for (long group = BED_AMOUNT_GROUP__MIN; group <= BED_AMOUNT_GROUP__MAX; group++)
                {
                    data.Add(new BedAmountGroupADO(group, String.Format(itemFormat, group)));
                }
                List<ColumnInfo> columnInfos = new List<ColumnInfo>();
                columnInfos.Add(new ColumnInfo("NAME", "", 100, 1));
                ControlEditorADO controlEditorADO = new ControlEditorADO("NAME", "ID", columnInfos, false, 100);
                ControlEditorLoader.Load(cboBedAmountGroup, data, controlEditorADO);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        private void SetCaptionBedAmountGroup()
        {
            try
            {
                this.lciBedAmountGroup.Text = GetLangValue("UC_HisService.lciBedAmountGroup.Text");
                this.lciBedAmountGroup.OptionsToolTip.ToolTip = GetLangValue("UC_HisService.lciBedAmountGroup.ToolTip");
                this.cboBedAmountGroup.ToolTip = this.lciBedAmountGroup.OptionsToolTip.ToolTip;
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        /// <summary>
        /// Enable "Nhóm dv" only for bed services; other types are disabled and cleared
        /// </summary>
        private void SetEnableBedAmountGroup(long? serviceTypeId)
        {
            try
            {
                bool isBed = serviceTypeId.HasValue && serviceTypeId.Value == IMSys.DbConfig.HIS_RS.HIS_SERVICE_TYPE.ID__G;
                cboBedAmountGroup.Enabled = isBed;
                if (!isBed)
                {
                    cboBedAmountGroup.EditValue = null;
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        private long? GetBedAmountGroup()
        {
            long? result = null;
            try
            {
                if (cboBedAmountGroup.Enabled && cboBedAmountGroup.EditValue != null)
                {
                    long value = Inventec.Common.TypeConvert.Parse.ToInt64(cboBedAmountGroup.EditValue.ToString());
                    if (value >= BED_AMOUNT_GROUP__MIN && value <= BED_AMOUNT_GROUP__MAX)
                    {
                        result = value;
                    }
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
            return result;
        }

        private void cboBedAmountGroup_ButtonClick(object sender, ButtonPressedEventArgs e)
        {
            try
            {
                if (e.Button.Kind == ButtonPredefines.Delete)
                {
                    cboBedAmountGroup.EditValue = null;
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }

        private string GetLangValue(string key)
        {
            string result = "";
            try
            {
                result = Inventec.Common.Resource.Get.Value(key, Resources.ResourceLanguageManager.LanguageResource, LanguageManager.GetCulture());
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
            return result;
        }
    }
}
