public class Solution
{
    public IList<int> StableMountains(int[] height, int threshold) =>
        Enumerable.Range(0, height.Length)
            .Where(i => height.ElementAtOrDefault(i - 1) > threshold)
            .ToList();
}