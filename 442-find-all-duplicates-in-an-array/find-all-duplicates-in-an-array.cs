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

        for (var i = 0; i < nums.Length; i++)
        {
            var j = nums[i] - 1;
            if (i != j && nums[i] == nums[j])
                result.Add(nums[i]);
        }

        

        //Console.WriteLine(string.Join(",", nums));

        return result;
    }
}