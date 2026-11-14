using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DevExpress.XtraBars.Ribbon;
using DevExpress.XtraBars;
using Inventec.Desktop.Common.Modules.Main;
using Inventec.Common.Logging;
using Inventec.Desktop.Utilities;
using Inventec.Desktop.Core;
using Inventec.Desktop.Common.Modules;
using Inventec.Desktop.LocalStorage.LocalData;
using Inventec.Desktop.Common.LanguageManager;
using Inventec.Common.Adapter;
using Inventec.Core;

namespace Inventec.Desktop.Base
{
    internal class Menu
    {
        public Menu()
        { }

        /// <summary>
        /// Tao du lieu danh sach chuc nang cho phan mem
        /// </summary>
        internal void Init()
        {
            try
            {
                List<Module> listModule = new List<Module>();
                CommonParam param = new CommonParam();
                ACS.SDO.AcsTokenLoginSDO tokenLoginSDOForAuthorize = new ACS.SDO.AcsTokenLoginSDO();
                tokenLoginSDOForAuthorize.LOGIN_NAME = Inventec.UC.Login.Base.ClientTokenManagerStore.ClientTokenManager.GetLoginName();
                tokenLoginSDOForAuthorize.APPLICATION_CODE = GlobalVariables.APPLICATION_CODE;
                ACS.SDO.AcsAuthorizeSDO authorizeSDO = new BackendAdapter(param).Get<ACS.SDO.AcsAuthorizeSDO>(Inventec.Desktop.ApiConsumer.AcsRequestUriStore.ACS_TOKEN__AUTHORIZE, Inventec.Desktop.ApiConsumer.ApiConsumers.AcsConsumer, tokenLoginSDOForAuthorize, param);
                if (authorizeSDO != null
                    && authorizeSDO.ModuleInRoles != null
                    && authorizeSDO.ModuleInRoles.Count > 0
                    )
                {
                    foreach (var mod in authorizeSDO.ModuleInRoles)
                    {
                        if (mod == null)
                        {
                            LogSystem.Debug("Khong xac dinh duoc module duoc cau hinh tren danh muc module tren acs. MODULE_CODE = " + mod.MODULE_LINK + ", APPLICATION_CODE = " + GlobalVariables.APPLICATION_CODE);
                        }
                        else
                        {
                            var parent = GetByCode((mod.PARENT_ID == null ? "" : mod.PARENT_ID.ToString()), authorizeSDO.ModuleInRoles);
                            Module module = new Module(
                                mod.ID.ToString(),
                                mod.MODULE_LINK,
                                mod.MODULE_NAME,
                                (mod.IS_LEAF == IMSys.DbConfig.ACS_RS.ACS_MODULE.IS_LEAF__TRUE),
                                Module.MODULE_TYPE_ID__UC,
                                (mod.MODULE_LINK == ModuleCodeConstant.MODULE_LOG_OUT ? 27 : 0),
                                (int)(mod.NUM_ORDER ?? 0),
                                (parent.ID == 0 ? "" : parent.ID.ToString()),
                                parent.MODULE_NAME,
                                "",
                                0,
                                false,
                                null,
                                null,
                                (mod.IS_VISIBLE == IMSys.DbConfig.ACS_RS.ACS_MODULE.IS_LEAF__TRUE)
                            );
                            listModule.Add(module);
                        }
                    }
                }

                //Module ModuleGroup1 = new Module(ModuleCodeConstant.MODULE_GROUP_COMMON, Inventec.Common.Resource.Get.Value("IVT_LANGUAGE_KEY_FRMMAIN_CAPTION_MODULE_GROUP_COMMON", Inventec.Desktop.Resources.ResourceLanguageManager.LanguageFrmMain, LanguageManager.GetCulture()), true, Module.MODULE_TYPE_ID__UC, 0, 1, "", "", "", 0, false, null, null, true);
                //Module ModuleGroup2 = new Module(ModuleCodeConstant.MODULE_GROUP_SYSTEM, Inventec.Common.Resource.Get.Value("IVT_LANGUAGE_KEY_FRMMAIN_CAPTION_MODULE_GROUP_SYSTEM", Inventec.Desktop.Resources.ResourceLanguageManager.LanguageFrmMain, LanguageManager.GetCulture()), true, Module.MODULE_TYPE_ID__UC, 0, 6, "", "", "", 0, false, null, null, true);
                //Module ModuleGroup6 = new Module(ModuleCodeConstant.MODULE_GROUP_REPORT, Inventec.Common.Resource.Get.Value("IVT_LANGUAGE_KEY_FRMMAIN_CAPTION_MODULE_GROUP_REPORT", Inventec.Desktop.Resources.ResourceLanguageManager.LanguageFrmMain, LanguageManager.GetCulture()), true, Module.MODULE_TYPE_ID__UC, 0, 5, "", "", "", 0, false, null, null, true);

                //Module ModuleItem1 = new Module(ModuleCodeConstant.MODULE_WORKING_TABLE, Inventec.Common.Resource.Get.Value("IVT_LANGUAGE_KEY_FRMMAIN_CAPTION_MODULE_WORKING_TABLE", Inventec.Desktop.Resources.ResourceLanguageManager.LanguageFrmMain, LanguageManager.GetCulture()), true, Module.MODULE_TYPE_ID__UC, 0, 1, ModuleCodeConstant.MODULE_GROUP_COMMON, "A", "", 0, false, null, null, true);

                //Module ModuleItem2 = new Module(ModuleCodeConstant.MODULE_REPORT_TYPE_LIST, Inventec.Common.Resource.Get.Value("IVT_LANGUAGE_KEY_FRMMAIN_CAPTION_MODULE_REPORT_TYPE_LIST", Inventec.Desktop.Resources.ResourceLanguageManager.LanguageFrmMain, LanguageManager.GetCulture()), true, Module.MODULE_TYPE_ID__UC, 14, 3, ModuleCodeConstant.MODULE_GROUP_COMMON, "E", "", 0, false, null, null, true);
                //Module ModuleItem3 = new Module(ModuleCodeConstant.MODULE_REPORT_LIST, Inventec.Common.Resource.Get.Value("IVT_LANGUAGE_KEY_FRMMAIN_CAPTION_MODULE_REPORT_LIST", Inventec.Desktop.Resources.ResourceLanguageManager.LanguageFrmMain, LanguageManager.GetCulture()), true, Module.MODULE_TYPE_ID__UC, 14, 3, ModuleCodeConstant.MODULE_GROUP_COMMON, "E", "", 0, false, null, null, true);

                //Module ModuleItem4 = new Module(ModuleCodeConstant.MODULE_REPORT_CREATE, Inventec.Common.Resource.Get.Value("IVT_LANGUAGE_KEY_FRMMAIN_CAPTION_MODULE_REPORT_CREATE", Inventec.Desktop.Resources.ResourceLanguageManager.LanguageFrmMain, LanguageManager.GetCulture()), true, Module.MODULE_TYPE_ID__FORM, 13, 2, ModuleCodeConstant.MODULE_GROUP_REPORT, "A", "", 0, false, null, null, false);
                //Module ModuleItem4a = new Module(ModuleCodeConstant.MODULE_REPORT_TYPE_LIST, Inventec.Common.Resource.Get.Value("IVT_LANGUAGE_KEY_FRMMAIN_CAPTION_MODULE_REPORT_TYPE_LIST", Inventec.Desktop.Resources.ResourceLanguageManager.LanguageFrmMain, LanguageManager.GetCulture()), true, Module.MODULE_TYPE_ID__UC, 15, 3, ModuleCodeConstant.MODULE_GROUP_REPORT, "A", "", 0, false, null, null, true);
                //Module ModuleItem5 = new Module(ModuleCodeConstant.MODULE_REPORT_LIST, Inventec.Common.Resource.Get.Value("IVT_LANGUAGE_KEY_FRMMAIN_CAPTION_MODULE_REPORT_LIST", Inventec.Desktop.Resources.ResourceLanguageManager.LanguageFrmMain, LanguageManager.GetCulture()), true, Module.MODULE_TYPE_ID__UC, 14, 4, ModuleCodeConstant.MODULE_GROUP_REPORT, "A", "", 0, false, null, null, true);

                //Module ModuleItem6 = new Module(ModuleCodeConstant.MODULE_CHANGE_PASSWORD, Inventec.Common.Resource.Get.Value("IVT_LANGUAGE_KEY_FRMMAIN_CAPTION_MODULE_CHANGE_PASS", Inventec.Desktop.Resources.ResourceLanguageManager.LanguageFrmMain, LanguageManager.GetCulture()), true, Module.MODULE_TYPE_ID__FORM, 51, 1, ModuleCodeConstant.MODULE_GROUP_SYSTEM, "A", "", 0, false, null, null, true);
                //Module ModuleItem7 = new Module(ModuleCodeConstant.MODULE_CHANGE_LOG, Inventec.Common.Resource.Get.Value("IVT_LANGUAGE_KEY_FRMMAIN_CAPTION_MODULE_CHANGE_LOG", Inventec.Desktop.Resources.ResourceLanguageManager.LanguageFrmMain, LanguageManager.GetCulture()), true, Module.MODULE_TYPE_ID__UC, 40, 2, ModuleCodeConstant.MODULE_GROUP_SYSTEM, "A", "", 0, false, null, null, true);
                //Module ModuleItem8 = new Module(ModuleCodeConstant.MODULE_CONFIG_APPLICATION, Inventec.Common.Resource.Get.Value("IVT_LANGUAGE_KEY_FRMMAIN_CAPTION_MODULE_CONFIG_APPLICATION", Inventec.Desktop.Resources.ResourceLanguageManager.LanguageFrmMain, LanguageManager.GetCulture()), true, Module.MODULE_TYPE_ID__UC, 8, 3, ModuleCodeConstant.MODULE_GROUP_SYSTEM, "A", "", 0, false, null, null, true);
                //Module ModuleItem9 = new Module(ModuleCodeConstant.MODULE_LOG_OUT, Inventec.Common.Resource.Get.Value("IVT_LANGUAGE_KEY_FRMMAIN_CAPTION_MODULE_LOG_OUT", Inventec.Desktop.Resources.ResourceLanguageManager.LanguageFrmMain, LanguageManager.GetCulture()), true, Module.MODULE_TYPE_ID__UC, 27, 5, ModuleCodeConstant.MODULE_GROUP_SYSTEM, "A", "", 0, false, null, null, true);
                //Module ModuleItem10 = new Module(ModuleCodeConstant.MODULE_PLUGIN_VERSION, Inventec.Common.Resource.Get.Value("IVT_LANGUAGE_KEY_FRMMAIN_CAPTION_MODULE_PLUGIN", Inventec.Desktop.Resources.ResourceLanguageManager.LanguageFrmMain, LanguageManager.GetCulture()), true, Module.MODULE_TYPE_ID__FORM, 35, 4, ModuleCodeConstant.MODULE_GROUP_SYSTEM, "A", "", 0, false, null, null, true);

                var plugins = Platform.PluginManager.Plugins;
                if (plugins != null && plugins.Count > 0)
                {
                    foreach (var item in plugins)
                    {
                        if (item.Extensions != null && item.Extensions.Count > 0)
                        {
                            foreach (var itemExt in item.Extensions)
                            {
                                var mds = listModule.Where(o => o.ModuleLink == itemExt.Code).ToList();
                                if (mds != null && mds.Count > 0)
                                {
                                    foreach (var md in mds)
                                    {
                                        md.ExtensionInfo = itemExt;
                                        md.IsPlugin = true;
                                        md.PluginInfo = item;

                                        md.ImageIndex = itemExt.Imageindex;
                                        md.ModuleTypeId = itemExt.ModuleType;
                                        md.PageGroupName = itemExt.GroupName;

                                        ToolSetActionComponent ivComponent = new ToolSetActionComponent(itemExt);
                                        md.ExtensionInfo.ToolSet = ivComponent.ToolSet;
                                    }
                                }
                            }
                        }
                    }
                }

                //listModule = listModule.Where(o => o.IsPlugin).ToList();

                //Neu da chon phong thi se chi hien thi danh sach menu tuong ung voi loai phong da chon
                listModule = listModule.OrderBy(o => o.ParentCode).ThenBy(o => o.NumberOrder).ThenBy(o => o.PageGroupName).ToList();
                GlobalVariables.currentModuleRaws = new List<Module>();
                GlobalVariables.currentModuleRaws.AddRange(listModule);
                var listModuleDefault = ModuleManager.GenerateListTree(listModule);
                ModuleManager.SetListTreeToSession(listModuleDefault);
                GlobalVariables.currentModules = new List<Module>();
                GlobalVariables.currentModules.AddRange(listModuleDefault);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
        }

        ACS.EFMODEL.DataModels.V_ACS_MODULE GetByCode(string moduleCode, List<ACS.EFMODEL.DataModels.V_ACS_MODULE> listModule)
        {
            try
            {
                if (!String.IsNullOrEmpty(moduleCode))
                {
                    return listModule.SingleOrDefault(o => o.ID.ToString() == moduleCode);
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
            return new ACS.EFMODEL.DataModels.V_ACS_MODULE();
        }

        /// <summary>
        /// Generate tu dong top menu theo loai phong
        /// </summary>
        /// <param name="ribbonMain"></param>
        internal void GenerateMenu(DevExpress.XtraBars.Ribbon.RibbonControl ribbonMain)
        {
            try
            {
                if (GlobalVariables.currentModules != null && GlobalVariables.currentModules.Count > 0 && ribbonMain != null)
                {
                    ribbonMain.Pages.Clear();
                    ribbonMain.Update();

                    var currentModules = GlobalVariables.currentModules.Where(o => o.Visible).ToList();

                    foreach (var item in currentModules)
                    {
                        if (item.Visible)
                        {
                            // Create a Ribbon page.
                            RibbonPage commonPage = new RibbonPage(item.text);
                            // Create a Ribbon page group.

                            var groupPages = item.Children.GroupBy(s => (s.PageGroupName), (g, exps) => new { Key = g, Data = exps }).ToList();
                            if (groupPages != null && groupPages.Count > 0)
                            {
                                foreach (var gp in groupPages)
                                {
                                    var group = item.Children.FirstOrDefault(o => o.PageGroupName == gp.Key && o.Visible);
                                    if (group != null)
                                    {
                                        RibbonPageGroup group1 = new RibbonPageGroup(group.PageGroupCaption);

                                        // Create a button item using the CreateButton method.
                                        // The created item is automatically added to the item collection of the RibbonControl.
                                        var itemChil = item.Children.Where(o => o.PageGroupName == group.PageGroupName && o.Visible).ToList();
                                        if (itemChil != null && itemChil.Count > 0)
                                        {
                                            foreach (var child in itemChil)
                                            {
                                                BarButtonItem itemWorkingTable = ribbonMain.Items.CreateButton(child.text);
                                                itemWorkingTable.LargeImageIndex = child.ImageIndex;
                                                itemWorkingTable.Name = child.ModuleLink;
                                                itemWorkingTable.Tag = child;
                                                //itemWorkingTable.ShortCut
                                                itemWorkingTable.ItemClick += new ItemClickEventHandler(ButtonMenuProcessor.MenuItemClick);
                                                group1.ItemLinks.Add(itemWorkingTable);
                                            }
                                        }
                                        commonPage.Groups.Add(group1);
                                    }
                                }
                                ribbonMain.Pages.Add(commonPage);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
        }
    }
}
