using IdrisCalculator.Core.Models;

namespace IdrisCalculator.Core;

public class TimeEstimator
{
    public decimal CalculateTotalMinutes(string targetItemName, int quantity, List<Recipe> recipes)
    {
        var producedItems = new Dictionary<string, decimal>();
        var currentDependencyPath = new HashSet<string>();
        return CalculateTotalMinutesRecursive(targetItemName, quantity, recipes, producedItems, currentDependencyPath);
    }

    private decimal CalculateTotalMinutesRecursive(
        string targetItemName,
        decimal quantity,
        List<Recipe> recipes,
        Dictionary<string, decimal> producedItems,
        HashSet<string> currentDependencyPath)
    {
        if (!currentDependencyPath.Add(targetItemName))
        {
            throw new ArgumentException();
        }

        try
        {
            var recipesToProduceItem = recipes.Where(recipe => recipe.Outputs.Any(output => output.ItemName == targetItemName)).ToList();

            if (!recipesToProduceItem.Any())
            {
                throw new ArgumentException();
            }

            var selectedRecipeData = recipesToProduceItem
                .Select(recipe =>
                {
                    var output = recipe.Outputs.First(o => o.ItemName == targetItemName);
                    var recipeRuns = Math.Ceiling(quantity / output.Quantity);
                    var totalDuration = recipe.DurationMinutes * recipeRuns;
                    return new { Recipe = recipe, Output = output, TotalDuration = totalDuration };
                })
                .OrderBy(data => data.TotalDuration)
                .First();

            var recipe = selectedRecipeData.Recipe;
            var output = selectedRecipeData.Output;
            var quantityPerRecipe = output.Quantity;
            var recipesNeeded = Math.Ceiling(quantity / quantityPerRecipe);
            var durationMinutes = recipe.DurationMinutes * recipesNeeded;

            var totalDurationMinutes = durationMinutes;

            foreach (var input in recipe.Inputs)
            {
                var requiredQuantity = input.Quantity * recipesNeeded;

                if (producedItems.ContainsKey(input.ItemName))
                {
                    var availableQuantity = producedItems[input.ItemName];
                    if (availableQuantity >= requiredQuantity)
                    {
                        producedItems[input.ItemName] -= requiredQuantity;
                        continue;
                    }

                    requiredQuantity -= availableQuantity;
                    producedItems[input.ItemName] = 0;
                }

                totalDurationMinutes += CalculateTotalMinutesRecursive(input.ItemName, requiredQuantity, recipes, producedItems, currentDependencyPath);
            }

            foreach (var recipeOutput in recipe.Outputs)
            {
                if (recipeOutput.ItemName != targetItemName)
                {
                    var producedQuantity = recipeOutput.Quantity * recipesNeeded;
                    if (!producedItems.TryAdd(recipeOutput.ItemName, producedQuantity))
                    {
                        producedItems[recipeOutput.ItemName] += producedQuantity;
                    }
                }
            }

            return totalDurationMinutes;
        }
        finally
        {
            currentDependencyPath.Remove(targetItemName);
        }
    }
}