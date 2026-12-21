using System.Text.RegularExpressions;

namespace JobTrack.Api.Services;

// A simple, free matcher that needs no AI.
// It looks for known tech skills in the job description, then checks which of them appear in the resume.
public class KeywordResumeMatcher : IResumeMatcher
{
    public const string EngineName = "Keyword analysis";

    // Skill name → the different ways people write it
    private static readonly (string Skill, string[] Aliases)[] SkillDefinitions =
    [
        ("C#", ["C#", "C Sharp", "CSharp"]),
        (".NET", [".NET", "dotnet", ".NET Core", ".NET Framework"]),
        ("ASP.NET Core", ["ASP.NET Core", "ASP.NET", "ASP .NET"]),
        ("Web API", ["Web API", "WebAPI", "Web APIs"]),
        ("REST", ["RESTful", "REST API", "REST APIs", "REST services", "REST-based"]),   // not plain "rest" (an English word)
        ("Entity Framework", ["Entity Framework", "EF Core", "EF6"]),
        ("LINQ", ["LINQ"]),
        ("SQL", ["SQL"]),
        ("SQL Server", ["SQL Server", "MSSQL", "MS SQL", "T-SQL", "TSQL"]),
        ("MySQL", ["MySQL"]),
        ("PostgreSQL", ["PostgreSQL", "Postgres"]),
        ("Oracle", ["Oracle"]),
        ("MongoDB", ["MongoDB", "Mongo"]),
        ("Cosmos DB", ["Cosmos DB", "CosmosDB"]),
        ("Redis", ["Redis"]),
        ("NoSQL", ["NoSQL"]),
        ("Angular", ["Angular", "AngularJS", "Angular.js"]),
        ("TypeScript", ["TypeScript"]),
        ("JavaScript", ["JavaScript", "JS", "ES6"]),
        ("React", ["React", "React.js", "ReactJS"]),
        ("Vue", ["Vue", "Vue.js", "VueJS"]),
        ("Node.js", ["Node.js", "NodeJS"]),
        ("HTML", ["HTML", "HTML5"]),
        ("CSS", ["CSS", "CSS3"]),
        ("SCSS", ["SCSS", "Sass"]),
        ("Bootstrap", ["Bootstrap"]),
        ("Tailwind", ["Tailwind", "Tailwind CSS"]),
        ("RxJS", ["RxJS"]),
        ("NgRx", ["NgRx"]),
        ("jQuery", ["jQuery"]),
        ("Azure", ["Azure", "Microsoft Azure"]),
        ("Azure Functions", ["Azure Functions", "Azure Function", "Function App", "Function Apps"]),
        ("Azure App Service", ["App Service", "App Services"]),
        ("Azure DevOps", ["Azure DevOps", "VSTS"]),
        ("Azure SQL", ["Azure SQL"]),
        ("Azure Service Bus", ["Service Bus"]),
        ("Azure Key Vault", ["Key Vault"]),
        ("Azure Storage", ["Azure Storage", "Blob Storage", "Azure Blob"]),
        ("Azure OpenAI", ["Azure OpenAI", "OpenAI"]),
        ("AWS", ["AWS", "Amazon Web Services"]),
        ("GCP", ["GCP", "Google Cloud"]),
        ("Docker", ["Docker", "containers", "containerization"]),
        ("Kubernetes", ["Kubernetes", "K8s", "AKS", "EKS"]),
        ("Terraform", ["Terraform"]),
        ("CI/CD", ["CI/CD", "CICD", "CI CD", "continuous integration", "continuous delivery", "continuous deployment"]),
        ("GitHub Actions", ["GitHub Actions"]),
        ("Jenkins", ["Jenkins"]),
        ("Git", ["Git", "GitHub", "GitLab", "Bitbucket"]),
        ("Microservices", ["Microservices", "Microservice", "micro-services"]),
        ("Design Patterns", ["Design Patterns", "Design Pattern"]),
        ("SOLID", ["SOLID principles", "SOLID design"]),   // not plain "solid" ("solid understanding of...")
        ("OOP", ["OOP", "OOPS", "object-oriented", "object oriented"]),
        ("Dependency Injection", ["Dependency Injection", "DI container"]),
        ("Clean Architecture", ["Clean Architecture", "Onion Architecture"]),
        ("MVC", ["MVC"]),
        ("Unit Testing", ["unit test", "unit tests", "unit testing", "TDD"]),
        ("xUnit", ["xUnit"]),
        ("NUnit", ["NUnit"]),
        ("MSTest", ["MSTest"]),
        ("Moq", ["Moq"]),
        ("Jasmine", ["Jasmine"]),
        ("Jest", ["Jest"]),
        ("Selenium", ["Selenium"]),
        ("Playwright", ["Playwright"]),
        ("Cypress", ["Cypress"]),
        ("Agile", ["Agile"]),
        ("Scrum", ["Scrum"]),
        ("Jira", ["Jira"]),
        ("JWT", ["JWT", "JSON Web Token", "JSON Web Tokens"]),
        ("OAuth", ["OAuth", "OAuth2", "OAuth 2.0"]),
        ("OpenID Connect", ["OpenID Connect", "OIDC"]),
        ("Microsoft Entra ID", ["Azure AD", "Azure Active Directory", "Entra ID", "Microsoft Entra"]),
        ("SignalR", ["SignalR"]),
        ("gRPC", ["gRPC"]),
        ("GraphQL", ["GraphQL"]),
        ("Blazor", ["Blazor"]),
        ("WPF", ["WPF"]),
        ("WinForms", ["WinForms", "Windows Forms"]),
        ("WCF", ["WCF"]),
        ("Kafka", ["Kafka"]),
        ("RabbitMQ", ["RabbitMQ"]),
        ("Python", ["Python"]),
        ("Java", ["Java"]),
        ("Go", ["Golang"]),
        ("C++", ["C++"]),
        ("Power BI", ["Power BI", "PowerBI"]),
        ("Generative AI", ["Generative AI", "GenAI", "Gen AI", "LLM", "LLMs", "large language model", "large language models"]),
        ("Machine Learning", ["Machine Learning"]),
        ("Prompt Engineering", ["Prompt Engineering"]),
        ("GitHub Copilot", ["GitHub Copilot", "Copilot"]),
        ("Linux", ["Linux"]),
        ("PowerShell", ["PowerShell"]),
        ("Performance Tuning", ["performance tuning", "performance optimization", "query optimization"]),
        ("Code Review", ["code review", "code reviews"])
    ];

