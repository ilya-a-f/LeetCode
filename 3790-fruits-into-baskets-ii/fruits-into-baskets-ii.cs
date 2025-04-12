public class Solution
{
    public int NumOfUnplacedFruits(int[] fruits, int[] baskets)
    {
        var result = 0;
        var used = new HashSet<int>(baskets.Length);

        foreach (var fruit in fruits)
        {
            var placed = false;

            for (var i = 0; i < baskets.Length && !placed; i++)
                placed = fruit <= baskets[i] && used.Add(i);

            result += placed ? 0 : 1;
        }

        return result;
    }
}