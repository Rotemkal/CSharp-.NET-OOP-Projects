using System;

namespace Ex04.Menus.Test
{
    public static class ActionMethods
    {
        public static void ShowVersion()
        {
            Console.WriteLine("App Version: 25.2.4.4480");
        }

        public static void CountLowercaseLetters()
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

        public static void ShowCurrentTime()
        {
            Console.WriteLine($"Current Time is {DateTime.Now:HH:mm}");
        }

        public static void ShowCurrentDate()
        {
            Console.WriteLine($"Current day is {DateTime.Now:dd/MM/yyyy}");
        }
    }
}
