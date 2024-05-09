public class Solution
{
    public IList<string> GetLongestSubsequence(string[] words, int[] groups)
    {
        var last = null as int?;
        var result = new List<string>();

        for (var i = 0; i < words.Length; i++)
        {
            if (groups[i] != last)
            {
                result.Add(words[i]);
                last = groups[i];
            }            
        }

        return result;        
    }
}