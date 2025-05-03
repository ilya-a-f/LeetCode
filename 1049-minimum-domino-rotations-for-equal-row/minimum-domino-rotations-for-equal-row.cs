public class Solution
{
    public int MinDominoRotations(int[] tops, int[] bots)
    {
        return new[] { TryValue(tops[0]), TryValue(bots[0]) }.Min() ?? -1;

        int? TryValue(int val)
        {
            var top = tops.Length;
            var bot = tops.Length;

            for (var i = 0; i < tops.Length; i++)
            {
                if (tops[i] != val && bots[i] != val)
                    return null;

                top -= tops[i] == val ? 1 : 0;
                bot -= bots[i] == val ? 1 : 0;
            }

            return Math.Min(top, bot);
        }
    }
}