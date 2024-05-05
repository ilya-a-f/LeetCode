public class Solution
{
    string vowels = "aeiou";

    public string ToGoatLatin(string sentence) =>
        string.Join(" ", sentence.Split().Select((word, i) => word switch
        {
            [var ch, ..] when vowels.Contains(char.ToLower(ch)) => word + "ma" + new string('a', i + 1),
            [var ch, ..] => word[1..] + ch + "ma" + new string('a', i + 1),
            _ => throw new Exception("Something went wrong"),
        }));
}