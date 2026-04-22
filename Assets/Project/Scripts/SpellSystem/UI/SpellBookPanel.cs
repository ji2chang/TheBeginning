using TMPro;
using UnityEngine;

public class SpellBookPanel : MonoBehaviour
{
    public RectTransform contentRoot;
    public GameObject spellEntryPrefab;
    public TMP_Text currentInputText;

    public void ShowSpellList(SpellScroll[] spells)
    {
        if (contentRoot == null || spellEntryPrefab == null)
            return;

        foreach (Transform child in contentRoot)
        {
            Destroy(child.gameObject);
        }

        foreach (var spell in spells)
        {
            GameObject entry = Instantiate(spellEntryPrefab, contentRoot);
            var text = entry.GetComponentInChildren<TMP_Text>();
            if (text != null)
            {
                text.text = spell.spellName;
            }
        }
    }

    public void UpdateCurrentInput(string input)
    {
        if (currentInputText != null)
        {
            currentInputText.text = input;
        }
    }
}
