public class Solution
{
    public int FindMaxConsecutiveOnes(int[] nums)
    {
        var flipped = 0;
        var notflipped = 0;
        var result = int.MinValue;

        foreach (var num in nums)
        {
            if (num == 0)
            {
                flipped = notflipped + 1;
                notflipped = 0;
            }

            if (num == 1)
            {
                flipped += 1;
                notflipped += 1;
            }

            result = Math.Max(result, flipped);
            result = Math.Max(result, notflipped);
        }       

        return result;         
    }
}