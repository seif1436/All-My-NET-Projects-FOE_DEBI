using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C_8
{
    public interface IReadable
    {
        void Read();
    }

    public interface IWritable
    {
        void Write();
    }

    public class File : IReadable, IWritable
    {
        public void Read()
        {
            Console.WriteLine("Reading data from file...");
        }

        public void Write()
        {
            Console.WriteLine("Writing data to file...");
        }
    }

    public class Question9
    {
        public static void Run()
        {
            Console.WriteLine("\nQuestion 9: Multiple Interfaces\n");

            File file = new File();
            file.Read();
            file.Write();
        }
    }
}


/*
* C# allows multiple interface inheritance, so a class can implement more than one interface 
* this overcomes the single inheritance limitation of classes.
*/