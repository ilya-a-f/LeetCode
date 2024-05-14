public class Solution
{
    public int NumRookCaptures(char[][] board)
    {
        var result = 0;
        var n = board.Length;

        for (var i = 0; i < n; i++)
        {
            Span<int> pwns = stackalloc int[4];

            for (var j = 0; j < n; j++)
            {
                var e = n - j - 1;
            
                CheckCell(i, j, ref pwns[0]);
                CheckCell(i, e, ref pwns[1]);
                CheckCell(j, i, ref pwns[2]);
                CheckCell(e, i, ref pwns[3]);
            }
        }

        return result;

        void CheckCell(int i, int j, ref int pwn)
        {
            //Console.WriteLine($"[{i}, {j}] = board[i][j]");
            var _ = board[i][j] switch
            {
                'p' => pwn = 1,
                'B' => pwn = 0,
                'R' => result += pwn,
                _ => 0,
            };
        }
    }
}