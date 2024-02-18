public class Solution
{
    public ListNode DeleteMiddle(ListNode head)
    {
        var length = GetLength(head);
        var middle = length / 2;
        ref var node = ref head;
        var index = 0;

        while (index != middle)
        {
            index += 1;
            node = ref node.next;
        }

        node = node.next;
        return head;
    }

    public int GetLength(ListNode node)
    {
        var length = 0;

        while (node is not null)
        {
            length += 1;
            node = node.next;
        }

        return length;
    }
}