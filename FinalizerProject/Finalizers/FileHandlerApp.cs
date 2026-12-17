using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinalizerProject.Finalizers
{
    internal class FileHandlerApp
    {
        static void Main(string[] args)
        {
            FileHandler fle = new FileHandler();
            fle = null;
            GC.Collect();
            Console.ReadLine();
        }
    }
    class FileHandler
    {
        bool isOpen;
        public FileHandler()
        {
            isOpen = true;
            Console.WriteLine("File Opened.");
        }
        ~FileHandler()
        {
            isOpen = false;
            Console.WriteLine("File Closed.");
        }
    }
}
