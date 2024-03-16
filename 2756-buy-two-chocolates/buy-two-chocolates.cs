public class Solution
{
    public int BuyChoco(int[] prices, int money) =>
        (money - prices.Order().Take(2).Sum()) switch
        {
            < 0 => money,
            var m => m,
        };
}