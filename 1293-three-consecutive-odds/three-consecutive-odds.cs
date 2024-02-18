public class Solution
{
    public bool ThreeConsecutiveOdds(int[] arr)
    {
        var counter = 0;

        foreach (var n in arr)
        {
            var isOdd = (n & 1) == 1;
            counter = isOdd ? counter + 1 : 0;

            if (counter == 3)
            {
                return true;
            }
        }

        return false;
    }
}