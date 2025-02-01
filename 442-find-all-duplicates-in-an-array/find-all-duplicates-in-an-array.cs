public class Solution
{
    public IList<int> FindDuplicates(int[] nums)
    {
        for (var i = 0; i < nums.Length;)
        {
            var j = nums[i] - 1;

            if (nums[i] != nums[j])
                (nums[i], nums[j]) = (nums[j], nums[i]);
            else
                i += 1;
        }

        var result = new List<int>();

        foreach (var (i, num) in nums.Index())
        {
            if (num != i + 1)
                result.Add(num);
        }

        return result;
    }
}