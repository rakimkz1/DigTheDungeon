using Unity.Cinemachine;
using UnityEngine;


public class Seller : MonoBehaviour, IInteractable
{
    public CinemachineCamera camera;
    public Animator animator;
    public int sceneIndex;
    public PlayerManager playerManager;
    public RatsKingdom kingdom;
    public HUD hud;

    public void Interact()
    {
        AnimateCamera();
    }

    private void AnimateCamera()
    {
        camera.Priority = 100;
        playerManager.isPause = true;
        animator.SetTrigger("EnterShop");
		hud.Hide();

	}
    public void ExitRatKingdom()
    {
        camera.Priority = -15;
        playerManager.isPause = false;
    }
    public void ChangeScene()
    {
        kingdom.Show();
    }
}