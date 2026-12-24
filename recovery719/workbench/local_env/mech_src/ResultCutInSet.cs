public class ResultCutInSet
{
	public static readonly Vector2Int LEGEND_RACE_RESOLUTION;

	public static readonly Vector2Int RIVAL_RACE_RESOLUTION_1;

	public static readonly Vector2Int RIVAL_RACE_RESOLUTION_2;

	public static readonly Vector2 PLAYER_OBLIQUENESS_MIN;

	public static readonly Vector2 LEGEND_OBLIQUENESS_MIN;

	public static readonly Vector2 PLAYER_OBLIQUENESS_MAX;

	public static readonly Vector2 LEGEND_OBLIQUENESS_MAX;

	static ResultCutInSet()
	{
		//IL_0013: Expected VT, but got I8
		//IL_0021: Expected VT, but got I8
		//IL_002f: Expected VT, but got I8
		//IL_003d: Expected VT, but got F8
		//IL_004b: Expected VT, but got F8
		//IL_0059: Expected VT, but got F8
		//IL_0067: Expected VT, but got F8
		LEGEND_RACE_RESOLUTION = (Vector2Int)4398046512128L;
		RIVAL_RACE_RESOLUTION_1 = (Vector2Int)8796093024256L;
		RIVAL_RACE_RESOLUTION_2 = (Vector2Int)4398046512128L;
		PLAYER_OBLIQUENESS_MIN = (Vector2)3.433229255023207E-06;
		LEGEND_OBLIQUENESS_MIN = (Vector2)1.1920931723530258E-07;
		PLAYER_OBLIQUENESS_MAX = (Vector2)2.212525479023952E-06;
		LEGEND_OBLIQUENESS_MAX = (Vector2)1.7547611111723426E-06;
	}
}

public class ResultCutInSet
{
	private const string LABEL_IN = null;

	private const int PLAYER_BG_CAMERA_DEPTH = default(int);

	private const int LEGEND_BG_CAMERA_DEPTH = default(int);

	private const int PLAYER_CHARA_CAMERA_DEPTH = default(int);

	private const int LEGEND_CHARA_CAMERA_DEPTH = default(int);

	private RaceResultCutInHelper _resultCutInHelper;

	private RenderTexture _cutinRenderTexture;

	private GameObject _parent3D;

	private GameObject _parent2D;

	private bool _isPlayer;

	private GameObject _cutinCameraObjectChara;

	private Camera _cutinCameraChara;

	private CameraController _cameraController;

	private GameObject _cutinCameraObjectBg;

	private Camera _cutinCameraBg;

	private Canvas _cutinBgCanvas;

	private RawImageCommon _cutinBgImage;

	private FlashPlayer _resultFlashBg;

	private CutInModelController _resultCutinModelController;

	private GameObject _particleObj;

	private bool _isTakeSnapShot;

	private bool _isSkipUpdate;

	private Coroutine _animationCoroutine;

	[SpecialName]
	public extern RaceResultCutInHelper get_ResultCutInHelper();

	[SpecialName]
	public extern RenderTexture get_CutinRenderTexture();

	[SpecialName]
	public extern bool get_IsTakeSnapShot();

	[SpecialName]
	public extern bool get_IsNeedUpdate();

	public extern IEnumerator CreateResultCuttCoroutine(RenderTexture renderTextureWithAA, LayerIndex layer3D, LayerIndex layer2D, bool isPlayer, GallopCharacterImageEffectParameter imageEffectOriginal, int charaId, int cardId, int dressId, int zekkenNo, RaceResultCuttType raceResultCuttType, RaceType raceType, bool isEnv, int raceId, Grade grade, int horseCount, RaceResultSwapMotionData resultSwapData);

	public extern void StopCutInCameraChara();

	public extern void PlayAnimation();

	public extern void AlterUpdate();

	public extern void AlterLateUpdate();

	public extern void Destroy();

	public extern ResultCutInSet();
}

