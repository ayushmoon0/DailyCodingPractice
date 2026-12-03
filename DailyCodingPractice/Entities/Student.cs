using Microsoft.VisualBasic;

namespace DailyCodingPractice.Entities
{
    internal class Student
    {
        int id;
        string name;
        string address;
        long phone;
        int class1;
        string section;
        int fees;
        int marks;
        public Student(int id, string name, string address, long phone, int class1, string section, int fees, int marks)
        {
            this.id = id;
            this.name = name;
            this.address = address;
            this.phone = phone;
            this.class1 = class1;
            this.section = section;
            this.fees = fees;
            this.marks = marks;
        }
        public void Display()
        {
            Console.WriteLine("========Student Details============");
            Console.WriteLine("Id\t:" + id);
            Console.WriteLine("Name\t:"+name);
            Console.WriteLine("Address :" + address);
            Console.WriteLine("Phone\t:" + phone);
            Console.WriteLine("Class   :" + class1);
            Console.WriteLine("Section :" + section);
            Console.WriteLine("Fees\t:" + fees);
            Console.WriteLine("Marks\t:"+marks);
        }
        static void Main(string[] args)
        {
            Student s1 = new Student(1,"Anil","Hyderabad",9876500001,10,"A",25000,82);
            s1.Display();
        }
    }
}