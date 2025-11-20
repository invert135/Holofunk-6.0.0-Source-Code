using DG.Tweening;
using Fantasy.Menus.Options;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Fantasy.Menus
{
	public class PauseMenu : MenuSelector
	{
		[Header("Status")]
		public bool AllowPause;

		[Header("Pause Menu")]
		public AudioClip PauseSound;

		public OptionsMenu OptionsMenu;

		[Header("Pause Music")]
		public AudioSource PauseMusicSource;

		public AudioClip PauseMusic;

		public AudioClip PauseMusicFoob;

		private Tween PauseTween;

		private InputAction pauseButton;

		protected override void Awake()
		{
		}

		protected override void Start()
		{
		}

		private void PauseButton(InputAction.CallbackContext obj)
		{
		}

		public void Up()
		{
		}

		public void Down()
		{
		}

		public void Confirm()
		{
		}

		public void Back()
		{
		}

		private void EndMusic()
		{
		}

		private void FinishInitAnim()
		{
		}

		private void StartInitAnim()
		{
		}

		private void EndExitAnim()
		{
		}
	}
}
