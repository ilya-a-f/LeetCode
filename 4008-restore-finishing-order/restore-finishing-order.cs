public class Solution
{
    public int[] RecoverOrder(int[] order, int[] friends)
    {
        var dict = order.Index().ToDictionary(o => o.Item);
        return [..friends.OrderBy(dict.GetValueOrDefault)];
    }
}