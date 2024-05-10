public class Solution
{
    public int IsWinner(int[] player1, int[] player2)
    {
        return Score(player1).CompareTo(Score(player2)) switch
        {
            -1 => 2,
             1 => 1,
             0 => 0,
        };
    }

    public int Score(int[] player)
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