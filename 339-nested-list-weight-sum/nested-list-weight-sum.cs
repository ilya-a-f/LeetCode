public class Solution
{
    public int DepthSum(IList<NestedInteger> nestedList, int depth = 1) =>
        nestedList.Sum(nested => nested.IsInteger() == false ?
            DepthSum(nested.GetList(), depth + 1) :
            nested.GetInteger() * depth);
}