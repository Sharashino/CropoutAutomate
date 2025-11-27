# Cropout Test Automation - GameDriver C# Test Suite

## Table of Contents
1. [Introduction](#introduction)
2. [Project Structure](#project-structure)
3. [Smoke Tests Overview](#smoke-tests-overview)
   - [Test 1: Game Load Validation](#test-1-game-load-validation)
   - [Test 2: Resource Management System](#test-2-resource-management-system)
   - [Test 3: Villager Job Assignment System](#test-3-villager-job-assignment-system)
4. [Building Feature Tests](#building-feature-tests)
5. [Building Feature Helper Method](#building-feature-helper-method)
   - [Overview](#overview)
   - [Architecture](#architecture)
   - [Challenges and Solutions](#challenges-and-solutions)
6. [Helper Classes](#helper-classes)
7. [Constants and Configuration](#constants-and-configuration)
8. [Running the Tests](#running-the-tests)

---

## Introduction

This is a test automation project for [Cropout](https://www.unrealengine.com/marketplace/en-US/product/cropout-sample-project), an Unreal Engine 5 sample game, using [GameDriver](https://www.gamedriver.io/) for automated testing. The project demonstrates comprehensive smoke testing and feature testing for a city-builder/strategy game, with particular focus on building placement mechanics.

The test suite is built with C# using NUnit framework and follows a clean three-layer architecture separating test logic, helper methods, and configuration constants for maximum maintainability and reusability.

---

## Project Structure

```
CropoutAutomate/
├── Tests/
│   ├── CropoutSmokeTests.cs      # Critical system validation tests
│   └── CropoutBuildingTests.cs   # Building feature parameterized tests
├── Helpers/
│   ├── CropoutTestHelpers.cs     # General game interaction helpers
│   └── BuildingTestHelpers.cs    # Building-specific automation helpers
└── Automation/
    └── Cropout.cs                # Centralized constants and HierarchyPaths
```

---

## Smoke Tests Overview

Smoke tests are designed to quickly validate that the critical game systems are functioning correctly. They serve as a "sanity check" before running more detailed feature tests. I chose these three smoke tests because they cover the fundamental pillars of the Cropout gameplay loop:

### Test 1: Game Load Validation

**Purpose:** Validates that the game loads successfully with all critical resources and UI elements present.

**Why This Test:**
This is the foundational test - if the game doesn't load properly with its essential elements, nothing else can work. It validates the initial game state that all other tests depend on.

**What It Validates:**
- Food resources (bushes) exist in the world
- Wood resources (trees) exist in the world
- Stone resources (rocks) exist in the world
- Town Center spawns correctly
- At least one villager is spawned
- UI elements display valid resource counts (Food, Wood, Stone)
- Population counter is visible and functional

```gherkin
Feature: Game Load Validation

Scenario: Game loads with all critical resources
  Given the game level is loaded
  Then food bushes should exist in the world
  And trees should exist in the world
  And rocks should exist in the world
  And the Town Center should exist
  And at least one villager should be spawned
  And the UI should display valid resource counts
  And the population counter should be visible
```

**Example Output:**
```
=== SMOKE TEST 1: Game Load Validation ===
[PASS] Found 12 food bushes
[PASS] Found 8 trees
[PASS] Found 6 rocks
[PASS] Town Center found: BPC_TownCenter_C_0
[PASS] Found 3 villagers
[PASS] UI displays food count: 50
[PASS] UI displays wood count: 50
[PASS] UI displays stone count: 50
[PASS] Population counter: 3/3
=== SMOKE TEST 1: PASSED ===
```

---

### Test 2: Resource Management System

**Purpose:** Validates that the resource economy system functions correctly, including adding and consuming resources.

**Why This Test:**
Resources are the core currency of Cropout - players gather food, wood, and stone to build structures and sustain their population. If the resource system breaks, the entire game loop collapses.

**What It Validates:**
- Resources can be added programmatically via GameMode
- UI properly updates to reflect resource changes
- Villagers can consume resources (eating reduces food by 3)
- Resource calculations are accurate

```gherkin
Feature: Resource Management System

Scenario: Resources can be added and consumed
  Given the game is loaded with initial resources
  When 50 food is added via GameMode
  Then the food count should increase by 50
  And the UI should reflect the new count

  When a villager eats
  Then the food count should decrease by 3
  And the UI should update accordingly
```

**Example Output:**
```
=== SMOKE TEST 2: Resource Management Validation ===
Initial Resources - Food: 50, Wood: 50, Stone: 50
[VALIDATION] Added 50 food. Before: 50, After: 100
[PASS] Resource addition works correctly
[VALIDATION] Villager ate. Before: 100, After: 97
[PASS] Resource consumption works correctly
[PASS] UI properly reflects current food count: 97
=== SMOKE TEST 2: PASSED ===
```

---

### Test 3: Villager Job Assignment System

**Purpose:** Validates that villagers can be assigned to different jobs and that their state changes correctly.

**Why This Test:**
Villager job assignment is how players direct their workforce to gather specific resources. This system ties together the villager AI, the tagging system, and the resource gathering mechanics.

**What It Validates:**
- Villagers can be assigned to Food gathering (gains "Food" tag)
- Villagers can be assigned to Wood gathering (gains "Wood" tag)
- Villagers can be assigned to Stone gathering (gains "Stone" tag)
- Villagers can return to Idle state (loses resource tags)
- Tag system properly reflects job state

```gherkin
Feature: Villager Job Assignment

Scenario: Villager can be assigned to different jobs
  Given a villager exists in the game
  When the villager is assigned to Food gathering
  Then the villager should have the "Food" tag

  When the villager is assigned to Wood gathering
  Then the villager should have the "Wood" tag
  And should not have the "Food" tag

  When the villager is assigned to Stone gathering
  Then the villager should have the "Stone" tag

  When the villager is set to Idle
  Then the villager should not have any resource tags
```

**Example Output:**
```
=== SMOKE TEST 3: Villager Job Assignment Validation ===
[TEST] Assigning villager to Food gathering...
[VALIDATION] Villager has Food tag: True
[PASS] Food gathering job assignment works
[TEST] Assigning villager to Wood gathering...
[VALIDATION] Villager has Wood tag: True
[PASS] Wood gathering job assignment works
[TEST] Assigning villager to Stone gathering...
[VALIDATION] Villager has Stone tag: True
[PASS] Stone gathering job assignment works
[TEST] Returning villager to Idle...
[VALIDATION] Villager still has Stone tag: False
[PASS] Idle state assignment works
=== SMOKE TEST 3: PASSED ===
```

---

## Building Feature Tests

The building tests are implemented as parameterized NUnit tests that validate placement for all 8 building types available in Cropout:

| Building Type | Category | Purpose |
|--------------|----------|---------|
| Shrub | Nature | Food source |
| Tree | Nature | Wood source |
| House | Structure | Population capacity |
| Monument | Structure | End-game objective |
| Corn Field | Crop | Food production |
| Wheat Field | Crop | Food production |
| Lettuce Field | Crop | Food production |
| Pumpkin Field | Crop | Food production |

Each test case follows the same flow:
1. Setup resources (1000 of each type)
2. Open build menu and select building
3. Find valid placement location using spiral search
4. Confirm placement
5. Assign nearest villager to construction
6. Verify building count increased

---

## Building Feature Helper Method

### Overview

The `BuildingTestHelpers` class is the heart of the building automation system. It encapsulates all the complexity of interacting with the build menu, finding valid placement positions, and assigning villagers - providing a clean single-method interface: `PlaceBuilding(BuildingType, assignVillager)`.

### Architecture

The helper is organized into logical regions:

```
BuildingTestHelpers
├── Public API
│   ├── PlaceBuilding()         # Main orchestration method
│   └── GetBuildingCount()      # Building count verification
├── Building Type Mapping
│   ├── GetBuildingClassFromType()   # Type → HPath class
│   └── GetBuildingDisplayName()     # Type → UI display name
├── Building Selection
│   └── OpenAndSelectBuilding()      # Menu navigation
├── Placement Logic
│   ├── FindValidPlacementPosition() # Spiral search algorithm
│   └── IsPlacementValid()           # Placement validation
├── Building Discovery
│   └── FindNewlyPlacedBuilding()    # Post-placement building location
├── Villager Assignment
│   └── AssignNearestVillagerToBuilding() # Drag-drop assignment
└── Menu Management
    ├── CloseBuildMenu()
    └── ClosePlaceMenu()
```

### Challenges and Solutions

#### Challenge 1: Finding UI Elements in Unreal Engine

**Problem:** Traditional hierarchy browsing doesn't reveal UI components in Unreal Engine. The build menu buttons and items weren't visible through standard GameDriver object inspection.

**Solution:** Used GameDriver's Slate Explorer tool specifically designed for Unreal's Slate UI system. This revealed the correct HierarchyPaths for UI elements like `//CUI_Button_55` for the build button and `//*[contains(@name,'CUI_BuildItem_C')]` for build menu items.

**Learning:** Unreal Engine's UI system (Slate/UMG) requires different inspection tools than the standard game object hierarchy.

---

#### Challenge 2: Scrollable Build Menu Navigation

**Problem:** The build menu contains more items than can be displayed at once. Items at index 5 or higher require scrolling to become visible and clickable. Initial implementation would fail when trying to select buildings like Pumpkin Field.

**Solution:** Implemented scroll detection based on item index:

```csharp
if (index >= 5)
{
    Console.WriteLine($"[INFO] Item at index {index}, scrolling menu...");
    api.MouseMoveToObject(buildItems[0].HierarchyPath, 10);
    api.Wait(200);
    api.Scroll(0, -100, 10);
    api.Wait(500);
}
```

The solution moves the mouse to the first build item (to ensure scroll focus), then scrolls down to reveal hidden items.

**Note:** A bug was identified where scroll position persists between building placements. If the first building placed required scrolling, subsequent selections would start from that scrolled position, causing the wrong building to be selected. This is addressed by ensuring the menu is fully closed and reopened between placements.

---

#### Challenge 3: Finding Valid Placement Positions

**Problem:** Buildings cannot be placed in overlapping locations or invalid terrain. Simply clicking near the Town Center often results in invalid placement positions. The game doesn't provide a direct API to query valid positions.

**Solution:** Implemented a deterministic spiral search algorithm that starts from the Town Center's screen position and expands outward:

```csharp
private Vector2 FindValidPlacementPosition(Vector3 centerPoint, int maxAttempts = 1500)
{
    const float startRadius = 150f;
    const float radiusIncrement = 25f;
    const float stepIncrement = 50f;

    int ring = 0;
    while (attemptCount < maxAttempts)
    {
        float ringRadius = startRadius + (ring * radiusIncrement);
        int stepsPerRing = (int)(360f / stepIncrement);

        for (int step = 0; step < stepsPerRing; step++)
        {
            float angleDegrees = step * stepIncrement;
            float angleRadians = angleDegrees * (float)Math.PI / 180f;

            Vector2 testPosition = new Vector2(
                centerPoint.x + ringRadius * (float)Math.Cos(angleRadians),
                centerPoint.y + ringRadius * (float)Math.Sin(angleRadians)
            );

            api.MouseMoveToPoint(testPosition, 100);
            api.Click(MouseButtons.LEFT, testPosition, 180);
            api.Wait(1000);
            
            if (IsPlacementValid())
                return testPosition;
        }
        ring++;
    }
}
```

The algorithm:
1. Starts at 150 pixels from center
2. Tests positions in a circular pattern (every 50 degrees)
3. If no valid position found, expands to next ring (25px larger radius)
4. Continues until valid position found or max attempts reached

---

#### Challenge 4: Validating Placement Position

**Problem:** Initial approach tried to check for overlapping objects, but this was unreliable and didn't account for all invalid placement scenarios (terrain, boundaries, etc.).

**Solution:** Discovered the game exposes a `Can Drop` property on the Player Controller that directly indicates whether the current placement position is valid:

```csharp
private bool IsPlacementValid()
{
    return api.GetObjectFieldValue<bool>(Cropout.PlayerController, "Can Drop");
}
```

**Learning:** Always look for existing game state properties before implementing complex validation logic. The game often already tracks what you need.

---

#### Challenge 5: Finding Newly Placed Buildings

**Problem:** After placement, need to find the specific building that was just placed to assign a villager to it. Initial approach using hierarchy position (last building in list) was unreliable.

**Solution:** Buildings under construction are tagged with "Build" by the game. Search for buildings with this tag:

```csharp
private LiteGameObject FindNewlyPlacedBuilding(BuildingType buildingType)
{
    string buildingClass = GetBuildingClassFromType(buildingType);
    List<LiteGameObject> buildings = api.GetObjectList(buildingClass, true);

    foreach (LiteGameObject building in buildings)
    {
        bool hasBuildTag = api.CallMethod<bool>(
            building.HierarchyPath, 
            Cropout.Methods.ActorHasTag, 
            new object[] { Cropout.Tags.Build }
        );
        
        if (hasBuildTag)
            return building;
    }
    
    // Fallback to first building if no "Build" tag found
    return buildings.Count > 0 ? buildings[0] : null;
}
```

---

#### Challenge 6: Villager Assignment via Drag-Drop

**Problem:** Villagers are assigned to construction by dragging them onto the building site. This requires:
- Finding the nearest idle villager
- Converting world positions to screen coordinates
- Performing a drag operation across the screen

**Solution:** Implemented a multi-step villager assignment:

```csharp
private bool AssignNearestVillagerToBuilding(string buildingPath, Vector3 buildingWorldPos)
{
    // 1. Find all villagers and calculate distances
    List<LiteGameObject> villagers = api.GetObjectList(Cropout.VillagerClass, true);
    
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

    // 2. Convert world positions to screen coordinates
    Vector3 villagerScreenPos = api.GetObjectPosition(
        nearestVillagerPath, 
        CoordinateConversion.WorldToScreenPoint
    );
    Vector3 buildingScreenPos = api.GetObjectPosition(
        buildingPath, 
        CoordinateConversion.WorldToScreenPoint
    );

    // 3. Perform drag operation
    api.MouseMoveToPoint(new Vector2(villagerScreenPos.x, villagerScreenPos.y), 10);
    api.Wait(100);
    api.MouseDrag(
        MouseButtons.LEFT,
        new Vector2(buildingScreenPos.x, buildingScreenPos.y),
        60,
        new Vector2(villagerScreenPos.x, villagerScreenPos.y)
    );
}
```

**Key insight:** GameDriver's `CoordinateConversion.WorldToScreenPoint` is essential for UI-based interactions that require screen coordinates rather than world positions.

---

#### Challenge 7: Parsing Resource Counts from UI

**Problem:** The game's UI displays resource counts with formatting that includes commas, spaces, and non-breaking spaces (Unicode `\u00A0`). Direct parsing would fail.

**Solution:** Strip all formatting characters before parsing:

```csharp
public int GetResourceCount(int resourceIndex)
{
    string resourceText = apiClient.CallMethod<string>(
        Cropout.GetResourceUIPath(resourceIndex),
        Cropout.Methods.GetText,
        null
    );
    resourceText = resourceText
        .Replace(",", "")
        .Replace(" ", "")
        .Replace("\u00A0", "");
    return Int32.Parse(resourceText);
}
```

---

## Helper Classes

### CropoutTestHelpers

General-purpose helpers for common game interactions:

| Method | Purpose |
|--------|---------|
| `GetFood()`, `GetWood()`, `GetStone()` | Read resource counts from UI |
| `SetFood()`, `SetWood()`, `SetStone()` | Set resources to specific values |
| `ChangeVillagerJob()` | Change a villager's assigned job |
| `VillagerHasTag()` | Check if villager has a specific tag |
| `MakeVillagerEat()` | Trigger villager eating action |
| `GetPopulation()` | Read population counter from UI |

### BuildingTestHelpers

Building-specific automation (detailed in section above):

| Method | Purpose |
|--------|---------|
| `PlaceBuilding()` | Complete building placement automation |
| `GetBuildingCount()` | Count buildings of specific type |
| `GetBuildingClassFromType()` | Map enum to HierarchyPath class |
| `GetBuildingDisplayName()` | Map enum to UI display name |

---

## Constants and Configuration

The `Cropout.cs` file centralizes all game-specific constants:

```csharp
public static class Cropout
{
    // Game Objects
    public const string GameMode = "//*[contains(@name,'BP_GM_C')]";
    public const string TownCenter = "//BPC_TownCenter_C_0";
    public const string VillagerClass = "//*[@class='BP_Villager_C']";
    
    // UI Elements
    public const string BuildButton = "//CUI_Button_55";
    public const string BuildMenuItems = "//*[contains(@name,'CUI_BuildItem_C')]";
    
    // Nested classes for organization
    public static class ResourceTypes { ... }
    public static class JobTypes { ... }
    public static class Methods { ... }
    public static class Tags { ... }
    public static class BuildingNames { ... }
}
```

**Benefits:**
- Single source of truth for all HierarchyPaths
- Easy to update if game structure changes
- IntelliSense support in IDE
- Clear organization by category

---

## Running the Tests

### Prerequisites
- Unreal Engine 5.3.2 with Cropout project
- GameDriver plugin installed and configured
- .NET 6.0+ SDK
- NUnit test runner

### Execution
```bash
# Run all tests
dotnet test

# Run smoke tests only
dotnet test --filter "FullyQualifiedName~CropoutSmokeTests"

# Run building tests only
dotnet test --filter "FullyQualifiedName~CropoutBuildingTests"

# Run specific building type test
dotnet test --filter "Name~House"
```

### Test Order
Tests are ordered using NUnit's `[Order]` attribute:
1. Smoke Tests (Order 1) - Run first to validate game state
2. Building Tests (Order 2) - Run after smoke tests pass

---

## Acknowledgments

- [GameDriver](https://www.gamedriver.io/) for Unreal Engine test automation
- [Epic Games](https://www.unrealengine.com/) for the Cropout sample project
- [NUnit](https://nunit.org/) for the testing framework