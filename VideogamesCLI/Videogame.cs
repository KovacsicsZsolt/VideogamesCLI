using System;
using System.Collections.Generic;
using System.Text;

namespace VideogamesCLI
{
    internal class Videogame
    {
        public string Title { get; set; }
        public string Genre { get; set; }
        public DateTime ReleaseDate { get; set; }
        public int Gamers { get; set; }
        public double Rating { get; set; }

        public override string ToString() =>
            $"\t{Title} ({Genre}, {ReleaseDate}), aktív játékosok: {Gamers}, értékelés: {Rating}";
    }
}
