public class Solution {
    public IList<int> StableMountains(int[] height, int threshold) =>
        Enumerable.Range(1, height.Length)
            .Where(i => height[i - 1] > threshold && i < height.Length)
            .ToList();
    
}