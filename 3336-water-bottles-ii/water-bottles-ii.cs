public class Solution
{
    public int MaxBottlesDrunk(int numBottles, int numExchange)
    {
        var empty = numBottles;
        var result = numBottles;

        while (empty >= numExchange)
        {
            result += 1;
            empty -= numExchange++ - 1;
        }

        return result;
        
    }
}