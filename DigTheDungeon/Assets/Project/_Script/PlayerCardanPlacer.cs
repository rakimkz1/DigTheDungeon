using UnityEngine;

public class PlayerCardanPlacer : MonoBehaviour
{
    public float placeDistance;
    public static PlayerCardanPlacer instance;  
    public Transform holdPoint;
    public CardanFigurines holdingCardan;
    public LayerMask ground;

    private Camera mainCamera;
    private void Awake()
    {
        instance = this;
        mainCamera = Camera.main;
    }

    public bool isHoldable() => holdingCardan == null;

    public void HoldCardan(CardanFigurines cardan)
    {
        holdingCardan = cardan;
        holdingCardan.transform.SetParent(holdPoint);
        holdingCardan.transform.position = holdPoint.position;
    }

    private void Update()
    {
        if (holdingCardan == null)
            return;

        if (Input.GetKeyDown(KeyCode.E))
        {
            Physics.Raycast(new Ray(mainCamera.gameObject.transform.position, mainCamera.gameObject.transform.forward), out RaycastHit hit, placeDistance, ground);
            Debug.Log(hit.collider.name);
            Debug.Log(DunguenLevelManager.instance.GetDungeonLevelOnPoint(hit.point));
            if (hit.collider != null && DunguenLevelManager.instance.GetDungeonLevelOnPoint(hit.point) == holdingCardan.AllowedLevel)
            {
                PlaceCardon(hit.point);
            }
        }
    }

    private void PlaceCardon(Vector3 point)
    {
        holdingCardan.transform.SetParent(null);
        holdingCardan.transform.position = point;
        QuoteManager.instance.PlaceFigure(holdingCardan.type);
        holdingCardan.isPlaced = true;
        holdingCardan = null;
    }
}