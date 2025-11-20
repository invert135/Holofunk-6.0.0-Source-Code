using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;

namespace Fantasy.UI
{
	public class GameNotification : SingletonMonoBehaviour<GameNotification>
	{
		[Header("Resources")]
		public GameObject NotificationPrefab;

		[Header("Parameters")]
		public int MaxNotifications;

		public float ShowTime;

		public float DisplayTime;

		public float HideTime;

		private Sequence tweenSequence;

		private void LateUpdate()
		{
		}

		public static void Create(string textID, Sprite icon, Dictionary<string, string> arguments = null)
		{
		}

		public static void Create(string title, string description, Sprite icon, Dictionary<string, string> arguments = null)
		{
		}

		public void CreateNotification(string title, string description, Sprite icon, Dictionary<string, string> arguments = null)
		{
		}
	}
}
