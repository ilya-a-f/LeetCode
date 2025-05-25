public class Solution
{
    const int size = 'z' - 'a' + 1;

    public int LongestPalindrome(string[] words)
    {
        var pairs = 0;
        var freq = new int[size, size];

        foreach (var word in words)
        {
            var x = word[0] - 'a';
            var y = word[1] - 'a';

            if (freq[x, y] > 0)
            {
                pairs += 1;
                freq[x, y] -= 1;
            }
            else
            {
                freq[y, x] += 1;
            }
        }

        for (var i = 0; i < size; i++)
        {
            if (freq[i,i] > 0)
                return pairs * 4 + 2;
        }

        return pairs * 4;
    }
}
