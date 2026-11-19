public class Solution
{
    public long MaxNumber(long n) =>
        (1L << (int)long.Log2(n)) - 1;
}