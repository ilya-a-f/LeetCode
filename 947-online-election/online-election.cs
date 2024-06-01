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

/*
        foreach (var (t, l) in CurrentLeader)
        {
            Console.WriteLine($"time={t} leader={l}");
        }
*/
    }
    
    public int Q(int t)
    {
        //Console.WriteLine("Q=" + t);
        var left = 0;
        var right = CurrentLeader.Count;

        while (left < right)
        {
            var mid = left + (right - left) / 2;

            var time = CurrentLeader.GetKeyAtIndex(mid);
            //Console.WriteLine($"left={left} right={right} mid={mid} time={time} t={t} {t >= time}");

            if (t < time)
                right = mid;
            else
                left = mid + 1;
        }

        return CurrentLeader.GetValueAtIndex(left - 1);
    }
}