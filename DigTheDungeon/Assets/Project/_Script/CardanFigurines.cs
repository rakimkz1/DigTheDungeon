using UnityEngine;

public class CardanFigurines : MonoBehaviour, IInteractable
{
    public CardanFigurType type;
    public int AllowedLevel;
    internal bool isPlaced;

    private Rigidbody _rb;
    private Collider colider;

    private void Start()
    {
        colider = GetComponent<Collider>();
        _rb = GetComponent<Rigidbody>();
    }
    public void Interact()
    {
        if (!PlayerCardanPlacer.instance.isHoldable())
            return;

        PlayerCardanPlacer.instance.HoldCardan(this);
        colider.isTrigger = true;
        _rb.isKinematic = true;
    }
}
public enum CardanFigurType
{
    Goblin,
    Org,
    Dragon,
    Lich,
    Princess
}