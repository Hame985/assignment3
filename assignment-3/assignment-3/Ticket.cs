using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace assignment_3
{
    internal class Ticket
    {
        private static int counter = 0;
        public string MovieName { get; set; }
        private decimal price;

        public Ticket(string movieName, decimal price)
        {
            MovieName = movieName;
            Price = price;

            counter++;
            TicketId = counter;
        }

        public int TicketId { get; }
        public decimal Price { get { return price; }
            set {
                if (value <= 0)
                    throw new ArgumentException("Price must be greater than 0");
                price = value; }
        }

        public virtual decimal PriceAfterTax
        {
            get { return price * 1.14m; }
        }
        public override string ToString()
        {
            return $"Ticket {TicketId} | {MovieName} | Price: {Price} EGP | After Tax: {PriceAfterTax} EGP";
        }
        public static int GetTotalTickets()
        {
            return counter;
        }
    } }
