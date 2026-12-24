public abstract class RaceUtil
{
	private const float BASHIN_INT2FLOAT_ACCURACY = 10000f;

	public const int DISTANCE_TYPE_LONG_THRESHOLD = 2401;

	public const int DISTANCE_TYPE_MIDDLE_THRESHOLD = 1801;

	public const int DISTANCE_TYPE_MILE_THRESHOLD = 1401;

	public const float DIFFTIME_TO_LENGTH = 15f;

	public const float FINISHTIME_INT2FLOAT_ACCURACY = 0.0001f;

	private const int FINISHTIME_ACCURACY = 10;

	public const float SUPPORT_CARD_BONUS_INT2FLOAT_ACCURACY = 0.0001f;

	public const int FINISH_ORDER_NULL = -1;

	public const float FINISH_TIME_NULL = -1f;

	public const float FINISH_DIFF_TIME_NULL = 0f;

	public const int CUR_ORDER_DEFAULT = 0;

	public const float MAX_SPEED = 30f;

	public const float LANE_MOVE_SPEED_MAX = 0.6f;

	public const float LANE_MOVE_SPEED_MIN = 0f;

	private const float DECL_PERSEC_OVERRUN = 4f;

	public static extern float Distance2BashinFloat(float distance);

	public static extern int BashinFloat2Int(float bashin);

	public static extern CourseDistanceType CalcDistanceType(int distance);

	public static extern HorseLength GetHorseLength(float diffDistance);

	public static extern float DiffTime2Distance(float diffTime);

	public static extern HorseLength GetHorseLengthByDiffTime(float diffTime);

	public static extern float FinishTimeInt2Float(int value);

	public static extern int FinishTimeFloat2Int(float value);

	public static extern int HorseIndex2FrameOrder(int horseIndex);

	public static extern int FrameOrder2HorseIndex(int frameOrder);

	public static extern bool IsFinalCorner(float remainDistance, int cornerNo);

	public static extern bool GetCornerDistance(CourseParam courseParam, out float startDistance, out float endDistance);

	public static extern bool GetSlopeDistance(CourseParam courseParam, out float startDistance, out float endDistance);

	public static extern float CalcWorldPosXFromLane(float laneDistance);

	public static extern Rotation GetCourseRotationCategory(Rotation rotation);

	public static extern float SupportCardBonusInt2Float(int value);

	public static extern bool GetStraightParam(int[] courseParamValues, bool isExistLastStraightEvent, out bool isStart, out StraightFrontType frontType, out bool isLast);

	public static extern float CalcMaxSpeedBlock(AroundHorse blockHorse);

	public static extern float CalcDeclPerSec(HorsePhase phase, float hp, bool isFinished, bool isPaseDown, RaceParamDefine paramDefine);

	public static extern LaneType CalcLane(float laneDistance);

	public static extern float CalcLaneMoveSpeedBeforeFirstMoveLanePoint(IHorseRaceInfo horse, float speed);

	public static extern float CalcMoveLaneAccelPerSec(RaceParamDefine paramDefine);

	public static extern SkillCategory GetSkillCategory(SkillAbilityType abilityType);

	public static extern bool IsSkillTargetOwnHorse(SkillTargetType skillTargetType);

	public static extern SkillIconCategory GetSkillIconCategory(SkillAbilityType abilityType);

	public static extern bool IsSkillDemerit(SkillAbilityType abilityType, float abilityValue);

	private static extern bool IsSkillModifierDemerit(SkillModifierParam skillModifierParamType, float value);

	public static extern bool IsDebuff(SkillModifierParam skillModifierParamType, float value);

	public static extern bool IsDebuff(SkillAbilityType abilityType, float abilityValue);

	public static extern float GetBlockAllContinueTime(float blockFrontTime, float blockSideTime);

	public static extern int GetIntThresholdByPer(int total, int per);

	public static extern int Distance2Furlong(float distance);

	public static extern bool IsBasisDistance(int distance);

	public static extern bool UpdateTimer(ref float timeRemain, float deltaTime);

	public static extern List<> CalcCornerList(CourseParam[] courseParamArray, int courseDistance);

	public static extern List<> CalcSlopeList(CourseParam[] slopeEventArray);

	public static extern List<> CalcStraightList(CourseParam[] straightEventArray, bool isExistLastStraightEvent);

	public static extern float BashinServerVal2ClientVal(float bashin);

	public static extern void Int64ToBytesAddOffset(long val, ref byte[] retBytes, ref int retOffset);

	public static extern void BytesToInt16AddOffset(byte[] bytes, ref short retVal, ref int retOffset);

	public static extern short BytesToInt16AddOffset(byte[] bytes, ref int retOffset);

	public static extern void BytesToUInt16AddOffset(byte[] bytes, ref ushort retVal, ref int retOffset);

	public static extern ushort BytesToUInt16AddOffset(byte[] bytes, ref int retOffset);

	public static extern void BytesToInt32AddOffset(byte[] bytes, ref int retVal, ref int retOffset);

	public static extern int BytesToInt32AddOffset(byte[] bytes, ref int retOffset);

	public static extern int BytesToInt64AddOffsetCastInt32(byte[] bytes, ref int retOffset);

	public static extern void BytesToUInt32AddOffset(byte[] bytes, ref uint retVal, ref int retOffset);

	public static extern void BytesToInt64AddOffsetCastInt32(byte[] bytes, ref int retVal, ref int retOffset);

	public static extern void BytesToUInt64AddOffsetCastInt32(byte[] bytes, ref uint retVal, ref int retOffset);

	public static extern void BytesToInt64AddOffset(byte[] bytes, ref long retVal, ref int retOffset);

	public static extern void BytesToFloatAddOffset(byte[] bytes, ref float retVal, ref int retOffset);

	public static extern float BytesToFloatAddOffset(byte[] bytes, ref int retOffset);

	public static extern void BytesToByteAddOffset(byte[] bytes, ref byte retVal, ref int retOffset);

	public static extern byte BytesToByteAddOffset(byte[] bytes, ref int retOffset);

	public static extern void BytesToSByteAddOffset(byte[] bytes, ref sbyte retVal, ref int retOffset);

	public static extern sbyte BytesToSByteAddOffset(byte[] bytes, ref int retOffset);

	public static extern void BytesToInt32ArrayAddOffset(byte[] bytes, ref int[] retVals, ref int retOffset);

	public static extern void BytesToStringAddOffset(byte[] bytes, ref string retVal, ref int retOffset, Encoding encode);

	public static extern void Int32ToBytesAddOffset(int val, ref byte[] retBytes, ref int retOffset);

	public static extern void UInt32ToBytesAddOffset(uint val, ref byte[] retBytes, ref int retOffset);

	public static extern void UInt16ToBytesAddOffset(ushort val, ref byte[] retBytes, ref int retOffset);

	public static extern void FloatToBytesAddOffset(float val, ref byte[] retBytes, ref int retOffset);

	public static extern void Int32ArrayToBytesAddOffset(int[] vals, ref byte[] retBytes, ref int retOffset);

	public static extern void StringToBytesAddOffset(string val, ref byte[] retBytes, ref int retOffset, Encoding encode);

	public static extern void ByteToBytesAddOffset(byte val, ref byte[] retBytes, ref int retOffset);

	public static extern void BytesToBytesAddOffset(byte[] valFrom, ref byte[] retBytes, ref int retOffset);
}

