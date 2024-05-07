public class Solution
{
    public int UniqueMorseRepresentations(string[] words) =>
        words.DistinctBy(w => string.Concat(w.SelectMany(c => morse[c - 'a']))).Count();

    private static string[] morse =
    [
        ".-", "-...", "-.-.", "-..", ".", "..-.", "--.", "....", "..",
        ".---", "-.-", ".-..", "--", "-.", "---", ".--.", "--.-", ".-.",
        "...", "-", "..-", "...-", ".--", "-..-", "-.--", "--..",
    ];
}