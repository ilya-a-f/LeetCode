public class Solution
{
    public ListNode DeleteMiddle(ListNode head)
    {
        var length = GetLength(head);
        var middle = length / 2;
        ref var node = ref GetNthNode(ref head, middle);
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

    public ref ListNode GetNthNode(ref ListNode head, int n)
    {
        var index = 0;
        ref var node = ref head;

        while (index != n)
        {
            index += 1;
            node = ref node.next;
        }

        return ref node;
    }
}