public class MasterRaceDatabase : AbstractMasterDatabase
{
	private MasterRace <masterRace>k__BackingField;

	private MasterRaceMotivationRate <masterRaceMotivationRate>k__BackingField;

	private MasterRaceProperDistanceRate <masterRaceProperDistanceRate>k__BackingField;

	private MasterRaceProperRunningstyleRate <masterRaceProperRunningstyleRate>k__BackingField;

	private MasterRaceProperGroundRate <masterRaceProperGroundRate>k__BackingField;

	private MasterRaceBibColor <masterRaceBibColor>k__BackingField;

	private MasterRaceCourseSet <masterRaceCourseSet>k__BackingField;

	private MasterRaceSingleModeTeamStatus <masterRaceSingleModeTeamStatus>k__BackingField;

	private MasterRaceCourseSetStatus <masterRaceCourseSetStatus>k__BackingField;

	private MasterRaceEnvDefine <masterRaceEnvDefine>k__BackingField;

	private MasterRaceFenceSet <masterRaceFenceSet>k__BackingField;

	private MasterRaceInstance <masterRaceInstance>k__BackingField;

	private MasterRaceBgm <masterRaceBgm>k__BackingField;

	private MasterRaceBgmPattern <masterRaceBgmPattern>k__BackingField;

	private MasterRaceBgmCutin <masterRaceBgmCutin>k__BackingField;

	private MasterRaceJikkyoBase <masterRaceJikkyoBase>k__BackingField;

	private MasterRaceJikkyoBaseVenus <masterRaceJikkyoBaseVenus>k__BackingField;

	private MasterRaceJikkyoComment <masterRaceJikkyoComment>k__BackingField;

	private MasterRaceJikkyoCue <masterRaceJikkyoCue>k__BackingField;

	private MasterRaceJikkyoMessage <masterRaceJikkyoMessage>k__BackingField;

	private MasterRaceJikkyoRace <masterRaceJikkyoRace>k__BackingField;

	private MasterRaceJikkyoTrigger <masterRaceJikkyoTrigger>k__BackingField;

	private MasterRacePlayerCamera <masterRacePlayerCamera>k__BackingField;

	private MasterRaceTrack <masterRaceTrack>k__BackingField;

	private MasterRaceCondition <masterRaceCondition>k__BackingField;

	private MasterRaceTrophy <masterRaceTrophy>k__BackingField;

	private MasterRaceOverrunPattern <masterRaceOverrunPattern>k__BackingField;

	private MasterMobData <masterMobData>k__BackingField;

	private MasterMobDressColorSet <masterMobDressColorSet>k__BackingField;

	private MasterMobHairColorSet <masterMobHairColorSet>k__BackingField;

	private MasterAudienceData <masterAudienceData>k__BackingField;

	private MasterAudienceDressColorSet <masterAudienceDressColorSet>k__BackingField;

	private MasterAudienceHairColorSet <masterAudienceHairColorSet>k__BackingField;

	private MasterAudienceImpostor <masterAudienceImpostor>k__BackingField;

	private MasterAudienceImpostorLottery <masterAudienceImpostorLottery>k__BackingField;

	private MasterAudienceImpostorColorSet <masterAudienceImpostorColorSet>k__BackingField;

	private PreparedQuery _selectQuery_masterRace;

	private PreparedQuery _selectQuery_masterRaceMotivationRate;

	private PreparedQuery _selectQuery_masterRaceProperDistanceRate;

	private PreparedQuery _selectQuery_masterRaceProperRunningstyleRate;

	private PreparedQuery _selectQuery_masterRaceProperGroundRate;

	private PreparedQuery _selectQuery_masterRaceBibColor;

	private PreparedQuery _selectQuery_masterRaceCourseSet;

	private PreparedQuery _selectQuery_masterRaceSingleModeTeamStatus;

	private PreparedQuery _selectQuery_masterRaceCourseSetStatus;

	private PreparedQuery _selectQuery_masterRaceEnvDefine;

	private PreparedQuery _selectQuery_masterRaceFenceSet;

	private PreparedQuery _selectQuery_masterRaceInstance;

	private PreparedQuery _selectQuery_masterRaceBgm;

	private PreparedQuery _selectQuery_masterRaceBgmPattern;

	private PreparedQuery _selectQuery_masterRaceBgmCutin;

	private PreparedQuery _selectQuery_masterRaceJikkyoBase;

	private PreparedQuery _selectQuery_masterRaceJikkyoBaseVenus;

	private PreparedQuery _selectQuery_masterRaceJikkyoComment;

	private PreparedQuery _selectQuery_masterRaceJikkyoCue;

	private PreparedQuery _selectQuery_masterRaceJikkyoMessage;

	private PreparedQuery _selectQuery_masterRaceJikkyoRace;

	private PreparedQuery _selectQuery_masterRaceJikkyoTrigger;

	private PreparedQuery _selectQuery_masterRacePlayerCamera;

	private PreparedQuery _selectQuery_masterRaceTrack;

	private PreparedQuery _selectQuery_masterRaceCondition;

	private PreparedQuery _selectQuery_masterRaceTrophy;

	private PreparedQuery _selectQuery_masterRaceOverrunPattern;

	private PreparedQuery _selectQuery_masterMobData;

	private PreparedQuery _selectQuery_masterMobDressColorSet;

	private PreparedQuery _selectQuery_masterMobHairColorSet;

	private PreparedQuery _selectQuery_masterAudienceData;

	private PreparedQuery _selectQuery_masterAudienceDressColorSet;

	private PreparedQuery _selectQuery_masterAudienceHairColorSet;

	private PreparedQuery _indexedSelectQuery_race_courseSet;

	private PreparedQuery _indexedSelectQuery_race_group;

	private PreparedQuery _indexedSelectQuery_raceCourseSet_raceTrackId;

	private PreparedQuery _indexedSelectQuery_raceEnvDefine_raceTrackId;

	private PreparedQuery _indexedSelectQuery_raceInstance_raceId;

	private PreparedQuery _indexedSelectQuery_raceBgm_raceType;

	private PreparedQuery _indexedSelectQuery_raceBgmCutin_cardId;

	private PreparedQuery _indexedSelectQuery_raceBgmCutin_bgmGroupId;

	private PreparedQuery _indexedSelectQuery_raceBgmCutin_cardId_bgmGroupId;

	private PreparedQuery _indexedSelectQuery_raceJikkyoBase_mode;

	private PreparedQuery _indexedSelectQuery_raceJikkyoBaseVenus_mode;

	private PreparedQuery _indexedSelectQuery_raceJikkyoComment_groupId;

	private PreparedQuery _indexedSelectQuery_raceJikkyoComment_messageGroup;

	private PreparedQuery _indexedSelectQuery_raceJikkyoCue_cuesheetType;

	private PreparedQuery _indexedSelectQuery_raceJikkyoMessage_groupId;

	private PreparedQuery _indexedSelectQuery_raceJikkyoMessage_commentGroup;

	private PreparedQuery _indexedSelectQuery_racePlayerCamera_prefabName;

	private PreparedQuery _indexedSelectQuery_racePlayerCamera_category;

	private PreparedQuery _indexedSelectQuery_raceCondition_season_ground;

	private PreparedQuery _indexedSelectQuery_raceCondition_season_weather;

	private PreparedQuery _indexedSelectQuery_raceCondition_weather_ground;

	private PreparedQuery _indexedSelectQuery_raceCondition_ground_weather;

	private PreparedQuery _indexedSelectQuery_raceTrophy_trophyId;

	private PreparedQuery _indexedSelectQuery_raceTrophy_raceInstanceId;

	private PreparedQuery _indexedSelectQuery_audienceImpostor_season_weather;

	private PreparedQuery _indexedSelectQuery_audienceImpostorLottery_groupId_pattern;

	private PreparedQuery _indexedSelectQuery_audienceImpostorColorSet_colorGroupId;

	private Connection _connection;

	[SpecialName]
	public MasterRace get_masterRace()
	{
		return <masterRace>k__BackingField;
	}

	[SpecialName]
	private void set_masterRace(MasterRace value)
	{
		<masterRace>k__BackingField = value;
	}

	[SpecialName]
	public MasterRaceMotivationRate get_masterRaceMotivationRate()
	{
		return <masterRaceMotivationRate>k__BackingField;
	}

	[SpecialName]
	private void set_masterRaceMotivationRate(MasterRaceMotivationRate value)
	{
		<masterRaceMotivationRate>k__BackingField = value;
	}

	[SpecialName]
	public MasterRaceProperDistanceRate get_masterRaceProperDistanceRate()
	{
		return <masterRaceProperDistanceRate>k__BackingField;
	}

	[SpecialName]
	private void set_masterRaceProperDistanceRate(MasterRaceProperDistanceRate value)
	{
		<masterRaceProperDistanceRate>k__BackingField = value;
	}

	[SpecialName]
	public MasterRaceProperRunningstyleRate get_masterRaceProperRunningstyleRate()
	{
		return <masterRaceProperRunningstyleRate>k__BackingField;
	}

	[SpecialName]
	private void set_masterRaceProperRunningstyleRate(MasterRaceProperRunningstyleRate value)
	{
		<masterRaceProperRunningstyleRate>k__BackingField = value;
	}

	[SpecialName]
	public MasterRaceProperGroundRate get_masterRaceProperGroundRate()
	{
		return <masterRaceProperGroundRate>k__BackingField;
	}

	[SpecialName]
	private void set_masterRaceProperGroundRate(MasterRaceProperGroundRate value)
	{
		<masterRaceProperGroundRate>k__BackingField = value;
	}

	[SpecialName]
	public MasterRaceBibColor get_masterRaceBibColor()
	{
		return <masterRaceBibColor>k__BackingField;
	}

	[SpecialName]
	private void set_masterRaceBibColor(MasterRaceBibColor value)
	{
		<masterRaceBibColor>k__BackingField = value;
	}

	[SpecialName]
	public MasterRaceCourseSet get_masterRaceCourseSet()
	{
		return <masterRaceCourseSet>k__BackingField;
	}

	[SpecialName]
	private void set_masterRaceCourseSet(MasterRaceCourseSet value)
	{
		<masterRaceCourseSet>k__BackingField = value;
	}

	[SpecialName]
	public MasterRaceSingleModeTeamStatus get_masterRaceSingleModeTeamStatus()
	{
		return <masterRaceSingleModeTeamStatus>k__BackingField;
	}

	[SpecialName]
	private void set_masterRaceSingleModeTeamStatus(MasterRaceSingleModeTeamStatus value)
	{
		<masterRaceSingleModeTeamStatus>k__BackingField = value;
	}

	[SpecialName]
	public MasterRaceCourseSetStatus get_masterRaceCourseSetStatus()
	{
		return <masterRaceCourseSetStatus>k__BackingField;
	}

	[SpecialName]
	private void set_masterRaceCourseSetStatus(MasterRaceCourseSetStatus value)
	{
		<masterRaceCourseSetStatus>k__BackingField = value;
	}

	[SpecialName]
	public MasterRaceEnvDefine get_masterRaceEnvDefine()
	{
		return <masterRaceEnvDefine>k__BackingField;
	}

	[SpecialName]
	private void set_masterRaceEnvDefine(MasterRaceEnvDefine value)
	{
		<masterRaceEnvDefine>k__BackingField = value;
	}

	[SpecialName]
	public MasterRaceFenceSet get_masterRaceFenceSet()
	{
		return <masterRaceFenceSet>k__BackingField;
	}

	[SpecialName]
	private void set_masterRaceFenceSet(MasterRaceFenceSet value)
	{
		<masterRaceFenceSet>k__BackingField = value;
	}

	[SpecialName]
	public MasterRaceInstance get_masterRaceInstance()
	{
		return <masterRaceInstance>k__BackingField;
	}

	[SpecialName]
	private void set_masterRaceInstance(MasterRaceInstance value)
	{
		<masterRaceInstance>k__BackingField = value;
	}

	[SpecialName]
	public MasterRaceBgm get_masterRaceBgm()
	{
		return <masterRaceBgm>k__BackingField;
	}

	[SpecialName]
	private void set_masterRaceBgm(MasterRaceBgm value)
	{
		<masterRaceBgm>k__BackingField = value;
	}

	[SpecialName]
	public MasterRaceBgmPattern get_masterRaceBgmPattern()
	{
		return <masterRaceBgmPattern>k__BackingField;
	}

	[SpecialName]
	private void set_masterRaceBgmPattern(MasterRaceBgmPattern value)
	{
		<masterRaceBgmPattern>k__BackingField = value;
	}

	[SpecialName]
	public MasterRaceBgmCutin get_masterRaceBgmCutin()
	{
		return <masterRaceBgmCutin>k__BackingField;
	}

	[SpecialName]
	private void set_masterRaceBgmCutin(MasterRaceBgmCutin value)
	{
		<masterRaceBgmCutin>k__BackingField = value;
	}

	[SpecialName]
	public MasterRaceJikkyoBase get_masterRaceJikkyoBase()
	{
		return <masterRaceJikkyoBase>k__BackingField;
	}

	[SpecialName]
	private void set_masterRaceJikkyoBase(MasterRaceJikkyoBase value)
	{
		<masterRaceJikkyoBase>k__BackingField = value;
	}

	[SpecialName]
	public MasterRaceJikkyoBaseVenus get_masterRaceJikkyoBaseVenus()
	{
		return <masterRaceJikkyoBaseVenus>k__BackingField;
	}

	[SpecialName]
	private void set_masterRaceJikkyoBaseVenus(MasterRaceJikkyoBaseVenus value)
	{
		<masterRaceJikkyoBaseVenus>k__BackingField = value;
	}

	[SpecialName]
	public MasterRaceJikkyoComment get_masterRaceJikkyoComment()
	{
		return <masterRaceJikkyoComment>k__BackingField;
	}

	[SpecialName]
	private void set_masterRaceJikkyoComment(MasterRaceJikkyoComment value)
	{
		<masterRaceJikkyoComment>k__BackingField = value;
	}

	[SpecialName]
	public MasterRaceJikkyoCue get_masterRaceJikkyoCue()
	{
		return <masterRaceJikkyoCue>k__BackingField;
	}

