public class Solution : Problem
{
    public int FindNumber() =>
        Enumerable.Range(0, sizeof(int) * 8).Sum(i => CommonSetBits(1 << i) << i);
}