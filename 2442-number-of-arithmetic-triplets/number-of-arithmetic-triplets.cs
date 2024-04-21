public class Solution
{
    public int ArithmeticTriplets(int[] nums, int diff)
    {
        var result = 0;
        var set = new HashSet<int>();

        foreach (var num in nums)
        {
            if (set.Contains(num - diff) &&
                set.Contains(num - 2 * diff))
                result += 1;

            set.Add(num);
        }

        return result;
    }
}