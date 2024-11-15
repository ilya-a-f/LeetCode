public class Solution
{
    public bool HasIncreasingSubarrays(IList<int> nums, int k)
    {
        IEnumerable<int> Lens(int len = 0, int prev = int.MinValue) =>
            nums.Select(num => len = prev < (prev = num) ? len + 1 : 1);

        return Lens().Skip(k).Zip(Lens()).Any(p => p.First >= k && p.Second >= k);
    }
}