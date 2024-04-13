public class Solution
{
    public int CountMatches(IList<IList<string>> items, string ruleKey, string ruleValue) =>
        items.Count(item => item switch
        {
            [var type, _,  _] when ruleKey == "type"  => ruleValue == type,
            [_, var color, _] when ruleKey == "color" => ruleValue == color,
            [_, _, var name ] when ruleKey == "name"  => ruleValue == name,
        });
}