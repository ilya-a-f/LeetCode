public class Solution
{
    public int NumComponents(ListNode head, int[] nums)
    {
        var result = 0;
        var set = nums.ToHashSet();

        for (var node = head; node != null; node = node.next)
            if (set.Contains(node.val) && !set.Contains(node.next?.val ?? -1))
                result += 1;

        return result;
    }
}