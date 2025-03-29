public class Solution
{
    public bool DivideArray(int[] nums)
    {
        var set = new HashSet<int>();
        nums.All(n => set.Add(n) || set.Remove(n));
        return set.Count == 0;
    }
}