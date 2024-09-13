public class Solution
{
    public string GameResult(ListNode head)
    {
        var result = 0;

        while (head != null)
        {
            result += head.val > head.next.val ? +1 : -1;
            head = head.next.next;
        }

        return result switch
        {
            > 0 => "Even",
            < 0 => "Odd",
              _ => "Tie",
        };
    }
}