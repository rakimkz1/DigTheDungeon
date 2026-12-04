using DG.Tweening;
using UnityEngine;

public class PlayerToolSwitcher : MonoBehaviour
{
    public Fluger flugerController;
    public PlayersDick playerDick;
    public GameObject FlugerModel;
    public GameObject ShovelModel;
    public GameObject Hand;
    public Transform OffCameraPoint;
    public float switchingTime;

    private bool isShovel = true;
    private bool isSwitching = false;

    private void Start()
    {
        playerDick.isOnHand = true;
        flugerController.isOnHand = false;
    }
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.R) && isSwitching == false)
        {
            if (isShovel)
                ToFluger();
            else
                ToShovel();
        }
    }

    private void ToShovel()
    {
        flugerController.isOnHand = false;
        playerDick.isOnHand = true;
        isShovel = true;
        Vector3 handInitialPos = Hand.transform.localPosition;
        isSwitching = true;
        Sequence sequence = DOTween.Sequence();
        sequence.Append(Hand.transform.DOLocalMove(OffCameraPoint.localPosition, switchingTime).OnComplete(() =>
        {
            FlugerModel.SetActive(false);
            ShovelModel.SetActive(true);
        }));
        sequence.Append(Hand.transform.DOLocalMove(handInitialPos, switchingTime).OnComplete(() =>
        {
            isSwitching = false;
        }));
        sequence.SetLink(gameObject);
        sequence.Play();
    }

    private void ToFluger()
    {
        flugerController.isOnHand = true;
        playerDick.isOnHand = false;
        isShovel = false;
        Vector3 handInitialPos = Hand.transform.localPosition;
        Sequence sequence = DOTween.Sequence();
        sequence.Append(Hand.transform.DOLocalMove(OffCameraPoint.localPosition, switchingTime).OnComplete(() =>
        {
            FlugerModel.SetActive(true);
            ShovelModel.SetActive(false);
        }));
        sequence.Append(Hand.transform.DOLocalMove(handInitialPos, switchingTime).OnComplete(() =>
        {
            isSwitching = false;
        }));
        sequence.SetLink(gameObject);
        sequence.Play();
    }
}
