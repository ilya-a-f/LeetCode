using static System.Runtime.InteropServices.MemoryMarshal;
using static System.Security.Cryptography.SHA256;
using System.Text.RegularExpressions;

public class Solution
{
    private static readonly Regex DirectoryInfoRegex = new(
        @"^(?<dir>\S+)(?:\s(?<file>[^(\s]+)\((?<text>[^)]*)\))+$");

    public IList<IList<string>> FindDuplicate(string[] paths)
    {
        // hash of content -> list of full file names
        var dict = new Dictionary<string, IList<string>>();

        foreach (var path in paths)
        {
            var match = DirectoryInfoRegex.Match(path);
            if (match.Success == false) throw new Exception(
                $"Invalid directory info: '{path}'");

            var dir   = match.Groups["dir"];
            var count = match.Groups["file"].Captures.Count;

            for (var i = 0; i < count; i++)
            {
                var file = match.Groups["file"].Captures[i];
                var text = match.Groups["text"].Captures[i];
                var data = HashData(AsBytes(text.ValueSpan));
                var hash = Convert.ToHexStringLower(data);

                if (!dict.TryGetValue(hash, out var files))
                    dict[hash] = files = new List<string>();

                files.Add($"{dir.ValueSpan}/{file.ValueSpan}");
            }
        }

        return dict.Values.Where(v => v.Count > 1).ToList();
    }
}