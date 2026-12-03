using UnityEngine;

public class PlayerManager : MonoBehaviour
{
	public PlayerLocomotion Locomotion			// for easy access to bool onGround
	{
		get { return locomotion; }
		private set { locomotion = value; }
	}

	[SerializeField] private PlayerLocomotion locomotion;
	[SerializeField] private HeadSimulation headSimulation;
	[SerializeField] private PlayerInteraction interaction;

	[Header("Links")]				// links that need for other classes 
	public Rigidbody rigidbody;
	public Transform head;
	public Transform cameraPivot;


	public bool isPause = false;

	private void Start()
	{
		locomotion.Init(this);
		headSimulation.Init(this);
		//interaction.Init(cameraPivot);

		Cursor.lockState = CursorLockMode.Locked;
	}

	private void Update()
	{
		if (isPause) { return; }

		locomotion.Update();
		//interaction.Update();
		headSimulation.Update();
	}

	private void FixedUpdate()
	{
		locomotion.FixedUpdate();
	}

	private void OnDrawGizmos()
	{
		headSimulation.OnGizmos(head);
	}


	[ContextMenu("Get100Money")]
	public void Get100Money()
	{
		//Wallet.Add(100);
	}

}
