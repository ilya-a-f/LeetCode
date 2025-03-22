public class Solution
{
    public int MaxDistToClosest(int[] seats)
    {
        var result = 0;
        var closest = int.MinValue;

        for (var i = 0; i < seats.Length; i++)
        {
            switch (seats[i])
            {
                case 0 when closest == int.MinValue:
                    result += 1;
                    break;

                case 0 when closest != int.MinValue:
                    var dist = (i - closest + 1) / 2;
                    result = Math.Max(result, dist);
                    break;

                case 1:
                    closest = i;
                    break;
            }
        }

        result = Math.Max(result, seats.Length - closest - 1);
        return result;
    }
}