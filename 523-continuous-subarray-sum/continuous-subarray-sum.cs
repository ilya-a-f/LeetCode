public class Solution
{
    public bool CheckSubarraySum(int[] nums, int k)
    {
        var dict = new Dictionary<int, int>() { [0] = -1 };
        var sum = 0;

        for (var i = 0; i < nums.Length; i++)
        {
            sum += nums[i] % k;
            var rem = sum % k;

            //Console.WriteLine($"num={num} sum={sum} rem={rem}");

            if (!dict.TryAdd(rem, i) && i - dict[rem] > 1)
                return true;
        }

        return false;
    }
}