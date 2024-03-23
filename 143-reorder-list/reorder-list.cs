public class Solution
{
    LinkedList<ListNode> list = new();

    public void ReorderList(ListNode head)
    {
        for (var node = head; node != null; node = node.next)
        {
            list.AddLast(node);
        }

        var tail = new ListNode();

        for (int i = 0, lc = list.Count; i < lc; i++)
        {
            var node = i % 2 == 0 ? list.First : list.Last;
            tail = tail.next = node.Value;
            list.Remove(node);
        }

        tail.next = null;
    }
}