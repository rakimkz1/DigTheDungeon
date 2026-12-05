using Assets.Scripts;
using UnityEngine;

public class Artefact : MonoBehaviour, IInteractable
{
    public Transform[] points;
    public float cost;
    public float carveThroushold;
    public ItemType itemType;

    public AudioData pickUpSound;
    public string PlotKey;

    public void Interact()
    {
        if (CheckThrousHold() && !PlayerInventary.instance.IsFull())
        {
            if (NoSellableObject()) { return; }

            PlayerInventary.instance.AddItem(itemType);
            RemoveArtefact();
        }
    }
    private void RemoveArtefact()
    {
        AudioManager.instance.PlayOneShoot(pickUpSound);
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
            {
                Debug.DrawRay(points[i].position, Vector3.up * 10f, Color.green, 3f);
                count++;
            }
            else
            {
                Debug.DrawRay(points[i].position, Vector3.up * 10f, Color.red, 3f);
            }
        }
        if (count / points.Length >= carveThroushold)
            return true;
        return false;
    }

    private bool NoSellableObject()
    {
        if (itemType == ItemType.NoSellableItem)
        {
			PlotMachine.Instance.SendKey(PlotKey);
			Destroy(gameObject);
            return true;
		}

		PlotMachine.Instance.SendKey("GetThing");
		return false;
	}
}