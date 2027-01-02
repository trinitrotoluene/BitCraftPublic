#if UNITY_EDITOR && ODIN_INSPECTOR
using System.Collections.Generic;
using BitCraft.StaticData;
using BitCraft.WorldGeneration_4_0;
using Sirenix.OdinInspector.Editor.Validation;

[assembly: RegisterValidationRule(typeof(InteriorTerrainValidator), Name = "InteriorTerrain Validator",
    Description = "Ensures that each list of an InteriorTerrain has one value for each large tile of a chunk.")]
public class InteriorTerrainValidator : RootObjectValidator<InteriorTerrain>
{
    protected override void Validate(ValidationResult result)
    {
        ValidateCount(result, nameof(Value.elevations), Value.elevations);
        ValidateCount(result, nameof(Value.waterLevels), Value.waterLevels);
        ValidateCount(result, nameof(Value.waterBodyTypes), Value.waterBodyTypes);
    }

    private static void ValidateCount<T>(ValidationResult result, string listName, List<T> values)
    {
        const int expected = WorldDefinition.TerrainChunkWidth * WorldDefinition.TerrainChunkHeight;
        var count = values?.Count ?? 0;
        if (count != expected)
        {
            result.AddError($"{listName} has {count} values, but a chunk has {expected} large tiles.");
        }
    }
}
#endif
