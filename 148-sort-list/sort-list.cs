public class Solution
{
    public ListNode SortList(ListNode head)
    {
        var length = head.GetLength();

        for (var blockSize = 1; blockSize < length; blockSize *= 2)
            BottomUpMergePass(ref head, blockSize);

        return head;
    }

    void BottomUpMergePass(ref ListNode head, int blockSize)
    {
        ref var curr = ref head;

        while (curr != null)
        {
            var block1 = curr;
            var block2 = curr.SplitAfter(blockSize);
            var rest = block2.SplitAfter(blockSize);
            curr = block1.MergeSorted(block2);
            var last = curr.FindLast();
            curr = ref last.next;
            curr = rest;
        }
    }
}

public static class ListNodeExtensions
{
    public static int GetLength(this ListNode head)
    {
        var length = 0;

        for (var node = head; node != null; node = node.next)
            length++;

        return length;
    }

    public static ListNode SplitAfter(this ListNode head, int count)
    {
        var node = new ListNode(next: head);

        while (node != null && count --> 0)
            node = node.next;

        var tail = node?.next;
        node?.next = null;
        return tail;
    }

    public static ListNode MergeSorted(this ListNode list1, ListNode list2)
    {
        var dummy = new ListNode();
        var tail = dummy;

        while (list1 != null && list2 != null)
        {
            if (list1.val <= list2.val)
                AppendNode(ref tail, ref list1);
            else
                AppendNode(ref tail, ref list2);
        }

        tail.next = list1 ?? list2;
        return dummy.next;

        void AppendNode(ref ListNode tail, ref ListNode node)
        {
            tail.next = node;
            tail = tail.next;
            node = node.next;
        }
    }

    public static ListNode FindLast(this ListNode head)
    {
        while (head.next != null)
            head = head.next;

        return head;
    }
}