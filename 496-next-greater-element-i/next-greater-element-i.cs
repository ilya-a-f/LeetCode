public class Solution
{
    public int[] NextGreaterElement(int[] nums1, int[] nums2)
    {
        var stack = new Stack<int>();
        var nextGreater = new Dictionary<int, int>();

        foreach (var num in nums2)
        {
            while (stack.TryPeek(out var peek) && peek < num)
            {
                var prev = stack.Pop();
                nextGreater.Add(prev, num);
            }

            stack.Push(num);
        }

        return Array.ConvertAll(nums1, n =>
            nextGreater.GetValueOrDefault(n, -1));
    }
}