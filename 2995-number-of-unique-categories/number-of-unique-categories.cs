public class Solution
{
    public int NumberOfCategories(int n, CategoryHandler categoryHandler)
    {
        var categories = 0;

        for (var i = 0; i < n; i++)
        {
            var found = false;
            for (var j = 0; j < i; j++)
            {
                if (categoryHandler.HaveSameCategory(i, j))
                {
                    found = true;
                    break;
                }
            }

            categories += found ? 0 : 1;
        }

        return categories;
    }
}