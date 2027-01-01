

namespace BitCraft.Spacetime
{
    public partial class DimensionDescriptionState
    {
        public static DimensionDescriptionState Get(uint EntityId)
        {
            return SpacetimeService.conn.Db.DimensionDescriptionState.DimensionId.Find(EntityId);
        }

        public static bool TryGet(uint EntityId, out DimensionDescriptionState result)
        {
            result = SpacetimeService.conn.Db.DimensionDescriptionState.DimensionId.Find(EntityId);
            return result != null;
        }

        public static bool HasDimension(uint EntityId)
        {
            return TryGet(EntityId, out var _);
        }

        /// <summary>
        /// True for an interior with its own terrain, for example the island of a player house. Other interiors have a flat chunk that is not drawn.
        /// </summary>
        public bool HasInteriorTerrain => (SpacetimeService.conn.Db.InteriorInstanceDesc.Id.Find(InteriorInstanceId)?.InteriorTerrainId ?? 0) != 0;
    }
}


