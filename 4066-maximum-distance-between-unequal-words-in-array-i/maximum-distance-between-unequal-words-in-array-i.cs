public class Solution
{
    public int MaxDistance(string[] words)
    {
        var result = 0;

        for (var i = 0; i < words.Length; i++)
        {
            if (words[i] != words[0])
                result = Math.Max(result, i + 1);
            
            if (words[i] != words[^1])
                result = Math.Max(result, words.Length - i);
        } 

        return result;
    }
}