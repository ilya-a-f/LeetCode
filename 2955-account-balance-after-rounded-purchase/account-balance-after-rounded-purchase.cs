public class Solution
{
    public int AccountBalanceAfterPurchase(int purchaseAmount) =>
        100 - (purchaseAmount / 10, purchaseAmount % 10) switch
        {
            (var d, >= 5) => (d + 1) * 10,
            (var d, >= 0) => (d + 0) * 10,
        };
}