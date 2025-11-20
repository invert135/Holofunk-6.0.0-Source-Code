using System;
using UnityEngine;

namespace Fantasy.Scripts
{
	[RequireComponent(typeof(AudioSource))]
	public class AudioClipPlayer : MonoBehaviour
	{
		public AudioClip audioClip;

		public bool destroyOnComplete;

		private AudioSource source;

		[NonSerialized]
		public Action EndCallback;

		public static AudioSource PlayAudioClip(AudioClip clip, bool destroy = true, Action callback = null)
		{
			return null;
		}

		private void Start()
		{
		}

		private void Update()
		{
		}
	}
}
