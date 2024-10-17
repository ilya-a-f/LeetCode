public class Solution
{
    public int[] SortJumbled(int[] mapping, int[] nums)
    {
        return nums.OrderBy(Map).ToArray();

        int Map(int num)
        {
            var n = 1;
            var result = 0;

            if (num == 0)
                return mapping[0];

            while (num > 0)
            {
                result += mapping[num % 10] * n;
                num /= 10;
                n *= 10;
            }

            return result;
        }
    }
}