using System;
using Night_at_the_museum.Classes;

namespace Night_at_the_museum.Tests;

public class MenuTests
{
    //Här har Linn testat lite!

    [Fact]
    public void ShowBorder_ShouldNotThrowException()
    {
        string content = "Hello";
        char symbol = '|';

        Menu.ShowBorder(content, symbol); 
        //Finns ingen assert för att kolla DoesNotThrow, så kunde bara köra metoden och se så det inte crashar! 
    }


    //Test för att se att ShowBorder fungerar som den ska. 
    //Hade tänkt det skulle bli lite simplare test men istället fick jag lära mig om Console.SetOut och pilla med det
    //Spännande men svårare än vad jag tänkt. 
    [Fact]
    public void ShowBorder_PrintsCorrectContentAndSymbol()
    {
        var originalOutput = Console.Out;
        var output = new StringWriter(); //Fångar upp allt som Console.WriteLine skriver ut.
        Console.SetOut(output);
        string content = "Hello";
        char symbol = '|';

        Menu.ShowBorder(content, symbol);
        string result = output.ToString();
        
        Assert.Contains("| Hello |", result);
        Console.SetOut(originalOutput); //Ändrar tillbaka konsollens output efter testet!
    }

    [Fact]
    public void ShowBorder_PrintsCorrectWidth()
    {
        var originalOutput = Console.Out;
        var output = new StringWriter();
        Console.SetOut(output);
        string content = "Hello";
        char symbol = '|';

        Menu.ShowBorder(content, symbol);
        string result = output.ToString();

        Assert.Contains("|||||||||", result);
        Console.SetOut(originalOutput);
    }
}
