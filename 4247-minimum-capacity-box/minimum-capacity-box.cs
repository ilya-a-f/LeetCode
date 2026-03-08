public class Solution
{
    public int MinimumIndex(int[] capacity, int itemSize)
    {
        var index = -1;

        for (var i = 0; i < capacity.Length; i++)
        {
            if (capacity[i] < itemSize)
                continue;

            if (index == -1 || capacity[index] > capacity[i])
                index = i;
        }

        return index;
    }
}