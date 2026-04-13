using System;
using System.Collections.Generic;

namespace MovieStore
{
    
    class Program
    {
        static void Main(string[] args)
        {
            List<Movie> movies = new List<Movie>();
            int maxSize = 5;

            Console.WriteLine("Welcome to movie store developed by Ganesh");

            while (true)
            {
                Console.WriteLine("\n1. Add new Movie");
                Console.WriteLine("2. Display All Movies");
                Console.WriteLine("3. Find Movie by ID");
                Console.WriteLine("4. Remove Movie by ID");
                Console.WriteLine("5. Clear All Movies");
                Console.WriteLine("6. Exit");

                Console.Write("Enter your choice: ");
                int choice = int.Parse(Console.ReadLine());

                if (choice == 1)
                {
                    if (movies.Count == maxSize)
                    {
                        Console.WriteLine("Movie store is full (max 5 movies)");
                        continue;
                    }

                    Console.Write("Enter movie id: ");
                    int id = int.Parse(Console.ReadLine());

                    bool exists = false;
                    foreach (var m in movies)
                    {
                        if (m.id == id)
                        {
                            exists = true;
                            break;
                        }
                    }

                    if (exists)
                    {
                        Console.WriteLine("Movie with same ID already exists");
                        continue;
                    }

                    Console.Write("Enter movie name: ");
                    string name = Console.ReadLine();

                    Console.Write("Enter year of release: ");
                    int year = int.Parse(Console.ReadLine());

                    Console.Write("Enter genre: ");
                    string genre = Console.ReadLine();

                    movies.Add(new Movie(id, name, year, genre));
                    Console.WriteLine("Movie added");
                }

                else if (choice == 2)
                {
                    if (movies.Count == 0)
                    {
                        Console.WriteLine("No movies to display");
                    }
                    else
                    {
                        Console.WriteLine("following are the stored Movies Are:");
                        foreach (var m in movies)
                        {
                            Console.WriteLine("ID: " + m.id +
                                              ", Name: " + m.name +
                                              ", Year: " + m.year +
                                              ", Genre: " + m.genre);
                        }

                    }
                }

                else if (choice == 3)
                {
                    Console.Write("Enter movie id: ");
                    int id = int.Parse(Console.ReadLine());

                    bool found = false;
                    foreach (var m in movies)
                    {
                        if (m.id == id)
                        {
                            Console.WriteLine("Movie found:");
                            Console.WriteLine("Name: " + m.name);
                            Console.WriteLine("Year: " + m.year);
                            Console.WriteLine("Genre: " + m.genre);
                            found = true;
                            break;
                        }
                    }

                    if (!found)
                        Console.WriteLine("Movie not found");
                }

                else if (choice == 4)
                {
                    Console.Write("Enter movie id to remove: ");
                    int id = int.Parse(Console.ReadLine());

                    bool removed = false;

                    for (int i = 0; i < movies.Count; i++)
                    {
                        if (movies[i].id == id)
                        {
                            movies.RemoveAt(i);
                            removed = true;
                            Console.WriteLine("Movie removed");
                            break;
                        }
                    }

                    if (!removed)
                        Console.WriteLine("Movie not found");
                }

                else if (choice == 5)
                {
                    movies.Clear();
                    Console.WriteLine("All movies cleared");
                }

                else if (choice == 6)
                {
                    Console.WriteLine("Exiting...");
                    break;
                }

                else
                {
                    Console.WriteLine("Invalid choice");
                }
            }
        }
    }
}