public class Solution
{
    public int MinOperations(int[] nums, int k)
    {
        var result = int.MaxValue;

        for (var x = 0; x < k; x++)
        for (var y = 0; y < k; y++)
        {
            if (x == y)
                continue;

            var operations = 0;

            for (var i = 0; i < nums.Length; i++)
            {
                var mod = int.IsEvenInteger(i) ? x : y;
                var abs = Math.Abs(nums[i] % k - mod);
                operations += Math.Min(abs, k - abs);
            }

            result = Math.Min(result, operations);
        }

        return result;
    }
}