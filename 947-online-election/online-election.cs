public class TopVotedCandidate
{
    public SortedList<int, int> CurrentLeader = new();

    public TopVotedCandidate(int[] persons, int[] times)
    {
        int? leader = null;
        var votes = new Dictionary<int, int>();

        foreach (var (person, time) in persons.Zip(times))
        {
            votes.TryAdd(person, 0);
            votes[person] += 1;

            if (leader == null || votes[person] >= votes[leader.Value])
                leader = person;

            CurrentLeader.Add(time, leader.Value);
        }
    }
    
    public int Q(int t)
    {
        var left = 0;
        var right = CurrentLeader.Count - 1;

        while (left <= right)
        {
            var mid = left + (right - left) / 2;
            var time = CurrentLeader.GetKeyAtIndex(mid);

            if (t < time)
                right = mid - 1;
            else
                left = mid + 1;
        }

        return CurrentLeader.GetValueAtIndex(right);
    }
}