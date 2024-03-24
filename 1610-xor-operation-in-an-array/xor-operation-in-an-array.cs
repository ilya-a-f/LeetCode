public class Solution
{
    public int XorOperation(int n, int start) =>
        Enumerable.Range(0, n).Aggregate(0, (xor, i) => xor ^ (start + 2 * i));
}