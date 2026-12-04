using UnityEngine;

public class PlayerCardanPlacer : MonoBehaviour
{
    public float placeDistance;
    public static PlayerCardanPlacer instance;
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
    }

    private void Update()
    {
        if (holdingCardan == null)
            return;

        if (Input.GetKeyDown(KeyCode.E))
        {
            Physics.Raycast(new Ray(mainCamera.gameObject.transform.position, mainCamera.gameObject.transform.forward), out RaycastHit hit, placeDistance, ground);
            if (hit.collider != null && DunguenLevelManager.instance.GetDungeonLevelOnPoint(hit.point) == holdingCardan.AllowedLevel)
            {
                PlaceCardon(hit.point);
            }
        }
    }

    private void PlaceCardon(Vector3 point)
    {
        holdingCardan.transform.position = point;
        QuoteManager.instance.PlaceFigure(holdingCardan.type);
        holdingCardan.isPlaced = true;
        holdingCardan = null;
    }
}