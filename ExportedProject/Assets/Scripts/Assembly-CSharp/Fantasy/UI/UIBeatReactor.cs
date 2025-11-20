using UnityEngine;

namespace Fantasy.UI
{
	public class UIBeatReactor : MonoBehaviour
	{
		public AudioSource audioSource;

		public float BPM;

		public string[] idleAnim;

		public int idleBeat;

		[SerializeField]
		private int idleIndex;

		[SerializeField]
		private int lastBeat;

		private Animator animator;

		private float Time => 0f;

		private float Step => 0f;

		private float Beat => 0f;

		private void Start()
		{
		}

		private void Update()
		{
		}

		public void PlayIdleAnim()
		{
		}
	}
}
