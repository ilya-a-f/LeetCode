public class Solution
{
    public int BinaryGap(int n)
    {
        var max = 0;
        int? curr = null;

        while (n > 0)
        {
            if (n % 2 == 1)
            {
                max = Math.Max(max, curr ?? int.MinValue);
                curr = 0;
            }

            n >>= 1;
            curr ++;
        }

        return max;        
    }
}