using TCSA.V2026.Data.Enums;

namespace TCSA.V2026.Components.PublicRoadmap;

public record BeltCopy(string Headline, string[] Skills, string Outcome);

public static class BeltCopyCatalog
{
    private static readonly Dictionary<Level, BeltCopy> Copy = new()
    {
        [Level.Green] = new("Set up your tools and write your first C# programs",
            ["C# fundamentals: variables, loops, methods", "Set up Visual Studio and Git", "How to get unstuck and ask good questions"],
            "A working console game and a freeCodeCamp C# certificate"),
        [Level.OliveGreen] = new("Build console apps that store data",
            ["Structure code with classes and methods", "Read and write data with a database", "Handle user input and validation"],
            "Three portfolio-ready console applications"),
        [Level.Yellow] = new("Work with databases and APIs",
            ["Entity Framework and relational data", "Consume third-party REST APIs", "Build your own Web API"],
            "Multi-layer apps that talk to databases and services"),
        [Level.Orange] = new("Test, process files and design real APIs",
            ["Unit testing", "Read and process documents and spreadsheets", "Design and document a larger API"],
            "Code that is tested and ready for review"),
        [Level.Red] = new("Get ready to apply for jobs",
            ["Present your work in a portfolio", "Write a developer resume", "Give and receive your first code reviews", "Contribute to a real open-source platform"],
            "A portfolio, a resume and your first merged contributions"),
        [Level.Purple] = new("Go full-stack in the technology you choose",
            ["ASP.NET MVC, React, Angular, Blazor or MAUI: your pick", "Connect a front end to your own back end", "Review other students' full-stack work"],
            "One complete full-stack area under your belt"),
        [Level.Brown] = new("Secure your applications",
            ["Authentication and authorization", "Role and policy based access", "External logins and identity providers"],
            "Apps with real login, roles and external sign-in"),
        [Level.Grey] = new("Master SQL and propose your Flagship project",
            ["Advanced SQL", "Plan and document a system design", "Pitch the Flagship: a pull request with your project idea, a README and a system design, refined with feedback until it's accepted"],
            "An accepted Flagship proposal, ready for you to build"),
        [Level.Blue] = new("Ship to the cloud",
            ["Deploy apps to Azure", "Deploy a full-stack application", "Work with cloud services"],
            "Applications running live in the cloud"),
        [Level.Black] = new("Build your Flagship and work like a senior",
            ["Build the Flagship from your accepted proposal, the biggest and most advanced project on the roadmap", "Two full-stack areas completed", "A long track record of code reviews and open-source contributions"],
            "Your finished Flagship project, the largest and most advanced thing you'll build here, backed by a public record of reviews and contributions")
    };

    public static BeltCopy For(Level level) => Copy[level];
}
