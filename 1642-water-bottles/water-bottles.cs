public class Solution
{
    public int NumWaterBottles(int numBottles, int numExchange)
    {
        var empty = 0;
        var result = 0;

        while (numBottles > 0)
        {
            empty += numBottles;
            result += numBottles;
            (numBottles, empty) = int.DivRem(empty, numExchange);
        }

        return result;
    }
}