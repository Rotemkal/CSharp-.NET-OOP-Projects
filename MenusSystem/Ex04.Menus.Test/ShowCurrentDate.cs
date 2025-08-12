using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Ex04.Menus.Interfaces;

namespace Ex04.Menus.Test
{
    public class ShowCurrentDate : IExecutable
    {
        public void Execute()
        {
            Console.WriteLine($"Current day is {DateTime.Now:dd/MM/yyyy}");
        }
    }
}
