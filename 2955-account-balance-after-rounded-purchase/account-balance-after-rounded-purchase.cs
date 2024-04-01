public class Solution
{
    public int AccountBalanceAfterPurchase(int purchaseAmount) =>
        100 - (purchaseAmount % 10) switch
        {
            var d when d >= 5 => purchaseAmount - d + 10,
            var d when d >= 0 => purchaseAmount - d,
        };
}