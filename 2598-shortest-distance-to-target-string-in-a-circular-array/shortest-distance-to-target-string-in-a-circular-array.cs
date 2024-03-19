public class Solution
{
    public int ClosetTarget(string[] words, string target, int startIndex)    
    {
        var n = words.Length;

        for (var i = 0; i < words.Length; i++)
        {
            if (words[(startIndex + i) % n] == target ||
                words[(startIndex - i + n) % n] == target)
                return i;
        }
        
        return -1;
    }
}