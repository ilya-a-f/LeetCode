/**
 * Definition for a category handler.
 * class CategoryHandler {
 *     public CategoryHandler(int[] categories);
 *     public bool HaveSameCategory(int a, int b);
 * }
 */
public class Solution
{
    public int NumberOfCategories(int n, CategoryHandler categoryHandler)
    {
        var categories = new HashSet<int>();

        for (var i = 0; i < n; i++)
        {
            if (categories.All(c => !categoryHandler.HaveSameCategory(c, i)))
                categories.Add(i);
        }

        return categories.Count;
    }
}