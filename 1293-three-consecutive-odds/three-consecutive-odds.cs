public class Solution
{
    public bool ThreeConsecutiveOdds(int[] arr)
    {
        var counter = 0;

        foreach (var num in arr)
        {
            counter = int.IsOddInteger(num) ? counter + 1 : 0;

            if (counter == 3)
                return true;
        }

        return false;
    }
}