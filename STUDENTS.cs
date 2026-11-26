using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Student_Course
{
    internal class STUDENTS : COURSES
    {
        public struct Student
        {
            public void set_std_with_id(int std_id)
            {
                ID = std_id;
                Console.Write("Enter the name : ");
                NAME = Console.ReadLine();
                Console.Write("\nEnter the gender (m/f) : ");
                GENDER = Convert.ToChar(Console.ReadLine().Trim());
              
                List<string> chosen = new List<string>();
                Console.WriteLine("Available courses: " + string.Join(", ", COURSES.Available));

                while (true)
                {
                    Console.Write("Enter a course name to enroll (or 'done'): ");
                    string input = Console.ReadLine().Trim();

                    if (input == "done") break;

                    
                    string match = COURSES.Available.Find(c => c.Equals(input, StringComparison.OrdinalIgnoreCase));

                    if (match == null)
                        Console.WriteLine("This course doesn't exist.");
                    else if (chosen.Contains(match))
                        Console.WriteLine("You are already enrolled in this course.");
                    else
                    {
                        chosen.Add(match);
                        Console.WriteLine($"Enrolled in {match}.");
                    }
                }
                Courses = new COURSES.Course[] { new COURSES.Course(chosen.ToArray()) };
            }

            public int ID { get; set; }
            public string NAME { get; set; }
            public char GENDER { get; set; }

            public Course[] Courses { get; set; }

        }
        public static void StudentMenu(STUDENTS.Student st)
        {
            COURSES.Course course = st.Courses[0];
            Console.WriteLine($"\nWelcome, {st.NAME}!");
            while (true)
            {
                Console.WriteLine("\n1) My information");
                Console.WriteLine("2) My courses");
                Console.WriteLine("3) Find my degree in a course");
                Console.WriteLine("4) Set a degree (teacher password)");
                Console.WriteLine("5) Rename a course (admin password)");
                Console.WriteLine("6) My average degree");
                Console.WriteLine("0) Log out");
                Console.Write("Choose: ");

                switch (Console.ReadLine())
                {
                    case "1":
                        Console.WriteLine($"ID: {st.ID}\nName: {st.NAME}\nGender: {(st.GENDER == 'm' ? "Male" : "Female")}");
                        break;

                    case "2":
                        for (int i = 0; i < course.count; i++)
                            Console.WriteLine("You are enrolled in: " + course.ToString()  +" course.");
                        break;

                    case "3":
                        Console.Write("Course name: ");
                        try { int d = course[Console.ReadLine()]; }
                        catch (KeyNotFoundException) { Console.WriteLine("No degree found for that course."); }
                        break;

                    case "4":

                        Console.Write("Course name: ");
                        string cn = Console.ReadLine();

                        if (!course.HasCourse(cn))
                        {
                            Console.WriteLine("You are not enrolled in this course.");
                            break;
                        }

                        Console.Write("Degree (0-100): ");

                        if (int.TryParse(Console.ReadLine(), out int deg)
                            && deg >= 0 && deg <= 100)
                        {
                            course[cn] = deg;
                        }
                        else
                        {
                            Console.WriteLine("Invalid degree.");
                        }

                        break;

                    case "5":
                        Console.Write("Course code: ");
                        if (int.TryParse(Console.ReadLine(), out int code) && code >= 0 && code < course.count)
                        {
                            Console.Write("New name: ");
                            course[code] = Console.ReadLine(); // asks for the password
                        }
                        else Console.WriteLine("Invalid code.");
                        break;
                    case "6":
                        Console.WriteLine($"Your average degree is {course.c_deg_avg():F2}");
                        break;
                    case "0":
                        return;

                    default:
                        Console.WriteLine("Invalid choice.");
                        break;
                }
            }
        }
    }
}

