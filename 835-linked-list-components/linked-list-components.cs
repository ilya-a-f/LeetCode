public class Solution
{
    public int NumComponents(ListNode head, int[] nums)
    {
        var result = 0;
        var set = nums.ToHashSet();

        for (var curr = head; curr != null; curr = curr.next)
        {
            var nextVal = curr.next?.val ?? int.MinValue;

            if (set.Contains(curr.val) && !set.Contains(nextVal))
                result += 1;
        }

        return result;
    }
}