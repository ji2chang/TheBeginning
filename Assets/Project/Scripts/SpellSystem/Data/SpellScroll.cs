using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "NewSpellScroll", menuName = "Spell System/Spell Scroll")]
public class SpellScroll : ScriptableObject
{
    [Header("Identity")]
    public string spellId;
    public string spellName;
    public bool isSystemSpell = true;

    [Header("Spell Graph")]
    public List<SpellNode> rootNodes = new List<SpellNode>();
    public Sprite icon;

    [Header("Cost")]
    public float manaCost = 10f;
}
