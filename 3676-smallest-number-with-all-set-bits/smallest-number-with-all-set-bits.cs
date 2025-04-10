public class Solution 
{
    public int SmallestNumber(int n) =>
        (2 << int.Log2(n)) - 1;
}