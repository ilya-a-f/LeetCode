public class Solution
{
    public string Tictactoe(int[][] moves)
    {
        var grid = new char[][] { new char[3], new char[3], new char[3]};
        var player = 'A';

        foreach (var move in moves)
        {
            var row = move[0];
            var col = move[1];

            grid[row][col] = player;
            player = (char)('B' - player + 'A');
        }

        foreach (var row in grid)
            Console.WriteLine(string.Join(", ", row));

        if (CheckWin('A'))
            return "A";
        if (CheckWin('B'))
            return "B";
        return moves.Length == 9 ? "Draw" : "Pending";

        bool CheckWin(char player)
        {
            var win1 = new int[] { 0, 1, 2 }.Any(i => grid[i].All(c => c == player));
            var win2 = new int[] { 0, 1, 2 }.Any(i => grid.All(r => r[i] == player));
            var win3 = new int[] { 0, 1, 2 }.All(i => grid[i][i    ] == player);
            var win4 = new int[] { 0, 1, 2 }.All(i => grid[i][2 - i] == player);
            return win1 || win2 || win3 || win4;
        }
    }
}