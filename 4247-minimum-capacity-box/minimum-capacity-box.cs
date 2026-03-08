public class Solution
{
    public int MinimumIndex(int[] capacity, int itemSize)
    {
        var (minimum, index) = (int.MaxValue, -1);

        for (var i = 0; i < capacity.Length; i++)
        {
            if (capacity[i] >= itemSize && capacity[i] < minimum)
                (minimum, index) = (capacity[i], i);
        }

        return index;
    }
}