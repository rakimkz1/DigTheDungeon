using UnityEngine;
using System.Collections.Generic;
using System;
using Cysharp.Threading.Tasks;

public class CharacterMonologue : MonoBehaviour
{
	[Header("Monologue")]
	[SerializeField] private GameObject monologueObject;

	[Header("Audio")]
	[SerializeField] private AudioSource audioSource;
	[SerializeField] private List<AudioClip> audioClips = new List<AudioClip>();

	public void ShowMonologue()
	{
		//monologueObject.SetActive(true);
	}

	public void HideMonologue()
	{
		//monologueObject.SetActive(false);
	}

	public async UniTask PlayAudio(int index, Action ExecuteAfterAudio = null)
	{
		if (index < 0 || index >= audioClips.Count)
		{
			Debug.LogWarning($"Invalid audio index: {index}", this);
			return;
		}

		AudioClip clip = audioClips[index];

		if (clip == null || audioSource == null)
			return;

		audioSource.clip = clip;
		audioSource.Play();

		await UniTask.WaitWhile(() => audioSource.isPlaying);

		ExecuteAfterAudio?.Invoke();
	}

	public void StopAudio()
	{
		audioSource.Stop();
	}

	public void PlayMonologue(int index)
	{
		ShowMonologue();
		PlayAudio(index);
	}

	public void StopMonologue()
	{
		StopAudio();
		HideMonologue();
	}
}
