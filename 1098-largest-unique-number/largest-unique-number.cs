public class Solution
{
    public int LargestUniqueNumber(int[] nums)
    {
        var count = 0;
        var result = 0;
        Array.Sort(nums);
        Array.Reverse(nums);

        foreach (var num in nums)
        {
            
            if (num == result)
                count++;
            else if (count == 1)
                break;
            else
                (result, count) = (num, 1);
        }

        return count == 1 ? result : -1;
    }
}