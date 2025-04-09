public class Solution
{
    public int MinOperations(int[] nums, int k)
    {
        var distinct = new HashSet<int>();

        foreach (var num in nums)
        {
            if (num < k)
                return -1;
            else if (num > k)            
                distinct.Add(num);
        }

        return distinct.Count;
    }
}