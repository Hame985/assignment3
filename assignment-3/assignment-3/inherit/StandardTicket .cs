using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace assignment_3.inherit
{
    internal class StandardTicket:Ticket

    { 
        public string SeatNumber { get; set; }
        public StandardTicket(string movieName, decimal price,string seatnumber) : base(movieName, price)
        {
            SeatNumber = seatnumber;
        }
        public override string ToString()
        {
            return base.ToString() + $" | Seat: {SeatNumber}";
        }


    }
}
