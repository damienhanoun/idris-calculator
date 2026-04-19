using IdrisCalculator.Core;
using IdrisCalculator.Core.Models;
using NFluent;

namespace IdrisCalculator.Tests;

public class EstimationTests
{
    private static readonly TimeEstimator TimeEstimator = new();

    [Fact]
    public void Should_throw_when_item_cannot_be_produced()
    {
        // Arrange
        var recipes = new List<Recipe>();
        var itemName = "Quantanium";

        // Act
        Action act = () => TimeEstimator.CalculateTotalMinutes(itemName, 1, recipes);

        // Assert
        Check.ThatCode(act).Throws<ArgumentException>();
    }

    [Fact]
    public void Should_estimate_time_for_single_recipe_execution_when_item_has_direct_recipe()
    {
        // Arrange
        var recipes = new List<Recipe>
        {
            new("Mission", 120, [], [new Output("MG Script", 1)])
        };
        var itemName = "MG Script";

        // Act
        var totalMinutes = TimeEstimator.CalculateTotalMinutes(itemName, 1, recipes);

        // Assert
        Check.That(totalMinutes).IsEqualTo(120);
    }

    [Fact]
    public void Should_estimate_time_for_single_execution_even_if_it_overproduces()
    {
        // Arrange
        var recipes = new List<Recipe>
        {
            new("Mission", 120, [], [new Output("MG Script", 2)])
        };
        var itemName = "MG Script";

        // Act
        var totalMinutes = TimeEstimator.CalculateTotalMinutes(itemName, 1, recipes);

        // Assert
        Check.That(totalMinutes).IsEqualTo(120);
    }

    [Fact]
    public void Should_estimate_time_for_multiple_executions()
    {
        // Arrange
        var recipes = new List<Recipe>
        {
            new("Mission", 60, [], [new Output("MG Script", 1)])
        };
        var itemName = "MG Script";

        // Act
        var totalMinutes = TimeEstimator.CalculateTotalMinutes(itemName, 2, recipes);

        // Assert
        Check.That(totalMinutes).IsEqualTo(120);
    }

    [Fact]
    public void Should_estimate_time_for_nested_dependencies()
    {
        // Arrange
        var recipes = new List<Recipe>
        {
            new("Mission", 20, [], [new Output("MG Script", 5)]),
            new("Wikelo exchange", 0, [new Input("MG Script", 30)], [new Output("Wikelo favor", 1)])
        };
        var itemName = "Wikelo favor";

        // Act
        var totalMinutes = TimeEstimator.CalculateTotalMinutes(itemName, 1, recipes);

        // Assert
        Check.That(totalMinutes).IsEqualTo(120);
    }

    [Fact]
    public void Should_estimate_time_for_multiple_executions_across_nested_dependencies()
    {
        // Arrange
        var recipes = new List<Recipe>
        {
            new("Mission", 20, [], [new Output("MG Script", 5)]),
            new("Wikelo exchange", 0, [new Input("MG Script", 30)], [new Output("Wikelo favor", 1)])
        };
        var itemName = "Wikelo favor";

        // Act
        var totalMinutes = TimeEstimator.CalculateTotalMinutes(itemName, 2, recipes);

        // Assert
        Check.That(totalMinutes).IsEqualTo(240);
    }

    [Fact]
    public void Should_execute_enough_missions_to_cover_required_intermediate_items()
    {
        // Arrange
        var recipes = new List<Recipe>
        {
            new("Mission", 20, [], [new Output("MG Script", 4)]),
            new("Wikelo exchange", 0, [new Input("MG Script", 10)], [new Output("Wikelo favor", 1)])
        };

        // Act
        var totalMinutes = TimeEstimator.CalculateTotalMinutes("Wikelo favor", 1, recipes);

        // Assert
        Check.That(totalMinutes).IsEqualTo(60);
    }

