public class Solution
{
    public IList<int> LastVisitedIntegers(int[] nums)
    {
        var k = 0;
        var ans = new List<int>();
        var seen = new List<int>();

        foreach (var num in nums)
        {
            switch (num)
            {
                case > 0:
                    k = 0;
                    seen.Add(num);
                    break;

                case -1 when k < seen.Count:
                    k += 1;
                    ans.Add(seen[^k]);
                    break;

                case -1 when k >= seen.Count:
                    k += 1;
                    ans.Add(-1);
                    break;
            }
        }

        return ans;
    }
}