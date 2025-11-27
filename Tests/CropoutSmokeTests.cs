using CropoutAutomate.Automation;
using CropoutAutomate.Helpers;
using gdio.common.objects;
using gdio.unreal_api;

namespace CropoutAutomate.Tests
{
    /// <summary>
    /// Smoke tests for Cropout game - validates critical game systems
    /// </summary>
    [TestFixture, Order(1)]
    public class CropoutSmokeTests
    {
        private ApiClient api;
        private CropoutTestHelpers helpers;

        [SetUp]
        public void Setup()
        {
            api = new ApiClient();
            api.Connect("localhost");
            api.StartEditorPlay();
            api.LoadLevel(Cropout.GameLevel);
            api.Wait(2000);

            helpers = new CropoutTestHelpers(api);
        }

        [TearDown]
        public void TearDown()
        {
            api.Disconnect();
        }

        /// <summary>
        /// SMOKE TEST 1: Verify game loads successfully with all critical resources present
        /// Validates: Initial game state, resource counts, villager spawning
        /// </summary>
        [Test, Order(1)]
        public void SmokeTest1_GameLoadsWithCriticalResources()
        {
            Console.WriteLine("=== SMOKE TEST 1: Game Load Validation ===");

            try
            {
                // Validate Food Resources exist
                List<LiteGameObject> bushes = api.GetObjectList(Cropout.ShrubClass, true);
                Console.WriteLine($"[PASS] Found {bushes.Count} food bushes");
                Assert.Greater(bushes.Count, 0, "Game should spawn with at least one food bush");

                // Validate Wood Resources exist
                List<LiteGameObject> trees = api.GetObjectList(Cropout.TreeClass, true);
                Console.WriteLine($"[PASS] Found {trees.Count} trees");
                Assert.Greater(trees.Count, 0, "Game should spawn with at least one tree");

                // Validate Stone Resources exist
                List<LiteGameObject> rocks = api.GetObjectList(Cropout.StoneClass, true);
                Console.WriteLine($"[PASS] Found {rocks.Count} rocks");
                Assert.Greater(rocks.Count, 0, "Game should spawn with at least one rock");

                // Validate Town Center exists
                LiteGameObject townCenter = api.GetGameObject(Cropout.TownCenter);
                Console.WriteLine($"[PASS] Town Center found: {townCenter.Name}");
                Assert.IsNotNull(townCenter, "Town Center must exist");

                // Validate at least one Villager spawned
                List<LiteGameObject> villagers = api.GetObjectList(Cropout.VillagerClass, true);
                Console.WriteLine($"[PASS] Found {villagers.Count} villagers");
                Assert.Greater(villagers.Count, 0, "Game should spawn with at least one villager");

                // Validate UI elements are present (using helper methods)
                int foodCount = helpers.GetFood();
                Console.WriteLine($"[PASS] UI displays food count: {foodCount}");
                Assert.GreaterOrEqual(foodCount, 0, "Food UI element should be visible with valid count");

                int woodCount = helpers.GetWood();
                Console.WriteLine($"[PASS] UI displays wood count: {woodCount}");
                Assert.GreaterOrEqual(woodCount, 0, "Wood UI element should be visible with valid count");

                int stoneCount = helpers.GetStone();
                Console.WriteLine($"[PASS] UI displays stone count: {stoneCount}");
                Assert.GreaterOrEqual(stoneCount, 0, "Stone UI element should be visible with valid count");

                // Validate population counter
                string population = helpers.GetPopulation();
                Console.WriteLine($"[PASS] Population counter: {population}");
                Assert.IsNotNull(population, "Population counter should be visible");
                Assert.IsNotEmpty(population, "Population counter should have a value");

                Console.WriteLine("=== SMOKE TEST 1: PASSED ===\n");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[FAIL] Smoke Test 1 Failed: {ex.Message}");
                Console.WriteLine($"[STACK] {ex.StackTrace}");
                Console.WriteLine("=== SMOKE TEST 1: FAILED ===\n");
                throw;
            }
        }

