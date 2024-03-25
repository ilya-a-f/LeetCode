public class Solution
{
    public int FindDelayedArrivalTime(int arrivalTime, int delayedTime) =>
        new TimeOnly(arrivalTime, 0).AddHours(delayedTime).Hour;
}