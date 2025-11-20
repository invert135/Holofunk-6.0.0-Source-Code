using System;
using UnityEngine;

namespace Fantasy.UI
{
	public class LoadingScreen : MonoBehaviour
	{
		public string NextScene;

		public Animator TransitionAnimator;

		public bool LoadComplete;

		public Action BeginLoadCallback;

		public Action CompletedLoadCallback;

		public static LoadingScreen CreateLoadingScreen(string name, string scene, Action loadCallback = null, Action completeCallback = null)
		{
			return null;
		}

		public static LoadingScreen CreateLoadingScreen(GameObject transition, string scene, Action loadCallback = null)
		{
			return null;
		}

		public void BeginLoad()
		{
		}

		private void Update()
		{
		}
	}
}
