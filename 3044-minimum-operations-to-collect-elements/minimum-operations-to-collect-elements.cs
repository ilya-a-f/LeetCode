public class Solution
{
    public int MinOperations(IList<int> nums, int k)
    {
        var set = new HashSet<int>();
        return nums.Reverse()
            .TakeWhile(num =>
            {
                var res = set.Count < k;
                if (num <= k) set.Add(num);
                return res;
            })
            .Count();
    }
}