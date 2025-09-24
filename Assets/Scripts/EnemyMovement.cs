using UnityEngine;
using UnityEngine.AI;

public class EnemyMovement : MonoBehaviour
{
    public Transform player; // Referencia al jugador
    public float speedMultiplier = 1f; // Multiplicador de velocidad para ajustar la rapidez del enemigo
    public float stopDistance = 1.5f; // Distancia mínima al jugador antes de detenerse
    public int damage = 10; // Daño que inflige el enemigo
    public float attackCooldown = 2f; // Tiempo de espera entre ataques

    private NavMeshAgent agent; // Agente de navegación del enemigo
    private bool isMoving = true; // Estado del movimiento
    private float lastAttackTime = -Mathf.Infinity; // Último momento en que el enemigo atacó

    private void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        agent.speed *= speedMultiplier; // Ajustar velocidad según el multiplicador

        // Buscar al jugador dinámicamente si no está asignado
        if (player == null)
        {
            GameObject playerObject = GameObject.FindGameObjectWithTag("Player");
            if (playerObject != null)
            {
                player = playerObject.transform;
            }
            else
            {
                Debug.LogError("No se encontró un objeto con el tag 'Player'.");
            }
        }
    }

    private void Update()
    {
        if (player != null && isMoving)
        {
            float distanceToPlayer = Vector3.Distance(transform.position, player.position);

            // Si el enemigo está más lejos que la distancia mínima, moverse hacia el jugador
            if (distanceToPlayer > stopDistance)
            {
                agent.SetDestination(player.position);
            }
            else
            {
                agent.ResetPath(); // Detener el movimiento
                TryAttackPlayer(); // Intentar atacar al jugador
            }
        }
    }

    private void TryAttackPlayer()
    {
        // Verificar si el enemigo puede atacar según el cooldown
        if (Time.time >= lastAttackTime + attackCooldown)
        {
            AttackPlayer();
            lastAttackTime = Time.time; // Actualizar el momento del último ataque
        }
    }

    private void AttackPlayer()
    {
        Debug.Log($"{gameObject.name} está atacando al jugador.");
        PlayerStats playerStats = player.GetComponent<PlayerStats>();
        if (playerStats != null)
        {
            playerStats.TakeDamage(damage); // Ajusta el daño que hace el enemigo al jugador
        }
    }
}