using UnityEngine;
using System.Collections;
using System.Collections.Generic;
public class RoundManager : MonoBehaviour
{
    [Header("Enemy Prefabs")]
    public GameObject enemyCommonPrefab; // Prefab de EnemyCommon
    public GameObject enemyLargePrefab; // Prefab de EnemyLarge
    public GameObject enemySmallPrefab; // Prefab de EnemySmall

    [Header("Spawn Settings")]
    public List<Transform> spawnPoints; // Puntos de aparición para los enemigos
    public int baseEnemiesPerRound = 10; // Número base de enemigos en la primera ronda
    public int roundLimit = 15; // Número máximo de rondas
    public float spawnInterval = 1f; // Intervalo entre cada aparición

    private int currentRound = 0; // Ronda actual
    private int enemiesRemaining; // Enemigos vivos en la ronda actual
    private bool isSpawning = false; // Estado de aparición

    // --- SFX Rondas ---
    [SerializeField] private AudioSource roundSfxSource;
    [SerializeField] private AudioClip roundChangeSFX;


    public delegate void RoundChanged(int round);
    public static event RoundChanged OnRoundChanged;

    private void Start()
    {
        StartNextRound(); // Inicia la primera ronda
    }

    private void StartNextRound()
    {
        if (currentRound >= roundLimit)
        {
            Debug.Log("¡Has completado todas las rondas!");
            return;
        }

        currentRound++;
        Debug.Log($"Iniciando ronda {currentRound}");

        // SFX de cambio de ronda
        if (roundSfxSource != null && roundChangeSFX != null)
            roundSfxSource.PlayOneShot(roundChangeSFX);

        OnRoundChanged?.Invoke(currentRound);

        enemiesRemaining = baseEnemiesPerRound + (currentRound - 1) * 5; // Incrementar enemigos por ronda
        StartCoroutine(SpawnEnemies());
    }

    private IEnumerator SpawnEnemies()
    {
        isSpawning = true;
        int enemiesToSpawn = enemiesRemaining;

        while (enemiesToSpawn > 0)
        {
            SpawnEnemy(); // Generar un enemigo
            enemiesToSpawn--;
            yield return new WaitForSeconds(spawnInterval); // Espera entre apariciones
        }

        isSpawning = false;
    }

    private void SpawnEnemy()
    {
        // Selecciona un punto de aparición aleatorio
        Transform spawnPoint = spawnPoints[Random.Range(0, spawnPoints.Count)];

        // Selecciona el tipo de enemigo según la ronda
        GameObject enemyPrefab = GetEnemyForCurrentRound();

        // Instanciar enemigo en el punto de aparición
        GameObject newEnemy = Instantiate(enemyPrefab, spawnPoint.position, Quaternion.identity);
        EnemyHealth enemyHealth = newEnemy.GetComponent<EnemyHealth>();

        // Suscribirse al evento de muerte del enemigo
        if (enemyHealth != null)
        {
            enemyHealth.OnEnemyKilled += HandleEnemyKilled;
        }
    }

    private GameObject GetEnemyForCurrentRound()
    {
        if (currentRound >= 10)
        {
            return enemySmallPrefab; // A partir de la ronda 10, incluye EnemySmall
        }
        else if (currentRound >= 5)
        {
            return enemyLargePrefab; // A partir de la ronda 5, incluye EnemyLarge
        }
        else
        {
            return enemyCommonPrefab; // En rondas tempranas, solo EnemyCommon
        }
    }

    private void HandleEnemyKilled()
    {
        enemiesRemaining--;

        if (enemiesRemaining <= 0 && !isSpawning)
        {
            Debug.Log("Ronda completada.");
            StartNextRound(); // Inicia la siguiente ronda cuando todos los enemigos mueran
        }
    }
}
