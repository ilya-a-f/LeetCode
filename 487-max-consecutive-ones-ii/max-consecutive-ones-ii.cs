public class Solution
{
    public int FindMaxConsecutiveOnes(int[] nums)
    {
        var notFlipped = 0;
        var hasFlipped = 0;
        var result = int.MinValue;

        foreach (var num in nums)
        {
            if (num == 0)
            {
                hasFlipped = notFlipped + 1;
                notFlipped = 0;
            }
            else
            {
                notFlipped += 1;
                hasFlipped += 1;
            }

            //result = Math.Max(result, notFlipped);
            result = Math.Max(result, hasFlipped);
        }       

        return result;         
    }
}