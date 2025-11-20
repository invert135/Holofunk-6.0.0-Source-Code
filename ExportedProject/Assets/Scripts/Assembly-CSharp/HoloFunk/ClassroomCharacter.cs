using System;
using System.Collections.Generic;
using Cinemachine;
using UnityEngine;

namespace HoloFunk
{
	public class ClassroomCharacter : MonoBehaviour
	{
		public static List<ClassroomCharacter> CharactersWent;

		private static string[] exceptions;

		[Range(0f, 1f)]
		public float Chance;

		public int Beat;

		public bool Moving;

		public float MinSpeed;

		public float MaxSpeed;

		public float BobDistance;

		public float BobSpeed;

		public CinemachinePath Path;

		public float Lockout;

		private float lockoutTimer;

		[NonSerialized]
		public float time;

		[NonSerialized]
		public float speed;

		private bool bobbing;

		private int lastBeat;

		private void Update()
		{
		}

		private bool IsListCompleted()
		{
			return false;
		}
	}
}
