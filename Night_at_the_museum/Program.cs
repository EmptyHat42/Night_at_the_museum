using System.IO.Pipelines;
using Night_at_the_museum;
using Night_at_the_museum.Classes;

internal class Program
{
    private static void Main(string[] args)
    {

        Museum.BuildMuseum(); //Skapar vägarna mellan alla rummen och skapar konst.
        Menu.StartMenu();
        
    }
}