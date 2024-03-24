public class Solution
{
    public string DigitSum(string s, int k)
    {
        while (s.Length > k)
        {
            s = string.Concat(s.Chunk(k).Select(gr => gr.Sum(c => c - '0')));
        }

        return s;        
    }
}