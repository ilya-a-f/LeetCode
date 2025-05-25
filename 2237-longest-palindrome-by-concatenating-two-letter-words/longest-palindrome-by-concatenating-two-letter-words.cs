public class Solution
{
    public int LongestPalindrome(string[] words)
    {
        var result = 0;
        var size = 'z' - 'a' + 1;
        var freq = new int[size, size];

        foreach (var word in words)
        {
            var x = word[0] - 'a';
            var y = word[1] - 'a';

            if (freq[x, y] > 0)
            {
                freq[x, y]--;
                result += 4;
            }
            else
            {
                freq[y, x]++;
            }
        }

        for (var i = 0; i < size; i++)
        {
            if (freq[i, i] > 0)
                return result + 2;
        }

        return result;
    }
}