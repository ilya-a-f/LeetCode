public class Solution
{
    public bool HasIncreasingSubarrays(IList<int> nums, int k)
    {
        return Lengths().Skip(k).Zip(Lengths()).Any(p => p.First >= k && p.Second >= k);

        IEnumerable<int> Lengths(int len = 0, int prev = int.MinValue) =>
            nums.Select(num => len = prev < (prev = num) ? len + 1 : 1);
    }
}