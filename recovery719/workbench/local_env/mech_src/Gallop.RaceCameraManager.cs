public class RaceCameraManager : MonoSingleton<>
{
	private const int LANDSCALE_CAMERA_DEPTH = -50;

	private const float AUDIO_LISTENER_FOV_MIN = 0f;

	private const float AUDIO_LISTENER_FOV_MAX = 30f;

	private const float MIN_NEARCLIP_CHANGE_FOV = 5f;

	private const float MIN_NEARCLIP_VALUE = 3f;

	public const float DEFAULT_FARCLIP = 1500f;

	public const float DEFAULT_NEARCLIP = 0.3f;

	private const float OVERRUN_NEARCLIP = 0.1f;

	private const float RADIUS_FARCLIP = 900f;

	public const float RADIUS_FARCLIP_WITHOUT_SKYDOME = 700f;

	private const float NEARCLIP_FOV_MAX = 40f;

	private const float NEARCLIP_FOV_SCALE_MIN = 0.1f;

	private const float NEARCLIP_FOV_SCALE_MAX = 0.05f;

	public const float DEFAULT_FOV = 10f;

	private const int FADE_CAMERA_DEPTH = -1;

	private const int MONITOR_CAMERA_DEPTH = 0;

	private const int MAIN_CAMERA_DEPTH = 1;

	private const int GOAL_CAMERA_DEPTH = 2;

	private const float RACE_ENV_LANDSCAPE_FOV = 30f;

	private RaceManager _raceManager;

	private Transform _rootTransform;

	private bool _isPauseRace;

	[NonSerialized]
	public bool IsMarkerRender;

	private RaceMultiEnvEffectRender _multiEnvRender;

	private RaceMultiOverlayRender _multiOverlayRender;

	private GallopFrameBuffer _frameBuffer;

	private List<LowResolutionCameraFrameBuffer> _lowResolutionCameraFrameBufferList;

	private List<ILowResolutionCamera> _lowResolutionCameraList;

	private CameraMode _cameraMode;

	private bool _isStoryRace;

	private bool _isRaceLandscape;

	private bool _isDrawInMaskMultiCamera;

	public bool IsChangedStencil;

	private UnityEngine.Object _cameraTablePrefab;

	private GameObject _cameraTableObject;

	private RenderTexture _raceCaptureTexture;

	private RenderTexture _multiFrameTexture;

	private RaceCameraEventBase _raceCameraEventBase;

	private Vector3? _cachedCameraOffsetWithCharaScale;

	private bool _isSetExternalGroundBlurRate;

	private float _externalGroundBlurRate;

	private int _envCameraCullingMask;

	private bool _isEnableCutIn;

	private bool _isRestoreTitleCameraEnabled;

	private bool _isRestoreMainCameraEnabled;

	private bool _isRestoreMainMultiCameraEnabled;

	private bool[] _isRestoreEventMultiCameraEnabledArray;

	private bool _isRestoreUseImageEffect;

	private RenderTexture _tmpSkipCrossFadeCaptureTexture;

	private int _transparentScreenCRPId;

	private int _afterImageEffectRenderingCRPId;

	private int _multiMarkerCRPId;

	private int _multiRaceEnvEffectCRPId;

	private int _mainCameraMarkerCRPId;

	private int _eventCameraMarkerCRPId;

	private int _dynamicCameraMarkerCRPId;

	private int _overlayMarkerCRPId;

	private float _fovFactor;

	private bool _isEnableLinearDepthForRaceResult;

	private bool _isEnableLinearDepthForRace;

	private float _cameraSkipToDistance;

	private GateCamera _gateCamera;

	private EventCamera _eventCamera;

	private DynamicCamera _dynamicCamera;

	private RaceMarkerRender _markerRender;

	private Camera _raceEnvCamera;

	private RaceImageEffect _imageEffect;

	private CourseCamera _courseCamera;

	private Camera _currentMainMultiCamera;

	private MultiCamera _mainMultiCamera;

	private CameraFrustum _multiCameraFrustum;

	private bool _hasMultiCameraFrustum;

	private Camera _mainCamera;

	private Gallop.RenderPipeline.CameraData _mainCameraData;

	private Camera _currentCamera;

	private Transform _currentCameraTransform;

	private CameraFrustum _currentCameraFrustum;

	private Transform _mainCameraTransform;

	private bool _isSetMainCameraClipPlane;

	private PlayableGraph _playableGraph;

	private AnimationPlayableOutput _animationPlayableOutput;

	private AnimationClipPlayable _animationClipPlayable;

	private Animator _animator;

	private GameObject _mainCameraMotionObject;

	private Transform _mainCameraMotionTransform;

	private bool _isEnabledMainCameraMotion;

	private Vector3 <MainCameraMotionPositionOffset>k__BackingField;

	private Quaternion <MainCameraMotionRotationOffset>k__BackingField;

	private float <MainCameraMotionNearClipPlane>k__BackingField;

	private float <MainCameraMotionFarClipPlane>k__BackingField;

	private float <MainCameraMotionFov>k__BackingField;

	private bool <MainCameraMotionValidFov>k__BackingField;

	private bool <MainCameraMotionAddFov>k__BackingField;

	private MultiCamera StoryRaceMultiCamera;

	public bool IsEnableMainCameraDepthForEffectCamera;

	public bool IsDrawAfterAAEffectCamera;

	public bool IsUseDepthMultiCamera;

	public bool IsStencilLightMode;

	public bool[] UseDepthMultiCameraArray;

	private Camera _effectCamera;

	private Gallop.RenderPipeline.CameraData _effectCameraData;

	public bool EffectCameraOrtho;

	public float OrthoSize;

	private Camera _fadeCamera;

	private Transform _fadeCameraTransform;

	private CameraParameter _fadeCameraParameter;

	private CameraFrustum _fadeCameraFrustum;

	private Camera _monitorCamera;

	private Gallop.RenderPipeline.CameraData _monitorCameraData;

	private Transform _monitorCameraTransform;

	private CameraParameter _monitorCameraParameter;

	private CameraFrustum _monitorCameraFrustum;

	private List<RaceModelController> _monitorCameraInvisibleModelList;

	private List<(GameObject, int)> _monitorCameraInvisibleObjList;

	private GoalCamera _goalCamera;

	private bool _isEnabledTransparent;

	private bool _isEnableTransparentScreen;

	private RaceTransparentScreen _transparentScreen;

	private StoryRaceEffectCameraRender _afterImageEffectRender;

	private RaceFadeRender _fadeRender;

	private float _fadeValue;

	private float[] _transparentAlphaArray;

	private TransparentParam[] _transparentParamArray;

	private int _transparentSplitScreenVerticalNum;

	private int _transparentSplitScreenHorizontalNum;

	private List<Action<Camera>> _cameraChangeCallback;

	private List<Action<Camera, CourseCameraParam>> _cameraChangedParamCallback;

	public Vector3 AudioListenerCameraPosition;

	public Vector3 AudioListenerTargetPosition;

	private Vector3 <AudioListenerPosition>k__BackingField;

	private RaceAudioListnerControl _audioListner;

	private RaceSoundParamData _raceSoundParamData;

	private RaceTitleCamera _raceTitleCamera;

	private RaceCameraEventBase _storyRaceEditorCameraEvent;

	private DepthCopyRender _depthCopyRender;

	private bool _isRequestBusSetting;

	private PostFilmParamSet _postFilmParamSet;

	private DrawDirection <DrawDirection>k__BackingField;

	public System.Action OnChangeOriantationLandscapeCallback;

	public System.Action OnChangeOriantationPortraitCallback;

	private Camera <StillCamera>k__BackingField;

	private Transform _stillCameraTransform;

	private Color _stillBackGroundColor;

	private GameObject <RaceCameraBase>k__BackingField;

	[SpecialName]
	public extern bool get_IsPauseRace();

	[SpecialName]
	public extern bool get_IsRaceLandscape();

	[SpecialName]
	public extern bool get_IsDrawInMaskMultiCamera();

	public extern void ChangeDrawInMask(bool inMask);

	[SpecialName]
	public extern RenderTexture get_CaptureTexture();

	[SpecialName]
	public extern bool get_IsEnableCutIn();

	[SpecialName]
	public extern float get_FovFactor();

	public extern void SetJikkyouTargetHorseIndex(int horseIndex);

	public extern void ResetJikkyoTargetHorseIndex();

	[SpecialName]
	public extern float get_SkipToDistance();

	[SpecialName]
	public extern void set_SkipToDistance(float value);

	[SpecialName]
	public extern GateCamera get_GateCamera();

	[SpecialName]
	public extern CourseCamera get_CourseCamera();

	[SpecialName]
	public extern EventCamera get_EventCamera();

	[SpecialName]
	public extern DynamicCamera get_DynamicCamera();

	[SpecialName]
	public extern RaceTitleCamera get_RaceTitleCamera();

	[SpecialName]
	public extern CacheCamera[] get_EventMultiCameraArray();

	[SpecialName]
	public extern Camera get_RaceEnvCamera();

	[SpecialName]
	public extern RaceImageEffect get_ImageEffect();

	[SpecialName]
	public extern Camera get_MainCamera();

	[SpecialName]
	public extern Camera get_CurrentCamera();

	[SpecialName]
	public extern void set_CurrentCamera(Camera value);

	[SpecialName]
	public extern Transform get_CurrentCameraTransform();

	[SpecialName]
	public extern Quaternion get_CurrentCameraRotation();

	[SpecialName]
	public extern Camera get_CurrentMainMultiCamera();

	[SpecialName]
	public extern void set_CurrentMainMultiCamera(Camera value);

	[SpecialName]
	public extern MultiCamera get_MainMultiCamera();

	[SpecialName]
	public extern Gallop.RenderPipeline.CameraData get_MainCameraData();

	[SpecialName]
	public extern bool get_IsEnabledMainCameraMotion();

	[SpecialName]
	public extern void set_IsEnabledMainCameraMotion(bool value);

	[SpecialName]
	public extern Vector3 get_MainCameraMotionPositionOffset();

	[SpecialName]
	public extern void set_MainCameraMotionPositionOffset(Vector3 value);

	[SpecialName]
	public extern Quaternion get_MainCameraMotionRotationOffset();

	[SpecialName]
	public extern void set_MainCameraMotionRotationOffset(Quaternion value);

	[SpecialName]
	public extern float get_MainCameraMotionNearClipPlane();

	[SpecialName]
	public extern void set_MainCameraMotionNearClipPlane(float value);

	[SpecialName]
	public extern float get_MainCameraMotionFarClipPlane();

	[SpecialName]
	public extern void set_MainCameraMotionFarClipPlane(float value);

	[SpecialName]
	public extern float get_MainCameraMotionFov();

	[SpecialName]
	public extern void set_MainCameraMotionFov(float value);

	[SpecialName]
	public extern bool get_MainCameraMotionValidFov();

	[SpecialName]
	public extern void set_MainCameraMotionValidFov(bool value);

	[SpecialName]
	public extern bool get_MainCameraMotionAddFov();

	[SpecialName]
	public extern void set_MainCameraMotionAddFov(bool value);

	[SpecialName]
	public extern Camera get_FadeCamera();

	[SpecialName]
	public extern Camera get_MonitorCamera();

	[SpecialName]
	public extern GoalCamera get_GoalCamera();

	[SpecialName]
	public extern bool get_IsEnabledTransparent();

	[SpecialName]
	public extern bool get_IsEnableTransparentScreen();

	[SpecialName]
	public extern void set_IsEnableTransparentScreen(bool value);

	[SpecialName]
	public extern float get_FadeValue();

	[SpecialName]
	public extern void set_FadeValue(float value);

	[SpecialName]
	public extern float[] get_TransparentAlphaArray();

	[SpecialName]
	public extern TransparentParam[] get_TransparentParamArray();

	[SpecialName]
	public extern int get_TransparentSplitScreenVerticalNum();

	[SpecialName]
	public extern void set_TransparentSplitScreenVerticalNum(int value);

	[SpecialName]
	public extern int get_TransparentSplitScreenHorizontalNum();

	[SpecialName]
	public extern void set_TransparentSplitScreenHorizontalNum(int value);

	public extern RunningDirection GetRunningDirection();

	public extern bool IsRunningDirectionFlip();

	public extern bool IsJikkyoOrderCurrentCamera();

	[SpecialName]
	public extern Vector3 get_CourseCameraPosition();

	[SpecialName]
	public extern Vector3 get_CourseCameraLookAtPosition();

	[SpecialName]
	public extern GallopFrameBuffer get_FrameBuffer();

	public extern void SetRaceEnvCamera(Camera camera);

	public extern void AppendFrameBufferCamera(Camera camera);

	public extern void AppendMultiFrameBufferCamera(Camera camera);

	public extern void Append(Camera camera);

	public extern void SetupAndAppend(Camera obj);

	public extern void SetupRaceCameraParam(Camera obj);

	public extern void SetExternalGroundBlurRate(bool isEnable, float blurRate);

	public extern void Remove(Camera obj);

	public extern void Transition(Camera overlay, bool mainEnable, bool deactive);

	public extern void DisableRadialBlur();

	public extern void ChangeCameraMode(CameraMode mode, bool isSkip);

	public extern CameraMode GetCameraMode();

	[SpecialName]
	public extern bool get_IsDither();

	public extern bool IsRivalDither(int index);

	public extern bool IsDrawMultiCameraBackGround(int multiCameraIndex);

	[SpecialName]
	public extern DrawBackGroundInfo get_EventMainCameraDrawBackGroundInfo();

	[SpecialName]
	public extern bool get_IsEventCameraMultipleMultiCamera();

	public extern int EventCameraRivalHorseIndex(int index);

	[SpecialName]
	public extern int[] get_EventCameraRivalHorseIndexArray();

	public extern bool IsExistEnableEventMultiCamera();

	[SpecialName]
	public extern Vector3 get_AudioListenerPosition();

	[SpecialName]
	private extern void set_AudioListenerPosition(Vector3 value);

	public extern bool GetMultiCameraPosition(int index, ref Vector3 position);

	public extern int GetTargetHorseIndex();

	public extern void PauseRace();

	public extern void ResumeRace();

	public extern void PauseCourseImageEffect();

	private extern void CaptureAndInvisible3dCamera(bool invisible);

	public extern void RegistResetPostRaceEnvFov();

	public extern void UnRegistResetPostRaceEnvFov();

	private extern void OnDisable();

	private extern void OnEnable();

	public extern void SetCourseCameraEnable(bool isEnable);

	public extern void SetRaceCameraEnable(bool isEnable);

	public extern void SetEnvCameraEnable(bool isEnable);

	public extern void SetToRaceTitleCamera();

	public extern void StopRaceTitleCamera();

	public extern bool IsEndRaceTitleCamera();

	public extern void InitRaceTitleCamera(Race race, RuntimeAnimatorController animator, AnimationClip animClip);

	public extern void TermRaceTitleCamera();

	public extern void SetActiveRaceTitleCamera(bool isActive);

	public extern bool IsLoadSuccessRaceTitleCamera();

	public extern void SetToGateCameraPhase();

	public extern void SetToRaceCameraPhase();

	public extern void SetCameraChangeCallback(Action<Camera> onChange);

	public extern void ClearCameraChangeCallback();

	public extern void OnCameraChange(Camera nextCamera);

	public extern void AddCameraChangedParamCallback(Action<Camera, CourseCameraParam> callback);

	public extern void ClearCameraChangedParamCallback();

	public extern void OnCameraParamChange(Camera nextCamera, CourseCameraParam param);

	public extern GameObject GetCameraTableObject();

	public extern void SetStoryRaceEditorCameraEvent(RaceCameraEventBase cameraEvent);

	public extern RaceEpisodeCameraEvent GetEpisodeRaceCameraEvent();

	public extern float GetEventCameraPlayInterval();

	public extern bool PlayEventCamera(int targetHorseIndex, int[] rivalHorseIndexArray, int cameraId, bool isForceInPlaying, bool isForceUnPlayableArea);

	public extern bool PlayEventCamera(int targetHorseIndex, int[] rivalHorseIndexArray, string prefabName, bool isForceInPlaying, bool isForceUnPlayableArea);

	public extern void StopEventCamera();

	public extern void ResetMultiCamera();

	public extern void SetEventCameraUnPlayable();

	public extern void ChangeEventCameraPlayable(bool isPlayable);

	public extern bool PlayPlayerCamera();

	public extern void StopPlayerCamera();

	public extern void ChangePlayerCamera();

	public extern bool IsPlayingPlayerCamera();

	public extern void PlayDynamicCamera();

	public extern void StopDynamicCamera();

	public extern bool IsPlayingDynamicCamera();

	private extern void OnStartDynamicCamera();

	private extern void OnEndDynamicCamera();

	public extern void SetEnableLinearDepthForRaceResult(bool value);

	public extern void SetEnableLinearDepthForRace(bool value);

	private extern void GetCameraParameter(Camera camera, ref float fov, ref bool depthLinearMode);

	protected override extern void OnInitialize();

	private extern void ReleaseLandscape();

	protected override extern void OnFinalize();

	public extern void OnBeforeChangeView();

	public extern void SetObliqueness(Vector2 offset);

	private extern void CreateRaceCaptureTexture();

	private extern void ReleaseRaceCaptureTexture();

	private extern void ReleaseTransparentTexture();

	private extern void CreateMultiFrameTexture();

	private extern void ReleaseMultiFrameTexture();

	private extern void AddTransparentCommandBuffer();

	private extern void RemoveTransparentCommandBuffer();

	private extern void SetupTransparentScreen();

	private extern void SetupAfterImageEffectRendering();

	public extern void Initialize(CoursePostFilmSetGroup param, RaceInfo raceInfo, Camera envCamera, ref RenderTexture goalCaptureTexture);

	public extern void Initialize(CoursePostFilmSetGroup param, int raceInstanceId, BgSeason season, Time time, Weather weather, SubWeather subWeather, bool isStoryRace, Camera envCamera, bool isRaceLandscape, bool useCaptureGoal, ref RenderTexture goalCaptureTexture);

	public extern void AddLowResolutionCameraFrameBuffer(Camera camera);

	private extern void AddLowResolutionCameraAdjustFovComponent(Camera camera);

	public extern void SetLowResolutionCameraDisplayAreaSize(float width, float height);

	public extern void Capture();

	public extern void SetEpisodeCameraEvent(RaceCameraEventBase cameraEvent);

	public extern void SetCourseCameraEvent(RaceCameraEventBase cameraEvent, GameObject prefab);

	public extern void SetMonitorCamera();

	public extern void SetCutInBackgroundMode(bool isEnable);

	public extern void ApplyCameraFromCourseCamera(Camera targetCamera, Transform targetCameraTransform);

	public extern void EnableCutInCamera(bool isEnable);

	public extern void ApplyImageEffectParamToCamera();

	private extern void ApplyImageEffectParamToCamera(bool forceUpdate);

	private static extern IHorseRaceInfo GetFirstOrPlayerHorseInfo();

	public extern void RequestBusSetting();

	private extern void EnableCameraBus();

	private extern void DisableCameraBus();

	public extern bool IsOverrunCamera();

	public extern void UpdateFrustumCorner();

	private extern bool IsTargetFinished();

	public extern void CalcMainCameraTransform(Transform targetTransform, Camera targetCamera);

	private extern Vector3 GetCameraPositionOffsetWithCharaScale();

	private extern void UpdateCameraControlParams();

	private extern void UpdateMarkerCamera();

	private extern void UpdateMultiCamera();

	public extern bool IsPlayingEventCamera(bool forceSetting);

	public extern bool IsApprobeRaceCamera();

	public extern void AlterUpdate(float deltaTime);

	public static extern float CalcFarClipPlane(Transform targetCamera, float radiusFarClip);

	public static extern float CalcFarClipPlaneWithoutSkydome(Transform targetCamera);

	private extern float CalcNearClipPlane(Camera camera, Transform cameraTransform, Vector3 targetPosition);

	private extern void UpdateAudioListenerPosition();

	private extern void UpdateCameraViewRange();

	public extern void AlterLateUpdate();

	private extern void ApplyBlur();

	private extern void ApplyAura(float deltaTime);

	[SpecialName]
	public extern PostFilmParamSet get_PostFilmParamSet();

	private extern void SetPostFilmParamSet(CoursePostFilmSetGroup param, int raceInstanceId, BgSeason season, Time time, Weather weather, SubWeather subWeather);

	public extern void SetPostFilmParamSet(PostFilmParamSet param);

	public extern void SetActiveOverRunCamera(bool isActive);

	public extern void InitOverRunCamera();

	public extern bool IsVisible(Vector3 position, float radius);

	public extern void UpdateEffectCamera();

	private extern void UpdateTransparentCamera();

	public extern bool IsInsideBounds(Bounds bounds);

	public extern bool IsInsideBoundsForCurrentCamera(ref Bounds bounds);

	public extern bool IsInsideBoundsForMultiCamera(ref Bounds bounds);

	[SpecialName]
	public extern DrawDirection get_DrawDirection();

	[SpecialName]
	private extern void set_DrawDirection(DrawDirection value);

	public extern void SetupOrientation(DrawDirection drawDirection);

	public extern void UpdateFovFactor();

	private extern void UpdateFovFactorStory();

	private extern void UpdateFovFactorDynamic();

	public extern void RequestChangeOrientation(Action<DrawDirection, bool> onChangeResolution);

	public extern IEnumerator ChangeOrientationCoroutine(DrawDirection direction, bool isFade, Action<DrawDirection, bool> onChangeResolution);

	private extern IEnumerator ChangeOrientationAsync(DrawDirection targetDrawDirection, Action<DrawDirection, bool> onChangeResolution, bool isFade);

	public static extern Vector3 CalcAudioListenerPosition(Vector3 cameraPosition, Vector3 targetPosition, ListenerType type, float fov, Vector3 offset, float linearRate);

	public static extern Bounds GetDitherBounds(Vector3 targetPosition, Vector3 cameraPosition);

	public static extern Bounds GetOverrunDitherBounds(Vector3 center);

	public static extern bool IsInDitherBounds(Vector3 targetPosition, Vector3 forward, ref Bounds bounds);

	[SpecialName]
	protected extern Camera get_StillCamera();

	[SpecialName]
	protected extern void set_StillCamera(Camera value);

	[SpecialName]
	public extern Transform get_GetStillCameraTransform();

	[SpecialName]
	public extern Camera get_GetStillCamera();

	[SpecialName]
	protected extern GameObject get_RaceCameraBase();

	[SpecialName]
	protected extern void set_RaceCameraBase(GameObject value);

	public extern NoSpineStillRenderer[] GetSpineRendererArray();

	public extern void SetStillCameraActive(bool activeStill, bool activeRace);

	public extern void SetStillCameraBackGroundColor(Color backColor);

	private extern void SetStillCameraActive(bool value);

	private extern void SetRaceCameraParentActive(bool value);

	public extern void SetStillCameraClearFlag(bool isClear);

	public extern void SetStillCameraIsCharaBack(bool isCharaBack, float fov);

	public extern void PlayRaceMonitorForCaptureGoal();

	public extern void UpdateRaceMonitorForCaptureGoal();

	public extern void StopRaceMonitorForCaptureGoal();

	public extern void ResetRaceMonitorForCaptureGoal();

	private extern void SetupLandscapeMultiCamera(GameObject prefab);

	private extern void SetupLandscape();

	private extern void OnRenderMultiEnvEffect(CustomRenderPass renderPass, ScriptableRenderContext context, ref RenderingData renderingData);

	private extern void SetupRenderMarer();

	private extern bool IsRenderMarker(Camera camera);

	private extern void OnRenderMarker(CustomRenderPass renderPass, ScriptableRenderContext context, ref RenderingData renderingData, Camera camera);

	private extern void OnRenderMainMarker(CustomRenderPass renderPass, ScriptableRenderContext context, ref RenderingData renderingData);

	private extern void OnRenderMultiMarker(CustomRenderPass renderPass, ScriptableRenderContext context, ref RenderingData renderingData);

	private extern void OnRenderMarkerConfigure(CustomRenderPass renderPass, CommandBuffer cmd, RenderTextureDescriptor cameraTextureDescriptor);

	private extern void OnRenderMultiMarkerConfigure(CustomRenderPass renderPass, CommandBuffer cmd, RenderTextureDescriptor cameraTextureDescriptor);

	private extern void OnOverlayMarker(CustomRenderPass renderPass, ScriptableRenderContext context, ref RenderingData renderingData);

	private extern void OnRenderMarkerCleanup(CustomRenderPass renderPass, CommandBuffer cmd);

	private extern void OnTransparentConfigure(CustomRenderPass renderPass, CommandBuffer cmd, RenderTextureDescriptor cameraTextureDescriptor);

	private extern void OnTransparentScreenCleanup(CustomRenderPass renderPass, CommandBuffer cmd);

	private extern void OnTransparentScreenExecute(CustomRenderPass renderPass, ScriptableRenderContext context, ref RenderingData renderingData);

	private extern void OnAfterImageEffectRender(CustomRenderPass renderPass, ScriptableRenderContext context, ref RenderingData renderingData);

	private extern void OnFadeRender(CustomRenderPass renderPass, ScriptableRenderContext context, ref RenderingData renderingData);

	public extern void AddMonitorCameraInvisibleModel(RaceModelController raceModelController);

	public extern void AddMonitorCameraInvisibleObj(GameObject obj);

	public extern void RemoveMonitorCameraInvisibleObj(GameObject obj);

	private extern void OnBeginMonitorCameraRendering(ScriptableRenderContext context, Camera camera);

	private extern void OnEndMonitorCameraRendering(ScriptableRenderContext context, Camera camera);

	private extern void InitializeMotion();

	private extern void DestroyMotion();

	public extern void SetMainCameraMotionParent(Transform parent);

	public extern void SetAnimationClip(float currentFrame, float startFrame, AnimationClip animationClip, float headTime, float timeLength, float playSpeed);

	private extern void UpdateMainCameraMotion();

	public extern void Evaluate(float deltaTime);

	public extern RaceCameraManager();

	private extern void <SetupLandscapeMultiCamera>b__432_0(Gallop.RenderPipeline.CameraData data);
}

