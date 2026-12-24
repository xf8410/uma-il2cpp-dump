public class RaceResidentCrowdController
{
	public static readonly string[] CROWD_CUESHEET_NAME_ARRAY;

	public static readonly string[] CROWD_CUE_NAME_ARRAY;

	private Dictionary<, > CROWD_MODE_BUS_PARAM_SET_NAME_DIC;

	private Dictionary<, > OVERRIDE_CROWD_MODE_BUS_PARAM_SET_FOR_DYNAMIC_CAMERA_NAME_DIC;

	static RaceResidentCrowdController()
	{
		//IL_0350: Expected I4, but got Obj
		CROWD_CUESHEET_NAME_ARRAY = new string[12]
		{
			"snd_sfx_kansei_solo", "snd_sfx_kansei_SS", "snd_sfx_kansei_S", "snd_sfx_kansei_M", "snd_sfx_kansei_L", "snd_sfx_applause_S", "snd_sfx_kansei_paris_S", "snd_sfx_kansei_paris_M", "snd_sfx_kansei_paris_L", "snd_sfx_kansei_sap_S",
			"snd_sfx_kansei_sap_M", "snd_sfx_kansei_sap_L"
		};
		CROWD_CUE_NAME_ARRAY = new string[12]
		{
			"snd_sfx_Crowd_Control_solo01", "snd_sfx_Crowd_Control_SS01", "snd_sfx_Crowd_Control_S01", "snd_sfx_Crowd_Control_M01", "snd_sfx_Crowd_Control_L01", "snd_sfx_Applause_Control_S01", "snd_sfx_Crowd_Control_paris_S01", "snd_sfx_Crowd_Control_paris_M01", "snd_sfx_Crowd_Control_paris_L01", "snd_sfx_Crowd_Control_sap_S01",
			"snd_sfx_Crowd_Control_sap_M01", "snd_sfx_Crowd_Control_sap_L01"
		};
		RaceResidentCrowdController.static_10 = new Dictionary<int, RaceBusType>
		{
			{
				0,
				RaceBusType.Null
			},
			{
				1,
				RaceBusType.Fanfare
			},
			{
				2,
				RaceBusType.GateIn
			},
			{
				3,
				RaceBusType.StartWait
			},
			{
				4,
				RaceBusType.PhaseStart
			},
			{
				5,
				RaceBusType.PhaseMiddle
			},
			{
				6,
				RaceBusType.FinalCorner
			},
			{
				7,
				RaceBusType.PhaseLastAndStraight
			},
			{
				8,
				(RaceBusType)typeof(!!0)
			},
			{
				9,
				RaceBusType.Goal
			},
			{
				10,
				RaceBusType.OverRun
			},
			{
				11,
				RaceBusType.OverRun
			}
		};
		RaceResidentCrowdController.static_18 = new Dictionary<int, RaceBusType> { 
		{
			9,
			RaceBusType.GoalDynamicCamera
		} };
	}
}

