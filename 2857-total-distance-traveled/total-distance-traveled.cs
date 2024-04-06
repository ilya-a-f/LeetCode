public class Solution
{
    const int KmPerLiter = 10;
    const int LiterTreshold = 5;

    public int DistanceTraveled(int mainTank, int additionalTank)
    {
        var distance = 0;

        while (mainTank >= LiterTreshold && additionalTank > 0)
        {
            distance += LiterTreshold * KmPerLiter;
            mainTank -= LiterTreshold;
            additionalTank -= 1;
            mainTank += 1;
        }

        distance += mainTank * KmPerLiter;
        return distance;
    }
}