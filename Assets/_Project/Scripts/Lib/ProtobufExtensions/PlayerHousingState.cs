using System.Collections.Generic;
using System.Linq;

namespace BitCraft.Global
{
    public partial class PlayerHousingState
    {
        public static PlayerHousingState Get(ulong entityId) => SpacetimeService.global.Db.PlayerHousingState.EntityId.Find(entityId);
        public static bool TryGet(ulong entityId, out PlayerHousingState result)
        {
            result = Get(entityId);
            return result != null;
        }
    }
}

namespace BitCraft.Spacetime
{
    public partial class PlayerHousingState
    {
        public static IEnumerable<PlayerHousingState> Enumerator => SpacetimeService.conn.Db.PlayerHousingState.Iter();

        public static PlayerHousingState Get(ulong entityId) => SpacetimeService.conn.Db.PlayerHousingState.EntityId.Find(entityId);
        public static bool TryGet(ulong entityId, out PlayerHousingState result)
        {
            result = Get(entityId);
            return result != null;
        }

        public static PlayerHousingState Current
        {
            get
            {
                var network = DimensionNetworkState.Get(Dimensions.CurrentDimensionId);
                if (network == null)
                {
                    return null;
                }
                var housing = SpacetimeService.conn.Db.PlayerHousingState.Iter().FirstOrDefault(ph => ph.NetworkEntityId == network.EntityId);
                return housing;
            }
        }

        public PlayerHousingCustomizationState Customization => SpacetimeService.conn.Db.PlayerHousingCustomizationState.EntityId.Find(EntityId);

        /// <summary>
        /// Selected island theme of the house in the current dimension. Null if there is no island. This searches all houses, so keep the
        /// result when you need it for many tiles.
        /// </summary>
        public static HousingIslandDesc CurrentIsland
        {
            get
            {
                var housing = Current;
                if (housing == null || !Dimensions.CurrentDimension.HasInteriorTerrain)
                {
                    return null;
                }
                var islandId = housing.Customization?.IslandCollectibleId ?? 0; // 0 = default island
                return SpacetimeService.conn.Db.HousingIslandDesc.CollectibleId.Find(islandId);
            }
        }

        /// <summary>
        /// Biome of <see cref="CurrentIsland"/>. The terrain chunk keeps the biome that the server rules use.
        /// </summary>
        public static Biome? CurrentIslandBiome => (Biome?)CurrentIsland?.Biome;

    }
}