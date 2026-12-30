using System.Globalization;
using System.Text.RegularExpressions;

namespace JobFinder.Application.Jobs;

/// <summary>Reads the facts that job feeds only provide as free text.</summary>
public static partial class JobTextParser
{
    private static readonly (string City, string Pattern)[] Cities =
    [
        ("Bengaluru", "Bengaluru|Bangalore"), ("Hyderabad", "Hyderabad|Secunderabad"), ("Pune", "Pune"), ("Mumbai", "Mumbai"),
        ("Chennai", "Chennai"), ("Gurugram", "Gurugram|Gurgaon"), ("Noida", "Noida"), ("Delhi", "Delhi"),
        ("Kolkata", "Kolkata"), ("Ahmedabad", "Ahmedabad"), ("Jaipur", "Jaipur"), ("Kochi", "Kochi|Cochin"),
        ("Coimbatore", "Coimbatore"), ("Indore", "Indore"), ("Chandigarh", "Chandigarh"), ("Mohali", "Mohali"),
        ("Lucknow", "Lucknow"), ("Nagpur", "Nagpur"), ("Vadodara", "Vadodara"), ("Bhubaneswar", "Bhubaneswar"),
        ("Thiruvananthapuram", "Thiruvananthapuram|Trivandrum"), ("Visakhapatnam", "Visakhapatnam|Vizag"),
    ];

    /// <summary>Returns "Pune, Mumbai" or "India", or null when the job is not in India.</summary>
    public static string? IndianLocation(string? location)
    {
        if (string.IsNullOrWhiteSpace(location)) return null;
        var found = Cities.Where(c => Regex.IsMatch(location, $@"\b(?:{c.Pattern})\b", RegexOptions.IgnoreCase)).Select(c => c.City).ToList();
        return found.Count > 0 ? string.Join(", ", found) : India().IsMatch(location) ? "India" : null;
    }

    public static bool IsItRole(string title) => ItRole().IsMatch(title) && !OtherRole().IsMatch(title);

    /// <summary>The first "3+ years", "3-5 yrs" or "minimum 3 years" in the text.</summary>
    public static (decimal? Min, decimal? Max) Experience(string text)
    {
        foreach (Match m in Years().Matches(text))
        {
            var min = decimal.Parse(m.Groups["min"].Value, CultureInfo.InvariantCulture);
            decimal? max = m.Groups["max"].Success ? decimal.Parse(m.Groups["max"].Value, CultureInfo.InvariantCulture) : null;
            if (min <= 20 && (max is null || (max >= min && max <= 30))) return (min, max);
        }
        return (null, null);
    }

    /// <summary>The sentence that asks for a degree, if there is one.</summary>
    public static string? Education(string text)
    {
        var line = text.Split('\n').FirstOrDefault(l => MentionsDegree(l))?.Trim(' ', '•', '-', '\t');
        return line is null ? null : line.Length <= 300 ? line : line[..297] + "...";
    }

    public static bool MentionsDegree(string text) => Degree().IsMatch(text);

    [GeneratedRegex(@"\bIndia\b", RegexOptions.IgnoreCase)]
    private static partial Regex India();

    [GeneratedRegex(@"\b(engineer(ing)?|developer|sde|sdet|programmer|architect|devops|sre|data|machine learning|ml|ai|qa|tester|testing|test|database|dba|ui|ux|full[- ]?stack|front[- ]?end|back[- ]?end|cloud|cyber\w*|software|technical|technology|scrum|product (manager|owner)|business analyst|systems? analyst|\.net|java|python|react)\b", RegexOptions.IgnoreCase)]
    private static partial Regex ItRole();

    [GeneratedRegex(@"\b(sales|pre-?sales|account (executive|manager|management)|recruit\w*|talent|financ\w*|account(ing|ant)|tax|legal|counsel|marketing|mechanical|civil|electrical|electronics|manufacturing|production|hr|hrbp|payroll|procurement|nurse|clinical|investigation|laboratory|chemist|collections|field service|data entry)\b", RegexOptions.IgnoreCase)]
    private static partial Regex OtherRole();

    [GeneratedRegex(@"(?<![\d.])(?<min>\d{1,2}(\.\d)?)\s*(\+|plus)?\s*((-|–|—|to)\s*(?<max>\d{1,2}(\.\d)?)\s*\+?)?\s*(years?|yrs?)\b(?!\s+(ago|old|in a row|in business))", RegexOptions.IgnoreCase)]
    private static partial Regex Years();

    [GeneratedRegex(@"\b(bachelor|master)(['’]?s)?\b|\bB\.?\s?Tech\b|\bM\.?\s?Tech\b|\bB\.E\b|\bBCA\b|\bMCA\b|\bB\.?Sc\b|\bM\.?Sc\b|\b(BS|MS|BE|B\.S\.?|M\.S\.?)\b(?=\s*(/|or|in|degree))|\bdegree in\b|\bengineering degree\b", RegexOptions.IgnoreCase)]
    private static partial Regex Degree();
}
