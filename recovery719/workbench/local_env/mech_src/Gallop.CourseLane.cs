public class CourseLane
{
	private const float GOAL_DIR_CALC_OFFSET = 10f;

	private const float BANK_ANGLE_SAMPLING_DIST = 10f;

	private CourseLaneAnim <CourseLaneAnim>k__BackingField;

	private CourseLaneAnim <CourseOverRunLaneAnim>k__BackingField;

	private float[] _courceBankAngle;

	private Vector3 _goalPos;

	private Vector3 _goalDir;

	private Quaternion _goalRot;

	private Vector3 _rotationFix;

	private Quaternion _rotationFixRot;

	private Quaternion _invRotationFixRot;

	private Vector3 _startPosition;

	private Quaternion _startRotation;

	[SpecialName]
	private extern CourseLaneAnim get_CourseLaneAnim();

	[SpecialName]
	private extern void set_CourseLaneAnim(CourseLaneAnim value);

	[SpecialName]
	private extern CourseLaneAnim get_CourseOverRunLaneAnim();

	[SpecialName]
	private extern void set_CourseOverRunLaneAnim(CourseLaneAnim value);

	[SpecialName]
	public extern int get_OverRunDistance();

	[SpecialName]
	public extern Vector3 get_StartPosition();

	[SpecialName]
	public extern Quaternion get_StartRotation();

	[SpecialName]
	public extern bool get_CourseOverRunLaneEnable();

	[SpecialName]
	public extern Quaternion get_InvRotationFix();

	public extern void Init(bool isCourseRight, CourseLaneAnim laneAnim, CourseLaneAnim overRunAnim, int courseDistance);

	public extern void Exit();

	private extern void _InitRotationFix(bool isCourseRight);

	private extern void _InitLane(CourseLaneAnim courseLaneAnim);

	private extern void _InitOverRunLane(CourseLaneAnim courseOverRunLaneAnim);

	private extern void _InitGoal(int courseDistance);

	public extern void InitCourseBankAngle(int courseDistance);

	public extern float GetCourseBankAngle(float distance);

	public extern void GetLaneTransform(float distance, out Vector3 position, out Quaternion rotation);

	public extern CourseLane();
}

