public class RaceViewReplay : RaceViewBase
{
	private const float INTRO_WAIT_STARTJIKKYOU_SEC = 2f;

	public const int ENV_EFFECT_CAMERA_DEPTH = 4;

	private const int HIGH_LOD_CHARACTER_MAX_NUM = 5;

	private const float GOAL_CAPTURE_WARMUP_TIME = 0.5f;

	private const float GOAL_CAPTURE_UP_WIND_RATE = 0.1f;

	private const int GOAL_CAPTURE_NEAR_OUTSIDE = 1;

	private const int GOAL_CAPTURE_NEAR_INSIDE = -1;

	private const int GOAL_CAPTURE_NEAR_NONE = 0;

	private const float GOAL_CAPTURE_DEFAULT_BLEND_RATE = 1.5f;

	private const float GOAL_CAPTURE_NEAR_BLEND_RATE = 0.5f;

	private const float GOAL_CAPTURE_NEAR_OUTSIDE_ANIMPOS = 0.45f;

	private const float GOAL_CAPTURE_NEAR_INSIDE_ANIMPOS = 0.4f;

	private const float GOAL_CAPTURE_DEFAULT_MIN_ANIMPOS = 0.2f;

	private const float GOAL_CAPTURE_DEFAULT_MAX_ANIMPOS = 0.7f;

	private Dictionary<Animator, float> _courseEffectPauseAnimatorCache;

	private ParticlePauseController _courseEffectPauseParticle;

	private Parameter? _courseImageEffectPauseFluctuationParamCache;

	private List<RaceModelController> _setStencilModelList;

	private Dictionary<int, List<int>> _multiCameraDitherTargetHorseIndexDict;

	private List<int> _eventCameraTargetHorseIndexList;

	private Camera _playerCamera;

	private Coroutine _cutInCoroutine;

	private Vector3 _playerCameraPosition;

	private bool _isReqEndRaceTitle;

	private bool _isPause;

	private Dictionary<int, MarkerInfo> _markerInfoDict;

	protected Dictionary<int, MarkerInfo> _umaineMarkerInfoDict;

	private Dictionary<RaceModelController, List<RaceHorseMarkerController>> _raceHorseMarkerControllerDict;

	protected float _phaseTime;

	protected Vector3 _firstCameraPosition;

	protected Vector3 _secondCameraPosition;

	private GateInDemoPlayer _gateInDemoPlayer;

	private bool _isVisibleMovieSkipButton;

	private WipeController _wipeController;

	private const float AnimationMinLengthRate = 0f;

	private const float AnimationMaxLengthRate = 0.8f;

	private const float IdleAnimationMaxLengthRate = 0.95f;

	[SpecialName]
	protected override extern float get_EnvCameraDepth();

	[SpecialName]
	protected override extern Dictionary<int, MarkerInfo> get_UmaineMarkerInfoDict();

	public override extern void Init();

	protected override extern bool IsNeedMarker();

	protected override extern void InitGateCamera();

	protected override extern void InitCourseCamera();

	protected override extern void InitRaceTitleCamera();

	protected override extern void _InitCourseEffect();

	private extern void _PauseCourseEffect();

	private extern void _ResumeCourseEffect();

	private extern void _PauseCourseEffectParticle();

	private extern void _ResumeCourseEffectParticle();

	private extern void _PauseCourseEffectMesh();

	private extern void _ResumeCourseEffectMesh();

	private extern void PauseCourseImageEffect();

	private extern void ResumeCourseImageEffect();

	protected override extern void InitializeMarker(List<int> markerList, HorseData[] horseData);

	protected override extern void InitializeUmaineMarker(List<int> markerList, HorseData[] horseData);

	protected override extern void CreateMarkerControllerTable();

	public override extern void Release();

	private extern void SequenceCb(ulong eventPos, uint eventId, uint playId, string eventTag);

	public override extern void UpdateHorseModel(float deltaTime);

	private extern bool _IsEndRaceTitle();

	protected virtual extern float GetWarmingUpMotionStartTime();

	private extern bool IsGateInDemo();

	private extern void SetupStandardGateIn();

	private extern void SetupSpecialGateIn();

	private extern void SetupGateIn();

	private extern void SetHorseReadyMotion();

	private extern void SetGateInMotion(RaceModelController model, float startTime, bool isSetFacialTime);

	private extern void SetupGateInFirstPopularityMotion();

