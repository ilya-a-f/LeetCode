public class Solution
{
    public int SmallestCommonElement(int[][] mat)
    {
        foreach (var num in mat[0])
        {
            if (mat.All(row => Array.BinarySearch(row, num) >= 0))
                return num;
        }

        return -1;
    }
}