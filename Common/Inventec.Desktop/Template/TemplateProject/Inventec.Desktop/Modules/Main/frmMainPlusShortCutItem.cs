using DevExpress.XtraBars;
using DevExpress.XtraBars.Ribbon;
using DevExpress.XtraEditors;
using DevExpress.XtraTab;
using Inventec.Desktop.Base;
using Inventec.Common.Logging;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Inventec.Desktop.LocalStorage.LocalData;
using Inventec.Desktop.Core.Actions;
using Inventec.Desktop.Controls.Session;
using System.Reflection;

namespace Inventec.Desktop.Common.Modules.Main
{
    public partial class frmMain : DevExpress.XtraBars.Ribbon.RibbonForm
    {
        System.Windows.Forms.Control GetControlByName(string controlName)
        {
            foreach (System.Windows.Forms.Control c in this.Controls)
            {
                if (c.Name == controlName)
                    return c;
                var childControl = c.Controls;
                if (childControl != null && childControl.Count > 0)
                {
                    return SearchControlByNameForAll(childControl, controlName);
                }
            }

            return null;
        }

        System.Windows.Forms.Control SearchControlByNameForAll(System.Windows.Forms.Control.ControlCollection listControl, string controlName)
        {
            foreach (System.Windows.Forms.Control c in listControl)
            {
                if (c.Name == controlName)
                {
                    return c;
                }

                System.Windows.Forms.Control.ControlCollection childControl = c.Controls;

                if (childControl != null && childControl.Count > 0)
                {
                    System.Windows.Forms.Control result = SearchControlByNameForAll(childControl, controlName);
                    if (result != null)
                    {
                        return result;
                    }
                }
            }

            return null;
        }

        private DevExpress.XtraTab.XtraTabControl GetTabPageControlByName(string tabPageControlName, string tabControlDetailName)
        {
            try
            {
                var tabPageControl = GetControlByName(tabPageControlName);
                if (tabPageControl != null && tabPageControl is DevExpress.XtraTab.XtraTabPage)
                {
                    var childControl = tabPageControl.Controls;
                    if (childControl != null && childControl.Count > 0)
                    {
                        System.Windows.Forms.Control ct = SearchControlByNameForAll(childControl, tabControlDetailName);
                        if (ct != null && ct is DevExpress.XtraTab.XtraTabControl)
                        {
                            DevExpress.XtraTab.XtraTabControl tabControl = (DevExpress.XtraTab.XtraTabControl)ct;
                            return tabControl;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                LogSystem.Warn(ex);
            }
            return null;
        }

        /// <summary>
        /// Called to build menus and toolbars.  Override this method to customize menu and toolbar building.
        /// </summary>
        /// <remarks>
        /// The default implementation simply clears and re-creates the toolstrip using methods on the
        /// utility class <see cref="ToolStripBuilder"/>.
        /// </remarks>
        /// <param name="kind"></param>
        /// <param name="toolStrip"></param>
        /// <param name="actionModel"></param>
        protected virtual void BuildToolStrip(List<Module> actionModel)
        {
            try
            {
                var controlInPages = Inventec.Desktop.Controls.Session.SessionManager.GetTabControlMain().SelectedTabPage.Controls;
                if (controlInPages != null && controlInPages.Count > 0)
                {
                    // Toolstrip should only be visible if there are items on it                   
                    new ToolStripBuilder().BuildToolStrip(actionModel, GetCurrentPage, GetCurrentModule);
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
        }

        Control GetCurrentPage()
        {
            try
            {
                var controlInPages = tabControlMain.SelectedTabPage.Controls;
                if (controlInPages != null && controlInPages.Count > 0)
                    return controlInPages[0];
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }

            return null;
        }

        Inventec.Desktop.Common.Modules.Module GetCurrentModule()
        {
            try
            {
                return Desktop.LocalStorage.LocalData.GlobalVariables.CurrentModule;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }

            return null;
        }
    }
}
