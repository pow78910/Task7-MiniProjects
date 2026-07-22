using System;
using System.Runtime.InteropServices.Marshalling;

class Task1()
{
    public static void Start()
    {
        Console.Clear();
        Console.WriteLine("Please enter a number between 5 and 10");
       InputValidation();
    }


    public static void InputValidation()
    {
       
      int input; 
       while (!int.TryParse(Console.ReadLine(), out input) )
        {
            
            Console.WriteLine("Invalid Input, Please enter in a valid number");
        }

        while (input < 5 || input > 10)
        {
            Console.WriteLine("Invalid Input, Please enter a value between 5 and 10");
            input = int.Parse(Console.ReadLine());
            
        }
       
       Console.WriteLine($"Your Number is {input}, this number has been accepted");
       Console.ReadLine();

       Start();

    }
}