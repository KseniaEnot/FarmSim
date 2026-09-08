using UnityEngine;

[CreateAssetMenu(fileName = "Item", menuName = "Scriptable Objects/Item")]
public class SO_Item : ScriptableObject
{
    [SerializeField] private string _name;
    [SerializeField] private Sprite _icon;
    [SerializeField] private int _maxInStack;
    [SerializeField] private int _maxStrength;

    public string Name => _name;
    public Sprite Icon => _icon;
    public int MaxInStack => _maxInStack;
    public int MaxStrength => _maxStrength;
}
