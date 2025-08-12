using System;
using Ex04.Menus.Interfaces;

namespace Ex04.Menus.Test
{
    public class CountLowercaseLetters : IExecutable
    {
        public void Execute()
        {
            string input;
            int counter = 0;

            Console.WriteLine("Please write text");
            input = Console.ReadLine();

            for (int i = 0; i < input.Length; i++)
            {
                if (input[i] >= 'a' && input[i] <= 'z')
                {
                    counter++;
                }
            }

            Console.WriteLine($"There are {counter} lowercase letters in your text");
        }
    }
}
