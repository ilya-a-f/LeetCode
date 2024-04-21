public class Solution
{
    public double Average(int[] salary) => salary
        .Order()
        .Skip(1)
        .SkipLast(1)
        .Average();
}