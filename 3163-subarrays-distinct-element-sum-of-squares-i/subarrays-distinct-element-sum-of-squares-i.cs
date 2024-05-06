public class Solution
{
    public int SumCounts(IList<int> nums)
    {
        var sum = 0;
        var set = new HashSet<int>();

        for (var i = 0; i < nums.Count; i++, set.Clear())
        for (var j = i; j < nums.Count; j++)
        {
            set.Add(nums[j]);
            sum += set.Count * set.Count;
        }

        return sum;
    }
}