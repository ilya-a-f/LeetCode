public class Solution
{
    public int MatchPlayersAndTrainers(int[] players, int[] trainers)
    {
        var result = 0;
        Array.Sort(players);
        Array.Sort(trainers);

        for (int p = 0, t = 0; p < players.Length && t < trainers.Length; t++)
        {
            if (players[p] <= trainers[t])
            {
                result += 1;
                p += 1;
            }
        }

        return result;
    }
}