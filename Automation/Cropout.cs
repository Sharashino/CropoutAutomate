namespace CropoutAutomate.Automation
{
    /// <summary>
    /// Contains all HierarchyPaths and constants used for Cropout testing
    /// </summary>
    public static class Cropout
    {
        #region Game Configuration
        
        public const string GameLevel = "Village";
        
        #endregion

        #region Core Game Objects
        
        public const string GameMode = "//*[contains(@name,'BP_GM_C')]";
        public const string PlayerController = "/*[contains(@name,'BP_Player_C')]";
        public const string TownCenter = "//BPC_TownCenter_C_0";
        
        #endregion

        #region Villagers
        
        public const string VillagerClass = "//*[@class='BP_Villager_C']";
        public const string VillagerFirst = "//*[contains(@name,'BP_Villager_C')][0]";

        #endregion

        #region World Objects - Resources
        
        public const string ShrubClass = "//*[@class='BP_Shrub_C']";
        public const string TreeClass = "//*[@class='BP_Tree_C']";
        public const string StoneClass = "//*[@class='BP_Stone_C']";
        
        #endregion

        #region UI - Resource Display
        
        public const string ResourceUIByIndex = "//*[contains(@name,'UIE_Resource_C')][{0}]//Txt_ResourceValue";
        public const string VillagerCounterTextField = "//VillagerCounter/@Text";
        
        #endregion

        #region UI - Build Menu
        
        // Menu Toggle
        public const string BuildButton = "//CUI_Button_55";
        
        // Menu Items
        public const string BuildMenuItems = "//*[contains(@name,'CUI_BuildItem_C')]";
        public const string BuildItemTitle = "//Txt_Title";

        // Placement Confirmation
        public const string BuildConfirmButton = "//BTN_Pos";
        public const string BuildCancelButton = "//BTN_Neg";
        
        #endregion

        #region World Objects - Buildings
        
        // Structures
        public const string HouseClass = "//*[@class='BPC_House_C']";
        public const string MonumentClass = "//*[@class='BPC_EndGame_C']";

        // Crops
        public const string CornClass = "//*[@class='BP_Crop_Corn_C']";
        public const string LettuceClass = "//*[@class='BP_Crop_Lettuce_C']";
        public const string PumpkinClass = "//*[@class='BP_Crop_Pumpkin_C']";
        public const string WheatClass = "//*[@class='BP_Crop_Wheat_C']";

        #endregion

        #region Constants - Resource Types
        
        /// <summary>
        /// Resource type IDs for GameMode.AddResource method
        /// </summary>
        public static class ResourceTypes
        {
            public const int None = 0;
            public const int Food = 1;
            public const int Wood = 2;
            public const int Stone = 3;
        }
        
        #endregion

        #region Constants - Job Types
        
        /// <summary>
        /// Job type strings for Villager.ChangeJob method
        /// </summary>
        public static class JobTypes
        {
            public const string Idle = "Idle";
            public const string Food = "Food";
            public const string Wood = "Wood";
            public const string Stone = "Stone";
        }
        
        #endregion

        #region Constants - Method Names
        
        /// <summary>
        /// Method names callable on game objects
        /// </summary>
        public static class Methods
        {
            // Actor (shared)
            public const string ActorHasTag = "ActorHasTag";

            // Villager
            public const string Eat = "Eat";
            public const string ChangeJob = "Change Job";

            // GameMode
            public const string AddResource = "Add Resource";

            // UI
            public const string GetText = "GetText";
            public const string IsInteractionEnabled = "IsInteractionEnabled";
        }
        
        #endregion

        #region Constants - Tags
        
        /// <summary>
        /// Tags used for identifying object states
        /// </summary>
        public static class Tags
        {
            public const string Build = "Build";
            public const string Food = "Food";
            public const string Wood = "Wood";
            public const string Stone = "Stone";
        }
        
        #endregion

        #region Constants - Building Names
        
        /// <summary>
        /// Display names for buildings in the build menu
        /// </summary>
        public static class BuildingNames
        {
            // Structures
            public const string House = "House";
            public const string Monument = "Monument";
            
            // Nature
            public const string Tree = "Tree";
            public const string Shrub = "Shrub";

            // Crops
            public const string CornField = "Corn Field";
            public const string WheatField = "Wheat Field";
            public const string LettuceField = "Lettuce Field";
            public const string PumpkinField = "Pumpkin Field";
        }
        
        #endregion

        #region Helper Methods
        
        /// <summary>
        /// Gets the resource UI path by index (0=Food, 1=Wood, 2=Stone)
        /// </summary>
        public static string GetResourceUIPath(int index)
        {
            return string.Format(ResourceUIByIndex, index);
        }
        
        #endregion
    }
}