public class Solution
{
    public ListNode OddEvenList(ListNode head)
    {
        var headOdd = null as ListNode;
        var headEvn = null as ListNode;
        ref var tailOdd = ref headOdd;
        ref var tailEvn = ref headEvn;

        var index = 0;
        var node = head;

        while (node is not null)
        {
            index += 1;
            var next = node.next;

            if (index % 2 == 1)
            {
                tailOdd = node;
                tailOdd = ref node.next;
                tailOdd = null;
            }
            else
            {
                tailEvn = node;
                tailEvn = ref node.next;
                tailEvn = null;
            }

            node = next;
        }

        tailOdd = headEvn;
        return headOdd;
    }
}