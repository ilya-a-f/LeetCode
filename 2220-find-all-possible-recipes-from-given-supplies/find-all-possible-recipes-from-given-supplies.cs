public class Solution
{
    public IList<string> FindAllRecipes(string[] recipes, IList<IList<string>> ingredients, string[] supplies)
    {
        var canMakeDict = new Dictionary<string, bool>();
        Array.ForEach(supplies, s => canMakeDict[s] = true);

        var recipeDict = Enumerable.Range(0, recipes.Length)
            .ToDictionary(i => recipes[i], i => ingredients[i]);
        
        return recipes.Where(TryMake).ToList();

        bool TryMake(string ingredient)
        {
            if (canMakeDict.TryGetValue(ingredient, out var canMake))
                return canMake;

            if (!recipeDict.TryGetValue(ingredient, out var subIngredients))
                return false;
            
            canMake = true;
            canMakeDict[ingredient] = false;

            foreach (var subIngredient in subIngredients)
                canMake &= TryMake(subIngredient);

            return canMakeDict[ingredient] = canMake;
        }
    }
}