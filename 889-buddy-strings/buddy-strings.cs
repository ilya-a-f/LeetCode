public class Solution
{
    public bool BuddyStrings(string s, string goal)
    {
        if (s.Length != goal.Length)
            return false;

        var foundTwo = false;
        var diffList = new List<int>();
        var sCounter = new int['z' - 'a' + 1];

        for (var i = 0; i < s.Length; i++)
        {
            if (s[i] != goal[i])
                diffList.Add(i);

            if (++sCounter[s[i] - 'a'] >= 2)
                foundTwo = true;
        }

        return diffList switch
        {
            [] => foundTwo,
            [var i, var j] => s[i] == goal[j] && s[j] == goal[i],
            _ => false,
        };
    }
}