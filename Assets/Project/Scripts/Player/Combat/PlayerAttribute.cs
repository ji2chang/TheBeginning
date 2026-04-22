using UnityEngine;

public class PlayerAttribute : MonoBehaviour
{
    public int maxHealth = 100;
    public int maxMana = 100;
    public int attack = 10;
    public int defense = 5;

    public int CurrentHealth { get; private set; }
    public int CurrentMana { get; private set; }

    private void Awake()
    {
        CurrentHealth = maxHealth;
        CurrentMana = maxMana;
    }

    public void TakeDamage(int damage)
    {
        int finalDamage = Mathf.Max(0, damage - defense);
        CurrentHealth = Mathf.Max(0, CurrentHealth - finalDamage);
        if (CurrentHealth == 0)
        {
            // TODO: 死亡逻辑
        }
    }

    public bool ConsumeMana(int amount)
    {
        if (CurrentMana < amount)
            return false;

        CurrentMana -= amount;
        return true;
    }

    public void RestoreMana(int amount)
    {
        CurrentMana = Mathf.Min(maxMana, CurrentMana + amount);
    }
}
