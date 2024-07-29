public class Solution
{
    public bool CanAliceWin(int[] nums)
    {
        int sum1 = 0, sum2 = 0, sumN = 0;

        foreach (var num in nums)
        {
            _ = (int)(Math.Log10(num) + 1) switch
            {
                1 => sum1 += num,
                2 => sum2 += num,
                _ => sumN += num,
            };
        }

        return sum1 > sum2 + sumN || sum2 > sum1 + sumN;
    }
}