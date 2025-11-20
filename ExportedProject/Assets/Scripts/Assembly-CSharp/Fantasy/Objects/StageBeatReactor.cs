using UnityEngine;

namespace Fantasy.Objects
{
	public class StageBeatReactor : MonoBehaviour
	{
		public string[] idleAnim;

		public int idleBeat;

		[SerializeField]
		private int lastBeat;

		private Animator animator;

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
