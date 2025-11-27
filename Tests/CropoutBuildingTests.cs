using Vector2 = gdio.common.objects.Vector2;
using CropoutAutomate.Automation;
using CropoutAutomate.Helpers;
using gdio.unreal_api;

namespace CropoutAutomate.Tests
{
    /// <summary>
    /// Tests for building feature in Cropout
    /// </summary>
    [TestFixture, Order(2)]
    public class CropoutBuildingTests
    {
        private ApiClient api;
        private CropoutTestHelpers cropoutHelpers;
        private BuildingTestHelpers buildingHelper;

        [SetUp]
        public void Setup()
        {
            api = new ApiClient();
            api.Connect("localhost");
            api.StartEditorPlay();
            api.LoadLevel(Cropout.GameLevel);
            api.Wait(2000);
            api.CreateInputDevice("GDIO", "IMC_BaseInput,IMC_BuildMode,IMC_DragMove,IMC_Villager_Mode");
            api.CallMethod("/*[contains(@name, 'BP_PC_C')]", "InpAxisEvt_MouseMove_K2Node_InputAxisEvent_0", [150f]); //Set input device to mouse

            cropoutHelpers = new CropoutTestHelpers(api);
            buildingHelper = new BuildingTestHelpers(api);
        }

        [TearDown]
        public void TearDown()
        {
            api.Disconnect();
        }

        /// <summary>
        /// Parameterized test to validate building placement for any building type
        /// </summary>
        /// <param name="buildingType">Type of building to construct</param>
        [TestCase(BuildingType.Shrub)]
        [TestCase(BuildingType.Tree)]
        [TestCase(BuildingType.House)]
        [TestCase(BuildingType.CornField)]
        [TestCase(BuildingType.WheatField)]
        [TestCase(BuildingType.LettuceField)]
        [TestCase(BuildingType.PumpkinField)]
        [TestCase(BuildingType.Monument)]
        public void Test_BuildSpecificBuildingType(BuildingType buildingType)
        {
            Console.WriteLine($"=== TEST: Build {buildingType} ===");

            try
            {
                // A bit hacky to zoom out map
                api.MouseMoveToPoint(new Vector2(500,500), 10);
                api.Scroll(0, -40, 180);

                // Setup resources
                cropoutHelpers.SetFood(1000);
                cropoutHelpers.SetWood(1000);
                cropoutHelpers.SetStone(1000);

                // Get initial count and building data
                var buildingClass = buildingHelper.GetBuildingClassFromType(buildingType);
                var buildingName = buildingHelper.GetBuildingDisplayName(buildingType);
                int initialCount = buildingHelper.GetBuildingCount(buildingClass);

                Console.WriteLine($"[INFO] Initial {buildingName} count: {initialCount}");

                // Place building and assign villager
                Console.WriteLine($"[TEST] Attempting to place {buildingName}...");
                bool success = buildingHelper.PlaceBuilding(buildingType, assignVillager: true);

                if (!success)
                    Assert.Fail($"Failed to build {buildingName} - PlaceBuilding returned false");

                // Wait and verify building was placed
                api.Wait(2500);
                int newCount = buildingHelper.GetBuildingCount(buildingClass);
                Console.WriteLine($"[INFO] {buildingName} count after build: {newCount} (was {initialCount})");

                // Validate building count increased
                Assert.Greater(newCount, initialCount, $"{buildingName} count should increase after building");

                Console.WriteLine($"[SUCCESS] {buildingName} built successfully! Count increased from {initialCount} to {newCount}");
                Console.WriteLine($"[PASS] {buildingName} built at valid location with villager assigned");
                Console.WriteLine("=== TEST PASSED ===\n");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[FAIL] Test Failed: {ex.Message}");
                Console.WriteLine($"[STACK] {ex.StackTrace}");
                Console.WriteLine("=== TEST FAILED ===\n");
                throw;
            }
        }
    }
}