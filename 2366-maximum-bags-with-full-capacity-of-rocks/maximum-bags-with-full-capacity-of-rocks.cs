public class Solution
{
    public int MaximumBags(int[] capacity, int[] rocks, int additionalRocks) =>
        capacity
            .Zip(rocks, (c, r) => c - r)
            .Order()
            .TakeWhile(b => (additionalRocks -= b) >= 0)
            .Count();
}