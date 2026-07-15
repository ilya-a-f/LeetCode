using System.Text;

public class Solution
{
    public IList<string> GenerateAbbreviations(string word)
    {
        var result = new List<string>();
        var sb = new StringBuilder(); // reusable buffer avoids repeated string allocations at every node
        Generate(sb, 0);
        return result;

        void Generate(StringBuilder current, int index)
        {
            if (index == word.Length)
            {
                result.Add(current.ToString()); // materialize string only once, at the leaf
                return;
            }

            current.Append(word[index]);       // append literal char in-place (O(1) amortized)
            Generate(current, index + 1);
            current.Length--;                  // backtrack: remove the literal char, no copy needed

            if (current.Length > 0 && char.IsDigit(current[^1]))
                return;

            for (var next = index + 1; next <= word.Length; next++)
            {
                var length = next - index;
                var lengthStr = length.ToString();
                current.Append(lengthStr);     // append digits in-place instead of new concatenated string
                Generate(current, next);
                current.Length -= lengthStr.Length; // backtrack: shrink buffer back to prior state
            }
        }
    }
}