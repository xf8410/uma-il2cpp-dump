public class JikkyouVoiceLoader
{
	private const string CUESHEET_FMT_ACTORID = "{0:D2}";

	private const string CUESHEET_PREFIX_JKY = "snd_voi_jky_{0:D2}_";

	private const string CUESHEET_PREFIX_CMT = "snd_voi_cmt_{0:D2}_";

	public static readonly string[] CUESHEET_FMT_COMMON;

	public static readonly string[] CUESHEET_FMT_WAKU_BAN;

	public static readonly string[] CUESHEET_FMT_BAN;

	public static readonly string[] CUESHEET_FMT_POP;

	public static readonly string[] CUESHEET_FMT_BASIN;

	public static readonly string[] CUESHEET_FMT_NUM;

	public static readonly string[] CUESHEET_FMT_CATEGORY;

	public static readonly string[] CUESHEET_FMT_HORSENAME;

	public static readonly string[] CUESHEET_FMT_COURSE;

	public static readonly string[] CUESHEET_FMT_RACE;

	private List<> _loadedCueSheets;

	private Dictionary<, > _cueSheetSingle;

	private Dictionary<, > _cueSheetHorseName;

	private Dictionary<, > _cueSheetRace;

	private Dictionary<, > _cueSheetRaceHorse;

	private List<> _cueIdCueSheetDict;

	public static ActorId _actorIdJikkyou;

	public static ActorId _actorIdComment;

	static JikkyouVoiceLoader()
	{
		CUESHEET_FMT_COMMON = new string[2] { "snd_voi_jky_{0:D2}_{1:D7}", "snd_voi_cmt_{0:D2}_{1:D7}" };
		CUESHEET_FMT_WAKU_BAN = new string[2] { "snd_voi_jky_{0:D2}_wbn", "snd_voi_cmt_{0:D2}_wbn" };
		CUESHEET_FMT_BAN = new string[2] { "snd_voi_jky_{0:D2}_ubn", "snd_voi_cmt_{0:D2}_ubn" };
		CUESHEET_FMT_POP = new string[2] { "snd_voi_jky_{0:D2}_pop", "snd_voi_cmt_{0:D2}_pop" };
		CUESHEET_FMT_BASIN = new string[2] { "snd_voi_jky_{0:D2}_bsn", "snd_voi_cmt_{0:D2}_bsn" };
		CUESHEET_FMT_NUM = new string[2] { "snd_voi_jky_{0:D2}_num", "snd_voi_cmt_{0:D2}_num" };
		CUESHEET_FMT_CATEGORY = new string[2] { "snd_voi_jky_{0:D2}_cat", "snd_voi_cmt_{0:D2}_cat" };
		CUESHEET_FMT_HORSENAME = new string[2] { "snd_voi_chara_jky_{0:D2}_{1:D4}", "snd_voi_chara_cmt_{0:D2}_{1:D4}" };
		CUESHEET_FMT_COURSE = new string[2] { "snd_voi_jky_{0:D2}_crs", "snd_voi_cmt_{0:D2}_crs" };
		CUESHEET_FMT_RACE = new string[2] { "snd_voi_jky_race_{0:D2}_{1:D5}", "snd_voi_cmt_race_{0:D2}_{1:D5}" };
		List<string> static_ = new List<string>();
		JikkyouVoiceLoader.static_50 = static_;
		Dictionary<int, string[]> static_2 = new Dictionary<int, string[]>();
		JikkyouVoiceLoader.static_58 = static_2;
		Dictionary<int, string[]> static_3 = new Dictionary<int, string[]>();
		JikkyouVoiceLoader.static_60 = static_3;
		Dictionary<int, string> static_4 = new Dictionary<int, string>();
		JikkyouVoiceLoader.static_68 = static_4;
		Dictionary<int, string[]> static_5 = new Dictionary<int, string[]>();
		JikkyouVoiceLoader.static_70 = static_5;
		List<Dictionary<int, string>> list = new List<Dictionary<int, string>>();
		Dictionary<int, string> dictionary = new Dictionary<int, string>();
		int version = list._version;
		Dictionary<int, string>[] items = list._items;
		int version2 = version + 1;
		list._version = version2;
		int size = list._size;
		int num = items.Length;
		if (size < num)
		{
			int size2 = size + 1;
			list._size = size2;
			items[size] = dictionary;
		}
		else
		{
			list.AddWithResize(dictionary);
		}
		Dictionary<int, string> dictionary2 = new Dictionary<int, string>();
		int version3 = list._version;
		Dictionary<int, string>[] items2 = list._items;
		int version4 = version3 + 1;
		list._version = version4;
		int size3 = list._size;
		int num2 = items2.Length;
		if (size3 < num2)
		{
			int size4 = size3 + 1;
			list._size = size4;
			items2[size3] = dictionary2;
		}
		else
		{
			list.AddWithResize(dictionary2);
		}
		JikkyouVoiceLoader.static_78 = list;
		_actorIdJikkyou = ActorId.Null;
	}
}

