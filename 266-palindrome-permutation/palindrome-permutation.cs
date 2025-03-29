public class Solution
{
    public bool CanPermutePalindrome(string s)
    {
        var set = new HashSet<char>();
        s.All(c => set.Add(c) || set.Remove(c));
        return set.Count <= 1;
    }
}