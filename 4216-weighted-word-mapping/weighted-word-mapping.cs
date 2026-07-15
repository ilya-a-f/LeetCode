public class Solution
{
    public string MapWordWeights(string[] words, int[] weights) => string.Concat
    (
        from word in words
        let wordWeight = word.Sum(c => weights[c - 'a'])
        select (char)('z' - wordWeight % 26)
    );
}