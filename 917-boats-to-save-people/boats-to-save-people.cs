public class Solution
{
    public int NumRescueBoats(Span<int> people, int limit)
    {
        people.Sort();
        var result = 0;

        while (!people.IsEmpty)
        {
            result += 1;
            var i = people[0] + people[^1] <= limit && people.Length > 1 ? 1 : 0;
            people = people[i..^1];
        }

        return result;
    }
}