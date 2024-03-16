public class Solution
{
    public bool HasAlternatingBits(int n) =>
        new StringBuilder(8 * sizeof(int))
            .Insert(0, "10", (int)(Math.Log2(n) + 1) / 2)
            .Append('1', (int)(Math.Log2(n) + 1) % 2)
            .ToString() == Convert.ToString(n, 2);
}