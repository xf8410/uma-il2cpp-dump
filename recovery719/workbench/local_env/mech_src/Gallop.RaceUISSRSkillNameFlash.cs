public class RaceUISSRSkillNameFlash : IRaceUISSRSkillNameFlash
{
	private const string MTN_SKILL_LEVEL = "MOT_skill_lv";

	private const string PLN_SKILL_NAME = "OBJ_skillname/offset/MOT_textarea/PLN_dum_skillname00";

	private const string PLN_SKILL_NAME_ADD = "OBJ_skillname_add/offset/MOT_textarea/PLN_dum_skillname00";

	private const string PLN_SKILL_LEVEL_1 = "PLN_dum_skilllevel00";

	private const string PLN_SKILL_LEVEL_10 = "PLN_dum_skilllevel01";

	private const string LABEL_SKILL_LEVEL_DIGIT1 = "level_1digit";

	private const string LABEL_SKILL_LEVEL_DIGIT2 = "level_2digit";

	private const string LABEL_START_UNIQUE_RARE = "in";

	private const string LABEL_START_UNIQUE = "in_short";

	private const string LABEL_SPEED_CHANGE = "stay";

	private const string LABEL_SPEED_RESET = "out";

	private const string LABEL_LAST = "out";

	private const int LEVEL_THRESHOLD = 10;

	private FlashPlayer _flPlayer;

	public extern void InitFlash(Transform parent, Mode bootMode);

	public extern void Play(int skillId, int level, CutInCategory category);

	public extern void Stop();

	public extern void Pause();

	public extern void Resume();

	public extern void SetSpeed(float speed);

	public extern void SetActive(bool isActive);

	private extern void SetupSkillNameTexture(int skillId);

	private extern void SetupSkillLevelTexture(int level);

	private extern void PlaySkillLevel(int level);

	private extern void OnSpeedReset();

	private extern void OnSpeedChange();

	private extern float GetAnimationLabelTime(string labelName);

	private extern float GetFlashRemainTime();

	private extern float GetFlashTotalTime();

	private extern float GetFlashCurrentTime();

	private extern float GetCutInRemainTime();

	public extern GameObject GetNameObj();

	public extern RaceUISSRSkillNameFlash();
}

