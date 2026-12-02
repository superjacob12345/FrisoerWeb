using System;
using System.Collections.Generic;
using System.Text;

namespace KlasseLib
{
    // Booking implementerer IComparable, så en List<Booking> kan sorteres med Sort()
    public class Booking : IComparable<Booking>
    {
        // Mulige værdier for Status
        public const string StatusBooket = "Booket";
        public const string StatusAflyst = "Aflyst";

        // instance variables

        private int bookingId;
        private DateOnly dato;
        private DateTime startTid;
        private DateTime slutTid;
        private string status;
        private int kundeId;
        private int frisoerId;
        private int behandlingId;

        public Booking(int bookingId, DateOnly dato, DateTime startTid, DateTime slutTid, string status)
        {
            this.bookingId = bookingId;
            this.dato = dato;
            this.startTid = startTid;
            this.slutTid = slutTid;
            this.status = status;
        }

        // Constructor til en ny booking: hvem (kunde), hos hvem (frisør), hvad (behandling) og hvornår
        public Booking(int bookingId, int kundeId, int frisoerId, int behandlingId, DateTime startTid, DateTime slutTid)
            : this(bookingId, DateOnly.FromDateTime(startTid), startTid, slutTid, StatusBooket)
        {
            this.kundeId = kundeId;
            this.frisoerId = frisoerId;
            this.behandlingId = behandlingId;
        }

        public int BookingId
        {
            get { return bookingId; }
            set { bookingId = value; }
        }

        public DateOnly Dato
        {
            get { return dato; }
            set { dato = value; }
        }

        public DateTime StartTid
        {
            get { return startTid; }
            set { startTid = value; }
        }

        public DateTime SlutTid
        {
            get { return slutTid; }
            set { slutTid = value; }
        }
        public string Status
        {
            get { return status; }
            set { status = value; }
        }

        // Kunden der har booket tiden
        public int KundeId
        {
            get { return kundeId; }
            set { kundeId = value; }
        }

        // Frisøren tiden er booket hos
        public int FrisoerId
        {
            get { return frisoerId; }
            set { frisoerId = value; }
        }

        // Behandlingen der er booket
        public int BehandlingId
        {
            get { return behandlingId; }
            set { behandlingId = value; }
        }

        // En booking er aktiv, så længe den ikke er aflyst
        public bool ErAktiv
        {
            get { return status != StatusAflyst; }
        }

        // Bruges af Sort(): sorterer bookinger efter starttid (tidligste først)
        public int CompareTo(Booking? other)
        {
            if (other == null)
            {
                return 1;
            }
            return StartTid.CompareTo(other.StartTid);
        }

        public override string ToString()
        {
            return $"BookingId: {BookingId}, KundeId: {KundeId}, FrisoerId: {FrisoerId}, BehandlingId: {BehandlingId}, Dato: {Dato}, StartTid: {StartTid}, SlutTid: {SlutTid}, Status: {Status}";
        }
    }
}
