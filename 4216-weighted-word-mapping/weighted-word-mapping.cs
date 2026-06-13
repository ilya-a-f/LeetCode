public class Solution
{
    public string MapWordWeights(string[] words, int[] weights) => string.Concat
    (
        from word in words
        let charWeights = from c in word select weights[c - 'a']
        let wordWeight = charWeights.Sum()
        select (char)('z' - wordWeight % 26)
    );
}