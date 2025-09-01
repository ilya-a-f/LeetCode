public class Solution
{
    public int[] RecoverOrder(int[] order, int[] friends)
    {
        var dict = order.Index().ToDictionary(g => g.Item, g => g.Index);
        return friends.OrderBy(dict.GetValueOrDefault).ToArray();
    }
}