public class Solution
{
    public int DistMoney(int money, int children)
    {
        for (var k = children; k > 0; k--)
            if (CanDistribute(k))
                return k;

        return money >= children ? 0 : -1;

        bool CanDistribute(int k) =>
            (money / 8) >= k &&
            (money - 8 * k >= children - k) &&
            !(k == children && money > k * 8) &&
            !(children - k == 1 && money - 8 * k == 4);
    }
}