public class Solution
{
    public ListNode MergeInBetween(ListNode list1, int a, int b, ListNode list2)
    {
        var prev = Enumerate(list1).ElementAt(a - 1);
        var next = Enumerate(list1).ElementAt(b + 1);
        var tail = Enumerate(list2).First(n => n.next == null);

        prev.next = list2;
        tail.next = next;
        return list1;
    }

    public IEnumerable<ListNode> Enumerate(ListNode node)
    {
        while (node is not null)
        {
            yield return node;
            node = node.next;
        }
    }
}