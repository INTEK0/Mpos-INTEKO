using System;

namespace WindowsFormsApp2.Entities
{
    public class User
    {
        public int Id { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
        public string PasswordHash { get; set; }
        public bool IsAdmin { get; set; }
        public string NameSurname { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string SvNo { get; set; }
        public string Address { get; set; }
        public DateTime DateBirth { get; set; }
        public string BloodType { get; set; }
        public bool PosSaleScreen { get; set; } = false;
        public UserRole UserRole { get; set; }
    }
}
