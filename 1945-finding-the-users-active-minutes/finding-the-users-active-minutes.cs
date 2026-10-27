public class Solution
{
    public int[] FindingUsersActiveMinutes(int[][] logs, int k)
    {
        var answer = new int[k];
        // user id -> unique minutes
        var dict = new Dictionary<int, HashSet<int>>();

        foreach (var log in logs)
        {
            var user = log[0];
            var time = log[1];

            if (!dict.TryGetValue(user, out var minutes))
                dict[user] = minutes = new();

            if (!minutes.Add(time))
                continue;

            var uam = minutes.Count;
            if (uam - 2 >= 0)
                answer[uam - 2] -= 1;

            answer[uam - 1] += 1;
        }

        return answer;
    }
}