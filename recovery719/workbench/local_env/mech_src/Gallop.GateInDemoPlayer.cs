public abstract class GateInDemoPlayer
{
	private const float WALK_SPEED = 1.5015f;

	protected const int POSITION_NUM = 3;

	protected const int TEAM_MEMBER_NUM = 3;

	protected const int CUT_NO1 = 1;

	protected const int CUT_NO2 = 2;

	protected const int CUT_END = 3;

	protected const string CAMERA_MOTION_ROOTNAME = "GateInDemoCameraRoot";

	protected const string CAMERA_MOTION_PARENT = "GateInDemoCameraParent";

	public const string CHAMPIONS_MOTION_NAME_OPTION_FORMAT = "_{0:D2}{1}";

	public const int CHAMPIONS_MOTION_BEGIN_INDEX = 1;

	protected const float TOTAL_CUT_TIME = 3f;

	protected bool _isBackupDofEnable;

	protected DofFocalType _backupDofFocalType;

	protected DOFParam _backupDemoData;

	protected SinglePlayableAnimator _playableAnimator;

	protected GameObject _cameraMotionParent;

	protected GameObject _cameraMotionRoot;

	protected Transform _cameraMotionTransform;

	protected Vector3 _gatePosition;

	protected Quaternion _gateRotation;

	protected float _initialFov;

	protected Transform _targetTransform;

	protected Camera _targetCamera;

	protected Vector3 _targetParentPosition;

	protected Quaternion _targetParentRotation;

	protected Vector3[] _targetPositionArray;

	protected Vector3[] _startPositionArray;

	protected RaceViewReplay _raceView;

	protected global::CameraParam _cameraParam;

	protected System.Action _onChangeCallbackGoToCut2;

	protected float _walkGateInAngleOffset;

	protected bool _isNeedApplyAngleOffsetForCamera;

	public const ResourceHash GATEINDEMO_RESOURCE_HASH = default(ResourceHash);

	protected bool _isLandscape;

	protected bool _isEnableCut1LandscapeCameraOffset;

	protected bool _isEnableCut2LandscapeCameraFov;

	protected bool _isEnableDof;

	[SpecialName]
	public abstract bool get_IsFinish();

	public abstract void AlterUpdate(float deltaTime);

	public abstract void Skip();

	[SpecialName]
	protected abstract float get_Cut2LandscapeCameraFov();

	protected abstract void GotoCut2();

	public extern void Initialize(RaceViewReplay view, GateInDemoParam paramData, global::CameraParam cameraParam, System.Action onChangeCallbackGoToCut2);

	protected abstract void OnInitialize(RaceViewReplay view, GateInDemoParam paramData);

	protected virtual extern void SetCameraNearFar(int cutNo);

	public virtual extern void Release();

	protected extern void FlushDofParam(DOFParam demoDofParam);

	protected extern void RestoreDofParam();

	protected extern void BackupDofParam();

	protected extern void UpdateCamera(float time);

	protected extern Vector3 CalcNearDistance(GateInDemoParam param, Vector3 forward, Vector3 startOffset, Vector3 sideStartOffset);

	protected extern bool IsFrontFrame(int horseIndex);

	protected extern int GetPositionOffsetFromFrameNo(int horseIndex, int horseNum);

	protected extern int GetPositionOffsetFromGroupFrameNo(int horseIndex, int horseNum);

	public static extern GateInDemoAssetPathReferenceData LoadAssetPathReferenceData();

	protected extern AnimationClip LoadBodyMotion(int raceInstanceId, ModelController controller, int cutNo, bool isMyhorse);

	protected extern DrivenKeyAnimation LoadFacialMotion(int raceInstanceId, ModelController controller, int cutNo);

	protected extern DrivenKeyAnimation LoadFacialEarMotion(int raceInstanceId, ModelController controller, int cutNo);

	public static extern string GetRaceGateInDemoBodyPath(int dressId, int raceInstanceId, DefaultPersonalityType personality, int cutNo, string option);

	public static extern string GetPositionName(Position pos);

	protected extern AnimationClip LoadBodyTeamMotion(int raceInstanceId, ModelController controller, int cutNo, Position pos, bool isMyHorse, GateInDemoAssetPathReferenceData referenceData);

	protected extern DrivenKeyAnimation LoadFacialTeamMotion(int raceInstanceId, ModelController controller, int cutNo, Position pos);

	protected extern DrivenKeyAnimation LoadFacialEarTeamMotion(int raceInstanceId, ModelController controller, int cutNo, Position pos);

	protected extern GateInDemoMotionParam LoadDemoMotionParam(int raceInstanceId, ModelController controller, int cutNo, Position pos);

	protected extern AnimationClip LoadBodyChampionsMotion(int raceInstanceId, ModelController controller, int cutNo, Position pos, int subMotionNo, bool isPersonality, bool isMyHorse, GateInDemoAssetPathReferenceData referenceData);

	protected extern DrivenKeyAnimation LoadFacialChampionsMotion(int raceInstanceId, ModelController controller, int cutNo, int subMotionNo, bool isPersonality, Position pos);

	protected extern DrivenKeyAnimation LoadFacialEarChampionsMotion(int raceInstanceId, ModelController controller, int cutNo, int subMotionNo, bool isPersonality, Position pos);

	protected extern AnimationClip LoadExtendBodyMotion(Position pos);

	protected extern AnimationClip LoadCameraMotion(int raceInstanceId, int cutNo);

	protected extern void CreateCameraTargetObject(int assetPathId, int cutNo, Transform parent);

	protected extern void GetInstanceID(int defaultId, int assetDefaultId, out int instanceId, out int assetPathId);

	protected extern void GetInstanceID(int defaultId, out int instanceId, out int assetPathId);

	protected extern float GetWalkMotionSpeed(int index);

	protected extern GateInDemoPlayer();
}

