public class Solution
{
    public int[] SortJumbled(int[] mapping, int[] nums)
    {
        return nums.OrderBy(Map).ToArray();

        int Map(int num)
        {
            var mapped = (num == 0) ? mapping[0] : 0;

            for (var n = 1; num > 0; num /= 10, n *= 10)
                mapped += mapping[num % 10] * n;

            return mapped;
        }
    }
}