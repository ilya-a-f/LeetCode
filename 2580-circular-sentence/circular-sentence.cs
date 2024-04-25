public class Solution
{
    public bool IsCircularSentence(string sentence) =>
        sentence[0] == sentence[^1] &&
        sentence.Triplewise().All(t => t.b != ' ' || t.b == ' ' && t.a == t.c);
}

public static class Extensions
{
    public static IEnumerable<(T a, T b, T c)> Triplewise<T>(
        this IEnumerable<T> source) =>
            source.Zip(source.Skip(1), source.Skip(2));
}