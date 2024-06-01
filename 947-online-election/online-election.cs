public class TopVotedCandidate
{
    private int[] times;
    private int[] leaders;

    public TopVotedCandidate(int[] persons, int[] times)
    {
        var leader = int.MinValue;
        var votes = new Dictionary<int, int>();

        this.leaders = Array.ConvertAll(persons, person =>
        {
            votes[person] = votes.GetValueOrDefault(person) + 1;

            if (leader == int.MinValue || votes[person] >= votes[leader])
                leader = person;

            return leader;
        });

        this.times = times;
    }

    public int Q(int t)
    {
        var index = Array.BinarySearch(times, t);
        var upperBound = Math.Abs(index + 1);
        return leaders[upperBound - 1];
    }
}