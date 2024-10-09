public class Solution
{
    public int NumComponents(ListNode head, int[] nums)
    {
        var result = 0;
        var prevConnected = false;
        var set = nums.ToHashSet();

        while (head != null)
        {
            var currConnected = set.Contains(head.val);
            result += !prevConnected && currConnected ? 1 : 0;
            prevConnected = currConnected;
            head = head.next;
        }

        return result;
    }
}