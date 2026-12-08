public class Solution
{
    public ListNode ReverseEvenLengthGroups(ListNode head)
    {
        ref var node = ref head;

        for (var length = 1; node != null; length++)
        {
            ref var rest = ref Slice(node, length, out var actual);

            if (int.IsEvenInteger(actual))
            {
                var tail = rest;
                rest = null;
                var first = node;
                node = Reverse(node, tail);
                node = ref first.next;
            }
            else
            {
                node = ref rest;
            }
        }

        return head;

        ref ListNode Slice(ListNode head, int length, out int actual)
        {
            actual = 1;
            length -= 1;
            ref var node = ref head;

            while (node.next != null && length --> 0)
            {
                node = ref node.next;
                actual += 1;
            }

            return ref node.next;
        }

        ListNode Reverse(ListNode head, ListNode tail)
        {
            var prev = tail;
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