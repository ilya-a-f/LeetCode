public class Solution
{
    public int[] SingleNumber(int[] nums)
    {
        var set = new HashSet<int>();

        foreach (var num in nums)
        {
            if (!set.Add(num))
            {
                set.Remove(num);
            }
        }

        return set.ToArray();
    }
}