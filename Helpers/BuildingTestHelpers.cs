using CropoutAutomate.Automation;
using gdio.common.objects;
using gdio.unreal_api;

namespace CropoutAutomate.Helpers
{
    /// <summary>
    /// Enum for building types available in Cropout
    /// </summary>
    public enum BuildingType
    {
        Shrub,
        Tree,
        House,
        Monument,
        CornField,
        WheatField,
        LettuceField,
        PumpkinField
    }

    /// <summary>
    /// Helper class for building-related operations
    /// </summary>
    public class BuildingTestHelpers(ApiClient api)
    {
        #region Public API

        /// <summary>
        /// Automates building selection, placement, and villager assignment
        /// </summary>
        /// <param name="buildingType">Type of building to construct</param>
        /// <param name="assignVillager">If true, assigns nearest villager to build it</param>
        /// <returns>True if building was successfully placed, false otherwise</returns>
        public bool PlaceBuilding(BuildingType buildingType, bool assignVillager = true)
        {
            try
            {
                Console.WriteLine($"[HELPER] Starting building process for: {buildingType}");

                // Step 1: Open build menu and select building
                if (!OpenAndSelectBuilding(buildingType))
                {
                    return false;
                }

                // Step 2: Find valid placement position
                Console.WriteLine("[STEP 2] Searching for valid placement location...");
                Vector3 townCenterScreenPos = api.GetObjectPosition(Cropout.TownCenter, CoordinateConversion.WorldToScreenPoint);
                Vector2 validPosition = FindValidPlacementPosition(townCenterScreenPos);

                if (float.IsNaN(validPosition.x) || float.IsNaN(validPosition.y))
                {
                    Console.WriteLine("[ERROR] Could not find valid placement location");
                    CloseBuildMenu();
                    return false;
                }

                Console.WriteLine($"[SUCCESS] Valid placement found at ({validPosition.x:F1}, {validPosition.y:F1})");

                // Step 3: Confirm placement
                Console.WriteLine("[STEP 3] Confirming placement...");
                api.Wait(1500);
                api.MouseMoveToObject(Cropout.BuildConfirmButton, 100);
                api.Click(MouseButtons.LEFT, 100);
                Console.WriteLine("[SUCCESS] Placement confirmed");

                // Step 4: Close menus
                api.Wait(500);
                ClosePlaceMenu();
                api.Wait(1500);
                CloseBuildMenu();
                api.Wait(1500);

                // Step 5: Find the newly placed building
                Console.WriteLine("[STEP 4] Locating newly placed building...");
                LiteGameObject newBuilding = FindNewlyPlacedBuilding(buildingType);

                if (newBuilding == null)
                {
                    Console.WriteLine("[WARNING] Could not locate newly placed building");
                    return true; // Building was placed, just couldn't find it
                }

                Vector3 buildingWorldPos = api.GetObjectPosition(newBuilding.HierarchyPath);
                Console.WriteLine($"[SUCCESS] Building located at ({buildingWorldPos.x:F1}, {buildingWorldPos.y:F1}, {buildingWorldPos.z:F1})");

                // Step 6: Assign villager if requested
                if (assignVillager)
                {
                    Console.WriteLine("[STEP 5] Assigning villager to building...");
                    bool assigned = AssignNearestVillagerToBuilding(newBuilding.HierarchyPath, buildingWorldPos);
                    Console.WriteLine(assigned ? "[SUCCESS] Villager assigned" : "[WARNING] Could not assign villager");
                }

                Console.WriteLine($"[HELPER] Building process completed for: {buildingType}");
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] Exception: {ex.Message}\n[STACK] {ex.StackTrace}");
                try { CloseBuildMenu(); } catch { }
                return false;
            }
        }

        /// <summary>
        /// Gets count of specific building type in the world
        /// </summary>
        public int GetBuildingCount(string buildingClass)
        {
            try
            {
                List<LiteGameObject> buildings = api.GetObjectList(buildingClass, true);
                if (buildings == null)
                    return 0;

                return buildings.Count;
            }
            catch
            {
                // If class doesn't exist yet, return 0
                return 0;
            }
        }

        #endregion

        #region Building Type Mapping

        public string GetBuildingClassFromType(BuildingType buildingType)
        {
            return buildingType switch
            {
                BuildingType.House => Cropout.HouseClass,
                BuildingType.Monument => Cropout.MonumentClass,
                BuildingType.Tree => Cropout.TreeClass,
                BuildingType.CornField => Cropout.CornClass,
                BuildingType.WheatField => Cropout.WheatClass,
                BuildingType.LettuceField => Cropout.LettuceClass,
                BuildingType.PumpkinField => Cropout.PumpkinClass,
                BuildingType.Shrub => Cropout.ShrubClass,
                _ => Cropout.HouseClass
            };
        }

