public class Solution
{
    public int[] SumEvenAfterQueries(int[] nums, int[][] queries)
    {
        var sumEven = 0;
        var n = queries.Length;
        var answer = new int[n];

        foreach (var num in nums)
        {
            if (int.IsEvenInteger(num))
                sumEven += num;
        }

        for (var i = 0; i < n; i++)
        {
            var value = queries[i][0];
            var index = queries[i][1];

            if (int.IsEvenInteger(nums[index]))
                sumEven -= nums[index];

            nums[index] += value;

            if (int.IsEvenInteger(nums[index]))
                sumEven += nums[index];

            answer[i] = sumEven;
        }

        return answer;
    }
}