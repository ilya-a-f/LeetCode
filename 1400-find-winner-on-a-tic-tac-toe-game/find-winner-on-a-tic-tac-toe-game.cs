public class Solution
{
    const int N = 3;

    public string Tictactoe(int[][] moves)
    {
        var play = 'X';
        var nums = Enumerable.Range(0, N).ToArray();
        var grid = Array.ConvertAll(nums, _ => new char[N]);

        foreach (var move in moves)
        {
            grid[move[0]][move[1]] = play;
            play = play == 'X' ? 'O' : 'X';
        }

        if (CheckWinner('X')) return "A";
        if (CheckWinner('O')) return "B";
        return moves.Length == N * N ? "Draw" : "Pending";

        bool CheckWinner(char play) =>
            nums.Any(i => grid[i].All(c => c == play)) || // rows
            nums.Any(i => grid.All(r => r[i] == play)) || // cols
            nums.All(i => grid[i        ][i] == play)  || // diag 1
            nums.All(i => grid[N - 1 - i][i] == play);    // diag 2
    }
}