public class Solution
{
    public int NumJewelsInStones(string jewels, string stones) =>
        stones.Count(jewels.Contains);
}