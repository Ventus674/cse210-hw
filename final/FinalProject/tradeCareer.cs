public class TradeCareer : Career
{
    public TradeCareer(string name, string description,
        int salary, int education)
        : base(name, description, salary, education)
    {
    }

    public override string GetCategory()
    {
        return "Skilled Trade";
    }

    protected override double GetInterestScore(
        UserProfile profile)
    {
        return (0.8 * (profile.GetRating(4) - 1)
            + 0.2 * (profile.GetRating(0) - 1)) / 4.0;
    }
}
