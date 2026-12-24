public class RaceSoundReplay : IRaceSound
{
	private const float EnvironmentSeFadeInTime = 2f;

	private const float EnvironmentSeFadeOutTime = 5f;

	private const float GROUP_FOOT_SE_DELAY_SEC = 0.4f;

	public const float AISAC_NEAR = 0f;

	public const float AISAC_FAR = 1f;

	private const int HORSE_GROUP_NUM = 4;

	private const string SKILL_CUTIN_SHEET = "snd_sfx_{0}";

	private AudioPlayback _playbackEnvironmentSe;

	private bool _isInitialized;

	private IRaceBGMController _BGMController;

	private AudioPlayback _fanfarePlayback;

	private AudioPlayback _fanfareSePlayback;

	private IRaceEventCrowdController _eventCrowdController;

	private IRaceResidentCrowdController _residentCrowdController;

	private float _delay3DSoundTime;

	private bool _isRequest3DSound;

	private HorseGroupSEObject[] _horseSEObject;

	private bool _isEnableRaceSound;

	public extern void Update(float deltaTime);

	public extern void Initialize(IRaceBGMController bgmController);

	public extern void Release();

	private extern IRaceResidentCrowdController CreateResidentCrowdController();

	private extern IRaceEventCrowdController CreateEventCrowdController();

	public extern void PlayFirstBGM();

	public extern void StopBGM();

	public extern void PlayBGMForWinningCircle();

	public extern float GetBGMVolume();

	public extern void SetBGMVolume(float volume, float fadeSec);

	private extern void UpdateBgm(float deltaTime);

	public extern void PlayGateOpen();

	private extern AudioId GetGateOpenSEAudioId(RaceInfo raceInfo);

	private static extern int GetFootSeIndex(GroundType type, SEPriority priority, bool isLeftLeg, bool isDynamicCamera);

	public static extern string GetFootSeCueSheet(GroundType type, SEPriority priority, bool isLeftLeg, bool isDynamicCamera);

	public extern void PlayGroupFootSE();

	public extern void End3DSound();

	public extern void StopAllSE();

	public extern void SkipRaceTitle();

	public extern void SkipGateIn();

	public extern void OnStartDash();

	public extern void OnSkipToLast();

	public extern void OnSkipToResult();

	public extern void PlayFanfare(string cueSheetName, string cueName);

	public extern bool IsPlayingFanfare();

	public extern void StopFanfare();

	public extern void PlayResidentCrowd();

	public extern void StopResidentCrowd();

	public extern void ChangeResidentCrowdMode(CrowdMode mode);

	public extern void SetBusParamByCrowdMode(CrowdMode mode);

	public extern void PlayEventCrowd(CrowdEventType type);

	private extern void StopEventCrowd();

	public extern void SetEventCrowdAisac(uint controlID, float controlValue);

	private extern void UpdateEventCrowd(float deltaTime);

	private extern void UpdateResidentCrowd(float deltaTime);

	public static extern string GetSkillCutInCueSheet(string cutInName);

	public extern void PlayEnvironmentSe(Weather weather);

	private extern void PlayEnvironmentSeStoryRace(Weather weather);

	private extern void PlayEnvironmentSeRace(Weather weather);

	public extern void StopEnvironmentSe();

	private extern void Update3DSound(float deltaTime);

	public extern bool IsPlayHorseGroupSE();

	public extern bool IsEnable3DSound();

	public extern void UpdateHorseGroupVolume(HorseGroupSE group, float deltaTime);

	public extern void EnableHorseGroupVolume(HorseGroupSE group, bool isEnable);

	public extern void SetHorseGroupAisac_NearCharaNum(int nearCharaNum);

	public extern void PlayHorseGroupSE();

	private extern void PlayHorseGroupSE(HorseGroupSE groupSE);

	private static extern FootSeType ConvertToFootSeType(HorseGroupSE groupSe);

	private extern void CalcInterpolateParameter(int index, Vector3 position, float interpolateTime, float totalSquare, float minThresholdSquare, float minThreshold, float maxThreshold);

	public extern void SetHorseGroupSEPosition(HorseGroupSE group, Vector3 position, float deltaTime);

	public extern void StopHorseGroupSE();

	public extern void Pause();

	public extern void Resume();

	public static extern float CalcFootSEAisac(Vector3 position, Vector3 listenerPosition);

	public extern void SetEnableRaceSound(bool isEnable);

	public extern RaceSoundReplay();
}

