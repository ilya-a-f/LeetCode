public class Solution
{
    public int MaximumBags(int[] capacity, int[] rocks, int additionalRocks) =>
        capacity
            .Zip(rocks, (a, b) => a - b)
            .Order()
            .TakeWhile(b => (additionalRocks -= b) >= 0)
            .Count();
}