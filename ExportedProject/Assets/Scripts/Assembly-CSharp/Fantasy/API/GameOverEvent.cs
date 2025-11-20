using Fantasy.Scripts;
using UnityEngine;

namespace Fantasy.API
{
	public abstract class GameOverEvent : MonoBehaviour
	{
		protected GameOverScript gameOverScript;

		private void Start()
		{
		}

		public abstract void OnDeath();

		public abstract void OnLoadMusic();
	}
}
