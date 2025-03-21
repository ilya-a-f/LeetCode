public class Solution
{
    public IList<string> FindAllRecipes(string[] recipes, IList<IList<string>> ingredients, string[] supplies)
    {
        var recipeDict = recipes.Zip(ingredients).ToDictionary(p => p.First, p => p.Second);
        var canMakeDict = supplies.ToDictionary(s => s, s => true);
        return recipes.Where(CanMake).ToList();

        bool CanMake(string recipe)
        {
            if (canMakeDict.TryGetValue(recipe, out var canMake))
                return canMake;

            if (!recipeDict.TryGetValue(recipe, out var ingredients))
                return false;

            canMakeDict[recipe] = false;

            foreach (var ingredient in ingredients)
                if (!CanMake(ingredient))
                    return false;

            return canMakeDict[recipe] = true;
        }
    }
}