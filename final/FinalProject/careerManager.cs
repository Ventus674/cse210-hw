using System;
using System.Collections.Generic;
using System.IO;

public class CareerManager
{
    private List<Career> _careers;
    private UserProfile _profile;
    private Questionnaire _questionnaire;
    private RecommendationEngine _engine;
    private FileManager _files;

    public CareerManager()
    {
        _questionnaire = new Questionnaire();
        _engine = new RecommendationEngine();
        _files = new FileManager();

        _careers = new List<Career>
        {
            new TechnologyCareer(
                "Software Developer",
                "Build software applications.",
                110000, 4),

            new TechnologyCareer(
                "IT Support Specialist",
                "Troubleshoot computer systems.",
                60000, 2),

            new HealthcareCareer(
                "Registered Nurse",
                "Provide medical care to patients.",
                85000, 4),

            new HealthcareCareer(
                "Medical Assistant",
                "Support medical professionals.",
                42000, 1),

            new BusinessCareer(
                "Accountant",
                "Manage financial records.",
                78000, 4),

            new BusinessCareer(
                "Sales Representative",
                "Help customers select products.",
                65000, 0),

            new CreativeCareer(
                "Graphic Designer",
                "Create visual designs and advertisements.",
                60000, 4),

            new CreativeCareer(
                "Video Editor",
                "Produce and edit video content.",
                62000, 2),

            new TradeCareer(
                "Electrician",
                "Install and repair electrical systems.",
                65000, 4),

            new TradeCareer(
                "Welder",
                "Join and fabricate metal materials.",
                50000, 1)
        };
    }

    public void Run()
    {
        Console.WriteLine("Welcome to Career Compass!");

        while (true)
        {
            Console.WriteLine("\nMenu Options:");
            Console.WriteLine("1. Take career assessment");
            Console.WriteLine("2. View recommendations");
            Console.WriteLine("3. Browse all careers");
            Console.WriteLine("4. Save profile");
            Console.WriteLine("5. Load profile");
            Console.WriteLine("6. Export recommendations");
            Console.WriteLine("7. Quit");
            Console.Write("Select a choice: ");

            string choice = Console.ReadLine();

            if (choice == null || choice == "7")
            {
                Console.WriteLine("Thank you for using Career Compass!");
                return;
            }

            try
            {
                switch (choice)
                {
                    case "1":
                        _profile = _questionnaire.Conduct();

                        Console.WriteLine(
                            _engine.BuildReport(_careers, _profile));
                        break;

                    case "2":
                        if (HasProfile())
                        {
                            Console.WriteLine(
                                _engine.BuildReport(
                                    _careers, _profile));
                        }
                        break;

                    case "3":
                        foreach (Career career in _careers)
                        {
                            Console.WriteLine();
                            Console.WriteLine(career.GetDetails());
                            Console.WriteLine("----------------------");
                        }
                        break;

                    case "4":
                        if (HasProfile())
                        {
                            _files.SaveProfile(
                                "career-profile.txt", _profile);

                            Console.WriteLine("Profile saved.");
                        }
                        break;

                    case "5":
                        _profile = _files.LoadProfile(
                            "career-profile.txt");

                        Console.WriteLine("Profile loaded.");
                        break;

                    case "6":
                        if (HasProfile())
                        {
                            string report = _engine.BuildReport(
                                _careers, _profile);

                            _files.SaveReport(
                                "career-recommendations.txt",
                                report);

                            Console.WriteLine(
                                "Recommendations exported.");
                        }
                        break;

                    default:
                        Console.WriteLine("Invalid menu option.");
                        break;
                }
            }
            catch (EndOfStreamException)
            {
                return;
            }
            catch (Exception error) when (
                error is IOException
                || error is UnauthorizedAccessException
                || error is FormatException
                || error is ArgumentException
                || error is OverflowException)
            {
                Console.WriteLine(
                    "Unable to complete action: " + error.Message);
            }
        }
    }

    private bool HasProfile()
    {
        if (_profile != null)
        {
            return true;
        }

        Console.WriteLine(
            "Please complete an assessment or load a profile first.");

        return false;
    }
}
