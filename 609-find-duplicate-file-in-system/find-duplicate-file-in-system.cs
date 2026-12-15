using System.Text.RegularExpressions;

public class Solution
{
    string pattern = @"(?<dir>\S+)\s(?:(?<file>\S+)\((?<content>\S+)\)\s?)+";

    public IList<IList<string>> FindDuplicate(string[] paths)
    {
        var dict = new Dictionary<string, IList<string>>();

        foreach (var path in paths)
        {
            var match = Regex.Match(path, pattern);
            var dir = match.Groups["dir"].Value;
            var filesCount = match.Groups["file"].Captures.Count;

            for (var i = 0; i < filesCount; i++)
            {
                var file = match.Groups["file"].Captures[i].Value;
                var content = match.Groups["content"].Captures[i].Value;

                if (!dict.TryGetValue(content, out var files))
                    dict[content] = files = new List<string>();

                var fullName = Path.Combine(dir, file);
                files.Add(fullName);
            }
        }

        return dict.Values.Where(v => v.Count > 1).ToList();
    }
}