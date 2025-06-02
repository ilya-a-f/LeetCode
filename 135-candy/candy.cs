public class Solution
{
    public int Candy(int[] ratings)
    {
        var result = 0;
        var n = ratings.Length;
        var candies = new int[n];

        for (var i = 1; i < n; i++)
        {
            if (ratings[i] > ratings[i - 1] &&
                candies[i] <= candies[i - 1])
            {
                var inc = candies[i - 1] - candies[i] + 1;
                candies[i] += inc;
                result += inc;
            }

            var j = n - i - 1;

            if (ratings[j] > ratings[j + 1] &&
                candies[j] <= candies[j + 1])
            {
                var inc = candies[j + 1] - candies[j] + 1;
                candies[j] += inc;
                result += inc;
            }
        }

        return result + n;
    }
}