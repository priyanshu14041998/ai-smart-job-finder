using System.Text.RegularExpressions;
using JobFinder.Domain.Enums;

namespace JobFinder.Application.Jobs;

/// <summary>
/// Finds well-known IT skills in any text by whole-word search. The same rules read resumes and job descriptions, so both
/// sides of a match use the same names, every result can be traced to a word in the text, and no AI is needed.
/// </summary>
public static class SkillCatalog
{
    private record Entry(string Name, SkillCategory Category, Regex Pattern, string[] Implies);

    private static readonly Dictionary<string, Entry> ByName = new[]
    {
        // Name | aliases (regex fragments, optional) | skills that necessarily come with it (optional)
        Group(SkillCategory.Language,
            @"C#|C\s?#;C Sharp", "Java", "JavaScript|JavaScript;Java Script;ES6", "TypeScript||JavaScript", "Python",
            @"C++|C\s?\+\+", @"Go|Golang;(?<=[,/(:]\s?)(?-i:Go)(?=\s?[,/)])", "PHP", "Ruby", "Kotlin", "Scala", "Rust|(?-i:Rust)",
            "Swift|(?-i:Swift)", "Dart|(?-i:Dart)", "SQL|SQL;T-SQL;TSQL;PL/SQL", "Bash|Bash;Shell script(?:ing|s)?", "PowerShell"),
        Group(SkillCategory.Frontend,
            @"React|React\.?\s?js;(?-i:React|REACT)||JavaScript", @"Angular|Angular(?:\.?\s?js)?", @"Vue.js|Vue(?:\.?\s?js)?||JavaScript",
            @"Next.js|Next\.?js||React;JavaScript", "Redux", @"HTML|HTML\s?5?", @"CSS|CSS\s?3?", "Sass|Sass;SCSS", "Tailwind CSS|Tailwind(?:\\s?CSS)?",
            "Bootstrap", "jQuery", "Webpack", "Blazor|Blazor||.NET"),
        Group(SkillCategory.Backend,
            @".NET|\.NET;Dot\s?Net", @"ASP.NET Core|ASP\s?\.NET\s+Core||.NET;ASP.NET", @"ASP.NET|ASP\s?\.NET||.NET", @"ASP.NET MVC|ASP\s?\.NET\s+MVC||.NET;ASP.NET",
            @"Node.js|Node\.?\s?js;NodeJS||JavaScript", @"Express.js|Express\.?\s?js||JavaScript;Node.js", "Spring Boot|Spring\\s?Boot||Java;Spring",
            "Spring|(?-i:Spring)(?!\\s?\\d)||Java", "Django|Django||Python", "Flask|(?-i:Flask)||Python", "FastAPI|Fast\\s?API||Python", "Laravel|Laravel||PHP",
            "Ruby on Rails|Ruby on Rails;(?-i:Rails)||Ruby", "NestJS|Nest\\.?JS||Node.js;TypeScript;JavaScript",
            @"REST APIs|REST(?:ful)?\s+(?:web\s+)?(?:APIs?|services?);(?-i:REST);Web\s?APIs?", "GraphQL", "gRPC", "Microservices|Micro-?\\s?services?",
            "Kafka", "RabbitMQ", "SignalR|SignalR||.NET", "WCF|WCF||.NET"),
        Group(SkillCategory.Framework,
            "Entity Framework|Entity\\s?Framework(?:\\s?Core)?;EF\\s?Core||.NET", "Hibernate|Hibernate||Java", "Dapper|Dapper||.NET", "LINQ|LINQ||.NET;C#",
            "React Native|React\\s?Native||JavaScript", "Flutter|Flutter||Dart", "Android|Android", "iOS|(?-i:iOS)",
            "TensorFlow", "PyTorch", "scikit-learn|scikit-?learn;sklearn||Python", "pandas|(?-i:pandas|Pandas)||Python", "NumPy|NumPy||Python", "Spark|(?-i:Spark);PySpark", "Airflow", "dbt|(?-i:dbt)",
            "LangChain"),
        Group(SkillCategory.Database,
            "SQL Server|(?:MS\\s?-?\\s?|Microsoft\\s+)?SQL\\s?Server;MSSQL||SQL", "MySQL|My\\s?SQL||SQL", "PostgreSQL|Postgre(?:s|SQL)||SQL", "Oracle|Oracle",
            "MongoDB|Mongo\\s?DB", "Redis", "Cassandra", "DynamoDB", "Elasticsearch|Elastic\\s?search", "Snowflake", "BigQuery|Big\\s?Query", "SQLite|SQLite||SQL",
            "Firebase", "NoSQL|No-?SQL", "Databricks"),
        Group(SkillCategory.Cloud,
            "AWS|AWS;Amazon Web Services", "Azure", "Google Cloud|GCP;Google Cloud(?:\\s+Platform)?", "Docker", "Kubernetes|Kubernetes;K8s", "Terraform", "Ansible",
            "Helm|(?-i:Helm)", "Serverless|Serverless;AWS Lambda"),
        Group(SkillCategory.Tool,
            "Git|Git", "GitHub|GitHub||Git", "GitLab|GitLab||Git", "Jenkins", "CI/CD|CI\\s?/\\s?CD;Continuous Integration", "Azure DevOps|Azure\\s?DevOps", "Jira", "Linux", "Postman",
            "Selenium", "Cypress", "Playwright", "JUnit|JUnit||Java", "xUnit|xUnit;NUnit;MSTest||.NET", "Jest", "Grafana", "Prometheus", "Splunk", "Power BI|Power\\s?BI", "Tableau",
            "Excel|(?-i:Excel)(?=\\s?[,;./)]|\\s+(?:and|or|skills|sheets?))", "Figma", "ServiceNow", "Salesforce", "SAP|(?-i:SAP)"),
        Group(SkillCategory.Other,
            "Machine Learning|Machine\\s?Learning;(?-i:ML)", "Generative AI|Generative AI;Gen\\s?AI;LLMs?", "Data Structures|Data\\s?Structures?;(?-i:DSA)", "System Design|System\\s?Design",
            "OOP|OOPs?;Object[- ]Oriented\\s+\\w+", "Design Patterns|Design\\s?Patterns?", "Unit Testing|Unit\\s?test(?:s|ing)?", "Agile|Agile;Scrum", "JWT|JWT", "OAuth|OAuth\\s?2?(?:\\.0)?"),
    }.SelectMany(g => g).ToDictionary(e => e.Name, StringComparer.OrdinalIgnoreCase);

