using System;
using System.Collections.Generic;

namespace KlasseLib
{
    // US-8: Åbningstid for en ugedag
    public class Aabningstid
    {
        // 1 = mandag, 7 = søndag
        public int AabningstidId { get; set; }

        // Ugedag, fx "Mandag"
        public string Dag { get; set; } = "";

        public TimeSpan Aabner { get; set; }

        public TimeSpan Lukker { get; set; }

        // Er salonen lukket hele dagen?
        public bool ErLukket { get; set; }

        // Tidsrum som tekst, fx "09:00–17:00" eller "Lukket"
        public string Tider
        {
            get
            {
                if (ErLukket)
                {
                    return "Lukket";
                }
                return Aabner.ToString(@"hh\:mm") + "–" + Lukker.ToString(@"hh\:mm");
            }
        }
    }

    // US-8: Salonens informationer (adresse, telefon og åbningstider)
    public class Salon
    {
        public string Adresse { get; set; }

        public string Telefon { get; set; }

        public List<Aabningstid> Aabningstider { get; set; }

        // Alle åbningstider som én tekst, fx "Mandag: 09:00–17:00, Tirsdag: 09:00–19:00"
        public string AabningstiderTekst
        {
            get
            {
                string tekst = "";

                foreach (Aabningstid aabningstid in Aabningstider)
                {
                    // Komma mellem dagene, men ikke før den første
                    if (tekst != "")
                    {
                        tekst = tekst + ", ";
                    }
                    tekst = tekst + aabningstid.Dag + ": " + aabningstid.Tider;
                }

                return tekst;
            }
        }

        public Salon(string adresse, string telefon)
        {
            Adresse = adresse;
            Telefon = telefon;
            Aabningstider = new List<Aabningstid>();
        }
    }
}
