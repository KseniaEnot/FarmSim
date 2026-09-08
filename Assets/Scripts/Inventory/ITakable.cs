using UnityEngine;

public interface ITakable
{
    public void Take();

    public void StackItems();

    public void Spawn(Vector2 pos);
}
