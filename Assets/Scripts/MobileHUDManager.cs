using UnityEngine;

public class MobileHUDManager : MonoBehaviour
{
    public PlayerMobileController playerController;
    public WeaponSystem weaponSystem;

    // Método chamado pelo botão de Atirar na tela
    public void OnFireButtonPressed()
    {
        if (weaponSystem != null)
        {
            weaponSystem.Shoot();
        }
    }

    // Método chamado pelo botão de Pular
    public void OnJumpButtonPressed()
    {
        if (playerController != null)
        {
            playerController.Jump();
        }
    }

    // Método chamado pelo botão de Correr (ícone do bonequinho correndo de 2018)
    public void OnSprintButtonPressed()
    {
        if (playerController != null)
        {
            playerController.isRunning = !playerController.isRunning;
        }
    }
}

