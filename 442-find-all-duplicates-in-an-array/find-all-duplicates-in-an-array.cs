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

        return nums.Where((num, i) => num != i + 1).ToList();
    }
}