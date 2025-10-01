public class Solution
{
    public int LateFee(int[] daysLate) =>
        daysLate.Sum(d => d * d switch
        {
            <= 0 => 0,
            <= 1 => 1,
            <= 5 => 2,
               _ => 3,
        });
}