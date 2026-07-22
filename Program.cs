using System;


namespace MiniProjects
{
    class Program()
    {
        static void Main (string[] args)
        {
            Start(); 
        }


        public static void Start()
        {
            Console.Clear();
            Console.WriteLine("Welcome to this program,\nthis program will be covering 3 project set out from the C# foundational course");
            Console.WriteLine("Please choose one of the projects from below");


            Console.WriteLine("\n1.Integer Input Validation ------------- 4. View Requirements");
            Console.WriteLine("\n2.String Input Validation -------------- 5. View Requirements");
            Console.WriteLine("\n3.String Array Process Processing ------ 6. View Requirements");

            Input();
        }

        public static void Input()
        {
            while(true)
            {
            ConsoleKeyInfo input = Console.ReadKey(true);

                switch(input.KeyChar)
                {
                    case '1': Task1.Start(); break;
                    case '2': Task2.Start();  break;
                    case '3': Task3.Start();  break;
                    case '4': Console.Clear(); Files.OutputFile("./TextFiles/Requirements1.md");  Console.ReadKey(); Start(); break;
                    case '5': Console.Clear(); Files.OutputFile("./TextFiles/Requirements2.md"); Console.ReadKey(); Start(); break; 
                    case '6': Console.Clear(); Files.OutputFile("./TextFiles/Requirements3.md");  Console.ReadKey(); Start(); break; 
                }

                Console.WriteLine("Invalid Input, try again");
            }
        }
    }
}
