using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Fantasy.Menus.Options;
using Fantasy.Objects;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using UnityEngine.Video;

namespace Fantasy.Menus
{
	public class MainMenu : MenuSelector
	{
		[CompilerGenerated]
		private sealed class _003CPlayVideo_003Ed__27 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public MainMenu _003C_003E4__this;

			public VideoClip clip;

			object IEnumerator<object>.Current
			{
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			[DebuggerHidden]
			public _003CPlayVideo_003Ed__27(int _003C_003E1__state)
			{
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			private bool MoveNext()
			{
				return false;
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
			}
		}

		private static readonly string[] InstantPasswords;

		private static readonly Dictionary<string, Action<MainMenu>> Passwords;

		[Header("Main Menu")]
		public RectTransform PasswordMenuObject;

		public TextMeshProUGUI PasswordTitle;

		public TMP_InputField PasswordField;

		public ResourceDatabase PasswordResources;

		public VideoPlayer PasswordVideoPlayer;

		public RawImage PasswordVideoTexture;

		[SerializeField]
		private bool passwordMenu;

		[SerializeField]
		private float targetCameraY;

		[SerializeField]
		private float cameraSpeed;

		public MenuObject[] FubukiOptions;

		public OptionsMenu OptionsMenu;

		private Camera mainCamera;

		protected override void Awake()
		{
		}

		protected override void Start()
		{
		}

		private void FixedUpdate()
		{
		}

		private void Update()
		{
		}

		public void GoToSwitchBuild()
		{
		}

		public void Up()
		{
		}

		public void Down()
		{
		}

		public void Select()
		{
		}

		public void Back()
		{
		}

		public void PasswordPressed(InputAction.CallbackContext obj)
		{
		}

		public void FinishInitAnim()
		{
		}

		public override void UpdateSelection()
		{
		}

		public void ExitGame()
		{
		}

		[IteratorStateMachine(typeof(_003CPlayVideo_003Ed__27))]
		public IEnumerator PlayVideo(VideoClip clip)
		{
			return null;
		}
	}
}
