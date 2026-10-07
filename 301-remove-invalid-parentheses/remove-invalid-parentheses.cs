public class Solution {
    public IList<string> RemoveInvalidParentheses(string s) {
        int leftRemove = 0, rightRemove = 0;
        foreach (char c in s) {
            if (c == '(') leftRemove++;
            else if (c == ')') {
                if (leftRemove > 0) leftRemove--;
                else rightRemove++;
            }
        }

        if (leftRemove + rightRemove == s.Length) return new List<string> { "" };
        if (leftRemove == 0 && rightRemove == 0) return new List<string> { s };

        var builder = new char[s.Length - (leftRemove + rightRemove)];
        var results = new List<string>();
        Dfs(s, 0, 0, leftRemove, rightRemove, 0, false, builder, results);
        return results;
    }

    void Dfs(string s, int sPos, int bPos, int left, int right, int open,
             bool prevRemoved, char[] builder, List<string> results) {
        if (sPos == s.Length) {
            if (left == 0 && right == 0 && open == 0)
                results.Add(new string(builder));
            return;
        }

        // Prune: not enough chars left to make the required removals.
        if (s.Length - sPos < left + right) return;

        char c = s[sPos];
        bool sameAsPrev = sPos > 0 && s[sPos - 1] == c;

        // Option 1: remove c. Only allowed if it starts a run
        // or the previous identical char was also removed.
        bool canRemove = (c == '(' && left > 0) || (c == ')' && right > 0);
        if (canRemove && (!sameAsPrev || prevRemoved)) {
            Dfs(s, sPos + 1, bPos,
                c == '(' ? left - 1 : left,
                c == ')' ? right - 1 : right,
                open, true, builder, results);
        }

        // Option 2: keep c.
        if (bPos == builder.Length) return;          // no room left; must remove
        int newOpen = open + (c == '(' ? 1 : c == ')' ? -1 : 0);
        if (newOpen < 0) return;                     // unmatched ')' in prefix
        builder[bPos] = c;
        Dfs(s, sPos + 1, bPos + 1, left, right, newOpen, false, builder, results);
    }
}