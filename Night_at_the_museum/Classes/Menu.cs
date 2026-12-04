using System;
using System.Dynamic;
using System.Reflection;
using System.Reflection.Metadata;
using System.Runtime.InteropServices;
using Night_at_the_museum.Classes;

namespace Night_at_the_museum.Classes;

public static class Menu
{
    public static void StartMenu()
    {
        Room currentRoom = Museum.Entrance; //Vi börjar i entrén.
        bool exit = false;
        while (!exit)
        {
            Console.Clear();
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

            1. Yes.

            0. No.

            """;
            ShowBorder(welcomeMessage, '|');
            /* Detta är återkommande genom koden! Skapar en multi line och sparar i en string som jag sedan skickar in i
            ShowBorder för att kunna sätta en ram på! */

            //Använder metod för input med felhantering och minskar repeterad kod. 
            int choice = Nav.UserInput();

            switch (choice)
            {

                case 1:
                    RoomMenu(currentRoom); 
                    exit = true; //ser till att man inte får startmenyn igen efter man avslutat inne i de andra metoderna.
                    break;
                case 0:
                    exit = ExitProgram();
                    break;
                default:
                    InvalidInput();
                    break;

            }
        }

    }

    private static void RoomMenu(Room currentRoom) 
    {
        
        bool exit = false;
        while (!exit)
        {
            Console.Clear();
            
            bool noArt = currentRoom.ArtInRoom.Count == 0;

            // Ternary operators hanterar de olika versionerna som kan bli beroende om det finns konstverk i rummet eller inte.
            string menu = $""" 
            
            You are currently in: {currentRoom.Name}
            
            {(noArt
                ? "There is no art in this room"
                : $"This room is displaying {currentRoom.ArtInRoom.Count} piece(s) of art."
            )}


            What do you want to do: 


            1. Move to another room

            {(noArt
                ? "0. Exit museum."
                : $"2. Look at the art {Environment.NewLine}{Environment.NewLine}0. Exit museum."
                //Använder environment.Newline precis som i ShowBorder metoden för radbrytning, \n fungerade inte på rätt sätt. 
            )}

            """;

            ShowBorder(menu, '|');

            int choice = Nav.UserInput();

            switch (choice)
            {
                case 1:
                    Console.Clear();
                    currentRoom = Nav.ChangeRoom(currentRoom);
                    break;

                case 2:
                    // Ser till att man inte tittar på tomma väggar om man klickar på 2 i ett rum utan konst!
                    if (noArt)
                    {
                        InvalidInput();
                        break;
                    }
                    ArtworkMenu(currentRoom);
                    break;

                case 0:
                    exit = ExitProgram();
                    break;

                default:
                    InvalidInput();
                    break;
            }
        }
    }


    private static void ArtworkMenu(Room currentRoom)
    {
        
        while (true)
        {
            Console.Clear();
            
            string artMenu = $""" 
            
            Choose an artwork to view:

            {currentRoom.PrintArtInRoom()} 
            0. Return

            """; 
            
            ShowBorder(artMenu, '|');

            int choice = Nav.UserInput();
            //Samma som Oskar byggt i Nav
            if(choice >= 1 && choice <= currentRoom.ArtInRoom.Count)
            {
                Art currentArt = currentRoom.ArtInRoom[choice - 1];
                Artwork.WindowSize(currentArt.Artwork);
                Console.ReadKey(true);
                ShowArtwork(currentArt);
            }
            else if(choice == 0)
            {
                break;
            }
            else
            {
                InvalidInput();
            }

        }
    }

    private static void ShowArtwork(Art currentArt)
    {
        Console.Clear();
        ShowBorder(currentArt.Artwork.Art, '#');
        string fullDescription = $"""
        Title: {currentArt.Title}
        Artist: {currentArt.Artist}
        Description: {currentArt.Description}
        """;
        ShowBorder(fullDescription, '¤');
        ShowBorder("Press any key to go back to the room.", '-');
        Console.ReadKey(true);
    }

    //public för ShowBorders används i Nav. 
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

    //Så det alltid ser samma ut när man vill avsluta programmet.
    private static bool ExitProgram()
    {
        Console.Clear();
        bool exit = false;
        string exitChoice = """ 

        Are you sure you want to quit? 
        
        1. Yes.
        
        2. No.

        """;
        
        ShowBorder(exitChoice, '|');

        int choice = Nav.UserInput();
        if (choice == 1)
        {
            exit = true;
            Console.WriteLine("\nExiting museum...");
            Thread.Sleep(1500);
        }
        
        return exit;
    }

    public static void InvalidInput()
    {
        Console.Clear();
        ShowBorder($"Invalid key. Press any key to try again.", '-');
        Console.ReadKey();
    }
    //public för att den används i nav. Gjorde metod för att Invalid input skulle vara enhetligt och minska repeterad kod. 
}


