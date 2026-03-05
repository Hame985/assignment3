using assignment_3.inherit;
using System;
using System.ComponentModel;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace assignment_3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Part 01 : Theoretical Questions
            #region Q1:
            #region a
            // Composition
            //Because departments cannot exist without the university(strong ownership &lifecycle dependency).

            #endregion
            #region b
            //Association
            //Because the driver is simply connected to(uses) the car, but neither controls its lifecycle.

            #endregion
            #region C
            //Inheritance
            //Because Dog is a specialized type of Animal("is-a" relationship).

            #endregion
            #region d
            //Aggregation
            //Because players can exist independently from the team (weak ownership).

            #endregion
            #region e
            //Dependency
            //Because the method temporarily depends on Logger only during execution.
            #endregion
            #endregion

            #region Q2:
            #region a
            //Yes.
            //If the child class inherits from the parent, it can access the protected field — even if it’s in a different assembly(will be like it ).
            //protected members are only accessible inside the class itself and inside derived(child) classes — not through an object reference from outside.

            #endregion            #endregion
            #region b
            //protected internal:Same assembly(any class) OR derived class in another assembly
            //private protected : Only derived classes AND must be in the same assembly
            #endregion
            #region c
            //When applied to a class:
            //It prevents other classes from inheriting from it.
            //When applied to a method:
            //It prevents further overriding of that method in derived classes.
            //It must be used with override.
            #endregion
            #region d
            //Yes, Can you create new 
            //sealed only prevents inheritance — it does NOT prevent object creation.
            #endregion
            #endregion
            #endregion


            #region Part 02 :
            //Cinema cinema1 = new Cinema("star");
            //cinema1.Opencinema();
            //Console.WriteLine();
            
            //Ticket tic1 = new StandardTicket("int",555, "A-5");
            //Ticket tic2 = new VIPTicket("Avengers", 200, true);
            //Ticket tic3 = new IMAXTicket("Dune", 180, true);
            //Console.WriteLine(tic1);
            //Console.WriteLine(tic2);
            //Console.WriteLine(tic3);

            //Console.WriteLine("========== All Tickets ==========");
            //cinema1.PrintAllTickets();
            //cinema1.PrintStatistics();



            //Console.WriteLine("\nBooking Ref 1: " + Booking.GenerateBookingReference());
            //Console.WriteLine("\nBooking Ref 2: " + Booking.GenerateBookingReference());

            //Booking.CalculateGroupDiscount(5, 200);
            //cinema1.Closecinema();

            #endregion
        }
    }
}
