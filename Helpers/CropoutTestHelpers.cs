using CropoutAutomate.Automation;
using gdio.unreal_api;

namespace CropoutAutomate.Helpers
{
    /// <summary>
    /// Helper methods for Cropout testing
    /// </summary>
    public class CropoutTestHelpers(ApiClient apiClient)
    {
        #region Resource Helpers

        /// <summary>
        /// Gets resource count from UI by index (0=Food, 1=Wood, 2=Stone)
        /// </summary>
        public int GetResourceCount(int resourceIndex)
        {
            string resourceText = apiClient.CallMethod<string>(
                Cropout.GetResourceUIPath(resourceIndex),
                Cropout.Methods.GetText,
                null
            );
            resourceText = resourceText.Replace(",", "").Replace(" ", "").Replace("\u00A0", "");
            return Int32.Parse(resourceText);
        }

        /// <summary>
        /// Gets food count from UI
        /// </summary>
        public int GetFood()
        {
            return GetResourceCount(0);
        }

        /// <summary>
        /// Gets wood count from UI
        /// </summary>
        public int GetWood()
        {
            return GetResourceCount(1);
        }

        /// <summary>
        /// Gets stone count from UI
        /// </summary>
        public int GetStone()
        {
            return GetResourceCount(2);
        }

        /// <summary>
        /// Sets resource count to specific value
        /// </summary>
        /// <param name="resourceType">Resource type ID (use Cropout.ResourceTypes constants)</param>
        /// <param name="targetAmount">Target amount to set</param>
        public void SetResourceCount(int resourceType, int targetAmount)
        {
            // Get current amount (resourceType uses 1-based index, UI uses 0-based)
            int currentAmount = GetResourceCount(resourceType - 1);
            int difference = targetAmount - currentAmount;

            if (difference != 0)
            {
                apiClient.CallMethod(Cropout.GameMode, Cropout.Methods.AddResource,
                    new object[] { resourceType, difference });
            }
        }

        /// <summary>
        /// Sets food to specific value
        /// </summary>
        public void SetFood(int targetAmount)
        {
            SetResourceCount(Cropout.ResourceTypes.Food, targetAmount);
        }

        /// <summary>
        /// Sets wood to specific value
        /// </summary>
        public void SetWood(int targetAmount)
        {
            SetResourceCount(Cropout.ResourceTypes.Wood, targetAmount);
        }

        /// <summary>
        /// Sets stone to specific value
        /// </summary>
        public void SetStone(int targetAmount)
        {
            SetResourceCount(Cropout.ResourceTypes.Stone, targetAmount);
        }

        #endregion

        #region Villager Helpers

        /// <summary>
        /// Changes a villager's job
        /// </summary>
        public void ChangeVillagerJob(string villagerPath, string jobType)
        {
            apiClient.CallMethod(villagerPath, Cropout.Methods.ChangeJob, new object[] { jobType });
        }

        /// <summary>
        /// Checks if villager has a specific tag
        /// </summary>
        public bool VillagerHasTag(string villagerPath, string tag)
        {
            return apiClient.CallMethod<bool>(villagerPath, Cropout.Methods.ActorHasTag, new object[] { tag });
        }

        /// <summary>
        /// Makes a villager eat
        /// </summary>
        public void MakeVillagerEat(string villagerPath)
        {
            apiClient.CallMethod(villagerPath, Cropout.Methods.Eat, new object[] { });
        }

        /// <summary>
        /// Gets population count from UI
        /// </summary>
        public string GetPopulation()
        {
            return apiClient.GetObjectFieldValue<string>(Cropout.VillagerCounterTextField);
        }

        #endregion
    }
}