public class Solution
{
    public int CountMatches(IList<IList<string>> items, string ruleKey, string ruleValue) =>
        items.Count(item =>
        {
            if (item is [var type, var color, var name])
            {
                return ruleKey switch
                {
                    "type"  => ruleValue == type,
                    "color" => ruleValue == color,
                    "name"  => ruleValue == name,
                };
            }
            else
            {
                throw new InvalidOperationException();
            }
        });
}