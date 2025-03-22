public class Solution
{
    public int MaxDistToClosest(int[] seats)
    {
        var result = 0;
        var closest = -1;

        for (var i = 0; i < seats.Length; i++)
        {
            closest = seats[i] == 1 ? i : closest;
            result += seats[i] == 0 && closest == -1 ? 1 : 0;
            result = Math.Max(result, (i - closest + 1) / 2);
        }

        return Math.Max(result, seats.Length - closest - 1);
    }
}