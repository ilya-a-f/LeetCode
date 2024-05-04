public class Solution
{
    public IList<int> LastVisitedIntegers(int[] nums)
    {
        var seen = new List<int>();
        var ans = new List<int>();
        var k = 0;

        foreach (var num in nums)
        {
            if (int.IsPositive(num))
            {
                seen.Insert(0, num);
                k = 0;
            }
            else if (num == -1)
            {
                k += 1;
                var a = k <= seen.Count ? seen[k - 1] : -1;
                ans.Add(a);
            }
        }

        return ans;
    }
}