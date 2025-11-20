using System.Collections.Generic;
using Fantasy.UI;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace Fantasy
{
	public static class Util
	{
		public static string LineBreakCharacter;

		public static bool FloatEqual(float a, float b, float tolerance)
		{
			return false;
		}

		public static bool RandomBool(float chance)
		{
			return false;
		}

		public static string ArrayToString<T>(T[] array)
		{
			return null;
		}

		public static string ArrayToString<T>(List<T> array)
		{
			return null;
		}

		public static string DictionaryToString<K, T>(Dictionary<K, T> dictionary)
		{
			return null;
		}

		public static LoadingScreen LoadSongSingle(string name, string difficulty)
		{
			return null;
		}

		public static float MeasureToMs(float measure, float bpm, float beats)
		{
			return 0f;
		}

		public static float MeasureToBeats(float measure)
		{
			return 0f;
		}

		public static float MeasureToSteps(float measure)
		{
			return 0f;
		}

		public static float BeatsToSteps(float beats)
		{
			return 0f;
		}

		public static float Remap(float value, float min1, float max1, float min2, float max2)
		{
			return 0f;
		}

		public static float Lerp(float start, float end, float time)
		{
			return 0f;
		}

		public static Vector3 Lerp(Vector3 start, Vector3 end, float time)
		{
			return default(Vector3);
		}

		public static Vector2 Lerp(Vector2 start, Vector2 end, float time)
		{
			return default(Vector2);
		}

		public static void SetPivot(this RectTransform rectTransform, Vector2 pivot)
		{
		}

		public static bool AddressableAssetExists(object key)
		{
			return false;
		}

		public static bool HasState(this Animator animator, int layerIndex, string name)
		{
			return false;
		}

		public static Bounds GetBounds(this GameObject obj)
		{
			return default(Bounds);
		}

		public static void Copy(this MonoBehaviour target, MonoBehaviour source)
		{
		}

		public static T GetAsset<T>(this AssetReference assetRef) where T : Object
		{
			return null;
		}
	}
}
