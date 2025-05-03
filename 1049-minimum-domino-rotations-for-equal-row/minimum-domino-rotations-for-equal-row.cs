public class Solution
{
    public int MinDominoRotations(int[] tops, int[] bottoms)
    {
        var n = tops.Length;
        var first = TryValue(tops[0]);
        var second = TryValue(bottoms[0]);
        var result = Math.Min(first ?? int.MaxValue, second ?? int.MaxValue);
        return result != int.MaxValue ? result : -1;

        int? TryValue(int val)
        {
            var top = tops.Length;
            var bot = tops.Length;

            foreach (var (t, b) in tops.Zip(bottoms))
            {
                if (t != val && b != val)
                    return null;

                top -= t == val ? 1 : 0;
                bot -= b == val ? 1 : 0;
            }

            return Math.Min(top, bot);
        }
    }
}