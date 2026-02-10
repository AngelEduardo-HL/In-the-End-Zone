using UnityEngine;

public class MagicBox : MonoBehaviour
{
    [Header("Referencias")]
    public PlayerWeaponController playerWeaponController; // Si está vacío, se busca en Start()
    private PlayerStats playerStats;

    [Header("Uso")]
    public float interactionDistance = 3f; // Distancia para interactuar
    public int cost = 920;                  // Costo en puntos para usar la caja

    [Header("Bonificación de munición")]
    [Tooltip("Cantidad mínima y máxima de munición que se agrega al arma ACTIVA")]
    public int ammoMin = 30;
    public int ammoMax = 240;

    void Start()
    {
        if (playerWeaponController == null)
            playerWeaponController = FindObjectOfType<PlayerWeaponController>();

        playerStats = FindObjectOfType<PlayerStats>();

        if (playerWeaponController == null)
            Debug.LogWarning("[MagicBox] No se encontró PlayerWeaponController en la escena.");
        if (playerStats == null)
            Debug.LogWarning("[MagicBox] No se encontró PlayerStats en la escena.");
    }

    void Update()
    {
        if (playerWeaponController == null || playerStats == null) return;

        // Interacción simple: si el jugador está cerca y presiona 'F'
        Transform player = playerWeaponController.transform;
        if (Vector3.Distance(transform.position, player.position) <= interactionDistance)
        {
            if (Input.GetKeyDown(KeyCode.F))
                TryUseMagicBox();
        }
    }

    private void TryUseMagicBox()
    {
        if (playerStats.points < cost)
        {
            Debug.Log("No tienes suficientes puntos para usar la Magic Box.");
            return;
        }

        // Cobra
        playerStats.points -= cost;

        // Recompensa: solo munición al arma ACTIVA
        GiveAmmoToActiveWeapon();
    }

    private void GiveAmmoToActiveWeapon()
    {
        var active = playerWeaponController.GetActiveWeapon();
        if (active == null)
        {
            Debug.Log("[MagicBox] No hay arma activa para bonificar munición.");
            return;
        }

        int bonus = Random.Range(ammoMin, ammoMax + 1);
        active.totalAmmo += bonus;

        Debug.Log($"[MagicBox] Bonus de munición: +{bonus} para {active.weaponType}. TotalAmmo ahora: {active.totalAmmo}");
    }
}
