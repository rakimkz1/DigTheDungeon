using UnityEngine;

public class Artefact : MonoBehaviour, IInteractable
{
    public Transform[] points;
    public float cost;
    public float carveThroushold;
    public ItemType itemType;

    public void Interact()
    {
        if (CheckThrousHold() && !PlayerInventary.instance.IsFull())
        {
            PlayerInventary.instance.AddItem(itemType);
            RemoveArtefact();
        }
    }
    private void RemoveArtefact()
    {
        ArtefactGenerateManager.instance.ArtefactsPosition.Remove(transform);
        Destroy(gameObject);
    }

    private bool CheckThrousHold()
    {
        int count = 0;
        if (points.Length == 0)
            return true;
        for(int i = 0; i < points.Length; i++)
        {
            if (!GroundView.Instance.IsPosInGround(points[i].position))
                count++;
        }
        if (count / points.Length >= carveThroushold)
            return true;
        return false;
    }
}