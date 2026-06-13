public class Solution
{
    public string MapWordWeights(string[] words, int[] weights) => string.Concat
    (
        from word in words
        let charsWeight = from c in word select weights[c - 'a']
        let wordWeight = charsWeight.Sum()
        select (char)('z' - wordWeight % 26)
    );
}