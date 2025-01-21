public class Solution
{
    public bool IsConsecutive(int[] nums)
    {
        var min = int.MaxValue;
        var max = int.MinValue;
        var set = new HashSet<int>(nums.Length);

        foreach (var num in nums)
        {
            min = Math.Min(min, num);
            max = Math.Max(max, num);

            if (!set.Add(num))
                return false;
        }

        return max - min + 1 == nums.Length;
    }
}