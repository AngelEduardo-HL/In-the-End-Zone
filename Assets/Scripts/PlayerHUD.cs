using UnityEngine;
using TMPro;

public class PlayerHUD : MonoBehaviour
{
    public TMP_Text ammoText; // Texto para mostrar la munición usando TextMeshPro
    public TMP_Text healthText; // Texto para mostrar la salud usando TextMeshPro
    public TMP_Text roundText; // Texto para mostrar la ronda actual usando TextMeshPro
    public TMP_Text pointsText; // Texto para mostrar los puntos del jugador usando TextMeshPro

    private PlayerStats playerStats;
    private PlayerWeaponController weaponController;
    private RoundManager roundManager;

    void Start()
    {
        playerStats = FindObjectOfType<PlayerStats>();
        weaponController = FindObjectOfType<PlayerWeaponController>();
        roundManager = FindObjectOfType<RoundManager>();

        RoundManager.OnRoundChanged += UpdateRoundText;
    }

    void Update()
    {
        if (weaponController != null && weaponController.GetActiveWeaponIndex() >= 0)
        {
            WeaponController activeWeapon = weaponController.GetActiveWeapon();
            if (activeWeapon != null)
            {
                ammoText.text = $"Munición: {activeWeapon.currentAmmo}/{activeWeapon.totalAmmo}";
            }
        }

        if (playerStats != null)
        {
            healthText.text = $"Salud: {playerStats.health}/{playerStats.maxHealth}";
            pointsText.text = $"Puntos: {playerStats.points}"; // Actualiza el texto de los puntos
        }
    }

    void UpdateRoundText(int currentRound)
    {
        roundText.text = $"Ronda: {currentRound}";
    }
}