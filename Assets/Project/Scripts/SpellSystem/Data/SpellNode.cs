using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

[System.Serializable]
public class SpellNode
{
    public string nodeName;
    public Sprite icon;
    public ElementType elementType = ElementType.None;
    public SpellShape shape = SpellShape.None;
    public SpellType spellType = SpellType.None;
    public SpellUtility utility = SpellUtility.None;
    public int spiritCost;
    public Key key = Key.None;
    public List<SpellNode> children = new List<SpellNode>();
    public bool isParallelGroup;
    public float maxSimultaneousTime = 1f;
    public SpellEffect effect;
}

[System.Serializable]
public class SpellEffect
{
    public int power = 1;
    public float range = 1f;
    public string description;
}
