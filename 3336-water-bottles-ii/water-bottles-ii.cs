public class Solution
{
    public int MaxBottlesDrunk(int numBottles, int numExchange)
    {
        var empty = numBottles;
        var result = numBottles;

        while (empty >= numExchange)
        {
            empty -= numExchange;
            numExchange += 1;
            result += 1;
            empty += 1;
        }

        return result;
    }
}