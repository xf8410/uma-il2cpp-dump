public class RaceUICharacterIcon : MonoBehaviour
{
	private const float SINGLE_MODE_TYPE_ICON_ANCHOR_POS_Y = 76f;

	private const float HIDE_ANCHOR_X = -50f;

	private const float HIDE_ANCHOR_Y = -50f;

	private const float FADE_IN_TARGET_ALPHA = 1f;

	private const float FADE_OUT_TARGET_ALPHA = 0f;

	private const Ease SHOW_EASE_TYPE = default(Ease);

	private const Ease HIDE_EASE_TYPE = default(Ease);

	private const float CHARA_BUTTON_SLIDE_IN_DURATION = 0.2f;

	private const SizeType CHARA_BUTTON_SIZE_PORTRAIT = default(SizeType);

	private const SizeType CHARA_BUTTON_SIZE_LANDSCAPE = default(SizeType);

	private const SizeType SUPPORT_CARD_ICON_SIZE_PORTRAIT = default(SizeType);

	private const SizeType SUPPORT_CARD_ICON_SIZE_LANDSCAPE = default(SizeType);

	private const string CONSERVE_POWER_FLASH_ACTIVATE_IN_LABEL = "active_in";

	private CharacterButton _characterButton;

	private bool _isLandscape;

	private bool <IsShownCharacterIcon>k__BackingField;

	private FlashPlayer _conservePowerFlashPlayer;

	private RectTransform _cachedCharaButtonRect;

	private Vector2 _charaButtonDefaultPos;

	private Sequence _charaButtonSeq;

	private int _index;

	private RaceType _raceType;

	private CanvasGroup _conservePowerFlashToUGUICanvasGroup;

	[SpecialName]
	public extern bool get_IsShownCharacterIcon();

	[SpecialName]
	private extern void set_IsShownCharacterIcon(bool value);

	[SpecialName]
	public extern Vector3 get_CharaIconWorldPos();

	public extern void Setup(IHorseRaceInfo targetRaceInfo, RaceType raceType, bool isMultiDisplayTarget, GameObject conservePowerFlashPrefab);

	private extern void SetupConservePowerFlash(GameObject conservePowerFlashPrefab);

	private extern void InitCharaIcon(int charaId, int dressId, int talentLevel, FinalTrainingRank trainingRank, bool isMob);

	public extern void PlayReleaseConservePowerFlash();

	public extern void PauseConservePowerFlash();

	public extern void ResumeConservePowerFlash();

	public extern void ShowCharaIcon();

	public extern void HideCharaIcon();

	private extern void SetupSingleModeSupCardCharacterIcon(int charaId, CharacterButtonInfo buttonInfo);

	private extern void SlideInCharacterIcon();

	private extern void PreSetupCharaButtonAnimation();

	public extern void UpdateCurrentDisplayTarget(IHorseRaceInfo targetRaceInfo);

	public extern RaceUICharacterIcon();
}

