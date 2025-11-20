using System;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using Fantasy.Objects;
using Fantasy.Scripts;
using Fantasy.UI;
using UnityEngine;
using UnityEngine.UI;

namespace Fantasy.API
{
	public static class ScriptUtil
	{
		public static T LoadSongResource<T>(string name) where T : UnityEngine.Object
		{
			return null;
		}

		public static T LoadCommonResource<T>(string name) where T : UnityEngine.Object
		{
			return null;
		}

		internal static T LoadResource<T>(string path) where T : UnityEngine.Object
		{
			return null;
		}

		public static void SetCameraFocus(int focusPoint)
		{
		}

		public static void CameraFocusOnPoint(Vector3 position)
		{
		}

		public static Character[] GetAllActiveCharacters(ChartController chart)
		{
			return null;
		}

		public static Character SwitchCharacter(ChartController chart, int idx, string newChar)
		{
			return null;
		}

		public static void PlayCharacterAnim(int chart, string anim, int character = -1)
		{
		}

		public static void PlayCharacterAnim(ChartController chart, string anim, int character = -1)
		{
		}

		public static TweenerCore<Vector2, Vector2, VectorOptions> TweenCameraPos(CameraScript camera, int index, float duration, Ease ease = Ease.Linear, Action onComplete = null)
		{
			return null;
		}

		public static TweenerCore<Vector2, Vector2, VectorOptions> TweenCameraPos(CameraScript camera, Vector2 pos, float duration, Ease ease = Ease.Linear, Action onComplete = null)
		{
			return null;
		}

		public static TweenerCore<float, float, FloatOptions> TweenCameraZ(CameraScript camera, float z, float duration, Ease ease = Ease.Linear, Action onComplete = null)
		{
			return null;
		}

		public static Countdown CustomCountdown(Countdown source, bool fadeSprites = true, Action<int, Sprite, AudioClip> secondCallback = null)
		{
			return null;
		}

		public static Image CreateColorOverlay(string name, RectTransform parent, Color color)
		{
			return null;
		}
	}
}
