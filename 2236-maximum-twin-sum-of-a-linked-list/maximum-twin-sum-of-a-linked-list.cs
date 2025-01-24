public class Solution
{
    public int PairSum(ListNode head)
    {
        var count = head.Nodes().Count();
        var middle = head.Nodes().ElementAt(count / 2);
        var reverse = middle.ReverseList();
        var result = head.Nodes()
            .Zip(reverse.Nodes())
            .Select(p => p.First.val + p.Second.val)
            .Max();

        // restore input
        reverse.ReverseList();
        head.PrintList();
        return result;
    }
}

public static class ListNodeExtensions
{
    public static IEnumerable<ListNode> Nodes(this ListNode head)
    {
        while (head != null)
        {
            var next = head.next;
            yield return head;
            head = next;
        }
    }

    public static ListNode ReverseList(this ListNode head)
    {
        ListNode node = head, prev = null;

        while (node != null)
        {
            var next = node.next;
            node.next = prev;
            prev = node;
            node = next;
        }

        return prev;
    }

    public static void PrintList(this ListNode head)
    {
        var values = head.Nodes().Select(n => n.val);
        var str = string.Join(',', values);
        Console.WriteLine($"[{str}]");
    }
}