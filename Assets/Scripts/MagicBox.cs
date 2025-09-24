using UnityEngine;

public class MagicBox : MonoBehaviour
{
    public PlayerWeaponController playerWeaponController; // Referencia al controlador de armas del jugador
    public float interactionDistance = 3f; // Distancia a la que el jugador puede interactuar con la caja mágica
    public int cost = 920; // Costo en puntos para obtener un arma aleatoria

    private PlayerStats playerStats;

    void Start()
    {
        playerStats = FindObjectOfType<PlayerStats>();
        if (playerWeaponController == null)
        {
            playerWeaponController = FindObjectOfType<PlayerWeaponController>();
        }
    }

    void Update()
    {
        if (playerStats != null && playerWeaponController != null)
        {
            float distanceToPlayer = Vector3.Distance(transform.position, playerStats.transform.position);

            // Verifica si el jugador está cerca y presiona la tecla F para interactuar
            if (distanceToPlayer <= interactionDistance && Input.GetKeyDown(KeyCode.F))
            {
                TryUseMagicBox();
            }
        }
    }

    private void TryUseMagicBox()
    {
        // Verifica si el jugador tiene suficientes puntos
        if (playerStats.points >= cost)
        {
            // Reduce los puntos del jugador
            playerStats.UsePoints(cost);

            // Otorga un arma aleatoria al jugador
            GiveRandomWeapon();

            Debug.Log("Arma aleatoria obtenida de la Magic Box!");
        }
        else
        {
            Debug.Log("No tienes suficientes puntos para usar la Magic Box.");
        }
    }

    private void GiveRandomWeapon()
    {
        // Escoge una de las armas disponibles aleatoriamente
        WeaponController randomWeapon = playerWeaponController.startingWeapons[Random.Range(0, playerWeaponController.startingWeapons.Count)];

        // Añadir el arma al arsenal del jugador
        playerWeaponController.AddWeapon(randomWeapon);
    }
}