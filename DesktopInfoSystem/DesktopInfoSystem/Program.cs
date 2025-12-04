using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace DesktopInfoSystem
{
    //////////////////////////////////////////////////////////
    // Base class Person
    //////////////////////////////////////////////////////////
    public class Person
    {
        public string Name { get; set; }
        public string Telephone { get; set; }
        public string Email { get; set; }
        public string Role { get; protected set; }

        public Person(string name, string telephone, string email, string role)
        {
            Name = name;
            Telephone = telephone;
            Email = email;
            Role = role;
        }

        public virtual void Display()
        {
            Console.WriteLine($"Name: {Name}");
            Console.WriteLine($"Phone: {Telephone}");
            Console.WriteLine($"Email: {Email}");
            Console.WriteLine($"Role: {Role}");
        }
    }

    //////////////////////////////////////////////////////////
    // Teacher
    //////////////////////////////////////////////////////////
    public class Teacher : Person
    {
        public double Salary { get; set; }
        public string Subject1 { get; set; }
        public string Subject2 { get; set; }

        public Teacher(string name, string phone, string email, double salary, string s1, string s2)
            : base(name, phone, email, "teacher")
        {
            Salary = salary;
            Subject1 = s1;
            Subject2 = s2;
        }

        public override void Display()
        {
            base.Display();
            Console.WriteLine($"Salary: {Salary}");
            Console.WriteLine($"Subject 1: {Subject1}");
            Console.WriteLine($"Subject 2: {Subject2}");
        }
    }

    //////////////////////////////////////////////////////////
    // Admin
    //////////////////////////////////////////////////////////
    public class Admin : Person
    {
        public double Salary { get; set; }
        public string WorkType { get; set; }
        public int WorkingHours { get; set; }

        public Admin(string name, string phone, string email, double salary, string type, int hours)
            : base(name, phone, email, "admin")
        {
            Salary = salary;
            WorkType = type;
            WorkingHours = hours;
        }

        public override void Display()
        {
            base.Display();
            Console.WriteLine($"Salary: {Salary}");
            Console.WriteLine($"Type: {WorkType}");
            Console.WriteLine($"Working Hours: {WorkingHours}");
        }
    }

    //////////////////////////////////////////////////////////
    // Student
    //////////////////////////////////////////////////////////
    public class Student : Person
    {
        public string Subject1 { get; set; }
        public string Subject2 { get; set; }
        public string Subject3 { get; set; }

        public Student(string name, string phone, string email, string s1, string s2, string s3)
            : base(name, phone, email, "student")
        {
            Subject1 = s1;
            Subject2 = s2;
            Subject3 = s3;
        }

        public override void Display()
        {
            base.Display();
            Console.WriteLine($"Subject 1: {Subject1}");
            Console.WriteLine($"Subject 2: {Subject2}");
            Console.WriteLine($"Subject 3: {Subject3}");
        }
    }

    //////////////////////////////////////////////////////////
    // DataService
    //////////////////////////////////////////////////////////
    public class DataService
    {
        private List<Person> users = new List<Person>();

        public void AddUser(Person p)
        {
            users.Add(p);
            Console.WriteLine("✔ User added successfully!");
        }

        public void ViewAll()
        {
            Console.WriteLine("\n===== ALL USERS =====");
            foreach (var u in users)
            {
                DrawLine();
                u.Display();
            }
            DrawLine();
        }

        public void ViewByRole(string role)
        {
            Console.WriteLine($"\n===== USERS WITH ROLE: {role} =====");
            foreach (var u in users)
            {
                if (u.Role == role)
                {
                    DrawLine();
                    u.Display();
                }
            }
            DrawLine();
        }

        public bool EditUser(string name)
        {
            Person user = users.Find(x => x.Name == name);
            if (user == null) return false;

            user.Telephone = Program.ReadPhone();
            user.Email = Program.ReadEmail();

            return true;
        }

        public bool DeleteUser(string name)
        {
            Person u = users.Find(x => x.Name == name);
            if (u == null) return false;

            users.Remove(u);
            return true;
        }

        public static void DrawLine()
        {
            Console.WriteLine("----------------------------------------");
        }
    }

    //////////////////////////////////////////////////////////
    // Program
    //////////////////////////////////////////////////////////
    class Program
    {
        static void Main(string[] args)
        {
            DataService service = new DataService();

            while (true)
            {
                Console.Clear();
                Console.WriteLine("=========================================");
                Console.WriteLine("       DESKTOP INFORMATION SYSTEM        ");
                Console.WriteLine("=========================================");
                Console.WriteLine("1. Add new record");
                Console.WriteLine("2. View all records");
                Console.WriteLine("3. View records by role");
                Console.WriteLine("4. Edit a record");
                Console.WriteLine("5. Delete a record");
                Console.WriteLine("6. Exit");
                Console.WriteLine("-----------------------------------------");
                Console.Write("Select: ");

                if (!int.TryParse(Console.ReadLine(), out int choice))
                {
                    Console.WriteLine("Invalid number!");
                    Console.ReadKey();
                    continue;
                }

                switch (choice)
                {
                    case 1:
                        AddRecord(service);
                        break;
                    case 2:
                        service.ViewAll();
                        break;
                    case 3:
                        Console.Write("Enter role (teacher/admin/student): ");
                        service.ViewByRole(Console.ReadLine());
                        break;
                    case 4:
                        Console.Write("Enter name to edit: ");
                        Console.WriteLine(service.EditUser(Console.ReadLine()) ? "Edited." : "Not found.");
                        break;
                    case 5:
                        Console.Write("Enter name to delete: ");
                        Console.WriteLine(service.DeleteUser(Console.ReadLine()) ? "Deleted." : "Not found.");
                        break;
                    case 6:
                        return;
                    default:
                        Console.WriteLine("Invalid option!");
                        break;
                }

                Console.WriteLine("\nPress any key to continue...");
                Console.ReadKey();
            }
        }

        //////////////////////////////////////////////////////
        // Add record with validation
        //////////////////////////////////////////////////////
        static void AddRecord(DataService service)
        {
            Console.Write("Role (teacher/admin/student): ");
            string role = Console.ReadLine();

            Console.Write("Name: ");
            string name = Console.ReadLine();

            string phone = ReadPhone();
            string email = ReadEmail();

            if (role == "teacher")
            {
                double sal = ReadDouble("Salary: ");
                Console.Write("Subject 1: ");
                string s1 = Console.ReadLine();
                Console.Write("Subject 2: ");
                string s2 = Console.ReadLine();
                service.AddUser(new Teacher(name, phone, email, sal, s1, s2));
            }
            else if (role == "admin")
            {
                double sal = ReadDouble("Salary: ");
                Console.Write("Type (full/part): ");
                string type = Console.ReadLine();
                int hours = ReadInt("Working hours: ");
                service.AddUser(new Admin(name, phone, email, sal, type, hours));
            }
            else
            {
                Console.Write("Subject 1: ");
                string s1 = Console.ReadLine();
                Console.Write("Subject 2: ");
                string s2 = Console.ReadLine();
                Console.Write("Subject 3: ");
                string s3 = Console.ReadLine();
                service.AddUser(new Student(name, phone, email, s1, s2, s3));
            }
        }

        //////////////////////////////////////////////////////
        // Read valid phone number (10 digits)
        //////////////////////////////////////////////////////
        public static string ReadPhone()
        {
            while (true)
            {
                Console.Write("Phone (10 digits): ");
                string input = Console.ReadLine();
                if (Regex.IsMatch(input, @"^\d{10}$"))
                    return input;
                Console.WriteLine("Invalid phone number. Try again.");
            }
        }

        //////////////////////////////////////////////////////
        // Read valid email (contains @)
        //////////////////////////////////////////////////////
        public static string ReadEmail()
        {
            while (true)
            {
                Console.Write("Email: ");
                string input = Console.ReadLine();
                if (input.Contains("@"))
                    return input;
                Console.WriteLine("Invalid email. Must contain @. Try again.");
            }
        }

        //////////////////////////////////////////////////////
        // Read double with validation
        //////////////////////////////////////////////////////
        public static double ReadDouble(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                if (double.TryParse(Console.ReadLine(), out double result))
                    return result;
                Console.WriteLine("Invalid number. Try again.");
            }
        }

        //////////////////////////////////////////////////////
        // Read int with validation
        //////////////////////////////////////////////////////
        public static int ReadInt(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                if (int.TryParse(Console.ReadLine(), out int result))
                    return result;
                Console.WriteLine("Invalid number. Try again.");
            }
        }
    }
}
