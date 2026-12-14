using System;
using System.IO;

public class Questionnaire
{
    public UserProfile Conduct()
    {
        string[] topics =
        {
            "Technology and logical problem solving",
            "Helping people and health science",
            "Leadership, sales and organization",
            "Art, design and creative expression",
            "Hands-on building and mechanical work"
        };

        int[] ratings = new int[topics.Length];

        Console.WriteLine("\nCareer Assessment");
        Console.WriteLine("Rate your interest and confidence");
        Console.WriteLine("1 = Very low, 5 = Very high\n");

        for (int i = 0; i < topics.Length; i++)
        {
            ratings[i] = ReadNumber(topics[i], 1, 5);
        }

        int salary = ReadNumber(
            "Desired annual salary", 0, 10000000);

        int education = ReadNumber(
            "Maximum years of education or training", 0, 20);

        return new UserProfile(ratings, salary, education);
    }

    private int ReadNumber(string prompt,
        int minimum, int maximum)
    {
        while (true)
        {
            Console.Write($"{prompt} ({minimum}-{maximum}): ");

            string input = Console.ReadLine();

            if (input == null)
            {
                throw new EndOfStreamException();
            }

            int number;

            if (int.TryParse(input, out number)
                && number >= minimum
                && number <= maximum)
            {
                return number;
            }

            Console.WriteLine("Please enter a valid number.");
        }
    }
}
