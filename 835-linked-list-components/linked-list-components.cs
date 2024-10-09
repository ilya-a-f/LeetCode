public class Solution
{
    public int NumComponents(ListNode head, int[] nums)
    {
        var set = new HashSet<int?>();
        foreach (var num in nums)
            set.Add(num);

        var result = 0;
        for (var node = head; node != null; node = node.next)
            if (set.Contains(node.val) && !set.Contains(node.next?.val))
                result += 1;

        return result;
    }
}