        public string GetBuildingDisplayName(BuildingType buildingType)
        {
            return buildingType switch
            {
                BuildingType.House => Cropout.BuildingNames.House,
                BuildingType.Monument => Cropout.BuildingNames.Monument,
                BuildingType.Tree => Cropout.BuildingNames.Tree,
                BuildingType.WheatField => Cropout.BuildingNames.WheatField,
                BuildingType.CornField => Cropout.BuildingNames.CornField,
                BuildingType.LettuceField => Cropout.BuildingNames.LettuceField,
                BuildingType.PumpkinField => Cropout.BuildingNames.PumpkinField,
                BuildingType.Shrub => Cropout.BuildingNames.Shrub,
                _ => buildingType.ToString()
            };
        }

        #endregion

        #region Building Selection

        /// <summary>
        /// Opens build menu and selects the specified building type
        /// </summary>
        private bool OpenAndSelectBuilding(BuildingType buildingType)
        {
            api.CallMethod("/*[contains(@name, 'BP_PC_C')]", "InpAxisEvt_MouseMove_K2Node_InputAxisEvent_0", [150f]);
            Console.WriteLine("[STEP 1] Opening build menu...");

            api.ClickObject(MouseButtons.LEFT, Cropout.BuildButton, 100);
            api.Wait(1500);

            List<LiteGameObject> buildItems = api.GetObjectList(Cropout.BuildMenuItems, true);
            if (buildItems.Count == 0)
            {
                Console.WriteLine("[ERROR] No build items found");
                CloseBuildMenu();
                return false;
            }

            string targetName = GetBuildingDisplayName(buildingType);
            
            // Find the target building and its index
            for (int index = 0; index < buildItems.Count; index++)
            {
                LiteGameObject buildItem = buildItems[index];
                string displayName = api.CallMethod<string>(buildItem.HierarchyPath + Cropout.BuildItemTitle, Cropout.Methods.GetText, null);
                
                Console.WriteLine($"[INFO] Index {index}: {displayName}");

                if (displayName.Contains(targetName))
                {
                    bool isEnabled = api.CallMethod<bool>(buildItem.HierarchyPath, Cropout.Methods.IsInteractionEnabled, null);
                    
                    if (!isEnabled)
                    {
                        Console.WriteLine($"[ERROR] '{targetName}' found but disabled (insufficient resources)");
                        CloseBuildMenu();
                        return false;
                    }

                    if (index >= 5)
                    {
                        Console.WriteLine($"[INFO] Item at index {index}, scrolling menu...");
                        api.MouseMoveToObject(buildItems[0].HierarchyPath, 10);
                        api.Wait(200);
                        api.Scroll(0, -100, 10);
                        api.Wait(500);
                    }

                    Console.WriteLine($"[SUCCESS] Selecting {displayName}");
                    api.ClickObject(MouseButtons.LEFT, buildItem.HierarchyPath, 100);
                    api.Wait(1000);
                    return true;
                }
            }

            Console.WriteLine($"[ERROR] Building '{targetName}' not found");
            CloseBuildMenu();
            return false;
        }

        #endregion

        #region Placement Logic

        /// <summary>
        /// Searches for valid placement using spiral pattern
        /// high but safe attempts number to ensure we will eventually find a place to build
        /// </summary>
        private Vector2 FindValidPlacementPosition(Vector3 centerPoint, int maxAttempts = 1500)
        {
            Console.WriteLine($"[SEARCH] Spiral search, max {maxAttempts} attempts...");

            const float startRadius = 125f;
            const float radiusIncrement = 50f;
            const float stepIncrement = 50f;

            int attemptCount = 0;
            int ring = 0;

            while (attemptCount < maxAttempts)
            {
                float ringRadius = startRadius + (ring * radiusIncrement);
                int stepsPerRing = (int)(360f / stepIncrement);

                for (int step = 0; step < stepsPerRing; step++)
                {
                    if (attemptCount >= maxAttempts)
                        break;

                    float angleDegrees = step * stepIncrement;
                    float angleRadians = angleDegrees * (float)Math.PI / 180f;

                    Vector2 testPosition = new Vector2(
                        centerPoint.x + ringRadius * (float)Math.Cos(angleRadians),
                        centerPoint.y + ringRadius * (float)Math.Sin(angleRadians)
                    );

                    attemptCount++;

                    api.MouseMoveToPoint(testPosition, 100);
                    api.Click(MouseButtons.LEFT, testPosition, 180);
                    api.Wait(1000);
                    
                    if (IsPlacementValid())
                    {
                        Console.WriteLine($"[FOUND] Valid position on attempt {attemptCount}");
                        return testPosition;
                    }

                    Console.WriteLine("[INVALID] Overlapping");
                }

                ring++;
            }

            Console.WriteLine($"[FAILED] No valid position found after {maxAttempts} attempts");
            return new Vector2(float.NaN, float.NaN);
        }

