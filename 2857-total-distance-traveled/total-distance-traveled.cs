public class Solution
{
    const int KmPerLiter = 10;
    const int LiterTreshold = 5;

    public int DistanceTraveled(int mainTank, int additionalTank)
    {
        var distance = 0;

        while (mainTank >= LiterTreshold)
        {
            mainTank -= LiterTreshold;
            distance += LiterTreshold * KmPerLiter;

            if (additionalTank > 0)
            {
                --additionalTank;
                ++mainTank;
            }
        }

        distance += mainTank * KmPerLiter;
        return distance;
    }
}