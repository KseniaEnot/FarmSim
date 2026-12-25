using System;
using System.Collections;
using System.Reflection;
using System.Linq.Expressions;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.Tilemaps;
using Object = UnityEngine.Object;

public class FarmModelTests
{
    private readonly List<Object> _created = new List<Object>();

    private Type GameType(string name)
    {
        var assembly = System.Reflection.Assembly.Load("FarmSim.Game");
        return Array.Find(assembly.GetTypes(), type => type.Name == name)
            ?? throw new TypeLoadException(name);
    }

    private object Model(string name) => Activator.CreateInstance(GameType(name));

    private ScriptableObject Asset(string name)
    {
        var asset = ScriptableObject.CreateInstance(GameType(name));
        _created.Add(asset);
        if (GameType("ItemDefinition").IsInstanceOfType(asset))
            SetField(asset, "_maxInStack", 1);
        return asset;
    }

    private void SetField(object target, string name, object value)
    {
        Type type = target.GetType();
        while (type != null)
        {
            var field = type.GetField(name, BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.DeclaredOnly);
            if (field != null) { field.SetValue(target, value); return; }
            type = type.BaseType;
        }
        throw new MissingFieldException(name);
    }

    private object Get(object target, string name) =>
        target.GetType().GetProperty(name).GetValue(target);

    private object Call(object target, string name, params object[] args) =>
        target.GetType().GetMethod(name).Invoke(target, args);

    private ScriptableObject Seed(int stages)
    {
        var seed = Asset("SeedDefinition");
        var tiles = new List<TileBase>();
        for (int i = 0; i < stages; i++)
        {
            var tile = ScriptableObject.CreateInstance<Tile>();
            _created.Add(tile);
            tiles.Add(tile);
        }
        SetField(seed, "_growthProcess", tiles);
        return seed;
    }

    [TearDown]
    public void Cleanup()
    {
        foreach (var obj in _created)
            if (obj != null) Object.DestroyImmediate(obj);
        _created.Clear();
    }

    [Test]
    public void Grow_WithoutSeed_LeavesEmptyCell()
    {
        var cell = Model("FarmCell");
        Call(cell, "Grow");
        Assert.AreEqual(-1, Get(cell, "SeedState"));
        Assert.IsNull(Get(cell, "Seed"));
    }

    [Test]
    public void Grow_StopsAtLastStage()
    {
        var cell = Model("FarmCell");
        Assert.AreEqual(true, Call(cell, "TryPlow"));
        Assert.AreEqual(true, Call(cell, "TryPlant", Seed(3)));
        for (int i = 0; i < 10; i++) Call(cell, "Grow");
        Assert.AreEqual(2, Get(cell, "SeedState"));
    }

    [Test]
    public void Grow_SingleStage_RemainsAtZero()
    {
        var cell = Model("FarmCell");
        Assert.AreEqual(true, Call(cell, "TryPlow"));
        Assert.AreEqual(true, Call(cell, "TryPlant", Seed(1)));
        Call(cell, "Grow");
        Assert.AreEqual(0, Get(cell, "SeedState"));
    }

    [Test]
    public void Seed_RequiresPlowedEmptyCell()
    {
        var cell = Model("FarmCell");
        var seed = Seed(2);
        Assert.AreEqual(false, Call(seed, "Interact", cell));
        Assert.AreEqual(true, Call(cell, "TryPlow"));
        Assert.AreEqual(true, Call(seed, "Interact", cell));
        Assert.AreEqual(false, Call(seed, "Interact", cell));
        Assert.AreEqual(0, Get(cell, "SeedState"));
    }

    [Test]
    public void EmptySeed_IsRejected()
    {
        var cell = Model("FarmCell");
        Assert.AreEqual(true, Call(cell, "TryPlow"));
        Assert.AreEqual(false, Call(Seed(0), "Interact", cell));
        Assert.IsNull(Get(cell, "Seed"));
    }

