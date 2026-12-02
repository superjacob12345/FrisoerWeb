using System;
using System.Collections.Generic;
using System.Text;

namespace KlasseLib
{
    // US-8: Åbningstid for en ugedag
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

        // Opretter Frisørkælderens oplysninger. Bruges af AddSingleton<Salon>() i Program.cs
        public Salon()
        {
            Adresse = "Byvej 4, 3600 Frederikssund";
            Telefon = "60 60 84 63";
            Aabningstider = new List<Aabningstid>();
            Aabningstider.Add(new Aabningstid("Mandag", "09–17"));
            Aabningstider.Add(new Aabningstid("Tirsdag", "09–19"));
            Aabningstider.Add(new Aabningstid("Onsdag", "09–17"));
            Aabningstider.Add(new Aabningstid("Torsdag", "09–19"));
            Aabningstider.Add(new Aabningstid("Fredag", "09–15"));
            Aabningstider.Add(new Aabningstid("Lørdag", "Lukket"));
            Aabningstider.Add(new Aabningstid("Søndag", "Lukket"));
        }

        public Salon(string adresse, string telefon)
        {
            Adresse = adresse;
            Telefon = telefon;
            Aabningstider = new List<Aabningstid>();
        }
    }
}
