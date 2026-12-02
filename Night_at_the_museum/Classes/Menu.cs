using System;
using System.Dynamic;
using System.Reflection;
using System.Reflection.Metadata;
using System.Runtime.InteropServices;
using Night_at_the_museum.Classes;

namespace Night_at_the_museum.Classes;

public static class Menu
{
    /*

    */

    public static void StartMenu(Room currentRoom)
    {
        bool exit = false;
        while (!exit)
        {
            string welcomeMessage = $"""
            Welcome to the museum!

            After this welcome message you will be able to explore
            this museum and to view the many artworks displayed in all the
            different rooms. 

            A few different options will be displayed on the screen
            and you can make your choices on where to go and what to look at
            by pressing the corresponding key for that specific choice. 

            Try it now by making your first choice!
            Do you wish to proceed and begin your visit to the museum?

            Press (1) for yes
            Press (2) for no. This will also exit the game.
            """;
            Console.WriteLine(welcomeMessage);

            char choice = Console.ReadKey(true).KeyChar;

            switch (choice)
            {

                case '1':
                    RoomMenu(currentRoom);
                    exit = true; //borde se till att man inte får startmenyn igen efter man avslutat inne i de andra metoderna.
                    break;
                case '2':
                    exit = true;
                    break;
                default:
                    Console.Clear();
                    Console.WriteLine("\n! Invalid input - Try again !\n");
                    break;
            }
        }

    }

    public static void RoomMenu(Room currentRoom) //blir det väl typ? Om jag inte tänker helknas
    {

        bool exit = false;
        while (!exit)
        {
            Console.Clear();
            Console.WriteLine($"You are in {currentRoom.Name}");

            if (currentRoom.ArtInRoom.Count == 0)
            {
                Console.WriteLine("I detta rummet visas ingen konst");
            }
            else
            {
                Console.WriteLine($"Det här rummet har {currentRoom.ArtInRoom.Count} stycken konstverk."); //(kanske mer specifikt) (kanske lägga stil på konst i art)
            }

            Console.WriteLine("Vad vill du göra: ");

            Console.WriteLine("1. Gå till ett annat rum \n2. Avsluta");

            char choice = Console.ReadKey(true).KeyChar;

            switch (choice)
            {
                case '1':
                    NavigationMenu(currentRoom);
                    break;

                case '2':
                    Console.Clear();
                    Console.WriteLine("Är du säker på att du vill avsluta? \n1. Ja \n2. Nej");
                    choice = Console.ReadKey(true).KeyChar;
                    if (choice == '1')
                    {
                        exit = true;
                    }
                    break;

                default:
                    Console.WriteLine("Inkorrekt inmatning"); //Smartare text sen
                    break;
            }

            //Kan göra val, skickas till andra metoder och tillbaka hit utan att avbryta while
            //Något specifikt val får avsluta while. 
            //Lämna rum, se på konst, avsluta spel
            //ArtworkMenu(currentRoom);
        }
    }

    public static int NavigationMenu(Room currentRoom)
    {
        int choice = 0; //Fast input och massa skit some händer.

        return choice;
    }


    public static void ArtworkMenu(Room currentRoom)
    {
        int artChoice = 0; //Fast här har vi input?
        while (true)
        {
            switch (artChoice)
            {
                //Kanske om man på något vis kan anpassa hur många cases det finns beroende
                //på hur många artwork ett rum har
            }
        }
    }

    public static void ShowArtwork(Art art) //Denna kanske ska ligga inne i Art eller Room
    {
        Console.Clear();
        ShowBorder(art.Artwork.Art, '#');
        string fullDescription = $"""
        Title: {art.Title}
        Artist: {art.Artist}
        Description: {art.Description}
        """;
        ShowBorder(fullDescription, '¤');
        ShowBorder("Press any key to go back to the room.", '-');
    }


    public static void ShowBorder(string content, char symbol)
    {
        // Splits the string line by line in case of multiline strings or raw string literals
        // Checks which string in the array is the longest and saves it in Width
        // Environment.NewLine is instead of '\n' just in case of different OS
        int Width = content.Split(Environment.NewLine).Max(line => line.Length);
        // Make the border 6 lines longer than the longest string to account for 2 spaces and 4 symbols
        string textBorder = new string(symbol, Width + 4);

        Console.WriteLine($"{textBorder}");
        // Split again and print line by line together with borders
        foreach (string line in content.Split(Environment.NewLine))
        {
            Console.WriteLine($"{symbol} {line.PadRight(Width)} {symbol}");
        }

        Console.WriteLine($"{textBorder}\n");
    }



    // Instructions on how to navigate in the museum
    // Show what room you're in - Connect to navigation and artwork
    // Option to either change room or look at art
    // Show adjecent rooms
    // Show art - if exists
    // Back to menu functionality

    /*
    1: Go north
    2: Go south
    3: Go east
    4: Back to menu

    1: Artwork 1
    2: Artwork 2
    3: Back to menu
    */

    // Close program option - Exit the museum - Are you sure?


    // ?? Method - Show artwork ?? //
    // ?? Method - navigation menu? opens list, change object ?? //
    // ?? menu - pick room - green room - call green room - get list for adjacent rooms and artwork in green room ?? //
}
