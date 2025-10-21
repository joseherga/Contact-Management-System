using System;
using System.IO;

class Program {

    static void Main() {
        
        while (true) {

            Console.WriteLine("Welcome to the Contact Management System \nPlease choose an option: \n1. Add a new contact \n2. View all contacts \n3. Delete a contact \n4. Exit\n ");
            Console.Write("Choice: ");
            var input = Console.ReadLine();
            Console.WriteLine();

            if (!int.TryParse(input, out int choose)) {
                
                Console.WriteLine("Error: Invalid input. Enter a number between 1-4");
                continue;

            }

            if (input == "4") {

                break;
            
            }

            switch (choose) {

                case 1:
                    AddContacts();
                    break;

                case 2:
                    ViewContacts();
                    break;

                case 3:
                    DeleteContacts();
                    break;

                default:
                    Console.WriteLine("Please enter a number (1-4)\n");
                    break;

            }

        }

    }

    static void AddContacts() {

        Console.WriteLine("Adding a new contact.");
        Console.WriteLine();

        Console.Write("Enter the contact name: ");
        string nameInput = Console.ReadLine();

        if (string.IsNullOrEmpty(nameInput)) {

            Console.WriteLine("Error: Name cannot be empty. Please try again.");
            return;

        }
       
        Console.Write("Enter the contact phone number (11 digits): ");
        string numInput = Console.ReadLine();

        if (string.IsNullOrEmpty(numInput)) {

            Console.WriteLine("Error: Phone number cannot be empty. Please try again.");
            return;

        } else if (numInput.Length != 11 || !long.TryParse(numInput, out long numbers)) {

            Console.WriteLine("Error: Phone number must be exactly 10 digits.");
            Console.WriteLine();
            return;

        } else {

            Console.WriteLine("Contact added successfully!");
            Console.WriteLine();

        }

        string contacts_file = @"D:\codes\visual studio community\C#\06 Hands - On Activity 1\contacts\contacts.txt";
        using (StreamWriter sw = new StreamWriter(contacts_file, append: true)) {

            sw.WriteLine($"{nameInput},{numInput}");
        
        }
       
    }

    static void ViewContacts() {

        string contacts_file = @"D:\codes\visual studio community\C#\06 Hands - On Activity 1\contacts\contacts.txt";

        if (!File.Exists(contacts_file)) {

            Console.WriteLine("File doesn't exists.\n");
            return;

        }

        string[] lines = File.ReadAllLines(contacts_file);

        if (lines.Length == 0) {

            Console.WriteLine("No contacts found.\n");
            return;

        }


        Console.WriteLine("All Contacts:\n");
        
        foreach (string line in lines)
        {

            var x = line.Split(',');
            Console.WriteLine($"Name: {x[0]} | Phone: {x[1]}\n");

        }

    }

    static void DeleteContacts() {

        string contacts_file = @"D:\codes\visual studio community\C#\06 Hands - On Activity 1\contacts\contacts.txt";

        if (!File.Exists(contacts_file)) {

            Console.WriteLine("File doesn't exists.\n");
            return;

        }

        string[] lines = File.ReadAllLines(contacts_file);

        if (lines.Length == 0) {

            Console.WriteLine("No contacts to delete.\n");
            return;

        }

        Console.Write("Enter the name you wish to delete: ");
        string nameToDelete = Console.ReadLine();

        if (string.IsNullOrEmpty(nameToDelete)) {

            Console.WriteLine("Name cannot be blank.\n");
            return;

        }

        var updatedContacts = new List<string>();
        bool contactFound = false;

        foreach (string line in lines) { 
        
            var x = line.Split(',');
            string name = x[0].Trim();


            if (!name.Equals(nameToDelete, StringComparison.OrdinalIgnoreCase))
            {
                updatedContacts.Add(line);
            }
            else
            {
                contactFound = true;
            }

        }

        if (!contactFound) {

            Console.WriteLine($"Contact '{nameToDelete}' not found.\n");
            return;

        }

        File.WriteAllLines(contacts_file, updatedContacts);
        Console.WriteLine($"Contact '{nameToDelete}' has been deleted successfully.\n");

    }

}