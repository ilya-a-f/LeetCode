public class Solution
{
    public IList<int> StableMountains(int[] height, int threshold) =>
        Enumerable.Range(1, height.Length - 1)
            .Where(i => height[i - 1] > threshold)
            .ToList();
    
}