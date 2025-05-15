public class Solution
{
    public IList<string> GetLongestSubsequence(string[] words, int[] groups)
    {
        var result = new List<string>();

        for (var i = 0; i < words.Length; i++)
        {
            if (int.IsEvenInteger(groups[i] + groups[0] + result.Count))
            {
                result.Add(words[i]);
            }
        }

        return result;
    }
}