public class Solution
{
    public ListNode ReverseEvenLengthGroups(ListNode head)
    {
        ref var node = ref head;

        for (var length = 1; node != null; length++)
        {
            var rest = Slice(node, length, out var actual);

            if (int.IsEvenInteger(actual))
                node = Reverse(node);

            node = ref GetTail(node);
            node = rest;
        }

        return head;

        ref ListNode GetTail(ListNode head)
        {
            ref var node = ref head;

            while (node.next != null)
                node = ref node.next;

            return ref node.next;
        }

        ListNode Slice(ListNode head, int length, out int actual)
        {
            actual = 0;
            ref var node = ref head;

            while (node != null && length --> 0)
            {
                node = ref node.next;
                actual += 1;
            }

            var tail = node;
            node = null;
            return tail;
        }

        ListNode Reverse(ListNode head)
        {
            var prev = null as ListNode;

            for (var node = head; node != null;)
            {
                var next = node.next;
                node.next = prev;
                prev = node;
                node = next;
            }

            return prev;
        }
    }
}