    [Fact]
    public void Should_count_shared_outputs_only_once_when_one_recipe_covers_multiple_required_items()
    {
        // Arrange
        var recipes = new List<Recipe>
        {
            new("Valakkar", 120, [], [
                new Output("Valakkar Fang APEX", 1),
                new Output("Irradiated Valakkar Pearl (Grade AAA)", 1)
            ]),
            new("Exchange for IDRIS-P", 0, [
                new Input("Valakkar Fang APEX", 1),
                new Input("Irradiated Valakkar Pearl (Grade AAA)", 1)
            ], [
                new Output("IDRIS-P", 1)
            ])
        };

        // Act
        var totalMinutes = TimeEstimator.CalculateTotalMinutes("IDRIS-P", 1, recipes);

        // Assert
        Check.That(totalMinutes).IsEqualTo(120);
    }

    [Fact]
    public void Should_estimate_time_when_same_item_is_required_directly_and_as_dependency()
    {
        // Arrange
        var recipes = new List<Recipe>
        {
            new("Exchange for IDRIS-P", 0,
                [
                    new Input("MG Script", 50), // 200 minutes
                    new Input("Wikelo Favor", 2) // 20 MG Script - 80 minutes
                ],
                [
                    new Output("IDRIS-P", 1)
                ]),

            new("Mission", 20, [],
            [
                new Output("MG Script", 5)
            ]),

            new("Exchange mg script for wikelo favor", 0,
                [
                    new Input("MG Script", 10) // 40 minutes
                ],
                [
                    new Output("Wikelo Favor", 1)
                ])
        };

        // Act
        var totalMinutes = TimeEstimator.CalculateTotalMinutes("IDRIS-P", 1, recipes);

        // Assert
        Check.That(totalMinutes).IsEqualTo(280);
    }

    [Fact]
    public void Should_estimate_time_by_summing_all_required_input_branches()
    {
        // Arrange
        var recipes = new List<Recipe>
        {
            new("Exchange for IDRIS-P", 0,
                [
                    new Input("MG Script", 10),
                    new Input("Quantanium", 10)
                ],
                [
                    new Output("IDRIS-P", 1)
                ]),

            new("MG Script mission", 20, [],
            [
                new Output("MG Script", 5)
            ]),

            new("Quantanium mining", 60, [],
            [
                new Output("Quantanium", 5)
            ])
        };

        // Act
        var totalMinutes = TimeEstimator.CalculateTotalMinutes("IDRIS-P", 1, recipes);

        // Assert
        // MG Script: 10 / 5 = 2 runs → 40 min
        // Quantanium: 10 / 5 = 2 runs → 120 min
        // Total = 160
        Check.That(totalMinutes).IsEqualTo(160);
    }

    [Fact]
    public void Should_estimate_only_missing_quantity_when_part_of_required_input_is_already_available()
    {
        // Arrange
        var recipes = new List<Recipe>
        {
            new("Exchange for IDRIS-P", 0,
                [
                    new Input("RCMBNT-XTL-1", 1),
                    new Input("ASD Secure Drive", 15)
                ],
                [
                    new Output("IDRIS-P", 1)
                ]),

            new("Hyperion RCMBNT-XTL-1", 60, [],
            [
                new Output("RCMBNT-XTL-1", 1),
                new Output("ASD Secure Drive", 10)
            ]),

            new("ASD fallback mission", 30, [],
            [
                new Output("ASD Secure Drive", 5)
            ])
        };

        // Act
        var totalMinutes = TimeEstimator.CalculateTotalMinutes("IDRIS-P", 1, recipes);

        // Assert
        // Hyperion run: 60 min → RCMBNT-XTL-1 + 10 ASD
        // Remaining ASD needed: 5 → fallback mission: 30 min
        // Total = 90
        Check.That(totalMinutes).IsEqualTo(90);
    }
    
    [Fact]
    public void Should_throw_when_recipe_dependencies_form_a_cycle()
    {
        // Arrange
        var recipes = new List<Recipe>
        {
            new("Recipe A", 10,
                [
                    new Input("Item B", 1)
                ],
                [
                    new Output("Item A", 1)
                ]),

            new("Recipe B", 10,
                [
                    new Input("Item A", 1)
                ],
                [
                    new Output("Item B", 1)
                ])
        };

        // Act
        Action act = () => TimeEstimator.CalculateTotalMinutes("Item A", 1, recipes);

        // Assert
        Check.ThatCode(act).Throws<ArgumentException>();
    }
}