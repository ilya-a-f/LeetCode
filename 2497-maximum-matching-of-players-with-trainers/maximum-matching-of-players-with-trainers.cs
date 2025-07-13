public class Solution
{
    public int MatchPlayersAndTrainers(int[] players, int[] trainers)
    {
        var p = 0;
        Array.Sort(players);
        Array.Sort(trainers);

        foreach (var trainer in trainers)
        {
            if (p == players.Length)
                break;

            if (players[p] <= trainer)
                p += 1;
        }

        return p;
    }
}