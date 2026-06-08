using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SchoolManagementSystem
{
    abstract class SchoolMember
    {
        public int ID { get; set; }
        public string Name { get; set; }

        public SchoolMember(int id, string name)
        {
            ID = id;
            Name = name;
        }

        public abstract void DisplayInfo();
    }


    class Student : SchoolMember
    {
        private string contactNumber;

        public Student(int id, string name, string contact)
            : base(id, name)
        {
            contactNumber = contact;
        }

        public string GetContactNumber()
        {
            return contactNumber;
        }

        public override void DisplayInfo()
        {
            Console.WriteLine($"Student ID: {ID}");
            Console.WriteLine($"Student Name: {Name}");
            Console.WriteLine($"Contact Number: {contactNumber}");
        }
    }


    class Teacher : SchoolMember
    {
        public string Subject { get; set; }

        public Teacher(int id, string name, string subject)
            : base(id, name)
        {
            Subject = subject;
        }

        public override void DisplayInfo()
        {
            Console.WriteLine($"Teacher ID: {ID}");
            Console.WriteLine($"Teacher Name: {Name}");
            Console.WriteLine($"Subject: {Subject}");
        }
    }


    class ClassRoom
    {
        public Student StudentObj { get; set; }
        public Teacher TeacherObj { get; set; }
        public string ClassName { get; set; }

        public ClassRoom(Student student, Teacher teacher, string className)
        {
            StudentObj = student;
            TeacherObj = teacher;
            ClassName = className;
        }

        public void AssignClass()
        {
            Console.WriteLine("\nClass Assigned Successfully");
            Console.WriteLine($"Student : {StudentObj.Name}");
            Console.WriteLine($"Teacher : {TeacherObj.Name}");
            Console.WriteLine($"Class   : {ClassName}");
        }
    }


    interface IFee
    {
        void PayFee();
    }


    class DayScholarFee : IFee
    {
        public void PayFee()
        {
            Console.WriteLine("Day Scholar Fee Paid: Rs. 15000");
        }
    }


    class HostelFee : IFee
    {
        public void PayFee()
        {
            Console.WriteLine("Hostel Fee Paid: Rs. 50000");
        }
    }

    class SMS
    {
        static void Main(string[] args)
        {
            try
            {
                Student s1 = new Student(101, "Karunakar", "9876543210");

                Teacher t1 = new Teacher(201, "Ramesh", "Mathematics");

                Console.WriteLine("===== STUDENT DETAILS =====");
                s1.DisplayInfo();

                Console.WriteLine("\n===== TEACHER DETAILS =====");
                t1.DisplayInfo();

                ClassRoom cls = new ClassRoom(s1, t1, "B.Tech CSE");

                Console.WriteLine("\n===== CLASS DETAILS =====");
                cls.AssignClass();

                Console.WriteLine("\n===== FEE DETAILS =====");

                IFee fee;

                fee = new DayScholarFee();
                fee.PayFee();

                Console.WriteLine("Fee Paid Successfully");
            }
            catch (FormatException ex)
            {
                Console.WriteLine("Invalid Input");
                Console.WriteLine(ex.Message);
            }
            catch (Exception ex)
            {
                Console.WriteLine("An Error Occurred");
                Console.WriteLine(ex.Message);
            }
            finally
            {
                Console.WriteLine("\nThank You For Visiting Our School");
            }

            Console.ReadLine();
        }
    }
}