public class Solution
{
    public bool HasIncreasingSubarrays(IList<int> nums, int k)
    {
        return Lengths().Skip(k).Zip(Lengths()).Any(p => p.First >= k && p.Second >= k);

        IEnumerable<int> Lengths()
        {
            var len = 0;
            var prev = int.MinValue;

            foreach (var num in nums)
            {
                len = prev < num ? len + 1 : 1;
                yield return len;
                prev = num;
            }
        }
    }
}