	[SpecialName]
	private void set_masterRaceJikkyoCue(MasterRaceJikkyoCue value)
	{
		<masterRaceJikkyoCue>k__BackingField = value;
	}

	[SpecialName]
	public MasterRaceJikkyoMessage get_masterRaceJikkyoMessage()
	{
		return <masterRaceJikkyoMessage>k__BackingField;
	}

	[SpecialName]
	private void set_masterRaceJikkyoMessage(MasterRaceJikkyoMessage value)
	{
		<masterRaceJikkyoMessage>k__BackingField = value;
	}

	[SpecialName]
	public MasterRaceJikkyoRace get_masterRaceJikkyoRace()
	{
		return <masterRaceJikkyoRace>k__BackingField;
	}

	[SpecialName]
	private void set_masterRaceJikkyoRace(MasterRaceJikkyoRace value)
	{
		<masterRaceJikkyoRace>k__BackingField = value;
	}

	[SpecialName]
	public MasterRaceJikkyoTrigger get_masterRaceJikkyoTrigger()
	{
		return <masterRaceJikkyoTrigger>k__BackingField;
	}

	[SpecialName]
	private void set_masterRaceJikkyoTrigger(MasterRaceJikkyoTrigger value)
	{
		<masterRaceJikkyoTrigger>k__BackingField = value;
	}

	[SpecialName]
	public MasterRacePlayerCamera get_masterRacePlayerCamera()
	{
		return <masterRacePlayerCamera>k__BackingField;
	}

	[SpecialName]
	private void set_masterRacePlayerCamera(MasterRacePlayerCamera value)
	{
		<masterRacePlayerCamera>k__BackingField = value;
	}

	[SpecialName]
	public MasterRaceTrack get_masterRaceTrack()
	{
		return <masterRaceTrack>k__BackingField;
	}

	[SpecialName]
	private void set_masterRaceTrack(MasterRaceTrack value)
	{
		<masterRaceTrack>k__BackingField = value;
	}

	[SpecialName]
	public MasterRaceCondition get_masterRaceCondition()
	{
		return <masterRaceCondition>k__BackingField;
	}

	[SpecialName]
	private void set_masterRaceCondition(MasterRaceCondition value)
	{
		<masterRaceCondition>k__BackingField = value;
	}

	[SpecialName]
	public MasterRaceTrophy get_masterRaceTrophy()
	{
		return <masterRaceTrophy>k__BackingField;
	}

	[SpecialName]
	private void set_masterRaceTrophy(MasterRaceTrophy value)
	{
		<masterRaceTrophy>k__BackingField = value;
	}

	[SpecialName]
	public MasterRaceOverrunPattern get_masterRaceOverrunPattern()
	{
		return <masterRaceOverrunPattern>k__BackingField;
	}

	[SpecialName]
	private void set_masterRaceOverrunPattern(MasterRaceOverrunPattern value)
	{
		<masterRaceOverrunPattern>k__BackingField = value;
	}

	[SpecialName]
	public MasterMobData get_masterMobData()
	{
		return <masterMobData>k__BackingField;
	}

	[SpecialName]
	private void set_masterMobData(MasterMobData value)
	{
		<masterMobData>k__BackingField = value;
	}

	[SpecialName]
	public MasterMobDressColorSet get_masterMobDressColorSet()
	{
		return <masterMobDressColorSet>k__BackingField;
	}

	[SpecialName]
	private void set_masterMobDressColorSet(MasterMobDressColorSet value)
	{
		<masterMobDressColorSet>k__BackingField = value;
	}

	[SpecialName]
	public MasterMobHairColorSet get_masterMobHairColorSet()
	{
		return <masterMobHairColorSet>k__BackingField;
	}

	[SpecialName]
	private void set_masterMobHairColorSet(MasterMobHairColorSet value)
	{
		<masterMobHairColorSet>k__BackingField = value;
	}

	[SpecialName]
	public MasterAudienceData get_masterAudienceData()
	{
		return <masterAudienceData>k__BackingField;
	}

	[SpecialName]
	private void set_masterAudienceData(MasterAudienceData value)
	{
		<masterAudienceData>k__BackingField = value;
	}

	[SpecialName]
	public MasterAudienceDressColorSet get_masterAudienceDressColorSet()
	{
		return <masterAudienceDressColorSet>k__BackingField;
	}

	[SpecialName]
	private void set_masterAudienceDressColorSet(MasterAudienceDressColorSet value)
	{
		<masterAudienceDressColorSet>k__BackingField = value;
	}

	[SpecialName]
	public MasterAudienceHairColorSet get_masterAudienceHairColorSet()
	{
		return <masterAudienceHairColorSet>k__BackingField;
	}

	[SpecialName]
	private void set_masterAudienceHairColorSet(MasterAudienceHairColorSet value)
	{
		<masterAudienceHairColorSet>k__BackingField = value;
	}

	[SpecialName]
	public MasterAudienceImpostor get_masterAudienceImpostor()
	{
		return <masterAudienceImpostor>k__BackingField;
	}

	[SpecialName]
	private void set_masterAudienceImpostor(MasterAudienceImpostor value)
	{
		<masterAudienceImpostor>k__BackingField = value;
	}

	[SpecialName]
	public MasterAudienceImpostorLottery get_masterAudienceImpostorLottery()
	{
		return <masterAudienceImpostorLottery>k__BackingField;
	}

	[SpecialName]
	private void set_masterAudienceImpostorLottery(MasterAudienceImpostorLottery value)
	{
		<masterAudienceImpostorLottery>k__BackingField = value;
	}

	[SpecialName]
	public MasterAudienceImpostorColorSet get_masterAudienceImpostorColorSet()
	{
		return <masterAudienceImpostorColorSet>k__BackingField;
	}

	[SpecialName]
	private void set_masterAudienceImpostorColorSet(MasterAudienceImpostorColorSet value)
	{
		<masterAudienceImpostorColorSet>k__BackingField = value;
	}

	public MasterRaceDatabase(Connection connection)
	{
		_connection = connection;
		MasterRace masterRace = new MasterRace(this);
		<masterRace>k__BackingField = masterRace;
		<masterRaceMotivationRate>k__BackingField = new MasterRaceMotivationRate(this);
		<masterRaceProperDistanceRate>k__BackingField = new MasterRaceProperDistanceRate(this);
		<masterRaceProperRunningstyleRate>k__BackingField = new MasterRaceProperRunningstyleRate(this);
		<masterRaceProperGroundRate>k__BackingField = new MasterRaceProperGroundRate(this);
		<masterRaceBibColor>k__BackingField = new MasterRaceBibColor(this);
		<masterRaceCourseSet>k__BackingField = new MasterRaceCourseSet(this);
		<masterRaceSingleModeTeamStatus>k__BackingField = new MasterRaceSingleModeTeamStatus(this);
		<masterRaceCourseSetStatus>k__BackingField = new MasterRaceCourseSetStatus(this);
		<masterRaceEnvDefine>k__BackingField = new MasterRaceEnvDefine(this);
		<masterRaceFenceSet>k__BackingField = new MasterRaceFenceSet(this);
		<masterRaceInstance>k__BackingField = new MasterRaceInstance(this);
		<masterRaceBgm>k__BackingField = new MasterRaceBgm(this);
		<masterRaceBgmPattern>k__BackingField = new MasterRaceBgmPattern(this);
		<masterRaceBgmCutin>k__BackingField = new MasterRaceBgmCutin(this);
		<masterRaceJikkyoBase>k__BackingField = new MasterRaceJikkyoBase(this);
		<masterRaceJikkyoBaseVenus>k__BackingField = new MasterRaceJikkyoBaseVenus(this);
		<masterRaceJikkyoComment>k__BackingField = new MasterRaceJikkyoComment(this);
		<masterRaceJikkyoCue>k__BackingField = new MasterRaceJikkyoCue(this);
		<masterRaceJikkyoMessage>k__BackingField = new MasterRaceJikkyoMessage(this);
		<masterRaceJikkyoRace>k__BackingField = new MasterRaceJikkyoRace(this);
		<masterRaceJikkyoTrigger>k__BackingField = new MasterRaceJikkyoTrigger(this);
		<masterRacePlayerCamera>k__BackingField = new MasterRacePlayerCamera(this);
		<masterRaceTrack>k__BackingField = new MasterRaceTrack(this);
		<masterRaceCondition>k__BackingField = new MasterRaceCondition(this);
		<masterRaceTrophy>k__BackingField = new MasterRaceTrophy(this);
		<masterRaceOverrunPattern>k__BackingField = new MasterRaceOverrunPattern(this);
		<masterMobData>k__BackingField = new MasterMobData(this);
		<masterMobDressColorSet>k__BackingField = new MasterMobDressColorSet(this);
		<masterMobHairColorSet>k__BackingField = new MasterMobHairColorSet(this);
		<masterAudienceData>k__BackingField = new MasterAudienceData(this);
		<masterAudienceDressColorSet>k__BackingField = new MasterAudienceDressColorSet(this);
		<masterAudienceHairColorSet>k__BackingField = new MasterAudienceHairColorSet(this);
		<masterAudienceImpostor>k__BackingField = new MasterAudienceImpostor(this);
		<masterAudienceImpostorLottery>k__BackingField = new MasterAudienceImpostorLottery(this);
		<masterAudienceImpostorColorSet>k__BackingField = new MasterAudienceImpostorColorSet(this);
	}

	private Connection _GetOpenedConnection()
	{
		Connection connection = _connection;
		if (!connection.IsOpened())
		{
			Connection connection2 = _connection;
			string fileName = connection2.<dbPath>k__BackingField;
			bool flag = connection2.Open(fileName, null, null, TYPE.CODEC_TYPE_CHACHA20);
		}
		return _connection;
	}

