using DevExpress.XtraBars;
using ProjectTemplate.UI.Properties;
using System.Windows.Forms;

namespace ProjectTemplate.UI.Views.Main
{
    public partial class MainForm : DevExpress.XtraBars.Ribbon.RibbonForm
    {
        private const string _formName = "MainForm";
        private int _formId;

        private bool _resetMenu;
        private bool _logOut;

        public MainForm()
        {
            InitializeComponent();

            defaultLookAndFeel1.LookAndFeel.SetSkinStyle(Settings.Default.ApplicationSkinName, Settings.Default.ApplicationPalette);
            //LayoutsStyle.LoadLayoutMenu(mainMenu, CurrentUser.UserName, CurrentUser.CompanyName);

            _logOut = true;
        }






        #region Buttons Event Handlers
        private void btnRefresh_ItemClick(object sender, ItemClickEventArgs e)
        {

        }

        private void btnLiveUpdate_ItemClick(object sender, ItemClickEventArgs e)
        {

        }

        private void btnAbout_ItemClick(object sender, ItemClickEventArgs e)
        {

        }

        private void btnResetLayout_ItemClick(object sender, ItemClickEventArgs e)
        {

        }

        private void btnExit_ItemClick(object sender, ItemClickEventArgs e)
        {
            ExitAndClean();
        }

        private void btnEnd_ItemClick(object sender, ItemClickEventArgs e)
        {
            Application.Exit();
        }

        #endregion


        #region CloseForm
        private void ExitAndClean()
        {
            //main form close
            if (_logOut)
            {
                Settings.Default.ApplicationSkinName = defaultLookAndFeel1.LookAndFeel.SkinName;
                Settings.Default.ApplicationPalette = defaultLookAndFeel1.LookAndFeel.ActiveSvgPaletteName;

                Settings.Default.Save();
                Close();
            }
        }

        #endregion
    }
}