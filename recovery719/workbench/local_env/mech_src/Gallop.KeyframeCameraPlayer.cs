public class KeyframeCameraPlayer
{
	public const int MAIN_TARGET_INDEX = 0;

	public const int PLAYER_CHARACTER_MAX_NUM = 1;

	private const int PREFAB_TRACK_NUM = 5;

	private const int MULTICAMERA_NUM = 3;

	public const int RIVAL_CHARACTER_NAX_NUM = 3;

	private const int MULTICAMERA_CHILD_TRANSFORM_NUM = 2;

	private const string MULTIMASK_CHILD_L_NAME = "CutIn_L_0";

	private const string MULTIMASK_CHILD_R_NAME = "CutIn_R_0";

	public const float DEFAULT_NEAR_CLIP = 0.1f;

	private const int MULTIPLE_MULTI_CAMERA_NUM = 2;

	private Camera _targetCamera;

	private Transform _targetCameraTransform;

	public CacheCamera[] MultiCameraArray;

	private FixToCameraAngleInfo[] _fixToMultiCameraAngleInfoArray;

	private bool _isSyncCourseCameraImageEffect;

	private bool _isFlip;

	private Vector3 <LookAtPosition>k__BackingField;

	private Vector3 <CameraPosition>k__BackingField;

	private ListenerType <AudioListenerType>k__BackingField;

	private float <AudioListenerRate>k__BackingField;

	private Vector3 <AudioListenerOffset>k__BackingField;

	private float _playTime;

	private FixToCameraAngleInfo _fixToCameraAngleInfo;

	private bool <IsSkillCutInMode>k__BackingField;

	private Conditional _conditionalType;

	private CullingType _cullingType;

	private Dictionary<ModelController, TransformAddMulti> _transformAddMultiDict;

	private List<CameraKey_Pivot> _pivotKeyList;

	private List<CameraKey_Fov> _fovKeyList;

	private List<CameraKey_Target> _targetKeyList;

	private List<CameraKey_Roll> _rollKeyList;

	private List<CameraKey_Shake> _shakeKeyList;

	private List<CameraKey_CharacterFacialEye> _characterFacialEyeList;

	private List<CameraKey_CharacterFacialEyebrow> _characterFacialEyebrowList;

	private List<CameraKey_CharacterFacialMouth> _characterFacialMouthList;

	private List<CameraKey_CharacterFacialEar> _characterFacialEarList;

	private List<CameraKey_CharacterFacialEyeTrack> _characterFacialEyeTrackList;

	private List<CameraKey_CharacterFacialEffect> _characterFacialEffectList;

	private List<CameraKey_CharacterNode> _characterNodeList;

	private List<CameraKey_BackGround> _backGroundList;

	private List<CameraKey_CourseView> _courseViewKeyList;

	private MultiCameraKeyList[] _multiCameraKeyList;

	private List<CameraKey_Bloom> _bloomKeyList;

	private List<CameraKey_DOF> _dofKeyList;

	private List<CameraKey_ColorCorrection> _colorCorrectionKeyList;

	private List<CameraKey_PostFilm> _postFilmKeyList;

	private List<CameraKey_RadialBlur> _postRadialBlurKeyList;

	private List<CameraKey_SunShaft> _postSunShaftKeyList;

	private List<CameraKey_LensDistortion> _postLensDistortionKeyList;

	private List<CameraKey_Fluctuation> _postFluctuarionKeyList;

	private List<CameraKey_ChromaticAberration> _postChromaticAberrationKeyList;

	private List<CameraKey_GroundBlur> _groundBlurList;

	private List<CameraKey_AudioListener> _audioListenerList;

	private List<CameraKey_ToneCurve> _postToneCurveKeyList;

	private List<CameraKey_Exposure> _postExposureKeyList;

	private List<CameraKey_Prefab>[] _prefabList;

	private List<GameObject> _prefabObjectList;

	private List<GameObject> _prefabInstanceList;

	private KeyframePrefab[] _prefabTargetArray;

	private MultiCameraMaskInfo[] _multiCameraMaskInfoArray;

	private bool _isDither;

	private bool <IsDrawInMask>k__BackingField;

	private bool <IsHideSkillInfo>k__BackingField;

	private bool <IsForceEnableMultiCamera>k__BackingField;

	private DrawBackGroundInfo <EventMainCameraDrawBackGroundInfo>k__BackingField;

	private bool <IsMultipleMultiCamera>k__BackingField;

	private PostFilmParamSet _postFilmSet;

	private TargetInfo[] _targetPlayerInfoArray;

	private TargetInfo[] _targetRivalInfoArray;

	private readonly int <CurPlayerInfoIndex>k__BackingField;

	private int <CurRivalInfoIndex>k__BackingField;

	private UpdateRaceFaceContext _updateFaceContext;

	private float _lastCorrectionPosYOffset;

	private int _lastColorCorrectionIndex;

	private GallopImageEffect _imageEffect;

	[SpecialName]
	public extern Camera get_TargetCamera();

	[SpecialName]
	public extern bool get_IsFlip();

	[SpecialName]
	public extern void set_IsFlip(bool value);

	[SpecialName]
	public extern Vector3 get_LookAtPosition();

	[SpecialName]
	private extern void set_LookAtPosition(Vector3 value);

	[SpecialName]
	public extern Vector3 get_CameraPosition();

	[SpecialName]
	private extern void set_CameraPosition(Vector3 value);

	[SpecialName]
	public extern ListenerType get_AudioListenerType();

	[SpecialName]
	private extern void set_AudioListenerType(ListenerType value);

	[SpecialName]
	public extern float get_AudioListenerRate();

	[SpecialName]
	private extern void set_AudioListenerRate(float value);

	[SpecialName]
	public extern Vector3 get_AudioListenerOffset();

	[SpecialName]
	private extern void set_AudioListenerOffset(Vector3 value);

	[SpecialName]
	public extern bool get_IsSkillCutInMode();

	[SpecialName]
	public extern void set_IsSkillCutInMode(bool value);

	[SpecialName]
	public extern Conditional get_ConditionalType();

	[SpecialName]
	public extern void set_ConditionalType(Conditional value);

	public extern void SetPlayTime(float time);

	public extern float GetPlayTime();

	public extern void ResetParams();

	public extern void SetCullingType(CullingType type);

	public extern CullingType GetCullingType();

	public extern RaceModelController GetTargetModel();

	public extern bool IsNearClip();

	public extern RaceModelController GetRivalTargetModel(int index);

	public extern bool NeedShowRivalModel(int index);

	public extern bool IsRivalNearClip(int index);

	public extern bool IsRivalDither(int index);

	public extern bool IsDrawMultiCameraBackGround(int multiCameraIndex);

	[SpecialName]
	public extern bool get_IsDrawInMask();

	[SpecialName]
	private extern void set_IsDrawInMask(bool value);

	[SpecialName]
	public extern bool get_IsHideSkillInfo();

	[SpecialName]
	private extern void set_IsHideSkillInfo(bool value);

	[SpecialName]
	public extern bool get_IsForceEnableMultiCamera();

	[SpecialName]
	private extern void set_IsForceEnableMultiCamera(bool value);

	[SpecialName]
	public extern DrawBackGroundInfo get_EventMainCameraDrawBackGroundInfo();

	[SpecialName]
	private extern void set_EventMainCameraDrawBackGroundInfo(DrawBackGroundInfo value);

	[SpecialName]
	public extern bool get_IsMultipleMultiCamera();

	[SpecialName]
	private extern void set_IsMultipleMultiCamera(bool value);

	[SpecialName]
	public extern bool get_IsDither();

	public extern void SetPlayerScale(int index, float scale);

	public extern void SetRivalScale(int index, float scale);

	private extern void OnMainCameraPreCull();

	private extern void OnMainCameraPostRender();

	private extern void OnMultiCameraPreCull(int multiCameraIndex);

	private extern void OnMultiCameraPostRender(int multiCameraIndex);

	public extern void Release();

	public extern void Init(Camera targetCamera, Camera[] multiCameraArray, GallopImageEffect imageEffect, bool isSyncCourseCameraImageEffect);

	public extern void SetPostFilmSet(PostFilmParamSet param);

	public extern PostFilmParamSet GetPostFilmSet();

	private extern void CreateMultiCameraInfoArray(GameObject[] maskObjArray, List<MultiCameraKeyList> multiCameraKeyList);

	private extern void SetupMultiCameraMaskDrawInMask();

	private extern void ExpandMultiCameraKeyList();

	private extern void SetupKeyListFromContainer(CameraKeyContainer container);

	public extern void SetupSettingsFromContainer(CameraKeyContainer container);

	public extern void InitFromCameraKeyFrameContainer(CameraKeyContainer container);

	private extern List<CameraKeyBase> GetAllKeyList();

	public extern void OnLoad();

	public extern void Pause();

	public extern void Resume();

	public extern void Stop();

	public extern void Play();

	private extern void SetKeyList<T>(ref List<T> outList, List<T> srcList);

	private extern void SetKeyList(ref MultiCameraKeyList[] outList, List<MultiCameraKeyList> multiCameraKeyList, List<CameraKey_MultiMask> multiMaskList);

	private extern void SetKeyList(ref List<CameraKey_Prefab>[] outList, List<PrefabKeyList> srcList);

	[SpecialName]
	public extern int get_CurPlayerInfoIndex();

	[SpecialName]
	public extern int get_CurRivalInfoIndex();

	[SpecialName]
	private extern void set_CurRivalInfoIndex(int value);

	private extern TargetInfo CreateTargetInfo(GameObject targetObject);

	public extern void SetPlayerTargetObject(int index, GameObject targetObject);

	public extern void SetRivalTargetObject(int index, GameObject targetObject);

	public extern void SortKeys();

	private extern void SortKeys<T>(List<T> list);

	private extern void SortKeys<T>(List<T>[] listArray);

	private static extern int CompareStartTime(CameraKeyBase a, CameraKeyBase b);

	private extern void ApplyRivalFacial(int index, float targetTime, MultiCameraKeyList multiKey);

	private extern void ApplyMultiMask(float targetTime, int multiCameraIndex);

	private extern void ApplyBackGround(float targetTime);

	private extern void ApplyMultiCamera(float targetTime);

	private extern void ApplyMultiBackGround(float targetTime, int multiCameraIndex);

	public extern void ApplyTime(float targetTime);

	public extern void ApplyTimePause(float targetTime);

	private extern void ApplyMultiCameraPause(float targetTime);

	private extern Vector3 ApplyPivot(float targetTime);

	private extern float ApplyFov(float targetTime);

	private extern Vector3 ApplyTarget(float targetTime, ref bool isFixToCameraAngle);

	private extern float ApplyRoll(float targetTime);

	private extern void ApplyShake(float targetTime, ref Vector3 shakePos, ref Vector3 shakeTarget);

	private extern T GetKey<T>(List<T> list, float targetTime);

	private extern int GetKey<T>(List<T> list, out T curKey, out T nextKey, float targetTime);

	private extern Transform GetTransform(ref TargetInfo info, ConditionalNodeType type);

	private extern InterpolateType GetDrivenInterpolateType(KeyframeCamera.InterpolationType type, ref float durationTime);

	private extern void ApplyShake(float targetTime, List<CameraKey_Shake> keyList, Camera targetCamera, ref Vector3 shakePos, ref Vector3 shakeTarget);

	private extern float ApplyRoll(float targetTime, List<CameraKey_Roll> keyList);

	private extern float ApplyFov(float targetTime, List<CameraKey_Fov> keyList);

	private extern Vector3 ApplyPivot(float targetTime, List<CameraKey_Pivot> keyList, ref TargetInfo info);

	private extern bool IsDynamicCamera();

	private extern float GetCorrectionPosYOffset([In] ref Vector3 targetPos, [In] ref TargetInfo info, float heightOffset);

	private extern Vector3 ApplyTarget(float targetTime, List<CameraKey_Target> keyList, ref TargetInfo info, ref bool isFixToCameraAngle);

	private extern bool ApplyCourseView(float targetTime, List<CameraKey_CourseView> keyList);

	private extern void ApplyNode(float targetTime, List<CameraKey_CharacterNode> keyList, ref TargetInfo info, int conditionalIndex);

	private extern void ApplyConditionalNode(float targetTime, CameraKey_CharacterNode curKey, CameraKey_CharacterNode nextKey, ref TargetInfo info, int conditionalIndex);

	private extern void ApplyOffsetNode(float targetTime, CameraKey_CharacterNode curKey, CameraKey_CharacterNode nextKey, RaceModelController model);

	private extern void ApplyFacialEffect(float targetTime, List<CameraKey_CharacterFacialEffect> keyList);

	private extern void ApplyEyeTrack(float targetTime, List<CameraKey_CharacterFacialEyeTrack> keyList, int conditionalIndex);

	private extern void ApplyEar(float targetTime, List<CameraKey_CharacterFacialEar> keyList);

	private extern void ApplyMouth(float targetTime, List<CameraKey_CharacterFacialMouth> keyList);

	private extern void ApplyEyebrow(float targetTime, List<CameraKey_CharacterFacialEyebrow> keyList);

	private extern void ApplyEye(float targetTime, List<CameraKey_CharacterFacialEye> keyList, ref TargetInfo info);

	private extern void ApplyNode(float targetTime, int conditionalIndex);

	private extern void ApplyFacial(float targetTime);

	private extern void ApplyGroundBlur(float targetTime);

	private extern void ApplyAudioListener(float targetTime);

	private extern void ApplyPrefab(float targetTime);

	private extern void ApplyColorCorrection(float targetTime);

	private extern void ResetScreenOverlayParamInterpolate(int pass, ref Parameter overlay);

	private extern void ApplyScreenOverlayParamInterpolate(CameraKey_PostFilm curKey, int pass, ref Parameter overlay, OverlayParam targetKey, OverlayParam nextKey, float rate);

	private extern void ApplyScreenOverlayParam(CameraKey_PostFilm curKey, int pass, ref Parameter overlay, OverlayParam targetKey);

	private extern void ApplyScreenOverlay(float targetTime);

	private extern void ApplyRadialBlur(float targetTime);

	private extern void ApplySunShaft(float targetTime);

	private extern void ApplyLensDistortion(float targetTime);

	private extern void ApplyFlucuarion(float targetTime);

	private extern void ApplyChromaticAberration(float targetTime);

	private extern void ApplyToneCurve(float targetTime);

	private extern void ApplyExposure(float targetTime);

	public static extern float Interpolate(KeyframeCamera.InterpolationType type, float targetTime, CameraKeyBase prev, CameraKeyBase next);

	public static extern float Interpolate(KeyframeCamera.InterpolationType type, float paramA, float paramB);

	private extern Vector3 GetNoiseOffsetXY(float value);

	private static extern float NoiseFunction(float value);

	private extern void ApplyBloom(float targetTime);

	private extern void ApplyDOF(float targetTime);

	public extern KeyframeCameraPlayer();

	private extern void <Init>b__134_0(ScriptableRenderContext _, Camera _);

	private extern void <Init>b__134_1(ScriptableRenderContext _, Camera _);
}

