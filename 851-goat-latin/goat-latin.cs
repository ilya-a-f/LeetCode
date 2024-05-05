public class Solution
{
    public bool IsVowel(char c) => "aeiouAEIOU".Contains(c);

    public string ToGoatLatin(string sentence) =>
        string.Join(" ", sentence.Split().Select((w, i) => w switch
        {
            [var c, ..] when IsVowel(c) => w + "ma" + new string('a', i + 1),
            [var c, ..] => w[1..] + c + "ma" + new string('a', i + 1),
        }));
}