using System;
using System.Collections.Generic;
using System.Text;

namespace DailyCodingPractice.Methods.Day1
{
    internal class CombinedProg
    {
        void Test()
        {
            //Non-value returning without parameters
            string s = "ayush";
            Console.WriteLine(s);
        }
        void Test2(string str)
        {
            //Non-value returning with parameters
            str = str.ToLower();
            Console.WriteLine(str);
        }
        string Test3(string str)
        {
            //Value returning with parameters
            str = str.ToUpper();
            return str;

        }
        string Test4()
        {
            //Value returning with-out parameters
            string str = "HELLO-GPT";
            str= str.ToLower();
            return str;
        }
        static void Main(string[] args)
        {
            CombinedProg obj1 = new CombinedProg();
            Console.WriteLine("Non-Value Returning without Parameters..");
            obj1.Test();
            Console.WriteLine("Non-Value Returning with Parameters..");
            obj1.Test2("Hello WOLRD");
            Console.WriteLine("Value Returning with Parameters");
            string str1 = obj1.Test3("hello world");
            Console.WriteLine(str1);
            Console.WriteLine("Value Returning without Parameters");
            string str2 = obj1.Test4();
            Console.WriteLine(str2) ;
        }
    }
}
