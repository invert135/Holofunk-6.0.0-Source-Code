using System;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace Fantasy.Game
{
	[Serializable]
	public class SongDifficulty
	{
		public bool hidden;

		public string name;

		public AssetReferenceT<TextAsset> chart;

		public string charter;

		public string displayName;

		public Color color;

		public SongDifficulty extra;
	}
}
