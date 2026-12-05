using Cysharp.Threading.Tasks;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class Incubator : MonoBehaviour, IInteractable
{
    public GameObject[] cardonPrefabs;
    public Transform spawnPoint;
    public int[] cardonCosts;
    public int[] cardonWaits;

    public Image Circle;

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

        Circle.DOFillAmount(1, cardonWaits[currentQuote]);

		await UniTask.WaitForSeconds(cardonWaits[currentQuote]);

		Circle.DOFillAmount(0, 0.9f);

		GameObject cardon = Instantiate(cardonPrefabs[currentQuote], spawnPoint.position, Quaternion.identity);

        PlotMachine.Instance.SendKey("Monster");
        isSpawning = false;
    }
}