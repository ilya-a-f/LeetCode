public class Solution
{
    public int MaxDistToClosest(int[] seats)
    {
        var result = 0;
        var closest = int.MinValue;

        for (var i = 0; i < seats.Length; i++)
        {
            if (seats[i] == 0)
            {
                if (closest == int.MinValue)
                    result += 1;
            }
            else
                closest = i;

            result = Math.Max(result, (i - closest + 1) / 2);
        }

        result = Math.Max(result, seats.Length - closest - 1);
        return result;
    }
}