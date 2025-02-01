public class Solution
{
    public IList<int> FindDisappearedNumbers(int[] nums)
    {
        for (var i = 0; i < nums.Length;)
        {
            var j = nums[i] - 1;
            
            if (nums[i] != nums[j])
                (nums[i], nums[j]) = (nums[j], nums[i]);
            else
                i++;
        }

        var result = new List<int>();

        for (var i = 0; i < nums.Length; i++)
        {
            if (nums[i] != i + 1)
                result.Add(i + 1);
        }

        return result;
    }
}