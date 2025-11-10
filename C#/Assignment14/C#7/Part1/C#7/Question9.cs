using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C_7
{
    // Define first interface
    public interface IReadable
    {
        void Read();
    }

    // Define second interface
    public interface IWritable
    {
        void Write();
    }

    // Implement both interfaces in one class
    public class File : IReadable, IWritable
    {
        public void Read()
        {
            Console.WriteLine("Reading data from the file 📖");
        }

        public void Write()
        {
            Console.WriteLine("Writing data to the file ✍️");
        }
    }

    public class Question9
    {
        public static void Run()
        {
            Console.WriteLine("Question 9: Demonstrating multiple interface implementation\n");

            File file = new File();
            file.Read();
            file.Write();
        }
    }
}

/*
Question: How does C# overcome the limitation of single inheritance with interfaces?    
C# allows a class to implement multiple interfaces, enabling it to inherit behavior 
  from multiple sources while avoiding the issues of multiple class inheritance.
*/

