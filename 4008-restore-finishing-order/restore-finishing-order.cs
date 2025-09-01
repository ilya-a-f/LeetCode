public class Solution
{
    public int[] RecoverOrder(int[] order, int[] friends) =>
        order.Where(o => Array.BinarySearch(friends, o) >= 0).ToArray();
}