using System;

public abstract class Career
{
    private string _name;
    private string _description;
    private int _salary;
    private int _education;

    protected Career(string name, string description,
        int salary, int education)
    {
        _name = name;
        _description = description;
        _salary = salary;
        _education = education;
    }

    public string GetName()
    {
        return _name;
    }

    public abstract string GetCategory();

    protected abstract double GetInterestScore(
        UserProfile profile);

    public double CalculateScore(UserProfile profile)
    {
        double salaryFit = 1.0;
        double educationFit = 1.0;

        if (profile.GetSalary() > 0)
        {
            salaryFit = Math.Min(1.0,
                (double)_salary / profile.GetSalary());
        }

        if (_education > profile.GetEducation())
        {
            educationFit =
                (double)profile.GetEducation() / _education;
        }

        return 70 * GetInterestScore(profile)
            + 15 * salaryFit
            + 15 * educationFit;
    }

    public string GetDetails()
    {
        return $"{_name} ({GetCategory()})\n"
            + $"Description: {_description}\n"
            + $"Estimated salary: ${_salary:N0}\n"
            + $"Education or training: {_education} years";
    }
}
