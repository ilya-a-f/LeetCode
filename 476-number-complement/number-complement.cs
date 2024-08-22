public class Solution
{
    public int FindComplement(int num) =>
        (1 << int.Log2(num) << 1) - num - 1;
}