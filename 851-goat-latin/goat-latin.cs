public class Solution
{
    public static HashSet<char> vowels = "aeiouAEIOU".ToHashSet();

    public string ToGoatLatin(string sentence) =>
        string.Join(" ", sentence.Split().Select((word, i) => word switch
        {
            [var ch, ..] when vowels.Contains(ch) => word + "ma" + new string('a', i + 1),
            [var ch, ..] => word[1..] + ch + "ma" + new string('a', i + 1),
            _ => throw new Exception("Something went wrong"),
        }));
}