using static System.Char;

public class Solution
{
    public string Reformat(string s)
    {
        var list1 = s.Where(IsDigit).ToList();
        var list2 = s.Where(IsLetter).ToList();
        var diff = list1.Count - list2.Count;

        if (Math.Abs(diff) > 1)
            return string.Empty;

        (list1, list2) = diff > 0 ? (list1, list2) : (list2, list1);

        var result = Enumerable.Range(0, s.Length)
            .Select(i => int.IsEvenInteger(i)? list1[i / 2] : list2[i / 2]);

        return string.Concat(result);
    }
}