    [Test]
    public void Water_OnlySucceedsOnce()
    {
        var cell = Model("FarmCell");
        var can = Asset("WateringCanDefinition");
        Assert.AreEqual(true, Call(can, "Interact", cell));
        Assert.AreEqual(false, Call(can, "Interact", cell));
        Assert.AreEqual(true, Get(cell, "IsWatered"));
    }

    [Test]
    public void Inventory_StacksThenRejectsWhenFull()
    {
        var definition = Asset("ItemDefinition");
        SetField(definition, "_maxInStack", 2);
        var item = definition;
        var inventory = Activator.CreateInstance(GameType("InventorySystem"), 1);
        Assert.AreEqual(true, Call(inventory, "AddItem", item));
        Assert.AreEqual(true, Call(inventory, "AddItem", item));
        Assert.AreEqual(false, Call(inventory, "AddItem", item));
        var slots = (IList)Get(inventory, "InventoryItemsReadOnly");
        Assert.AreEqual(2, Get(slots[0], "NumberInStack"));
    }

    [Test]
    public void LastItem_RemovesSlotContents()
    {
        var definition = Asset("ItemDefinition");
        var slot = Model("InventoryItem");
        Call(slot, "AddItem", definition);
        Call(slot, "ReduceCount");
        Assert.AreEqual(0, Get(slot, "NumberInStack"));
        Assert.IsNull(Get(slot, "Item"));
    }

    [Test]
    public void Strength_DoesNotDropBelowZero()
    {
        var definition = Asset("ItemDefinition");
        SetField(definition, "_maxStrength", 1);
        var slot = Model("InventoryItem");
        Call(slot, "AddItem", definition);
        Call(slot, "ReduceStrength");
        Call(slot, "ReduceStrength");
        Assert.AreEqual(0, Get(slot, "Strength"));
    }

    [Test]
    public void EmptySlot_ReduceCount_RemainsEmpty()
    {
        var slot = Model("InventoryItem");
        Call(slot, "ReduceCount");
        Assert.AreEqual(0, Get(slot, "NumberInStack"));
        Assert.IsNull(Get(slot, "Item"));
    }

    [Test]
    public void LastItem_ReduceCountTwice_RemainsEmpty()
    {
        var slot = Model("InventoryItem");
        Call(slot, "AddItem", Asset("ItemDefinition"));
        Call(slot, "ReduceCount");
        Call(slot, "ReduceCount");
        Assert.AreEqual(0, Get(slot, "NumberInStack"));
        Assert.IsNull(Get(slot, "Item"));
    }

    [Test]
    public void Inventory_ZeroCapacity_RejectsItem()
    {
        var inventory = Activator.CreateInstance(GameType("InventorySystem"), 0);
        Assert.AreEqual(false, Call(inventory, "AddItem", Asset("ItemDefinition")));
        Assert.AreEqual(0, ((IList)Get(inventory, "InventoryItemsReadOnly")).Count);
    }

    [Test]
    public void Inventory_DifferentItems_UseSeparateSlots()
    {
        var first = Asset("ItemDefinition");
        var second = Asset("ItemDefinition");
        SetField(first, "_maxInStack", 3);
        SetField(second, "_maxInStack", 3);
        var inventory = Activator.CreateInstance(GameType("InventorySystem"), 2);
        Assert.AreEqual(true, Call(inventory, "AddItem", first));
        Assert.AreEqual(true, Call(inventory, "AddItem", second));
        Assert.AreEqual(false, Call(inventory, "AddItem", Asset("ItemDefinition")));
        var slots = (IList)Get(inventory, "InventoryItemsReadOnly");
        Assert.AreEqual(first, Get(slots[0], "Item"));
        Assert.AreEqual(second, Get(slots[1], "Item"));
    }

