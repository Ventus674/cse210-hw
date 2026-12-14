using System;
using System.IO;

public class FileManager
{
    public void SaveProfile(string path, UserProfile profile)
    {
        string[] lines = new string[7];

        for (int i = 0; i < 5; i++)
        {
            lines[i] = profile.GetRating(i).ToString();
        }

        lines[5] = profile.GetSalary().ToString();
        lines[6] = profile.GetEducation().ToString();

        File.WriteAllLines(path, lines);
    }

    public UserProfile LoadProfile(string path)
    {
        string[] lines = File.ReadAllLines(path);

        if (lines.Length != 7)
        {
            throw new FormatException("Invalid profile file.");
        }

        int[] ratings = new int[5];

        for (int i = 0; i < 5; i++)
        {
            ratings[i] = int.Parse(lines[i]);
        }

        int salary = int.Parse(lines[5]);
        int education = int.Parse(lines[6]);

        return new UserProfile(ratings, salary, education);
    }

    public void SaveReport(string path, string report)
    {
        File.WriteAllText(path, report);
    }
}
