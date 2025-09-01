public class Solution
{
    public int[] RecoverOrder(int[] order, int[] friends)
    {
        var dict = order.Index().ToDictionary(o => o.Item, o => o.Index);
        return friends.OrderBy(dict.GetValueOrDefault).ToArray();
    }
}