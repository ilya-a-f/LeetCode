public class Solution
{
    public int IsWinner(int[] player1, int[] player2)
    {
        var score1 = GetScore(player1);
        var score2 = GetScore(player2);

        if (score2 > score1)
            return 2;

        if (score1 > score2)
            return 1;

        return 0;
    }

    public int GetScore(int[] player)
    {
        var score = 0;

        for (var i = 0; i < player.Length; i++)
        {
            var hit10 =
                i >= 2 && player[i - 2] == 10 ||
                i >= 1 && player[i - 1] == 10;

            score += player[i] * (hit10 ? 2 : 1);
        }

        return score;
    }
}