public class Solution
{
    public bool ArrayStringsAreEqual(string[] word1, string[] word2)
    {
        var seq1 = word1.SelectMany(word => word);
        var seq2 = word2.SelectMany(word => word);
        return seq1.SequenceEqual(seq2);
    }
}