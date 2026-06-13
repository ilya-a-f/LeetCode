public class Solution
{
    public string MapWordWeights(string[] words, int[] weights) => string.Concat
    (
        from w in words
        let weight = from c in w select weights[c - 'a']
        let sum = weight.Sum()
        select (char)('z' - sum % 26)
    );
}