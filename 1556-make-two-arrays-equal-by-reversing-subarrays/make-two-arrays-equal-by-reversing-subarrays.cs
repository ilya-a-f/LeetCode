public class Solution
{
    public bool CanBeEqual(int[] target, int[] arr) =>
        target.Order().SequenceEqual(arr.Order());
}