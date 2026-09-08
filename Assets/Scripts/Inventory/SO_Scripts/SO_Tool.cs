using UnityEngine;

[CreateAssetMenu(fileName = "Tool", menuName = "Scriptable Objects/Tool")]
public abstract class SO_Tool : SO_Item, IInteractableItem
{
    public abstract bool Interact(TileFarmData tileFarmData);
}
