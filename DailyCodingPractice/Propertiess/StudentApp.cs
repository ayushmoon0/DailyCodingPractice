using System;
using System.Collections.Generic;
using System.Text;

namespace DailyCodingPractice.Propertiess
{
    internal class StudentApp
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter a roll no: ");
            int rollNo = int.Parse(Console.ReadLine());
            Student st = new Student(rollNo);
            Console.WriteLine("Roll No: "+st.RollNo);
            //st.RollNo = 202;        //It is read only
        }
    }
    class Student
    {
        int _rollNo;
        public Student(int _rollNo)
        {
            this._rollNo = _rollNo;
        }
        public int RollNo
        {
            get
            {
                return _rollNo;
            }
        }
    }
}
