public class Solution
{
    public int GetDecimalValue(ListNode head)
    {
        var result = 0;

        while (head is not null)
        {
            result = result << 1 | head.val;
            head = head.next;
        }

        return result;
    }
}