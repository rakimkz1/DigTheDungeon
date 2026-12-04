using DG.Tweening;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class AuctionSlots : MonoBehaviour
{
	public Transform[] slotTransform;

	public List<Slot> slots;
	public List<GameObject> slotObjects;

	public GameObject slotPrefab;

	public void AddSlot(Slot slot)
	{
		slots.Add(slot);
		AddObject();
	}

	public bool ReleaseLastSlot(Slot slot = null)
	{
		if (slots.Count < 1) return false;

		int ind = 0;

		if (slot != null)
		{
			ind = slots.IndexOf(slot);
		}
		ItemStorage.items[ind] = ItemType.Null;
		slots.RemoveAt(ind);
		RemoveLastObject();

		if (slots.Count < 1) return false;

		Move();

		return true;
	}

	public void AddObject()
	{
		for (int i = slotObjects.Count; i < 3 && i < slots.Count; i++)
		{
			var obj = Instantiate(slotPrefab, slotTransform[i].position, Quaternion.identity, slotTransform[i]);
			obj.GetComponent<Image>().sprite = slots[i].sprite;
			obj.transform.localPosition = Vector3.zero;
			slotObjects.Add(obj);
		}
	}

	public void RemoveLastObject()
	{
		if (slotObjects.Count == 0)
		{
			return;
		}

		var obj = slotObjects[0];

		slotObjects.RemoveAt(0);
		Destroy(obj);
	}

	public void Move()
	{
		if (slots.Count == 0) return;

		if (slots.Count >= 3)
		{
			var obj = Instantiate(slotPrefab, slotTransform[3].position, Quaternion.identity, transform);
			obj.GetComponent<Image>().sprite = slots[2].sprite;
			slotObjects.Add(obj);
		}

		for (int i = 0; i < slotObjects.Count; i++)
		{
			slotObjects[i].transform.DOMoveX(slotTransform[i].position.x, 0.8f).SetEase(Ease.InOutElastic);
		}	
	}
}
