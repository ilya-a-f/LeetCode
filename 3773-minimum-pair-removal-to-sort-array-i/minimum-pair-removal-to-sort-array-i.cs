public class Solution
{
    public int MinimumPairRemoval(int[] nums)
    {
        var result = 0;
        var list = new List<int>(nums);

        while (!IsNonDecreasing(list))
        {
            var i = Enumerable
                .Range(0, list.Count - 1)
                .MinBy(i => list[i] + list[i + 1]);

            list[i] += list[i + 1];
            list.RemoveAt(i + 1);
            result += 1;
        }

        return result;

        bool IsNonDecreasing(
            List<int> list,
            int prev = int.MinValue) =>
            list.All(curr => prev <= (prev = curr));
    }
}