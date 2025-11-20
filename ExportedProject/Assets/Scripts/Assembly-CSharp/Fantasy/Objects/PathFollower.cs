using Cinemachine;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using UnityEngine;

namespace Fantasy.Objects
{
	public class PathFollower : MonoBehaviour
	{
		public float Position;

		public float Duration;

		public Ease Ease;

		public CinemachinePath Path;

		private TweenerCore<float, float, FloatOptions> tween;

		public bool Play(bool force = false)
		{
			return false;
		}
	}
}
