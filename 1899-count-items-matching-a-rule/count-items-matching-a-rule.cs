public class Solution
{
    static Dictionary<string, int> key2index = new()
    {
        ["type"]  = 0,
        ["color"] = 1,
        ["name"]  = 2,
    };

    public int CountMatches(IList<IList<string>> items, string ruleKey, string ruleValue) =>
        items.Count(item => item[key2index[ruleKey]] == ruleValue);
}