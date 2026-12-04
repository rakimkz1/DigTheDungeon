using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.SceneManagement;


public class Seller : MonoBehaviour, IInteractable
{
    public CinemachineCamera camera;
    public Animator animator;
    public int sceneIndex;
    public void Interact()
    {
        AnimateCamera();
    }

    private void AnimateCamera()
    {
        camera.Priority = 100;
        animator.SetTrigger("EnterShop");
        
    }
    public void ChangeScene()
    {
        SceneManager.LoadScene(sceneIndex);
    }
}