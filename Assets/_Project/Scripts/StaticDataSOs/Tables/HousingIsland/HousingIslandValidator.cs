#if UNITY_EDITOR && ODIN_INSPECTOR
using System.Linq;
using BitCraft.Spacetime;
using BitCraft.StaticData;
using Sirenix.OdinInspector.Editor.Validation;

[assembly: RegisterValidationRule(typeof(HousingIslandValidator), Name = "HousingIsland Validator",
    Description = "Ensures that a HousingIsland uses a collectible of the correct type and a resource clump with valid resources. " +
                  "The server reads all clumps when resources regrow, and panics on an empty or invalid clump.")]
public class HousingIslandValidator : RootObjectValidator<HousingIsland>
{
    protected override void Validate(ValidationResult result)
    {
        if (Value.collectible != null && Value.collectible.type != CollectibleType.HousingIsland)
        {
            result.AddError($"Collectible {Value.collectible.DisplayName} is not of type {CollectibleType.HousingIsland}.");
        }

        if (Value.resourceClump == null)
        {
            return;
        }

        if (Value.resourceClump.placements == null || Value.resourceClump.placements.Count == 0)
        {
            result.AddError("The resource clump of a housing island must contain at least one resource.");
            return;
        }

        if (Value.resourceClump.placements.Any(p => p.resource == null))
        {
            result.AddError("The resource clump of a housing island can't contain null resources.");
        }
    }
}
#endif
