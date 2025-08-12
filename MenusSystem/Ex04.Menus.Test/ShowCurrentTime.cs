using System;
using Ex04.Menus.Interfaces;

namespace Ex04.Menus.Test
{
    public class ShowCurrentTime : IExecutable
    {
        public void Execute()
        {
            Console.WriteLine($"Current Time is {DateTime.Now:HH:mm}");
        }
    }
}
