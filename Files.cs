using System;
using MiniProjects;


class Files()
{
     public static void OutputFile(string path)
    {
       string fileText = File.ReadAllText(@path) ; 
       Console.WriteLine($"\n{fileText}");
       Console.ReadKey();
       Program.Start();
    }
}
