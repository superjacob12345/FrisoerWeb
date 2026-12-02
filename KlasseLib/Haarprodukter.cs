    using System;
using System.Collections.Generic;
using System.Text;

namespace KlasseLib
{
    // Klasse for et hårprodukt som salonen sælger
    public class Haarprodukter
    {
        //Instans Felter
        private int produktID;
        private string produktNavn;
        private string beskrivelse;
        private int produktPris;
        private int lagerBeholdning;
        private string billede;

        // Constructor der sætter alle værdier
        public Haarprodukter(int produktID, string produktNavn, string beskrivelse, int produktPris, int lagerBeholdning, string billede)
        {
            ProduktID = produktID;
            ProduktNavn = produktNavn;
            Beskrivelse = beskrivelse;
            ProduktPris = produktPris;
            LagerBeholdning = lagerBeholdning;
            Billede = billede;
        }

        // Unikt id for produktet
        public int ProduktID
        {
            get { return produktID; }
            set { produktID = value; }
        }
        // Navn på produktet
        public string ProduktNavn
        {
            get { return produktNavn; }
            set { produktNavn = value; }
        }
        // Kort tekst om produktet som vises på siden
        public string Beskrivelse
        {
            get { return beskrivelse; }
            set { beskrivelse = value; }
        }
        // Pris i hele kroner
        public int ProduktPris
        {
            get { return produktPris; }
            set { produktPris = value; }
        }
        // Hvor mange salonen har på lager
        public int LagerBeholdning
        {
            get { return lagerBeholdning; }
            set { lagerBeholdning = value; }
        }
        // Stien til billedet, f.eks. /images/Shampoo.jpg. Tom hvis der ikke er et billede
        public string Billede
        {
            get { return billede; }
            set { billede = value; }
        }
        // Viser produktet som tekst
        public override string ToString()
        {
            return $"Produkt ID: {produktID}, Produkt Navn: {produktNavn}, Beskrivelse: {beskrivelse}, Produkt Pris: {produktPris}, Lager Beholdning: {lagerBeholdning}";
        }
    }
}
