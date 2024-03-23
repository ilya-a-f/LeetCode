public class Solution
{
    public IList<bool> PrefixesDivBy5(int[] nums, int num = 0) => nums
        .Select(n => (num = ((num << 1) + n) % 5) == 0)
        .ToList();
}