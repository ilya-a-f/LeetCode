public class Solution
{
    public bool DivideArray(int[] nums)
    {
        var set = new HashSet<int>();

        foreach (var num in nums)
            if (!set.Remove(num))
                set.Add(num);

        return set.Count == 0;
    }
}