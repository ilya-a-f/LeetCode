public class Solution
{
    public int MatchPlayersAndTrainers(int[] players, int[] trainers)
    {
        var result = 0;
        Array.Sort(players);
        Array.Sort(trainers);

        foreach (var trainer in trainers)
        {
            if (result < players.Length &&
                players[result] <= trainer)
                result += 1;
        }

        return result;
    }
}