public class Solution
{
    public bool IsConsecutive(int[] nums)
    {
        var min = nums.Min();
        var max = nums.Max();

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