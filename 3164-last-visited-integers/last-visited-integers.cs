public class Solution
{
    public IList<int> LastVisitedIntegers(int[] nums)
    {
        var seen = new List<int>();
        var ans = new List<int>();
        var k = 0;

        foreach (var num in nums)
        {
            switch (num)
            {
                case -1 when k < seen.Count:
                    k += 1;
                    ans.Add(seen[^k]);
                    break;

                case -1 when k >= seen.Count:
                    k += 1;
                    ans.Add(-1);
                    break;

                default:
                    k = 0;
                    seen.Add(num);
                    break;
            }
        }

        return ans;
    }
}