public sealed class RaceResidentCrowdController : IRaceResidentCrowdController
{
	private const float AISAC_VALUE_NULL = 0f;

	private const float AISAC_VALUE_PLAY = 0.5f;

	public const float FADE_OUT_TIME = 3f;

	private const float FADE_IN_TIME = 0f;

	private const int AISAC_CONTROL_ID = 3;

	private const int AISAC_CONTROL_ID2 = 20;

	private const int AISAC_CONTROL_ID_RACE_RATE = 16;

	private const int UNLOCK_RACE_SPECIAL_EFFECT_AISAC_CONTROL_ID = 22;

	private CrowdSoundType <Type>k__BackingField;

	private CrowdMode <Mode>k__BackingField;

	private AudioPlayback _playback;

	private readonly IRaceHorseAccessor _horseAccessor;

	private readonly int _goalBeforeDistance;

	private readonly float[] _aisacValueArray;

	private readonly float[] _aisacInterpSecArray;

	private readonly string _cueSheetName;

	private readonly string _cueName;

	private List<(float, CrowdMode)> _cachedCrowdModeSetList;

	private float _aisacCur;

	private float _aisacFrom;

	private float _aisacTo;

	private float _aisacInterpSec;

	private float _aisacInterpSecMax;

	private RaceBusType _prebBusType;

	[SpecialName]
	public extern CrowdSoundType get_Type();

	[SpecialName]
	private extern void set_Type(CrowdSoundType value);

	[SpecialName]
	public extern CrowdMode get_Mode();

	[SpecialName]
	private extern void set_Mode(CrowdMode value);

	public extern RaceResidentCrowdController(IRaceHorseAccessor horseAccessor, CrowdSoundType type, float[] aisacValueArray, float[] aisacInterpSecArray, int goalBeforeDistance);

	public extern void Update(float deltaTime);

	private extern void UpdateModeChange(float deltaTime);

	private extern void UpdateAisacInterp(float deltaTime);

	private static extern float CalcAisacAudienceDistanceRate(float curRaceDistance);

	public extern void Play();

	public extern void Stop(float fadeTime);

	public extern void ChangeMode(CrowdMode mode);

	private extern void SetAisacImmediately(float aisac);

	public extern void SetBusParamByCrowdMode(CrowdMode mode);

	public extern void DisableAllBusParam();

	private extern float GetAisacValue(CrowdMode mode);

	private extern float GetAisacInterpSec(CrowdMode mode);

	public static extern CrowdSoundType GetRaceCrowdType(RaceInfo raceInfo);

	public static extern string GetCrowdCueSheetName(RaceInfo raceInfo);

	private static extern string GetCrowdCueSheetName(CrowdSoundType type);

	private static extern string GetCrowdCueName(CrowdSoundType type);
}

