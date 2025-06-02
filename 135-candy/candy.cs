public class Solution
{
    public int Candy(int[] ratings)
    {
        var n = ratings.Length;
        var candies = new int[n];
        var result = n;

        for (int i = 0, j = n - 1; i < n; i++, j--)
        {
            if (i - 1 >= 0 &&
                ratings[i] > ratings[i - 1] &&
                candies[i] < candies[i - 1] + 1)
            {
                var diff = candies[i - 1] + 1 - candies[i];
                result += diff;
                candies[i] += diff;
            }

            if (j + 1 < n &&
                ratings[j] > ratings[j + 1] &&
                candies[j] < candies[j + 1] + 1)
            {
                var diff = candies[j + 1] + 1 - candies[j];
                result += diff;
                candies[j] += diff;
            }
        }

        return result;
    }
}