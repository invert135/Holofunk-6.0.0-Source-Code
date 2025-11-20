using TMPro;
using Unity.Profiling;
using UnityEngine;

namespace Fantasy.UI
{
	public class FPSDisplay : MonoBehaviour
	{
		public bool ShowFPS;

		public TextMeshProUGUI FPSCounter;

		public bool ShowRAM;

		public TextMeshProUGUI RAMCounter;

		public bool ShowVRAM;

		public TextMeshProUGUI VRAMCounter;

		private ProfilerRecorder gfxUsedMem;

		private ProfilerRecorder usedMem;

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}

		private void Update()
		{
		}

		private string ConvertToMemoryFormat(long mem)
		{
			return null;
		}

		public void UpdateVisibility()
		{
		}
	}
}
