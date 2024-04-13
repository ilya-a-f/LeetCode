public class Solution
{
    public int CountMatches(IList<IList<string>> items, string ruleKey, string ruleValue) =>
        items.Count(item => item switch
        {
            [var t, _, _] when ruleKey == "type"  => ruleValue == t,
            [_, var c, _] when ruleKey == "color" => ruleValue == c,
            [_, _, var n] when ruleKey == "name"  => ruleValue == n,
        });
}