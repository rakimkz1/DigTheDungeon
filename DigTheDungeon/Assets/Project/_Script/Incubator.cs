using Cysharp.Threading.Tasks;
using UnityEngine;

public class Incubator : MonoBehaviour, IInteractable
{
    public GameObject[] cardonPrefabs;
    public Transform spawnPoint;
    public int[] cardonCosts;
    public int[] cardonWaits;

    private bool isSpawning = false;

    public void Interact()
    {
        int currentQuote = QuoteManager.instance.currentQuote;
        if (!isSpawning && MoneyManager.instance.SpendCash(cardonCosts[currentQuote]))
        {
            SpawnCardonMonster(currentQuote);
        }
    }
    public async UniTask SpawnCardonMonster(int currentQuote)
    {
		isSpawning = true;

        await UniTask.WaitForSeconds(cardonWaits[currentQuote]);

		GameObject cardon = Instantiate(cardonPrefabs[currentQuote], spawnPoint.position, Quaternion.identity);

        PlotMachine.Instance.SendKey("Monster");
        isSpawning = false;
    }
}