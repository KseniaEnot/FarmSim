using System;
using UnityEngine;

public static class SimpleEventBus
{
    // Inputs
    public static Action<Vector2> OnMove;
    public static Action OnInteract;
    // 

    // Items
    public static Action<Obj_Item> OnGetItem;
    //

    // UI
    public static Action OnOpenInventory;
    public static Action OnUpdateInventory;

    public static Action<int> SelectInventorySlot;
    /*public static Action<int> SetInventoryActiv1;
    public static Action<int> SetInventoryActiv2;
    public static Action<int> SetInventoryActiv3;
    public static Action<int> SetInventoryActiv4;*/
    //
}
