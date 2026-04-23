using System.Collections.Generic;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SpellCastPromptUI : MonoBehaviour
{
    public SpellCaster spellCaster;
    public GameObject rootPanel;
    public TMP_Text keysText;
    public Slider comboWindowSlider;

    private readonly List<KeyCode> currentInputs = new List<KeyCode>();

    private void Awake()
    {
        EventBus.Subscribe(GameEvents.OnSpellCastModeChanged, OnCastModeChanged);
        EventBus.Subscribe(GameEvents.OnSpellInputUpdated, OnInputUpdated);
        SetPanelVisible(false);
    }

    private void OnDestroy()
    {
        EventBus.Unsubscribe(GameEvents.OnSpellCastModeChanged, OnCastModeChanged);
        EventBus.Unsubscribe(GameEvents.OnSpellInputUpdated, OnInputUpdated);
    }

    private void Update()
    {
        if (spellCaster == null || comboWindowSlider == null || spellCaster.activeSpellScroll == null)
        {
            return;
        }

        if (!spellCaster.isCastingMode)
        {
            comboWindowSlider.value = 0f;
            return;
        }

        float window = Mathf.Max(0.01f, spellCaster.activeSpellScroll.comboWindow);
        float t = Mathf.PingPong(Time.time, window) / window;
        comboWindowSlider.value = 1f - t;
    }

    private void OnCastModeChanged(object payload)
    {
        bool visible = payload is bool active && active;
        if (!visible)
        {
            currentInputs.Clear();
            UpdateKeysText();
        }

        SetPanelVisible(visible);
    }

    private void OnInputUpdated(object payload)
    {
        if (payload is List<KeyCode> keys)
        {
            currentInputs.Clear();
            currentInputs.AddRange(keys);
            UpdateKeysText();
        }
    }

    private void UpdateKeysText()
    {
        if (keysText == null)
        {
            return;
        }

        if (currentInputs.Count == 0)
        {
            keysText.text = "输入序列: -";
            return;
        }

        StringBuilder sb = new StringBuilder("输入序列: ");
        for (int i = 0; i < currentInputs.Count; i++)
        {
            if (i > 0)
            {
                sb.Append(" -> ");
            }

            sb.Append(currentInputs[i]);
        }

        keysText.text = sb.ToString();
    }

    private void SetPanelVisible(bool visible)
    {
        if (rootPanel != null)
        {
            rootPanel.SetActive(visible);
        }
        else
        {
            gameObject.SetActive(visible);
        }
    }
}
