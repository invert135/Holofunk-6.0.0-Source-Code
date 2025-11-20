using UnityEngine;
using UnityEngine.EventSystems;

namespace Fantasy.Objects
{
	[RequireComponent(typeof(Animator))]
	public class Fumo : MonoBehaviour, IPointerDownHandler, IEventSystemHandler, IPointerUpHandler, IPointerMoveHandler
	{
		public enum FumoState
		{
			Alive = 0,
			DeadFirstFrame = 1,
			Dead = 2
		}

		public AudioClip[] SpawnSounds;

		public AudioClip[] ExplodeSounds;

		public FumoState State;

		[HideInInspector]
		public bool DisableSpawnEffects;

		private Animator animator;

		private Vector2 mousePos;

		private Vector2 lastMousePos;

		private bool grabbed;

		private void Start()
		{
		}

		public void Explode(float volume = 1f)
		{
		}

		public void OnPointerDown(PointerEventData eventData)
		{
		}

		public void OnPointerUp(PointerEventData eventData)
		{
		}

		public void OnPointerMove(PointerEventData eventData)
		{
		}

		private void Update()
		{
		}
	}
}
