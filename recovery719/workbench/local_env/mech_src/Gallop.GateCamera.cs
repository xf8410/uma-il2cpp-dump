public class GateCamera : MonoBehaviour
{
	public const float PLAYER_CAMERA_VIEWPORT_Y = 0.525f;

	public const float PLAYER_CAMERA_VIEWPORT_H = 0.22f;

	public const int FAVORITE_HORSE_NUM = 2;

	private const int OWNED_HORSE_CAMERA_DEPTH = 3;

	public const float DEFAULT_FAR_CLIP = 1250f;

	private CameraPhase _cameraPhase;

	private Quaternion _cameraPhaseCacheRotation;

	private Camera _camera;

	public RaceIntroCameraData CameraData;

	private const float titleCameraY = 1.25f;

	public float titleCameraZ;

	public float titleCameraPitch;

	public float titleCameraYawPerHorse;

	public float titleCameraFOV;

	public bool IsEnableRectChange;

	private float _titleCameraSpeed;

	private Quaternion _leftRotation;

	private Quaternion _rightRotation;

	private Vector4[] favCameraAxis;

	private float introSlidePerHorse;

	private GameObject _calculator;

	private GameObject _gateCamObj_root;

	private Transform _gateCamObjRootTransform;

	private GameObject _playerCameraObjRoot;

	private GameObject _favoriteCameraObjRoot;

	private bool _needRotationFix;

	private Vector3 _zoomOutStartPos;

	private Vector3 _zoomOutMiddlePos;

	private Vector3 _zoomOutEndPos;

	private Camera _frontCamera;

	private CameraFrustum _frontCameraFrustum;

	private Gallop.RenderPipeline.CameraData _favoriteRootCameraData;

	private Camera _gateCameraRender;

	private Camera _playerCamera;

	private CameraFrustum _playerCameraFrustum;

	private CourseHierarchyBillboardController _playerBillboard;

	private Camera _firstCamera;

	private Vector3 _firstTargetPos;

	private CameraFrustum _firstCameraFrustum;

	private CourseHierarchyBillboardController _firstCameraBillboard;

	private Camera _secondCamera;

	private CameraFrustum _secondCameraFrustum;

	private CourseHierarchyBillboardController _secondCameraBillboard;

	private int _cameraSlideMoveDirX;

	private int _cameraSlideDefaultPosDirX;

	private float _posXOffset;

	private float _phaseTime;

	private int _cullingMask;

	private bool _isRestoreCaemraActive;

	private bool _isRestorePlayerCaemraActive;

	private bool _isRestoreFirstCaemraActive;

	private bool _isRestoreSecondCaemraActive;

	private RenderingManager _renderingManager;

	private FavoriteCameraType _favoriteCameraType;

	private Stack<int> numStack;

	private const float RightRotationY = 180f;

	[SpecialName]
	public extern Transform get_GateCamObjRootTransform();

	[SpecialName]
	public extern Camera get_GateRenderCamera();

	private extern void Awake();

	private extern Vector3 getGateCameraPosition(int horseIndex);

	private static extern float CalcGateOffsetX(int horseIndex, RaceInfo raceInfo);

	private extern float[] getGateCameraAxis();

	private extern void OnRenderGateCamera(Camera camera, CommandBuffer cmd, CustomRenderPass renderPass, ScriptableRenderContext context, ref RenderingData renderingData);

	private extern void OnUpdateGateCameraObject(CourseHierarchyBillboardController billboard);

	private extern void OnCustomRender(CustomRenderPass renderPass, ScriptableRenderContext context, ref RenderingData renderingData);

	private extern GameObject Init3rdFocusHorse();

	private extern GameObject Init1stAnd2ndFocusHorse();

	public extern Camera GetCamera(CameraType type);

	public extern void SetFirstCameraEnable(bool enable);

	public extern void SetFirstCameraViewportHeight(float height);

	public extern void SetFirstCameraViewport(Rect rect);

	public extern Rect GetFirstCameraViewport();

	public extern void SetFirstCameraFov(float fov);

	public extern float GetFirstCameraFov();

	public extern void SetFirstCameraNear(float near);

	public extern void SetFirstCameraFar(float far);

	public extern void SetFirstCameraTarget();

	public extern void SetFirstCameraPosition(Vector3 pos);

	public extern Vector3 GetFirstCameraPosition();

	public extern void SetFirstCameraOffset(Vector3 offset);

	public extern void SetFirstCameraRotation(Vector3 rot);

	public extern Quaternion GetFirstCameraRotation();

	public extern void SetSecondCameraEnable(bool enable);

	public extern void SetSecondCameraPosition(Vector3 pos);

	public extern Vector3 GetSecondCameraPosition();

	public extern void SetSecondCameraOffset(Vector3 offset);

	public extern void SetSecondCameraRotation(Vector3 rot);

	public extern Quaternion GetSecondCameraRotation();

	public extern void SetSecondCameraFov(float fov);

	public extern Rect GetSecondCameraViewport();

	public extern void SetSecondCameraViewport(Rect rect);

	public extern void Initialize();

	private extern void SetRenderFlag(FavoriteCameraType type, bool enable);

	private extern void InitRenderCamera();

	public extern void InternalInit();

	private extern void FinalizeGateObject();

	public extern void waitAndDeactivate();

	private extern void GetBillboardController(Camera camera, out CourseHierarchyBillboardController billboard);

	private extern void SetCamera();

	public extern void SetGateCameraEnable(bool isEnable);

	public extern void moveToStartGate();

	public extern void AlterUpdate(float deltaTime);

	private extern void UpdateGateInCameraNearFar();

	public extern void UpdateFrustumCorner();

	public extern bool IsInsideBoundsFromFrustum(ref Bounds bounds);

	public extern void SetPhase(CameraPhase phase);

	private extern float GetOverWriteGateFootSlideCameraStartPositionXPerHorseValue();

	private extern float GetOverWriteGateFaceSlideCameraStartPositionXPerHorseValue();

	public extern void SetFootSlideCamera(int numHorse);

	public extern void SetFaceSlideCamera(int numHorse);

	public extern void SetPlayerFocusCamera();

	public extern Camera GetPlayerFocusCamera();

	public extern bool IsGateCamera(Camera camera);

	public extern void SetFrontCamera();

	public extern void SetFrontCameraFov(float fov);

	public extern void SetFavoriteFocusCamera();

	public extern void SetZoomOut1Camera(int numHorse);

	public extern void SetZoomOut2Camera();

	public extern void SetGateOpenCamera();

	public extern void DeactivateAllCamera();

	public extern void DeactivateAndStoreAllCamera();

	public extern void RestoreAllCamera();

	public extern GateCamera();
}

