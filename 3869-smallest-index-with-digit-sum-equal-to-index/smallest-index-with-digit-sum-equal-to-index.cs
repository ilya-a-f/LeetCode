public class Solution
{
    public int SmallestIndex(int[] nums)
    {
        for (var i = 0; i < nums.Length; i++)
            if (i == nums[i].ToString().Sum(c => c - '0'))
                return i;
        
        return -1;
    }
}