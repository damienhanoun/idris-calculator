using System.Text.Json.Serialization;

namespace IdrisCalculator.Core.Models;

public record Item(string Name);

public record DatabaseRoot(
    [property: JsonPropertyName("recipes")] List<Recipe> Recipes);

public record Input(
    [property: JsonPropertyName("itemName")] string ItemName,
    [property: JsonPropertyName("quantity")] decimal Quantity);

public record Recipe(
    [property: JsonPropertyName("name")] string Name,
    [property: JsonPropertyName("durationMinutes")] decimal DurationMinutes,
    [property: JsonPropertyName("inputs")] List<Input> Inputs,
    [property: JsonPropertyName("outputs")] List<Output> Outputs);

public record Output(
    [property: JsonPropertyName("itemName")] string ItemName,
    [property: JsonPropertyName("quantity")] decimal Quantity);
