using System;
using System.Dynamic;
using Night_at_the_museum.Classes;

namespace Night_at_the_museum;

public class Art
{
    // Constructor - Title, Description, Author, Connect image from Artwork //

    public string Title {get; set;}
    public Artwork Artwork {get; set;}
    public string Artist {get; set;}
    public string Description {get; set;}

    public Art(string title, Artwork artwork, string artist, string description)
    {
        this.Title = title;
        this.Artwork = artwork;
        this.Artist = artist;
        this.Description = description;
    }
}
