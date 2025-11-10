using System;
using System.Linq;

namespace Part01
{
    internal class Program
    {
        private static void Main(string[] args)
        {
            using (var context = new AppDbContext())
            {
                context.Database.EnsureCreated();

                var newProject = new Project
                {
                  
                };

                context.Projects.Add(newProject);
                context.SaveChanges();

                Console.WriteLine("✅ Project added successfully!");
            }
        }
    }
}
