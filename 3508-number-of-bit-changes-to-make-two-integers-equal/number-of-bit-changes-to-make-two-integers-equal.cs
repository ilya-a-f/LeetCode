public class Solution
{
    public int MinChanges(int n, int k) =>
        int.PopCount(k & ~n) == 0 ? int.PopCount(n & ~k) : -1;
}