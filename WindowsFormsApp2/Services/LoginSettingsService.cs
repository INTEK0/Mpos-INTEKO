using System;
using System.Security.Cryptography;
using System.Text;
using Microsoft.Win32;
using WindowsFormsApp2.Models.Login;

namespace WindowsFormsApp2.Services
{
    public class LoginSettingsService
    {
        private const string RegistryPath = @"Mpos";

        public void Save(LoginSettings settings)
        {
            using (RegistryKey key = Registry.CurrentUser.CreateSubKey(RegistryPath)) 
            {
                key.SetValue("RememberMe", settings.RememberMe, RegistryValueKind.DWord);

                if (settings.RememberMe)
                {
                    key.SetValue("Username", settings.Username);

                    string encryptedPassword = EncryptPassword(settings.Password);

                    key.SetValue("Password", encryptedPassword);
                }
                else
                {
                    key.DeleteValue("Username", false);
                    key.DeleteValue("Password", false);
                }
            }
        }

        public LoginSettings Load()
        {
            using (RegistryKey key = Registry.CurrentUser.OpenSubKey(RegistryPath))
            {
                if (key == null)
                    return new LoginSettings();

                bool rememberMe = Convert.ToInt32(key.GetValue("RememberMe", 0)) == 1;

                if (!rememberMe)
                    return new LoginSettings();

                string username = key.GetValue("Username")?.ToString() ?? "";

                string encryptedPassword = key.GetValue("Password")?.ToString() ?? "";

                string password = string.IsNullOrEmpty(encryptedPassword) ? "" : DecryptPassword(encryptedPassword);

                return new LoginSettings
                {
                    Username = username,
                    Password = password,
                    RememberMe = true
                };
            }
        }

        public void Clear()
        {
            Registry.CurrentUser.DeleteSubKeyTree(RegistryPath, false);
        }

        private string EncryptPassword(string password)
        {
            byte[] data = Encoding.UTF8.GetBytes(password);

            byte[] encrypted = ProtectedData.Protect(data,null,DataProtectionScope.CurrentUser);

            return Convert.ToBase64String(encrypted);
        }

        private string DecryptPassword(string encryptedPassword)
        {
            byte[] data = Convert.FromBase64String(encryptedPassword);

            byte[] decrypted = ProtectedData.Unprotect(data,null,DataProtectionScope.CurrentUser);

            return Encoding.UTF8.GetString(decrypted);
        }
    }
}
