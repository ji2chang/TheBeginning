using UnityEngine;
using UnityEngine.InputSystem;

[CreateAssetMenu(fileName = "Node_", menuName = "术法/节点模板")]
public class SpellNodeDefinition : ScriptableObject
{
    public string nodeId;
    public string nodeName;
    public Sprite icon;
    public ElementType elementType = ElementType.无;
    public SpellShape shape = SpellShape.None;
    public SpellType spellType = SpellType.None;
    public SpellUtility utility = SpellUtility.None;
    public int spiritCost;
    public Key key = Key.None;
    public bool isParallelGroup;
    public float maxSimultaneousTime = 1f;
    public SpellEffect effect;

    private void OnValidate()
    {
        if (string.IsNullOrWhiteSpace(nodeId))
        {
            nodeId = name;
        }
    }
}
