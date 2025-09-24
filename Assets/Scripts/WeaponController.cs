using UnityEngine;

public class WeaponController : MonoBehaviour
{
    [Header("General")]
    public bool isKnife = false; // Indica si esta arma es un cuchillo
    public LayerMask hittableLayers; // Capas que el arma puede impactar
    public GameObject bulletHolePrefab; // Prefab para el agujero de bala
    public GameObject bulletPrefab; // Prefab de la bala
    public Transform firePoint; // Punto desde donde se disparan las balas
    public WeaponType weaponType;

    [Header("Shooting Parameters")]
    public float defaultSpread = 0.1f; // Dispersión al disparar sin apuntar
    public float aimingSpread = 0.02f; // Dispersión al apuntar
    public float fireRate = 0.2f; // Cadencia de disparo (segundos entre disparos)
    public float fireRange = 200f; // Rango máximo de disparo

    [Header("Ammo Settings")]
    public int maxAmmo = 15; // Munición máxima en el cargador
    public int totalAmmo = 45; // Munición total disponible para recargar
    public int currentAmmo; // Munición actual en el cargador

    [Header("Damage Settings")]
    public int weaponDamage = 10; // Daño del arma

    [Header("Sound Effects")]
    public AudioClip shootSound; // Sonido al disparar
    public AudioClip reloadSound; // Sonido al recargar
    private AudioSource audioSource; // Componente para reproducir sonidos

    [Header("Knife Settings")]
    public Animator knifeAnimator; // Animator para animaciones del cuchillo

    private float lastFireTime; // Tiempo del último disparo
    private bool isReloading = false; // Estado de recarga
    private bool isAiming; // Estado de apuntado

    private void Start()
    {
        currentAmmo = maxAmmo; // Inicializa el cargador lleno
        audioSource = GetComponent<AudioSource>(); // Obtener el componente AudioSource
        if (audioSource == null)
        {
            Debug.LogError("AudioSource no encontrado en el arma.");
        }
    }

    private void Update()
    {
        if (isKnife)
        {
            HandleKnife(); // Gestionar cuchillo si está activo
        }
        else
        {
            HandleShooting();
            HandleReloading();
        }
    }

    public void SetAiming(bool aiming)
    {
        isAiming = aiming;
    }

    private void HandleShooting()
    {
        if (Input.GetButton("Fire1") && Time.time > lastFireTime + fireRate && !isReloading)
        {
            if (currentAmmo > 0)
            {
                lastFireTime = Time.time;

                // Determinar dispersión
                float spread = isAiming ? aimingSpread : defaultSpread;
                Vector3 shootDirection = firePoint.forward + new Vector3(
                    Random.Range(-spread, spread),
                    Random.Range(-spread, spread),
                    Random.Range(-spread, spread)
                );
                shootDirection.Normalize();

                // Instanciar bala
                GameObject bullet = Instantiate(bulletPrefab, firePoint.position, Quaternion.LookRotation(shootDirection));
                bullet.GetComponent<Rigidbody>().AddForce(shootDirection * 5000f);

                // Raycast para impacto
                RaycastHit hit;
                if (Physics.Raycast(firePoint.position, shootDirection, out hit, fireRange, hittableLayers))
                {
                    // ¿Golpeó a un enemigo?
                    if (hit.collider.TryGetComponent<EnemyHealth>(out var enemyHealth))
                    {
                        // Solo daño; NO instanciamos el impacto visual en el enemigo
                        enemyHealth.TakeDamage(weaponDamage);
                    }
                    else
                    {
                        // No es enemigo: podemos crear el decal de impacto
                        if (!hit.collider.isTrigger && bulletHolePrefab != null)
                        {
                            var rot = Quaternion.LookRotation(hit.normal);
                            var pos = hit.point + hit.normal * 0.001f; // evitar z-fighting
                            var bulletHoleClone = Instantiate(bulletHolePrefab, pos, rot);
                            Destroy(bulletHoleClone, 4f);
                        }
                    }
                }

                // Reducir munición
                currentAmmo--;

                // Reproducir sonido de disparo
                PlayShootSound();
            }
            else
            {
                Debug.Log("Sin munición, recarga!");
            }
        }
    }

    private void HandleReloading()
    {
        if (Input.GetKeyDown(KeyCode.R) && !isReloading && currentAmmo < maxAmmo && totalAmmo > 0)
        {
            StartCoroutine(Reload());
        }
    }

    private System.Collections.IEnumerator Reload()
    {
        isReloading = true;
        Debug.Log("Recargando...");

        // Reproducir sonido de recarga
        PlayReloadSound();

        // Simula el tiempo de recarga
        yield return new WaitForSeconds(1f);

        int ammoNeeded = maxAmmo - currentAmmo;
        int ammoToReload = Mathf.Min(ammoNeeded, totalAmmo);

        currentAmmo += ammoToReload;
        totalAmmo -= ammoToReload;

        isReloading = false;
        Debug.Log("Recarga completa");
    }

    private void HandleKnife()
    {
        if (Input.GetButtonDown("Fire1"))
        {
            if (knifeAnimator != null)
            {
                knifeAnimator.SetTrigger("Swing"); // Activa la animación de ataque del cuchillo
            }

            // Puedes agregar un sonido específico si es necesario
            PlayShootSound();
        }
    }

    private void PlayShootSound()
    {
        if (audioSource != null && shootSound != null)
        {
            audioSource.PlayOneShot(shootSound); // Reproduce el sonido del disparo o cuchillo
        }
    }

    private void PlayReloadSound()
    {
        if (audioSource != null && reloadSound != null)
        {
            audioSource.PlayOneShot(reloadSound); // Reproduce el sonido de recarga
        }
    }
}