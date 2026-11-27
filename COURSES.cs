using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Student_Course
{
    internal class COURSES
    {
        public static List<string> Available = new List<string> { "Math", "Physics", "Programming" };


        public struct Course
        {
            const int d_pass = 3536;  // password to set degreesdo 
            const int cn_pass = 2484;   // password to set course names

            Dictionary<string, int> C_degree;
            string[] C_code_name;
            public int count => C_code_name.Length;
            public Course(string[] val)
            {
                C_code_name = val;
                C_degree = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
            }

            public int PrintDegree(string courseName, int courseDegree)
            {
                Console.WriteLine($"your degree in {courseName} is {courseDegree} ");
                if (courseDegree <= 100 && courseDegree >= 75)
                {
                    Console.WriteLine("GOOD JOP...CONGRATULATIONS.");
                }
                else
                {
                    Console.WriteLine("DON'T GIVE UP..WITH SOME MORE HARDWORK YOU  WILL BE AWESOME.");
                }
                return 1;
            }

            public string this[int c_code]
            {
                set
                {
                    Console.Write("Enter the password :  ");
                    if (Convert.ToInt32(Console.ReadLine()) == cn_pass)
                    {
                        C_code_name[c_code] = value;
                        Console.WriteLine("Course set successfully.");
                    }
                    else
                    {
                        Console.WriteLine("You aren't allowed to set course.");
                    }
                }
                get
                {
                    return $"The course of coursecode ({c_code}) is {C_code_name[c_code]}.";
                }
            }

            public int this[string c_name]
            {
                set
                {
                        Console.Write("Enter the password :  ");
                    if (Convert.ToInt32(Console.ReadLine()) == d_pass)
                    {
                        C_degree[c_name] = value;
                        Console.WriteLine("Degree set successfully.");
                    }

                    else
                    {
                        Console.WriteLine("You aren't allowed to set degree.");
                    }
                }
                get
                {
                    if (C_degree.ContainsKey(c_name))
                    {
                        PrintDegree(c_name, C_degree[c_name]);
                        return 1;
                    }
                    else
                    {
                        throw new KeyNotFoundException($"NOT FOUND");
                    }

                }
            }
            public double c_deg_avg()
            {
                double avg = 0.0;
                double sum = 0.0;
                if (C_degree.Count == 0)
                {
                    Console.WriteLine("No degrees found.");
                    return 0;
                }
                else
                {
                    foreach (var degree in C_degree.Values)
                    {
                        sum += degree;
                    }
                    avg = sum / C_degree.Count;
                    return avg;
                }

            }
            public bool HasCourse(string courseName)
            {
                foreach (string c in C_code_name)
                {
                    if (c.Equals(courseName, StringComparison.OrdinalIgnoreCase))
                        return true;
                }

                return false;
            }
            public override string ToString()
            {
                if(C_code_name==null || C_code_name.Length == 0)
                {
                    return "No courses enrolled.";
                }
               return string.Join(", ", C_code_name);
            }
        }


    }
}

