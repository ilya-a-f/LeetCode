public class Solution
{
    public int MinimumOperations(int[] nums)
    {
        var set = new HashSet<int>();

        foreach (var num in nums.Reverse())
            if (!set.Add(num))
                break;

        return (nums.Length - set.Count + 2) / 3;
    }
}