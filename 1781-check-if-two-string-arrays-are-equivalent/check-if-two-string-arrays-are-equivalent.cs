public class Solution
{
    public bool ArrayStringsAreEqual(string[] word1, string[] word2) =>
        word1.SelectMany(word => word).SequenceEqual(word2.SelectMany(word => word));
}