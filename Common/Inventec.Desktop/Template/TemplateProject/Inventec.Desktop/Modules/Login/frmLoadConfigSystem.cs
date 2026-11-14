using Inventec.Common.Logging;
using System;
using System.Windows.Forms;

namespace Inventec.Desktop.Common.Modules.Login
{
    public partial class frmLoadConfigSystem : DevExpress.XtraEditors.XtraForm
    {
        private Inventec.UC.Loading.MainLoginLoading LoadingMain = new Inventec.UC.Loading.MainLoginLoading();

        private UserControl UCLoading;

        public frmLoadConfigSystem()
        {
            InitializeComponent();

            UCLoading = LoadingMain.Init(Inventec.UC.Loading.MainLoginLoading.TEMPLATE1);
            this.Controls.Add(UCLoading);
            SetDelegate();
        }

        private void SetDelegate()
        {
            try
            {
                LoadingMain.SetDelegateDoWorker(UCLoading, DoWork);
                LoadingMain.SetDelegateRunWorkerCompleted(UCLoading, RunWorkerCompleted);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }

        private void DoWork()
        {
            try
            {
                Inventec.Desktop.LocalStorage.ConfigApplication.Load.Init();

                //var ethnic = BackendDataWorker.Get<SDA.EFMODEL.DataModels.SDA_ETHNIC>();
                int i = 0;
                //for (i = 1; (i <= 5); i++)
                //{
                //    LoadingMain.SetReportProgress(UCLoading, i);
                //}
                //System.Threading.Thread.Sleep(100);
                //for (; (i <= 6); i++)
                //{
                //    LoadingMain.SetReportProgress(UCLoading, i);
                //}
                //System.Threading.Thread.Sleep(100);
                //var reportTemplates = BackendDataWorker.Get<SAR.EFMODEL.DataModels.SAR_REPORT_TEMPLATE>();
                //for (; (i <= 10); i++)
                //{
                //    LoadingMain.SetReportProgress(UCLoading, i);
                //}
                //System.Threading.Thread.Sleep(100);
                //var reportTypes = BackendDataWorker.Get<SAR.EFMODEL.DataModels.SAR_REPORT_TYPE>();
                //for (; (i <= 11); i++)
                //{
                //    LoadingMain.SetReportProgress(UCLoading, i);
                //}
                //System.Threading.Thread.Sleep(100);
                //var groups = BackendDataWorker.Get<SDA.EFMODEL.DataModels.SDA_GROUP>();
                //for (; (i <= 12); i++)
                //{
                //    LoadingMain.SetReportProgress(UCLoading, i);
                //}
                //System.Threading.Thread.Sleep(100);
                //var provinces = BackendDataWorker.Get<SDA.EFMODEL.DataModels.V_SDA_PROVINCE>();
                //for (; (i <= 21); i++)
                //{
                //    LoadingMain.SetReportProgress(UCLoading, i);
                //}
                //System.Threading.Thread.Sleep(100);
                //var districts = BackendDataWorker.Get<SDA.EFMODEL.DataModels.V_SDA_DISTRICT>();
                //for (; (i <= 22); i++)
                //{
                //    LoadingMain.SetReportProgress(UCLoading, i);
                //}
                //System.Threading.Thread.Sleep(100);
                //var communes = BackendDataWorker.Get<SDA.EFMODEL.DataModels.V_SDA_COMMUNE>();
                //for (; (i <= 23); i++)
                //{
                //    LoadingMain.SetReportProgress(UCLoading, i);
                //}
                //System.Threading.Thread.Sleep(100);
                //for (; (i <= 38); i++)
                //{
                //    LoadingMain.SetReportProgress(UCLoading, i);
                //}
                //System.Threading.Thread.Sleep(100);
                //var nationals = BackendDataWorker.Get<SDA.EFMODEL.DataModels.SDA_NATIONAL>();
                //for (; (i <= 42); i++)
                //{
                //    LoadingMain.SetReportProgress(UCLoading, i);
                //}
                System.Threading.Thread.Sleep(100);
                InitOtherReferenceConstant();
                for (; (i <= 96); i++)
                {
                    LoadingMain.SetReportProgress(UCLoading, i);
                }
                System.Threading.Thread.Sleep(100);
                //Doc du lieu SdaConfig key, khoi tao gia tri cac bien cau hinh tuong ung voi cac key do
                InitGlobalVariableInRam();
                for (; (i < 100); i++)
                {
                    LoadingMain.SetReportProgress(UCLoading, i);
                }
            }
            catch (Exception ex)
            {
                LogSystem.Warn(ex);
            }
        }

        private void RunWorkerCompleted()
        {
            try
            {
                this.Close();
            }
            catch (Exception ex)
            {
                LogSystem.Warn(ex);
            }
        }

        /// <summary>
        /// Doc du lieu cau hinh sdaconfig va thuc hien truy van lay du lieu va luu cac bien cau hinh vao ram
        /// </summary>
        private void InitGlobalVariableInRam()
        {
            try
            {
                if (Inventec.Common.LocalStorage.SdaConfig.ConfigLoader.dictionaryConfig == null || Inventec.Common.LocalStorage.SdaConfig.ConfigLoader.dictionaryConfig.Count == 0)
                {
                    Inventec.Common.LocalStorage.SdaConfig.ConfigLoader.Refresh();
                }
            }
            catch (Exception ex)
            {
                LogSystem.Warn(ex);
            }
        }

        private void InitOtherReferenceConstant()
        {
            try
            {               
                ////MPS constant
                //MPS.PrintConfig.PrintTypes = DataWorker.Get<SAR.EFMODEL.DataModels.SAR_PRINT_TYPE>();
                //MPS.PrintValue.OrganizationName = Inventec.Common.LocalStorage.SdaConfig.SdaConfigs.Get<string>("HIS.ASSIGN_SERVICE_REQUEST__OBLIGATE_ICD");
                //MPS.PrintValue.ParentOrganizationName = Inventec.Common.LocalStorage.SdaConfig.SdaConfigs.Get<string>(Inventec.Common.LocalStorage.SdaConfig.ConfigKeys.MOS__PARENT_ORGANIZATION_NAME);

                //Inventec.Common.RichEditor.Base.FileLocalStore.Rootpath = PrintStoreLocation.PrintTemplatePath;

                ////Create report constant
                //His.UC.CreateReport.CreateReportConfig.Language = LanguageManager.LanguageManager.GetLanguage();
                //His.UC.CreateReport.CreateReportConfig.LoginName = Inventec.UC.Login.Base.ClientTokenManagerStore.ClientTokenManager.GetLoginName();
                //His.UC.CreateReport.CreateReportConfig.UserName = Inventec.UC.Login.Base.ClientTokenManagerStore.ClientTokenManager.GetUserName();
                //His.UC.CreateReport.CreateReportConfig.ReportTypes = BackendDataWorker.Get<SAR.EFMODEL.DataModels.SAR_REPORT_TYPE>();
                //His.UC.CreateReport.CreateReportConfig.ReportTemplates = BackendDataWorker.Get<SAR.EFMODEL.DataModels.SAR_REPORT_TEMPLATE>();
                //His.UC.CreateReport.CreateReportConfig.FormFields = BackendDataWorker.Get<SAR.EFMODEL.DataModels.SAR_FORM_FIELD>();
                //His.UC.CreateReport.CreateReportConfig.RetyFofis = BackendDataWorker.Get<SAR.EFMODEL.DataModels.V_SAR_RETY_FOFI>();

                //HIS.UC.FormType.FormTypeConfig.AcsUsers = BackendDataWorker.Get<ACS.EFMODEL.DataModels.ACS_USER>();
                //HIS.UC.FormType.FormTypeConfig.FormFields = BackendDataWorker.Get<SAR.EFMODEL.DataModels.SAR_FORM_FIELD>();
                //HIS.UC.FormType.FormTypeConfig.Language = LanguageManager.LanguageManager.GetLanguage();
                ////Event log
                //CommonParam param = new CommonParam();
                ////Goi api kiem tra token server
                //var tokenData = Inventec.UC.Login.Base.ClientTokenManagerStore.ClientTokenManager.Init(param);
                //His.EventLog.Logger.InitConsumer(GlobalVariables.APPLICATION_CODE, tokenData.TokenCode);
            }
            catch (Exception ex)
            {
                LogSystem.Warn(ex);
            }
        }

        private void frmLoadConfigSystem_Load(object sender, EventArgs e)
        {
            try
            {
                LoadingMain.StartRunWorker(UCLoading);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }

    }
}