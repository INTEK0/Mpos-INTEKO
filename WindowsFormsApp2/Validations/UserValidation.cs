using System;
using System.Data;
using System.Data.SqlClient;
using FluentValidation;
using WindowsFormsApp2.Entities;
using WindowsFormsApp2.Helpers;
using WindowsFormsApp2.Helpers.DB;
using WindowsFormsApp2.Helpers.Messages;
using WindowsFormsApp2.Services;

namespace WindowsFormsApp2.Validations
{
    public class UserValidation : AbstractValidator<User>
    {
        public UserValidation()
        {
            RuleFor(x => x.Username).NotEmpty().WithMessage("İstifadəçi adını daxil edin");
            RuleFor(x => x.PasswordHash).NotEmpty().WithMessage("İstifadəçi parolunu daxil edin");
            RuleFor(x => x.NameSurname).NotEmpty().WithMessage("Ad və Soyadı daxil edin");
        }

        public static User ValidateUser(string username, string password)
        {
            // Support istifadəçisi
            if (username is "support" && password is "support12348765")
            {
                return new User
                {
                    Id = 0,
                    IsAdmin = true,
                    NameSurname = "Həsən Hüseynli (İNTEKO)",
                    Username = "support",
                    Email = "support@inteko.az",
                };
            }

            try
            {
                using (SqlConnection connection = new SqlConnection(DbHelpers.CurrentConnectionString))
                {
                    string sql = @"SELECT 
id as  Id,
Ulogin as Username,
Uparol as [Password],
PasswordHash,
AD as NameSurname,
Uadmin as IsAdmin,
EMAILL as Email,
TELEFON as Phone,
SV_NO as SvNo,
UNVAN as [Address],
DOGUM_TARIXI as DateBirth,
GAN_GRUPU as BloodType,
PosSales as PosSaleScreen,
IsDeleted FROM userParol WHERE Ulogin = @Username";
                    connection.Open();
                    using (SqlCommand cmd = new SqlCommand(sql, connection))
                    {
                        cmd.Parameters.Add("@Username", SqlDbType.NVarChar, 32).Value = username;
                        using (SqlDataReader dr = cmd.ExecuteReader())
                        {
                            if (!dr.Read())
                                return null;

                            var user = FormHelpers.MapReaderToObject<User>(dr);

                            string passwordHash = dr["PasswordHash"]?.ToString();
                            string oldPassword = dr["Password"]?.ToString();

                            bool isValidPassword = false;
                            bool needsMigration = false;

                            // Yeni hash yoxlanılır
                            if (!string.IsNullOrWhiteSpace(passwordHash))
                            {
                                isValidPassword = PasswordHasherService.VerifyPassword(password, passwordHash);
                            }
                            else if (oldPassword == password)
                            {
                                isValidPassword = true;
                                needsMigration = true;
                            }

                            if (!isValidPassword)
                                return null;

                            dr.Close();

                            // Köhnə şifrə hash formatına keçirilir
                            if (needsMigration)
                            {
                                string newHash = PasswordHasherService.HashPassword(password);
                                string query = @"UPDATE dbo.userParol SET PasswordHash = @PasswordHash, Uparol = ' ' WHERE id = @UserId";
                                using (SqlCommand updateCmd = new SqlCommand(query, connection))
                                {
                                    updateCmd.Parameters.Add("@PasswordHash", SqlDbType.NVarChar, 500).Value = newHash;
                                    updateCmd.Parameters.Add("@UserId", SqlDbType.Int).Value = user.Id;

                                    updateCmd.ExecuteNonQuery();
                                }
                            }

                            user.UserRole = DbProsedures.GetRole(user.Id);

                            return user;
                        }
                    }
                }
            }
            catch (Exception e)
            {
                ReadyMessages.ERROR_DEFAULT_MESSAGE(e.Message);
                return null;
            }

        }

        public static bool ExistsUser(string username)
        {
            bool exists = false;

            try
            {
                string query = $"SELECT COUNT(1) FROM userParol WHERE Ulogin = @username AND IsDeleted = 0";
                using (SqlConnection connection = new SqlConnection(DbHelpers.CurrentConnectionString))
                {
                    connection.Open();

                    using (SqlCommand cmd = new SqlCommand(query, connection))
                    {
                        cmd.Parameters.AddWithValue("@username", username);
                        int count = (int)cmd.ExecuteScalar();
                        exists = count > 0;

                        if (exists)
                        {
                            FormHelpers.Alert("İstifadəçi adı sistemdə mövcuddur", Enums.MessageType.Warning);
                        }
                    }
                }
            }
            catch (Exception e)
            {
                ReadyMessages.ERROR_DEFAULT_MESSAGE(e.Message);
            }

            return exists;
        }
    }
}