using UnityEngine;

public class CardanFigurines : MonoBehaviour, IInteractable
{
    public CardanFigurType type;
    public int AllowedLevel;
    internal bool isPlaced;

    private Collider colider;

    private void Start()
    {
        colider = GetComponent<Collider>();
    }
    public void Interact()
    {
        PlayerCardanPlacer.instance.HoldCardan(this);
        colider.isTrigger = true;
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