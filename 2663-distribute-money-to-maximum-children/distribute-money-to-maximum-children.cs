public class Solution
{
    public int DistMoney(int money, int children)
    {
        for (var k = children; k >= 0; k--)
            if (CanDistribute(k))
                return k;

        return -1;

        bool CanDistribute(int k) =>
            (money / 8) >= k &&                         // Lets distribute 8$ to each of k children:
            (money - 8 * k >= children - k) &&          // "Everyone must receive at least 1 dollar"
            !(k == children && money > k * 8) &&        // "All money must be distributed"
            !(children - k == 1 && money - 8 * k == 4); // "Nobody receives 4 dollars"
    }
}