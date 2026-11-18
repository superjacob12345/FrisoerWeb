using System;
using System.Collections.Generic;
using System.Text;

namespace KlasseLib
{

    public class LoginAdmin
    {
        // Properties
        private int AdminId { get; set; }
        private string Navn { get; set; }
        private string Telefon { get; set; }
        private string Email { get; set; }
        private string Adgangskode { get; set; }

        // Constructor
        public LoginAdmin(int adminId, string navn,
            string telefon, string email, string adgangskode)
        {
            AdminId = adminId;
            Navn = navn;
            Telefon = telefon;
            Email = email;
            Adgangskode = adgangskode;
        }
        public override string ToString()
        {
            return $"AdminId: {AdminId}, Navn: {Navn}, Telefon: {Telefon}, Email: {Email}, Adgangskode: {Adgangskode}";
        }
    }
}
        