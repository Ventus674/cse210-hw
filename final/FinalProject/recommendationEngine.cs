using System.Collections.Generic;
using System.Text;

public class RecommendationEngine
{
    public List<Career> Rank(List<Career> careers,
        UserProfile profile)
    {
        List<Career> ranked = new List<Career>(careers);

        for (int i = 1; i < ranked.Count; i++)
        {
            Career current = ranked[i];
            int j = i - 1;

            while (j >= 0 &&
                ranked[j].CalculateScore(profile)
                < current.CalculateScore(profile))
            {
                ranked[j + 1] = ranked[j];
                j--;
            }

            ranked[j + 1] = current;
        }

        return ranked;
    }

    public string BuildReport(List<Career> careers,
        UserProfile profile)
    {
        List<Career> ranked = Rank(careers, profile);
        StringBuilder report = new StringBuilder();

        report.AppendLine("\nCareer Recommendations");
        report.AppendLine("======================");
        report.AppendLine("Salary and training estimates are illustrative.");
        report.AppendLine("Scores are not scientific aptitude predictions.");

        for (int i = 0; i < ranked.Count; i++)
        {
            Career career = ranked[i];
            double score = career.CalculateScore(profile);

            report.AppendLine($"\nRank: {i + 1}");
            report.AppendLine($"Compatibility: {score:F1}%");
            report.AppendLine(career.GetDetails());
            report.AppendLine("----------------------");
        }

        return report.ToString();
    }
}