        /// <summary>
        /// Checks if current placement is valid using CanDrop property
        /// </summary>
        private bool IsPlacementValid()
        {
            try
            {
                return api.GetObjectFieldValue<bool>(Cropout.PlayerController, "Can Drop");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] Placement check failed: {ex.Message}");
                return false;
            }
        }

        #endregion

        #region Building Discovery

        /// <summary>
        /// Finds the newly placed building by searching for "Build" tag
        /// </summary>
        private LiteGameObject FindNewlyPlacedBuilding(BuildingType buildingType)
        {
            try
            {
                string buildingClass = GetBuildingClassFromType(buildingType);
                List<LiteGameObject> buildings = api.GetObjectList(buildingClass, true);

                foreach (LiteGameObject building in buildings)
                {
                    try
                    {
                        bool hasBuildTag = api.CallMethod<bool>(building.HierarchyPath, Cropout.Methods.ActorHasTag, new object[] { Cropout.Tags.Build });
                        if (hasBuildTag)
                        {
                            Console.WriteLine($"[INFO] Found building with 'Build' tag: {building.Name}");
                            return building;
                        }
                    }
                    catch { continue; }
                }

                // Fallback to last building
                if (buildings.Count > 0)
                {
                    Console.WriteLine("[WARNING] No 'Build' tag found, using last building");
                    return buildings[0];
                }

                return null;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] Could not find building: {ex.Message}");
                return null;
            }
        }

        #endregion

        #region Villager Assignment

        /// <summary>
        /// Assigns nearest villager to the building by dragging
        /// </summary>
        private bool AssignNearestVillagerToBuilding(string buildingPath, Vector3 buildingWorldPos)
        {
            try
            {
                List<LiteGameObject> villagers = api.GetObjectList(Cropout.VillagerClass, true);
                if (villagers.Count == 0)
                {
                    Console.WriteLine("[ERROR] No villagers found");
                    return false;
                }

                // Find nearest villager
                string nearestVillagerPath = null;
                float shortestDistance = float.MaxValue;

                foreach (LiteGameObject villager in villagers)
                {
                    Vector3 villagerPos = api.GetObjectPosition(villager.HierarchyPath);
                    float distance = Vector3Distance(villagerPos, buildingWorldPos);

                    if (distance < shortestDistance)
                    {
                        shortestDistance = distance;
                        nearestVillagerPath = villager.HierarchyPath;
                    }
                }

                Console.WriteLine($"[INFO] Nearest villager at distance {shortestDistance:F1}");

                // Get screen positions for drag
                Vector3 villagerScreenPos = api.GetObjectPosition(nearestVillagerPath, CoordinateConversion.WorldToScreenPoint);
                Vector3 buildingScreenPos = api.GetObjectPosition(buildingPath, CoordinateConversion.WorldToScreenPoint);

                Console.WriteLine($"[INFO] Dragging from ({villagerScreenPos.x:F1}, {villagerScreenPos.y:F1}) to ({buildingScreenPos.x:F1}, {buildingScreenPos.y:F1})");

                // Perform drag
                api.MouseMoveToPoint(new Vector2(villagerScreenPos.x, villagerScreenPos.y), 10);
                api.Wait(100);
                api.MouseDrag(
                    MouseButtons.LEFT,
                    new Vector2(buildingScreenPos.x, buildingScreenPos.y),
                    60,
                    new Vector2(villagerScreenPos.x, villagerScreenPos.y)
                );
                api.Wait(1000);

                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] Villager assignment failed: {ex.Message}");
                return false;
            }
        }

        #endregion

        #region Menu Management

        private void CloseBuildMenu()
        {
            api.ClickObject(MouseButtons.LEFT, Cropout.BuildButton, 100);
            Console.WriteLine("[INFO] Closing build menu");
        }

        private void ClosePlaceMenu()
        {
            api.ClickObject(MouseButtons.LEFT, Cropout.BuildCancelButton, 100);
            Console.WriteLine("[INFO] Closing place menu");
        }

        #endregion

        #region Utilities

        /// <summary>
        /// Calculates 3D distance between two points
        /// </summary>
        private float Vector3Distance(Vector3 a, Vector3 b)
        {
            float dx = a.x - b.x;
            float dy = a.y - b.y;
            float dz = a.z - b.z;
            return (float)Math.Sqrt(dx * dx + dy * dy + dz * dz);
        }

        #endregion
    }
}