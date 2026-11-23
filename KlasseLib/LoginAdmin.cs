using System;
using System.Collections.Generic;
using System.Text;

namespace KlasseLib
{

    public class LoginAdmin
    {
        // Properties
        public int AdminId { get; set; }
        public string Navn { get; set; }
        public string Telefon { get; set; }
        public string Email { get; set; }
        public string Adgangskode { get; set; }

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
        