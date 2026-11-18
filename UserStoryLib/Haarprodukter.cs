using System;
using System.Collections.Generic;
using System.Text;

namespace KlasseLib
{
    public class Haarprodukter
    {
        //Instans Felter
        private int produktID;
        private string produktNavn;
        private int produktPris;
        private int lagerBeholdning;


        public Haarprodukter(int produktID, string produktNavn, int produktPris, int lagerBeholdning)
        {
            ProduktID = produktID;
            ProduktNavn = produktNavn;
            ProduktPris = produktPris;
            LagerBeholdning = lagerBeholdning;
            produktID = 0;
            produktNavn = "";
            produktPris = 0;
            lagerBeholdning = 0;
        }

        public int ProduktID
        {
            get { return produktID; }
            set { produktID = value; }
        }
        public string ProduktNavn
        {
            get { return produktNavn; }
            set { produktNavn = value; }
        }
        public int ProduktPris
        {
            get { return produktPris; }
            set { produktPris = value; }
        }
        public int LagerBeholdning
        {
            get { return lagerBeholdning; }
            set { lagerBeholdning = value; }
        }
        // Toostring metode
        public override string ToString()
        {
            return $"Produkt ID: {produktID}, Produkt Navn: {produktNavn}, Produkt Pris: {produktPris}, Lager Beholdning: {lagerBeholdning}";
        }
    }
}
