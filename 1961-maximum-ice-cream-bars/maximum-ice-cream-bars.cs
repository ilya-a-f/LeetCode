public class Solution
{
    public int MaxIceCream(int[] costs, int coins) =>
        costs.Order().TakeWhile(c => (coins -= c) >= 0).Count();
}