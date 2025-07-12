public class Solution
{
    public long[] Distance(int[] nums)
    {
        var n = nums.Length;
        var result = new long[n];
        var dictSum = new Dictionary<int, long>();
        var dictCnt = new Dictionary<int, long>();

        for (var i = 0; i < n; i++)
        {
            var num = nums[i];
            dictSum.TryAdd(num, 0);
            dictCnt.TryAdd(num, 0);

            result[i] += i * dictCnt[num] - dictSum[num];
            dictCnt[num] += 1;
            dictSum[num] += i;
        }

        dictSum.Clear();
        dictCnt.Clear();

        for (var i = n - 1; i >= 0; i--)
        {
            var num = nums[i];
            dictSum.TryAdd(num, 0);
            dictCnt.TryAdd(num, 0);

            result[i] += dictSum[num] - i * dictCnt[num];
            dictCnt[num] += 1;
            dictSum[num] += i;
        }

        return result;
    }
}