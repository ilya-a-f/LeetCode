public class Solution
{
    public int NumRescueBoats(int[] people, int limit)
    {
        var boats = 0;
        var ordered = people.OrderBy(p => p);
        var list = new LinkedList<int>(ordered);

        while (list.Any())
        {
            var fatty = list.Last.Value;
            list.RemoveLast();

            if (list.Any() && list.First.Value <= (limit - fatty))
            {
                list.RemoveFirst();
            }

            boats += 1;
        }

        return boats;
    }
}