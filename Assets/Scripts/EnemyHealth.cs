using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    public int maxHealth = 100; // Salud máxima del enemigo
    private int currentHealth; // Salud actual del enemigo

    public delegate void EnemyKilled();
    public event EnemyKilled OnEnemyKilled; // Evento para notificar cuando el enemigo muere

    // --- SFX Enemigo ---
    [SerializeField] private AudioClip enemyDeathSFX;
    [SerializeField] private float enemyDeathVolume = 1f;


    private void Start()
    {
        currentHealth = maxHealth; // Inicializa la salud al máximo
    }
    public void TakeDamage(int damage)
    {
        currentHealth -= damage; // Reduce la salud actual
        Debug.Log($"{gameObject.name} recibió {damage} de daño. Salud restante: {currentHealth}");

        if (currentHealth <= 0)
        {
            Die(); // Llama al método para manejar la muerte
        }
    }
    private void Die()
    {
        if (enemyDeathSFX != null)
            AudioSource.PlayClipAtPoint(enemyDeathSFX, transform.position, enemyDeathVolume);

        Debug.Log($"{gameObject.name} ha muerto.");

        // Notificar al sistema de puntos y munición
        PlayerStats playerStats = FindObjectOfType<PlayerStats>();
        if (playerStats != null)
        {
            playerStats.AddReward();
            playerStats.RegenerateHealth(5); // Regenera 5 de salud al matar un enemigo
        }

        OnEnemyKilled?.Invoke(); // Notifica al RoundManager
        Destroy(gameObject); // Destruye el objeto del enemigo
    }
}