using System;
using System.Collections.Generic;
using System.Text;

namespace Q1_PublicMember.AccessModifier
{
    class CollegeApp
    {
        static void Main(string[] args)
        {
            College clg = new College();
            clg.ShowCollege();
        }
    }
    internal class College
    {
        //Internal allows access from anywhere within the same assembly
        public void ShowCollege()
        {
            Console.WriteLine("ABC College");
        }
    }
}
