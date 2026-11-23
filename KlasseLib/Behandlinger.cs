using System;
using System.Collections.Generic;
using System.Text;

namespace KlasseLib
{
    // Klasse for en behandling i salonen
    public class Behandling
    {
        // Private felter
        private int _behandlingId;

        private string _navn;

        private decimal _pris;

        private int _varighed;

        // Unikt id for behandlingen
        public int BehandlingId
        {
            get { return _behandlingId; }
            set { _behandlingId = value; }
        }
        // Navn på behandlingen
        public string Navn
        {
            get { return _navn; }
            set { _navn = value; }
        }

        // Pris i kr.
        public decimal Pris
        {
            get { return _pris; }
            set { _pris = value; }
        }

        // Varighed i minutter
        public int Varighed
        {
            get { return _varighed; }
            set { _varighed = value; }
        }
        // Tom constructor med standardværdier
        public Behandling()
        {
            _behandlingId = 0;
            _navn = "";
            _pris = 0;
            _varighed = 0;

        }
        // Constructor der sætter alle værdier
        public Behandling (int behandlingId, string navn, decimal pris, int varighed)
        {
            _behandlingId = behandlingId;
            _navn = navn;
            _pris = pris;
            _varighed = varighed;
        }
        
        // Viser behandlingen som tekst
        public override string ToString()
        {
            return $"{_behandlingId}:{_navn} - {_pris} kr. ({_varighed} min)";
        }
    }
}
