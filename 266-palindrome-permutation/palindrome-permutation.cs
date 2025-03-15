public class Solution
{
    public bool CanPermutePalindrome(string s)
    {
        var letters = new int['z' - 'a' + 1];

        foreach (var c in s)
        {
            letters[c - 'a'] += 1;
        }

        return letters.Count(c => c % 2 != 0) <= 1;
    }
}