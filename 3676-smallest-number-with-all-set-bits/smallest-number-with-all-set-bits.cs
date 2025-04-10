public class Solution 
{
    public int SmallestNumber(int n) =>
        (1 << int.Log2(n) + 1) - 1;
}