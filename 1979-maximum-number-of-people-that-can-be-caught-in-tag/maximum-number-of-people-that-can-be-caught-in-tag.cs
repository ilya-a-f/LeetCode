public class Solution
{
    public int CatchMaximumAmountofPeople(int[] team, int dist)
    {
        var result = 0;
        var indices0 = Indices(0).GetEnumerator();
        var indices1 = Indices(1).GetEnumerator();
        var hasNext0 = indices0.MoveNext();
        var hasNext1 = indices1.MoveNext();

        while (hasNext0 && hasNext1)
        {
            var peek0 = indices0.Current;
            var peek1 = indices1.Current;

            if (peek0 < peek1 - dist)
                hasNext0 = indices0.MoveNext();

            if (peek0 > peek1 + dist)
                hasNext1 = indices1.MoveNext();

            if (peek0 >= peek1 - dist &&
                peek0 <= peek1 + dist)
            {
                hasNext0 = indices0.MoveNext();
                hasNext1 = indices1.MoveNext();
                result += 1;
            }
        }

        return result;

        IEnumerable<int> Indices(int it)
        {
            for (var i = 0; i < team.Length; i++)
            {
                if (team[i] == it)
                    yield return i;
            }
        }
    }
}