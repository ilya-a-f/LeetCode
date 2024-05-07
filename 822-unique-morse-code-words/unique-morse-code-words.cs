public class Solution
{
    public int UniqueMorseRepresentations(string[] words) =>
        words.DistinctBy(w => string.Concat(w.Select(c => morse[c - 'a']))).Count();

    private static string[] morse =
    [
        ".-", "-...", "-.-.", "-..", ".", "..-.", "--.", "....", "..",
        ".---", "-.-", ".-..", "--", "-.", "---", ".--.", "--.-", ".-.",
        "...", "-", "..-", "...-", ".--", "-..-", "-.--", "--..",
    ];
}