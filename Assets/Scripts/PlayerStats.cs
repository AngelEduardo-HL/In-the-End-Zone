using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerStats : MonoBehaviour
{
    public int points = 0; // Puntos acumulados por el jugador
    public int totalAmmoReward = 30; // Munición que se gana al matar un enemigo
    public int pointsPerKill = 40; // Puntos que se ganan al matar un enemigo
    public int health = 100; // Salud del jugador
    public int maxHealth = 100; // Salud máxima
    public int sceneNumber;

    // --- SFX Jugador ---
    [SerializeField] private AudioSource sfxSource;   // Source del player
    [SerializeField] private AudioClip playerHurtSFX; // Sonido de daño


    private WeaponController currentWeapon; // Arma actualmente equipada

    private void Start()
    {
        currentWeapon = GetComponentInChildren<WeaponController>();
    }

    public void AddReward()
    {
        points += pointsPerKill;

        if (currentWeapon != null)
        {
            currentWeapon.totalAmmo += totalAmmoReward; // Añade munición al arma actual
        }

        Debug.Log($"Puntos: {points}, Munición añadida: {totalAmmoReward}");
    }

    public void UsePoints(int amount)
    {
        if (points >= amount)
        {
            points -= amount;
            Debug.Log($"Puntos utilizados: {amount}. Puntos restantes: {points}");
        }
        else
        {
            Debug.Log("No hay suficientes puntos para esta acción.");
        }
    }

    public void TakeDamage(int damage)
    {
        if (damage <= 0) return;

        // SFX de daño al jugador
        if (sfxSource != null && playerHurtSFX != null)
            sfxSource.PlayOneShot(playerHurtSFX);

        health -= damage;
        Debug.Log($"Jugador recibió {damage} de daño. Salud restante: {health}");
        if (health <= 0)
        {
            Die();
        }
    }

    private void Die()
    {
        Debug.Log("El jugador ha muerto. Fin del juego.");
        SceneManager.LoadScene(sceneNumber);

    }

    public void RegenerateHealth(int amount)
    {
        health = Mathf.Min(health + amount, maxHealth);
        Debug.Log($"Salud regenerada. Salud actual: {health}");
    }
}