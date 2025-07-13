public class Solution
{
    public int MatchPlayersAndTrainers(int[] players, int[] trainers)
    {
        Array.Sort(players);
        Array.Sort(trainers);

        var result = 0;
        var p = 0;
        var t = 0;

        while (p < players.Length && t < trainers.Length)
        {
            if (players[p] <= trainers[t])
            {
                result += 1;
                p += 1;
                t += 1;
            }
            else
             t += 1;
        }

        return result;
    }
}