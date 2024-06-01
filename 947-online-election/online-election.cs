public class TopVotedCandidate
{
    private List<int> _times = new();
    private Dictionary<int, int> _leaders = new();

    public TopVotedCandidate(int[] persons, int[] times)
    {
        var leader = int.MinValue;
        var votes = new Dictionary<int, int>();

        foreach (var (person, time) in persons.Zip(times))
        {
            votes.TryAdd(person, 0);
            votes[person] += 1;

            if (leader == int.MinValue || votes[person] >= votes[leader])
                leader = person;

            _times.Add(time);
            _leaders.Add(time, leader);
        }
    }

    public int Q(int t)
    {
        var index = Math.Abs(_times.BinarySearch(t) + 1);
        var time = _times[index - 1];
        return _leaders[time];
    }
}