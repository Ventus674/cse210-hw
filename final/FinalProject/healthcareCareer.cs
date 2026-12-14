public class HealthcareCareer : Career
{
    public HealthcareCareer(string name, string description,
        int salary, int education)
        : base(name, description, salary, education)
    {
    }

    public override string GetCategory()
    {
        return "Healthcare";
    }

    protected override double GetInterestScore(
        UserProfile profile)
    {
        return (0.8 * (profile.GetRating(1) - 1)
            + 0.2 * (profile.GetRating(0) - 1)) / 4.0;
    }
}
