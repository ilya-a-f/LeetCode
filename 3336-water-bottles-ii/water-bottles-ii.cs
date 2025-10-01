public class Solution
{
    public int MaxBottlesDrunk(int numBottles, int numExchange)
    {
        var empty = 0;
        var result = 0;

        while (numBottles > 0)
        {
            empty += numBottles;
            result += numBottles;

            numBottles = 0;
            while (empty >= numExchange)
            {
                numBottles += 1;
                empty -= numExchange++;
            }
        }

        return result;
        
    }
}