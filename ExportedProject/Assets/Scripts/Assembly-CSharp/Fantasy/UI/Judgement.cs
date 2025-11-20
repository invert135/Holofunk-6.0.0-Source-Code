using Fantasy.Data;
using UnityEngine;
using UnityEngine.Events;

namespace Fantasy.UI
{
	public class Judgement : MonoBehaviour
	{
		public JudgementAnimType AnimationType;

		public UnityEvent OnFixedUpdate;

		private UnityEvent OnDestroyEvent;

		private Animator animator;

		private static GameObject reference;

		private void Start()
		{
		}

		private void FixedUpdate()
		{
		}

		public void PlayJudgementAnim(NoteHitType hit)
		{
		}

		public void NormalAnim(NoteHitType hit)
		{
		}

		private void FNFAnim(NoteHitType hit)
		{
		}

		private void OnDestroy()
		{
		}

		private void OnDestroyMain()
		{
		}
	}
}