    /// <summary>Skills named in the text, in catalog order.</summary>
    public static List<string> Find(string text) => [.. ByName.Values.Where(e => e.Pattern.IsMatch(text)).Select(e => e.Name)];

    /// <summary>Adds what the skills necessarily include: whoever uses ASP.NET Core uses .NET.</summary>
    public static HashSet<string> WithImplied(IEnumerable<string> skills)
    {
        var all = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var queue = new Queue<string>(skills);
        while (queue.TryDequeue(out var skill))
            if (all.Add(skill) && ByName.TryGetValue(skill, out var entry))
                foreach (var implied in entry.Implies) queue.Enqueue(implied);
        return all;
    }

    public static SkillCategory CategoryOf(string name) =>
        ByName.TryGetValue(name, out var entry) ? entry.Category : SkillCategory.Other;

    private static IEnumerable<Entry> Group(SkillCategory category, params string[] definitions) => definitions.Select(d =>
    {
        // "||" separates the implied skills, because aliases contain single pipes.
        var parts = d.Split("||", 2);
        var bar = parts[0].IndexOf('|');
        var name = bar < 0 ? parts[0] : parts[0][..bar];
        var aliases = bar < 0 ? Regex.Escape(name) : string.Join('|', parts[0][(bar + 1)..].Split(';'));
        return new Entry(name, category,
            new Regex($@"(?<![A-Za-z0-9])(?:{aliases})(?![A-Za-z0-9+#])", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant),
            parts.Length > 1 ? parts[1].Split(';') : []);
    });
}
