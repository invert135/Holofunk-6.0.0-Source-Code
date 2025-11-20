using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace Fantasy.UI
{
	public class ScorePanel : MonoBehaviour
	{
		[Header("Score Objects")]
		public TextMeshProUGUI score;

		public TextMeshProUGUI accuracy;

		public TextMeshProUGUI misses;

		public TextMeshProUGUI rank;

		[Header("Score Combined Options")]
		public TextMeshProUGUI combined;

		public List<ScoreLabelOptions> CombinationOrder;

		[Header("Prefixes")]
		public string ScorePrefix;

		public string AccuracyPrefix;

		public string MissesPrefix;

		public string RankPrefix;

		[Header("Suffixes")]
		public string ScoreSuffix;

		public string AccuracySuffix;

		public string MissesSuffix;

		public string RankSuffix;

		private int lastScore;

		private void Update()
		{
		}
	}
}
