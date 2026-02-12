public class Solution
{
    int[] monobits = [0, 1, 3, 7, 15, 31, 63, 127, 255, 511];

    public int CountMonobit(int n) =>
        Math.Abs(Array.BinarySearch(monobits, n) + 1);
}