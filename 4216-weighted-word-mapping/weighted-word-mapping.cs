public class Solution
{
    public string MapWordWeights(string[] words, int[] weights) => string.Concat
    (
        from word in words
        let weightChars = from c in word select weights[c - 'a']
        let weightWord = weightChars.Sum()
        select (char)('z' - weightWord % 26)
    );
}