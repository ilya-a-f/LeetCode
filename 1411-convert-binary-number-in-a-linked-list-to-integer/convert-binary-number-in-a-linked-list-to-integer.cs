public class Solution
{
    public int GetDecimalValue(ListNode head)
    {
        var result = 0;

        for (var n = head; n != null; n = n.next)
            result = result << 1 | n.val;

        return result;
    }
}