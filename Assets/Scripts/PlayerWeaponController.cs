using UnityEngine;
using System.Collections.Generic;

public class PlayerWeaponController : MonoBehaviour
{
    [Header("Weapon Settings")]
    public List<WeaponController> startingWeapons = new List<WeaponController>();
    public Transform weaponParentSocket; // Socket principal donde se montan las armas
    public Transform defaultWeaponPosition; // Posición estándar del arma
    public Transform aimParentSocket; // Posición genérica para apuntar
    public Transform aimParentSocketAR; // Posición de apuntado para rifles AR
    public Transform aimParentSocketMG; // Posición de apuntado para ametralladoras MG
    public float aimTransitionSpeed = 10f; // Velocidad de transición entre posiciones de apuntado y estándar

    [Header("Camera Settings")]
    public Camera playerCamera;
    public float defaultFOV = 60f; // Campo de visión estándar
    public float aimingFOV = 40f; // Campo de visión reducido al apuntar
    public float fovTransitionSpeed = 10f; // Velocidad de transición del FOV

    protected int activeWeaponIndex = -1; // Índice del arma actualmente equipada
    private WeaponController[] weaponSlots = new WeaponController[4]; // Arreglo de armas equipadas
    private bool isAiming = false; // Estado de apuntado

    void Start()
    {
        // Configuración inicial de la cámara
        if (playerCamera != null)
        {
            playerCamera.fieldOfView = defaultFOV;
        }

        // Agregar las armas iniciales al jugador
        foreach (WeaponController startingWeapon in startingWeapons)
        {
            AddWeapon(startingWeapon);
        }

        // Equipar la primera arma si hay una disponible
        if (weaponSlots[0] != null)
        {
            SwitchWeapon(0);
        }

        // Inicializar munición específica según el tipo de arma
        InitializeWeaponAmmo();
    }

    void Update()
    {
        HandleAiming(); // Manejo del apuntado
        HandleWeaponPosition(); // Transición de la posición del arma
        HandleWeaponSwitch(); // Cambio de armas
    }

    private void HandleAiming()
    {
        // Detectar si el jugador empieza a apuntar
        if (Input.GetButtonDown("Fire2")) // Generalmente clic derecho
        {
            isAiming = true;
            if (weaponSlots[activeWeaponIndex] != null)
            {
                weaponSlots[activeWeaponIndex].SetAiming(true);
            }
        }

        // Detectar si el jugador deja de apuntar
        if (Input.GetButtonUp("Fire2"))
        {
            isAiming = false;
            if (weaponSlots[activeWeaponIndex] != null)
            {
                weaponSlots[activeWeaponIndex].SetAiming(false);
            }
        }

        // Ajustar el campo de visión de la cámara al apuntar
        float targetFOV = isAiming ? aimingFOV : defaultFOV;
        if (playerCamera != null)
        {
            playerCamera.fieldOfView = Mathf.Lerp(playerCamera.fieldOfView, targetFOV, Time.deltaTime * fovTransitionSpeed);
        }
    }

    private void HandleWeaponPosition()
    {
        // Obtener el socket de apuntado basado en el arma equipada
        Transform aimSocket = GetAimSocketForWeapon();

        // Determinar la posición objetivo
        Vector3 targetPosition = isAiming && aimSocket != null
            ? aimSocket.localPosition
            : defaultWeaponPosition.localPosition;

        // Transición suave entre posiciones
        weaponParentSocket.localPosition = Vector3.Lerp(weaponParentSocket.localPosition, targetPosition, Time.deltaTime * aimTransitionSpeed);
    }

    private void HandleWeaponSwitch()
    {
        // Cambio de armas con las teclas numéricas
        if (Input.GetKeyDown(KeyCode.Alpha1)) SwitchWeapon(0);
        if (Input.GetKeyDown(KeyCode.Alpha2)) SwitchWeapon(1);
        if (Input.GetKeyDown(KeyCode.Alpha3)) SwitchWeapon(2);
        if (Input.GetKeyDown(KeyCode.Alpha4)) SwitchWeapon(3);
    }

    private void SwitchWeapon(int weaponIndex)
    {
        if (weaponIndex != activeWeaponIndex && weaponIndex >= 0 && weaponIndex < weaponSlots.Length)
        {
            // Desactivar el arma actualmente activa
            if (activeWeaponIndex >= 0 && weaponSlots[activeWeaponIndex] != null)
            {
                weaponSlots[activeWeaponIndex].gameObject.SetActive(false);
            }

            // Activar la nueva arma seleccionada
            if (weaponSlots[weaponIndex] != null)
            {
                weaponSlots[weaponIndex].gameObject.SetActive(true);
                activeWeaponIndex = weaponIndex;

                // Actualizar estado de apuntado en el arma
                weaponSlots[activeWeaponIndex].SetAiming(isAiming);
            }
        }
    }

    public void AddWeapon(WeaponController weaponPrefab)
    {
        // Añadir arma al jugador
        for (int i = 0; i < weaponSlots.Length; i++)
        {
            if (weaponSlots[i] == null)
            {
                WeaponController weaponClone = Instantiate(weaponPrefab, weaponParentSocket);
                weaponClone.gameObject.SetActive(false);

                weaponSlots[i] = weaponClone;
                return;
            }
        }
    }

    private void InitializeWeaponAmmo()
    {
        // Inicializar munición para cada tipo de arma
        foreach (WeaponController weapon in weaponSlots)
        {
            if (weapon == null) continue;

            switch (weapon.weaponType)
            {
                case WeaponType.Pistol:
                    weapon.currentAmmo = 15;
                    weapon.totalAmmo = 999;
                    break;
                case WeaponType.AR:
                    weapon.currentAmmo = 45;
                    weapon.totalAmmo = 999;
                    break;
                case WeaponType.MG:
                    weapon.currentAmmo = 350;
                    weapon.totalAmmo = 999;
                    break;
            }
        }
    }

    public WeaponController GetActiveWeapon()
    {
        if (activeWeaponIndex >= 0 && activeWeaponIndex < weaponSlots.Length)
        {
            return weaponSlots[activeWeaponIndex];
        }
        return null;
    }

    public int GetActiveWeaponIndex()
    {
        return activeWeaponIndex;
    }

    private Transform GetAimSocketForWeapon()
    {
        // Obtener el socket de apuntado basado en el arma equipada
        if (activeWeaponIndex < 0 || activeWeaponIndex >= weaponSlots.Length || weaponSlots[activeWeaponIndex] == null)
        {
            return null;
        }

        // Selección de socket basado en el arma equipada
        WeaponController currentWeapon = weaponSlots[activeWeaponIndex];
        if (currentWeapon.weaponType == WeaponType.AR)
        {
            return aimParentSocketAR;
        }
        else if (currentWeapon.weaponType == WeaponType.MG)
        {
            return aimParentSocketMG;
        }

        return aimParentSocket; // Por defecto usa el socket genérico
    }
}