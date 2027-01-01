using System;
using System.Collections.Generic;
using BitCraft.Spacetime;
using Sirenix.OdinInspector;

namespace BitCraft.StaticData
{
    /// <summary>
    /// Terrain of the single chunk of an interior. Each list has one value per large tile, in the order of TerrainChunkState (z * 32 + x).
    /// </summary>
    public class InteriorTerrain : StaticDataScriptableObject<InteriorTerrainDesc>
    {
        [StaticDataFilterable, RenameAssetField]
        public string terrainName;

        [Required]
        public List<short> elevations;

        [Required]
        public List<short> waterLevels;

        [Required]
        public List<byte> waterBodyTypes;

        public override string DisplayName => terrainName;

        protected override InteriorTerrainDesc ToSats()
        {
            return new InteriorTerrainDesc
            {
                Id = id,
                Elevations = elevations,
                WaterLevels = waterLevels,
                WaterBodyTypes = waterBodyTypes,
            };
        }

        public override Action<List<InteriorTerrainDesc>> GetUploadReducer()
        {
            return SpacetimeService.conn.Reducers.ImportInteriorTerrainDesc;
        }

        public override string GetStageReducer()
        {
            return "stage_interior_terrain_desc";
        }

        public override object GetPrimaryKey(InteriorTerrainDesc sat)
        {
            return sat.Id;
        }
    }
}
