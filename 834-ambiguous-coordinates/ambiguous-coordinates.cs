public class Solution
{
    public IList<string> AmbiguousCoordinates(string s)
    {
        var result = new List<string>();

        for (var i = 1; i < s.Length - 1; i++)
        {
            var coords =
                from coord1 in GetCoords(s[1..i])
                from coord2 in GetCoords(s[i..^1])
                select $"({coord1}, {coord2})";

            result.AddRange(coords);
        }

        return result;
    }

    static List<string> GetCoords(ReadOnlySpan<char> span)
    {
        var coords = new List<string>();

        if (IsValidIntegerPart(span))
        {
            coords.Add($"{span}");
        }

        for (var i = 1; i < span.Length; i++)
        {
            if (IsValidIntegerPart(span[..i]) &&
                IsValidFractionalPart(span[i..]))
                coords.Add($"{span[..i]}.{span[i..]}");
        }

        return coords;
    }

    static bool IsValidIntegerPart(ReadOnlySpan<char> span) =>
        span.Length == 1 || span.Length >= 2 && span[0] != '0';

    static bool IsValidFractionalPart(ReadOnlySpan<char> span) =>
        span.Length >= 1 && span[^1] != '0';
}