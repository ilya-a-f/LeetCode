public class Solution
{
    public int[] SortJumbled(int[] mapping, int[] nums)
    {
        return nums.OrderBy(Map).ToArray();

        int Map(int num)
        {
            if (num == 0)
                return mapping[0];

            var result = 0;

            for (var n = 1; num > 0; num /= 10, n *= 10)
                result += mapping[num % 10] * n;

            return result;
        }
    }
}