using System;
using System.Collections.Generic;
using UnityEngine;

namespace Fantasy
{
	[Serializable]
	public class SerializableDictionary<TKey, TValue> : Dictionary<TKey, TValue>, ISerializationCallbackReceiver
	{
		[Serializable]
		private struct SerializedPair
		{
			public TKey key;

			public TValue value;
		}

		[SerializeField]
		private List<SerializedPair> _data;

		public void OnAfterDeserialize()
		{
		}

		public void OnBeforeSerialize()
		{
		}
	}
}
