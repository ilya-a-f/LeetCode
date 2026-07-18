public class Solution
{
    public int FindGCD(int[] nums)
    {
        var max = nums.Max();
        var min = nums.Min();
        return Gcd(max, min);

        static int Gcd(int a, int b)
        {
            while (b != 0)
                (a, b) = (b, a % b);

            return a;
        }
    }
}