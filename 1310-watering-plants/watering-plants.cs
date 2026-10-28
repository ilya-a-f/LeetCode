public class Solution
{
    public int WateringPlants(int[] plants, int capacity)
    {
        var water = 0;
        var result = 0;

        for (var i = 0; i < plants.Length; i++)
        {
            if (water < plants[i])
            {
                result += i * 2;
                water = capacity;
            }

            water -= plants[i];
            result += 1;
        }

        return result;
    }
}