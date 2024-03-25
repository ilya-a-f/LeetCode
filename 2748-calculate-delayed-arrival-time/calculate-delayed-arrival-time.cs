public class Solution
{
    public int FindDelayedArrivalTime(int arrivalTime, int delayedTime) =>
        new TimeOnly(hour: arrivalTime, minute: 0).AddHours(delayedTime).Hour;
}