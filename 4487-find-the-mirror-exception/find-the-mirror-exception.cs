public class Solution
{
    public int FindMirrorException(int[] nums)
    {
        var hashSet = nums.ToHashSet();

        foreach (var num in nums)
        {
            var reverse = 0;

            for (var tmp = num; tmp > 0; tmp /= 10)
                reverse = reverse * 10 + tmp % 10;

            if (!hashSet.Contains(reverse))
                return num;
        }

        return -1;
    }
}