public class Solution
{
    public int MaxRepeating(string sequence, string word)
    {
        var k = 0;
        var buf = new StringBuilder(word);

        while (sequence.Contains(buf.ToString()))
        {
            k += 1;
            buf.Append(word);
        }

        return k;
    }
}