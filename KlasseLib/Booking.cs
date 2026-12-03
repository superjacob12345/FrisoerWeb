
using System;

namespace KlasseLib
{
    // Booking implementerer IComparable, så en List<Booking> kan sorteres med Sort()
    public class Booking : IComparable<Booking>
    {
        // Mulige værdier for Status
        public const string StatusBooket = "Booket";
        public const string StatusAflyst = "Aflyst";

        // Instance variables
        private int bookingId;
        private DateOnly dato;
        private DateTime startTid;
        private DateTime slutTid;
        private string status;
        private int kundeId;
        private int frisoerId;
        private int behandlingId;

        // Constructor til en tom booking
        public Booking()
        {
            bookingId = 0;
            dato = DateOnly.MinValue;
            startTid = DateTime.MinValue;
            slutTid = DateTime.MinValue;
            status = StatusBooket;
            kundeId = 0;
            frisoerId = 0;
            behandlingId = 0;
        }

        // Constructor til en eksisterende booking
        public Booking(int bookingId, DateOnly dato, DateTime startTid,
            DateTime slutTid, string status)
        {
            this.bookingId = bookingId;
            this.dato = dato;
            this.startTid = startTid;
            this.slutTid = slutTid;
            this.status = status;
        }

        // Constructor til en ny booking
        public Booking(int bookingId, int kundeId, int frisoerId,
            int behandlingId, DateTime startTid, DateTime slutTid)
        {
            this.bookingId = bookingId;
            this.kundeId = kundeId;
            this.frisoerId = frisoerId;
            this.behandlingId = behandlingId;
            this.startTid = startTid;
            this.slutTid = slutTid;
            this.dato = DateOnly.FromDateTime(startTid);
            this.status = StatusBooket;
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

        // Sorterer bookinger efter starttid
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
