public class Solution
{
    public int[] SortJumbled(int[] mapping, int[] nums)
    {
        return nums.OrderBy(Map).ToArray();

        int Map(int num)
        {
            var mapped = mapping[num % 10];

            for (var n = 10; n <= num; n *= 10)
                mapped += mapping[num / n % 10] * n;

            return mapped;
        }
    }
}