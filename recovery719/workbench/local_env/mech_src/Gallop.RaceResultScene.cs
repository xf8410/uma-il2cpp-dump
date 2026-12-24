public class RaceResultScene : MonoBehaviour
{
	public const int MULTI_RESULT_NUM = 2;

	private const int FIRST_HORSE_INDEX = 0;

	public const int AttachPositionNo = 0;

	private const float TEAM_RESULT_CAMERA_FOV = 40f;

	private const float TEAM_RESULT_CAMERA_FAR_CLIP_PLANE = 1500f;

	private const int DEFAULT_STAND_MOTION_SET_ID = 9;

	private Transform _rootTransform;

	private Transform _standPosition;

	private CutInModelController[] _modelControllerArray;

	private IHorseRaceInfo[] _horseInfoArray;

	private EditableCharacterBuildInfo[] _buildInfoArray;

	private RaceResultCutInHelper[] _resultCutInHelperArray;

	private MaskInfo[] _resultMaskArray;

	private Transform _cutInRootTransform;

	private GameObject _resultPanel;

	private SimpleModelController[] _simpleModelControllerArray;

	private Camera[] _teamResultCameraArray;

	private Vector2[] <ModelViewPortPosArray>k__BackingField;

	private bool _isInitialize;

	private bool _isEndTimeline;

	private int _asyncLoadRequest;

	private List<DelayPlayDesc> _delayList;

	private string _resultCuttSeCueSheet;

	private AudioPlayback _resultCuttSePlayback;

	private AudioPlayback _resultCuttVoicePlayback;

	private bool _isPlayCutin;

	private bool _isPause;

	private RaceResultProxy _cacheProxy;

	[SpecialName]
	public extern Transform get_StandPosition();

	[SpecialName]
	public extern void set_StandPosition(Transform value);

	[SpecialName]
	public extern Vector2[] get_ModelViewPortPosArray();

	[SpecialName]
	private extern void set_ModelViewPortPosArray(Vector2[] value);

	[SpecialName]
	private extern Camera get_MainCamera();

	public extern void Release();

	public extern void SetupCapture();

	public extern void SetupTeamCapture();

	public extern void SetupSingleModeScenarioTeamCapture();

	public extern void SetupHeroesTeamCapture();

	private extern void SetupTeamCaptureInternal(RoundResultType roundResult);

	public extern void EndTeamCapture();

	public extern void ReleaseTeamResult();

	public extern void OnDestroy();

	private extern IHorseRaceInfo GetResultTargetTopHorseInfo();

	public static extern int GetResultCuttFinishOrder(HorseData horseData);

	private extern IEnumerator OnInit(bool isForceSkip);

	public extern IEnumerator Skip();

	private extern void InitDelayPlay();

	private extern IHorseRaceInfo[] GetResultTargetHorseArray();

	private extern IEnumerator OnSetup();

	private extern void OnLoadedModel(GameObject loadModel);

	private extern IEnumerator OnLoad();

	private extern void OnTimelinePreCull(RaceResultCutInHelper cutIn);

	private extern void OnTimelinePostRender(RaceResultCutInHelper cutIn);

	private extern IEnumerator RaceResultProcess(System.Action onPlayed);

	public static extern int GetMotionVariationId(int charaId);

	public static extern int GetMotionVariationId(CharacterBuildInfo buildInfo);

	public extern void PlayFinishOrderAnim(System.Action onPlayed);

	public extern bool IsEndFinishOrderAnim();

	public static extern void UpdateRenderSettings();

	public extern void AlterLateUpdate();

	private extern bool AlterLateUpdateCutIn();

	public extern void AlterUpdate();

	private extern void AlterUpdateCutIn();

	public extern void PauseResultCutin(Action<bool> onPause);

	private extern void UpdateDelayPlay();

	public static extern AnimationClip LoadMaskClip(int resultNum, int topFinishOrder);

	public static extern bool LoadMask(int resultNum, ref MaskInfo[] maskArray, AnimationClip maskAnimation);

	[SpecialName]
	public extern RaceResultProxy get_AutoPlayProxy();

	public extern RaceResultScene();
}

