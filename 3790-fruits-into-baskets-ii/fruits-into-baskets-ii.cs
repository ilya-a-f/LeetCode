public class Solution
{
    public int NumOfUnplacedFruits(int[] fruits, int[] baskets)
    {
        var uplacedFruits = 0;
        var occupied = new bool[baskets.Length];

        foreach (var fruit in fruits)
        {
            var placed = false;

            for (var i = 0; i < baskets.Length && !placed; i++)
                if (fruit <= baskets[i] && !occupied[i])
                    placed = occupied[i] = true;

            uplacedFruits += placed ? 0 : 1;
        }

        return uplacedFruits;
    }
}