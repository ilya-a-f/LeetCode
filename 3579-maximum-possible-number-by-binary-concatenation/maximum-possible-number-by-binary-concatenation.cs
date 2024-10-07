public class Solution
{
    public int MaxGoodNumber(int[] nums)
    {
        var comparer = Comparer<int>.Create(
            (a, b) => Concat(b, a) - Concat(a, b));

        return nums.Order(comparer).Aggregate(Concat);

        int Concat(int a, int b) => a << int.Log2(b) << 1 | b;
    }
}