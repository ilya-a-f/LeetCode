public class Solution
{
    public int WateringPlants(int[] plants, int capacity)
    {
        var result = plants.Length;
        var water = capacity;

        for (var i = 0; i < plants.Length; i++)
        {
            if (water >= plants[i])
                water -= plants[i];
            else
            {
                result += i * 2;
                water = capacity - plants[i];
            }
        }

        return result;
    }
}