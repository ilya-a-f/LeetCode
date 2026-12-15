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
            if (!match.Success) throw new Exception(
                $"Invalid directory info: '{path}'");

            var dir   = match.Groups["dir"];
            var files = match.Groups["file"].Captures;
            var texts = match.Groups["text"].Captures;

            for (var i = 0; i < files.Count; i++)
            {
                Span<byte> buff = stackalloc byte[32];
                HashData(AsBytes(texts[i].ValueSpan), buff);
                var hash = Convert.ToHexStringLower(buff);

                if (!dict.TryGetValue(hash, out var names))
                    dict[hash] = names = new List<string>();

                names.Add($"{dir.ValueSpan}/{files[i].ValueSpan}");
            }
        }

        return dict.Values.Where(v => v.Count > 1).ToList();
    }
}