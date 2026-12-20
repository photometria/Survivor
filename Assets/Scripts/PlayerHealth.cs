using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    [SerializeField, Min(1)] private int maxHealth = 3;
    [SerializeField, Min(0f)] private float invulnerabilitySeconds = 1f;

    private int currentHealth;
    private float nextDamageTime;

    public bool IsDead => currentHealth <= 0;

    private void Awake()
    {
        currentHealth = maxHealth;
    }

    public void TakeHit()
    {
        if (IsDead || Time.time < nextDamageTime)
            return;

        currentHealth--;
        nextDamageTime = Time.time + invulnerabilitySeconds;

        if (IsDead)
        {
            GetComponent<PlayerMovement>().enabled = false;
            GetComponent<AutoFireWeapon>().enabled = false;
        }
    }

    private void OnGUI()
    {
        GUI.Label(new Rect(12, 12, 200, 24), $"Health: {currentHealth}/{maxHealth}");

        if (IsDead)
        {
            GUI.Box(
                new Rect(Screen.width / 2f - 90f, Screen.height / 2f - 20f, 180f, 40f),
                "Game over"
            );
        }
    }
}