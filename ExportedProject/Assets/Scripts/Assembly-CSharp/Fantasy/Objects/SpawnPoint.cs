using Fantasy.Game;
using UnityEngine;

namespace Fantasy.Objects
{
	public class SpawnPoint : MonoBehaviour
	{
		private static Color playerColor;

		private static Color opponentColor;

		private static Color otherColor;

		public CharacterChartType ChartType;

		public int CharacterIndex;

		public bool Flip;

		private void OnDrawGizmos()
		{
		}
	}
}
