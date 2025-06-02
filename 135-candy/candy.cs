public class Solution
{
    public int Candy(int[] ratings)
    {
        var n = ratings.Length;
        var candies = new int[n];
        ProcessL2R();
        ProcessR2L();
        //Console.WriteLine(string.Join(",", candies));
        return candies.Sum();

        void ProcessL2R()
        {
            var candy = 0;

            for (var i = 0; i < n; i++)
            {
                if (i - 1 >= 0 && ratings[i] > ratings[i - 1])
                    candy += 1;
                else
                    candy = 1;

                candies[i] = candy;
                //Console.WriteLine($"i={i} candies={candy}");
            }
        }

        void ProcessR2L()
        {
            var candy = 0;

            for (var i = n - 1; i >= 0; i--)
            {
                if (i + 1 < n && ratings[i] > ratings[i + 1])
                    candy += 1;
                else
                    candy = 1;

                candies[i] = Math.Max(candies[i], candy);
                //Console.WriteLine($"i={i} candies={candy}");
            }

        }
    }
}