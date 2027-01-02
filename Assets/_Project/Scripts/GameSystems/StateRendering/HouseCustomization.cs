using System;
using System.Collections.Generic;
using System.Linq;
using BitCraft.Spacetime;
using BitCraft.VFX;
using Sirenix.OdinInspector;
using SpacetimeDB;
using UnityEngine;
using UnityEngine.Serialization;

namespace BitCraft
{
    public class HouseCustomization : MonoBehaviour
    {
        [Serializable]
        public struct Entry
        {
            [HorizontalGroup] public int CollectibleId;
            [HorizontalGroup] public GameObject Model;
        }

        [SerializeField, Required]
        private GameObject defaultWalls;
        [SerializeField, Required]
        private GameObject defaultFloor;

        [SerializeField]
        private List<Entry> walls;
        [SerializeField]
        private List<Entry> floors;

        private void Start()
        {
            if (SpacetimeService.conn == null)
            {
                return;
            }

            if (Dimensions.CurrentDimension.HasInteriorTerrain)
            {
                HideVoid();
                HideEntranceHallway();
            }

            InstantiateInterior();
            SpacetimeService.conn.Db.PlayerHousingCustomizationState.OnInsert += PlayerHousingCustomizationState_OnInsert;
            SpacetimeService.conn.Db.PlayerHousingCustomizationState.OnUpdate += PlayerHousingCustomizationState_OnUpdate; ;
        }

        private void PlayerHousingCustomizationState_OnInsert(EventContext context, PlayerHousingCustomizationState row)
        {
            InstantiateInterior();
        }

        private void PlayerHousingCustomizationState_OnUpdate(EventContext context, PlayerHousingCustomizationState oldRow, PlayerHousingCustomizationState newRow)
        {
            InstantiateInterior();
        }

        private void OnDestroy()
        {
            //The connection is already gone when the scene is torn down as part of disconnecting.
            if (SpacetimeService.conn == null)
            {
                return;
            }

            SpacetimeService.conn.Db.PlayerHousingCustomizationState.OnInsert -= PlayerHousingCustomizationState_OnInsert;
            SpacetimeService.conn.Db.PlayerHousingCustomizationState.OnUpdate -= PlayerHousingCustomizationState_OnUpdate;
        }

        // The prefabs have black boxes and fades around the rooms. They would cover the terrain.
        private void HideVoid()
        {
            //In some prefabs this component is not on the top object, so search from the root
            foreach (var child in transform.root.GetComponentsInChildren<Transform>(true))
            {
                if (child.name.StartsWith("voidBox", StringComparison.OrdinalIgnoreCase) || child.name.StartsWith("depth", StringComparison.OrdinalIgnoreCase))
                {
                    child.gameObject.SetActive(false);
                }
            }
        }

        // The stone and plank walls have a short hallway outside the door, which went into the void. Players would walk through its walls.
        private void HideEntranceHallway()
        {
            //Use the mesh names, because the object names are not the same in all prefabs
            foreach (var filter in transform.root.GetComponentsInChildren<MeshFilter>(true))
            {
                var meshName = filter.sharedMesh != null ? filter.sharedMesh.name : string.Empty;
                if (meshName is "walls" or "doorFrame1" or "t5_fence_post" or "group35_polySurface164" or "group37_polySurface164")
                {
                    //Only the renderer, because some of these objects have the inner door frame as a child
                    filter.GetComponent<Renderer>().enabled = false;
                }
            }
        }

        void InstantiateInterior()
        {
            var customization = PlayerHousingState.Current?.Customization;
            ShowFloor(customization?.FloorCollectibleId ?? 0);
            ShowWalls(customization?.WallCollectibleId ?? 0);
            HexTerrain.Instance.RefreshIslandBiome();
            if (Dimensions.CurrentDimension.HasInteriorTerrain)
            {
                CameraController.Instance.UpdateSkyboxAndPostProcessing();
            }
        }

        void ShowWalls(int collectibleId)
        {
            foreach (var entry in walls)
            {
                entry.Model.SetActive(entry.CollectibleId == collectibleId);
            }
            defaultWalls.SetActive(collectibleId == 0);
        }

        void ShowFloor(int collectibleId)
        {
            foreach (var entry in floors)
            {
                entry.Model.SetActive(entry.CollectibleId == collectibleId);
            }
            defaultFloor.SetActive(collectibleId == 0);
        }
    }
}