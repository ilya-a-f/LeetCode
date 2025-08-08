public class Solution
{
    public int SmallestCommonElement(int[][] mat) =>
        mat[0].FirstOrDefault(num => mat.All(row => Array.BinarySearch(row, num) >= 0), -1);
}