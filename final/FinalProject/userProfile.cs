using System;

public class UserProfile
{
    private int[] _ratings;
    private int _salary;
    private int _education;

    public UserProfile(int[] ratings, int salary, int education)
    {
        if (ratings == null || ratings.Length != 5
            || salary < 0 || education < 0)
        {
            throw new ArgumentException("Invalid profile.");
        }

        foreach (int rating in ratings)
        {
            if (rating < 1 || rating > 5)
            {
                throw new ArgumentException(
                    "Ratings must be between 1 and 5.");
            }
        }

        _ratings = (int[])ratings.Clone();
        _salary = salary;
        _education = education;
    }

    public int GetRating(int index)
    {
        return _ratings[index];
    }

    public int GetSalary()
    {
        return _salary;
    }

    public int GetEducation()
    {
        return _education;
    }
}
