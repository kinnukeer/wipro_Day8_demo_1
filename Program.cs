using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
/*Indexers- Accessed using an index/key (e.g., employee[0], product[customerIndex]).
- Encapsulate collections (like Attendance, Ratings, Marks).
- Both get and set use parameters (e.g., int index).
- Must be instance members (cannot be static).
- Declared with this keyword and parameters:*/




namespace Day8_demo_1
{
    //create a class using indexers
    class Employee
    {
        public int Id { get; set; } // property
        private string[] empNames = new string[5]; 
        //indexer declaration
        public string this[int nameindex]
        {
            get { return empNames[nameindex]; }
            set { empNames[nameindex] = value; }
        }
    }
    class Program
    {
        static void Main(string[] args)
        {
            Employee emp = new Employee();
            //using indexer to set values
            emp[0] = "John";
            emp[1] = "Jane";
            emp[2] = "Doe";
            //using indexer to get values
            Console.WriteLine("Using Indexers:");
            Console.WriteLine("Employee 1: " + emp[0]);
            Console.WriteLine("Employee 2: " + emp[1]);
            Console.WriteLine("Employee 3: " + emp[2]);
            //Console.ReadLine();
            //using property to set and get value
            Console.WriteLine("\nUsing Property:");
            emp.Id = 101;
            Console.WriteLine("Employee ID: " + emp.Id);
        }
    }

}

