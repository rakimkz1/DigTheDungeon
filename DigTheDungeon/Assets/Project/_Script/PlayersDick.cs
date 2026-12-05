using Assets.Scripts;
using Cysharp.Threading.Tasks;  
using UnityEngine;

public class PlayersDick : MonoBehaviour
{
    public float dickColdown = 1f;
    public float dickDistance = 3f;
    public float dickRadius = 1f;
    public LayerMask dickMask;
    public GameObject DickEffect;
    public Animator anim;
    public AudioData[] digAudioList;
    public AudioData hitAudio;

    public bool isOnHand;
    private Camera mainCamera;
    private bool isDickable = true;


    private void Start()
    {
        mainCamera = Camera.main;
    }
    private void Update()
    {
        if (!isOnHand)
            return;
        if(Input.GetMouseButtonDown(0) && isDickable)
        {
            DickHole();
            DickColdown();
        }
    }

    private async UniTask DickColdown()
    {
        isDickable = false;
        await UniTask.Delay((int)(dickColdown * 1000));
        isDickable = true;
    }

    private void DickHole()
    {
        Physics.Raycast(new Ray(mainCamera.transform.position, mainCamera.transform.forward),out RaycastHit hit, dickDistance, dickMask);
        int randomIndex = Random.Range(0, digAudioList.Length);
        if(hit.collider != null)
        {
            float radiusMulti = 1f;
            Instantiate(DickEffect, hit.point, Quaternion.identity);
            int level = DunguenLevelManager.instance.GetDungeonLevelOnPoint(hit.point);
            if (level > QuoteManager.instance.currentQuote)
            {
                AudioManager.instance.PlayOneShoot(hitAudio);
                radiusMulti = 0.1f;
            }
            else
            {
                AudioManager.instance.PlayOneShoot(digAudioList[randomIndex]);
            }
            anim.speed = 1f / dickColdown;
            anim.Play("Sholver");
            GroundView.Instance.CarveHole(hit.point, dickRadius * radiusMulti);
        }
    }
}