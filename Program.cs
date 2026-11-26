using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Student_Course
{
    internal class Program
    {
        static List<STUDENTS.Student> students = new List<STUDENTS.Student>();
        static Dictionary<string, int> std = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
        static void Main(string[] args)
        {
            int idx;
            while (true)
            {
                Console.Write("\nEnter student ID (0 to exit,-1 to list all students): ");
                if (!int.TryParse(Console.ReadLine(), out int id))
                {
                    Console.WriteLine("Invalid ID.");
                    continue;
                }
                if (id == 0) break;
                else if (id == -1)
                {
                    if (students.Count == 0)
                    {
                        Console.WriteLine("No students registered.");
                        continue;
                    }
                    Console.WriteLine("Registered students:");
                    foreach (var student in students)
                    {
                        Console.WriteLine($"{student.NAME} ({student.ID})");

                    }
                    continue;
                }
                else
                {
                    idx = students.FindIndex(s => s.ID == id);
                    if (idx < 0)
                    {
                        Console.WriteLine("Student not found.");

                        Console.Write("Did you want to set a new student ? (y/n) ");
                        if (Console.ReadLine() == "y")
                        {
                            var st = new STUDENTS.Student();
                            st.set_std_with_id(id);
                            students.Add(st);
                            Console.WriteLine("Registered successfully.");
                        }
                        continue;
                    }
                    STUDENTS.StudentMenu(students[idx]);
                }


            }



        }
    }
}
