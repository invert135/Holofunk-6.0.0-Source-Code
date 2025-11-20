using System;
using UnityEngine;

namespace Fantasy.Data
{
	[Serializable]
	public class SaveData
	{
		public static string[] DefaultKeybinds;

		public static string[] DefaultGamepad;

		public static string[] DefaultResetBinds;

		public static string DefaultMute;

		public static string DefaultVolumeUp;

		public static string DefaultVolumeDown;

		public static SaveData Data;

		public uint Version;

		public Vector2Int Resolution;

		public FullScreenMode FullscreenMode;

		public int FPS;

		public bool VSync;

		public float RenderScale;

		public FilterMode RenderFilter;

		public float Contrast;

		public float UnderlayAlpha;

		public bool ShowFPS;

		public bool ShowRAM;

		public string Noteskin;

		public string Language;

		public int AntialiasingLevel;

		public bool MipmapsEnabled;

		public float ScrollSpeed;

		public float Offset;

		public float VisualOffset;

		public bool ReducedMotion;

		public bool FlashingLights;

		public bool Downscroll;

		public bool Middlescroll;

		public bool Modcharts;

		public bool Botplay;

		public bool Mute;

		public float MasterVolume;

		public float MusicVolume;

		public float SoundVolume;

		public float HitSoundVolume;

		public string[] Keybinds;

		public string[] Gamepad;

		public string[] ResetBinds;

		public string[] MuteKeys;

		public string[] VolumeUpKeys;

		public string[] VolumeDownKeys;

		public int Character;

		public bool PlayOpponent;

		public bool DiscordRPC;

		[NonSerialized]
		public ModifierSettings Modifiers;

		public static string FilePath => null;

		public ScoreDictionary ChartScores => null;

		public GameFlags Flags => null;

		public static SaveData FromFile()
		{
			return null;
		}

		public void Save()
		{
		}

		public void UpdateAudioSettings()
		{
		}

		public void UpdateDisplaySettings()
		{
		}

		public void UpdateLanguageSettings()
		{
		}
	}
}
