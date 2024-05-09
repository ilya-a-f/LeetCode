public class Solution
{
    public int[] NextGreaterElement(int[] nums1, int[] nums2)
    {
        var stack = new Stack<int>();
        var nextg = new Dictionary<int, int>();

        foreach (var num in nums2.Reverse())
        {
            while (stack.Any() && num > stack.Peek())
                stack.Pop();

            if (stack.Any())
                nextg[num] = stack.Peek();

            stack.Push(num);
        }

        return Array.ConvertAll(nums1, n => nextg.GetValueOrDefault(n, -1));
    }
}