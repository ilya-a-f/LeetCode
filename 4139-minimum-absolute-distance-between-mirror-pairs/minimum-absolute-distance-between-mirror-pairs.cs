public class Solution
{
    public int MinMirrorPairDistance(int[] nums)
    {
        var result = int.MaxValue;
        var dict = new Dictionary<int, int>();

        for (var j = 0; j < nums.Length; j++)
        {
            if (dict.TryGetValue(nums[j], out var i))
                result = Math.Min(result, j - i);

            var reverse = Reverse(nums[j]);
            dict[reverse] = j;
        }

        return result == int.MaxValue ? -1 : result;
    }

    int Reverse(int num)
    {
        var reverse = 0;

        for (; num > 0; num /= 10)
            reverse = reverse * 10 + num % 10;

        return reverse;
    }
}