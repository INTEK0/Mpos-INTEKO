using System;
using System.Windows.Forms;
using Licence.Services;
using WindowsFormsApp2.Helpers;
using WindowsFormsApp2.Helpers.CacheData;
using WindowsFormsApp2.Helpers.DB;
using WindowsFormsApp2.Helpers.Messages;
using WindowsFormsApp2.Models.Login;
using WindowsFormsApp2.Services;
using WindowsFormsApp2.Validations;

namespace WindowsFormsApp2
{
    public partial class avtorizasiya : DevExpress.XtraBars.FluentDesignSystem.FluentDesignForm
    {
        private readonly LoginSettingsService _loginSettingsService;


        public avtorizasiya()
        {
            InitializeComponent();
            _loginSettingsService = new LoginSettingsService();
            }

        private void avtorizasiya_Load(object sender, EventArgs e)
        {
            LoginSettings settings = _loginSettingsService.Load();
            textEdit1.Text = settings.Username; 
            textEdit2.Text = settings.Password;
            checkEdit1.Checked = settings.RememberMe;

            this.Hide();
            textEdit1.Focus();
            //if (Properties.Settings.Default.SaveMe is true)
            //{
            //    string username = Properties.Settings.Default.Username;
            //    string password = Properties.Settings.Default.Password;
            //    if (!string.IsNullOrWhiteSpace(username) || !string.IsNullOrWhiteSpace(textEdit2.Text))
            //    {
            //        textEdit1.Text = username;
            //        textEdit2.Text = password;
            //        bClose.PerformClick();
            //    }
            //}
        }



        private void textEdit2_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                bLogin_Click(null, new KeyEventArgs(Keys.Enter));

                e.SuppressKeyPress = true;
                e.Handled = true;
            }

            if (e.KeyCode == Keys.Up)
            {
                textEdit1.Select();
            }
        }

        private void textEdit1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                e.Handled = true;
                bLogin_Click(null, new KeyEventArgs(Keys.Enter));

            }
            if (e.KeyCode == Keys.Down)
            {
                textEdit2.Select();
            }
        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {
            string target = "https://www.instagram.com/inteko.az/";
            System.Diagnostics.Process.Start(target);
        }

        private void pictureBox5_Click(object sender, EventArgs e)
        {
            string target = "https://api.whatsapp.com/send?phone=994552062366&text=Sual%20v%C9%99%20t%C9%99klifl%C9%99rinizi%20biz%C9%99%20yaz%C4%B1n";
            System.Diagnostics.Process.Start(target);
        }


        private void lForgetPassword_Click(object sender, EventArgs e)
        {
            PASSWORDEMAIL PE = new PASSWORDEMAIL();
            PE.ShowDialog();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            string target = "https://www.facebook.com/inteko.az/";
            System.Diagnostics.Process.Start(target);
        }

        private void bLogin_Click(object sender, EventArgs e)
        {
            var user = UserValidation.ValidateUser(textEdit1.Text.Trim(), textEdit2.Text.Trim());
            if (user != null)
            {
                Properties.Settings.Default.UserID = user.Id;
                Properties.Settings.Default.Save();

                FormHelpers.Log("Sistemə daxil oldu");
                UserCacheService.User = user;

                LoginSettings settings = new LoginSettings
                {
                    Username = textEdit1.Text.Trim(),
                    Password = textEdit2.Text,
                    RememberMe = checkEdit1.Checked
                };

                _loginSettingsService.Save(settings);

                LicenseService.Instance.Start();

                if (user.IsAdmin)
                {
                    this.Hide();
                    MAINSCRRENS f2 = new MAINSCRRENS();
                    f2.Show();
                }
                else
                {
                    this.Hide();
                    if (user.PosSaleScreen)
                    {
                        POS_LAYOUT_NEW f = new POS_LAYOUT_NEW();
                        f.Show();
                        f.FormClosed += (s, args) =>
                        {
                            FormHelpers.Log("Sistemdən çıxış etdi");
                            Application.Exit();
                        };
                    }
                    else
                    {
                        MAINSCRRENS f2 = new MAINSCRRENS();
                        f2.Show();
                        f2.FormClosed += (s, args) =>
                        {
                            FormHelpers.Log("Sistemdən çıxış etdi");
                            Application.Exit();
                        };
                    }
                }
                var resultDb = DbHelpers.DbBackupSettingLoad();
                if (resultDb != null)
                {
                    DbBackupService.dbBackupSetting = resultDb;

                    if (resultDb.DailyBackup)
                        DbHelpers.AutoBackupOnLogin();

                    DbHelpers.CleanOldBackups(resultDb.IsDailyDeleted);
                }

            }
            else
            {
                ReadyMessages.ERROR_DEFAULT_MESSAGE("İstifadəçi adı vəya şifrə səhvdir");
            }
        }

        private void bClose_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}