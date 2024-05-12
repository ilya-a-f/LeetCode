public class Solution
{
    public int MaxRepeating(string sequence, string word)
    {
        var k = 0;
        var b = word;

        while (sequence.Contains(b))
        {
            k += 1;
            b += word;
        }

        return k;
    }
}