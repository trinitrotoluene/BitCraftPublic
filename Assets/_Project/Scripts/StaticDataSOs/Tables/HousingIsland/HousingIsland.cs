using System;
using System.Collections.Generic;
using BitCraft.Spacetime;
using Sirenix.OdinInspector;

namespace BitCraft.StaticData
{
    /// <summary>
    /// Theme of the island around a player house: everything except the shape, which is an InteriorTerrain.
    /// </summary>
    public class HousingIsland : StaticDataScriptableObject<HousingIslandDesc>
    {
        [InfoBox("Leave empty for the default island.")]
        [StaticDataFilterable]
        public Collectible collectible;

        [StaticDataFilterable, Required]
        public Biome biome;

        [StaticDataFilterable]
        public InteriorEnvironment environment;

        [StaticDataFilterable, Required]
        public ResourceClump resourceClump;

        public override string DisplayName => collectible != null ? collectible.DisplayName : "Default";

        protected override HousingIslandDesc ToSats()
        {
            return new HousingIslandDesc
            {
                CollectibleId = collectible != null ? collectible.id : 0,
                Biome = (byte)biome.biomeType,
                InteriorEnvironmentId = environment != null ? environment.id : null,
                ResourceClumpId = resourceClump.id,
            };
        }

        public override Action<List<HousingIslandDesc>> GetUploadReducer()
        {
            return SpacetimeService.conn.Reducers.ImportHousingIslandDesc;
        }

        public override string GetStageReducer()
        {
            return "stage_housing_island_desc";
        }

        public override object GetPrimaryKey(HousingIslandDesc sat)
        {
            return sat.CollectibleId;
        }
    }
}
