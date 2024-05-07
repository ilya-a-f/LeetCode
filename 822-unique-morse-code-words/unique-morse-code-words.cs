public class Solution
{
    public string[] morse =
    [
        ".-", "-...", "-.-.", "-..", ".", "..-.", "--.", "....", "..",
        ".---", "-.-", ".-..", "--", "-.", "---", ".--.", "--.-", ".-.",
        "...", "-", "..-", "...-", ".--", "-..-", "-.--", "--..",
    ];

    public int UniqueMorseRepresentations(string[] words) =>
        words.DistinctBy(w => string.Concat(w.SelectMany(c => morse[c - 'a']))).Count();
}