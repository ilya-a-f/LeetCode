public class TopVotedCandidate
{
    public SortedList<int, int> CurrentLeader = new();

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

            CurrentLeader.Add(time, leader);
        }
    }
    
    public int Q(int t)
    {
        var left = 0;
        var right = CurrentLeader.Count;

        while (left < right)
        {
            var mid = left + (right - left) / 2;
            var time = CurrentLeader.GetKeyAtIndex(mid);

            if (t < time)
                right = mid;
            else
                left = mid + 1;
        }

        return CurrentLeader.GetValueAtIndex(left - 1);
    }
}