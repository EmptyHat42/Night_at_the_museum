using System.IO.Pipelines;
using Night_at_the_museum.Classes;

internal class Program
{
    private static void Main(string[] args)
    {
        Console.WriteLine("Hello, Group 1!");
        
        // Call on start menu

        Console.WriteLine(Artwork.dogsPlayingPoker.Art);
        Console.WriteLine(Artwork.dogsPlayingPoker.WindowSize());
        Console.ReadKey();

    }
}