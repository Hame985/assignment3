using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace assignment_3
{
    public class Booking
    {

        private static int refCounter = 1;

        public static string GenerateBookingReference()
        {
            return $"BK-{refCounter++}";
        }

        public static void CalculateGroupDiscount(int quantity, decimal price)
        {
            decimal total = quantity * price;


                decimal discount = total * 0.10m;


                decimal final = total - discount;
                Console.WriteLine($"\nGroup Discount ({quantity} x {price} EGP): {final} EGP (10% off)");
            
            
        }
    }
}
