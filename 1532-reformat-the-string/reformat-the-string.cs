using static System.Char;

public class Solution
{
    public string Reformat(string s)
    {
        var diff = s.Count(IsDigit) - s.Count(IsLetter);

        if (Math.Abs(diff) > 1)
            return string.Empty;

        var result = new StringBuilder();
        var e1 = s.Where(IsDigit).GetEnumerator();
        var e2 = s.Where(IsLetter).GetEnumerator();
        (e1, e2) = diff > 0 ? (e1, e2) : (e2, e1);
        var hasNext1 = e1.MoveNext();
        var hasNext2 = e2.MoveNext();

        while (hasNext1 || hasNext2)
        {
            if (hasNext1)
            {
                result.Append(e1.Current);
                hasNext1 = e1.MoveNext();
            }

            if (hasNext2)
            {
                result.Append(e2.Current);
                hasNext2 = e2.MoveNext();
            }
        }

        return result.ToString();
    }
}