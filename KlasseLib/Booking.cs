using System;
using System.Collections.Generic;
using System.Text;

namespace KlasseLib
{
    public class Booking
    {
        // instance variables

        private int bookingId;
        private DateOnly dato;
        private DateTime startTid;
        private DateTime slutTid;
        private string status;

        public Booking(int bookingId, DateOnly dato, DateTime startTid, DateTime slutTid, string status)
        {
            BookingId = bookingId;
            Dato = dato;
            StartTid = startTid;
            SlutTid = slutTid;
            Status = status;

            bookingId = 0;
            dato = new DateOnly();
            startTid = new DateTime();
            slutTid = new DateTime();
            status = "";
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
        public override string ToString()
        {
            return $"BookingId: {BookingId}, Dato: {Dato}, StartTid: {StartTid}, SlutTid: {SlutTid}, Status: {Status}";
        }
    }
}
