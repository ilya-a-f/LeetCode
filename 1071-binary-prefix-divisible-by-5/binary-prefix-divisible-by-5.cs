public class Solution
{
    public IList<bool> PrefixesDivBy5(int[] nums, int x = 0) =>
        nums.Select(num => (x = (x * 2 + num) % 5) == 0).ToList();
}