public class Solution
{
    public int[] RecoverOrder(int[] order, int[] friends) =>
        friends.OrderBy(f => Array.IndexOf(order, f)).ToArray();
}