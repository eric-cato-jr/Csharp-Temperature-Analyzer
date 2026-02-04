/*
Eric Cato Jr Due: 11/10/2024 CIS199-01
This program prompts the user to input a positive integer 
and outputs a solid square of asterisks of that size using a void method.
*/
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab7
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Declare a variable to store the number of stars the user inputs.
            int numberOfStars;

            // Declare a boolean variable to keep track of whether the input is valid.
            bool validInput;

            // Start a loop that continues until the user enters valid input.
            do
            {
                // Prompt the user to enter a positive integer for the number of stars per side.
                Console.Write("Enter a positive integer for the number of stars per side: ");

                // Try to read the user's input, convert it to an integer, and check if it's greater than zero.
                validInput = int.TryParse(Console.ReadLine(), out numberOfStars) && (numberOfStars > 0);

                // If the input is not valid, display an error message.
                if (!validInput)
                {
                    Console.WriteLine("Invalid input. Please enter a positive integer greater than zero.");
                }

            } while (!validInput); // Repeat the loop until the input is valid.

            // Call the ShowSquareOfStars method and pass the valid number of stars as an argument.
            ShowSquareOfStars(numberOfStars);

            // Print a message to indicate the program is waiting for the user to press a key to exit.
            Console.WriteLine("Press any key to exit.");
            Console.ReadKey(); // Wait for the user to press a key before closing the program.
        }

        // Define a method named ShowSquareOfStars that takes an integer parameter, numStars.
        public static void ShowSquareOfStars(int numStars)
        {
            // Loop through each row of the square.
            for (int row = 1; row <= numStars; ++row)
            {
                // Loop through each column of the current row.
                for (int col = 1; col <= numStars; ++col)
                {
                    // Print an asterisk without moving to a new line.
                    Console.Write("*");
                }

                // Move to the next line after printing a full row of asterisks.
                Console.WriteLine();
            }
        }
    }
}
