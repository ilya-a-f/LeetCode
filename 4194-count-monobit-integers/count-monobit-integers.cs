public class Solution
{
    public int CountMonobit(int n) =>
        n == 0 ? 1 : int.Log2(n + 1) + 1;
}