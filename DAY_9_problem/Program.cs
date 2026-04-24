using System;
using System.IO;

public class Program
{
    public static void Main(string[] args)
    {
        // Implement exception handling
        // Complete the code below to demonstrate various aspects of exception handling

        if (args.Length > 0)
        {
            switch (args[0])
            {
                case "IndexOutOfRangeException":
                    // Trigger IndexOutOfRangeException
                    try
                    {
                        int[] array = new int[5];
                        int value = array[10]; // This will trigger IndexOutOfRangeException
                    }
                    catch (IndexOutOfRangeException ex)
                    {
                        Console.WriteLine($"Index out of range error: {ex.Message}");
                    }
                    break;

                case "DivideByZeroException":
                    // Trigger DivideByZeroException
                    try
                    {
                        int a = 10;
                        int b = 0;
                        int result = a / b; // This will trigger DivideByZeroException
                    }
                    catch (DivideByZeroException ex)
                    {
                        Console.WriteLine($"Divide by zero error: {ex.Message}");
                    }
                    break;

                case "FileNotFoundException":
                    // Trigger FileNotFoundException
                    try
                    {
                        string content = File.ReadAllText("non_existent_file.txt");
                    }
                    catch (FileNotFoundException ex)
                    {
                        Console.WriteLine($"File not found error: {ex.Message}");
                    }
                    break;
            }
        }
    }
}
