public class Solution
{
    public bool ThreeConsecutiveOdds(int[] arr)
    {
        var counter = 0;
        var max = 0;

        foreach (var num in arr)
        {
            counter += num & 1;
            counter *= num & 1;
            max = Math.Max(max, counter);
        }

        return max >= 3;
    }
}