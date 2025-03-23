public class Solution
{
    public int MaxDistToClosest(int[] seats)
    {
        var result = 0;
        var closest = int.MaxValue;

        for (var i = 0; i < seats.Length; i++)
        {
            if (seats[i] == 1)
                closest = i;
            else if (closest == int.MaxValue)
                result += 1;
            else
                result = Math.Max(result, (i - closest + 1) / 2);
        }

        return Math.Max(result, seats.Length - closest - 1);
    }
}