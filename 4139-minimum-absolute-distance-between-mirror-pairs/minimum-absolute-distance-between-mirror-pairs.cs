public class Solution
{
    public int MinMirrorPairDistance(int[] nums)
    {
        var result = int.MaxValue;
        var dict = new Dictionary<int, int>();

        for (var i = nums.Length - 1; i >= 0; i--)
        {
            var reverse = Reverse(nums[i]);

            if (dict.TryGetValue(reverse, out var j))
                result = Math.Min(result, j - i);

            dict[nums[i]] = i;
        }

        return result == int.MaxValue ? -1 : result;
    }

    int Reverse(int num)
    {
        var reverse = 0;

        while (num > 0)
        {
            reverse *= 10;
            reverse += num % 10;
            num /= 10;
        }

        return reverse;
    }
}