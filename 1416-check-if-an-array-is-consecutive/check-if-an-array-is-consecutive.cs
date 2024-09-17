public class Solution
{
    public bool IsConsecutive(int[] nums)
    {
        var min = int.MaxValue;
        var max = int.MinValue;

        foreach (var num in nums)
        {
            min = Math.Min(min, num);
            max = Math.Max(max, num);
        }

        if (max - min + 1 != nums.Length)
            return false;

        var marked = new bool[nums.Length];

        foreach (var num in nums)
        {
            if (marked[num - min])
                return false;
            else
                marked[num - min] = true;
        }

        return true;
    }
}