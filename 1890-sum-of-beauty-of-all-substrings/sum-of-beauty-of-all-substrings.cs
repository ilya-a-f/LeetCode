public class Solution
{
    public int BeautySum(string s)
    {
        var result = 0;
        var freq = new int['z' - 'a' + 1];

        for (var i = 0; i < s.Length; i++, Array.Clear(freq))
        for (var j = i; j < s.Length; j++)
        {
            freq[s[j] - 'a']++;
            result += Beauty();
        }

        return result;

        int Beauty()
        {
            var max = int.MinValue;
            var min = int.MaxValue;

            foreach (var f in freq)
            {
                if (f != 0)
                {
                    max = Math.Max(f, max);
                    min = Math.Min(f, min);
                }
            }

            return max - min;
        }
    }
}