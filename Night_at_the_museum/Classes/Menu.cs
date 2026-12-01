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
            Console.WriteLine($"You are in {currentRoom.Name}");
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
                    NavigationMenu(currentRoom);
                    break;

                case '2':
                    if (noArt)
                    {
                        exit = ExitProgram();
                        /*Console.WriteLine("Are you sure you want to quit? \n1. Yes \n2. No");
                        choice = Console.ReadKey(true).KeyChar;
                        if (choice == '1')
                        {
                            exit = true;
                        }*/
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

            //Kan göra val, skickas till andra metoder och tillbaka hit utan att avbryta while
            //Något specifikt val får avsluta while. 
            //Lämna rum, se på konst, avsluta spel
            //ArtworkMenu(currentRoom);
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

    public static string ShowArtwork() //Denna kanske ska ligga inne i Art eller Room
    {
        string artwork = "Här får man väl lägga til ascii art på något vis?"; //Kanske att det är public Art ShowArtwork eller nåt annat spännande...
        return artwork;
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


