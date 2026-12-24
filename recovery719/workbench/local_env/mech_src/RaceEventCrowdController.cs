public class RaceEventCrowdController
{
	public static readonly string[] CROWD_EVENT_CUE_NAME_ARRAY;

	public static readonly string[] VERY_FEW_CROWD_EVENT_CUE_NAME_ARRAY;

	public static readonly string[] CLAP_CROWD_EVENT_CUE_NAME_ARRAY;

	public static readonly string[] PARIS_CROWD_EVENT_CUE_NAME_ARRAY;

	public static readonly string[] SAP_CROWD_EVENT_CUE_NAME_ARRAY;

	static RaceEventCrowdController()
	{
		CROWD_EVENT_CUE_NAME_ARRAY = new string[5] { "snd_sfx_race_posi", "snd_sfx_race_nega", "snd_sfx_race_normal", "snd_sfx_race_gaya_goal", "snd_sfx_race_gaya_lastcorner" };
		string empty = string.Empty;
		string empty2 = string.Empty;
		string empty3 = string.Empty;
		VERY_FEW_CROWD_EVENT_CUE_NAME_ARRAY = new string[5] { empty, empty2, empty3, "snd_sfx_race_gaya_legend_goal", "snd_sfx_race_gaya_legend_lastcorner" };
		CLAP_CROWD_EVENT_CUE_NAME_ARRAY = new string[5] { "snd_sfx_race_applause_posi", "snd_sfx_race_applause_nega", "snd_sfx_race_applause_normal", "snd_sfx_race_applause_goal", "snd_sfx_race_applause_lastcorner" };
		PARIS_CROWD_EVENT_CUE_NAME_ARRAY = new string[5] { "snd_sfx_race_paris_posi", "snd_sfx_race_paris_nega", "snd_sfx_race_paris_normal", "snd_sfx_race_gaya_paris_goal", "snd_sfx_race_gaya_paris_lastcorner" };
		SAP_CROWD_EVENT_CUE_NAME_ARRAY = new string[5] { "snd_sfx_race_sap_posi", "snd_sfx_race_sap_nega", "snd_sfx_race_sap_normal", "snd_sfx_race_gaya_sap_goal", "snd_sfx_race_gaya_sap_lastcorner" };
	}
}

