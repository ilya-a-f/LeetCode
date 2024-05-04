public class Solution
{
    public string OddString(string[] words) => words
        .GroupBy(w => string.Join(" ", Difference(w)))
        .First(gr => gr.Count() == 1)
        .First();

    int[] Difference(string word) => word.Skip(1).Zip(word, (a, b) => b - a).ToArray();

    //string HashCode(int[] diff) => string.Concat()
}