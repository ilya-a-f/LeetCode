public class Solution
{
    public int Candy(int[] ratings)
    {
        var result = 0;
        var n = ratings.Length;
        var candies = new int[n];

        for (var i = 0; i < n; i++)
        {
            if (i > 0 && ratings[i] > ratings[i - 1])
                candies[i] = Math.Max(candies[i], candies[i - 1] + 1);
            else
                candies[i] = Math.Max(candies[i], 1);

            var j = n - i - 1;

            if (j + 1 < n && ratings[j] > ratings[j + 1])
                candies[j] = Math.Max(candies[j], candies[j + 1] + 1);
            else
                candies[j] = Math.Max(candies[j], 1);
        }

        return candies.Sum();
    }
}