public class Solution
{
    public int[] SortJumbled(int[] mapping, int[] nums)
    {
        var map = new Dictionary<int, int>();
        foreach (var num in nums)
            map.TryAdd(num, Map(num));

        return nums.OrderBy(num => map[num]).ToArray();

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