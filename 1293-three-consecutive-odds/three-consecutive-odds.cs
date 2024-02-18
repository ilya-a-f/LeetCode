public class Solution
{
    public bool ThreeConsecutiveOdds(int[] arr)
    {
        var isOdd1 = false;
        var isOdd2 = false;
        var isOdd3 = false;

        foreach (var n in arr)
        {
            var isOdd = (n & 1) == 1;
            (isOdd1, isOdd2, isOdd3) = (isOdd2, isOdd3, isOdd);
            if (isOdd1 && isOdd2 && isOdd3)
            {
                return true;
            }
        }

        return false;
    }
}