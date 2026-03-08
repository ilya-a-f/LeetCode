public class Solution
{
    public int MinimumIndex(int[] capacity, int itemSize)
    {
        var index = -1;
        var minimum = int.MaxValue;

        for (var i = 0; i < capacity.Length; i++)
        {
            if (capacity[i] >= itemSize && capacity[i] < minimum)
            {
                minimum = capacity[i];
                index = i;
            }
        }

        return index;
    }
}