	public override void Unload()
	{
		//IL_0705: Expected I, but got Obj
		//IL_0715: Expected Obj, but got I
		//IL_0725: Expected Obj, but got I
		PreparedQuery selectQuery_masterRace = _selectQuery_masterRace;
		if (selectQuery_masterRace != null)
		{
			selectQuery_masterRace.Dispose();
			_selectQuery_masterRace = null;
		}
		PreparedQuery indexedSelectQuery_race_courseSet = _indexedSelectQuery_race_courseSet;
		if (indexedSelectQuery_race_courseSet != null)
		{
			indexedSelectQuery_race_courseSet.Dispose();
			_indexedSelectQuery_race_courseSet = null;
		}
		PreparedQuery indexedSelectQuery_race_group = _indexedSelectQuery_race_group;
		if (indexedSelectQuery_race_group != null)
		{
			indexedSelectQuery_race_group.Dispose();
			_indexedSelectQuery_race_group = null;
		}
		PreparedQuery selectQuery_masterRaceMotivationRate = _selectQuery_masterRaceMotivationRate;
		if (selectQuery_masterRaceMotivationRate != null)
		{
			selectQuery_masterRaceMotivationRate.Dispose();
			_selectQuery_masterRaceMotivationRate = null;
		}
		PreparedQuery selectQuery_masterRaceProperDistanceRate = _selectQuery_masterRaceProperDistanceRate;
		if (selectQuery_masterRaceProperDistanceRate != null)
		{
			selectQuery_masterRaceProperDistanceRate.Dispose();
			_selectQuery_masterRaceProperDistanceRate = null;
		}
		PreparedQuery selectQuery_masterRaceProperRunningstyleRate = _selectQuery_masterRaceProperRunningstyleRate;
		if (selectQuery_masterRaceProperRunningstyleRate != null)
		{
			selectQuery_masterRaceProperRunningstyleRate.Dispose();
			_selectQuery_masterRaceProperRunningstyleRate = null;
		}
		PreparedQuery selectQuery_masterRaceProperGroundRate = _selectQuery_masterRaceProperGroundRate;
		if (selectQuery_masterRaceProperGroundRate != null)
		{
			selectQuery_masterRaceProperGroundRate.Dispose();
			_selectQuery_masterRaceProperGroundRate = null;
		}
		PreparedQuery selectQuery_masterRaceBibColor = _selectQuery_masterRaceBibColor;
		if (selectQuery_masterRaceBibColor != null)
		{
			selectQuery_masterRaceBibColor.Dispose();
			_selectQuery_masterRaceBibColor = null;
		}
		PreparedQuery selectQuery_masterRaceCourseSet = _selectQuery_masterRaceCourseSet;
		if (selectQuery_masterRaceCourseSet != null)
		{
			selectQuery_masterRaceCourseSet.Dispose();
			_selectQuery_masterRaceCourseSet = null;
		}
		PreparedQuery indexedSelectQuery_raceCourseSet_raceTrackId = _indexedSelectQuery_raceCourseSet_raceTrackId;
		if (indexedSelectQuery_raceCourseSet_raceTrackId != null)
		{
			indexedSelectQuery_raceCourseSet_raceTrackId.Dispose();
			_indexedSelectQuery_raceCourseSet_raceTrackId = null;
		}
		PreparedQuery selectQuery_masterRaceSingleModeTeamStatus = _selectQuery_masterRaceSingleModeTeamStatus;
		if (selectQuery_masterRaceSingleModeTeamStatus != null)
		{
			selectQuery_masterRaceSingleModeTeamStatus.Dispose();
			_selectQuery_masterRaceSingleModeTeamStatus = null;
		}
		PreparedQuery selectQuery_masterRaceCourseSetStatus = _selectQuery_masterRaceCourseSetStatus;
		if (selectQuery_masterRaceCourseSetStatus != null)
		{
			selectQuery_masterRaceCourseSetStatus.Dispose();
			_selectQuery_masterRaceCourseSetStatus = null;
		}
		PreparedQuery selectQuery_masterRaceEnvDefine = _selectQuery_masterRaceEnvDefine;
		if (selectQuery_masterRaceEnvDefine != null)
		{
			selectQuery_masterRaceEnvDefine.Dispose();
			_selectQuery_masterRaceEnvDefine = null;
		}
		PreparedQuery indexedSelectQuery_raceEnvDefine_raceTrackId = _indexedSelectQuery_raceEnvDefine_raceTrackId;
		if (indexedSelectQuery_raceEnvDefine_raceTrackId != null)
		{
			indexedSelectQuery_raceEnvDefine_raceTrackId.Dispose();
			_indexedSelectQuery_raceEnvDefine_raceTrackId = null;
		}
		PreparedQuery selectQuery_masterRaceFenceSet = _selectQuery_masterRaceFenceSet;
		if (selectQuery_masterRaceFenceSet != null)
		{
			selectQuery_masterRaceFenceSet.Dispose();
			_selectQuery_masterRaceFenceSet = null;
		}
		PreparedQuery selectQuery_masterRaceInstance = _selectQuery_masterRaceInstance;
		if (selectQuery_masterRaceInstance != null)
		{
			selectQuery_masterRaceInstance.Dispose();
			_selectQuery_masterRaceInstance = null;
		}
		PreparedQuery indexedSelectQuery_raceInstance_raceId = _indexedSelectQuery_raceInstance_raceId;
		if (indexedSelectQuery_raceInstance_raceId != null)
		{
			indexedSelectQuery_raceInstance_raceId.Dispose();
			_indexedSelectQuery_raceInstance_raceId = null;
		}
		PreparedQuery selectQuery_masterRaceBgm = _selectQuery_masterRaceBgm;
		if (selectQuery_masterRaceBgm != null)
		{
			selectQuery_masterRaceBgm.Dispose();
			_selectQuery_masterRaceBgm = null;
		}
		PreparedQuery indexedSelectQuery_raceBgm_raceType = _indexedSelectQuery_raceBgm_raceType;
		if (indexedSelectQuery_raceBgm_raceType != null)
		{
			indexedSelectQuery_raceBgm_raceType.Dispose();
			_indexedSelectQuery_raceBgm_raceType = null;
		}
		PreparedQuery selectQuery_masterRaceBgmPattern = _selectQuery_masterRaceBgmPattern;
		if (selectQuery_masterRaceBgmPattern != null)
		{
			selectQuery_masterRaceBgmPattern.Dispose();
			_selectQuery_masterRaceBgmPattern = null;
		}
		PreparedQuery selectQuery_masterRaceBgmCutin = _selectQuery_masterRaceBgmCutin;
		if (selectQuery_masterRaceBgmCutin != null)
		{
			selectQuery_masterRaceBgmCutin.Dispose();
			_selectQuery_masterRaceBgmCutin = null;
		}
		PreparedQuery indexedSelectQuery_raceBgmCutin_cardId = _indexedSelectQuery_raceBgmCutin_cardId;
		if (indexedSelectQuery_raceBgmCutin_cardId != null)
		{
			indexedSelectQuery_raceBgmCutin_cardId.Dispose();
			_indexedSelectQuery_raceBgmCutin_cardId = null;
		}
		PreparedQuery indexedSelectQuery_raceBgmCutin_bgmGroupId = _indexedSelectQuery_raceBgmCutin_bgmGroupId;
		if (indexedSelectQuery_raceBgmCutin_bgmGroupId != null)
		{
			indexedSelectQuery_raceBgmCutin_bgmGroupId.Dispose();
			_indexedSelectQuery_raceBgmCutin_bgmGroupId = null;
		}
		PreparedQuery indexedSelectQuery_raceBgmCutin_cardId_bgmGroupId = _indexedSelectQuery_raceBgmCutin_cardId_bgmGroupId;
		if (indexedSelectQuery_raceBgmCutin_cardId_bgmGroupId != null)
		{
			indexedSelectQuery_raceBgmCutin_cardId_bgmGroupId.Dispose();
			_indexedSelectQuery_raceBgmCutin_cardId_bgmGroupId = null;
		}
		PreparedQuery selectQuery_masterRaceJikkyoBase = _selectQuery_masterRaceJikkyoBase;
		if (selectQuery_masterRaceJikkyoBase != null)
		{
			selectQuery_masterRaceJikkyoBase.Dispose();
			_selectQuery_masterRaceJikkyoBase = null;
		}
		PreparedQuery indexedSelectQuery_raceJikkyoBase_mode = _indexedSelectQuery_raceJikkyoBase_mode;
		if (indexedSelectQuery_raceJikkyoBase_mode != null)
		{
			indexedSelectQuery_raceJikkyoBase_mode.Dispose();
			_indexedSelectQuery_raceJikkyoBase_mode = null;
		}
		PreparedQuery selectQuery_masterRaceJikkyoBaseVenus = _selectQuery_masterRaceJikkyoBaseVenus;
		if (selectQuery_masterRaceJikkyoBaseVenus != null)
		{
			selectQuery_masterRaceJikkyoBaseVenus.Dispose();
			_selectQuery_masterRaceJikkyoBaseVenus = null;
		}
		PreparedQuery indexedSelectQuery_raceJikkyoBaseVenus_mode = _indexedSelectQuery_raceJikkyoBaseVenus_mode;
		if (indexedSelectQuery_raceJikkyoBaseVenus_mode != null)
		{
			indexedSelectQuery_raceJikkyoBaseVenus_mode.Dispose();
			_indexedSelectQuery_raceJikkyoBaseVenus_mode = null;
		}
		PreparedQuery selectQuery_masterRaceJikkyoComment = _selectQuery_masterRaceJikkyoComment;
		if (selectQuery_masterRaceJikkyoComment != null)
		{
			selectQuery_masterRaceJikkyoComment.Dispose();
			_selectQuery_masterRaceJikkyoComment = null;
		}
		PreparedQuery indexedSelectQuery_raceJikkyoComment_groupId = _indexedSelectQuery_raceJikkyoComment_groupId;
		if (indexedSelectQuery_raceJikkyoComment_groupId != null)
		{
			indexedSelectQuery_raceJikkyoComment_groupId.Dispose();
			_indexedSelectQuery_raceJikkyoComment_groupId = null;
		}
		PreparedQuery indexedSelectQuery_raceJikkyoComment_messageGroup = _indexedSelectQuery_raceJikkyoComment_messageGroup;
		if (indexedSelectQuery_raceJikkyoComment_messageGroup != null)
		{
			indexedSelectQuery_raceJikkyoComment_messageGroup.Dispose();
			_indexedSelectQuery_raceJikkyoComment_messageGroup = null;
		}
		PreparedQuery selectQuery_masterRaceJikkyoCue = _selectQuery_masterRaceJikkyoCue;
		if (selectQuery_masterRaceJikkyoCue != null)
		{
			selectQuery_masterRaceJikkyoCue.Dispose();
			_selectQuery_masterRaceJikkyoCue = null;
		}
		PreparedQuery indexedSelectQuery_raceJikkyoCue_cuesheetType = _indexedSelectQuery_raceJikkyoCue_cuesheetType;
		if (indexedSelectQuery_raceJikkyoCue_cuesheetType != null)
		{
			indexedSelectQuery_raceJikkyoCue_cuesheetType.Dispose();
			_indexedSelectQuery_raceJikkyoCue_cuesheetType = null;
		}
		PreparedQuery selectQuery_masterRaceJikkyoMessage = _selectQuery_masterRaceJikkyoMessage;
		if (selectQuery_masterRaceJikkyoMessage != null)
		{
			selectQuery_masterRaceJikkyoMessage.Dispose();
			_selectQuery_masterRaceJikkyoMessage = null;
		}
		PreparedQuery indexedSelectQuery_raceJikkyoMessage_groupId = _indexedSelectQuery_raceJikkyoMessage_groupId;
		if (indexedSelectQuery_raceJikkyoMessage_groupId != null)
		{
			indexedSelectQuery_raceJikkyoMessage_groupId.Dispose();
			_indexedSelectQuery_raceJikkyoMessage_groupId = null;
		}
		PreparedQuery indexedSelectQuery_raceJikkyoMessage_commentGroup = _indexedSelectQuery_raceJikkyoMessage_commentGroup;
		if (indexedSelectQuery_raceJikkyoMessage_commentGroup != null)
		{
			indexedSelectQuery_raceJikkyoMessage_commentGroup.Dispose();
			_indexedSelectQuery_raceJikkyoMessage_commentGroup = null;
		}
		PreparedQuery selectQuery_masterRaceJikkyoRace = _selectQuery_masterRaceJikkyoRace;
		if (selectQuery_masterRaceJikkyoRace != null)
		{
			selectQuery_masterRaceJikkyoRace.Dispose();
			_selectQuery_masterRaceJikkyoRace = null;
		}
		PreparedQuery selectQuery_masterRaceJikkyoTrigger = _selectQuery_masterRaceJikkyoTrigger;
		if (selectQuery_masterRaceJikkyoTrigger != null)
		{
			selectQuery_masterRaceJikkyoTrigger.Dispose();
			_selectQuery_masterRaceJikkyoTrigger = null;
		}
		PreparedQuery selectQuery_masterRacePlayerCamera = _selectQuery_masterRacePlayerCamera;
		if (selectQuery_masterRacePlayerCamera != null)
		{
			selectQuery_masterRacePlayerCamera.Dispose();
			_selectQuery_masterRacePlayerCamera = null;
		}
		PreparedQuery indexedSelectQuery_racePlayerCamera_prefabName = _indexedSelectQuery_racePlayerCamera_prefabName;
		if (indexedSelectQuery_racePlayerCamera_prefabName != null)
		{
			indexedSelectQuery_racePlayerCamera_prefabName.Dispose();
			_indexedSelectQuery_racePlayerCamera_prefabName = null;
		}
		PreparedQuery indexedSelectQuery_racePlayerCamera_category = _indexedSelectQuery_racePlayerCamera_category;
		if (indexedSelectQuery_racePlayerCamera_category != null)
		{
			indexedSelectQuery_racePlayerCamera_category.Dispose();
			_indexedSelectQuery_racePlayerCamera_category = null;
		}
		PreparedQuery selectQuery_masterRaceTrack = _selectQuery_masterRaceTrack;
		if (selectQuery_masterRaceTrack != null)
		{
			selectQuery_masterRaceTrack.Dispose();
			_selectQuery_masterRaceTrack = null;
		}
		PreparedQuery selectQuery_masterRaceCondition = _selectQuery_masterRaceCondition;
		if (selectQuery_masterRaceCondition != null)
		{
			selectQuery_masterRaceCondition.Dispose();
			_selectQuery_masterRaceCondition = null;
		}
		PreparedQuery indexedSelectQuery_raceCondition_season_ground = _indexedSelectQuery_raceCondition_season_ground;
		if (indexedSelectQuery_raceCondition_season_ground != null)
		{
			indexedSelectQuery_raceCondition_season_ground.Dispose();
			_indexedSelectQuery_raceCondition_season_ground = null;
		}
		PreparedQuery indexedSelectQuery_raceCondition_season_weather = _indexedSelectQuery_raceCondition_season_weather;
		if (indexedSelectQuery_raceCondition_season_weather != null)
		{
			indexedSelectQuery_raceCondition_season_weather.Dispose();
			_indexedSelectQuery_raceCondition_season_weather = null;
		}
		PreparedQuery indexedSelectQuery_raceCondition_weather_ground = _indexedSelectQuery_raceCondition_weather_ground;
		if (indexedSelectQuery_raceCondition_weather_ground != null)
		{
			indexedSelectQuery_raceCondition_weather_ground.Dispose();
			_indexedSelectQuery_raceCondition_weather_ground = null;
		}
		PreparedQuery indexedSelectQuery_raceCondition_ground_weather = _indexedSelectQuery_raceCondition_ground_weather;
		if (indexedSelectQuery_raceCondition_ground_weather != null)
		{
			indexedSelectQuery_raceCondition_ground_weather.Dispose();
			_indexedSelectQuery_raceCondition_ground_weather = null;
		}
		PreparedQuery selectQuery_masterRaceTrophy = _selectQuery_masterRaceTrophy;
		if (selectQuery_masterRaceTrophy != null)
		{
			selectQuery_masterRaceTrophy.Dispose();
			_selectQuery_masterRaceTrophy = null;
		}
		PreparedQuery indexedSelectQuery_raceTrophy_trophyId = _indexedSelectQuery_raceTrophy_trophyId;
		if (indexedSelectQuery_raceTrophy_trophyId != null)
		{
			indexedSelectQuery_raceTrophy_trophyId.Dispose();
			_indexedSelectQuery_raceTrophy_trophyId = null;
		}
		PreparedQuery indexedSelectQuery_raceTrophy_raceInstanceId = _indexedSelectQuery_raceTrophy_raceInstanceId;
		if (indexedSelectQuery_raceTrophy_raceInstanceId != null)
		{
			indexedSelectQuery_raceTrophy_raceInstanceId.Dispose();
			_indexedSelectQuery_raceTrophy_raceInstanceId = null;
		}
		PreparedQuery selectQuery_masterRaceOverrunPattern = _selectQuery_masterRaceOverrunPattern;
		if (selectQuery_masterRaceOverrunPattern != null)
		{
			selectQuery_masterRaceOverrunPattern.Dispose();
			_selectQuery_masterRaceOverrunPattern = null;
		}
		PreparedQuery selectQuery_masterMobData = _selectQuery_masterMobData;
		if (selectQuery_masterMobData != null)
		{
			selectQuery_masterMobData.Dispose();
			_selectQuery_masterMobData = null;
		}
		PreparedQuery selectQuery_masterMobDressColorSet = _selectQuery_masterMobDressColorSet;
		if (selectQuery_masterMobDressColorSet != null)
		{
			selectQuery_masterMobDressColorSet.Dispose();
			_selectQuery_masterMobDressColorSet = null;
		}
		PreparedQuery selectQuery_masterMobHairColorSet = _selectQuery_masterMobHairColorSet;
		if (selectQuery_masterMobHairColorSet != null)
		{
			selectQuery_masterMobHairColorSet.Dispose();
			_selectQuery_masterMobHairColorSet = null;
		}
		PreparedQuery selectQuery_masterAudienceData = _selectQuery_masterAudienceData;
		if (selectQuery_masterAudienceData != null)
		{
			selectQuery_masterAudienceData.Dispose();
			_selectQuery_masterAudienceData = null;
		}
		PreparedQuery selectQuery_masterAudienceDressColorSet = _selectQuery_masterAudienceDressColorSet;
		if (selectQuery_masterAudienceDressColorSet != null)
		{
			selectQuery_masterAudienceDressColorSet.Dispose();
			_selectQuery_masterAudienceDressColorSet = null;
		}
		PreparedQuery selectQuery_masterAudienceHairColorSet = _selectQuery_masterAudienceHairColorSet;
		if (selectQuery_masterAudienceHairColorSet != null)
		{
			selectQuery_masterAudienceHairColorSet.Dispose();
			_selectQuery_masterAudienceHairColorSet = null;
		}
		PreparedQuery indexedSelectQuery_audienceImpostor_season_weather = _indexedSelectQuery_audienceImpostor_season_weather;
		if (indexedSelectQuery_audienceImpostor_season_weather != null)
		{
			indexedSelectQuery_audienceImpostor_season_weather.Dispose();
			_indexedSelectQuery_audienceImpostor_season_weather = null;
		}
		PreparedQuery indexedSelectQuery_audienceImpostorLottery_groupId_pattern = _indexedSelectQuery_audienceImpostorLottery_groupId_pattern;
		if (indexedSelectQuery_audienceImpostorLottery_groupId_pattern != null)
		{
			indexedSelectQuery_audienceImpostorLottery_groupId_pattern.Dispose();
			_indexedSelectQuery_audienceImpostorLottery_groupId_pattern = null;
		}
		PreparedQuery indexedSelectQuery_audienceImpostorColorSet_colorGroupId = _indexedSelectQuery_audienceImpostorColorSet_colorGroupId;
		if (indexedSelectQuery_audienceImpostorColorSet_colorGroupId != null)
		{
			indexedSelectQuery_audienceImpostorColorSet_colorGroupId.Dispose();
			_indexedSelectQuery_audienceImpostorColorSet_colorGroupId = null;
		}
		<masterRace>k__BackingField?.Unload();
		<masterRaceMotivationRate>k__BackingField?.Unload();
		<masterRaceProperDistanceRate>k__BackingField?.Unload();
		<masterRaceProperRunningstyleRate>k__BackingField?.Unload();
		<masterRaceProperGroundRate>k__BackingField?.Unload();
		<masterRaceBibColor>k__BackingField?.Unload();
		<masterRaceCourseSet>k__BackingField?.Unload();
		<masterRaceSingleModeTeamStatus>k__BackingField?.Unload();
		<masterRaceCourseSetStatus>k__BackingField?.Unload();
		<masterRaceEnvDefine>k__BackingField?.Unload();
		<masterRaceFenceSet>k__BackingField?.Unload();
		<masterRaceInstance>k__BackingField?.Unload();
		<masterRaceBgm>k__BackingField?.Unload();
		<masterRaceBgmPattern>k__BackingField?.Unload();
		<masterRaceBgmCutin>k__BackingField?.Unload();
		<masterRaceJikkyoBase>k__BackingField?.Unload();
		<masterRaceJikkyoBaseVenus>k__BackingField?.Unload();
		<masterRaceJikkyoComment>k__BackingField?.Unload();
		<masterRaceJikkyoCue>k__BackingField?.Unload();
		<masterRaceJikkyoMessage>k__BackingField?.Unload();
		<masterRaceJikkyoRace>k__BackingField?.Unload();
		<masterRaceJikkyoTrigger>k__BackingField?.Unload();
		<masterRacePlayerCamera>k__BackingField?.Unload();
		<masterRaceTrack>k__BackingField?.Unload();
		<masterRaceCondition>k__BackingField?.Unload();
		<masterRaceTrophy>k__BackingField?.Unload();
		<masterRaceOverrunPattern>k__BackingField?.Unload();
		<masterMobData>k__BackingField?.Unload();
		<masterMobDressColorSet>k__BackingField?.Unload();
		<masterMobHairColorSet>k__BackingField?.Unload();
		<masterAudienceData>k__BackingField?.Unload();
		<masterAudienceDressColorSet>k__BackingField?.Unload();
		<masterAudienceHairColorSet>k__BackingField?.Unload();
		<masterAudienceImpostor>k__BackingField?.Unload();
		<masterAudienceImpostorLottery>k__BackingField?.Unload();
		MasterAudienceImpostorColorSet masterAudienceImpostorColorSet = <masterAudienceImpostorColorSet>k__BackingField;
		if (masterAudienceImpostorColorSet != null)
		{
			nint num = (nint)masterAudienceImpostorColorSet;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v975 @ X8_v96 (Il2CppClass<Gallop.MasterAudienceImpostorColorSet>)+178]");
			object obj = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v975 @ X8_v96 (Il2CppClass<Gallop.MasterAudienceImpostorColorSet>)+180]");
			object obj2 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v976 @ X2_v1 (should have been resolved before IL gen)");
		}
	}

	public override Query Query(string sql)
	{
		Connection connection = _GetOpenedConnection();
		return (Query)(object)connection.Query(sql);
	}

	public PreparedQuery GetSelectQuery_Race()
	{
		PreparedQuery preparedQuery = _selectQuery_masterRace;
		if (preparedQuery == null)
		{
			Connection connection = _GetOpenedConnection();
			preparedQuery = (_selectQuery_masterRace = connection.PreparedQuery("SELECT `group`,`grade`,`course_set`,`thumbnail_id`,`ff_cue_name`,`ff_cuesheet_name`,`real_ff_cue_name`,`real_ff_cuesheet_name`,`ff_anim`,`ff_camera`,`ff_camera_sub`,`ff_sub`,`start_gate`,`start_gate_panel`,`goal_gate`,`goal_flower`,`result_podium`,`audience_group_id`,`paddock_bg_id`,`audience`,`entry_num`,`change_full_gate`,`is_dirtgrade`,`start_date` FROM `race` WHERE `id`=?;"));
		}
		return preparedQuery;
	}

	public PreparedQuery GetSelectQueryWithIndex_Race_CourseSet()
	{
		PreparedQuery preparedQuery = _indexedSelectQuery_race_courseSet;
		if (preparedQuery == null)
		{
			Connection connection = _GetOpenedConnection();
			preparedQuery = (_indexedSelectQuery_race_courseSet = connection.PreparedQuery("SELECT `id`,`group`,`grade`,`thumbnail_id`,`ff_cue_name`,`ff_cuesheet_name`,`real_ff_cue_name`,`real_ff_cuesheet_name`,`ff_anim`,`ff_camera`,`ff_camera_sub`,`ff_sub`,`start_gate`,`start_gate_panel`,`goal_gate`,`goal_flower`,`result_podium`,`audience_group_id`,`paddock_bg_id`,`audience`,`entry_num`,`change_full_gate`,`is_dirtgrade`,`start_date` FROM `race` WHERE `course_set`=? ORDER BY `id` ASC;"));
		}
		return preparedQuery;
	}

	public PreparedQuery GetSelectQueryWithIndex_Race_Group()
	{
		PreparedQuery preparedQuery = _indexedSelectQuery_race_group;
		if (preparedQuery == null)
		{
			Connection connection = _GetOpenedConnection();
			preparedQuery = (_indexedSelectQuery_race_group = connection.PreparedQuery("SELECT `id`,`grade`,`course_set`,`thumbnail_id`,`ff_cue_name`,`ff_cuesheet_name`,`real_ff_cue_name`,`real_ff_cuesheet_name`,`ff_anim`,`ff_camera`,`ff_camera_sub`,`ff_sub`,`start_gate`,`start_gate_panel`,`goal_gate`,`goal_flower`,`result_podium`,`audience_group_id`,`paddock_bg_id`,`audience`,`entry_num`,`change_full_gate`,`is_dirtgrade`,`start_date` FROM `race` WHERE `group`=? ORDER BY `id` ASC;"));
		}
		return preparedQuery;
	}

	public Query GetSelectAllQuery_Race()
	{
		Connection connection = _GetOpenedConnection();
		return (Query)(object)connection.Query("SELECT `id`,`group`,`grade`,`course_set`,`thumbnail_id`,`ff_cue_name`,`ff_cuesheet_name`,`real_ff_cue_name`,`real_ff_cuesheet_name`,`ff_anim`,`ff_camera`,`ff_camera_sub`,`ff_sub`,`start_gate`,`start_gate_panel`,`goal_gate`,`goal_flower`,`result_podium`,`audience_group_id`,`paddock_bg_id`,`audience`,`entry_num`,`change_full_gate`,`is_dirtgrade`,`start_date` FROM `race`;");
	}

	public PreparedQuery GetSelectQuery_RaceMotivationRate()
	{
		PreparedQuery preparedQuery = _selectQuery_masterRaceMotivationRate;
		if (preparedQuery == null)
		{
			Connection connection = _GetOpenedConnection();
			preparedQuery = (_selectQuery_masterRaceMotivationRate = connection.PreparedQuery("SELECT `motivation_rate` FROM `race_motivation_rate` WHERE `id`=?;"));
		}
		return preparedQuery;
	}

	public Query GetSelectAllQuery_RaceMotivationRate()
	{
		Connection connection = _GetOpenedConnection();
		return (Query)(object)connection.Query("SELECT `id`,`motivation_rate` FROM `race_motivation_rate`;");
	}

	public PreparedQuery GetSelectQuery_RaceProperDistanceRate()
	{
		PreparedQuery preparedQuery = _selectQuery_masterRaceProperDistanceRate;
		if (preparedQuery == null)
		{
			Connection connection = _GetOpenedConnection();
			preparedQuery = (_selectQuery_masterRaceProperDistanceRate = connection.PreparedQuery("SELECT `proper_rate_speed`,`proper_rate_power` FROM `race_proper_distance_rate` WHERE `id`=?;"));
		}
		return preparedQuery;
	}

	public Query GetSelectAllQuery_RaceProperDistanceRate()
	{
		Connection connection = _GetOpenedConnection();
		return (Query)(object)connection.Query("SELECT `id`,`proper_rate_speed`,`proper_rate_power` FROM `race_proper_distance_rate`;");
	}

	public PreparedQuery GetSelectQuery_RaceProperRunningstyleRate()
	{
		PreparedQuery preparedQuery = _selectQuery_masterRaceProperRunningstyleRate;
		if (preparedQuery == null)
		{
			Connection connection = _GetOpenedConnection();
			preparedQuery = (_selectQuery_masterRaceProperRunningstyleRate = connection.PreparedQuery("SELECT `proper_rate` FROM `race_proper_runningstyle_rate` WHERE `id`=?;"));
		}
		return preparedQuery;
	}

	public Query GetSelectAllQuery_RaceProperRunningstyleRate()
	{
		Connection connection = _GetOpenedConnection();
		return (Query)(object)connection.Query("SELECT `id`,`proper_rate` FROM `race_proper_runningstyle_rate`;");
	}

	public PreparedQuery GetSelectQuery_RaceProperGroundRate()
	{
		PreparedQuery preparedQuery = _selectQuery_masterRaceProperGroundRate;
		if (preparedQuery == null)
		{
			Connection connection = _GetOpenedConnection();
			preparedQuery = (_selectQuery_masterRaceProperGroundRate = connection.PreparedQuery("SELECT `proper_rate` FROM `race_proper_ground_rate` WHERE `id`=?;"));
		}
		return preparedQuery;
	}

	public Query GetSelectAllQuery_RaceProperGroundRate()
	{
		Connection connection = _GetOpenedConnection();
		return (Query)(object)connection.Query("SELECT `id`,`proper_rate` FROM `race_proper_ground_rate`;");
	}

	public PreparedQuery GetSelectQuery_RaceBibColor()
	{
		PreparedQuery preparedQuery = _selectQuery_masterRaceBibColor;
		if (preparedQuery == null)
		{
			Connection connection = _GetOpenedConnection();
			preparedQuery = (_selectQuery_masterRaceBibColor = connection.PreparedQuery("SELECT `bib_color`,`font_color` FROM `race_bib_color` WHERE `grade`=? AND `race_id`=?;"));
		}
		return preparedQuery;
	}

	public Query GetSelectAllQuery_RaceBibColor()
	{
		Connection connection = _GetOpenedConnection();
		return (Query)(object)connection.Query("SELECT `grade`,`race_id`,`bib_color`,`font_color` FROM `race_bib_color`;");
	}

	public PreparedQuery GetSelectQuery_RaceCourseSet()
	{
		PreparedQuery preparedQuery = _selectQuery_masterRaceCourseSet;
		if (preparedQuery == null)
		{
			Connection connection = _GetOpenedConnection();
			preparedQuery = (_selectQuery_masterRaceCourseSet = connection.PreparedQuery("SELECT `race_track_id`,`distance`,`ground`,`inout`,`turn`,`tight_track`,`run_outside`,`ex_camera`,`run_up`,`fence_set`,`float_lane_max`,`course_set_status_id`,`finish_time_min`,`finish_time_min_random_range`,`finish_time_max`,`finish_time_max_random_range` FROM `race_course_set` WHERE `id`=?;"));
		}
		return preparedQuery;
	}

	public PreparedQuery GetSelectQueryWithIndex_RaceCourseSet_RaceTrackId()
	{
		PreparedQuery preparedQuery = _indexedSelectQuery_raceCourseSet_raceTrackId;
		if (preparedQuery == null)
		{
			Connection connection = _GetOpenedConnection();
			preparedQuery = (_indexedSelectQuery_raceCourseSet_raceTrackId = connection.PreparedQuery("SELECT `id`,`distance`,`ground`,`inout`,`turn`,`tight_track`,`run_outside`,`ex_camera`,`run_up`,`fence_set`,`float_lane_max`,`course_set_status_id`,`finish_time_min`,`finish_time_min_random_range`,`finish_time_max`,`finish_time_max_random_range` FROM `race_course_set` WHERE `race_track_id`=? ORDER BY `id` ASC;"));
		}
		return preparedQuery;
	}

	public Query GetSelectAllQuery_RaceCourseSet()
	{
		Connection connection = _GetOpenedConnection();
		return (Query)(object)connection.Query("SELECT `id`,`race_track_id`,`distance`,`ground`,`inout`,`turn`,`tight_track`,`run_outside`,`ex_camera`,`run_up`,`fence_set`,`float_lane_max`,`course_set_status_id`,`finish_time_min`,`finish_time_min_random_range`,`finish_time_max`,`finish_time_max_random_range` FROM `race_course_set`;");
	}

	public PreparedQuery GetSelectQuery_RaceSingleModeTeamStatus()
	{
		PreparedQuery preparedQuery = _selectQuery_masterRaceSingleModeTeamStatus;
		if (preparedQuery == null)
		{
			Connection connection = _GetOpenedConnection();
			preparedQuery = (_selectQuery_masterRaceSingleModeTeamStatus = connection.PreparedQuery("SELECT `team_rank_threshold`,`add_status` FROM `race_single_mode_team_status` WHERE `id`=?;"));
		}
		return preparedQuery;
	}

	public Query GetSelectAllQuery_RaceSingleModeTeamStatus()
	{
		Connection connection = _GetOpenedConnection();
		return (Query)(object)connection.Query("SELECT `id`,`team_rank_threshold`,`add_status` FROM `race_single_mode_team_status`;");
	}

	public PreparedQuery GetSelectQuery_RaceCourseSetStatus()
	{
		PreparedQuery preparedQuery = _selectQuery_masterRaceCourseSetStatus;
		if (preparedQuery == null)
		{
			Connection connection = _GetOpenedConnection();
			preparedQuery = (_selectQuery_masterRaceCourseSetStatus = connection.PreparedQuery("SELECT `target_status_1`,`target_status_2` FROM `race_course_set_status` WHERE `course_set_status_id`=?;"));
		}
		return preparedQuery;
	}

	public Query GetSelectAllQuery_RaceCourseSetStatus()
	{
		Connection connection = _GetOpenedConnection();
		return (Query)(object)connection.Query("SELECT `course_set_status_id`,`target_status_1`,`target_status_2` FROM `race_course_set_status`;");
	}

	public PreparedQuery GetSelectQuery_RaceEnvDefine()
	{
		PreparedQuery preparedQuery = _selectQuery_masterRaceEnvDefine;
		if (preparedQuery == null)
		{
			Connection connection = _GetOpenedConnection();
			preparedQuery = (_selectQuery_masterRaceEnvDefine = connection.PreparedQuery("SELECT `race_track_id`,`season`,`weather`,`timezone`,`resource` FROM `race_env_define` WHERE `id`=?;"));
		}
		return preparedQuery;
	}

	public PreparedQuery GetSelectQueryWithIndex_RaceEnvDefine_RaceTrackId()
	{
		PreparedQuery preparedQuery = _indexedSelectQuery_raceEnvDefine_raceTrackId;
		if (preparedQuery == null)
		{
			Connection connection = _GetOpenedConnection();
			preparedQuery = (_indexedSelectQuery_raceEnvDefine_raceTrackId = connection.PreparedQuery("SELECT `id`,`season`,`weather`,`timezone`,`resource` FROM `race_env_define` WHERE `race_track_id`=? ORDER BY `id` ASC;"));
		}
		return preparedQuery;
	}

	public Query GetSelectAllQuery_RaceEnvDefine()
	{
		Connection connection = _GetOpenedConnection();
		return (Query)(object)connection.Query("SELECT `id`,`race_track_id`,`season`,`weather`,`timezone`,`resource` FROM `race_env_define`;");
	}

	public PreparedQuery GetSelectQuery_RaceFenceSet()
	{
		PreparedQuery preparedQuery = _selectQuery_masterRaceFenceSet;
		if (preparedQuery == null)
		{
			Connection connection = _GetOpenedConnection();
			preparedQuery = (_selectQuery_masterRaceFenceSet = connection.PreparedQuery("SELECT `fence_1`,`fence_2`,`fence_3`,`fence_4`,`fence_5`,`fence_6`,`fence_7`,`fence_8` FROM `race_fence_set` WHERE `id`=?;"));
		}
		return preparedQuery;
	}

	public Query GetSelectAllQuery_RaceFenceSet()
	{
		Connection connection = _GetOpenedConnection();
		return (Query)(object)connection.Query("SELECT `id`,`fence_1`,`fence_2`,`fence_3`,`fence_4`,`fence_5`,`fence_6`,`fence_7`,`fence_8` FROM `race_fence_set`;");
	}

	public PreparedQuery GetSelectQuery_RaceInstance()
	{
		PreparedQuery preparedQuery = _selectQuery_masterRaceInstance;
		if (preparedQuery == null)
		{
			Connection connection = _GetOpenedConnection();
			preparedQuery = (_selectQuery_masterRaceInstance = connection.PreparedQuery("SELECT `race_id`,`npc_group_id`,`date`,`time`,`clock_time`,`race_number` FROM `race_instance` WHERE `id`=?;"));
		}
		return preparedQuery;
	}

	public PreparedQuery GetSelectQueryWithIndex_RaceInstance_RaceId()
	{
		PreparedQuery preparedQuery = _indexedSelectQuery_raceInstance_raceId;
		if (preparedQuery == null)
		{
			Connection connection = _GetOpenedConnection();
			preparedQuery = (_indexedSelectQuery_raceInstance_raceId = connection.PreparedQuery("SELECT `id`,`npc_group_id`,`date`,`time`,`clock_time`,`race_number` FROM `race_instance` WHERE `race_id`=? ORDER BY `id` ASC;"));
		}
		return preparedQuery;
	}

	public Query GetSelectAllQuery_RaceInstance()
	{
		Connection connection = _GetOpenedConnection();
		return (Query)(object)connection.Query("SELECT `id`,`race_id`,`npc_group_id`,`date`,`time`,`clock_time`,`race_number` FROM `race_instance`;");
	}

	public PreparedQuery GetSelectQuery_RaceBgm()
	{
		PreparedQuery preparedQuery = _selectQuery_masterRaceBgm;
		if (preparedQuery == null)
		{
			Connection connection = _GetOpenedConnection();
			preparedQuery = (_selectQuery_masterRaceBgm = connection.PreparedQuery("SELECT `race_type`,`race_instance_id`,`grade`,`single_mode_route_race_id`,`single_mode_program_id`,`difficulty`,`condition_type`,`paddock_bgm_cue_name`,`paddock_bgm_cuesheet_name`,`entrytable_bgm_cue_name`,`entrytable_bgm_cuesheet_name`,`first_bgm_pattern`,`second_bgm_pattern`,`result_cutin_bgm_cue_name_1`,`result_cutin_bgm_cuesheet_name_1`,`result_cutin_bgm_cue_name_2`,`result_cutin_bgm_cuesheet_name_2`,`result_cutin_bgm_cue_name_3`,`result_cutin_bgm_cuesheet_name_3`,`result_list_bgm_cue_name_1`,`result_list_bgm_cuesheet_name_1`,`result_list_bgm_cue_name_2`,`result_list_bgm_cuesheet_name_2`,`result_list_bgm_cue_name_3`,`result_list_bgm_cuesheet_name_3` FROM `race_bgm` WHERE `id`=?;"));
		}
		return preparedQuery;
	}

	public PreparedQuery GetSelectQueryWithIndex_RaceBgm_RaceType()
	{
		PreparedQuery preparedQuery = _indexedSelectQuery_raceBgm_raceType;
		if (preparedQuery == null)
		{
			Connection connection = _GetOpenedConnection();
			preparedQuery = (_indexedSelectQuery_raceBgm_raceType = connection.PreparedQuery("SELECT `id`,`race_instance_id`,`grade`,`single_mode_route_race_id`,`single_mode_program_id`,`difficulty`,`condition_type`,`paddock_bgm_cue_name`,`paddock_bgm_cuesheet_name`,`entrytable_bgm_cue_name`,`entrytable_bgm_cuesheet_name`,`first_bgm_pattern`,`second_bgm_pattern`,`result_cutin_bgm_cue_name_1`,`result_cutin_bgm_cuesheet_name_1`,`result_cutin_bgm_cue_name_2`,`result_cutin_bgm_cuesheet_name_2`,`result_cutin_bgm_cue_name_3`,`result_cutin_bgm_cuesheet_name_3`,`result_list_bgm_cue_name_1`,`result_list_bgm_cuesheet_name_1`,`result_list_bgm_cue_name_2`,`result_list_bgm_cuesheet_name_2`,`result_list_bgm_cue_name_3`,`result_list_bgm_cuesheet_name_3` FROM `race_bgm` WHERE `race_type`=? ORDER BY `id` ASC;"));
		}
		return preparedQuery;
	}

	public Query GetSelectAllQuery_RaceBgm()
	{
		Connection connection = _GetOpenedConnection();
		return (Query)(object)connection.Query("SELECT `id`,`race_type`,`race_instance_id`,`grade`,`single_mode_route_race_id`,`single_mode_program_id`,`difficulty`,`condition_type`,`paddock_bgm_cue_name`,`paddock_bgm_cuesheet_name`,`entrytable_bgm_cue_name`,`entrytable_bgm_cuesheet_name`,`first_bgm_pattern`,`second_bgm_pattern`,`result_cutin_bgm_cue_name_1`,`result_cutin_bgm_cuesheet_name_1`,`result_cutin_bgm_cue_name_2`,`result_cutin_bgm_cuesheet_name_2`,`result_cutin_bgm_cue_name_3`,`result_cutin_bgm_cuesheet_name_3`,`result_list_bgm_cue_name_1`,`result_list_bgm_cuesheet_name_1`,`result_list_bgm_cue_name_2`,`result_list_bgm_cuesheet_name_2`,`result_list_bgm_cue_name_3`,`result_list_bgm_cuesheet_name_3` FROM `race_bgm`;");
	}

	public PreparedQuery GetSelectQuery_RaceBgmPattern()
	{
		PreparedQuery preparedQuery = _selectQuery_masterRaceBgmPattern;
		if (preparedQuery == null)
		{
			Connection connection = _GetOpenedConnection();
			preparedQuery = (_selectQuery_masterRaceBgmPattern = connection.PreparedQuery("SELECT `bgm_time_1`,`bgm_cue_name_1`,`bgm_cuesheet_name_1`,`bgm_time_2`,`bgm_cue_name_2`,`bgm_cuesheet_name_2`,`bgm_time_3`,`bgm_cue_name_3`,`bgm_cuesheet_name_3`,`bgm_time_4`,`bgm_cue_name_4`,`bgm_cuesheet_name_4`,`bgm_time_5`,`bgm_cue_name_5`,`bgm_cuesheet_name_5`,`bgm_time_6`,`bgm_cue_name_6`,`bgm_cuesheet_name_6`,`bgm_time_7`,`bgm_cue_name_7`,`bgm_cuesheet_name_7`,`bgm_time_8`,`bgm_cue_name_8`,`bgm_cuesheet_name_8`,`bgm_time_9`,`bgm_cue_name_9`,`bgm_cuesheet_name_9`,`bgm_time_10`,`bgm_cue_name_10`,`bgm_cuesheet_name_10`,`bgm_time_11`,`bgm_cue_name_11`,`bgm_cuesheet_name_11`,`bgm_time_12`,`bgm_cue_name_12`,`bgm_cuesheet_name_12`,`bgm_time_13`,`bgm_cue_name_13`,`bgm_cuesheet_name_13`,`bgm_time_14`,`bgm_cue_name_14`,`bgm_cuesheet_name_14`,`bgm_time_15`,`bgm_cue_name_15`,`bgm_cuesheet_name_15`,`bgm_time_16`,`bgm_cue_name_16`,`bgm_cuesheet_name_16`,`bgm_time_17`,`bgm_cue_name_17`,`bgm_cuesheet_name_17`,`bgm_time_18`,`bgm_cue_name_18`,`bgm_cuesheet_name_18`,`bgm_time_19`,`bgm_cue_name_19`,`bgm_cuesheet_name_19`,`bgm_time_20`,`bgm_cue_name_20`,`bgm_cuesheet_name_20`,`bgm_time_21`,`bgm_cue_name_21`,`bgm_cuesheet_name_21`,`bgm_time_22`,`bgm_cue_name_22`,`bgm_cuesheet_name_22`,`bgm_time_23`,`bgm_cue_name_23`,`bgm_cuesheet_name_23`,`bgm_time_24`,`bgm_cue_name_24`,`bgm_cuesheet_name_24`,`bgm_time_25`,`bgm_cue_name_25`,`bgm_cuesheet_name_25`,`bgm_time_26`,`bgm_cue_name_26`,`bgm_cuesheet_name_26`,`bgm_time_27`,`bgm_cue_name_27`,`bgm_cuesheet_name_27`,`bgm_time_28`,`bgm_cue_name_28`,`bgm_cuesheet_name_28`,`bgm_time_29`,`bgm_cue_name_29`,`bgm_cuesheet_name_29`,`bgm_time_30`,`bgm_cue_name_30`,`bgm_cuesheet_name_30`,`bgm_trigger_time_ago`,`bgm_trigger_cue_name`,`bgm_trigger_cuesheet_name`,`bgm_skip_trigger_cue_name`,`bgm_skip_trigger_cuesheet_name` FROM `race_bgm_pattern` WHERE `id`=?;"));
		}
		return preparedQuery;
	}

	public Query GetSelectAllQuery_RaceBgmPattern()
	{
		Connection connection = _GetOpenedConnection();
		return (Query)(object)connection.Query("SELECT `id`,`bgm_time_1`,`bgm_cue_name_1`,`bgm_cuesheet_name_1`,`bgm_time_2`,`bgm_cue_name_2`,`bgm_cuesheet_name_2`,`bgm_time_3`,`bgm_cue_name_3`,`bgm_cuesheet_name_3`,`bgm_time_4`,`bgm_cue_name_4`,`bgm_cuesheet_name_4`,`bgm_time_5`,`bgm_cue_name_5`,`bgm_cuesheet_name_5`,`bgm_time_6`,`bgm_cue_name_6`,`bgm_cuesheet_name_6`,`bgm_time_7`,`bgm_cue_name_7`,`bgm_cuesheet_name_7`,`bgm_time_8`,`bgm_cue_name_8`,`bgm_cuesheet_name_8`,`bgm_time_9`,`bgm_cue_name_9`,`bgm_cuesheet_name_9`,`bgm_time_10`,`bgm_cue_name_10`,`bgm_cuesheet_name_10`,`bgm_time_11`,`bgm_cue_name_11`,`bgm_cuesheet_name_11`,`bgm_time_12`,`bgm_cue_name_12`,`bgm_cuesheet_name_12`,`bgm_time_13`,`bgm_cue_name_13`,`bgm_cuesheet_name_13`,`bgm_time_14`,`bgm_cue_name_14`,`bgm_cuesheet_name_14`,`bgm_time_15`,`bgm_cue_name_15`,`bgm_cuesheet_name_15`,`bgm_time_16`,`bgm_cue_name_16`,`bgm_cuesheet_name_16`,`bgm_time_17`,`bgm_cue_name_17`,`bgm_cuesheet_name_17`,`bgm_time_18`,`bgm_cue_name_18`,`bgm_cuesheet_name_18`,`bgm_time_19`,`bgm_cue_name_19`,`bgm_cuesheet_name_19`,`bgm_time_20`,`bgm_cue_name_20`,`bgm_cuesheet_name_20`,`bgm_time_21`,`bgm_cue_name_21`,`bgm_cuesheet_name_21`,`bgm_time_22`,`bgm_cue_name_22`,`bgm_cuesheet_name_22`,`bgm_time_23`,`bgm_cue_name_23`,`bgm_cuesheet_name_23`,`bgm_time_24`,`bgm_cue_name_24`,`bgm_cuesheet_name_24`,`bgm_time_25`,`bgm_cue_name_25`,`bgm_cuesheet_name_25`,`bgm_time_26`,`bgm_cue_name_26`,`bgm_cuesheet_name_26`,`bgm_time_27`,`bgm_cue_name_27`,`bgm_cuesheet_name_27`,`bgm_time_28`,`bgm_cue_name_28`,`bgm_cuesheet_name_28`,`bgm_time_29`,`bgm_cue_name_29`,`bgm_cuesheet_name_29`,`bgm_time_30`,`bgm_cue_name_30`,`bgm_cuesheet_name_30`,`bgm_trigger_time_ago`,`bgm_trigger_cue_name`,`bgm_trigger_cuesheet_name`,`bgm_skip_trigger_cue_name`,`bgm_skip_trigger_cuesheet_name` FROM `race_bgm_pattern`;");
	}

	public PreparedQuery GetSelectQuery_RaceBgmCutin()
	{
		PreparedQuery preparedQuery = _selectQuery_masterRaceBgmCutin;
		if (preparedQuery == null)
		{
			Connection connection = _GetOpenedConnection();
			preparedQuery = (_selectQuery_masterRaceBgmCutin = connection.PreparedQuery("SELECT `card_id`,`bgm_group_id`,`fadeout_time`,`exclusive_control`,`is_jingle`,`short_cutin_bgm_cue_name`,`short_cutin_bgm_cuesheet_name`,`long_cutin_bgm_cue_name`,`long_cutin_bgm_cuesheet_name` FROM `race_bgm_cutin` WHERE `id`=?;"));
		}
		return preparedQuery;
	}

	public PreparedQuery GetSelectQueryWithIndex_RaceBgmCutin_CardId()
	{
		PreparedQuery preparedQuery = _indexedSelectQuery_raceBgmCutin_cardId;
		if (preparedQuery == null)
		{
			Connection connection = _GetOpenedConnection();
			preparedQuery = (_indexedSelectQuery_raceBgmCutin_cardId = connection.PreparedQuery("SELECT `id`,`bgm_group_id`,`fadeout_time`,`exclusive_control`,`is_jingle`,`short_cutin_bgm_cue_name`,`short_cutin_bgm_cuesheet_name`,`long_cutin_bgm_cue_name`,`long_cutin_bgm_cuesheet_name` FROM `race_bgm_cutin` WHERE `card_id`=?;"));
		}
		return preparedQuery;
	}

	public PreparedQuery GetSelectQueryWithIndex_RaceBgmCutin_BgmGroupId()
	{
		PreparedQuery preparedQuery = _indexedSelectQuery_raceBgmCutin_bgmGroupId;
		if (preparedQuery == null)
		{
			Connection connection = _GetOpenedConnection();
			preparedQuery = (_indexedSelectQuery_raceBgmCutin_bgmGroupId = connection.PreparedQuery("SELECT `id`,`card_id`,`fadeout_time`,`exclusive_control`,`is_jingle`,`short_cutin_bgm_cue_name`,`short_cutin_bgm_cuesheet_name`,`long_cutin_bgm_cue_name`,`long_cutin_bgm_cuesheet_name` FROM `race_bgm_cutin` WHERE `bgm_group_id`=? ORDER BY `id` ASC;"));
		}
		return preparedQuery;
	}

	public PreparedQuery GetSelectQueryWithIndex_RaceBgmCutin_CardId_BgmGroupId()
	{
		PreparedQuery preparedQuery = _indexedSelectQuery_raceBgmCutin_cardId_bgmGroupId;
		if (preparedQuery == null)
		{
			Connection connection = _GetOpenedConnection();
			preparedQuery = (_indexedSelectQuery_raceBgmCutin_cardId_bgmGroupId = connection.PreparedQuery("SELECT `id`,`fadeout_time`,`exclusive_control`,`is_jingle`,`short_cutin_bgm_cue_name`,`short_cutin_bgm_cuesheet_name`,`long_cutin_bgm_cue_name`,`long_cutin_bgm_cuesheet_name` FROM `race_bgm_cutin` WHERE `card_id`=? AND `bgm_group_id`=? ORDER BY `id` ASC;"));
		}
		return preparedQuery;
	}

	public Query GetSelectAllQuery_RaceBgmCutin()
	{
		Connection connection = _GetOpenedConnection();
		return (Query)(object)connection.Query("SELECT `id`,`card_id`,`bgm_group_id`,`fadeout_time`,`exclusive_control`,`is_jingle`,`short_cutin_bgm_cue_name`,`short_cutin_bgm_cuesheet_name`,`long_cutin_bgm_cue_name`,`long_cutin_bgm_cuesheet_name` FROM `race_bgm_cutin`;");
	}

	public PreparedQuery GetSelectQuery_RaceJikkyoBase()
	{
		PreparedQuery preparedQuery = _selectQuery_masterRaceJikkyoBase;
		if (preparedQuery == null)
		{
			Connection connection = _GetOpenedConnection();
			preparedQuery = (_selectQuery_masterRaceJikkyoBase = connection.PreparedQuery("SELECT `mode`,`sub_mode`,`sub_mode_jump`,`situation`,`sub_situation`,`situation_end`,`disable_reentry_situation`,`trigger0`,`trigger1`,`trigger2`,`trigger3`,`trigger4`,`trigger5`,`trigger6`,`trigger7`,`trigger8`,`trigger9`,`message_group`,`comment_group`,`priority`,`per`,`immediate`,`discard`,`tension`,`camera_id`,`camera_horse1`,`camera_horse2`,`is_force_play_event_camera`,`disable_reuse` FROM `race_jikkyo_base` WHERE `id`=?;"));
		}
		return preparedQuery;
	}

	public PreparedQuery GetSelectQueryWithIndex_RaceJikkyoBase_Mode()
	{
		PreparedQuery preparedQuery = _indexedSelectQuery_raceJikkyoBase_mode;
		if (preparedQuery == null)
		{
			Connection connection = _GetOpenedConnection();
			preparedQuery = (_indexedSelectQuery_raceJikkyoBase_mode = connection.PreparedQuery("SELECT `id`,`sub_mode`,`sub_mode_jump`,`situation`,`sub_situation`,`situation_end`,`disable_reentry_situation`,`trigger0`,`trigger1`,`trigger2`,`trigger3`,`trigger4`,`trigger5`,`trigger6`,`trigger7`,`trigger8`,`trigger9`,`message_group`,`comment_group`,`priority`,`per`,`immediate`,`discard`,`tension`,`camera_id`,`camera_horse1`,`camera_horse2`,`is_force_play_event_camera`,`disable_reuse` FROM `race_jikkyo_base` WHERE `mode`=?;"));
		}
		return preparedQuery;
	}

	public Query GetSelectAllQuery_RaceJikkyoBase()
	{
		Connection connection = _GetOpenedConnection();
		return (Query)(object)connection.Query("SELECT `id`,`mode`,`sub_mode`,`sub_mode_jump`,`situation`,`sub_situation`,`situation_end`,`disable_reentry_situation`,`trigger0`,`trigger1`,`trigger2`,`trigger3`,`trigger4`,`trigger5`,`trigger6`,`trigger7`,`trigger8`,`trigger9`,`message_group`,`comment_group`,`priority`,`per`,`immediate`,`discard`,`tension`,`camera_id`,`camera_horse1`,`camera_horse2`,`is_force_play_event_camera`,`disable_reuse` FROM `race_jikkyo_base`;");
	}

	public PreparedQuery GetSelectQuery_RaceJikkyoBaseVenus()
	{
		PreparedQuery preparedQuery = _selectQuery_masterRaceJikkyoBaseVenus;
		if (preparedQuery == null)
		{
			Connection connection = _GetOpenedConnection();
			preparedQuery = (_selectQuery_masterRaceJikkyoBaseVenus = connection.PreparedQuery("SELECT `mode`,`sub_mode`,`sub_mode_jump`,`situation`,`sub_situation`,`situation_end`,`disable_reentry_situation`,`trigger0`,`trigger1`,`trigger2`,`trigger3`,`trigger4`,`trigger5`,`trigger6`,`trigger7`,`trigger8`,`trigger9`,`message_group`,`comment_group`,`priority`,`per`,`immediate`,`discard`,`tension`,`camera_id`,`camera_horse1`,`camera_horse2`,`disable_reuse` FROM `race_jikkyo_base_venus` WHERE `id`=?;"));
		}
		return preparedQuery;
	}

	public PreparedQuery GetSelectQueryWithIndex_RaceJikkyoBaseVenus_Mode()
	{
		PreparedQuery preparedQuery = _indexedSelectQuery_raceJikkyoBaseVenus_mode;
		if (preparedQuery == null)
		{
			Connection connection = _GetOpenedConnection();
			preparedQuery = (_indexedSelectQuery_raceJikkyoBaseVenus_mode = connection.PreparedQuery("SELECT `id`,`sub_mode`,`sub_mode_jump`,`situation`,`sub_situation`,`situation_end`,`disable_reentry_situation`,`trigger0`,`trigger1`,`trigger2`,`trigger3`,`trigger4`,`trigger5`,`trigger6`,`trigger7`,`trigger8`,`trigger9`,`message_group`,`comment_group`,`priority`,`per`,`immediate`,`discard`,`tension`,`camera_id`,`camera_horse1`,`camera_horse2`,`disable_reuse` FROM `race_jikkyo_base_venus` WHERE `mode`=?;"));
		}
		return preparedQuery;
	}

	public Query GetSelectAllQuery_RaceJikkyoBaseVenus()
	{
		Connection connection = _GetOpenedConnection();
		return (Query)(object)connection.Query("SELECT `id`,`mode`,`sub_mode`,`sub_mode_jump`,`situation`,`sub_situation`,`situation_end`,`disable_reentry_situation`,`trigger0`,`trigger1`,`trigger2`,`trigger3`,`trigger4`,`trigger5`,`trigger6`,`trigger7`,`trigger8`,`trigger9`,`message_group`,`comment_group`,`priority`,`per`,`immediate`,`discard`,`tension`,`camera_id`,`camera_horse1`,`camera_horse2`,`disable_reuse` FROM `race_jikkyo_base_venus`;");
	}

	public PreparedQuery GetSelectQuery_RaceJikkyoComment()
	{
		PreparedQuery preparedQuery = _selectQuery_masterRaceJikkyoComment;
		if (preparedQuery == null)
		{
			Connection connection = _GetOpenedConnection();
			preparedQuery = (_selectQuery_masterRaceJikkyoComment = connection.PreparedQuery("SELECT `group_id`,`message`,`voice`,`per`,`message_group`,`omit_tag` FROM `race_jikkyo_comment` WHERE `id`=?;"));
		}
		return preparedQuery;
	}

	public PreparedQuery GetSelectQueryWithIndex_RaceJikkyoComment_GroupId()
	{
		PreparedQuery preparedQuery = _indexedSelectQuery_raceJikkyoComment_groupId;
		if (preparedQuery == null)
		{
			Connection connection = _GetOpenedConnection();
			preparedQuery = (_indexedSelectQuery_raceJikkyoComment_groupId = connection.PreparedQuery("SELECT `id`,`message`,`voice`,`per`,`message_group`,`omit_tag` FROM `race_jikkyo_comment` WHERE `group_id`=?;"));
		}
		return preparedQuery;
	}

	public PreparedQuery GetSelectQueryWithIndex_RaceJikkyoComment_MessageGroup()
	{
		PreparedQuery preparedQuery = _indexedSelectQuery_raceJikkyoComment_messageGroup;
		if (preparedQuery == null)
		{
			Connection connection = _GetOpenedConnection();
			preparedQuery = (_indexedSelectQuery_raceJikkyoComment_messageGroup = connection.PreparedQuery("SELECT `id`,`group_id`,`message`,`voice`,`per`,`omit_tag` FROM `race_jikkyo_comment` WHERE `message_group`=?;"));
		}
		return preparedQuery;
	}

	public Query GetSelectAllQuery_RaceJikkyoComment()
	{
		Connection connection = _GetOpenedConnection();
		return (Query)(object)connection.Query("SELECT `id`,`group_id`,`message`,`voice`,`per`,`message_group`,`omit_tag` FROM `race_jikkyo_comment`;");
	}

	public PreparedQuery GetSelectQuery_RaceJikkyoCue()
	{
		PreparedQuery preparedQuery = _selectQuery_masterRaceJikkyoCue;
		if (preparedQuery == null)
		{
			Connection connection = _GetOpenedConnection();
			preparedQuery = (_selectQuery_masterRaceJikkyoCue = connection.PreparedQuery("SELECT `condition_type_1`,`condition_value_1`,`condition_type_2`,`condition_value_2`,`condition_type_3`,`condition_value_3`,`cuesheet_name` FROM `race_jikkyo_cue` WHERE `id`=? AND `cuesheet_type`=?;"));
		}
		return preparedQuery;
	}

	public PreparedQuery GetSelectQueryWithIndex_RaceJikkyoCue_CuesheetType()
	{
		PreparedQuery preparedQuery = _indexedSelectQuery_raceJikkyoCue_cuesheetType;
		if (preparedQuery == null)
		{
			Connection connection = _GetOpenedConnection();
			preparedQuery = (_indexedSelectQuery_raceJikkyoCue_cuesheetType = connection.PreparedQuery("SELECT `id`,`condition_type_1`,`condition_value_1`,`condition_type_2`,`condition_value_2`,`condition_type_3`,`condition_value_3`,`cuesheet_name` FROM `race_jikkyo_cue` WHERE `cuesheet_type`=?;"));
		}
		return preparedQuery;
	}

	public Query GetSelectAllQuery_RaceJikkyoCue()
	{
		Connection connection = _GetOpenedConnection();
		return (Query)(object)connection.Query("SELECT `id`,`condition_type_1`,`condition_value_1`,`condition_type_2`,`condition_value_2`,`condition_type_3`,`condition_value_3`,`cuesheet_name`,`cuesheet_type` FROM `race_jikkyo_cue`;");
	}

	public PreparedQuery GetSelectQuery_RaceJikkyoMessage()
	{
		PreparedQuery preparedQuery = _selectQuery_masterRaceJikkyoMessage;
		if (preparedQuery == null)
		{
			Connection connection = _GetOpenedConnection();
			preparedQuery = (_selectQuery_masterRaceJikkyoMessage = connection.PreparedQuery("SELECT `group_id`,`message`,`voice`,`per`,`comment_group`,`reuse`,`omit_tag` FROM `race_jikkyo_message` WHERE `id`=?;"));
		}
		return preparedQuery;
	}

	public PreparedQuery GetSelectQueryWithIndex_RaceJikkyoMessage_GroupId()
	{
		PreparedQuery preparedQuery = _indexedSelectQuery_raceJikkyoMessage_groupId;
		if (preparedQuery == null)
		{
			Connection connection = _GetOpenedConnection();
			preparedQuery = (_indexedSelectQuery_raceJikkyoMessage_groupId = connection.PreparedQuery("SELECT `id`,`message`,`voice`,`per`,`comment_group`,`reuse`,`omit_tag` FROM `race_jikkyo_message` WHERE `group_id`=?;"));
		}
		return preparedQuery;
	}

	public PreparedQuery GetSelectQueryWithIndex_RaceJikkyoMessage_CommentGroup()
	{
		PreparedQuery preparedQuery = _indexedSelectQuery_raceJikkyoMessage_commentGroup;
		if (preparedQuery == null)
		{
			Connection connection = _GetOpenedConnection();
			preparedQuery = (_indexedSelectQuery_raceJikkyoMessage_commentGroup = connection.PreparedQuery("SELECT `id`,`group_id`,`message`,`voice`,`per`,`reuse`,`omit_tag` FROM `race_jikkyo_message` WHERE `comment_group`=?;"));
		}
		return preparedQuery;
	}

	public Query GetSelectAllQuery_RaceJikkyoMessage()
	{
		Connection connection = _GetOpenedConnection();
		return (Query)(object)connection.Query("SELECT `id`,`group_id`,`message`,`voice`,`per`,`comment_group`,`reuse`,`omit_tag` FROM `race_jikkyo_message`;");
	}

	public PreparedQuery GetSelectQuery_RaceJikkyoRace()
	{
		PreparedQuery preparedQuery = _selectQuery_masterRaceJikkyoRace;
		if (preparedQuery == null)
		{
			Connection connection = _GetOpenedConnection();
			preparedQuery = (_selectQuery_masterRaceJikkyoRace = connection.PreparedQuery("SELECT `cue_id` FROM `race_jikkyo_race` WHERE `id`=?;"));
		}
		return preparedQuery;
	}

	public Query GetSelectAllQuery_RaceJikkyoRace()
	{
		Connection connection = _GetOpenedConnection();
		return (Query)(object)connection.Query("SELECT `id`,`cue_id` FROM `race_jikkyo_race`;");
	}

	public PreparedQuery GetSelectQuery_RaceJikkyoTrigger()
	{
		PreparedQuery preparedQuery = _selectQuery_masterRaceJikkyoTrigger;
		if (preparedQuery == null)
		{
			Connection connection = _GetOpenedConnection();
			preparedQuery = (_selectQuery_masterRaceJikkyoTrigger = connection.PreparedQuery("SELECT `command`,`inequality`,`horse1`,`horse2`,`param1`,`param2` FROM `race_jikkyo_trigger` WHERE `id`=?;"));
		}
		return preparedQuery;
	}

	public Query GetSelectAllQuery_RaceJikkyoTrigger()
	{
		Connection connection = _GetOpenedConnection();
		return (Query)(object)connection.Query("SELECT `id`,`command`,`inequality`,`horse1`,`horse2`,`param1`,`param2` FROM `race_jikkyo_trigger`;");
	}

	public PreparedQuery GetSelectQuery_RacePlayerCamera()
	{
		PreparedQuery preparedQuery = _selectQuery_masterRacePlayerCamera;
		if (preparedQuery == null)
		{
			Connection connection = _GetOpenedConnection();
			preparedQuery = (_selectQuery_masterRacePlayerCamera = connection.PreparedQuery("SELECT `priority`,`prefab_name`,`category` FROM `race_player_camera` WHERE `id`=?;"));
		}
		return preparedQuery;
	}

	public PreparedQuery GetSelectQueryWithIndex_RacePlayerCamera_PrefabName()
	{
		PreparedQuery preparedQuery = _indexedSelectQuery_racePlayerCamera_prefabName;
		if (preparedQuery == null)
		{
			Connection connection = _GetOpenedConnection();
			preparedQuery = (_indexedSelectQuery_racePlayerCamera_prefabName = connection.PreparedQuery("SELECT `id`,`priority`,`category` FROM `race_player_camera` WHERE `prefab_name`=?;"));
		}
		return preparedQuery;
	}

	public PreparedQuery GetSelectQueryWithIndex_RacePlayerCamera_Category()
	{
		PreparedQuery preparedQuery = _indexedSelectQuery_racePlayerCamera_category;
		if (preparedQuery == null)
		{
			Connection connection = _GetOpenedConnection();
			preparedQuery = (_indexedSelectQuery_racePlayerCamera_category = connection.PreparedQuery("SELECT `id`,`priority`,`prefab_name` FROM `race_player_camera` WHERE `category`=? ORDER BY `id` ASC;"));
		}
		return preparedQuery;
	}

	public Query GetSelectAllQuery_RacePlayerCamera()
	{
		Connection connection = _GetOpenedConnection();
		return (Query)(object)connection.Query("SELECT `id`,`priority`,`prefab_name`,`category` FROM `race_player_camera`;");
	}

	public PreparedQuery GetSelectQuery_RaceTrack()
	{
		PreparedQuery preparedQuery = _selectQuery_masterRaceTrack;
		if (preparedQuery == null)
		{
			Connection connection = _GetOpenedConnection();
			preparedQuery = (_selectQuery_masterRaceTrack = connection.PreparedQuery("SELECT `initial_lane_type`,`enable_half_gate`,`horse_num_gate_variation`,`turf_vision_type`,`footsmoke_color_type`,`area`,`overrun_result_type`,`flag_type`,`gate_panel_type`,`gate_lamp_type`,`board_condition_type`,`result_board_type` FROM `race_track` WHERE `id`=?;"));
		}
		return preparedQuery;
	}

	public Query GetSelectAllQuery_RaceTrack()
	{
		Connection connection = _GetOpenedConnection();
		return (Query)(object)connection.Query("SELECT `id`,`initial_lane_type`,`enable_half_gate`,`horse_num_gate_variation`,`turf_vision_type`,`footsmoke_color_type`,`area`,`overrun_result_type`,`flag_type`,`gate_panel_type`,`gate_lamp_type`,`board_condition_type`,`result_board_type` FROM `race_track`;");
	}

	public PreparedQuery GetSelectQuery_RaceCondition()
	{
		PreparedQuery preparedQuery = _selectQuery_masterRaceCondition;
		if (preparedQuery == null)
		{
			Connection connection = _GetOpenedConnection();
			preparedQuery = (_selectQuery_masterRaceCondition = connection.PreparedQuery("SELECT `area`,`season`,`weather`,`sub_weather`,`ground_type`,`ground`,`rate` FROM `race_condition` WHERE `id`=?;"));
		}
		return preparedQuery;
	}

	public PreparedQuery GetSelectQueryWithIndex_RaceCondition_Season_Ground()
	{
		PreparedQuery preparedQuery = _indexedSelectQuery_raceCondition_season_ground;
		if (preparedQuery == null)
		{
			Connection connection = _GetOpenedConnection();
			preparedQuery = (_indexedSelectQuery_raceCondition_season_ground = connection.PreparedQuery("SELECT `id`,`area`,`weather`,`sub_weather`,`ground_type`,`rate` FROM `race_condition` WHERE `season`=? AND `ground`=?;"));
		}
		return preparedQuery;
	}

	public PreparedQuery GetSelectQueryWithIndex_RaceCondition_Season_Weather()
	{
		PreparedQuery preparedQuery = _indexedSelectQuery_raceCondition_season_weather;
		if (preparedQuery == null)
		{
			Connection connection = _GetOpenedConnection();
			preparedQuery = (_indexedSelectQuery_raceCondition_season_weather = connection.PreparedQuery("SELECT `id`,`area`,`sub_weather`,`ground_type`,`ground`,`rate` FROM `race_condition` WHERE `season`=? AND `weather`=?;"));
		}
		return preparedQuery;
	}

	public PreparedQuery GetSelectQueryWithIndex_RaceCondition_Weather_Ground()
	{
		PreparedQuery preparedQuery = _indexedSelectQuery_raceCondition_weather_ground;
		if (preparedQuery == null)
		{
			Connection connection = _GetOpenedConnection();
			preparedQuery = (_indexedSelectQuery_raceCondition_weather_ground = connection.PreparedQuery("SELECT `id`,`area`,`season`,`sub_weather`,`ground_type`,`rate` FROM `race_condition` WHERE `weather`=? AND `ground`=?;"));
		}
		return preparedQuery;
	}

	public PreparedQuery GetSelectQueryWithIndex_RaceCondition_Ground_Weather()
	{
		PreparedQuery preparedQuery = _indexedSelectQuery_raceCondition_ground_weather;
		if (preparedQuery == null)
		{
			Connection connection = _GetOpenedConnection();
			preparedQuery = (_indexedSelectQuery_raceCondition_ground_weather = connection.PreparedQuery("SELECT `id`,`area`,`season`,`sub_weather`,`ground_type`,`rate` FROM `race_condition` WHERE `ground`=? AND `weather`=?;"));
		}
		return preparedQuery;
	}

	public Query GetSelectAllQuery_RaceCondition()
	{
		Connection connection = _GetOpenedConnection();
		return (Query)(object)connection.Query("SELECT `id`,`area`,`season`,`weather`,`sub_weather`,`ground_type`,`ground`,`rate` FROM `race_condition`;");
	}

	public PreparedQuery GetSelectQuery_RaceTrophy()
	{
		PreparedQuery preparedQuery = _selectQuery_masterRaceTrophy;
		if (preparedQuery == null)
		{
			Connection connection = _GetOpenedConnection();
			preparedQuery = (_selectQuery_masterRaceTrophy = connection.PreparedQuery("SELECT `trophy_id`,`race_instance_id`,`original_flag`,`disp_order`,`size`,`event_type`,`start_date`,`display_end_date` FROM `race_trophy` WHERE `id`=?;"));
		}
		return preparedQuery;
	}

	public PreparedQuery GetSelectQueryWithIndex_RaceTrophy_TrophyId()
	{
		PreparedQuery preparedQuery = _indexedSelectQuery_raceTrophy_trophyId;
		if (preparedQuery == null)
		{
			Connection connection = _GetOpenedConnection();
			preparedQuery = (_indexedSelectQuery_raceTrophy_trophyId = connection.PreparedQuery("SELECT `id`,`race_instance_id`,`original_flag`,`disp_order`,`size`,`event_type`,`start_date`,`display_end_date` FROM `race_trophy` WHERE `trophy_id`=? ORDER BY `id` ASC;"));
		}
		return preparedQuery;
	}

	public PreparedQuery GetSelectQueryWithIndex_RaceTrophy_RaceInstanceId()
	{
		PreparedQuery preparedQuery = _indexedSelectQuery_raceTrophy_raceInstanceId;
		if (preparedQuery == null)
		{
			Connection connection = _GetOpenedConnection();
			preparedQuery = (_indexedSelectQuery_raceTrophy_raceInstanceId = connection.PreparedQuery("SELECT `id`,`trophy_id`,`original_flag`,`disp_order`,`size`,`event_type`,`start_date`,`display_end_date` FROM `race_trophy` WHERE `race_instance_id`=?;"));
		}
		return preparedQuery;
	}

	public Query GetSelectAllQuery_RaceTrophy()
	{
		Connection connection = _GetOpenedConnection();
		return (Query)(object)connection.Query("SELECT `id`,`trophy_id`,`race_instance_id`,`original_flag`,`disp_order`,`size`,`event_type`,`start_date`,`display_end_date` FROM `race_trophy`;");
	}

	public PreparedQuery GetSelectQuery_RaceOverrunPattern()
	{
		PreparedQuery preparedQuery = _selectQuery_masterRaceOverrunPattern;
		if (preparedQuery == null)
		{
			Connection connection = _GetOpenedConnection();
			preparedQuery = (_selectQuery_masterRaceOverrunPattern = connection.PreparedQuery("SELECT `finish_order_0_type`,`finish_order_1_type`,`finish_order_2_type`,`finish_order_3_type`,`finish_order_4_type`,`finish_order_lose_type` FROM `race_overrun_pattern` WHERE `id`=?;"));
		}
		return preparedQuery;
	}

	public Query GetSelectAllQuery_RaceOverrunPattern()
	{
		Connection connection = _GetOpenedConnection();
		return (Query)(object)connection.Query("SELECT `id`,`finish_order_0_type`,`finish_order_1_type`,`finish_order_2_type`,`finish_order_3_type`,`finish_order_4_type`,`finish_order_lose_type` FROM `race_overrun_pattern`;");
	}

	public PreparedQuery GetSelectQuery_MobData()
	{
		PreparedQuery preparedQuery = _selectQuery_masterMobData;
		if (preparedQuery == null)
		{
			Connection connection = _GetOpenedConnection();
			preparedQuery = (_selectQuery_masterMobData = connection.PreparedQuery("SELECT `chara_face_model`,`chara_skin_color`,`chara_hair_model`,`chara_hair_color`,`chara_height`,`chara_bust_size`,`socks`,`default_personality`,`race_personality`,`race_running_type`,`sex`,`dress_id`,`dress_color_id`,`use_live`,`hair_cutoff`,`attachment_model_id`,`capture_type`,`mayu_visible_type` FROM `mob_data` WHERE `mob_id`=?;"));
		}
		return preparedQuery;
	}

	public Query GetSelectAllQuery_MobData()
	{
		Connection connection = _GetOpenedConnection();
		return (Query)(object)connection.Query("SELECT `mob_id`,`chara_face_model`,`chara_skin_color`,`chara_hair_model`,`chara_hair_color`,`chara_height`,`chara_bust_size`,`socks`,`default_personality`,`race_personality`,`race_running_type`,`sex`,`dress_id`,`dress_color_id`,`use_live`,`hair_cutoff`,`attachment_model_id`,`capture_type`,`mayu_visible_type` FROM `mob_data`;");
	}

	public PreparedQuery GetSelectQuery_MobDressColorSet()
	{
		PreparedQuery preparedQuery = _selectQuery_masterMobDressColorSet;
		if (preparedQuery == null)
		{
			Connection connection = _GetOpenedConnection();
			preparedQuery = (_selectQuery_masterMobDressColorSet = connection.PreparedQuery("SELECT `color_r1`,`color_r2`,`color_g1`,`color_g2`,`color_b1`,`color_b2`,`toon_color_r1`,`toon_color_r2`,`toon_color_g1`,`toon_color_g2`,`toon_color_b1`,`toon_color_b2` FROM `mob_dress_color_set` WHERE `id`=?;"));
		}
		return preparedQuery;
	}

	public Query GetSelectAllQuery_MobDressColorSet()
	{
		Connection connection = _GetOpenedConnection();
		return (Query)(object)connection.Query("SELECT `id`,`color_r1`,`color_r2`,`color_g1`,`color_g2`,`color_b1`,`color_b2`,`toon_color_r1`,`toon_color_r2`,`toon_color_g1`,`toon_color_g2`,`toon_color_b1`,`toon_color_b2` FROM `mob_dress_color_set`;");
	}

	public PreparedQuery GetSelectQuery_MobHairColorSet()
	{
		PreparedQuery preparedQuery = _selectQuery_masterMobHairColorSet;
		if (preparedQuery == null)
		{
			Connection connection = _GetOpenedConnection();
			preparedQuery = (_selectQuery_masterMobHairColorSet = connection.PreparedQuery("SELECT `hair_color_r1`,`hair_color_r2`,`hair_color_g1`,`hair_color_g2`,`hair_color_b1`,`hair_color_b2`,`hair_toon_color_r1`,`hair_toon_color_r2`,`hair_toon_color_g1`,`hair_toon_color_g2`,`hair_toon_color_b1`,`hair_toon_color_b2`,`mayu_color_r1`,`mayu_color_r2`,`mayu_color_g1`,`mayu_color_g2`,`mayu_color_b1`,`mayu_color_b2`,`mayu_toon_color_r1`,`mayu_toon_color_r2`,`mayu_toon_color_g1`,`mayu_toon_color_g2`,`mayu_toon_color_b1`,`mayu_toon_color_b2`,`eye_color_r1`,`eye_color_r2`,`eye_color_g1`,`eye_color_g2`,`eye_color_b1`,`eye_color_b2`,`tail_color_r1`,`tail_color_r2`,`tail_color_g1`,`tail_color_g2`,`tail_color_b1`,`tail_color_b2`,`tail_toon_color_r1`,`tail_toon_color_r2`,`tail_toon_color_g1`,`tail_toon_color_g2`,`tail_toon_color_b1`,`tail_toon_color_b2` FROM `mob_hair_color_set` WHERE `id`=?;"));
		}
		return preparedQuery;
	}

	public Query GetSelectAllQuery_MobHairColorSet()
	{
		Connection connection = _GetOpenedConnection();
		return (Query)(object)connection.Query("SELECT `id`,`hair_color_r1`,`hair_color_r2`,`hair_color_g1`,`hair_color_g2`,`hair_color_b1`,`hair_color_b2`,`hair_toon_color_r1`,`hair_toon_color_r2`,`hair_toon_color_g1`,`hair_toon_color_g2`,`hair_toon_color_b1`,`hair_toon_color_b2`,`mayu_color_r1`,`mayu_color_r2`,`mayu_color_g1`,`mayu_color_g2`,`mayu_color_b1`,`mayu_color_b2`,`mayu_toon_color_r1`,`mayu_toon_color_r2`,`mayu_toon_color_g1`,`mayu_toon_color_g2`,`mayu_toon_color_b1`,`mayu_toon_color_b2`,`eye_color_r1`,`eye_color_r2`,`eye_color_g1`,`eye_color_g2`,`eye_color_b1`,`eye_color_b2`,`tail_color_r1`,`tail_color_r2`,`tail_color_g1`,`tail_color_g2`,`tail_color_b1`,`tail_color_b2`,`tail_toon_color_r1`,`tail_toon_color_r2`,`tail_toon_color_g1`,`tail_toon_color_g2`,`tail_toon_color_b1`,`tail_toon_color_b2` FROM `mob_hair_color_set`;");
	}

	public PreparedQuery GetSelectQuery_AudienceData()
	{
		PreparedQuery preparedQuery = _selectQuery_masterAudienceData;
		if (preparedQuery == null)
		{
			Connection connection = _GetOpenedConnection();
			preparedQuery = (_selectQuery_masterAudienceData = connection.PreparedQuery("SELECT `chara_face_model`,`chara_skin_color`,`chara_hair_model`,`chara_hair_color`,`prop_id_1`,`prop_attach_node_name_type_1`,`prop_id_2`,`prop_attach_node_name_type_2`,`chara_height`,`shape`,`chara_bust_size`,`dress_id`,`dress_color_id` FROM `audience_data` WHERE `audience_id`=?;"));
		}
		return preparedQuery;
	}

	public Query GetSelectAllQuery_AudienceData()
	{
		Connection connection = _GetOpenedConnection();
		return (Query)(object)connection.Query("SELECT `audience_id`,`chara_face_model`,`chara_skin_color`,`chara_hair_model`,`chara_hair_color`,`prop_id_1`,`prop_attach_node_name_type_1`,`prop_id_2`,`prop_attach_node_name_type_2`,`chara_height`,`shape`,`chara_bust_size`,`dress_id`,`dress_color_id` FROM `audience_data`;");
	}

	public PreparedQuery GetSelectQuery_AudienceDressColorSet()
	{
		PreparedQuery preparedQuery = _selectQuery_masterAudienceDressColorSet;
		if (preparedQuery == null)
		{
			Connection connection = _GetOpenedConnection();
			preparedQuery = (_selectQuery_masterAudienceDressColorSet = connection.PreparedQuery("SELECT `color_r1`,`color_r2`,`color_g1`,`color_g2`,`color_b1`,`color_b2`,`toon_color_r1`,`toon_color_r2`,`toon_color_g1`,`toon_color_g2`,`toon_color_b1`,`toon_color_b2` FROM `audience_dress_color_set` WHERE `id`=?;"));
		}
		return preparedQuery;
	}

	public Query GetSelectAllQuery_AudienceDressColorSet()
	{
		Connection connection = _GetOpenedConnection();
		return (Query)(object)connection.Query("SELECT `id`,`color_r1`,`color_r2`,`color_g1`,`color_g2`,`color_b1`,`color_b2`,`toon_color_r1`,`toon_color_r2`,`toon_color_g1`,`toon_color_g2`,`toon_color_b1`,`toon_color_b2` FROM `audience_dress_color_set`;");
	}

	public PreparedQuery GetSelectQuery_AudienceHairColorSet()
	{
		PreparedQuery preparedQuery = _selectQuery_masterAudienceHairColorSet;
		if (preparedQuery == null)
		{
			Connection connection = _GetOpenedConnection();
			preparedQuery = (_selectQuery_masterAudienceHairColorSet = connection.PreparedQuery("SELECT `hair_color_r1`,`hair_color_r2`,`hair_color_g1`,`hair_color_g2`,`hair_color_b1`,`hair_color_b2`,`hair_toon_color_r1`,`hair_toon_color_r2`,`hair_toon_color_g1`,`hair_toon_color_g2`,`hair_toon_color_b1`,`hair_toon_color_b2`,`mayu_color_r1`,`mayu_color_r2`,`mayu_color_g1`,`mayu_color_g2`,`mayu_color_b1`,`mayu_color_b2`,`mayu_toon_color_r1`,`mayu_toon_color_r2`,`mayu_toon_color_g1`,`mayu_toon_color_g2`,`mayu_toon_color_b1`,`mayu_toon_color_b2`,`eye_color_r1`,`eye_color_r2`,`eye_color_g1`,`eye_color_g2`,`eye_color_b1`,`eye_color_b2` FROM `audience_hair_color_set` WHERE `id`=?;"));
		}
		return preparedQuery;
	}

	public Query GetSelectAllQuery_AudienceHairColorSet()
	{
		Connection connection = _GetOpenedConnection();
		return (Query)(object)connection.Query("SELECT `id`,`hair_color_r1`,`hair_color_r2`,`hair_color_g1`,`hair_color_g2`,`hair_color_b1`,`hair_color_b2`,`hair_toon_color_r1`,`hair_toon_color_r2`,`hair_toon_color_g1`,`hair_toon_color_g2`,`hair_toon_color_b1`,`hair_toon_color_b2`,`mayu_color_r1`,`mayu_color_r2`,`mayu_color_g1`,`mayu_color_g2`,`mayu_color_b1`,`mayu_color_b2`,`mayu_toon_color_r1`,`mayu_toon_color_r2`,`mayu_toon_color_g1`,`mayu_toon_color_g2`,`mayu_toon_color_b1`,`mayu_toon_color_b2`,`eye_color_r1`,`eye_color_r2`,`eye_color_g1`,`eye_color_g2`,`eye_color_b1`,`eye_color_b2` FROM `audience_hair_color_set`;");
	}

	public PreparedQuery GetSelectQueryWithIndex_AudienceImpostor_Season_Weather()
	{
		PreparedQuery preparedQuery = _indexedSelectQuery_audienceImpostor_season_weather;
		if (preparedQuery == null)
		{
			Connection connection = _GetOpenedConnection();
			preparedQuery = (_indexedSelectQuery_audienceImpostor_season_weather = connection.PreparedQuery("SELECT `scene_type`,`audience_group_id`,`group_id`,`pattern_1`,`pattern_2`,`pattern_3`,`pattern_4`,`pattern_5`,`pattern_6`,`pattern_7`,`pattern_8`,`pattern_9`,`pattern_10`,`situation_type` FROM `audience_impostor` WHERE `season`=? AND `weather`=?;"));
		}
		return preparedQuery;
	}

	public Query GetSelectAllQuery_AudienceImpostor()
	{
		Connection connection = _GetOpenedConnection();
		return (Query)(object)connection.Query("SELECT `scene_type`,`audience_group_id`,`season`,`weather`,`group_id`,`pattern_1`,`pattern_2`,`pattern_3`,`pattern_4`,`pattern_5`,`pattern_6`,`pattern_7`,`pattern_8`,`pattern_9`,`pattern_10`,`situation_type` FROM `audience_impostor`;");
	}

	public PreparedQuery GetSelectQueryWithIndex_AudienceImpostorLottery_GroupId_Pattern()
	{
		PreparedQuery preparedQuery = _indexedSelectQuery_audienceImpostorLottery_groupId_pattern;
		if (preparedQuery == null)
		{
			Connection connection = _GetOpenedConnection();
			preparedQuery = (_indexedSelectQuery_audienceImpostorLottery_groupId_pattern = connection.PreparedQuery("SELECT `asset_id`,`odds` FROM `audience_impostor_lottery` WHERE `group_id`=? AND `pattern`=?;"));
		}
		return preparedQuery;
	}

	public Query GetSelectAllQuery_AudienceImpostorLottery()
	{
		Connection connection = _GetOpenedConnection();
		return (Query)(object)connection.Query("SELECT `group_id`,`pattern`,`asset_id`,`odds` FROM `audience_impostor_lottery`;");
	}

	public PreparedQuery GetSelectQueryWithIndex_AudienceImpostorColorSet_ColorGroupId()
	{
		PreparedQuery preparedQuery = _indexedSelectQuery_audienceImpostorColorSet_colorGroupId;
		if (preparedQuery == null)
		{
			Connection connection = _GetOpenedConnection();
			preparedQuery = (_indexedSelectQuery_audienceImpostorColorSet_colorGroupId = connection.PreparedQuery("SELECT `color`,`odds` FROM `audience_impostor_color_set` WHERE `color_group_id`=?;"));
		}
		return preparedQuery;
	}

	public Query GetSelectAllQuery_AudienceImpostorColorSet()
	{
		Connection connection = _GetOpenedConnection();
		return (Query)(object)connection.Query("SELECT `color_group_id`,`color`,`odds` FROM `audience_impostor_color_set`;");
	}
}

