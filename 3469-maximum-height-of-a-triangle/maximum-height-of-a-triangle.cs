public class Solution
{
    public int MaxHeightOfTriangle(int red, int blue) =>
        Math.Max(Height(blue, red), Height(red, blue));

    public int Height(int curr, int other, int row = 1) =>
        curr >= row ? Height(other, curr - row, row + 1) : row - 1;
}