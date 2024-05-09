public class Solution
{
    public int[] NextGreaterElement(int[] nums1, int[] nums2)
    {
        var stack = new Stack<int>();
        var dict = new Dictionary<int, int>();

        for (var i = nums2.Length - 1; i >= 0; i--)
        {
            var num = nums2[i];

            while (stack.Any() && num > stack.Peek())
                stack.Pop();

            dict[num] = stack.Any() ? stack.Peek() : -1;
            stack.Push(num);
        }

        return Array.ConvertAll(nums1, n => dict[n]);
    }
}