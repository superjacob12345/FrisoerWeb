using System;
using System.Collections.Generic;
using System.Text;

namespace UserStoryLib
{
    public class Behandling
    {
        private int _behandlingId;

        private string _navn;

        private decimal _pris;

        private int _varighed;

        public int BehandlingId
        {
            get { return _behandlingId; }
            set { _behandlingId = value; }
        }
        public string Navn
        {
            get { return _navn; }
            set { _navn = value; }
        }
        public decimal Pris
        {
            get { return _pris; }
            set { _pris = value; }
        }
        public int Varighed
        {
            get { return _varighed; }
            set { _varighed = value; }
        }

        public Behandling()
        {
            _behandlingId = 0;
            _navn = "";
            _pris = 0;
            _varighed = 0;

        }
        public Behandling (int behandlingId, string navn, decimal pris, int varighed)
        {
            _behandlingId = behandlingId;
            _navn = navn;
            _pris = pris;
            _varighed = varighed;
        }
        public override string ToString()
        {
            return $"{_behandlingId}:{_navn} - {_pris} kr. ({_varighed} min)";
        }
    }
}
