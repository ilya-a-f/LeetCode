public class Solution
{
    public int DistanceTraveled(int mainTank, int additionalTank)
    {
        var result = 0;

        while (mainTank >= 5)
        {
            mainTank -= 5;
            result += 50;

            if (additionalTank > 0)
            {
                mainTank += 1;
                additionalTank -= 1;
            }
        }

        result += mainTank * 10;
        return result;
    }
}