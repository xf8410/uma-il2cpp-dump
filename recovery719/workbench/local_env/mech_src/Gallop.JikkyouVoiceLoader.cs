public class JikkyouVoiceLoader
{
	public static extern void Load();

	public static extern void Release();

	public static extern bool IsLoading();

	public static extern List<string> GetDownloadCueSheetNameList(RaceType raceType, List<int> charaIds, List<int> raceIds, JikkyoSceneType type, Mode bootMode);

	private static extern List<int> GetJkyActorIdList(Mode bootMode);

	public static extern void RegisterCueSheetDictionary(RaceJikkyoBaseCache jikkyoBaseCache, RaceInfo raceInfo, JikkyoSceneType type);

	private static extern void RegisterSingleCueSheet(List<string> resultList, SingleCueSheetId id, string[] cueSheetNameFormat, Mode bootMode, bool needsComment);

	private static extern void RegisterSingleCueSheet(SingleCueSheetId id, string[] cueSheetNameFormat, bool needsComment);

	public static extern List<string> GetCueSheets();

	public static extern string GetCueSheetNameHorse(int charaID, JikkyoType type);

	public static extern bool ExistCueSheetNameHorse(int charaID, JikkyoType type);

	private static extern bool ExistJikkyoCueSheet(string cueSheetName);

	public static extern string GetCueSheetNameCommon(JikkyoType type, int cueId);

	public static extern bool ExistCueSheetNameCommon(JikkyoType type, int cueId);

	public static extern string GetCueSheetNameCommon(JikkyoType type, Tension tension);

	private static extern string _GetCueSheetNameSingle(int cmnSheetId, JikkyoType type);

	public static extern string GetCueSheetNameWakuBan(JikkyoType type);

	public static extern string GetCueSheetNameBan(JikkyoType type);

	public static extern string GetCueSheetNamePop(JikkyoType type);

	public static extern string GetCueSheetNameBasin(JikkyoType type);

	public static extern string GetCueSheetNameHorseNum(JikkyoType type);

	public static extern string GetCueSheetNameCategory(JikkyoType type);

	public static extern string GetCueSheetNameCourse(JikkyoType type);

	public static extern string GetCueSheetNameRace(int raceId, JikkyoType type);

	private static extern string _GetCueSheetNamesRace(int raceId);

	public static extern void GetRaceNameCueSheetInfo(int raceId, out int retRaceId, out string retRaceName, out string retCueId, out string retCueIdWo);

	private static extern bool GetRaceNameCueSheetInfoInternal(int raceId, out int retRaceId, out string retRaceName, out string retCueId, out string retCueIdWo);

	private static extern void SetupActorId(RaceType raceType);

	private static extern bool IsSingleModeScenarioFree(RaceType raceType);

	private static extern bool IsSingleModeScenarioRaceVenus(RaceType raceType);

	public static extern int GetActorId(JikkyoType type);

	public extern JikkyouVoiceLoader();
}

