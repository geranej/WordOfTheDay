using System;
using System.IO;

namespace WordOfTheDay
{
    internal class Program
    {
        static void Main()
        {
            int choice = Menu();
            while (choice != 5)
            {
                switch (choice)
                {
                    case 1:
                        // Will create if it doesn't exist or add to existing file
                        AppendToFile();
                        break;
                    case 2:
                        ReadFile();
                        break;
                    case 3:
                        ReadToArray();
                        break;
                    case 4:
                        try
                        {
                            string path = "Words.txt";
                            if (File.Exists(path))
                            {
                                File.Delete(path);
                                Console.WriteLine("File deleted successfully.");
                            }
                            else
                            {
                                Console.WriteLine("File does not exist.");
                            }
                        }
                        catch (IOException ex)
                        {
                            Console.WriteLine("An error occurred: " + ex.Message);
                        }
                        break;
                }
                choice = Menu();
            }

        }
        static int Menu()
        {
            Console.WriteLine("Enter your choice:\n1. Add Word\n2. Read all\n" +
                "3. Read Current Word\n4. Delete File\n5. Exit\n");
            int choice = 0;
            while (!int.TryParse(Console.ReadLine(), out choice) || choice < 1 || choice > 5)
            {
                Console.WriteLine("Invalid choice. Please enter a number between 1 and 5.");
            }
            return choice;
        }
        static void CopyFile()
        {
            string sourcePath = "Words.txt";
            string destinationPath = "BackupWords.txt";

            try
            {
                File.Copy(sourcePath, destinationPath, true);
                Console.WriteLine("File copied successfully.");
            }
            catch (IOException ex)
            {
                Console.WriteLine("An error occurred: " + ex.Message);
            }
        }
        static void CreateFile()
        {
            string path = "Words.txt";
            string content = "";
            try
            {
                File.WriteAllText(path, content);
                Console.WriteLine("File written successfully.");
            }
            catch (IOException ex)
            {
                Console.WriteLine("An error occurred: " + ex.Message);
            }
            return;
        }
        static void AppendToFile()
        {

            string path = "Words.txt";


            Console.Write("Enter the Word of the Day: ");

            string newString = Console.ReadLine();


            while (string.IsNullOrWhiteSpace(newString))
            {
                Console.Write("Please enter a valid word: ");
                newString = Console.ReadLine();
            }

 
            newString += ":  ";


            bool addMore = true;


            int counter = 1;

            do
            {

                Console.Write($"Enter definition #{counter}: ");


                string tempString = Console.ReadLine();

                while (string.IsNullOrWhiteSpace(tempString))
                {
                    Console.Write("Please enter a valid definition: ");
                    tempString = Console.ReadLine();
                }

                newString += counter + ".  " + tempString + "  ";


                Console.Write("Add another definition? (yes/no): ");
                string answer = Console.ReadLine().ToLower();

                // Check their answer
                if (answer == "yes" || answer == "y")
                {
                    counter++; // Add 1 to counter
                }
                else
                {
                    newString += Environment.NewLine; 
                    addMore = false; 
                }

            } while (addMore);


            try
            {
                File.AppendAllText(path, newString);
                Console.WriteLine("Word and definitions added successfully.");
            }
            catch (IOException ex)
            {
                Console.WriteLine("An error occurred: " + ex.Message);
            }
        }
        static void ReadFile()
        {
            string path = "Words.txt";
            try
            {
                if (File.Exists(path))
                {
                    string content = File.ReadAllText(path);
                    Console.WriteLine("File Content:\n" + content);
                }
                else
                {
                    Console.WriteLine("File does not exist.");
                }
            }
            catch (IOException ex)
            {
                Console.WriteLine("An error occurred: " + ex.Message);
            }
            return;

        }
        static void ReadToArray()
        {
            string path = "Words.txt";
            try
            {
                if (File.Exists(path))
                {
                    string[] lines = File.ReadAllLines(path);
                    Console.WriteLine("File Content as Array:");
                    foreach (string line in lines)
                    {
                        Console.WriteLine(line);
                    }
                }
                else
                {
                    Console.WriteLine("File does not exist.");
                }
            }
            catch (IOException ex)
            {
                Console.WriteLine("An error occurred: " + ex.Message);
            }
        }
        static void ReadLines()
        {
            string path = "Words.txt";
            try
            {
                if (File.Exists(path))
                {
                    foreach (string line in File.ReadLines(path))
                    {
                        Console.WriteLine(line);
                    }
                }
                else
                {
                    Console.WriteLine("File not found.");
                }
            }
            catch (IOException ex)
            {
                Console.WriteLine("An error occurred: " + ex.Message);
            }
            return;
        }
    }
}