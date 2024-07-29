public class Solution
{
    public int MaxHeightOfTriangle(int red, int blue) =>
        Math.Max(Height(blue, red), Height(red, blue));

    int Height(int first, int second, int height = 1) =>
        first >= height ? Height(second, first - height, height + 1) : height - 1;
}