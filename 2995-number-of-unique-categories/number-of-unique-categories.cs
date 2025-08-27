public class Solution
{
    public int NumberOfCategories(int n, CategoryHandler categoryHandler)
    {
        var same = false;
        var categories = 0;

        for (var i = 0; i < n; i++, same = false)
        {
            for (var j = 0; j < i && !same; j++)
                same = categoryHandler.HaveSameCategory(i, j);

            categories += same ? 0 : 1;
        }

        return categories;
    }
}