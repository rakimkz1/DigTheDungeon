using UnityEngine;

public class Incubator : MonoBehaviour, IInteractable
{
    public GameObject[] cardonPrefabs;
    public Transform spawnPoint;
    public int[] cardonCosts;

    public void Interact()
    {
        int currentQuote = QuoteManager.instance.currentQuote;
        if (MoneyManager.instance.SpendCash(cardonCosts[currentQuote]))
        {
            SpawnCardonMonster(currentQuote);
        }
    }
    public void SpawnCardonMonster(int currentQuote)
    {
        GameObject cardon = Instantiate(cardonPrefabs[currentQuote], spawnPoint.position, Quaternion.identity);
    }
}