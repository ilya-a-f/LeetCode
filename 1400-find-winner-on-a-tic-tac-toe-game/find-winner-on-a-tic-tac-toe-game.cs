public class Solution
{
    const int N = 3;

    public string Tictactoe(int[][] moves)
    {
        var play = 'A';
        var nums = Enumerable.Range(0, N).ToArray();
        var grid = Array.ConvertAll(nums, _ => new char[N]);

        foreach (var move in moves)
        {
            grid[move[0]][move[1]] = play;
            play = (char)('B' - play + 'A');
        }

        if (CheckWin('A')) return "A";
        if (CheckWin('B')) return "B";
        return moves.Length == N * N ? "Draw" : "Pending";

        bool CheckWin(char play) =>
            nums.Any(i => grid[i].All(c => c == play)) ||
            nums.Any(i => grid.All(r => r[i] == play)) ||
            nums.All(i => grid[i][        i] == play)  ||
            nums.All(i => grid[i][N - 1 - i] == play);
    }
}