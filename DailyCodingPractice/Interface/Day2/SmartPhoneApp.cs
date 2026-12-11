using System;
using System.Collections.Generic;
using System.Text;

namespace DailyCodingPractice.Interface.InterfaceFile2
{
    internal interface SmartPhoneApp
    {
        static void Main(string[] args)
        {
            SmartPhone sp = new SmartPhone();
            sp.TakePhoto();
            sp.PlayMusic();
        }
    }
    interface IMusicPlayer
    {
        void PlayMusic();
    }
    interface ICamera
    {
        void TakePhoto();
    }
    class SmartPhone:IMusicPlayer,ICamera
    {
        public void PlayMusic()
        {
            Console.WriteLine("Music is Playing.");
        }
        public void TakePhoto()
        {
            Console.WriteLine("Photo Captured.");
        }
    }
}
