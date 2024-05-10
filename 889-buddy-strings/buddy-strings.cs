public class Solution
{
    public bool BuddyStrings(string s, string goal)
    {
        if (s.Length != goal.Length)
            return false;

        var foundTwo = false;
        var diffList = new List<int>();
        var sCounter = new int[byte.MaxValue];

        for (var i = 0; i < s.Length; i++)
        {
            if (s[i] != goal[i])
                diffList.Add(i);
            
            if (diffList.Count > 2)
                return false;

            if (++sCounter[s[i]] == 2)
                foundTwo = true;
        }

        return diffList switch
        {
            [var i, var j] => s[i] == goal[j] && s[j] == goal[i],
            [] => foundTwo,
            _ => false,
        };
    }
}