public class Solution
{
    public int MaxRepeating(string sequence, string word)
    {
        var k = 0;
        var w = word;

        while (sequence.Contains(w))
        {
            k += 1;
            w += word;
        }

        return k;
    }
}