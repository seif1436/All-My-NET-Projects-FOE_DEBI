using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C_7
{
    public interface IMovable
    {
        void Move();
    }

   
    public class Car1 : IMovable
    {
        public void Move()
        {
            Console.WriteLine("The car is moving forward 🚗💨");
        }
    }

    public class Question8
    {
        public static void Run()
        {
            Console.WriteLine("Question 8: Using an interface reference to access class methods\n");

            IMovable movable = new Car1(); // Interface reference to Car object
            movable.Move(); // Calls the Car's implementation of Move()
        }
    }
}

/*
Question: Why is it useful to use an interface reference to access implementing class methods?
 It allows writing flexible, reusable, and decoupled code where objects can be used 
  through common behavior (interface) rather than specific class types.
*/

