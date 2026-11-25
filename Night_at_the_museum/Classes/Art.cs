using System;
using System.Dynamic;
using Night_at_the_museum.Classes;

namespace Night_at_the_museum;

public class Art
{
    // Constructor - Title, Description, Author, Connect image from Artwork //

    public string Title {get; set;}
    public Artwork Painting {get; set;}

    public Art(string title, Artwork painting)
    {
        this.Title = title;
        this.Painting = painting;
    }
}
