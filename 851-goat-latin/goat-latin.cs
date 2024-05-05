public class Solution
{
    public static HashSet<char> vowels = "aeiouAEIOU".ToHashSet();

    public string ToGoatLatin(string sentence) =>
        string.Join(" ", sentence.Split().Select((w, i) => w switch
        {
            [var c, ..] when vowels.Contains(c) => w + "ma" + new string('a', i + 1),
            [var c, ..] => w[1..] + c + "ma" + new string('a', i + 1),
        }));
}