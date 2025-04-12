public class Solution
{
    public int NumOfUnplacedFruits(int[] fruits, int[] baskets)
    {
        var uplacedFruits = 0;
        var used = new bool[baskets.Length];

        foreach (var fruit in fruits)
        {
            var placed = false;

            for (var i = 0; i < baskets.Length && !placed; i++)
                placed = fruit <= baskets[i] && !used[i] && (used[i] = true);

            uplacedFruits += placed ? 0 : 1;
        }

        return uplacedFruits;
    }
}