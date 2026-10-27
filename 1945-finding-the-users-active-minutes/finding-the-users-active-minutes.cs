using static System.Runtime.InteropServices.CollectionsMarshal;

public class Solution
{
    public int[] FindingUsersActiveMinutes(int[][] logs, int k)
    {
        var answer = new int[k];
        var dict = new Dictionary<int, HashSet<int>>();

        foreach (var log in logs)
        {
            var user = log[0];
            var time = log[1];
            ref var minutes = ref GetValueRefOrAddDefault(dict, user, out _);
            minutes ??= new();

            if (!minutes.Add(time))
                continue;

            var uam = minutes.Count;
            answer[uam - 1]++;

            if (uam - 2 >= 0)
                answer[uam - 2]--;
        }

        return answer;
    }
}