using System;
using System.Collections.Generic;
using System.Text;

namespace MovieStore
{
    class Movie
    {
        public int id;
        public string name;
        public int year;
        public string genre;

        public Movie(int id, string name, int year, string genre)
        {
            this.id = id;
            this.name = name;
            this.year = year;
            this.genre = genre;
        }
    }
}