        /// <summary>
        /// SMOKE TEST 2: Verify resource management system functions correctly
        /// Validates: Resource collection, consumption, and UI updates
        /// </summary>
        [Test, Order(2)]
        public void SmokeTest2_ResourceManagementSystem()
        {
            Console.WriteLine("=== SMOKE TEST 2: Resource Management Validation ===");

            try
            {
                // Get initial resource values using helper methods
                int initialFood = helpers.GetFood();
                int initialWood = helpers.GetWood();
                int initialStone = helpers.GetStone();

                Console.WriteLine($"Initial Resources - Food: {initialFood}, Wood: {initialWood}, Stone: {initialStone}");

                // Test adding resources using Cropout constants
                int foodToAdd = 50;
                api.CallMethod(
                    Cropout.GameMode,
                    Cropout.Methods.AddResource,
                    [Cropout.ResourceTypes.Food, foodToAdd]
                );
                api.Wait(500);

                int foodAfterAdd = helpers.GetFood();
                Console.WriteLine($"[VALIDATION] Added {foodToAdd} food. Before: {initialFood}, After: {foodAfterAdd}");
                Assert.AreEqual(initialFood + foodToAdd, foodAfterAdd, "Food should increase by added amount");
                Console.WriteLine("[PASS] Resource addition works correctly");

                // Test consuming resources (villager eating)
                int foodBeforeEat = helpers.GetFood();
                helpers.MakeVillagerEat(Cropout.VillagerFirst);
                api.Wait(500);

                int foodAfterEat = helpers.GetFood();
                Console.WriteLine($"[VALIDATION] Villager ate. Before: {foodBeforeEat}, After: {foodAfterEat}");
                Assert.AreEqual(foodBeforeEat - 3, foodAfterEat, "Food should decrease by 3 after villager eats");
                Console.WriteLine("[PASS] Resource consumption works correctly");

                // Validate UI updates properly
                int currentFood = helpers.GetFood();
                Console.WriteLine($"[PASS] UI properly reflects current food count: {currentFood}");
                Console.WriteLine("=== SMOKE TEST 2: PASSED ===\n");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[FAIL] Smoke Test 2 Failed: {ex.Message}");
                Console.WriteLine($"[STACK] {ex.StackTrace}");
                Console.WriteLine("=== SMOKE TEST 2: FAILED ===\n");
                throw;
            }
        }

        /// <summary>
        /// SMOKE TEST 3: Verify villager job assignment system
        /// Validates: Job changes, tag assignment
        /// </summary>
        [Test, Order(3)]
        public void SmokeTest3_VillagerJobAssignmentSystem()
        {
            Console.WriteLine("=== SMOKE TEST 3: Villager Job Assignment Validation ===");

            try
            {
                // Test Food job assignment
                Console.WriteLine("[TEST] Assigning villager to Food gathering...");
                helpers.ChangeVillagerJob(Cropout.VillagerFirst, Cropout.JobTypes.Food);
                api.Wait(500);

                bool hasFoodTag = helpers.VillagerHasTag(Cropout.VillagerFirst, Cropout.Tags.Food);
                Console.WriteLine($"[VALIDATION] Villager has Food tag: {hasFoodTag}");
                Assert.IsTrue(hasFoodTag, "Villager should have Food tag after job change");
                Console.WriteLine("[PASS] Food gathering job assignment works");

                // Test Wood job assignment
                Console.WriteLine("[TEST] Assigning villager to Wood gathering...");
                helpers.ChangeVillagerJob(Cropout.VillagerFirst, Cropout.JobTypes.Wood);
                api.Wait(500);

                bool hasWoodTag = helpers.VillagerHasTag(Cropout.VillagerFirst, Cropout.Tags.Wood);
                Console.WriteLine($"[VALIDATION] Villager has Wood tag: {hasWoodTag}");
                Assert.IsTrue(hasWoodTag, "Villager should have Wood tag after job change");
                Console.WriteLine("[PASS] Wood gathering job assignment works");

                // Test Stone job assignment
                Console.WriteLine("[TEST] Assigning villager to Stone gathering...");
                helpers.ChangeVillagerJob(Cropout.VillagerFirst, Cropout.JobTypes.Stone);
                api.Wait(500);

                bool hasStoneTag = helpers.VillagerHasTag(Cropout.VillagerFirst, Cropout.Tags.Stone);
                Console.WriteLine($"[VALIDATION] Villager has Stone tag: {hasStoneTag}");
                Assert.IsTrue(hasStoneTag, "Villager should have Stone tag after job change");
                Console.WriteLine("[PASS] Stone gathering job assignment works");

                // Test returning to Idle
                Console.WriteLine("[TEST] Returning villager to Idle...");
                helpers.ChangeVillagerJob(Cropout.VillagerFirst, Cropout.JobTypes.Idle);
                api.Wait(500);

                // Verify villager no longer has resource tags
                bool stillHasStoneTag = helpers.VillagerHasTag(Cropout.VillagerFirst, Cropout.Tags.Stone);
                Console.WriteLine($"[VALIDATION] Villager still has Stone tag: {stillHasStoneTag}");
                Assert.IsFalse(stillHasStoneTag, "Villager should not have Stone tag when Idle");
                Console.WriteLine("[PASS] Idle state assignment works");

                Console.WriteLine("=== SMOKE TEST 3: PASSED ===\n");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[FAIL] Smoke Test 3 Failed: {ex.Message}");
                Console.WriteLine($"[STACK] {ex.StackTrace}");
                Console.WriteLine("=== SMOKE TEST 3: FAILED ===\n");
                throw;
            }
        }
    }
}