public class Solution
{
    public int[] NextGreaterElement(int[] nums1, int[] nums2)
    {
        var stack = new Stack<int>();
        var nextGreater = new Dictionary<int, int>();

        foreach (var num in nums2.Reverse())
        {
            while (stack.TryPeek(out var top) && num > top)
                stack.Pop();

            if (stack.TryPeek(out var greater))
                nextGreater[num] = greater;
            else
                nextGreater[num] = -1;

            stack.Push(num);
        }

        return Array.ConvertAll(nums1, n => nextGreater[n]);
    }
}