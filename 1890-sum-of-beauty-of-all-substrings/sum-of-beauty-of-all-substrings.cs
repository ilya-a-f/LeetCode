public class Solution
{
    public int BeautySum(string s)
    {
        var result = 0;
        var freq = new int['z' - 'a' + 1];

        for (var i = 0; i < s.Length; i++)
        {
            var max = 0;
            Array.Clear(freq);

            for (var j = i; j < s.Length; j++)
            {
                max = Math.Max(max, ++freq[s[j] - 'a']);

                var min = int.MaxValue;
                foreach (var f in freq)
                {
                    if (f != 0)
                        min = Math.Min(min, f);
                }

                result += max - min;
            }
        }

        return result;
    }
}