public class Solution
{
    public int FindGCD(int[] nums)
    {
        var max = int.MinValue;
        var min = int.MaxValue;

        foreach (var num in nums)
        {
            max = Math.Max(max, num);
            min = Math.Min(min, num);
        }

        return Gcd(max, min);

        static int Gcd(int a, int b)
        {
            while (b != 0)
                (a, b) = (b, a % b);

            return a;
        }
    }
}