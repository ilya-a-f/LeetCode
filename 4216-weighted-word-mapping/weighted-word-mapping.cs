public class Solution
{
    public string MapWordWeights(string[] words, int[] weights) => string.Concat
    (
        from word in words
        let weight = from c in word select weights[c - 'a']
        let sum = weight.Sum()
        select (char)('z' - sum % 26)
    );
}