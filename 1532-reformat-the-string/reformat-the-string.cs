public class Solution
{
    public string Reformat(string s)
    {
        var list1 = s.Where(char.IsDigit).ToList();
        var list2 = s.Where(char.IsLetter).ToList();

        if (list1.Count < list2.Count)
            (list1, list2) = (list2, list1);

        if (list1.Count - list2.Count > 1)
            return string.Empty;

        var result = new StringBuilder(s.Length);

        for (var i = 0; i < s.Length; i++)
        {
            var b = int.IsEvenInteger(i);
            result.Append(b ? list1[i / 2] : list2[i / 2]);
        }

        return result.ToString();
    }
}