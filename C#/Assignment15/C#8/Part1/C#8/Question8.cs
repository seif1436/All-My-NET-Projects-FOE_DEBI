using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C_8
{
    public interface IMovable
    {
        void Move();
    }

    public class Car2 : IMovable
    {
        public void Move()
        {
            Console.WriteLine("The car is moving...");
        }
    }

    public class Question8
    {
        public static void Run()
        {
            Console.WriteLine("\nQuestion 8: Using Interface Reference\n");

            IMovable movable = new Car2(); 
            movable.Move(); 
        }
    }
}
/*
  Using an interface reference lets you work with different classes that share the same behavior, without caring about their type.

 */