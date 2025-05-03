public class Solution
{
    public int MinDominoRotations(int[] tops, int[] bots)
    {
        System.Diagnostics.Debug.Assert(tops.Length == bots.Length);
        return new[] { TryNumber(tops[0]), TryNumber(bots[0]) }.Min() ?? -1;

        int? TryNumber(int num)
        {
            var top = 0;
            var bot = 0;

            for (var i = 0; i < tops.Length; i++)
            {
                if (tops[i] != num && bots[i] != num)
                    return null;

                top += tops[i] != num ? 1 : 0;
                bot += bots[i] != num ? 1 : 0;
            }

            return Math.Min(top, bot);
        }
    }
}