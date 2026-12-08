public class Solution
{
    public ListNode ReverseEvenLengthGroups(ListNode head)
    {
        ref var node = ref head;

        for (var group = 1; node != null; group++)
        {
            var rest = Slice(node, group, out var actual);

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

        ListNode Slice(ListNode head, int count, out int actual)
        {
            actual = 0;
            ref var node = ref head;

            while (node != null && count --> 0)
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
            var node = head;

            while (node != null)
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