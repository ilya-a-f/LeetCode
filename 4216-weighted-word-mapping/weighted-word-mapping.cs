public class Solution
{
    public string MapWordWeights(string[] words, int[] weights) =>
        string.Concat(words.Select(w => (char)('z' - w.Sum(c => weights[c - 'a']) % 26)));
}