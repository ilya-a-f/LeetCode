public class Solution
{
    public bool DivideArray(int[] nums)
    {
        var set = new HashSet<int>();
        Array.TrueForAll(nums, n => set.Add(n) || set.Remove(n));
        return set.Count == 0;
    }
}