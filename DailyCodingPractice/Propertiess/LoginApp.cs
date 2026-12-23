using System;
using System.Collections.Generic;
using System.Reflection.Emit;
using System.Text;
using System.Xml.Serialization;

namespace DailyCodingPractice.Propertiess
{
    internal class LoginApp
    {
        static void Main(string[] args)
        {
            Login lg = new Login();
            lg.Password = "abc123";
            lg.Check("abc123");
            lg.Check("xyz");
        }
    }
    class Login
    {
        string _password;
        public string Password
        {
            set
            {
                _password = value;
            }
        }
        public void Check(string pwd)
        {
            if(pwd==_password)
            {
                Console.WriteLine("Login Successful");
            }
            else
            {
                Console.WriteLine("Wrong Password");
            }
        }
    }
}
