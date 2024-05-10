public class Solution
{
    public bool BuddyStrings(string s, string goal)
    {
        if (s.Length != goal.Length)
            return false;

        var diffList = new List<int>();
        var sCounter = new int['z' - 'a' + 1];
        var foundTwo = false;

        for (var i = 0; i < s.Length; i++)
        {
            if (s[i] != goal[i])
                diffList.Add(i);

            if (diffList.Count > 2)
                return false;

            sCounter[s[i] - 'a'] += 1;
            foundTwo |= sCounter[s[i] - 'a'] == 2;
        }

        return diffList switch
        {
            [] => foundTwo,
            [var i, var j] => s[i] == goal[j] && s[j] == goal[i],
            _ => false,
        };
    }
}