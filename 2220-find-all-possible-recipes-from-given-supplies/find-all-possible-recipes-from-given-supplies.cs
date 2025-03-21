public class Solution
{
    public IList<string> FindAllRecipes(string[] recipes, IList<IList<string>> ingredients, string[] supplies)
    {
        var canMakeDict = supplies.ToDictionary(s => s, s => true);
        var recipeDict = recipes.Zip(ingredients).ToDictionary();
        return recipes.Where(CanMake).ToList();

        bool CanMake(string recipe)
        {
            if (canMakeDict.TryGetValue(recipe, out var canMake))
                return canMake;

            if (!recipeDict.TryGetValue(recipe, out var subIngredients))
                return false;

            canMakeDict[recipe] = false;
            canMakeDict[recipe] = subIngredients.All(CanMake);
            return canMakeDict[recipe];
        }
    }
}