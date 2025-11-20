using Cinemachine;
using Fantasy.Data;
using Fantasy.Scripts;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace Fantasy.UI
{
	public class HealthBar : InputHandler
	{
		[Header("Health Bar")]
		public bool StaticColors;

		public Image Bar;

		public Image HealthLossBar;

		public Image HealthExtension;

		public float BarMaxHealth;

		public CinemachinePath HealthBarPath;

		public CinemachinePath ExtensionPath;

		[Header("Pulse")]
		public Sprite PulseSprite;

		public GameObject PulseRoot;

		public float PulseEndScale;

		public float PulseDuration;

		public float DamagePulseLockout;

		private float damagePulseTimer;

		[Header("Icons")]
		public CinemachinePath IconPath;

		public RectTransform IconLocator;

		public CharacterIcon playerIcon;

		public CharacterIcon opponentIcon;

		public int IconBeat;

		public bool ForceLosing;

		public bool ForceWinning;

		[SerializeField]
		private int lastBeat;

		[SerializeField]
		private float lastHealth;

		public UnityEvent BeatFunction;

		private Material material;

		private Material lossMaterial;

		public Color PlayerColor
		{
			get
			{
				return default(Color);
			}
			set
			{
			}
		}

		public Color OpponentColor
		{
			get
			{
				return default(Color);
			}
			set
			{
			}
		}

		public void Start()
		{
		}

		private void Awake()
		{
		}

		private void iconToggle_pressed(InputAction.CallbackContext obj)
		{
		}

		private void Update()
		{
		}

		public void Bounce()
		{
		}

		public void SetPlayerColor(Color color)
		{
		}

		public void SetPlayerIcon(CharacterIconSet iconSet, CharacterIconSet altIconSet = null)
		{
		}

		public void SetOpponentColor(Color color)
		{
		}

		public void SetOpponentIcon(CharacterIconSet iconSet, CharacterIconSet altIconSet = null)
		{
		}

		public void Pulse(Color color)
		{
		}
	}
}