    [Test]
    public void BreakSeed_ClearsGrowthState_AndAllowsReplanting()
    {
        var cell = Model("FarmCell");
        Assert.AreEqual(true, Call(cell, "TryPlow"));
        var seed = Seed(3);
        Assert.AreEqual(true, Call(cell, "TryPlant", seed));
        Call(cell, "Grow");
        Call(cell, "BreakSeed");
        Assert.IsNull(Get(cell, "Seed"));
        Assert.AreEqual(-1, Get(cell, "SeedState"));
        Assert.AreEqual(true, Call(cell, "TryPlant", seed));
        Assert.AreEqual(0, Get(cell, "SeedState"));
    }

    [Test]
    public void InvalidSeed_DoesNotReplaceExistingPlant()
    {
        var cell = Model("FarmCell");
        Assert.AreEqual(true, Call(cell, "TryPlow"));
        var seed = Seed(2);
        Assert.AreEqual(true, Call(cell, "TryPlant", seed));
        Assert.AreEqual(false, Call(cell, "TryPlant", Seed(0)));
        Assert.AreEqual(seed, Get(cell, "Seed"));
        Assert.AreEqual(0, Get(cell, "SeedState"));
    }

    [Test]
    public void Inventory_SelectionRejectsOutOfRangeIndices()
    {
        var go = new GameObject("Test inventory");
        go.SetActive(false);
        _created.Add(go);
        var inventory = go.AddComponent(GameType("InventoryController"));
        SetField(inventory, "_countInventoryCells", 2);
        Call(inventory, "SetActiveSlot", 1);
        Call(inventory, "SetActiveSlot", -1);
        Call(inventory, "SetActiveSlot", 2);
        Assert.AreEqual(1, Get(inventory, "ActiveSlotIndex"));
    }

    [Test]
    public void Inventory_SeedConsumedOnlyAfterSuccessfulPlanting()
    {
        var seed = Seed(2);
        SetField(seed, "_maxInStack", 2);
        var system = Activator.CreateInstance(GameType("InventorySystem"), 1);
        Assert.AreEqual(true, Call(system, "AddItem", seed));
        var go = new GameObject("Test inventory");
        go.SetActive(false);
        _created.Add(go);
        var inventory = go.AddComponent(GameType("InventoryController"));
        SetField(inventory, "_inventorySystem", system);
        var cell = Model("FarmCell");
        var slot = ((IList)Get(system, "InventoryItemsReadOnly"))[0];
        Call(inventory, "Interact", cell);
        Assert.AreEqual(1, Get(slot, "NumberInStack"));
        Assert.AreEqual(true, Call(cell, "TryPlow"));
        Call(inventory, "Interact", cell);
        Assert.AreEqual(0, Get(slot, "NumberInStack"));
        Assert.IsNull(Get(slot, "Item"));
        Assert.AreEqual(seed, Get(cell, "Seed"));
    }

    [Test]
    public void Inventory_ToolLosesStrengthOnlyOnSuccessfulInteraction()
    {
        var tool = Asset("WateringCanDefinition");
        SetField(tool, "_maxStrength", 2);
        var system = Activator.CreateInstance(GameType("InventorySystem"), 1);
        Assert.AreEqual(true, Call(system, "AddItem", tool));
        var go = new GameObject("Test inventory");
        go.SetActive(false);
        _created.Add(go);
        var inventory = go.AddComponent(GameType("InventoryController"));
        SetField(inventory, "_inventorySystem", system);
        var cell = Model("FarmCell");
        var slot = ((IList)Get(system, "InventoryItemsReadOnly"))[0];
        Call(inventory, "Interact", cell);
        Call(inventory, "Interact", cell);
        Assert.AreEqual(1, Get(slot, "Strength"));
        Assert.AreEqual(true, Get(cell, "IsWatered"));
    }

