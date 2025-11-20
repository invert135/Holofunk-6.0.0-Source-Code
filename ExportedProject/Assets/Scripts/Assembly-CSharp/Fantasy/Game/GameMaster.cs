using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Fantasy.Data;
using Fantasy.Objects;
using Fantasy.UI;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Video;

namespace Fantasy.Game
{
	public class GameMaster : SingletonMonoBehaviour<GameMaster>
	{
		public class SongLoadContext
		{
			public string Name;

			public string Difficulty;
		}

		[CompilerGenerated]
		private sealed class _003CStartSong_003Ed__105 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public GameMaster _003C_003E4__this;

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
			public _003CStartSong_003Ed__105(int _003C_003E1__state)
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

		[CompilerGenerated]
		private sealed class _003CEndSong_003Ed__106 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public GameMaster _003C_003E4__this;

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
			public _003CEndSong_003Ed__106(int _003C_003E1__state)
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

		public static bool LoadSongFromEditor;

		public static SongLoadContext LoadContext;

		[Header("References")]
		public Canvas MainCanvas;

		public GameObject UIRoot;

		public GameObject ChartManagers;

		public AudioClip HitSound;

		public Countdown Countdown;

		public TextMeshProUGUI SongInfo;

		public Animator SkipIntro;

		private VideoPlayer Video;

		[Header("Loading from Editor")]
		[SerializeField]
		private string chartName;

		[SerializeField]
		private string difficulty;

		public bool botPlay;

		public string uiStyle;

		[Header("Status")]
		public bool Paused;

		public bool SongCompleted;

		public bool SongStarted;

		public bool ReadyToStart;

		public bool ReadyToEnd;

		public float SkipTimestamp;

		public bool HiddenSkip;

		[Header("Game Data")]
		public CharacterDatabase CharacterInfo;

		public SongMeta Metadata;

		public Chart Chart;

		public string SongName;

		public string ChartName;

		public bool PlayOpponent;

		public AudioSource Instrumental;

		public AudioSource Vocals;

		public int CameraFocus;

		public float BPM;

		public int BPMIndex;

		public float Health;

		public float MaxHealth;

		public List<string> EnabledModifiers;

		public int PerfectHits;

		public int GreatHits;

		public int GoodHits;

		public int BadHits;

		public int Misses;

		public int Combo;

		public int HighestCombo;

		public int MissStreak;

		public int NoteCount;

		public List<ChartController> ChartControllers;

		public UnityEvent BeforeSongStart;

		public UnityEvent AfterEndSong;

		public static string EndingScene;

		public static bool TelosXX;

		public static bool Jonah;

		public static int _308NegraArroyoLaneAlbequerueNewMexico;

		public float TimeOffset;

		private double relativeStartTime;

		private double relatimeTimeOffset;

		private float _lastTime;

		private float _delta;

		private float _time;

		private float cachedStep;

		private float cachedStepTime;

		private float cachedBeat;

		private float cachedBeatTime;

		private float cachedMeasure;

		private float cachedMeasureTime;

		public ScoreRank Rank => default(ScoreRank);

		public float NoteValue => 0f;

		public int HitNotes => 0;

		public float Accuracy => 0f;

		public float Score => 0f;

		public ClearType ClearType => default(ClearType);

		public float ScrollSpeed => 0f;

		public float RawTime => 0f;

		public float UncorrectedTime => 0f;

		public float Time
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public float Step => 0f;

		public float Beat => 0f;

		public float Measure => 0f;

		private void Awake()
		{
		}

		private void Start()
		{
		}

		private void UpdateRPC(bool paused = false)
		{
		}

		public void OnOptionsUpdate(bool changedScroll)
		{
		}

		public bool ChangeUI(string uiStyle)
		{
			return false;
		}

		public void ResetRelativeTime()
		{
		}

		private void Update()
		{
		}

		public void LoadSong()
		{
		}

		public void LoadSong(SongLoadContext ctx)
		{
		}

		public void LoadSong(string name, string difficulty)
		{
		}

		public void LoadAudio(string ext)
		{
		}

		public void PauseSong()
		{
		}

		public void UnpauseSong()
		{
		}

		public void StartModifier(string modName)
		{
		}

		[IteratorStateMachine(typeof(_003CStartSong_003Ed__105))]
		public IEnumerator StartSong()
		{
			return null;
		}

		[IteratorStateMachine(typeof(_003CEndSong_003Ed__106))]
		public IEnumerator EndSong()
		{
			return null;
		}

		public void ExitGame()
		{
		}

		public void Reset()
		{
		}
	}
}
