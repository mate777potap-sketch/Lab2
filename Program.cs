using System;

class Program
{
    static void Main()
    {
        string[] logins = { "student1", "student2", "student3", "student4" };

        string[] passwords = { "1111", "2222", "3333", "4444" };

        int[][] grades =
        {
            new int[] { 12, 10, 8, 3, 5, 4, 11 },
            new int[] { 9, 7, 5, 2, 12, 10 },
            new int[] { 4, 3, 6, 8, 11, 12 },
            new int[] { 10, 10, 9, 8, 3, 1 }
        };

        Console.WriteLine("=== GRADE SYSTEM ===");

        Console.Write("Enter login: ");
        string login = Console.ReadLine();

        Console.Write("Enter password: ");
        string password = Console.ReadLine();

        int userIndex = -1;

        for (int i = 0; i < logins.Length; i++)
        {
            if (logins[i] == login && passwords[i] == password)
            {
                userIndex = i;
                break;
            }
        }

        if (userIndex == -1)
        {
            Console.WriteLine("Incorrect login or password!");
        }
        else
        {
            Console.WriteLine("Login successful");
            Console.WriteLine("Your grades:");

            int satisfactory = 0;
            int unsatisfactory = 0;

            foreach (int grade in grades[userIndex])
            {
                Console.Write(grade + " ");

                if (grade >= 5 && grade <= 12)
                {
                    satisfactory++;
                }
                else if (grade >= 1 && grade <= 4)
                {
                    unsatisfactory++;
                }
            }

            Console.WriteLine("Satisfactory grades(5-12): " + satisfactory);
            Console.WriteLine("Unsatisfactory grades (1-4): " + unsatisfactory);
            Console.WriteLine("Total grades: " + grades[userIndex].Length);
        }
    }
}