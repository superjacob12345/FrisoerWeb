using System;
using System.Collections.Generic;
using System.Text;

namespace KlasseLib
{
    // US-8: Åbningstid for én ugedag
    public class Aabningstid
    {
        // Ugedag, fx "Mandag"
        public string Dag { get; set; }

        // Tidsrum, fx "09–17" eller "Lukket"
        public string Tider { get; set; }

        public Aabningstid(string dag, string tider)
        {
            Dag = dag;
            Tider = tider;
        }
    }

    // US-8: Salonens informationer (adresse, telefon og åbningstider)
    public class Salon
    {
        public string Adresse { get; set; }

        public string Telefon { get; set; }

        public List<Aabningstid> Aabningstider { get; set; }

        public Salon(string adresse, string telefon)
        {
            Adresse = adresse;
            Telefon = telefon;
            Aabningstider = new List<Aabningstid>();
        }
    }
}