    // Build one compiled regex per skill, once, when the class is first used.
    //   (?<![A-Za-z0-9+#.])  → the match must not be preceded by a letter/digit (so "Java" doesn't match inside "MyJava")
    //   (?![A-Za-z0-9+#])    → and must not be followed by one (so "Java" doesn't match "JavaScript")
    private static readonly (string Skill, Regex Pattern)[] Skills = SkillDefinitions
        .Select(d => (d.Skill, new Regex(
            @"(?<![A-Za-z0-9+#.])(?:" + string.Join("|", d.Aliases.Select(ToPattern)) + @")(?![A-Za-z0-9+#])",
            RegexOptions.IgnoreCase | RegexOptions.CultureInvariant | RegexOptions.Compiled)))
        .ToArray();

    public Task<MatchResult> MatchAsync(string resumeText, string jobDescription, CancellationToken cancellationToken = default)
    {
        var matched = new List<string>();
        var missing = new List<string>();

        foreach (var (skill, pattern) in Skills)
        {
            if (!pattern.IsMatch(jobDescription))
            {
                continue;   // The job doesn't ask for this skill
            }

            if (pattern.IsMatch(resumeText))
            {
                matched.Add(skill);
            }
            else
            {
                missing.Add(skill);
            }
        }

        var required = matched.Count + missing.Count;
        if (required == 0)
        {
            return Task.FromResult(new MatchResult(
                0,
                "No known technical skills were found in the job description, so a score couldn't be calculated. " +
                "Configure Azure OpenAI for an AI-based match.",
                [],
                [],
                EngineName));
        }

        var score = (int)Math.Round(matched.Count * 100.0 / required);
        var verdict = score >= 80 ? "Strong match." : score >= 50 ? "Partial match." : "Low match.";
        var summary = $"{verdict} {matched.Count} of {required} skills from the job description appear in your resume.";
        if (missing.Count > 0)
        {
            summary += $" Missing: {string.Join(", ", missing.Take(5))}. Add them to your resume only if you really have that experience.";
        }

        return Task.FromResult(new MatchResult(score, summary, matched, missing, EngineName));
    }

    // Escapes special characters (like "." and "+") and lets spaces match any whitespace
    private static string ToPattern(string alias) =>
        Regex.Escape(alias).Replace(@"\ ", @"\s+");
}
