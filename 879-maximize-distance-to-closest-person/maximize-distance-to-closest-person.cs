public class Solution
{
    public int MaxDistToClosest(int[] seats)
    {
        var result = 0;
        var lastPersonPos = int.MinValue;

        for (var i = 0; i < seats.Length; i++)
        {
            switch (seats[i])
            {
                case 0 when lastPersonPos == int.MinValue:
                    result += 1;
                    break;
                
                case 0 when lastPersonPos != int.MinValue:
                    result = Math.Max(result, (i - lastPersonPos + 1) / 2);
                    break;
                
                case 1:
                    lastPersonPos = i;
                    break;
            }
        }

        return Math.Max(result, seats.Length - lastPersonPos - 1);
    }
}