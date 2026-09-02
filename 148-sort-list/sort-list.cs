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
        ref var node = ref head;

        while (node != null)
        {
            var block1 = node;
            var block2 = node.SplitAfter(blockSize);
            var rest = block2.SplitAfter(blockSize);

            node = block1.MergeSorted(block2);

            var last = node.FindLastNode();
            node = ref last.next;
            node = rest;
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

    public static ListNode SplitAfter(this ListNode head, int size)
    {
        ref var node = ref head;

        while (node != null && size --> 0)
            node = ref node.next;

        (var remainder, node) = (node, null);
        return remainder;
    }

    public static ListNode MergeSorted(this ListNode list1, ListNode list2)
    {
        ListNode head = null;
        ref var node = ref head;

        while (list1 != null && list2 != null)
        {
            if (list1.val <= list2.val)
            {
                node = list1;
                list1 = list1.next;
            }
            else
            {
                node = list2;
                list2 = list2.next;
            }

            node = ref node.next;
        }

        node = list1 ?? list2;
        return head;
    }

    public static ListNode FindLastNode(this ListNode head)
    {
        var node = head;

        while (node?.next != null)
            node = node.next;

        return node;
    }
}