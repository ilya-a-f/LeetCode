public class Solution
{
    public bool CanSortArray(int[] nums)
    {
        int pop = int.MinValue;
        int max = int.MinValue;
        int cur = int.MinValue;

        foreach (var num in nums)
        {
            if (int.PopCount(num) == pop)
            {
                cur = Math.Max(cur, num);
            }
            else
            {
                max = Math.Max(max, cur);
                pop = int.PopCount(num);
                cur = num;
            }

            if (num < max)
                return false;
        }

        return true;
    }
}