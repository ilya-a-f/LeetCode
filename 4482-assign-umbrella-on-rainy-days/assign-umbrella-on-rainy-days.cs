public class Solution
{
    public string[] AssignUmbrella(int[] rain)
    {
        var balance = 0;
        var n = rain.Length;
        var answer = new string[n];

        for (var i = 0; i < n; i++)
        {
            if (rain[i] == 0)
            {
                answer[i] = "None";
                continue;
            }

            if (rain.ElementAtOrDefault(i + 1) == 1 && balance <= 0)
            {
                answer[i] = "Alice";
                balance += 1;
            }
            else
            {
                answer[i] = "Bob";
                balance -= 1;
            }
        }

        return answer;
    }
}