public class Solution
{
    public int NumRescueBoats(Span<int> people, int limit)
    {
        people.Sort();
        var result = 0;

        while (!people.IsEmpty)
        {
            result += 1;
            //Console.WriteLine($"len={people.Length} 0={people[0]} 1={people[^1]}");
            if (people[0] + people[^1] <= limit && people.Length > 1)
                people = people[1..^1];
            else
                people = people[..^1];
        }

        return result;
    }
}