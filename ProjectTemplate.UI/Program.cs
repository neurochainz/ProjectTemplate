using DevExpress.LookAndFeel;
using DevExpress.Utils.Taskbar;
using DevExpress.XtraEditors;
using ProjectTemplate.UI.Properties;
using ProjectTemplate.UI.Views.Main;
using System;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Forms;

namespace ProjectTemplate.UI
{
    internal static class Program
    {
        private static Mutex _appMutex;

        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            SetDpiScaling();

            // Set up global exception handlers before any UI operations
            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
            Application.ThreadException += Application_ThreadException;
            AppDomain.CurrentDomain.UnhandledException += CurrentDomain_UnhandledException;

            string appGuid = GetApplicationGuid();
            _appMutex = new Mutex(true, $"{{{appGuid}}}", out var createdNew);
            if (!createdNew)
            {
                XtraMessageBox.Show("Another instance is already running.", "Multi-Instance Detected", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                Application.Exit();
                return;
            }

            try
            {
                DevExpress.UserSkins.BonusSkins.Register();
                DevExpress.Skins.SkinManager.EnableFormSkins();

                TaskbarAssistant.Default.Initialize();
                //HelperApplication.InitDefaultStyle();
                Application.EnableVisualStyles();
                Application.SetCompatibleTextRenderingDefault(false);
                UserLookAndFeel.Default.SetSkinStyle(Settings.Default.ApplicationSkinName, Settings.Default.ApplicationPalette);


                Thread.CurrentThread.Name = "ThreadMain";
                Application.Run(new MainForm());
            }
            catch (Exception ex)
            {
                HandleCriticalError(ex);
            }
            finally
            {
                GC.KeepAlive(_appMutex); // Prevent premature disposal
            }
        }

        private static void Application_ThreadException(object sender, ThreadExceptionEventArgs e)
        {
            SafeShowMessageBox(e.Exception.Message, @"Unhandled Thread Exception", MessageBoxButtons.OK, MessageBoxIcon.Error);
            NotificationException(e.Exception);
        }

        private static void CurrentDomain_UnhandledException(object sender, UnhandledExceptionEventArgs e)
        {
            var exception = e.ExceptionObject as Exception;
            SafeShowMessageBox(exception?.Message ?? "Unknown error occurred", @"Unhandled UI Exception", MessageBoxButtons.OK, MessageBoxIcon.Error);
            NotificationException(exception);
        }

        private static void SetDpiScaling()
        {
            if (!SystemInformation.TerminalServerSession && Screen.AllScreens.Length > 1)
            {
                WindowsFormsSettings.SetPerMonitorDpiAware();
            }
            else
            {
                WindowsFormsSettings.SetDPIAware();
            }
        }

        /// <summary>
        /// Thread-safe method to show message boxes that can be called from any thread
        /// </summary>
        private static void SafeShowMessageBox(string message, string caption = "Error", MessageBoxButtons buttons = MessageBoxButtons.OK, MessageBoxIcon icon = MessageBoxIcon.Error)
        {
            try
            {
                if (Application.OpenForms.Count > 0 && Application.OpenForms[0] != null)
                {
                    var mainForm = Application.OpenForms[0];
                    if (mainForm.InvokeRequired)
                    {
                        mainForm.Invoke(new Action(() =>
                        {
                            XtraMessageBox.Show(message, caption, buttons, icon);
                        }));
                    }
                    else
                    {
                        XtraMessageBox.Show(message, caption, buttons, icon);
                    }
                }
                else
                {
                    // Fallback to standard MessageBox if no forms are available
                    MessageBox.Show(message, caption, buttons, icon);
                }
            }
            catch (Exception ex)
            {
                // Last resort: use standard MessageBox
                try
                {
                    MessageBox.Show($@"Error displaying message: {ex.Message}
										Original message: {message}",
                        @"Critical Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                catch
                {
                    // If even this fails, write to debug output
                    System.Diagnostics.Debug.WriteLine($"Critical error: {ex.Message}, Original: {message}");
                }
            }
        }

        private static void NotificationException(Exception e)
        {
            if (e == null) return;

            (new Thread(() =>
            {
                try
                {
                    //_logger.Error(string.Concat("Program Main Error: ", e.Message, 
                    //    Environment.NewLine, "StackTrace: ", e.StackTrace));
                }
                catch (Exception)
                {
                    // ignored
                }
            })).Start();
        }

        private static void HandleCriticalError(Exception ex)
        {
            XtraMessageBox.Show(
                $"Program Main Error: {ex.Message}{Environment.NewLine}StackTrace: {ex.StackTrace}",
                "Critical Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error
            );

            NotificationException(ex);
            Application.Exit();
        }

        private static string GetApplicationGuid()
        {
            object[] attributes = Assembly.GetEntryAssembly()?.GetCustomAttributes(typeof(GuidAttribute), false);
            if (attributes != null && attributes.Length > 0)
                return ((GuidAttribute)attributes[0]).Value;

            // Fallback: use assembly name or version
            return Assembly.GetEntryAssembly()?.GetName().Name;
        }
    }
}
