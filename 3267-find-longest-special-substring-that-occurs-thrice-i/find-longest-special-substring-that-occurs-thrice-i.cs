public class Solution
{
    public int MaximumLength(string s)
    {
        for (var len = s.Length; len >= 0; len--)
            if (CheckLength(len))
                return len;

        return -1;

        bool CheckLength(int length)
        {
            var freq = new Dictionary<char, int>();
            var counts = new Dictionary<char, int>();

            for (var i = 0; i < s.Length; i++)
            {
                var chr = s[i];
                counts.TryAdd(chr, 0);
                //Console.WriteLine($"i={i} chr={chr}");

                freq.TryAdd(chr, 0);
                freq[chr] += 1;

                if (i - length >= 0)
                {
                    var prev = s[i - length];
                    if (--freq[prev] == 0)
                        freq.Remove(prev);
                }                    

                //Console.WriteLine(string.Join(", ", freq.Select(kv=>$"{kv.Key}-{kv.Value}")));

                if (i >= length - 1 && freq.Count == 1)
                    counts[chr] += 1;

                if (counts[chr] >= 3)
                    return true;
            }

            return false;
        }
    }
}