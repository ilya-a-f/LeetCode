public class Solution
{
    public bool ThreeConsecutiveOdds(int[] arr)
    {
        int odd = 0, max = 0;

        foreach (var num in arr)
        {
            odd += num & 1;
            odd *= num & 1;
            max = Math.Max(odd, max);
        }

        return max >= 3;
    }
}