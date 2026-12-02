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
            Press (0) for no. This will also exit the game.
            """;
            Console.WriteLine(welcomeMessage);

            char choice = Console.ReadKey(true).KeyChar;

            switch (choice)
            {

                case '1':
                    RoomMenu(currentRoom);
                    exit = true; //borde se till att man inte får startmenyn igen efter man avslutat inne i de andra metoderna.
                    break;
                case '0':
                    exit = ExitProgram();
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
            Console.WriteLine($"You are currently in: {currentRoom.Name}");
            bool noArt = currentRoom.ArtInRoom.Count == 0;

            if (noArt)
            {
                Console.WriteLine("There is no art in this room");
            }
            else
            {
                Console.WriteLine($"This room is displaying {currentRoom.ArtInRoom.Count} piece(s) of art."); //(kanske mer specifikt) (kanske lägga stil på konst i art)
            }

            Console.WriteLine("What do you want to do: ");

            Console.WriteLine("1. Move to another room");
            if (noArt)
            {
                Console.WriteLine("2. Exit museum");
            }
            else
            {
                Console.WriteLine("2. Look at the art \n3. Exit museum");
            }

            char choice = Console.ReadKey(true).KeyChar;

            switch (choice)
            {
                case '1':
                    Console.Clear();
                    currentRoom = Nav.ChangeRoom(currentRoom);
                    break;

                case '2':
                    if (noArt)
                    {
                        exit = ExitProgram();
                    }
                    else
                    {
                        ArtworkMenu(currentRoom);
                    }
                    break;

                case '3':
                    if (!noArt)
                    {
                        exit = ExitProgram();
                    }
                    else
                    {
                        Console.Clear();
                        Console.WriteLine("! Invalid input !");
                        Thread.Sleep(1000);
                    }
                    break;

                default:
                    Console.Clear();
                    Console.WriteLine("! Invalid input !"); //Smartare text sen
                    Thread.Sleep(1000);
                    break;
            }
        }
    }

    public static Room NavigationMenu(Room currentRoom)
    {
        
        return currentRoom;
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
    public static bool ExitProgram()
    {
        Console.Clear();
        bool exit = false;
        Console.WriteLine("Are you sure you want to quit? \n1. Yes \n2. No");
        char choice = Console.ReadKey(true).KeyChar;
        if (choice == '1')
        {
            exit = true;
            Console.WriteLine("\nExiting museum...");
            Thread.Sleep(1500);
        }
        
        return exit;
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


