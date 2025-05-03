public class Solution
{
    public int MinDominoRotations(int[] tops, int[] bots)
    {
        return new[] { TryNumber(tops[0]), TryNumber(bots[0]) }.Min() ?? -1;

        int? TryNumber(int num)
        {
            var top = tops.Length;
            var bot = tops.Length;

            for (var i = 0; i < tops.Length; i++)
            {
                if (tops[i] != num && bots[i] != num)
                    return null;

                top -= tops[i] == num ? 1 : 0;
                bot -= bots[i] == num ? 1 : 0;
            }

            return Math.Min(top, bot);
        }
    }
}