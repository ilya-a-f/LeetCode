public class Solution
{
    public int MissingMultiple(int[] nums, int k)
    {
        var set = nums
            .Where(num => num % k == 0)
            .ToHashSet();

        for (var mult = k;; mult += k)
        {
            if (!set.Contains(mult))
                return mult;
        }

        throw new Exception("Unreachable code");
    }
}