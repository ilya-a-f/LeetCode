public class Solution
{
    public record struct Range(long Left, long Right)
    {
        public long Mid => Left + (Right - Left) / 2;
        public bool Valid => Left < Right;
    }

    public bool IsPerfectSquare(int num)
    {
        var r = new Range(0, num);

        while (r.Valid)
            r = r.Mid * r.Mid >= num ?
                r with { Right = r.Mid } :
                r with { Left = r.Mid + 1 };

        return r.Left * r.Left == num;
    }
}