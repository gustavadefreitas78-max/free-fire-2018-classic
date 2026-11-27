using UnityEngine;

public class WeaponSystem : MonoBehaviour
{
    [Header("Status da Arma (Estilo FF 2018)")]
    public string weaponName = "M4A1";
    public float damage = 31f;
    public float fireRate = 0.1f; // Velocidade do tiro
    public float range = 150f;
    public int maxAmmo = 30;
    public int currentAmmo;

    [Header("Referências")]
    public Camera playerCamera;
    private float nextTimeToFire = 0f;

    void Start()
    {
        currentAmmo = maxAmmo;
    }

    public void Shoot()
    {
        if (Time.time < nextTimeToFire || currentAmmo <= 0) return;

        nextTimeToFire = Time.time + fireRate;
        currentAmmo--;

        RaycastHit hit;
        if (Physics.Raycast(playerCamera.transform.position, playerCamera.transform.forward, out hit, range))
        {
            // Checa se acertou um inimigo
            PlayerHealth enemy = hit.transform.GetComponent<PlayerHealth>();
            if (enemy != null)
            {
                bool isHeadshot = hit.collider.CompareTag("Head");
                float finalDamage = isHeadshot ? damage * 2.5f : damage;
                enemy.TakeDamage(finalDamage);
            }
        }
    }

    public void Reload()
    {
        currentAmmo = maxAmmo;
    }
}
