public class Solution
{
    public bool ThreeConsecutiveOdds(int[] arr)
    {
        var counter = 0;

        foreach (var num in arr)
        {
            counter += num & 1;
            counter *= num & 1;

            if (counter == 3)
                return true;
        }

        return false;
    }
}