public class Solution
{
    public int CountMatches(IList<IList<string>> items, string ruleKey, string ruleValue)
    {
        var idx = ruleKey switch
        {
            "type"  => 0,
            "color" => 1,
            "name"  => 2,
        };

        return items.Count(item => item[idx] == ruleValue);
    }
}