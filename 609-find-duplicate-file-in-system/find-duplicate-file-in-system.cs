using System.Security.Cryptography;
using System.Text.RegularExpressions;

public class Solution
{
    string pattern = @"(?<dir>\S+)\s(?:(?<file>\S+)\((?<content>\S+)\)\s?)+";

    public IList<IList<string>> FindDuplicate(string[] paths)
    {
        // hash of content -> list of full file names
        var dict = new Dictionary<string, IList<string>>();

        foreach (var path in paths)
        {
            var match = Regex.Match(path, pattern);
            var dir   = match.Groups["dir"].Value;
            var count = match.Groups["file"].Captures.Count;

            for (var i = 0; i < count; i++)
            {
                var file = match.Groups["file"].Captures[i].Value;
                var content = match.Groups["content"].Captures[i].Value;
                var bytes = Encoding.UTF8.GetBytes(content);
                var hashBytes = SHA256.HashData(bytes);
                var hash = Convert.ToHexStringLower(hashBytes);

                if (!dict.TryGetValue(hash, out var files))
                    dict[hash] = files = new List<string>();

                files.Add(dir + '/' + file);
            }
        }

        return dict.Values.Where(v => v.Count > 1).ToList();
    }
}