	private extern void SetupGateInFirstPopularity();

	private extern void EndGateInDemo();

	private extern void RaceTitleWaitEnd();

	public override extern void UpdateView(float deltaTime);

	public extern void GoToWaitStartRacePhase();

	protected virtual extern void OnEndSecondCutIn();

	protected override extern void UpdateLODTypeOnCourseCamera(RaceModelController model, Vector3 cameraPos, float outlineOffLength);

	private extern void TitleStartProcess();

	private extern void RandomStartSetMotion();

	private extern void RaceStartProcess();

	private extern void SetEnableHorseBodyCloth(bool enable);

	private extern void SetEnableHorseSkirtExpression(bool enable);

	public override extern RaceModelController GetModelController(int horseIndex);

	public override extern RaceModelController GetOtherModelController(int otherIndex);

	protected extern void CullingIntro();

	public override extern void SetPhase(Phase phase);

	public override extern Phase GetPhase();

	private extern void GotoWaitStartComment();

	private extern void SetEndCommentState();

	public override extern void SkipGateIn();

	public override extern void SkipRaceTitle();

	private extern void FirstCutin();

	private extern IEnumerator FirstCutinRoutine();

	private extern void SecondCutin();

	protected virtual extern void ShowSecondCutInHorseUI();

	protected virtual extern void SetupSecondCutInSecondCameraViewport();

	protected virtual extern IEnumerator SecondCutinRoutine();

	private extern void PlayerCutin();

	private extern IEnumerator PlayerCutinRoutine();

	private extern void SetupPlayerCutInFirstCamera();

	private extern void SetupPlayerCutInSecondCamera();

	private extern void SetupPlayerCutInPlayerCameraViewport();

	protected extern void FinalizeGateInCutIn();

	private extern void UpdatePlayerCameraViewportOnPlayerOnly(float rate);

	protected override extern void OnChangeCameraParam(Camera changedCamera, CourseCameraParam param);

	public override extern void Pause();

	public override extern void Resume();

	public override extern void PauseForResult();

	public override extern void ResumeForResult();

	public override extern void VisibleMarkers(bool visible);

	public override extern void ReleaseMarker();

	public extern void StartAnimationGoalRun(IGoalCaptureHelper helper);

	private extern float GetDefaultAnimPos();

	public extern int JudgeHidePartHorseOfFirst(IHorseRaceInfo firstHorse, IHorseRaceInfo otherHorse);

	public extern void UpdateAnimationGoalRun(float deltaTime);

	public extern void UpdateAnimationGoalRunByPersonalityType(float deltaTime, RacePersonalityType personalityType);

	public extern void EndAnimationGoalRun();

	private extern void UpdateEventMainCameraTargetVisibleStateByLOD(LODType lodType);

	private extern void UpdateRivalVisibleStateByLOD(int index, LODType lodType);

	private extern void HideCharacterModel(int horseIndex);

	private extern void ShowCharacterModel(int horseIndex);

	protected override extern void SetRaceShaderSettingsForEventCamera();

	protected override extern void SetRaceShaderSettingsForDynamicCamera();

	protected override extern void CheckAndSetRaceShaderSettingsForDynamicCameraOverRun(int horseIndex);

	public override extern void OnStartDynamicCamera();

	public override extern void OnEndDynamicCamera();

	private extern void OnPreCullEventMainCamera();

	private extern void PrepareDrawMainCameraForMultipleMultiCamera();

	private extern void PrepareDrawMainCameraForDrawInMask();

	private extern void OnPostRenderEventMainCamera();

	private extern void PrepareDrawMultiCameraForDrawInMask();

	private extern void OnPreCullEventMultiCamera(int multiCameraIndex);

	private extern void OnPostRenderEventMultiCamera(int multiCameraIndex);

	private extern void OnPlayEventCamera();

	private extern void OnStopEventCamera();

	private extern bool IsEventCameraTarget(int horseIndex);

	public extern RaceViewReplay();

	private extern void <Init>b__39_0(ScriptableRenderContext _, Camera _);

	private extern void <Init>b__39_1(ScriptableRenderContext _, Camera _);

	private extern void <UpdateView>b__74_0();

	private extern bool <UpdateView>b__74_2();

	private extern void <UpdateView>b__74_1();

	private extern void <SkipGateIn>g__SkipGateInInternal|90_0();

	private extern void <SkipGateIn>b__90_1();
}

