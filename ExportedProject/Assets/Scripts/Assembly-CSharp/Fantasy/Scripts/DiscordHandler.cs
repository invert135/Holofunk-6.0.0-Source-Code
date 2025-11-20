using Discord;
using UnityEngine;

namespace Fantasy.Scripts
{
	public class DiscordHandler : SingletonMonoBehaviour<DiscordHandler>
	{
		private global::Discord.Discord discord;

		[Header("Status")]
		[SerializeField]
		private bool discordEnabled;

		[Header("Options")]
		public string State;

		public string Details;

		public string SmallImage;

		public string SmallText;

		public long StartTimestamp;

		public long EndTimestamp;

		private static long CLIENT_ID => 0L;

		public bool IsEnabled => false;

		private void Awake()
		{
		}

		private void Update()
		{
		}

		public void EnableDiscord()
		{
		}

		public void DisableDiscord()
		{
		}

		public void Reset()
		{
		}

		private void OnApplicationQuit()
		{
		}
	}
}
