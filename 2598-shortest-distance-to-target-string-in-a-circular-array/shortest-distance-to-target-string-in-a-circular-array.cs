public class Solution
{
    public int ClosetTarget(string[] words, string target, int startIndex) =>
        Enumerable.Range(0, words.Length)
            .SkipWhile(i =>
                target != words[(startIndex + i + words.Length) % words.Length] &&
                target != words[(startIndex - i + words.Length) % words.Length] )
            .FirstOrDefault(-1);
}