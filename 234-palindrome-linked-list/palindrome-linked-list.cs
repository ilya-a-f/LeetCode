public class Solution
{
    static IEqualityComparer<ListNode> comparer =
        EqualityComparer<ListNode>.Create((a, b) => a.val == b.val);

    public bool IsPalindrome(ListNode head) =>
        Nodes(head).SequenceEqual(Nodes(head).Reverse(), comparer);

    public IEnumerable<ListNode> Nodes(ListNode node)
    {
        while (node != null)
        {
            yield return node;
            node = node.next;
        }
    }
}