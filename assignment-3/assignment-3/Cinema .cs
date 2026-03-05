using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace assignment_3
{
    internal class Cinema
    {
        public string CinemaName { get; set; }
        private Projector projector = new Projector();
        private Ticket[] ticket = new Ticket[20];
        
        public Cinema(string name)
        {
            CinemaName = name;
        }

        public void AddTicket(Ticket t)
        {
            for (int i = 0; i < ticket.Length; i++)
            {
                if (ticket[i] == null)
                {
                    ticket[i] = t;
                    return;
                }
            }
            Console.WriteLine("Cinema is full!");
        }

        public void PrintAllTickets()
        {
              foreach (Ticket t in ticket)
              {
                if (t != null)
                {
                    Console.WriteLine(t);
                }
             }
        }

        public void PrintStatistics()
        {
            Console.WriteLine("\n========== Statistics ==========");
            Console.WriteLine($"Total Tickets Created: {Ticket.GetTotalTickets()}");
        }
        public void Opencinema()
        {
            Console.WriteLine("========== Cinema Opened ==========");
            projector.Start();
        }
        public void Closecinema()
        {
            Console.WriteLine("========== Cinema closed ==========");
            projector.Stop();

        }
    }
}
