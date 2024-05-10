public class Solution
{
    public bool BuddyStrings(string s, string goal)
    {
        if (s.Length != goal.Length)
            return false;

        var diffList = new List<int>();
        var sCounter = new int['z' - 'a' + 1];

        for (var i = 0; i < s.Length; i++)
        {
            if (s[i] != goal[i])
                diffList.Add(i);

            if (diffList.Count > 2)
                return false;

            sCounter[s[i] - 'a'] += 1;
        }

        return diffList switch
        {
            [] => sCounter.Any(n => n >= 2),
            [var i, var j] => s[i] == goal[j] && s[j] == goal[i],
            _ => false,
        };
    }
}