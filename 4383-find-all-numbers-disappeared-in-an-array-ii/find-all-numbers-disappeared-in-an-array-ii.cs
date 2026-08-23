public class Solution
{
    public IList<IList<int>> FindDisappearedNumbers(int[] nums, int lower, int upper)
    {
        var result = new List<IList<int>>();
        var set = nums.ToHashSet();
        set.Add(upper + 1);
        var last = lower - 1;

        for (var num = lower; num <= upper + 1; num++)
        {
            if (set.Contains(num))
            {
                if (last + 1 <= num - 1)
                    result.Add([last + 1, num - 1]);

                last = num;
            }
        }

        return result;
    }
}