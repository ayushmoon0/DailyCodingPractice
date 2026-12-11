using System;
using System.Collections.Generic;
using System.Text;

namespace DailyCodingPractice.Interface.InterfaceFile2
{
    internal class NotificationApp
    {
        static void Main(string[] args)
        {
            INotification noti = new EmailNotification();
            noti.Send();
            noti = new SMSNotification();
            noti.Send();
        }
    }
    interface INotification
    {
        void Send();
    }
    class EmailNotification:INotification
    {
        public void Send()
        {
            Console.WriteLine("Email notification sent.");
        }
    }
    class SMSNotification:INotification
    {
        public void Send()
        {
            Console.WriteLine("SMS notification sent.");
        }
    }
}
