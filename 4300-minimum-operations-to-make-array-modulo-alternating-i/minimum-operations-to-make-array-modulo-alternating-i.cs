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
                operations += GetOperations(nums[i], mod, k);
            }

            result = Math.Min(result, operations);
        }

        return result;

        static int GetOperations(int num, int mod, int k)
        {
            var abs = Math.Abs(num % k - mod);
            return Math.Min(abs, k - abs);
        }
    }
}