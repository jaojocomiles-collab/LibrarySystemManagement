using System;

class Program
{
    static void Main()
    {
        // choice of books
        string book1 = "Advance Programming";
        string book2 = "Fundamentals of Research";
        string book3 = "System Analysis and Design";
        string book4 = "Project Management";

        // book status
        bool book1Borrowed = false;
        bool book2Borrowed = false;
        bool book3Borrowed = false;
        bool book4Borrowed = false;

        // eme design UI
        int choice;
        
        do
        {
            Console.Clear();

            Console.WriteLine("     * LIBRARY MANAGEMENT SYSTEM *");
            Console.WriteLine("      Welcome to Catsie's Library! ");
            Console.WriteLine("1. View Books");
            Console.WriteLine("2. Borrow Book");
            Console.WriteLine("3. Return Book");
            Console.WriteLine("4. On Due Book/s");
            Console.WriteLine("5. Exit");

            Console.WriteLine("     * How may i help you? ");
            choice = Convert.ToInt16(Console.ReadLine());

            // pag view ng book
            if (choice == 1)
            {
                Console.Clear();

                Console.WriteLine(" * BOOKS *");

                Console.WriteLine("1. " + book1);

                if (book1Borrowed == true)
                    Console.WriteLine("   Status: Borrowed");
                else
                    Console.WriteLine("   Status: Available");


                Console.WriteLine("\n2. " + book2);

                if (book2Borrowed == true)
                    Console.WriteLine("   Status: Borrowed");
                else
                    Console.WriteLine("   Status: Available");


                Console.WriteLine("\n3. " + book3);

                if (book3Borrowed == true)
                    Console.WriteLine("   Status: Borrowed");
                else
                    Console.WriteLine("   Status: Available");

                Console.WriteLine("\n4. " + book4);

                if (book4Borrowed == true)
                    Console.WriteLine(" Status: Borrowed");
                else
                    Console.WriteLine(" Status: Available"); 

                Console.WriteLine("\nPress any key...");
                Console.ReadLine();

            }

            // mag bborrow ng book
            else if (choice == 2)
            {
                Console.Clear();

                Console.WriteLine(" * BORROW BOOK * ");
                Console.WriteLine("1. " + book1);
                Console.WriteLine("2. " + book2);
                Console.WriteLine("3. " + book3);
                Console.WriteLine("4. " + book4);

                Console.Write("\nEnter book number: ");
                int bookNumber = Convert.ToInt32(Console.ReadLine());

                if (bookNumber == 1)
                {
                    if (book1Borrowed == false)
                    {
                        book1Borrowed = true;
                        Console.WriteLine("You borrowed: " + book1);
                    }
                    else
                    {
                        Console.WriteLine("This book is already borrowed.");
                    }
                }
                else if (bookNumber == 2)
                {
                    if (book2Borrowed == false)
                    {
                        book2Borrowed = true;
                        Console.WriteLine("You borrowed: " + book2);
                    }
                    else
                    {
                        Console.WriteLine("This book is already borrowed.");
                    }
                }
                else if (bookNumber == 3)
                {
                    if (book3Borrowed == false)
                    {
                        book3Borrowed = true;
                        Console.WriteLine("You borrowed: " + book3);
                    }
                    else
                    {
                        Console.WriteLine("This book is already borrowed.");
                    }
                }
                else if (bookNumber == 4)
                {
                    if (book4Borrowed == false)
                    {
                        book4Borrowed = true;
                        Console.WriteLine("You borrowed: " + book4);
                    }
                    else
                    {
                        Console.WriteLine("This book is already borrowed.");
                    }
                }
                else
                {
                    Console.WriteLine("Invalid book number.");
                }

                Console.WriteLine("\nPress any key...");
                Console.ReadLine();
            }

            // books already returned
            else if (choice == 3)
            {
                Console.Clear();

                Console.WriteLine(" * RETURN BOOK * ");
                Console.WriteLine("1. " + book1);
                Console.WriteLine("2. " + book2);
                Console.WriteLine("3. " + book3);
                Console.WriteLine("4. " + book4);

                Console.Write("\nEnter book number of your choice: ");
                int bookNumber = Convert.ToInt32(Console.ReadLine());

                if (bookNumber == 1)
                {
                    if (book1Borrowed == true)
                    {
                        book1Borrowed = false;
                        Console.WriteLine("You returned: " + book1);
                    }
                    else
                    {
                        Console.WriteLine("This book was not borrowed.");
                    }
                }
                else if (bookNumber == 2)
                {
                    if (book2Borrowed == true)
                    {
                        book2Borrowed = false;
                        Console.WriteLine("You returned: " + book2);
                    }
                    else
                    {
                        Console.WriteLine("This book was not borrowed.");
                    }
                }
                else if (bookNumber == 3)
                {
                    if (book3Borrowed == true)
                    {
                        book3Borrowed = false;
                        Console.WriteLine("You returned: " + book3);
                    }
                    else
                    {
                        Console.WriteLine("This book was not borrowed.");
                    }
                }
                else if (bookNumber == 4)
                {
                    if (book4Borrowed == true)
                    {
                        book4Borrowed = false;
                        Console.WriteLine("You returned: " + book4);
                    }
                    else
                    {
                        Console.WriteLine("This book was not borrowed.");
                    }
                }
                else
                {
                    Console.WriteLine("Invalid book number.");
                }

                Console.WriteLine("\nPress any key...");
                Console.ReadLine();
            }

            // exit sa choice
            else if (choice == 5)
            {
                Console.WriteLine("\nThank you for using the Library Management System<33");
            }

            else
            {
                Console.WriteLine("\nInvalid choice. Please Try Again(:");
                Console.ReadLine();
            }

        } while (choice != 5);
    }
}