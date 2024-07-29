public class Solution
{
    public int MinChanges(int n, int k) =>
        (k & ~n) != 0 ? -1 : int.PopCount(n & ~k);
}