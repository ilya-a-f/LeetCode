public class Solution
{
    public int NumberOfEmployeesWhoMetTarget(int[] hours, int target) =>
        hours.Count(h => h >= target);
}