using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lumabong_Disney_Movie_Character_Tracking_System
{
    internal class Program
    {
        
        static Dictionary<string, string> Movies = new Dictionary<string, string>();
        static Dictionary<string, string> Roles = new Dictionary<string, string>();
        static Dictionary<string, string> Quotes = new Dictionary<string, string>();

        static void Main(string[] args)
        {
            int choice;

            do
            {
                Console.Clear();
                Console.WriteLine("   DISNEY MOVIE CHARACTER TRACKING SYSTEM");
                Console.WriteLine("===============================================");
                Console.WriteLine("[1] Display All Characters");
                Console.WriteLine("[2] Add New Character");
                Console.WriteLine("[3] Edit Character");
                Console.WriteLine("[4] Remove Character");
                Console.WriteLine("[5] Search Character");
                Console.WriteLine("[6] Exit");
                Console.WriteLine("===============================================");
                Console.Write("Enter your choice: ");

                bool valid = int.TryParse(Console.ReadLine(), out choice);
                if (!valid) choice = 0;

                Console.Clear();

                switch (choice)
                {
                    case 1:
                        DisplayCharacters();
                        break;

                    case 2:
                        AddCharacter();
                        break;

                    case 3:
                        EditCharacter();
                        break;

                    case 4:
                        RemoveCharacter();
                        break;

                    case 5:
                        SearchCharacter();
                        break;

                    case 6:
                        ExitProgram();
                        break;

                    default:
                        Console.WriteLine("Invalid choice! Try again.\n");
                        Pause();
                        break;
                }

            } while (choice != 6);
        }

        static void DisplayCharacters()
        {
            Console.WriteLine("==== DISNEY CHARACTERS LIST ====\n");

            switch (Movies.Count)
            {
                case 0:
                    Console.WriteLine("No characters in the system.\n");
                    Pause();
                    return;

                default:
                    Console.WriteLine("{0,-20} | {1,-20} | {2,-12} | {3}",
                        "Character Name", "Movie Title", "Role", "Signature Quote");
                    Console.WriteLine(new string('-', 70));

                    foreach (var entry in Movies)
                    {
                        string name = entry.Key;
                        Console.WriteLine("{0,-20} | {1,-20} | {2,-12} | {3}",
                            name, Movies[name], Roles[name], Quotes[name]);
                    }
                    break;
            }

            Pause();
        }

        static void AddCharacter()
        {
            Console.WriteLine("==== ADD NEW CHARACTER ====\n");

            Console.Write("Enter Character Name: ");
            string name = Console.ReadLine().Trim();

            switch (string.IsNullOrEmpty(name))
            {
                case true:
                    Console.WriteLine("Name cannot be empty!");
                    Pause();
                    return;
            }

            switch (Movies.ContainsKey(name))
            {
                case true:
                    Console.WriteLine("Character already exists!");
                    Pause();
                    return;
            }

            Console.Write("Enter Movie Title: ");
            string movie = Console.ReadLine().Trim();

            //I use AI to this
            Console.Write("Enter Role (Hero/Sidekick/Supporting/Villain): ");
            string role = Console.ReadLine().Trim();

            switch (ValidateRole(role))
            {
                case false:
                    Console.WriteLine("Invalid role!");
                    Pause();
                    return;
            }

            Console.Write("Enter Signature Quote: ");
            string quote = Console.ReadLine().Trim();

            switch (string.IsNullOrEmpty(movie) || string.IsNullOrEmpty(quote))
            {
                case true:
                    Console.WriteLine("Fields cannot be empty!");
                    Pause();
                    return;
            }

            Movies[name] = movie;
            Roles[name] = role;
            Quotes[name] = quote;

            Console.WriteLine("\nCharacter added successfully!");
            Pause();
        }

        static void EditCharacter()
        {
            Console.WriteLine("==== EDIT CHARACTER ====\n");

            Console.Write("Enter Character Name to Edit: ");
            string name = Console.ReadLine().Trim();

            switch (Movies.ContainsKey(name))
            {
                case false:
                    Console.WriteLine("Character not found!");
                    Pause();
                    return;
            }

            int editChoice;

            do
            {
                Console.Clear();
                Console.WriteLine("Editing: " + name);
                Console.WriteLine("[1] Edit Movie Title");
                Console.WriteLine("[2] Edit Role");
                Console.WriteLine("[3] Edit Signature Quote");
                Console.WriteLine("[4] Return to Main Menu");
                Console.Write("Enter your choice: ");

                bool valid = int.TryParse(Console.ReadLine(), out editChoice);
                if (!valid) editChoice = 0;

                switch (editChoice)
                {
                    case 1:
                        Console.Write("Enter new Movie Title: ");
                        Movies[name] = Console.ReadLine().Trim();
                        Console.WriteLine("Movie updated!");
                        Pause();
                        break;

                    case 2:
                        Console.Write("Enter new Role: ");
                        string role = Console.ReadLine().Trim();

                        switch (ValidateRole(role))
                        {
                            case true:
                                Roles[name] = role;
                                Console.WriteLine("Role updated!");
                                break;

                            default:
                                Console.WriteLine("Invalid role!");
                                break;
                        }
                        Pause();
                        break;

                    case 3:
                        Console.Write("Enter new Quote: ");
                        Quotes[name] = Console.ReadLine().Trim();
                        Console.WriteLine("Quote updated!");
                        Pause();
                        break;

                    case 4:
                        break;

                    default:
                        Console.WriteLine("Invalid choice!");
                        Pause();
                        break;
                }

            } while (editChoice != 4);
        }

        static void RemoveCharacter()
        {
            Console.WriteLine("REMOVE CHARACTER\n");

            Console.Write("Enter Character Name to Remove: ");
            string name = Console.ReadLine().Trim();

            switch (Movies.ContainsKey(name))
            {
                case false:
                    Console.WriteLine("Character not found!");
                    Pause();
                    return;

                default:
                    Movies.Remove(name);
                    Roles.Remove(name);
                    Quotes.Remove(name);
                    Console.WriteLine("\nCharacter removed successfully!");
                    Pause();
                    break;
            }
        }
        static void SearchCharacter()
        {
            Console.WriteLine("==== SEARCH CHARACTER ====\n");

            Console.Write("Enter Character Name: ");
            string name = Console.ReadLine().Trim();

            switch (Movies.ContainsKey(name))
            {
                case false:
                    Console.WriteLine("Character not found!");
                    Pause();
                    return;

                default:
                    Console.WriteLine("\nCharacter Found!");
                    Console.WriteLine("Name: " + name);
                    Console.WriteLine("Movie: " + Movies[name]);
                    Console.WriteLine("Role: " + Roles[name]);
                    Console.WriteLine("Quote: " + Quotes[name]);
                    Pause();
                    break;
            }
        }

        static void ExitProgram()
        {
            Console.Write("Are you sure you want to exit? (Y/N): ");
            string confirm = Console.ReadLine().ToUpper();

            switch (confirm)
            {
                case "Y":
                    Environment.Exit(0);
                    break;

                default:
                    Console.WriteLine("Exit canceled.");
                    Pause();
                    break;
            }
        }

        //I use AI to this
        static bool ValidateRole(string role)
        {
            switch (role.ToLower())
            {
                case "Hero":
                case "Sidekick":
                case "Supporting":
                case "Villain":
                    return true;

                default:
                    return false;
            }
        }

        static void Pause()
        {
            Console.WriteLine("\nPress any key to continue");
            Console.ReadKey();
        }
    }
}

