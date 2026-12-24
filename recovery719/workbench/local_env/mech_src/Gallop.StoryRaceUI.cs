public class StoryRaceUI : MonoBehaviour, IRaceUI
{
	private const int PORTRAIT_INDEX = 0;

	private const int LANDSCAPE_INDEX = 1;

	private const string PAUSE_ICON = "utx_ico_movie_pause_00";

	private const string RESUME_ICON = "utx_ico_movie_play_00";

	private PortraitUIBase _portraitObject;

	private GameObject _landscapeObject;

	private GameObject _uiParentObject;

	private RectTransform[] _3dViewportRectTransformArray;

	private ButtonCommon[] _pauseButtonArray;

	private ButtonCommon[] _menuButtonArray;

	private ButtonCommon[] _photoButton;

	private ImageCommon[] _menuOnIconArray;

	private ImageCommon[] _menuOffIconArray;

	private RectTransform _menuDrawerPortrait;

	private RectTransform _menuDrawerLandscape;

	private ButtonCommon[] _skipButtonArray;

	private ButtonCommon[] _markButtonArray;

	private GameObject[] _markButtonObjectArray;

	private ButtonCommon[] _rotationButtonArray;

	private ButtonCommon[] _logButtonArray;

	private ButtonCommon _uiDisableButton;

	private GameObject[] _episordTextObjectArray;

	private TextCommon[] _episordText0Array;

	private TextCommon[] _episordText1Array;

	private Dictionary<int, RubyBlockData> _rubyTextDict;

	private ImageCommon[] _playPauseIconArray;

	private TweenAnimationTimelineComponent[] _playPauseIconAnimeArray;

	private StoryRacePortraitTextController _textControllerPortrait;

	private TextCommon _calcTextLabel;

	private readonly List<StoryLogInfo> _logInfoList;

	private bool _isPauseBeforeLog;

	private RectTransform _contentsRoot;

	private GameObject _maskObject;

	private TextCommon _textRotatePortrait;

	private TextCommon _textRotateLandscape;

	private ImageCommon[] _choiceMaskImageArray;

	private RectTransform[] _choiceAttachNodeArray;

	private GameObject _choiceMaskLogObject;

	private bool _checkError;

	private bool _isPhotoCheckAwake;

	[SpecialName]
	public extern bool get_IsLandscape();

	public extern void SetRaceUIActive(bool isActive);

	public extern void SetOrientation(ScreenOrientation orientation);

	public extern void SetupUI(RaceLoaderManager raceLoader, ReserveData cutInReserve, RaceType raceType);

	public extern void OnLoadEnd(Transform raceMainView);

	public extern void OnFinalizeView();

	public extern void StartWarmUp();

	public extern void EndWarmUp();

	public extern void OnPushPauseButton();

	public extern void SetVisibleMiniMap(bool isVisible);

	public extern bool IsVisibleMiniMap();

	public extern void SetVisibleRank(bool isVisible);

	public extern bool IsVisibleRank();

	public extern bool IsShownCharacterIcon();

	public extern void SetVisibleJikkyouWindow(bool isEnable);

	public extern bool IsVisibleJikkyouWindow();

	public extern void SetVisibleSkipButton(bool isEnabled);

	public extern bool IsVisibleSkipButton();

	public extern void SetEnableSkipButton(bool isEnabled);

	public extern bool IsPlayingSkip();

	public extern bool IsPlayingSkipFadeCompleted();

	public extern void SetVisiblePauseButton(bool isEnabled);

	public extern void SetInteractablePauseButton(bool isInteractable);

	public extern bool IsVisibleFastForwardButton();

	public extern void SetVisibleFastForwardButton(bool isEnabled);

	public extern bool IsVisibleCameraButton();

	public extern void SetVisibleCameraButton(bool isVisible);

	public extern void SetInteractableCameraButton(bool isInteractable);

	public extern void SetVisiblePhotoButton(bool isVisible);

	public extern void SetEnable_ChangeMarkerVisibleButton(bool enable);

	public extern void SetMarkerVisible(bool visible);

	public extern void PlaySkip(System.Action onEnd);

	public extern void PlaySSRSkillActivateFlash(System.Action onStartFadeOut);

	public extern void StopSSRSkillActivateFlash();

	public extern void SetSSRSkillActivateFlashSpeed(float speed);

	public extern void PlaySSRSkillNameFlash(int skillId, int level, CutInCategory category);

	public extern void StopSSRSkillNameFlash();

	public extern void SetSSRSkillNameFlashSpeed(float speed);

	public extern void OnPushCaptureModeExitImage();

	public extern void ShowRaceUIStatusPlate(int horseIndex, global::Model model);

	public extern void HideRaceUIStatusPlateAll();

	public extern void SetVisibleRaceUIStatusPlate(bool isVisible);

	public extern void SetRaceUIStatusPlateSpeed(float speed);

	public extern void ShowMessagePlate(ref PlayDesc desc);

	public extern void HideMessagePlateImmediately();

	public extern void SetMessagePlateSpeed(float speed);

	public extern void PauseMessagePlate();

	public extern void ResumeMessagePlate();

	public extern void SetVisibleMessagePlate(bool isEnable);

	public extern void SetVisibleSkillInfo(bool isVisible);

	public extern void SetVisibleSkillInfo(int horseIndex, bool isVisible);

	public extern bool IsVisibleSkillInfo();

	public extern void PlaySkillInfo(int horseIndex, bool isDebuff, SkillCategory category, SkillIconCategory iconCategory);

	public extern void StopSkillInfo(int horseIndex);

	public extern void StopAllSkillInfo();

	public extern void PlayTeamStadiumScore(int rawScoreId, int score, int horseIndex);

	public extern void StopTeamStadiumScore();

	public extern void SetTeamStadiumScoreSpeed(float speed);

	public extern void SetVisibleTeamStadiumScore(bool isVisible);

	public extern bool IsVisibleTeamStadiumScore();

	public extern void SetVisibleChallengeMatchPoint(bool isVisible);

	public extern bool IsVisibleChallengeMatchPoint();

	public extern void SetChallengeMatchPointSpeed(float speed);

	public extern void PauseChallengeMatchPoint();

	public extern void ResumeChallengeMatchPoint();

	public extern void SetChallengeMatchPoint(int point, AnimType animType);

	public extern void AddChallengeMatchPoint(int point, AnimType animType);

	public extern void StopChallengeMatchPoint();

	public extern void PlayReleaseConservePowerFlash(int horseIndex);

	public extern void PauseConservePowerFlash();

	public extern void ResumeConservePowerFlash();

	public extern void StopConservePowerFlash();

	public extern void PlayOverRunResultFlash();

	public extern void PauseOverRunResultFlash();

	public extern void ResumeOverRunResultFlash();

	public extern void SetVisibleOverRunResult(bool isVisible);

	public extern bool IsVisibleOverRunResult();

	public extern void PlayOverRunResultFlashArrivalOrderAnimation();

	public extern void SetVisibleEpisodeWord(bool isVisible);

	public extern void SetVisibleMask(bool isVisible, Color? color);

	public extern void SetEpisodeWord(int index, Key textKey);

	public extern void AddLog(Key textKey);

	private extern void PreCapture1stPause();

	private extern void PreCapture2ndHideUI();

	private extern void EndPhotoCallback(RaceMainView viewobj);

	protected virtual extern void OnClickPhotoShot();

	public extern bool GetPhotoCheckAwakeing();

	[SpecialName]
	public extern bool get_IsCaptureMode();

	[SpecialName]
	public extern IRaceIntroHorseUI get_RaceIntroHorseUI();

	private extern void Pause();

	private extern void PauseForScreenChapture();

	private extern void Resume();

	private extern void PlayPauseResumeIconAnime(bool isPause);

	private extern void OnPushMenuButton();

	private extern void ChangeMenuOpen(bool active);

	private extern void OnPushSkipButton();

	private extern void OnPushRotationButton();

	private extern IEnumerator SetOrientationWait(ScreenOrientation orientation);

	private extern void OnPushLogButton();

	private extern void OnCloseLogPopup();

	private extern void OnPushMarkButton();

	private extern void OnPushUiDisableButton();

	private static extern string GetAudioCueSheetName();

	public static extern void StopSeAllVoice();

	public extern void AttachChoice(Transform choiceRoot);

	public extern void ShowChoiceMask();

	public extern void HideChoiceMask();

	public extern void SetEnableChoiceMaskLog(bool enabled);

	private extern void UpdateMarkButtonUI();

	private extern void Update();

	private extern void ApplicationPause(bool pauseState);

	private extern void OnApplicationFocus(bool hasFocus);

	private extern void OnApplicationPause(bool pauseState);

	public extern StoryRaceUI();

	private extern void <SetOrientation>b__43_0();

	private extern void <SetOrientation>b__43_1(int maxRubyCount, bool _);

	private extern void <SetupUI>b__44_0();

	private extern void <StartWarmUp>b__47_0(RectTransform rect);

	private extern void <OnClickPhotoShot>b__126_0(string photoName);

	private extern void <OnPushRotationButton>b__139_0(DrawDirection drawDirection, bool _);

	private extern void <OnPushMarkButton>b__143_0();
}

