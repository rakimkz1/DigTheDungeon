using Cysharp.Threading.Tasks;
using UnityEngine;

public class PlayerInteratable : MonoBehaviour
{
    public float interactDistance;
    public GameObject interactPanel;
    public float interactColdown;

    private bool isInteractable = true;
    private Camera mainCamera;

    private PlayerManager playerManager;
    private IInteractable interactObject;

    private void Start()
    {
        mainCamera = Camera.main;
        playerManager = GetComponent<PlayerManager>();
    }
    private void Update()
    {
        Check();
        Activate();
    }

    private void Activate()
    {
        if(isInteractable && !playerManager.isPause && Input.GetKeyDown(KeyCode.E) && interactObject != null)
        {
            interactObject.Interact();
            InteractColdown();
        }
    }

    private void Check()
    {
        Ray ray = new Ray(mainCamera.transform.position, mainCamera.transform.forward);
        Physics.Raycast(ray, out RaycastHit hit, interactDistance);
        if (hit.collider != null && hit.collider.gameObject.TryGetComponent(out IInteractable target)){
            interactObject = target;
            ShowInteractPanel();
        }
        else
        {
            interactObject = null;
            HideInteractPanel();
        }
    }

    private void HideInteractPanel()
    {
        interactPanel.SetActive(false);
    }

    private void ShowInteractPanel()
    {
        interactPanel.SetActive(true);
    }

    private async UniTask InteractColdown()
    {
        isInteractable = false;
        await UniTask.Delay((int)(interactColdown * 1000));
        isInteractable = true;
    }
}
public interface IInteractable
{
    public void Interact();
}