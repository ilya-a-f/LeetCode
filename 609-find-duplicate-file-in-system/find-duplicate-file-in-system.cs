using static System.Runtime.InteropServices.MemoryMarshal;
using static System.Security.Cryptography.SHA256;
using System.Text.RegularExpressions;

public class Solution
{
    private static readonly Regex DirectoryInfoRegex = new(
        @"^(\S+)(?:\s([^(\s]+)\(([^)]*)\))+$", RegexOptions.Compiled);

    public IList<IList<string>> FindDuplicate(string[] paths)
    {
        // hash of content -> list of full file names
        var dict = new Dictionary<string, IList<string>>();
        var lookup = dict.GetAlternateLookup<ReadOnlySpan<char>>();

        // buffers for hashing
        Span<byte> bufferBytes = stackalloc byte[32];
        Span<char> bufferChars = stackalloc char[64];

        foreach (var path in paths)
        {
            var match = DirectoryInfoRegex.Match(path);
            if (!match.Success) throw new Exception(
                $"Invalid directory info: '{path}'");

            var dir   = match.Groups[1];
            var files = match.Groups[2].Captures;
            var texts = match.Groups[3].Captures;

            for (var i = 0; i < files.Count; i++)
            {
                HashData(AsBytes(texts[i].ValueSpan), bufferBytes);
                Convert.TryToHexStringLower(bufferBytes, bufferChars, out _);

                if (!lookup.TryGetValue(bufferChars, out var names))
                {
                    var hash = new string(bufferChars);
                    dict[hash] = names = new List<string>();
                }

                names.Add($"{dir.ValueSpan}/{files[i].ValueSpan}");
            }
        }

        return dict.Values.Where(v => v.Count > 1).ToList();
    }
}