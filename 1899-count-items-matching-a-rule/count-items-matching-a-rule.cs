public class Solution
{
    public int CountMatches(IList<IList<string>> items, string ruleKey, string ruleValue) =>
        items.Count(item => ruleKey switch
        {
            "type"  => ruleValue == item[0],
            "color" => ruleValue == item[1],
            "name"  => ruleValue == item[2],
        });
}