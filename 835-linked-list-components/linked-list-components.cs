public class Solution
{
    public int NumComponents(ListNode head, int[] nums)
    {
        var result = 0;
        var set = nums.ToHashSet();

        for (var node = head; node != null; node = node.next)
        {
            var nextVal = node.next?.val ?? int.MinValue;

            if (set.Contains(node.val) && !set.Contains(nextVal))
                result += 1;
        }

        return result;
    }
}