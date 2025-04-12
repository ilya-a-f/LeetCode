public class Solution
{
    public int NumOfUnplacedFruits(int[] fruits, int[] baskets)
    {
        var result = 0;
        var used = new bool[baskets.Length];

        for (var i = 0; i < fruits.Length; i++)
        {
            var found = false;

            for (var j = 0; j < baskets.Length; j++)
            {
                if (fruits[i] <= baskets[j] && !used[j])
                {
                    found = used[j] = true;
                    break;
                }
            }

            if (!found)
                result += 1;
        }

        return result;
    }
}