    [Test]
    public void Inventory_ToolsKeepIndependentStrengthEvenWhenStackLimitIsHigher()
    {
        var tool = Asset("WateringCanDefinition");
        SetField(tool, "_maxInStack", 5);
        SetField(tool, "_maxStrength", 10);
        var inventory = Activator.CreateInstance(GameType("InventorySystem"), 2);
        Assert.AreEqual(true, Call(inventory, "AddItem", tool));
        Assert.AreEqual(true, Call(inventory, "AddItem", tool));
        Assert.AreEqual(false, Call(inventory, "AddItem", tool));
        var slots = (IList)Get(inventory, "InventoryItemsReadOnly");
        Call(slots[0], "ReduceStrength");
        Assert.AreEqual(9, Get(slots[0], "Strength"));
        Assert.AreEqual(10, Get(slots[1], "Strength"));
        Assert.AreEqual(1, Get(slots[0], "NumberInStack"));
        Assert.AreEqual(1, Get(slots[1], "NumberInStack"));
    }

    [Test]
    public void Inventory_InvalidDefinitions_DoNotOccupySlots()
    {
        var inventory = Activator.CreateInstance(GameType("InventorySystem"), 1);
        var invalid = Asset("ItemDefinition");
        SetField(invalid, "_maxInStack", 0);
        Assert.AreEqual(false, Call(inventory, "AddItem", (object)null));
        Assert.AreEqual(false, Call(inventory, "AddItem", invalid));
        var slots = (IList)Get(inventory, "InventoryItemsReadOnly");
        Assert.IsNull(Get(slots[0], "Item"));
        Assert.AreEqual(0, Get(slots[0], "NumberInStack"));
    }

    [Test]
    public void Inventory_MoveAndSwap_PreserveToolStrength()
    {
        var tool = Asset("WateringCanDefinition");
        SetField(tool, "_maxStrength", 10);
        var other = Asset("ItemDefinition");
        var inventory = Activator.CreateInstance(GameType("InventorySystem"), 3);
        Call(inventory, "AddItem", tool);
        Call(inventory, "AddItem", other);
        var slots = (IList)Get(inventory, "InventoryItemsReadOnly");
        Call(slots[0], "ReduceStrength");
        Assert.AreEqual(true, Call(inventory, "MoveOrMerge", 0, 2));
        Assert.AreEqual(true, Call(inventory, "MoveOrMerge", 2, 1));
        Assert.AreEqual(tool, Get(slots[1], "Item"));
        Assert.AreEqual(9, Get(slots[1], "Strength"));
        Assert.AreEqual(other, Get(slots[2], "Item"));
        Assert.IsNull(Get(slots[0], "Item"));
    }

    [Test]
    public void Inventory_MergeRespectsCapacity_AndRejectsInvalidMoves()
    {
        var item = Asset("ItemDefinition");
        SetField(item, "_maxInStack", 5);
        var inventory = Activator.CreateInstance(GameType("InventorySystem"), 2);
        for (int i = 0; i < 7; i++) Call(inventory, "AddItem", item);
        var slots = (IList)Get(inventory, "InventoryItemsReadOnly");
        Assert.AreEqual(true, Call(inventory, "MoveOrMerge", 0, 1));
        Assert.AreEqual(2, Get(slots[0], "NumberInStack"));
        Assert.AreEqual(5, Get(slots[1], "NumberInStack"));
        Assert.AreEqual(false, Call(inventory, "MoveOrMerge", 0, 1));
        Assert.AreEqual(false, Call(inventory, "MoveOrMerge", -1, 0));
        Assert.AreEqual(false, Call(inventory, "MoveOrMerge", 0, 2));
        Assert.AreEqual(false, Call(inventory, "MoveOrMerge", 0, 0));
        Assert.AreEqual(7, (int)Get(slots[0], "NumberInStack") + (int)Get(slots[1], "NumberInStack"));
    }

    [Test]
    public void Inventory_SplitKeepsRemainderAndRequiresFreeSlot()
    {
        var item = Asset("ItemDefinition");
        SetField(item, "_maxInStack", 5);
        var inventory = Activator.CreateInstance(GameType("InventorySystem"), 2);
        for (int i = 0; i < 5; i++) Call(inventory, "AddItem", item);
        var slots = (IList)Get(inventory, "InventoryItemsReadOnly");
        Assert.AreEqual(true, Call(inventory, "Split", 0));
        Assert.AreEqual(3, Get(slots[0], "NumberInStack"));
        Assert.AreEqual(2, Get(slots[1], "NumberInStack"));
        Assert.AreEqual(false, Call(inventory, "Split", 0));
        Assert.AreEqual(false, Call(inventory, "Split", -1));
        Assert.AreEqual(3, Get(slots[0], "NumberInStack"));
    }

