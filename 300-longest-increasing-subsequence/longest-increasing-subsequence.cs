public class Solution
{
    public int LengthOfLIS(int[] nums)
    {
        var list = new List<int>();
        list.Add(nums[0]);

        for (var i = 1; i < nums.Length; i++)
        {
            if (nums[i] > list[^1])
                list.Add(nums[i]);
            else
            {
                var index = list.BinarySearch(nums[i]);
                index = index < 0 ? ~index : index;
                list[index] = nums[i];
            }
        }

        return list.Count;
    }
}