using System.IO.Pipelines;
using Night_at_the_museum.Classes;

internal class Program
{
    private static void Main(string[] args)
    {
        Console.WriteLine("Hello, Group 1!");

        Museum.CreateRoomConnections(); //Skapar vägarna mellan alla rummen.

        // Här ska man anropa Menyn

        Museum.blueRoom.PrintAdjacentRooms(); //Skriver ut en lista med rummets anknytningar.
        
        Console.ReadKey();
    }
}