    [Test]
    public void Inventory_FullMergeAndToolSwap_DoNotLoseItems()
    {
        var item = Asset("ItemDefinition");
        SetField(item, "_maxInStack", 4);
        var tool = Asset("WateringCanDefinition");
        SetField(tool, "_maxStrength", 5);
        SetField(tool, "_maxInStack", 4);
        var inventory = Activator.CreateInstance(GameType("InventorySystem"), 4);
        for (int i = 0; i < 4; i++) Call(inventory, "AddItem", item);
        Assert.AreEqual(true, Call(inventory, "Split", 0));
        Call(inventory, "AddItem", tool);
        Call(inventory, "AddItem", tool);
        var slots = (IList)Get(inventory, "InventoryItemsReadOnly");
        Assert.AreEqual(true, Call(inventory, "MoveOrMerge", 0, 1));
        Assert.IsNull(Get(slots[0], "Item"));
        Assert.AreEqual(4, Get(slots[1], "NumberInStack"));
        Call(slots[2], "ReduceStrength");
        Assert.AreEqual(false, Call(inventory, "Split", 2));
        Assert.AreEqual(true, Call(inventory, "MoveOrMerge", 2, 3));
        Assert.AreEqual(4, Get(slots[3], "Strength"));
        Assert.AreEqual(5, Get(slots[2], "Strength"));
    }

    [Test]
    public void FarmModel_OnlyAcceptsInteractionsOnExistingCells()
    {
        var pos = new Vector3Int(1, 2, 0);
        var model = Activator.CreateInstance(GameType("FarmModel"), (object)new[] { pos });
        var cellType = GameType("FarmCell");
        var cell = Expression.Parameter(cellType, "cell");
        var plow = Expression.Lambda(Expression.Call(cell, cellType.GetMethod("TryPlow")), cell).Compile();
        Assert.AreEqual(false, Call(model, "TryInteract", Vector3Int.zero, plow));
        Assert.AreEqual(true, Call(model, "TryInteract", pos, plow));
        Assert.AreEqual(false, Call(model, "TryInteract", pos, plow));
    }

    [Test]
    public void EndDay_OnlyWateredPlantsGrow_AndWaterResets()
    {
        var cell = Model("FarmCell");
        Assert.AreEqual(true, Call(cell, "TryPlow"));
        Assert.AreEqual(true, Call(cell, "TryPlant", Seed(3)));
        Assert.AreEqual(false, Call(cell, "EndDay"));
        Assert.AreEqual(0, Get(cell, "SeedState"));
        Assert.AreEqual(true, Call(cell, "TryWater"));
        Assert.AreEqual(true, Call(cell, "EndDay"));
        Assert.AreEqual(1, Get(cell, "SeedState"));
        Assert.AreEqual(false, Get(cell, "IsWatered"));
        Assert.AreEqual(false, Call(cell, "EndDay"));
        Assert.AreEqual(1, Get(cell, "SeedState"));
        Assert.AreEqual(true, Call(cell, "TryWater"));
        Call(cell, "EndDay");
        Assert.AreEqual(2, Get(cell, "SeedState"));
        Call(cell, "TryWater");
        Call(cell, "EndDay");
        Assert.AreEqual(2, Get(cell, "SeedState"));
    }

    [Test]
    public void Clock_AdvancesMultipleDays_AndKeepsRemainder()
    {
        var clock = Activator.CreateInstance(GameType("GameClock"), 10f);
        Call(clock, "AdvanceTime", 25f);
        Assert.AreEqual(3, Get(clock, "Day"));
        Call(clock, "AdvanceTime", 5f);
        Assert.AreEqual(4, Get(clock, "Day"));
    }
}
