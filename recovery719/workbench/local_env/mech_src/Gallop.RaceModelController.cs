public class RaceModelController : global::ModelController
{
	public const float RUN_FAST_MOTION_SPEED = 1.125f;

	public const float RUN_NORMAL_MOTION_SPEED = 1f;

	public const float RUN_SLOW_MOTION_SPEED = 0.875f;

	public const float EYE_BLINK_INTERVAL_MIN = 5f;

	public const float EYE_BLINK_INTERVAL_MAX = 10f;

	private const float OUTLINE_WIDTH = 0.5f;

	private const float INVALID_WARMUP_CYSPRING_TIME = -1f;

	private const float WARMUP_TIME_WITH_SUPPRESSION = 0.5f;

	private const float AUDIO_PARTS_RANDOM_TIME_MIN = 0.4f;

	private const float AUDIO_PARTS_RANDOM_TIME_MAX = 0.8f;

	private const float AUDIO_PARTS_RANDOM_BEGIMTIME_MIN = 0f;

	private const float AUDIO_PARTS_RANDOM_BEGINTIME_MAX = 0.2f;

	public const float RUNBLEND_RATE_MAX = 1f;

	private CySpringRootBone[] _tailSpringChache;

	private bool _sweatExternalControlMode;

	private bool _mayuVisible;

	private Color _envToonBrightColor;

	private Color _envToonDarkColor;

	private float _envNosePretenseThreshold;

	private DirtController _dirtController;

	private GroundType _groundType;

	private const string AUDIO_CLOTH_CUE_NAME = "snd_sfx_race_cloth";

	private const string AUDIO_OVERRUN_CLOTH_CUE_NAME = "snd_sfx_race_cloth_overrun";

	private const string AUDIO_BREATH_CUE_NAME = "snd_voi_race_{0:D4}00_0013";

	private AudioInfo[] _charaAudioArray;

	private CharaAudio _charaAudio;

	private CharaAudioAisacController _charaAudioAisac;

	private bool _isExecuteCharaAudio;

	private bool _isOverrunClothAudio;

	private float _playFootMotionTime;

	private int _playFootMotionNum;

	public SEPriority FootSEPriority;

	private bool <IsFacialUpdate>k__BackingField;

	private EditableCharacterBuildInfo _editBuildInfo;

	private LODType _lodType;

	private LODType _prevLodType;

	private Transform _headTransform;

	private Color _turfShadowColor;

	private Color _dirtShadowColor;

	private Color _lightProbeShadowColor;

	private bool _isEyeBlinkEnable;

	public bool IsEnableEyeTraceLOD;

	private Color _backgroundLightColor;

	private bool <IsIgnoreLightProbe>k__BackingField;

	private Shader[] _normalShaders;

	private Shader[] _lodShaders;

	private Shader[] _ditherShaders;

	private TransformCanceler _transformCanceler;

	private EyeReflectionController _eyeReflectionController;

	private bool _eyeReflectionWorldSpace;

	private Transform _eyeReflectionParentTransform;

	private Vector3 _eyeReflectionPosition;

	private Quaternion _eyeReflectionRotation;

	private Gallop.Model.Component.AfterGrowController _afterGrowController;

	private RaceSoundParamData _raceSoundParamData;

	private Texture _ditherTexture;

	private bool _isFinish;

	private bool <IsEnabledPostFilmSetRim>k__BackingField;

	public bool _isTransparent;

	private Gallop.Model.Component.EyeTraceController _eyeTraceController;

	private bool _isDelayDisableEyeTraceController;

	private bool _isDynamicCameraTarget;

	private GallopSweatController _sweatController;

	private bool _isSweatCalc;

	private bool _isSweatEnable;

	private bool _isSweat;

	private bool _bodyDrawRender;

	public bool UseCySpringAutoEnable;

	private RacePlayableAnimation _raceAnimation;

	private float _raceMotionSpeed;

	private bool _isStoryRaceModel;

	private int _addLocalRotationFlag;

	private Quaternion[] _addLocalRotation;

	private NodeParameter[] _nameNodeParameter;

	private int _nameNodeParameterNum;

	private Transform[] _addLocalTransform;

	private Quaternion _positionNodeLocalRotation;

	private bool _isZeroPositionNode;

	private CharaAttachTransform <_attachType>k__BackingField;

	private Transform _attachTrans;

	private string _attachName;

	private Dictionary<int, InitializeNodeTransform> _initialNodeTransform;

	private const string SLOPE_ROTATE_NODE_NAME = "UpBody_Ctrl";

	private Transform _slopeInvRotTrans;

	private float _slopeInvRotXInterpRate;

	private bool _slopeOverrideMotion;

	private GameObject _charaColorEffect;

	private bool _hasCharaColorEffect;

	private ParticleSystem[] _charaColorEffectParticleArray;

	private ParticlePauseController _charaColorEffectPause;

	private Gallop.Model.Component.RaceShadowController _raceShadowController;

	private AnimationStateChangeCallback _animatorCallback;

	private float <CurrentSpeedRateClipped>k__BackingField;

	private float _warmupCyspringTime;

	private bool _isUpdateInvisible;

	private bool <IsSetCheekOld>k__BackingField;

	private Transform _chestTrans;

	private Transform <MFaceTrans>k__BackingField;

	private Transform <WaistTrans>k__BackingField;

	private Transform <SpineTrans>k__BackingField;

	private Transform <NeckTrans>k__BackingField;

	private Transform <EyeLTrans>k__BackingField;

	private Transform <EyeRTrans>k__BackingField;

	private Transform <ToeLTrans>k__BackingField;

	private Transform <ToeRTrans>k__BackingField;

	private Transform <NoseTrans>k__BackingField;

	private Transform <MouthTrans>k__BackingField;

	private const string AnimatorClipHeadName = "anm_{0}_typeXX{1}";

	private const int GATE_IN_MOTION_TYPE_1ST = 0;

	private const int GATE_IN_MOTION_TYPE_2ND = 1;

	private const int GATE_IN_MOTION_TYPE_PLAYER = 2;

	private const int GATE_IN_MOTION_TYPE_BOSS = 0;

	public const string GateInCategory = "gat";

	public const string RaceCategory = "rac";

	private const string OverRunPrefix = "_overRun";

	private const string OverRunFinishOrderPrefix = "_overRun{0:00}";

	public const string OverRunFinishOrderStart = "_overRun{0:00}_start";

	public const string OverRunFinishOrderLoop = "_overRun{0:00}_loop";

	private const string OverRunFinishOrderOverrideTarget = "_overRunFinishOrder";

	private DrivenKeyAnimation[] _raceFacialDrivenKeyClips;

	private DrivenKeyAnimation[] _raceEarDrivenKeyClips;

	private bool _rightFootFirst;

	protected RaceMotionId _curMotion;

	private bool _onPlayingStartMotion;

	private MotionState[] _overRunFinishOrderFacial;

	private const float BLEND_RATE_RUN_FACE_THRESHOLD_FAST = 1f;

	private const float BLEND_RATE_RUN_FACE_THRESHOLD_NORMAL = 0f;

	private RunFacial _runFacial;

	protected float _motionSpeedAdjustByHeight;

	private RaceFootSmokeController _footSmokeController;

	private bool _footSmokeVisible;

	private FootSmokeColorType _footSmokeColorType;

	private BreathSmokeController _breathSmokeController;

	private bool _isPause;

	private FacialMotionType _playFacialMotionType;

	private FacialDrivenKeyID _currentFacialAnimId;

	private const int FinishOrderCategoryHigher = 2;

	private const int FinishOrderCategoryLower = 3;

	private const int CheekIndex = 1;

	private LightProbeController _lightProbeController;

	private bool _isLightProbe;

	private const float StoryRaceFaceDurationTime = 0.15f;

	private bool <IsStoryRaceFarMotionDisable>k__BackingField;

	private CancelTransform _prevOffsetCheckTarget;

	private FacePartsCache _prevEyeLFaceParts;

	private FacePartsCache _prevEyeRFaceParts;

	private FacePartsCache _prevEyebrowLFaceParts;

	private FacePartsCache _prevEyebrowRFaceParts;

	private FacePartsCache _prevMouthFaceParts;

	private EarType _prevEarType;

	private float _prevEarWeight;

	private FacePartsBlendCache _prevEarBlend;

	private FacePartsBlendCache _prevEyeBlend;

	private FacePartsBlendCache _prevEyebrowBlend;

	private FacePartsBlendCache _prevMouthBlend;

	private List<PrefabInfo> _storyPrefabInfoList;

	public const int PREFAB_INFO_CAPACITY = 4;

	private SlopeType _slopeType;

	private const string MOTION_PREFIX_RUN = "run";

	private const string MOTION_PREFIX_START = "start";

	[SpecialName]
	public bool get_IsExecuteCharaAudio()
	{
		return _isExecuteCharaAudio;
	}

	[SpecialName]
	public void set_IsExecuteCharaAudio(bool value)
	{
		_isExecuteCharaAudio = value;
	}

	[SpecialName]
	public bool get_IsFacialUpdate()
	{
		return <IsFacialUpdate>k__BackingField;
	}

	[SpecialName]
	public void set_IsFacialUpdate(bool value)
	{
		<IsFacialUpdate>k__BackingField = value;
	}

	[SpecialName]
	public LODType get_LodType()
	{
		return _lodType;
	}

	[SpecialName]
	public void set_LodType(LODType value)
	{
		_lodType = value;
	}

	[SpecialName]
	public LODType get_PrevLodType()
	{
		return _prevLodType;
	}

	[SpecialName]
	public Transform get_HeadTransform()
	{
		return _headTransform;
	}

	[SpecialName]
	public Color get_LightProbeShadowColor()
	{
		//IL_0002: Expected VT, but got Obj
		return (Color)this;
	}

	[SpecialName]
	public void set_LightProbeShadowColor(Color value)
	{
		_lightProbeShadowColor = value;
	}

	[SpecialName]
	public Color get_BackgroundLightColor()
	{
		//IL_0002: Expected VT, but got Obj
		return (Color)this;
	}

	[SpecialName]
	public void set_BackgroundLightColor(Color value)
	{
		_backgroundLightColor = value;
	}

	[SpecialName]
	public bool get_IsIgnoreLightProbe()
	{
		return <IsIgnoreLightProbe>k__BackingField;
	}

	[SpecialName]
	public void set_IsIgnoreLightProbe(bool value)
	{
		<IsIgnoreLightProbe>k__BackingField = value;
	}

	[SpecialName]
	public Gallop.Model.Component.AfterGrowController get_AfterGrowController()
	{
		return _afterGrowController;
	}

	[SpecialName]
	public RaceSoundParamData get_SoundParamData()
	{
		return _raceSoundParamData;
	}

	[SpecialName]
	public void set_SoundParamData(RaceSoundParamData value)
	{
		_raceSoundParamData = value;
	}

	[SpecialName]
	public Color get_TurfShadowColor()
	{
		//IL_0002: Expected VT, but got Obj
		return (Color)this;
	}

	[SpecialName]
	public void set_TurfShadowColor(Color value)
	{
		_turfShadowColor = value;
	}

	[SpecialName]
	public Color get_DirtShadowColor()
	{
		//IL_0002: Expected VT, but got Obj
		return (Color)this;
	}

	[SpecialName]
	public void set_DirtShadowColor(Color value)
	{
		_dirtShadowColor = value;
	}

	[SpecialName]
	public Texture get_DitherTexture()
	{
		return _ditherTexture;
	}

	[SpecialName]
	public void set_DitherTexture(Texture value)
	{
		_ditherTexture = value;
	}

	[SpecialName]
	public void set_IsFinish(bool value)
	{
		_isFinish = value;
	}

	[SpecialName]
	public bool get_IsFinish()
	{
		return _isFinish;
	}

	[SpecialName]
	public bool get_IsEnabledPostFilmSetRim()
	{
		return <IsEnabledPostFilmSetRim>k__BackingField;
	}

	[SpecialName]
	private void set_IsEnabledPostFilmSetRim(bool value)
	{
		<IsEnabledPostFilmSetRim>k__BackingField = value;
	}

	public unsafe static void SetMaterialPropertyBlockParameterFromCharacterParam(MaterialPropertyBlock materialBlock, CharacterParam characterParam)
	{
		//IL_05f8: Expected I, but got Obj
		//IL_0106: Expected Obj, but got I
		//IL_0118: Expected I4, but got F4
		//IL_0605: Expected VT, but got Obj
		//IL_006c: Expected I4, but got F4
		//IL_0079: Expected I4, but got F4
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Expected Obj, but got Unknown
		//IL_00cd: Expected I4, but got F4
		//IL_00d5: Expected I4, but got F4
		//IL_0173: Expected F4, but got I4
		//IL_0203: Expected F4, but got I4
		//IL_0234: Expected F4, but got I4
		//IL_0265: Expected F4, but got I4
		//IL_0273: Expected I, but got Obj
		//IL_035c: Expected Obj, but got I
		//IL_036e: Expected I4, but got F4
		//IL_0638: Expected VT, but got Obj
		//IL_02b9: Expected I4, but got F4
		//IL_02c6: Expected I4, but got F4
		//IL_02cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d4: Expected Obj, but got Unknown
		//IL_0322: Expected I4, but got F4
		//IL_03c8: Expected F4, but got I4
		//IL_0489: Expected F4, but got I4
		//IL_04ba: Expected F4, but got I4
		//IL_04cd: Expected I, but got Obj
		//IL_053d: Expected Obj, but got I
		//IL_054b: Expected I4, but got F4
		//IL_0559: Expected Obj, but got I
		//IL_066b: Expected VT, but got Obj
		//IL_0673: Expected VT, but got Obj
		//IL_04df: Expected I4, but got F4
		//IL_04e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ed: Expected Obj, but got Unknown
		//IL_04f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_04fb: Expected Obj, but got Unknown
		//IL_05e4: Expected F4, but got I4
		nint num = (nint)typeof(global::ModelController);
		float value;
		float value2;
		object obj;
		int num2 = default;
		int num3 = default;
		int num4;
		int num5;
		int num7 = default;
		if (characterParam.IsEnableRim)
		{
			float globalRimShadowRate = characterParam.GlobalRimShadowRate;
			value = characterParam.RimStep;
			value2 = characterParam.RimFeather;
			float rimSpecRate = characterParam.RimSpecRate;
			int value3 = (int)characterParam.RimHorizonOffset;
			int value4 = (int)characterParam.RimVerticalOffset;
			obj = characterParam + 24;
			num2.m_value = value3;
			num3.m_value = value4;
			num3.m_value = num3.m_value;
			num2.m_value = num2.m_value;
			num4 = (int)rimSpecRate;
			num5 = (int)globalRimShadowRate;
		}
		else
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v67 @ X0_v3 (Il2CppClass<ModelController>)+B8]");
			nint num6 = 0;
			((float*)(&num7))->m_value = 0f;
			obj = num6 + 80;
			num3.m_value = (int)((float*)(&num7))->m_value;
			num2.m_value = 0;
			num4 = 0;
			value2 = 0.1f;
			value = 0.4f;
			num5 = 0;
		}
		Color value5 = (Color)obj;
		int propertyId = ShaderManager.GetPropertyId(PropertyId._RimShadowRate);
		materialBlock.SetFloat(propertyId, num5);
		int propertyId2 = ShaderManager.GetPropertyId(PropertyId._RimColor);
		materialBlock.SetColor(propertyId2, value5);
		int propertyId3 = ShaderManager.GetPropertyId(PropertyId._RimStep);
		materialBlock.SetFloat(propertyId3, value);
		int propertyId4 = ShaderManager.GetPropertyId(PropertyId._RimFeather);
		materialBlock.SetFloat(propertyId4, value2);
		int propertyId5 = ShaderManager.GetPropertyId(PropertyId._RimSpecRate);
		materialBlock.SetFloat(propertyId5, num4);
		int propertyId6 = ShaderManager.GetPropertyId(PropertyId._RimHorizonOffset);
		int value6 = num2.m_value;
		materialBlock.SetFloat(propertyId6, value6);
		int propertyId7 = ShaderManager.GetPropertyId(PropertyId._RimVerticalOffset);
		int value7 = num3.m_value;
		materialBlock.SetFloat(propertyId7, value7);
		nint num8 = (nint)typeof(global::ModelController);
		float value8;
		float value9;
		object obj2;
		int num9 = default;
		int num10 = default;
		double num11;
		int num12;
		if (characterParam.IsEnableRim2)
		{
			float globalRimShadowRate2 = characterParam.GlobalRimShadowRate2;
			value8 = characterParam.RimStep2;
			value9 = characterParam.RimFeather2;
			float rimSpecRate2 = characterParam.RimSpecRate2;
			int value10 = (int)characterParam.RimHorizonOffset2;
			int value11 = (int)characterParam.RimVerticalOffset2;
			obj2 = characterParam + 68;
			num2.m_value = value10;
			num3.m_value = value11;
			num9.m_value = num3.m_value;
			num10.m_value = num2.m_value;
			num11 = rimSpecRate2;
			num12 = (int)globalRimShadowRate2;
		}
		else
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v276 @ X0_v30 (Il2CppClass<ModelController>)+B8]");
			nint num13 = 0;
			((float*)(&num7))->m_value = 0f;
			num10 = 0;
			obj2 = num13 + 96;
			num9.m_value = (int)((float*)(&num7))->m_value;
			num10.m_value = 0;
			num11 = 0.5;
			value9 = 0.01f;
			value8 = 0.1f;
			num12 = 0;
		}
		Color value12 = (Color)obj2;
		int propertyId8 = ShaderManager.GetPropertyId(PropertyId._RimShadowRate2);
		materialBlock.SetFloat(propertyId8, num12);
		int propertyId9 = ShaderManager.GetPropertyId(PropertyId._RimColor2);
		materialBlock.SetColor(propertyId9, value12);
		int propertyId10 = ShaderManager.GetPropertyId(PropertyId._RimStep2);
		materialBlock.SetFloat(propertyId10, value8);
		int propertyId11 = ShaderManager.GetPropertyId(PropertyId._RimFeather2);
		materialBlock.SetFloat(propertyId11, value9);
		int propertyId12 = ShaderManager.GetPropertyId(PropertyId._RimSpecRate2);
		materialBlock.SetFloat(propertyId12, (float)num11);
		int propertyId13 = ShaderManager.GetPropertyId(PropertyId._RimHorizonOffset2);
		int value13 = num10.m_value;
		materialBlock.SetFloat(propertyId13, value13);
		int propertyId14 = ShaderManager.GetPropertyId(PropertyId._RimVerticalOffset2);
		int value14 = num9.m_value;
		materialBlock.SetFloat(propertyId14, value14);
		nint num14 = (nint)typeof(global::ModelController);
		object obj3;
		object obj4;
		if (characterParam.IsEnableToon)
		{
			int value15 = (int)characterParam.NosePretenseThreshold;
			obj3 = characterParam + 108;
			obj4 = characterParam + 124;
			num3.m_value = value15;
			num3.m_value = num3.m_value;
		}
		else
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v384 @ X0_v55 (Il2CppClass<ModelController>)+B8]");
			nint num15 = 0;
			obj3 = num15 + 112;
			num3.m_value = 0;
			obj4 = num15 + 128;
			num3.m_value = num3.m_value;
		}
		Vector4 value16 = (Vector4)obj3;
		Vector4 value17 = (Vector4)obj4;
		int propertyId15 = ShaderManager.GetPropertyId(PropertyId._ToonBrightColor);
		materialBlock.SetVector(propertyId15, value16);
		int propertyId16 = ShaderManager.GetPropertyId(PropertyId._ToonDarkColor);
		materialBlock.SetVector(propertyId16, value17);
		int propertyId17 = ShaderManager.GetPropertyId(PropertyId._NosePretenseThreshold);
		int value18 = num3.m_value;
		materialBlock.SetFloat(propertyId17, value18);
	}

	public void UpdateMaterialPropertyBlockFromCharacterParam(CharacterParam characterParam)
	{
		//IL_01d7: Expected Obj, but got I
		//IL_01dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e2: Expected Obj, but got Unknown
		//IL_01f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f6: Expected Obj, but got Unknown
		//IL_01fe: Expected Obj, but got VT
		//IL_0221: Expected Obj, but got I
		//IL_0052: Expected Obj, but got VT
		//IL_0067: Expected Obj, but got F4
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Expected Obj, but got Unknown
		//IL_00b0: Expected Obj, but got VT
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		//IL_0159: Expected Obj, but got Unknown
		//IL_0161: Expected Obj, but got VT
		//IL_0167: Unknown result type (might be due to invalid IL or missing references)
		//IL_016c: Expected Obj, but got Unknown
		//IL_0174: Expected Obj, but got VT
		//IL_017f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0184: Expected Obj, but got Unknown
		//IL_018c: Expected Obj, but got VT
		//IL_0192: Unknown result type (might be due to invalid IL or missing references)
		//IL_0197: Expected Obj, but got Unknown
		//IL_019f: Expected Obj, but got VT
		//IL_01af: Expected Obj, but got I
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [218D880]");
		object obj = 0;
		object obj2 = this + 1368;
		Color dEFAULT_RIM_COLOR = global::ModelController.DEFAULT_RIM_COLOR;
		object obj3 = this + 1384;
		obj2 = dEFAULT_RIM_COLOR;
		obj3 = obj;
		_ = 0;
		if (characterParam.IsEnableRim)
		{
			float globalRimShadowRate = characterParam.GlobalRimShadowRate;
			Color rimColor = characterParam.RimColor;
			obj2 = rimColor;
			float rimStep = characterParam.RimStep;
			obj3 = rimStep;
			float rimVerticalOffset = characterParam.RimVerticalOffset;
		}
		_ = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [218E1C0]");
		object obj4 = 0;
		Color dEFAULT_RIM_COLOR2 = global::ModelController.DEFAULT_RIM_COLOR2;
		_ = 0;
		if (characterParam.IsEnableRim2)
		{
			float globalRimShadowRate2 = characterParam.GlobalRimShadowRate2;
			object obj5 = this + 1408;
			Color rimColor2 = characterParam.RimColor2;
			obj5 = rimColor2;
			float rimStep2 = characterParam.RimStep2;
			float rimVerticalOffset2 = characterParam.RimVerticalOffset2;
		}
		Color dEFAULT_TOON_BRIGHT_COLOR = global::ModelController.DEFAULT_TOON_BRIGHT_COLOR;
		Color dEFAULT_TOON_DARK_COLOR = global::ModelController.DEFAULT_TOON_DARK_COLOR;
		float envNosePretenseThreshold;
		Color color;
		Color color2;
		if (characterParam.IsEnableToon)
		{
			Color toonBrightColor = characterParam.ToonBrightColor;
			Color toonDarkColor = characterParam.ToonDarkColor;
			envNosePretenseThreshold = characterParam.NosePretenseThreshold;
			color = toonBrightColor;
			color2 = toonDarkColor;
		}
		else
		{
			color = dEFAULT_TOON_BRIGHT_COLOR;
			color2 = dEFAULT_TOON_DARK_COLOR;
			envNosePretenseThreshold = 0.775f;
		}
		object obj6 = this + 1444;
		obj6 = color;
		object obj7 = this + 1460;
		obj7 = color2;
		object obj8 = this + 1676;
		obj8 = color;
		object obj9 = this + 1692;
		obj9 = color2;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ X0 (Gallop.RaceModelController)+D8]");
		MaterialPropertyBlock materialBlock = (MaterialPropertyBlock)0;
		_envNosePretenseThreshold = envNosePretenseThreshold;
		SetMaterialPropertyBlockParameterFromCharacterParam(materialBlock, characterParam);
	}

	private void UpdateEyeReflectionCamera(CharacterParameter characterParameter)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected Obj, but got Unknown
		//IL_003f: Expected Obj, but got I
		//IL_0047: Expected VT, but got Obj
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Expected Obj, but got Unknown
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Expected Obj, but got Unknown
		EyeReflectionController eyeReflectionController = _eyeReflectionController;
		if (eyeReflectionController == null)
		{
			return;
		}
		bool isEyeReflectionWorldSpace = characterParameter.IsEyeReflectionWorldSpace;
		object obj = characterParameter + 772;
		_eyeReflectionWorldSpace = isEyeReflectionWorldSpace;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v105 @ X9_v3+8]");
		object obj2 = 0;
		Vector3 eyeReflectionPosition = (Vector3)obj;
		_eyeReflectionPosition = eyeReflectionPosition;
		object obj3 = characterParameter + 788;
		object obj4 = obj3;
		object obj5 = this + 1940;
		obj5 = obj4;
		float eyeReflectionPower = characterParameter.EyeReflectionPower;
		bool flag = Math.IsFloatEqual(eyeReflectionPower, 0f);
		EyeReflectionController eyeReflectionController2 = _eyeReflectionController;
		if (flag)
		{
			eyeReflectionController2.set_ReflectionPower(0f);
			ModelComponentBase eyeReflectionController3 = _eyeReflectionController;
			eyeReflectionController3.set_IsEnable(value: false);
			characterParameter.IsHighReso = false;
		}
		else
		{
			eyeReflectionController2.set_IsEnable(value: true);
			EyeReflectionController eyeReflectionController4 = _eyeReflectionController;
			Texture eyeReflectionMask = characterParameter.EyeReflectionMask;
			eyeReflectionController4.set_ReflectionMask(eyeReflectionMask);
			EyeReflectionController eyeReflectionController5 = _eyeReflectionController;
			float eyeReflectionPower2 = characterParameter.EyeReflectionPower;
			eyeReflectionController5.set_ReflectionPower(eyeReflectionPower2);
		}
		EyeReflectionController eyeReflectionController6 = _eyeReflectionController;
		Camera camera = eyeReflectionController6._camera;
		float eyeReflectionFov = characterParameter.EyeReflectionFov;
		camera.set_fieldOfView(eyeReflectionFov);
		EyeReflectionController eyeReflectionController7 = _eyeReflectionController;
		Camera camera2 = eyeReflectionController7._camera;
		float eyeReflectionNearClip = characterParameter.EyeReflectionNearClip;
		camera2.set_nearClipPlane(eyeReflectionNearClip);
		EyeReflectionController eyeReflectionController8 = _eyeReflectionController;
		Camera camera3 = eyeReflectionController8._camera;
		float eyeReflectionFarClip = characterParameter.EyeReflectionFarClip;
		camera3.set_farClipPlane(eyeReflectionFarClip);
		EyeReflectionController eyeReflectionController9 = _eyeReflectionController;
		Camera camera4 = eyeReflectionController9._camera;
		int eyeReflectionCullingMask = characterParameter.EyeReflectionCullingMask;
		camera4.set_cullingMask(eyeReflectionCullingMask);
		EyeReflectionController eyeReflectionController10 = _eyeReflectionController;
		bool isHighReso = characterParameter.IsHighReso;
		bool isHighReso2 = eyeReflectionController10._isHighReso;
		if (isHighReso != isHighReso2)
		{
			if (isHighReso)
			{
				if (MonoSingleton<RaceCameraManager>.HasInstance())
				{
					EyeReflectionController eyeReflectionController11 = _eyeReflectionController;
					RaceCameraManager instance = MonoSingleton<RaceCameraManager>.get_Instance();
					RenderTexture raceCaptureTexture = instance._raceCaptureTexture;
					eyeReflectionController11.ChangeTexture(raceCaptureTexture);
				}
			}
			else
			{
				eyeReflectionController10.ReturnTexture();
			}
		}
		EyeReflectionController eyeReflectionController12 = _eyeReflectionController;
		bool isShakeReduction = characterParameter.IsShakeReduction;
		bool isShakeReduction2 = eyeReflectionController12._isShakeReduction;
		if (isShakeReduction == isShakeReduction2)
		{
			ReductionMode reductionMode = characterParameter.ReductionMode;
			ReductionMode reductionMode2 = eyeReflectionController12._reductionMode;
			if (reductionMode == reductionMode2)
			{
				return;
			}
		}
		if (isShakeReduction)
		{
			ReductionMode reductionMode3 = characterParameter.ReductionMode;
			Transform eyeTarget = characterParameter.EyeTarget;
			eyeReflectionController12.SetReductionMode(reductionMode3, eyeTarget);
		}
		else
		{
			eyeReflectionController12.ResetReduction();
		}
	}

	public void UpdateEyeReflectionHighResoTexture(RenderTexture texture)
	{
		EyeReflectionController eyeReflectionController = _eyeReflectionController;
		if (eyeReflectionController != null && eyeReflectionController._isHighReso)
		{
			eyeReflectionController.ChangeTexture(texture);
		}
	}

	private void UpdateMaterialPropertyBlockFromCharacterParameter(CharacterParameter characterParameter)
	{
		//IL_02ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b0: Expected Obj, but got Unknown
		//IL_02be: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c3: Expected Obj, but got Unknown
		//IL_02c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ce: Expected Obj, but got Unknown
		//IL_02e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e9: Expected Obj, but got Unknown
		//IL_02ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f4: Expected Obj, but got Unknown
		//IL_023c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0241: Expected Obj, but got Unknown
		//IL_024f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0254: Expected Obj, but got Unknown
		//IL_0265: Unknown result type (might be due to invalid IL or missing references)
		//IL_026a: Expected Obj, but got Unknown
		//IL_0278: Unknown result type (might be due to invalid IL or missing references)
		//IL_027d: Expected Obj, but got Unknown
		//IL_029b: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a0: Expected Obj, but got Unknown
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Expected Obj, but got Unknown
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Expected Obj, but got Unknown
		//IL_005e: Expected Obj, but got VT
		//IL_03d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d8: Expected Obj, but got Unknown
		//IL_017e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0183: Expected Obj, but got Unknown
		//IL_019d: Expected Obj, but got VT
		//IL_01b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b5: Expected Obj, but got Unknown
		//IL_01bd: Expected Obj, but got F4
		//IL_01ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ef: Expected Obj, but got Unknown
		//IL_0205: Unknown result type (might be due to invalid IL or missing references)
		//IL_020a: Expected Obj, but got Unknown
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Expected Obj, but got Unknown
		//IL_00ba: Expected Obj, but got VT
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Expected Obj, but got Unknown
		if (_isLightProbe)
		{
			object obj2;
			if (characterParameter.isProbeColor)
			{
				Color probeColor = characterParameter.probeColor;
				object obj = this + 1164;
				obj2 = characterParameter + 232;
				obj = probeColor;
			}
			else
			{
				RaceManager instance = MonoSingleton<RaceManager>.get_Instance();
				IRaceView raceView = instance.<RaceView>k__BackingField;
				CourseEnvParam courseEnvParam = raceView.get_CourseEnvParam();
				DirectionalLightParam directionalLightParam = courseEnvParam.DirectionalLightParam;
				Color lightProbeColor = directionalLightParam.LightProbeColor;
				object obj3 = this + 1164;
				obj3 = lightProbeColor;
				DirectionalLightParam directionalLightParam2 = courseEnvParam.DirectionalLightParam;
				obj2 = directionalLightParam2 + 32;
			}
			object obj4 = obj2;
			object obj5 = this + 1832;
			obj5 = obj4;
			UpdateMaterialFromLightProbe();
		}
		if (characterParameter.isEnabledRim && !(<IsEnabledPostFilmSetRim>k__BackingField = characterParameter.isEnabledPostFilmSetRim))
		{
			if (characterParameter.isEnabledRim1)
			{
				float globalRimShadowRate = characterParameter.globalRimShadowRate;
				object obj6 = this + 1368;
				Color rimColor = characterParameter.rimColor;
				obj6 = rimColor;
				float rimStep = characterParameter.rimStep;
				object obj7 = this + 1384;
				obj7 = rimStep;
				float rimVerticalOffset = characterParameter.rimVerticalOffset;
			}
			if (characterParameter.isEnabledRim2)
			{
				float globalRimShadowRate2 = characterParameter.globalRimShadowRate2;
				object obj8 = characterParameter + 508;
				object obj9 = obj8;
				object obj10 = characterParameter + 524;
				object obj11 = obj10;
				float rimVerticalOffset2 = characterParameter.rimVerticalOffset2;
			}
		}
		((ModelController)(object)this).UpdateMaterialPropertyBlockRim();
		object obj18;
		if (characterParameter.isEnabledToon)
		{
			object obj12 = characterParameter + 548;
			object obj13 = obj12;
			object obj14 = this + 1444;
			obj14 = obj13;
			object obj15 = characterParameter + 564;
			object obj16 = obj15;
			object obj17 = this + 1460;
			obj17 = obj16;
			double num = characterParameter.vertexColorToonPower;
			obj18 = characterParameter + 588;
		}
		else
		{
			object obj19 = this + 1676;
			object obj20 = obj19;
			object obj21 = this + 1444;
			object obj22 = this + 1692;
			obj21 = obj20;
			object obj23 = obj22;
			object obj24 = this + 1460;
			obj18 = this + 1708;
			obj24 = obj23;
			double num = 1.0;
		}
		object obj25 = obj18;
		((ModelController)(object)this).UpdateMaterialPropertyBlockToonColor();
		if (characterParameter.IsEnabledOutline)
		{
			float outlineWidthPower = characterParameter.OutlineWidthPower;
			Color outlineColor = characterParameter.OutlineColor;
			OutlineColorBlend outlineColorBlend = (OutlineColorBlend)characterParameter.OutlineColorBlend;
			((ModelController)(object)this).SetOutlineParameter(outlineWidthPower, outlineColor, outlineColorBlend);
		}
		((ModelController)(object)this).UpdateMaterialPropertyBlockOutline();
		Color emissiveColor = characterParameter.EmissiveColor;
		((ModelController)(object)this).SetEmissiveColor(emissiveColor);
		float emissiveTimeScale = characterParameter.EmissiveTimeScale;
		float emissiveEnergyScale = characterParameter.EmissiveEnergyScale;
		((ModelController)(object)this).SetEmissiveScrollScale(emissiveTimeScale, emissiveEnergyScale);
		((ModelController)(object)this).ReflectMaterialPropertyToRenderer();
	}

	public void UpdateSweat(float distance)
	{
		if (_isSweat && _isSweatCalc && !_isStoryRaceModel)
		{
			GallopSweatController sweatController = _sweatController;
			sweatController.UpdateFromMoveDistance(distance);
		}
	}

	public void PlaySweatParticle()
	{
	}

	[SpecialName]
	public bool get_IsBodyWillRender()
	{
		return _bodyDrawRender;
	}

	public void SetBodyDrawRender(bool isDraw)
	{
		_bodyDrawRender = isDraw;
	}

	public virtual void SetAnimationSpeed(float speed)
	{
		_raceMotionSpeed = speed;
	}

	public void EvaluateAnimation()
	{
		RacePlayableAnimation raceAnimation = _raceAnimation;
		raceAnimation.EvaluateAnimation(0f);
	}

	[SpecialName]
	private CharaAttachTransform get__attachType()
	{
		return <_attachType>k__BackingField;
	}

	[SpecialName]
	private void set__attachType(CharaAttachTransform value)
	{
		<_attachType>k__BackingField = value;
	}

	[SpecialName]
	public float get_CurrentSpeedRateClipped()
	{
		return <CurrentSpeedRateClipped>k__BackingField;
	}

	[SpecialName]
	private void set_CurrentSpeedRateClipped(float value)
	{
		<CurrentSpeedRateClipped>k__BackingField = value;
	}

	[SpecialName]
	public bool get_IsUpdateInvisible()
	{
		return _isUpdateInvisible;
	}

	[SpecialName]
	public void set_IsUpdateInvisible(bool value)
	{
		_isUpdateInvisible = value;
	}

	[SpecialName]
	public bool get_IsSetCheekOld()
	{
		return <IsSetCheekOld>k__BackingField;
	}

	[SpecialName]
	public void set_IsSetCheekOld(bool value)
	{
		<IsSetCheekOld>k__BackingField = value;
	}

	public void SetAnimatorCullingMode(AnimatorCullingMode mode)
	{
		PlayableAnimator raceAnimation = _raceAnimation;
		raceAnimation.set_CullingMode(mode);
	}

	public int GetPopularity()
	{
		//IL_0010: Expected Obj, but got I
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ X0 (Gallop.RaceModelController)+90]");
		object obj = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2 @ X8_v1+BC]");
		return 0;
	}

	public bool IsBossNpc()
	{
		//IL_0010: Expected Obj, but got I
		//IL_0025: Expected Obj, but got I
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Expected Obj, but got Unknown
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ X0 (Gallop.RaceModelController)+90]");
		object obj = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2 @ X8_v1+C0]");
		object obj2 = 0;
		object obj3 = obj2 - 3;
		return obj3 == null;
	}

	public Transform GetChestTrans()
	{
		return _chestTrans;
	}

	public Transform GetBoneTransform(string boneName)
	{
		return ((ModelControllerBehaviour)(object)this).FindTransform(boneName);
	}

	[SpecialName]
	public Transform get_MFaceTrans()
	{
		return <MFaceTrans>k__BackingField;
	}

	[SpecialName]
	private void set_MFaceTrans(Transform value)
	{
		<MFaceTrans>k__BackingField = value;
	}

	[SpecialName]
	public Transform get_WaistTrans()
	{
		return <WaistTrans>k__BackingField;
	}

	[SpecialName]
	private void set_WaistTrans(Transform value)
	{
		<WaistTrans>k__BackingField = value;
	}

	[SpecialName]
	public Transform get_SpineTrans()
	{
		return <SpineTrans>k__BackingField;
	}

	[SpecialName]
	private void set_SpineTrans(Transform value)
	{
		<SpineTrans>k__BackingField = value;
	}

	[SpecialName]
	public Transform get_NeckTrans()
	{
		return <NeckTrans>k__BackingField;
	}

	[SpecialName]
	private void set_NeckTrans(Transform value)
	{
		<NeckTrans>k__BackingField = value;
	}

	[SpecialName]
	public Transform get_EyeLTrans()
	{
		return <EyeLTrans>k__BackingField;
	}

	[SpecialName]
	private void set_EyeLTrans(Transform value)
	{
		<EyeLTrans>k__BackingField = value;
	}

	[SpecialName]
	public Transform get_EyeRTrans()
	{
		return <EyeRTrans>k__BackingField;
	}

	[SpecialName]
	private void set_EyeRTrans(Transform value)
	{
		<EyeRTrans>k__BackingField = value;
	}

	[SpecialName]
	public Transform get_ToeLTrans()
	{
		return <ToeLTrans>k__BackingField;
	}

	[SpecialName]
	private void set_ToeLTrans(Transform value)
	{
		<ToeLTrans>k__BackingField = value;
	}

	[SpecialName]
	public Transform get_ToeRTrans()
	{
		return <ToeRTrans>k__BackingField;
	}

	[SpecialName]
	private void set_ToeRTrans(Transform value)
	{
		<ToeRTrans>k__BackingField = value;
	}

	[SpecialName]
	public Transform get_NoseTrans()
	{
		return <NoseTrans>k__BackingField;
	}

	[SpecialName]
	private void set_NoseTrans(Transform value)
	{
		<NoseTrans>k__BackingField = value;
	}

	[SpecialName]
	public Transform get_MouthTrans()
	{
		return <MouthTrans>k__BackingField;
	}

	[SpecialName]
	private void set_MouthTrans(Transform value)
	{
		<MouthTrans>k__BackingField = value;
	}

	protected virtual void SetShaderParameter()
	{
		//IL_0116: Expected Obj, but got I
		//IL_00d0: Expected Obj, but got I
		//IL_008c: Expected Obj, but got I
		((ModelController)(object)this).SetShaderParameter();
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ X0 (Gallop.RaceModelController)+614]");
		object obj = 0;
		if ((nint)obj != 1 && (nint)obj != 5)
		{
			if ((nint)obj == 3)
			{
				object ditherTexture = _ditherTexture;
				if (ditherTexture != null)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ X0 (Gallop.RaceModelController)+D8]");
					MaterialPropertyBlock materialPropertyBlock = (MaterialPropertyBlock)0;
					int propertyId = ShaderManager.GetPropertyId(PropertyId._DitherTex);
					Texture ditherTexture2 = _ditherTexture;
					materialPropertyBlock.SetTexture(propertyId, ditherTexture2);
				}
			}
		}
		else
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ X0 (Gallop.RaceModelController)+D8]");
			MaterialPropertyBlock materialPropertyBlock2 = (MaterialPropertyBlock)0;
			int propertyId2 = ShaderManager.GetPropertyId(PropertyId._OutlineWidth);
			materialPropertyBlock2.SetFloat(propertyId2, 0.5f);
		}
	}

	protected virtual int GetUseOriginalLightDirHair()
	{
		//IL_0010: Expected Obj, but got I
		//IL_003d: Expected Obj, but got I
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ X0 (Gallop.RaceModelController)+510]");
		object obj = 0;
		if ((nint)obj <= 0)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ X0 (Gallop.RaceModelController)+52C]");
			object obj2 = 0;
			if ((nint)obj2 < 1)
			{
				return 0;
			}
		}
		return 1;
	}

	protected virtual void UpdateHairLightDirection()
	{
	}

	public void SetRaceFacialDrivenKey()
	{
		//IL_0010: Expected Obj, but got I
		//IL_003d: Expected Obj, but got I
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ X0 (Gallop.RaceModelController)+388]");
		object obj = 0;
		if (obj != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ X0 (Gallop.RaceModelController)+390]");
			DrivenKeyComponent drivenKeyComponent = (DrivenKeyComponent)0;
			drivenKeyComponent.ResetEyePosition();
		}
	}

	public void SetDirtRate(float[] dirtRate)
	{
		DirtController dirtController = _dirtController;
		if (dirtController != null)
		{
			float num = dirtRate[1];
			float num2 = dirtRate[2];
			float num3 = dirtRate[0];
			float foot = num2 * 0.01f;
			float lower = num * 0.01f;
			float upper = num3 * 0.01f;
			dirtController.SetDirtRate(foot, lower, upper);
		}
	}

	public void ResetDirtRate()
	{
		_dirtController?.Reset();
	}

	private unsafe void SetupShader(out Shader[] resultArray, LODType lodType)
	{
		//IL_0080: Expected Obj, but got I4
		//IL_00af: Expected Obj, but got I4
		//IL_0024: Expected Obj, but got I
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Expected I4, but got Unknown
		while (true)
		{
			Shader[] array = new Shader[14];
			bool flag = lodType < LODType.Low;
			bool flag2 = !flag;
			object obj = lodType - 3;
			bool flag3 = obj == null;
			ref Shader[] reference = ref *(Shader[]*)array;
			bool flag4 = !flag3;
			object obj2 = flag2 & flag4;
			if (obj2 == null)
			{
				int num = 37445632 + 2096;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v63 @ X9_v2 (System.Int32)+lodType @ X2 (Gallop.LODType)*2]");
				object obj3 = 0;
				object obj4 = obj3 << 2;
				int num2 = 140023420 + obj4;
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v67 @ X10_v2 (System.Int32) (should have been resolved before IL gen)");
				continue;
			}
			break;
		}
	}

	public unsafe virtual void Init()
	{
		//IL_02a3: Expected Obj, but got I
		//IL_02ad: Expected Obj, but got I4
		//IL_031f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0324: Expected Ref, but got Unknown
		//IL_0339: Unknown result type (might be due to invalid IL or missing references)
		//IL_033e: Expected Ref, but got Unknown
		//IL_0353: Unknown result type (might be due to invalid IL or missing references)
		//IL_0358: Expected Ref, but got Unknown
		((ModelController)(object)this).set_ClothCategory((Category)1);
		((ModelController)(object)this).Init();
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ X0 (Gallop.RaceModelController)+90]");
		int num = 0;
		if (num != 0)
		{
			int value = num.m_value;
			if (value != (nint)typeof(EditableCharacterBuildInfo))
			{
				num = 0;
			}
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ X0 (Gallop.RaceModelController)+B0]");
		GameObject gameObject = (GameObject)0;
		_editBuildInfo = (EditableCharacterBuildInfo)num;
		Transform transform = gameObject.get_transform();
		_headTransform = transform;
		Transform transform2 = ((ModelControllerBehaviour)(object)this).FindTransform("M_Face");
		<MFaceTrans>k__BackingField = transform2;
		Transform transform3 = ((ModelControllerBehaviour)(object)this).FindTransform("Spine");
		<SpineTrans>k__BackingField = transform3;
		Transform transform4 = ((ModelControllerBehaviour)(object)this).FindTransform("Neck");
		<NeckTrans>k__BackingField = transform4;
		Transform transform5 = ((ModelControllerBehaviour)(object)this).FindTransform("Eye_L");
		<EyeLTrans>k__BackingField = transform5;
		Transform transform6 = ((ModelControllerBehaviour)(object)this).FindTransform("Eye_R");
		<EyeRTrans>k__BackingField = transform6;
		Transform transform7 = ((ModelControllerBehaviour)(object)this).FindTransform("Toe_L");
		<ToeLTrans>k__BackingField = transform7;
		Transform transform8 = ((ModelControllerBehaviour)(object)this).FindTransform("Toe_R");
		<ToeRTrans>k__BackingField = transform8;
		Transform transform9 = ((ModelControllerBehaviour)(object)this).FindTransform("Nose");
		<NoseTrans>k__BackingField = transform9;
		Transform transform10 = ((ModelControllerBehaviour)(object)this).FindTransform("Mouth_Root");
		<MouthTrans>k__BackingField = transform10;
		GameObject fromBodyAssetHolder = ((ModelController)(object)this).GetFromBodyAssetHolder<GameObject>("waist");
		if (fromBodyAssetHolder != null)
		{
			Transform transform11 = fromBodyAssetHolder.get_transform();
			<WaistTrans>k__BackingField = transform11;
		}
		int num2 = UnityEngine.Random.Range(0, 10);
		if (num2 <= 4)
		{
			_rightFootFirst = false;
		}
		Transform chestTrans = ((ModelControllerBehaviour)(object)this).FindTransform("Chest");
		_chestTrans = chestTrans;
		Transform slopeInvRotTrans = ((ModelControllerBehaviour)(object)this).FindTransform("UpBody_Ctrl");
		_slopeInvRotTrans = slopeInvRotTrans;
		if (RaceQualitySettings.get_IsUseDirtController())
		{
			DirtController dirtController = ((ModelController)(object)this).AddDirtComponent(false);
			_dirtController = dirtController;
		}
		SetupShader(out *(Shader[]*)(this + 1872), LODType.High);
		SetupShader(out *(Shader[]*)(this + 1880), LODType.Low);
		SetupShader(out *(Shader[]*)(this + 1888), LODType.DitherHigh);
		Shader[] normalShaders = _normalShaders;
		<IsIgnoreLightProbe>k__BackingField = false;
		((ModelController)(object)this).SetShader(ShaderType.Toon, normalShaders);
		InitOverRunFinishOrderFacial();
		_isPause = false;
		_mayuVisible = true;
	}

	public virtual void OnInitEnd()
	{
		//IL_00db: Expected Obj, but got I
		//IL_0108: Expected Obj, but got I
		//IL_002e: Expected Obj, but got I
		//IL_00b6: Expected Obj, but got I4
		//IL_005b: Expected Obj, but got I
		((ModelController)(object)this).OnInitEnd();
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ X0 (Gallop.RaceModelController)+98]");
		object obj = 0;
		if (obj != null)
		{
			_ = 0;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ X0 (Gallop.RaceModelController)+2F0]");
		((Gallop.Model.Component.EyeHighlightController)(object)0)?.RemoveHighlightLocator();
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ X0 (Gallop.RaceModelController)+3E8]");
		object obj2 = 0;
		if (obj2 != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ X0 (Gallop.RaceModelController)+3F0]");
			object obj3 = 0;
			_ = 0;
			((ModelControllerBehaviour)(object)this).GetModelComponent<TearControllerLocator>()?.set_IsEnable(value: false);
		}
		CySpringRootBone[] tailSpringChache = ((ModelController)(object)this).FindRootCySpringBones("Sp_Hi_Tail0_B_00", (Parts)2, false);
		_tailSpringChache = tailSpringChache;
	}

	public static List<string> GetMotionPathAll(CharacterBuildInfo buildInfo, bool isStoryRace, bool isMyHorse)
	{
		List<string> bodyMotionPath = GetBodyMotionPath(buildInfo, isAllMotionPath: true, isStoryRace, isMyHorse);
		List<string> facialMotionPath = GetFacialMotionPath(buildInfo, isAllMotion: true, isStoryRace);
		bodyMotionPath.AddRange((IEnumerable<string>)facialMotionPath);
		List<string> earMotionPath = GetEarMotionPath(buildInfo, isAllMotion: true, isStoryRace);
		bodyMotionPath.AddRange((IEnumerable<string>)earMotionPath);
		return bodyMotionPath;
	}

	public void RefreshSweatController()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Expected Obj, but got Unknown
		//IL_001a: Expected Obj, but got I4
		_isSweat = false;
		_isSweatCalc = false;
		GallopSweatController gallopSweatController = (_sweatController = ((ModelControllerBehaviour)(object)this).GetModelComponent<GallopSweatController>());
		if (gallopSweatController != null)
		{
			object obj = this + 2017;
			obj = 257;
			bool isStoryRaceModel = _isStoryRaceModel;
			gallopSweatController.set_IsEnable(isStoryRaceModel);
			GallopSweatController sweatController = _sweatController;
			sweatController.set_IsVisible(value: true);
		}
	}

	private void AddBodyMotion()
	{
		//IL_0479: Expected I4, but got Obj
		//IL_0027: Expected Obj, but got I
		//IL_0055: Expected I, but got Obj
		//IL_0091: Expected I, but got Obj
		//IL_0366: Expected Obj, but got I
		//IL_0376: Expected Obj, but got I
		//IL_0395: Expected Obj, but got I4
		//IL_01cb: Expected Obj, but got I4
		//IL_0424: Expected I4, but got Obj
		//IL_042c: Expected I4, but got Obj
		//IL_03b3: Expected Obj, but got I
		//IL_03c3: Expected Obj, but got I
		//IL_0147: Expected Obj, but got I
		//IL_017a: Expected I4, but got Obj
		//IL_02fc: Expected I, but got Obj
		RaceInfo raceInfo = RaceManager.<RaceInfo>k__BackingField;
		bool flag = raceInfo == null;
		bool flag2 = (byte)(int)raceInfo != 0;
		if (!flag)
		{
			flag2 = raceInfo.get_IsStoryRace();
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ X0 (Gallop.RaceModelController)+90]");
		CharacterBuildInfo buildInfo = (CharacterBuildInfo)0;
		List<string> bodyMotionPath = GetBodyMotionPath(buildInfo, isAllMotionPath: false, flag2, isMyHorse: false);
		nint num = (nint)typeof(global::RaceModelController);
		MotionPathInfo[] bODY_PREFIX_ARRAY = global::RaceModelController.BODY_PREFIX_ARRAY;
		int num2 = bODY_PREFIX_ARRAY.Length;
		if (num2 >= 1)
		{
			nint num3 = (nint)typeof(RaceManager);
			MotionPathInfo[] array = bODY_PREFIX_ARRAY;
			int num4 = 0;
			int num5 = 0;
			bool flag3 = flag2;
			bool flag4 = false;
			bool flag12;
			do
			{
				MotionPathInfo motionPathInfo = array[num5];
				string category = motionPathInfo.Category;
				object obj = num3;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v431 @ X8_v28+B8]");
				object obj2 = 0;
				object obj3 = obj2;
				bool flag5 = obj3 == null;
				string text = (string)flag4;
				bool flag6 = (byte)num != 0;
				bool flag9;
				if (!flag5)
				{
					flag6 = category.Equals("gat");
					bool flag7 = !flag6;
					flag3 = false;
					text = "gat";
					if (!flag7)
					{
						object obj4 = num3;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v530 @ X8_v53+B8]");
						object obj5 = 0;
						object obj6 = obj5;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v268 @ X8_v55+10]");
						object obj7 = 0;
						bool flag8 = (nint)obj7 == 3;
						flag3 = false;
						text = "gat";
						flag9 = false;
						flag4 = (byte)(int)"gat" != 0;
						num = (flag6 ? 1 : 0);
						if (flag8)
						{
							goto IL_03d0;
						}
					}
				}
				string[] prefixArray = motionPathInfo.PrefixArray;
				int num6 = prefixArray.Length;
				bool flag10 = num6 < 1;
				nint num7 = num3;
				string text2 = (string)flag3;
				if (!flag10)
				{
					int num8 = 0;
					string text6;
					string text7;
					int num9;
					do
					{
						string text3 = prefixArray[num8];
						string text4 = text3.Replace("_overRun{0:00}", "_overRunFinishOrder");
						ReplaceType replace = motionPathInfo.Replace;
						bool flag11 = replace != ReplaceType.RunningType;
						object arg = text4;
						if (!flag11)
						{
							string text5 = string.Format(text4, "base");
							arg = text5;
						}
						text6 = $"anm_{category}_typeXX{arg}";
						RacePlayableAnimation raceAnimation = _raceAnimation;
						int index = num4 + num8;
						text7 = bodyMotionPath.get_Item(index);
						flag6 = raceAnimation.RegisterMotion(text6, text7);
						num9 = prefixArray.Length;
						num8++;
					}
					while (num8 < num9);
					num4 += num8;
					num7 = (nint)typeof(RaceManager);
					text2 = text7;
					text = text6;
				}
				num3 = num7;
				array = bODY_PREFIX_ARRAY;
				flag9 = (byte)(int)text2 != 0;
				flag4 = (byte)(int)text != 0;
				num = (flag6 ? 1 : 0);
				goto IL_03d0;
				IL_03d0:
				int num10 = array.Length;
				num5++;
				flag12 = num5 < num10;
				flag3 = flag9;
			}
			while (flag12);
		}
		RacePlayableAnimation raceAnimation2 = _raceAnimation;
		string characterRaceAddMotionPath = ResourcePath.GetCharacterRaceAddMotionPath();
		bool flag13 = raceAnimation2.RegisterMotion("anm_rac_type00_run_far_plus", characterRaceAddMotionPath);
	}

	public virtual void InitAnimController()
	{
		//IL_0170: Expected Obj, but got I4
		//IL_000d: Expected I, but got Obj
		//IL_001b: Expected I, but got Obj
		//IL_002b: Expected Obj, but got I
		//IL_003b: Expected Obj, but got I
		//IL_0080: Expected Obj, but got I
		//IL_00ab: Expected Obj, but got I
		//IL_00d8: Expected I4, but got Obj
		((ModelController)(object)this).InitAnimController();
		IPlayableAnimator playableAnimator = ((ModelController)(object)this).AddAnimator((AnimatorType)2);
		int num3;
		if (playableAnimator != null)
		{
			nint num = (nint)playableAnimator;
			nint num2 = (nint)typeof(RacePlayableAnimation);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v46 @ X9_v3 (Il2CppClass<Gallop.IPlayableAnimator>)+130]");
			object obj = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v47 @ X8_v15 (Il2CppClass<Gallop.RacePlayableAnimation>)+130]");
			object obj2 = 0;
			if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj) >= System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj2))
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v46 @ X9_v3 (Il2CppClass<Gallop.IPlayableAnimator>)+C8]");
				object obj3 = 0;
				object obj4 = obj2 << 3;
				object obj5 = obj3 + obj4;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v85 @ X9_v5-8]");
				object obj6 = 0;
				num3 = ((obj6 == typeof(RacePlayableAnimation)) ? ((int)playableAnimator) : 0);
				goto IL_0166;
			}
		}
		num3 = 0;
		goto IL_0166;
		IL_0166:
		_raceAnimation = (RacePlayableAnimation)num3;
		AddBodyMotion();
		if (!_isStoryRaceModel)
		{
			AnimationStateChangeCallback animationStateChangeCallback = (_animatorCallback = new AnimationStateChangeCallback());
			animationStateChangeCallback.ModelController = this;
			RacePlayableAnimation raceAnimation = _raceAnimation;
			raceAnimation._changeStateCallback = animationStateChangeCallback;
		}
	}

	private void InitOverRunFinishOrderFacial()
	{
		_overRunFinishOrderFacial = new MotionState[2]
		{
			MotionState.OverRunFinishStart,
			MotionState.OverRunFinish
		};
	}

	private unsafe void InitStoryRaceComponent()
	{
		//IL_0081: Expected Obj, but got I
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Expected Ref, but got Unknown
		//IL_0429: Expected Obj, but got I
		//IL_0477: Expected Obj, but got I
		_addLocalRotationFlag = 0;
		Quaternion[] addLocalRotation = new Quaternion[5];
		_addLocalRotation = addLocalRotation;
		Transform[] addLocalTransform = new Transform[5];
		_addLocalTransform = addLocalTransform;
		NodeParameter[] nameNodeParameter = new NodeParameter[10];
		_nameNodeParameter = nameNodeParameter;
		string[] sTORY_RACE_NAME_NODE = global::RaceModelController.STORY_RACE_NAME_NODE;
		int capacity = default;
		Dictionary<int, InitializeNodeTransform> initialNodeTransform = new Dictionary<int, InitializeNodeTransform>(capacity);
		capacity = sTORY_RACE_NAME_NODE.Length;
		_initialNodeTransform = initialNodeTransform;
		for (int i = 32; i != 72; i += 8)
		{
			string[] sTORY_RACE_NODE = global::RaceModelController.STORY_RACE_NODE;
			Transform[] addLocalTransform2 = _addLocalTransform;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v283 @ X8_v29 (System.String[])+v302 @ X20_v8 (System.Int32)]");
			string nodeName = (string)0;
			bool flag = ((ModelControllerBehaviour)(object)this).TryFindTransform(nodeName, out *(Transform*)(addLocalTransform2 + i));
		}
		string[] sTORY_RACE_NAME_NODE2 = global::RaceModelController.STORY_RACE_NAME_NODE;
		int num = sTORY_RACE_NAME_NODE2.Length;
		Vector3 vector = default;
		if (num >= 1)
		{
			int num2 = 0;
			int num3;
			do
			{
				string text = sTORY_RACE_NAME_NODE2[num2];
				if (((ModelControllerBehaviour)(object)this).TryFindTransform(text, out Transform result))
				{
					InitializeNodeTransform initializeNodeTransform = new InitializeNodeTransform();
					initializeNodeTransform.cacheTransform = result;
					Vector3 localPosition = result.get_localPosition();
					initializeNodeTransform.Position = vector;
					Quaternion localRotation = result.get_localRotation();
					initializeNodeTransform.Rotation = (Quaternion)vector;
					Vector3 localScale = result.get_localScale();
					initializeNodeTransform.Scale = vector;
					int key = FNVHash.Generate(text);
					Dictionary<int, InitializeNodeTransform> initialNodeTransform2 = _initialNodeTransform;
					initialNodeTransform2.Add(key, initializeNodeTransform);
				}
				num3 = sTORY_RACE_NAME_NODE2.Length;
				num2++;
			}
			while (num2 < num3);
		}
		if (((ModelControllerBehaviour)(object)this).TryFindTransformArray("Sp_", out Transform[] result2))
		{
			int num4 = 0;
			Transform[] array = result2;
			while (true)
			{
				int num5 = array.Length;
				if (num4 >= num5)
				{
					break;
				}
				Transform transform = array[num4];
				int childCount = transform.get_childCount();
				if (childCount >= 1)
				{
					InitializeNodeTransform initializeNodeTransform2 = new InitializeNodeTransform();
					initializeNodeTransform2.cacheTransform = transform;
					Vector3 localPosition2 = transform.get_localPosition();
					initializeNodeTransform2.Position = vector;
					Quaternion localRotation2 = transform.get_localRotation();
					initializeNodeTransform2.Rotation = (Quaternion)vector;
					Vector3 localScale2 = transform.get_localScale();
					initializeNodeTransform2.Scale = vector;
					string name = ((UnityEngine.Object)(object)transform).get_name();
					int key2 = FNVHash.Generate(name);
					Dictionary<int, InitializeNodeTransform> initialNodeTransform3 = _initialNodeTransform;
					initialNodeTransform3.Add(key2, initializeNodeTransform2);
				}
				num4++;
				array = result2;
			}
		}
		ModelComponentBase eyeTraceController = _eyeTraceController;
		eyeTraceController.set_IsEnable(value: true);
		Gallop.Model.Component.EyeTraceController eyeTraceController2 = _eyeTraceController;
		float totalScale = ((ModelController)(object)this).GetTotalScale();
		eyeTraceController2.SetScale(totalScale);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ X0 (Gallop.RaceModelController)+308]");
		object obj = 0;
		_sweatExternalControlMode = true;
		_isEyeBlinkEnable = false;
		_isSweatCalc = false;
		if (obj != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ X0 (Gallop.RaceModelController)+310]");
			object obj2 = 0;
			_ = 1;
		}
		TransformCanceler transformCanceler = ((ModelControllerBehaviour)(object)this).AddModelComponent<TransformCanceler>();
		_transformCanceler = transformCanceler;
		((ModelController)(object)this).SetCySpringUpdateScale(true);
	}

	public void AddComponentFromStoryRaceSettings(RuntimeCharaParam charaParam)
	{
		Context context = default;
		if (charaParam == null)
		{
			return;
		}
		if (charaParam.IsEyeReflection)
		{
			EyeReflectionController eyeReflectionController = _eyeReflectionController;
			if (eyeReflectionController == null)
			{
				Context context2 = Context.Default();
				EyeReflectionController eyeReflectionController2 = ((ModelController)(object)this).AddEyeReflectionComponent(ref context, (string)null);
				_eyeReflectionController = eyeReflectionController2;
				Transform eyeReflectionParentTransform = ((ModelControllerBehaviour)(object)this).FindTransform("Eye_L");
				_eyeReflectionParentTransform = eyeReflectionParentTransform;
			}
		}
		int afterGrowSize = charaParam.AfterGrowSize;
		if (afterGrowSize >= 1)
		{
			Gallop.Model.Component.AfterGrowController afterGrowController = _afterGrowController;
			afterGrowController.SetCacheImageSize(afterGrowSize);
			Gallop.Model.Component.AfterGrowController afterGrowController2 = _afterGrowController;
			Gallop.Model.Component.AfterGrowController afterGrowController3 = ((ModelControllerBehaviour)(object)this).AddModelComponent(afterGrowController2);
		}
	}

	public unsafe void EnableOverrunAudio(bool enable)
	{
		//IL_0008: Expected Obj, but got Ref
		AudioInfo info = default;
		object obj = (object)(&info);
		_ = 0;
		_ = 0;
		info = default;
		bool isOverrunClothAudio = _isOverrunClothAudio;
		if (isOverrunClothAudio != enable)
		{
			AudioInfo[] charaAudioArray = _charaAudioArray;
			CharaAudio charaAudio = _charaAudio;
			AudioInfo audioInfo = charaAudioArray[3];
			int audioIndex = audioInfo.AudioIndex;
			AudioInfo audioInfo2 = charaAudio.GetAudioInfo(audioIndex);
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @AC26C70");
			if (enable)
			{
			}
			CharaAudio charaAudio2 = _charaAudio;
			charaAudio2.OverrideAudioInfo(audioIndex, ref info);
			_isOverrunClothAudio = enable;
		}
	}

	private unsafe void InitCharaAudioComponet()
	{
		//IL_0008: Expected Obj, but got Ref
		//IL_033d: Expected Obj, but got I
		int info = default;
		object obj = (object)(&info);
		_ = 0;
		_ = 0;
		((AudioInfo*)(&info))->CueSheet = null;
		Context context = default;
		CharaAudio component = new CharaAudio(ref context);
		CharaAudio charaAudio = ((ModelControllerBehaviour)(object)this).AddModelComponent(component);
		_charaAudio = charaAudio;
		AudioInfo audioInfo = AudioInfo.Default();
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @AC26C70");
		int charaID = ((ModelController)(object)this).GetCharaID();
		string raceVoiceCueSheetName = ResourcePath.GetRaceVoiceCueSheetName(charaID);
		((AudioInfo*)(&info))->CueSheet = raceVoiceCueSheetName;
		int charaID2 = ((ModelController)(object)this).GetCharaID();
		int num = charaID2;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @46E5B74");
		object arg = default;
		string text = $"snd_voi_race_{arg:D4}00_0013";
		Transform transform = ((ModelControllerBehaviour)(object)this).FindTransform("Mouth_Root");
		AudioInfo[] charaAudioArray = _charaAudioArray;
		CharaAudio charaAudio2 = _charaAudio;
		int num2 = charaAudio2.RegisterAudioInfo(ref *(AudioInfo*)(&info));
		AudioInfo[] charaAudioArray2 = _charaAudioArray;
		_ = 0;
		((AudioInfo*)(&info))->CueSheet = "snd_sfx_race_000";
		Transform transform2 = ((ModelControllerBehaviour)(object)this).FindTransform("Toe_offset_L");
		AudioInfo[] charaAudioArray3 = _charaAudioArray;
		CharaAudio charaAudio3 = _charaAudio;
		int num3 = charaAudio3.RegisterAudioInfo(ref *(AudioInfo*)(&info));
		AudioInfo[] charaAudioArray4 = _charaAudioArray;
		_ = 0;
		Transform transform3 = ((ModelControllerBehaviour)(object)this).FindTransform("Toe_offset_R");
		AudioInfo[] charaAudioArray5 = _charaAudioArray;
		CharaAudio charaAudio4 = _charaAudio;
		int num4 = charaAudio4.RegisterAudioInfo(ref *(AudioInfo*)(&info));
		AudioInfo[] charaAudioArray6 = _charaAudioArray;
		_ = 0;
		Transform transform4 = ((ModelControllerBehaviour)(object)this).FindTransform("UpBody_Ctrl");
		AudioInfo[] charaAudioArray7 = _charaAudioArray;
		CharaAudio charaAudio5 = _charaAudio;
		int num5 = charaAudio5.RegisterAudioInfo(ref *(AudioInfo*)(&info));
		AudioInfo[] charaAudioArray8 = _charaAudioArray;
		_ = 0;
		_isOverrunClothAudio = false;
		CharaAudioAisacController charaAudioAisacController = (_charaAudioAisac = ((ModelControllerBehaviour)(object)this).AddModelComponent<CharaAudioAisacController>());
		RaceAudioAisacDistanceParameterAction action = new RaceAudioAisacDistanceParameterAction();
		charaAudioAisacController.AddParameterAction(action);
		TempData instance = Singleton<TempData>._instance;
		RaceTempData raceData = instance.RaceData;
		if (!raceData.<IsRaceDynamicCamera>k__BackingField)
		{
			return;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ X0 (Gallop.RaceModelController)+90]");
		int num6 = 0;
		if (num6 == 0)
		{
			return;
		}
		int value = num6.m_value;
		if (value != (nint)typeof(EditableCharacterBuildInfo))
		{
			num6 = 0;
		}
		if (value == (nint)typeof(EditableCharacterBuildInfo))
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v338 @ X8_v34 (System.Int32)+139]");
			object obj2 = 0;
			if (obj2 != null)
			{
				CharaAudioAisacController charaAudioAisac = _charaAudioAisac;
				RaceAudioAisacSpeedParameterAction action2 = new RaceAudioAisacSpeedParameterAction();
				charaAudioAisac.AddParameterAction(action2);
			}
		}
	}

	protected virtual void InitializeModelComponent()
	{
		if (MonoSingleton<RaceManager>.HasInstance())
		{
			RaceInfo raceInfo = RaceManager.<RaceInfo>k__BackingField;
			if (_isStoryRaceModel = raceInfo.get_IsStoryRace())
			{
				Context context = Context.Default();
				Gallop.Model.Component.AfterGrowController afterGrowController = (_afterGrowController = new Gallop.Model.Component.AfterGrowController(ref context));
				afterGrowController.<AppearUpdateType>k__BackingField = UpdateType.Update;
				afterGrowController.PreSetup((ModelControllerBehaviour)(object)this);
			}
		}
		((ModelController)(object)this).InitializeModelComponent();
		InitCommonComponent();
		((ModelController)(object)this).InitializeDrawInMaskMaterialList();
		if (MonoSingleton<RaceManager>.HasInstance())
		{
			if (_isStoryRaceModel)
			{
				InitStoryRaceComponent();
				return;
			}
			Gallop.Model.Component.EyeTraceController eyeTraceController = _eyeTraceController;
			eyeTraceController._isValid = false;
			InitCharaAudioComponet();
		}
	}

	private void InitCommonComponent()
	{
		bool isUseRealtimeShadow = RaceQualitySettings.get_IsUseRealtimeShadow();
		InitShadowComponent(isUseRealtimeShadow);
		InitFootSmokeComponent();
		InitLightProbeComponent();
		RefreshSweatController();
		InitBreathSmokeComponent();
		Gallop.Model.Component.EyeTraceController eyeTraceController = ((ModelControllerBehaviour)(object)this).AddModelComponent<Gallop.Model.Component.EyeTraceController>();
		_eyeTraceController = eyeTraceController;
	}

	public Vector3 GetPositionScale()
	{
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @AC2576C");
		Vector3 result = default;
		return result;
	}

	public static void AddOverRunEarMotionPath(List<string> facialPathList, Rotation courseRotation, bool isPlayer, int charaId, int finishOrder, bool isAllMotion, bool isStoryRace)
	{
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Expected I4, but got Unknown
		//IL_00f0: Expected I, but got Obj
		//IL_02d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02da: Expected I4, but got Unknown
		//IL_02f1: Expected I, but got Obj
		//IL_03dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e2: Expected I4, but got Unknown
		//IL_03f9: Expected I, but got Obj
		string characterRaceOverRunMotionEarPath = ResourcePath.GetCharacterRaceOverRunMotionEarPath("overRun01_loop", courseRotation);
		int version = facialPathList._version;
		string[] items = facialPathList._items;
		int version2 = version + 1;
		facialPathList._version = version2;
		int size = facialPathList._size;
		int num = items.Length;
		if (size < num)
		{
			int size2 = size + 1;
			int num2 = size << 3;
			int num3 = items + num2;
			facialPathList._size = size2;
			bool flag = !isAllMotion;
			bool flag2 = !flag;
			nint num4 = unchecked((nint)null);
			if (!flag2)
			{
				goto IL_00fe;
			}
		}
		else
		{
			nint num4 = 0;
			facialPathList.AddWithResize(characterRaceOverRunMotionEarPath);
			if (!isAllMotion)
			{
				goto IL_00fe;
			}
		}
		OverRunFinishOrderCategory[] enumArray = EnumUtil.GetEnumArray<OverRunFinishOrderCategory>();
		int num5 = enumArray.Length;
		if (num5 < 1)
		{
			return;
		}
		int num6 = default;
		num6.m_value = num6.m_value;
		int num7 = 0;
		object arg = default;
		object arg2 = default;
		bool flag3;
		do
		{
			int num8 = (num6.m_value = (int)enumArray[num7]);
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @46E5B74");
			string prefix = $"overRun{arg:00}_start";
			string characterRaceOverRunMotionEarPath2 = ResourcePath.GetCharacterRaceOverRunMotionEarPath(prefix, courseRotation);
			int version3 = facialPathList._version;
			string[] items2 = facialPathList._items;
			int version4 = version3 + 1;
			facialPathList._version = version4;
			int size3 = facialPathList._size;
			int num9 = items2.Length;
			if (size3 < num9)
			{
				int size4 = size3 + 1;
				int num2 = size3 << 3;
				int num10 = items2 + num2;
				facialPathList._size = size4;
				nint num11 = unchecked((nint)null);
			}
			else
			{
				nint num11 = 0;
				facialPathList.AddWithResize(characterRaceOverRunMotionEarPath2);
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @46E5B74");
			string prefix2 = $"overRun{arg2:00}_loop";
			string characterRaceOverRunMotionEarPath3 = ResourcePath.GetCharacterRaceOverRunMotionEarPath(prefix2, courseRotation);
			int version5 = facialPathList._version;
			string[] items3 = facialPathList._items;
			int version6 = version5 + 1;
			facialPathList._version = version6;
			int size5 = facialPathList._size;
			int num12 = items3.Length;
			if (size5 < num12)
			{
				int size6 = size5 + 1;
				int num2 = size5 << 3;
				int num13 = items3 + num2;
				facialPathList._size = size6;
				nint num4 = unchecked((nint)null);
			}
			else
			{
				facialPathList.AddWithResize(characterRaceOverRunMotionEarPath3);
				nint num4 = 0;
			}
			int num14 = enumArray.Length;
			num7++;
			flag3 = num7 < num14;
			int num15 = num8;
			num6.m_value = num6.m_value;
		}
		while (flag3);
		return;
		IL_00fe:
		int overRunFinishOrderCategoryFacial = GetOverRunFinishOrderCategoryFacial(charaId, finishOrder, isStoryRace, isPlayer);
		num6 = overRunFinishOrderCategoryFacial;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @46E5B74");
		object arg3 = default;
		string text = $"overRun{arg3:00}_start";
		string item = default;
		facialPathList.Add(item);
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @46E5B74");
		object arg4 = default;
		string text2 = $"overRun{arg4:00}_loop";
		string item2 = default;
		facialPathList.Add(item2);
	}

	public static void AddCommonEarMotionPath(List<string> facialPathList)
	{
		string item = default;
		string item2 = default;
		string item3 = default;
		string item4 = default;
		string item5 = default;
		while (true)
		{
			string characterRaceMotionEarPath = ResourcePath.GetCharacterRaceMotionEarPath("run01");
			facialPathList.Add(characterRaceMotionEarPath);
			facialPathList.Add(item);
			facialPathList.Add(item2);
			facialPathList.Add(item3);
			facialPathList.Add(item4);
			facialPathList.Add(item5);
		}
	}

	public static List<string> GetEarMotionPath(CharacterBuildInfo buildInfo, bool isAllMotion, bool isStoryRace)
	{
		//IL_003c: Expected I, but got Obj
		//IL_00ee: Expected Obj, but got I
		//IL_0162: Expected Obj, but got I
		//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c2: Expected Obj, but got Unknown
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Expected Obj, but got Unknown
		//IL_02bd: Expected Obj, but got I
		//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a5: Expected Obj, but got Unknown
		RaceInfo raceInfo = RaceManager.<RaceInfo>k__BackingField;
		Rotation rotation = raceInfo.get_Rotation();
		List<string> list = new List<string>();
		AddCommonEarMotionPath(list);
		nint num = (nint)buildInfo;
		object obj3;
		string[] array;
		if (num == (nint)typeof(EditableCharacterBuildInfo))
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [buildInfo @ X0 (Gallop.CharacterBuildInfo)+139]");
			bool isPlayer = false;
			int charaId = buildInfo._charaId;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [buildInfo @ X0 (Gallop.CharacterBuildInfo)+144]");
			int finishOrder = 0;
			AddOverRunEarMotionPath(list, (Rotation)rotation, isPlayer, charaId, finishOrder, isAllMotion, isStoryRace);
			RaceInfo raceInfo2 = RaceManager.<RaceInfo>k__BackingField;
			RaceType raceType = raceInfo2.<RaceType>k__BackingField;
			if (raceType == (RaceType)3)
			{
				goto IL_029a;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [buildInfo @ X0 (Gallop.CharacterBuildInfo)+139]");
			object obj = 0;
			if (obj == null)
			{
				RaceNpcType npcType = buildInfo._npcType;
				if (npcType != RaceNpcType.Boss)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [buildInfo @ X0 (Gallop.CharacterBuildInfo)+140]");
					object obj2 = 0;
					if (obj2 != null)
					{
						if ((nint)obj2 == 1)
						{
							string[] gateInMotionPosition = global::RaceModelController.GateInMotionPosition;
							obj3 = gateInMotionPosition + 40;
							goto IL_0309;
						}
						string[] gateInMotionType = global::RaceModelController.GateInMotionType;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [buildInfo @ X0 (Gallop.CharacterBuildInfo)+13C]");
						object obj4 = 0;
						object obj5 = obj4 << 3;
						array = (string[])(object)((object)gateInMotionType + obj5);
						goto IL_01b4;
					}
				}
				array = global::RaceModelController.GateInMotionPosition;
				goto IL_01b4;
			}
			string[] gateInMotionPosition2 = global::RaceModelController.GateInMotionPosition;
			obj3 = gateInMotionPosition2 + 48;
			goto IL_0309;
		}
		throw new NullReferenceException();
		IL_0309:
		string type = (string)obj3;
		DefaultPersonalityType raceGateInPersonalityType = buildInfo._raceGateInPersonalityType;
		string characterRaceGateEarPath = ResourcePath.GetCharacterRaceGateEarPath(raceGateInPersonalityType, type);
		int version = list._version;
		string[] items = list._items;
		int version2 = version + 1;
		list._version = version2;
		int size = list._size;
		int num2 = items.Length;
		if (size < num2)
		{
			int size2 = size + 1;
			list._size = size2;
			items[size] = characterRaceGateEarPath;
		}
		else
		{
			list.AddWithResize(characterRaceGateEarPath);
		}
		goto IL_029a;
		IL_029a:
		return list;
		IL_01b4:
		obj3 = array + 32;
		goto IL_0309;
	}

	public static void AddOverRunFacialMotionPath(List<string> facialPathList, Rotation courseRotation, bool isPlayer, int charaId, int finishOrder, bool isAllMotion, bool isStoryRace)
	{
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Expected I4, but got Unknown
		//IL_00ee: Expected I, but got Obj
		//IL_01ff: Expected I, but got Obj
		//IL_0380: Unknown result type (might be due to invalid IL or missing references)
		//IL_0385: Expected I4, but got Unknown
		//IL_039c: Expected I, but got Obj
		//IL_0487: Unknown result type (might be due to invalid IL or missing references)
		//IL_048c: Expected I4, but got Unknown
		//IL_04a3: Expected I, but got Obj
		string characterRaceOverRunMotionFacialPath = ResourcePath.GetCharacterRaceOverRunMotionFacialPath("overRun01_loop", courseRotation);
		int version = facialPathList._version;
		string[] items = facialPathList._items;
		int version2 = version + 1;
		facialPathList._version = version2;
		int size = facialPathList._size;
		int num = items.Length;
		if (size < num)
		{
			int size2 = size + 1;
			int num2 = size << 3;
			int num3 = items + num2;
			facialPathList._size = size2;
			bool flag = !isAllMotion;
			bool flag2 = !flag;
			nint num4 = unchecked((nint)null);
			if (!flag2)
			{
				goto IL_00fc;
			}
		}
		else
		{
			facialPathList.AddWithResize(characterRaceOverRunMotionFacialPath);
			bool flag3 = !isAllMotion;
			nint num4 = 0;
			if (flag3)
			{
				goto IL_00fc;
			}
		}
		OverRunFinishOrderCategory[] enumArray = EnumUtil.GetEnumArray<OverRunFinishOrderCategory>();
		int num5 = enumArray.Length;
		if (num5 < 1)
		{
			return;
		}
		int num6 = default;
		num6.m_value = num6.m_value;
		int num7 = 0;
		object arg = default;
		object arg2 = default;
		bool flag4;
		do
		{
			int num8 = (num6.m_value = (int)enumArray[num7]);
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @46E5B74");
			string prefix = $"overRun{arg:00}_start";
			string characterRaceOverRunMotionFacialPath2 = ResourcePath.GetCharacterRaceOverRunMotionFacialPath(prefix, courseRotation);
			int version3 = facialPathList._version;
			string[] items2 = facialPathList._items;
			int version4 = version3 + 1;
			facialPathList._version = version4;
			int size3 = facialPathList._size;
			int num9 = items2.Length;
			if (size3 < num9)
			{
				int size4 = size3 + 1;
				int num2 = size3 << 3;
				int num10 = items2 + num2;
				facialPathList._size = size4;
				nint num11 = unchecked((nint)null);
			}
			else
			{
				facialPathList.AddWithResize(characterRaceOverRunMotionFacialPath2);
				nint num11 = 0;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @46E5B74");
			string prefix2 = $"overRun{arg2:00}_loop";
			string characterRaceOverRunMotionFacialPath3 = ResourcePath.GetCharacterRaceOverRunMotionFacialPath(prefix2, courseRotation);
			int version5 = facialPathList._version;
			string[] items3 = facialPathList._items;
			int version6 = version5 + 1;
			facialPathList._version = version6;
			int size5 = facialPathList._size;
			int num12 = items3.Length;
			if (size5 < num12)
			{
				int size6 = size5 + 1;
				int num2 = size5 << 3;
				int num13 = items3 + num2;
				facialPathList._size = size6;
				nint num4 = unchecked((nint)null);
			}
			else
			{
				facialPathList.AddWithResize(characterRaceOverRunMotionFacialPath3);
				nint num4 = 0;
			}
			int num14 = enumArray.Length;
			num7++;
			flag4 = num7 < num14;
			int num15 = num8;
			num6.m_value = num6.m_value;
		}
		while (flag4);
		return;
		IL_00fc:
		int overRunFinishOrderCategoryFacial = GetOverRunFinishOrderCategoryFacial(charaId, finishOrder, isStoryRace, isPlayer);
		num6 = overRunFinishOrderCategoryFacial;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @46E5B74");
		object arg3 = default;
		string prefix3 = $"overRun{arg3:00}_start";
		string characterRaceOverRunMotionFacialPath4 = ResourcePath.GetCharacterRaceOverRunMotionFacialPath(prefix3, courseRotation);
		int version7 = facialPathList._version;
		string[] items4 = facialPathList._items;
		int version8 = version7 + 1;
		facialPathList._version = version8;
		int size7 = facialPathList._size;
		int num16 = items4.Length;
		if (size7 < num16)
		{
			int size8 = size7 + 1;
			facialPathList._size = size8;
			items4[size7] = characterRaceOverRunMotionFacialPath4;
			nint num17 = unchecked((nint)null);
		}
		else
		{
			facialPathList.AddWithResize(characterRaceOverRunMotionFacialPath4);
			nint num17 = 0;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @46E5B74");
		object arg4 = default;
		string prefix4 = $"overRun{arg4:00}_loop";
		string characterRaceOverRunMotionFacialPath5 = ResourcePath.GetCharacterRaceOverRunMotionFacialPath(prefix4, courseRotation);
		int version9 = facialPathList._version;
		string[] items5 = facialPathList._items;
		int version10 = version9 + 1;
		facialPathList._version = version10;
		int size9 = facialPathList._size;
		int num18 = items5.Length;
		if (size9 < num18)
		{
			int size10 = size9 + 1;
			facialPathList._size = size10;
			items5[size9] = characterRaceOverRunMotionFacialPath5;
		}
		else
		{
			facialPathList.AddWithResize(characterRaceOverRunMotionFacialPath5);
		}
	}

	public static void AddCommonFacialMotionPath(List<string> facialPathList)
	{
		string item = default;
		string item2 = default;
		string item3 = default;
		string item4 = default;
		string item5 = default;
		while (true)
		{
			string characterRaceMotionFacialPath = ResourcePath.GetCharacterRaceMotionFacialPath("run01");
			facialPathList.Add(characterRaceMotionFacialPath);
			facialPathList.Add(item);
			facialPathList.Add(item2);
			facialPathList.Add(item3);
			facialPathList.Add(item4);
			facialPathList.Add(item5);
		}
	}

	public static List<string> GetFacialMotionPath(CharacterBuildInfo buildInfo, bool isAllMotion, bool isStoryRace)
	{
		//IL_0049: Expected I, but got Obj
		//IL_00e9: Expected Obj, but got I
		//IL_015d: Expected Obj, but got I
		//IL_01b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bd: Expected Obj, but got Unknown
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Expected Obj, but got Unknown
		//IL_020d: Expected Obj, but got I
		//IL_019b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a0: Expected Obj, but got Unknown
		RaceInfo raceInfo = RaceManager.<RaceInfo>k__BackingField;
		Rotation rotation = raceInfo.get_Rotation();
		RaceInfo raceInfo2 = RaceManager.<RaceInfo>k__BackingField;
		RaceType raceType = raceInfo2.<RaceType>k__BackingField;
		List<string> list = new List<string>();
		AddCommonFacialMotionPath(list);
		nint num = (nint)buildInfo;
		object obj3;
		string[] array;
		if (num == (nint)typeof(EditableCharacterBuildInfo))
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [buildInfo @ X0 (Gallop.CharacterBuildInfo)+139]");
			bool isPlayer = false;
			int charaId = buildInfo._charaId;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [buildInfo @ X0 (Gallop.CharacterBuildInfo)+144]");
			int finishOrder = 0;
			AddOverRunFacialMotionPath(list, (Rotation)rotation, isPlayer, charaId, finishOrder, isAllMotion, isStoryRace);
			if (raceType == (RaceType)3)
			{
				goto IL_01ea;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [buildInfo @ X0 (Gallop.CharacterBuildInfo)+139]");
			object obj = 0;
			if (obj == null)
			{
				RaceNpcType npcType = buildInfo._npcType;
				if (npcType != RaceNpcType.Boss)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [buildInfo @ X0 (Gallop.CharacterBuildInfo)+140]");
					object obj2 = 0;
					if (obj2 != null)
					{
						if ((nint)obj2 == 1)
						{
							string[] gateInMotionPosition = global::RaceModelController.GateInMotionPosition;
							obj3 = gateInMotionPosition + 40;
							goto IL_0259;
						}
						string[] gateInMotionType = global::RaceModelController.GateInMotionType;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [buildInfo @ X0 (Gallop.CharacterBuildInfo)+13C]");
						object obj4 = 0;
						object obj5 = obj4 << 3;
						array = (string[])(object)((object)gateInMotionType + obj5);
						goto IL_01af;
					}
				}
				array = global::RaceModelController.GateInMotionPosition;
				goto IL_01af;
			}
			string[] gateInMotionPosition2 = global::RaceModelController.GateInMotionPosition;
			obj3 = gateInMotionPosition2 + 48;
			goto IL_0259;
		}
		throw new NullReferenceException();
		IL_0259:
		string type = (string)obj3;
		DefaultPersonalityType raceGateInPersonalityType = buildInfo._raceGateInPersonalityType;
		string characterRaceGateFacialPath = ResourcePath.GetCharacterRaceGateFacialPath(raceGateInPersonalityType, type);
		list.Add(characterRaceGateFacialPath);
		goto IL_01ea;
		IL_01ea:
		return list;
		IL_01af:
		obj3 = array + 32;
		goto IL_0259;
	}

	public void LoadFacialDrivenkey()
	{
		//IL_002f: Expected Obj, but got I
		//IL_007c: Expected Obj, but got I
		//IL_0107: Expected I, but got Obj
		//IL_01b9: Expected I, but got Obj
		//IL_026b: Expected I, but got Obj
		//IL_031d: Expected I, but got Obj
		//IL_03cf: Expected I, but got Obj
		//IL_0481: Expected I, but got Obj
		//IL_0533: Expected I, but got Obj
		//IL_05e5: Expected I, but got Obj
		//IL_0697: Expected I, but got Obj
		//IL_08de: Expected Obj, but got I
		//IL_0766: Expected I, but got Obj
		//IL_083e: Expected I, but got Obj
		RaceInfo raceInfo = RaceManager.<RaceInfo>k__BackingField;
		RaceType raceType = raceInfo.<RaceType>k__BackingField;
		bool isStoryRace = raceInfo.get_IsStoryRace();
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ X0 (Gallop.RaceModelController)+3B8]");
		((Gallop.Model.Component.EyeBlinkController)(object)0)?.SetIntervalTime(5f, 10f);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ X0 (Gallop.RaceModelController)+90]");
		CharacterBuildInfo buildInfo = (CharacterBuildInfo)0;
		List<string> facialMotionPath = GetFacialMotionPath(buildInfo, isAllMotion: false, isStoryRace);
		DrivenKeyAnimation[] array = (_raceFacialDrivenKeyClips = new DrivenKeyAnimation[10]);
		string path = facialMotionPath.get_Item(0);
		DrivenKeyAnimation drivenKeyAnimation = ResourceManager.LoadOnScene<DrivenKeyAnimation>(path, SceneId.None);
		if (drivenKeyAnimation != null)
		{
			nint num = (nint)array;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v465 @ X8_v54 (Il2CppClass<Gallop.DrivenKeyAnimation[]>)+40]");
			SceneId sceneId = SceneId.None;
			DrivenKeyAnimation drivenKeyAnimation2 = ResourceManager.LoadOnScene<DrivenKeyAnimation>((string)(object)drivenKeyAnimation, sceneId);
			if (drivenKeyAnimation2 == null)
			{
				goto IL_08c3;
			}
		}
		array[0] = drivenKeyAnimation;
		DrivenKeyAnimation[] raceFacialDrivenKeyClips = _raceFacialDrivenKeyClips;
		string path2 = facialMotionPath.get_Item(1);
		DrivenKeyAnimation drivenKeyAnimation3 = ResourceManager.LoadOnScene<DrivenKeyAnimation>(path2, SceneId.None);
		if (drivenKeyAnimation3 != null)
		{
			nint num2 = (nint)raceFacialDrivenKeyClips;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v466 @ X8_v53 (Il2CppClass<Gallop.DrivenKeyAnimation[]>)+40]");
			SceneId sceneId2 = SceneId.None;
			DrivenKeyAnimation drivenKeyAnimation4 = ResourceManager.LoadOnScene<DrivenKeyAnimation>((string)(object)drivenKeyAnimation3, sceneId2);
			if (drivenKeyAnimation4 == null)
			{
				goto IL_08c3;
			}
		}
		raceFacialDrivenKeyClips[1] = drivenKeyAnimation3;
		DrivenKeyAnimation[] raceFacialDrivenKeyClips2 = _raceFacialDrivenKeyClips;
		string path3 = facialMotionPath.get_Item(2);
		DrivenKeyAnimation drivenKeyAnimation5 = ResourceManager.LoadOnScene<DrivenKeyAnimation>(path3, SceneId.None);
		if (drivenKeyAnimation5 != null)
		{
			nint num3 = (nint)raceFacialDrivenKeyClips2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v467 @ X8_v52 (Il2CppClass<Gallop.DrivenKeyAnimation[]>)+40]");
			SceneId sceneId3 = SceneId.None;
			DrivenKeyAnimation drivenKeyAnimation6 = ResourceManager.LoadOnScene<DrivenKeyAnimation>((string)(object)drivenKeyAnimation5, sceneId3);
			if (drivenKeyAnimation6 == null)
			{
				goto IL_08c3;
			}
		}
		raceFacialDrivenKeyClips2[2] = drivenKeyAnimation5;
		DrivenKeyAnimation[] raceFacialDrivenKeyClips3 = _raceFacialDrivenKeyClips;
		string path4 = facialMotionPath.get_Item(3);
		DrivenKeyAnimation drivenKeyAnimation7 = ResourceManager.LoadOnScene<DrivenKeyAnimation>(path4, SceneId.None);
		if (drivenKeyAnimation7 != null)
		{
			nint num4 = (nint)raceFacialDrivenKeyClips3;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v468 @ X8_v51 (Il2CppClass<Gallop.DrivenKeyAnimation[]>)+40]");
			SceneId sceneId4 = SceneId.None;
			DrivenKeyAnimation drivenKeyAnimation8 = ResourceManager.LoadOnScene<DrivenKeyAnimation>((string)(object)drivenKeyAnimation7, sceneId4);
			if (drivenKeyAnimation8 == null)
			{
				goto IL_08c3;
			}
		}
		raceFacialDrivenKeyClips3[3] = drivenKeyAnimation7;
		DrivenKeyAnimation[] raceFacialDrivenKeyClips4 = _raceFacialDrivenKeyClips;
		string path5 = facialMotionPath.get_Item(4);
		DrivenKeyAnimation drivenKeyAnimation9 = ResourceManager.LoadOnScene<DrivenKeyAnimation>(path5, SceneId.None);
		if (drivenKeyAnimation9 != null)
		{
			nint num5 = (nint)raceFacialDrivenKeyClips4;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v469 @ X8_v50 (Il2CppClass<Gallop.DrivenKeyAnimation[]>)+40]");
			SceneId sceneId5 = SceneId.None;
			DrivenKeyAnimation drivenKeyAnimation10 = ResourceManager.LoadOnScene<DrivenKeyAnimation>((string)(object)drivenKeyAnimation9, sceneId5);
			if (drivenKeyAnimation10 == null)
			{
				goto IL_08c3;
			}
		}
		raceFacialDrivenKeyClips4[4] = drivenKeyAnimation9;
		DrivenKeyAnimation[] raceFacialDrivenKeyClips5 = _raceFacialDrivenKeyClips;
		string path6 = facialMotionPath.get_Item(5);
		DrivenKeyAnimation drivenKeyAnimation11 = ResourceManager.LoadOnScene<DrivenKeyAnimation>(path6, SceneId.None);
		if (drivenKeyAnimation11 != null)
		{
			nint num6 = (nint)raceFacialDrivenKeyClips5;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v470 @ X8_v49 (Il2CppClass<Gallop.DrivenKeyAnimation[]>)+40]");
			SceneId sceneId6 = SceneId.None;
			DrivenKeyAnimation drivenKeyAnimation12 = ResourceManager.LoadOnScene<DrivenKeyAnimation>((string)(object)drivenKeyAnimation11, sceneId6);
			if (drivenKeyAnimation12 == null)
			{
				goto IL_08c3;
			}
		}
		raceFacialDrivenKeyClips5[5] = drivenKeyAnimation11;
		DrivenKeyAnimation[] raceFacialDrivenKeyClips6 = _raceFacialDrivenKeyClips;
		string path7 = facialMotionPath.get_Item(6);
		DrivenKeyAnimation drivenKeyAnimation13 = ResourceManager.LoadOnScene<DrivenKeyAnimation>(path7, SceneId.None);
		if (drivenKeyAnimation13 != null)
		{
			nint num7 = (nint)raceFacialDrivenKeyClips6;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v471 @ X8_v48 (Il2CppClass<Gallop.DrivenKeyAnimation[]>)+40]");
			SceneId sceneId7 = SceneId.None;
			DrivenKeyAnimation drivenKeyAnimation14 = ResourceManager.LoadOnScene<DrivenKeyAnimation>((string)(object)drivenKeyAnimation13, sceneId7);
			if (drivenKeyAnimation14 == null)
			{
				goto IL_08c3;
			}
		}
		raceFacialDrivenKeyClips6[6] = drivenKeyAnimation13;
		DrivenKeyAnimation[] raceFacialDrivenKeyClips7 = _raceFacialDrivenKeyClips;
		string path8 = facialMotionPath.get_Item(7);
		DrivenKeyAnimation drivenKeyAnimation15 = ResourceManager.LoadOnScene<DrivenKeyAnimation>(path8, SceneId.None);
		if (drivenKeyAnimation15 != null)
		{
			nint num8 = (nint)raceFacialDrivenKeyClips7;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v472 @ X8_v47 (Il2CppClass<Gallop.DrivenKeyAnimation[]>)+40]");
			SceneId sceneId8 = SceneId.None;
			DrivenKeyAnimation drivenKeyAnimation16 = ResourceManager.LoadOnScene<DrivenKeyAnimation>((string)(object)drivenKeyAnimation15, sceneId8);
			if (drivenKeyAnimation16 == null)
			{
				goto IL_08c3;
			}
		}
		raceFacialDrivenKeyClips7[7] = drivenKeyAnimation15;
		DrivenKeyAnimation[] raceFacialDrivenKeyClips8 = _raceFacialDrivenKeyClips;
		string path9 = facialMotionPath.get_Item(8);
		DrivenKeyAnimation drivenKeyAnimation17 = ResourceManager.LoadOnScene<DrivenKeyAnimation>(path9, SceneId.None);
		if (drivenKeyAnimation17 != null)
		{
			nint num9 = (nint)raceFacialDrivenKeyClips8;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v473 @ X8_v46 (Il2CppClass<Gallop.DrivenKeyAnimation[]>)+40]");
			SceneId sceneId9 = SceneId.None;
			DrivenKeyAnimation drivenKeyAnimation18 = ResourceManager.LoadOnScene<DrivenKeyAnimation>((string)(object)drivenKeyAnimation17, sceneId9);
			if (drivenKeyAnimation18 == null)
			{
				goto IL_08c3;
			}
		}
		bool flag = raceType == (RaceType)3;
		raceFacialDrivenKeyClips8[8] = drivenKeyAnimation17;
		if (!flag)
		{
			DrivenKeyAnimation[] raceFacialDrivenKeyClips9 = _raceFacialDrivenKeyClips;
			string path10 = facialMotionPath.get_Item(9);
			DrivenKeyAnimation drivenKeyAnimation19 = ResourceManager.LoadOnScene<DrivenKeyAnimation>(path10, SceneId.None);
			if (drivenKeyAnimation19 != null)
			{
				nint num10 = (nint)raceFacialDrivenKeyClips9;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v474 @ X8_v45 (Il2CppClass<Gallop.DrivenKeyAnimation[]>)+40]");
				SceneId sceneId10 = SceneId.None;
				DrivenKeyAnimation drivenKeyAnimation20 = ResourceManager.LoadOnScene<DrivenKeyAnimation>((string)(object)drivenKeyAnimation19, sceneId10);
				if (drivenKeyAnimation20 == null)
				{
					goto IL_08c3;
				}
			}
			raceFacialDrivenKeyClips9[9] = drivenKeyAnimation19;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ X0 (Gallop.RaceModelController)+90]");
		CharacterBuildInfo buildInfo2 = (CharacterBuildInfo)0;
		List<string> earMotionPath = GetEarMotionPath(buildInfo2, isAllMotion: false, isStoryRace);
		DrivenKeyAnimation[] raceEarDrivenKeyClips = new DrivenKeyAnimation[10];
		_raceEarDrivenKeyClips = raceEarDrivenKeyClips;
		int num11 = 0;
		while (true)
		{
			if (raceType == (RaceType)3 && num11 == 9)
			{
				return;
			}
			DrivenKeyAnimation[] raceEarDrivenKeyClips2 = _raceEarDrivenKeyClips;
			string path11 = earMotionPath.get_Item(num11);
			DrivenKeyAnimation drivenKeyAnimation21 = ResourceManager.LoadOnScene<DrivenKeyAnimation>(path11, SceneId.None);
			if (drivenKeyAnimation21 != null)
			{
				nint num12 = (nint)raceEarDrivenKeyClips2;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v475 @ X8_v41 (Il2CppClass<Gallop.DrivenKeyAnimation[]>)+40]");
				SceneId sceneId11 = SceneId.None;
				DrivenKeyAnimation drivenKeyAnimation22 = ResourceManager.LoadOnScene<DrivenKeyAnimation>((string)(object)drivenKeyAnimation21, sceneId11);
				if (drivenKeyAnimation22 == null)
				{
					break;
				}
			}
			num11++;
			raceEarDrivenKeyClips2[num11] = drivenKeyAnimation21;
			if (num11 == 10)
			{
				return;
			}
		}
		goto IL_08c3;
		IL_08c3:
		throw new ArrayTypeMismatchException();
	}

	[SpecialName]
	public RaceMotionId get_CurMotion()
	{
		return _curMotion;
	}

	private void PlayMotion(RaceMotionId motionId, float startTime, bool isPlayFacial)
	{
		//IL_00dd: Expected Obj, but got I4
		//IL_0104: Expected Obj, but got I4
		//IL_0058: Expected Obj, but got I
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Expected I4, but got Unknown
		AnimationStateChangeCallback animatorCallback = _animatorCallback;
		if (animatorCallback != null)
		{
			animatorCallback.FaceMotionId = motionId;
		}
		bool flag = motionId < RaceMotionId.Idle;
		bool flag2 = !flag;
		object obj = motionId - 13;
		bool flag3 = obj == null;
		bool flag4 = !flag3;
		object obj2 = flag2 & flag4;
		if (obj2 == null)
		{
			int num = 37445632 + 2104;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v35 @ X9_v4 (System.Int32)+motionId @ X1 (Gallop.RaceMotionId)]");
			object obj3 = 0;
			object obj4 = obj3 << 2;
			int num2 = 140039780 + obj4;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v39 @ X10_v2 (System.Int32) (should have been resolved before IL gen)");
		}
		_raceShadowController?.SetMotion(motionId);
		RaceFootSmokeController footSmokeController = _footSmokeController;
		if (footSmokeController != null)
		{
			footSmokeController._curMotionID = motionId;
		}
		_curMotion = motionId;
		if (isPlayFacial)
		{
			PlayFacialByMotionId(motionId);
		}
	}

	private void PlayFacialByMotionId(RaceMotionId motionId)
	{
		//IL_0059: Expected Obj, but got I4
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Expected Obj, but got Unknown
		//IL_00a8: Expected Obj, but got I4
		//IL_0024: Expected Obj, but got I
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Expected I4, but got Unknown
		object obj = motionId - 4;
		bool flag = (nint)obj < 7;
		bool flag2 = !flag;
		object obj2 = obj - 7;
		bool flag3 = obj2 == null;
		bool flag4 = !flag3;
		object obj3 = flag2 & flag4;
		if (obj3 == null)
		{
			int num = 37445632 + 2118;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v50 @ X9_v2 (System.Int32)+v37 @ X8_v3]");
			object obj4 = 0;
			object obj5 = obj4 << 2;
			int num2 = 140040476 + obj5;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v54 @ X10_v2 (System.Int32) (should have been resolved before IL gen)");
		}
	}

	public float GetAnimationClipLength(MotionState state)
	{
		RacePlayableAnimation raceAnimation = _raceAnimation;
		return raceAnimation.GetAnimationClipLength(state);
	}

	private void SetMotionAnimationSpeed(float runMotionSpeed)
	{
		//IL_0018: Expected Obj, but got I4
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Expected Obj, but got Unknown
		//IL_0067: Expected Obj, but got I4
		//IL_00a4: Expected I, but got Obj
		//IL_00b4: Expected Obj, but got I
		//IL_00c4: Expected Obj, but got I
		//IL_007a: Expected I, but got Obj
		//IL_008a: Expected Obj, but got I
		//IL_009a: Expected Obj, but got I
		RaceMotionId curMotion = _curMotion;
		object obj = curMotion - 9;
		bool flag = (nint)obj < 2;
		bool flag2 = !flag;
		object obj2 = obj - 2;
		bool flag3 = obj2 == null;
		bool flag4 = !flag3;
		object obj3 = flag2 & flag4;
		if (obj3 == null)
		{
			nint num = (nint)this;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v14 @ X8_v3 (Il2CppClass<Gallop.RaceModelController>)+4F8]");
			object obj4 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v14 @ X8_v3 (Il2CppClass<Gallop.RaceModelController>)+500]");
			object obj5 = 0;
		}
		else
		{
			nint num2 = (nint)this;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v17 @ X9_v3 (Il2CppClass<Gallop.RaceModelController>)+4F8]");
			object obj4 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v17 @ X9_v3 (Il2CppClass<Gallop.RaceModelController>)+500]");
			object obj5 = 0;
			if (curMotion != RaceMotionId.StartGo)
			{
				goto IL_00ee;
			}
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v31 @ X2_v1 (should have been resolved before IL gen)");
		goto IL_00ee;
		IL_00ee:
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v31 @ X2_v1 (should have been resolved before IL gen)");
		/*Error: End of method reached without returning.*/;
	}

	public void PlayOneShotMotion(AnimationClip clip, float startTime)
	{
		RacePlayableAnimation raceAnimation = _raceAnimation;
		raceAnimation.<AddBlendWeight>k__BackingField = 0f;
		raceAnimation.PlayOneShot(clip, startTime);
	}

	public bool IsEndOfMotionTime()
	{
		RacePlayableAnimation raceAnimation = _raceAnimation;
		return raceAnimation.get_IsEndOfMotionTime();
	}

	public void SetMotion(RaceMotionId motionId, float runMotionSpeed, float startTime)
	{
		//IL_0018: Expected I, but got Obj
		//IL_0028: Expected Obj, but got I
		//IL_0038: Expected Obj, but got I
		PlayMotion(motionId, startTime, isPlayFacial: true);
		nint num = (nint)this;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v15 @ X8_v1 (Il2CppClass<Gallop.RaceModelController>)+4F8]");
		object obj = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v15 @ X8_v1 (Il2CppClass<Gallop.RaceModelController>)+500]");
		object obj2 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v20 @ X2_v2 (should have been resolved before IL gen)");
		/*Error: End of method reached without returning.*/;
	}

	public void SetMotionByDistance(RaceMotionId motionId, float runMotionSpeed, int delayFrame, bool isForceUpdate, bool isPlayFacial)
	{
		if (_onPlayingStartMotion)
		{
			RacePlayableAnimation raceAnimation = _raceAnimation;
			if (raceAnimation.get_IsEndOfMotionTime())
			{
				_onPlayingStartMotion = false;
			}
		}
		RaceMotionId curMotion = _curMotion;
		if (curMotion != motionId || isForceUpdate)
		{
			PlayMotion(motionId, 0f, isPlayFacial);
		}
		SetMotionAnimationSpeed(runMotionSpeed);
	}

	private IEnumerator _DelayFacialAnimation(MotionState targetState, FacialDrivenKeyID facialAnimId)
	{
		<_DelayFacialAnimation>d__271 obj = new <_DelayFacialAnimation>d__271(0);
		obj.<>4__this = this;
		obj.targetState = targetState;
		obj.facialAnimId = facialAnimId;
		return obj;
	}

	private IEnumerator _PlayFacialAnimation(MotionState[] stateArray, FacialDrivenKeyID[] facialAnimId)
	{
		<_PlayFacialAnimation>d__272 obj = new <_PlayFacialAnimation>d__272(0);
		obj.stateArray = stateArray;
		obj.<>4__this = this;
		obj.facialAnimId = facialAnimId;
		return obj;
	}

	public void SetAnimationPosition(float animPos, int animLayer)
	{
		RaceMotionId curMotion = _curMotion;
		if (curMotion == RaceMotionId.RunBlend)
		{
			RacePlayableAnimation raceAnimation = _raceAnimation;
			raceAnimation.PlayState(MotionState.RunBlend, animPos, forceState: false);
		}
	}

	public void SetForceAnimationRun(float animPos, float runBlendRate)
	{
		RacePlayableAnimation raceAnimation = _raceAnimation;
		raceAnimation.PlayState(MotionState.RunBlend, animPos, forceState: true);
		SetRunMotionBlendRate(runBlendRate, isUpdateFace: false);
	}

	public void SetCameraDistanceBlendRate(float rate, bool isForceSet)
	{
		//IL_00c2: Invalid comparison between F4 and I4
		//IL_0150: Invalid comparison between F4 and I4
		//IL_01a8: Expected F4, but got I4
		//IL_0182: Expected I4, but got F4
		if (!isForceSet)
		{
			RaceMotionId curMotion = _curMotion;
			if (curMotion != RaceMotionId.RunBlend && curMotion != RaceMotionId.Sweat)
			{
				return;
			}
		}
		float num = <CurrentSpeedRateClipped>k__BackingField;
		RacePlayableAnimation raceAnimation = _raceAnimation;
		float num2 = System.Math.Min(num, 1f);
		float num3 = num2 * 0.3f;
		float num4 = num3 + 0.7f;
		float num5 = ((num < 0f) ? 0.7f : num4);
		float num6 = System.Math.Min(rate, 1f);
		float num7 = num6 * num5;
		float num8 = System.Math.Min(num7, 1f);
		int num9 = ((!(num7 < 0f)) ? ((int)num8) : 0);
		raceAnimation.<AddBlendWeight>k__BackingField = num9;
	}

	public void UpdateCameraDistanceBlendRate(Camera changedCamera, CameraMode cameraMode, bool isFinished)
	{
		//IL_00a2: Expected F4, but got I4
		if (!(changedCamera == null))
		{
			float rate;
			bool isForceSet;
			if (cameraMode == CameraMode.Event || isFinished || <IsStoryRaceFarMotionDisable>k__BackingField)
			{
				rate = 0f;
				isForceSet = true;
			}
			else
			{
				Transform transform = changedCamera.get_transform();
				Vector3 position = transform.get_position();
				float fieldOfView = changedCamera.get_fieldOfView();
				Vector3 position2 = ((ModelController)(object)this).GetPosition();
				object obj2 = default;
				object obj = obj2 - obj2;
				object obj3 = obj * obj;
				Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"Instruction FSQRT not yet implemented.\"");
				float num = fieldOfView * 0.5f;
				float num2 = num * ((float)System.Math.PI / 180f);
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @AC26CA0");
				object obj4 = obj + obj;
				float num3 = (float)obj4 * num2;
				rate = num3 / 20f;
				isForceSet = false;
			}
			SetCameraDistanceBlendRate(rate, isForceSet);
		}
	}

	public void SetRunMotionBlendRate(float rate, bool isUpdateFace)
	{
		//IL_0047: Invalid comparison between F4 and I4
		//IL_007f: Expected F4, but got I4
		RacePlayableAnimation raceAnimation = _raceAnimation;
		raceAnimation.set_Speed(rate);
		Gallop.Model.Component.RaceShadowController raceShadowController = _raceShadowController;
		float num = System.Math.Min(rate, 1f);
		if (rate < 0f)
		{
			num = 0f;
		}
		<CurrentSpeedRateClipped>k__BackingField = num;
		if (raceShadowController != null)
		{
			raceShadowController._speedRate = num;
		}
		SetCySpringRunSpeed(num);
		if (isUpdateFace && <IsFacialUpdate>k__BackingField)
		{
			SetRunBlendFace(rate);
		}
	}

	private void SetCySpringRunSpeed(float rate)
	{
		//IL_0010: Expected Obj, but got I
		//IL_003d: Expected Obj, but got I
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ X0 (Gallop.RaceModelController)+348]");
		object obj = 0;
		if (obj != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ X0 (Gallop.RaceModelController)+330]");
			CySpringController cySpringController = (CySpringController)0;
			cySpringController.set_WindPowerRate(rate);
		}
	}

	private void SetRunBlendFace(float rate)
	{
		//IL_0057: Invalid comparison between F4 and I4
		//IL_00ec: Expected I, but got Obj
		//IL_0106: Expected Obj, but got I
		//IL_0116: Expected Obj, but got I
		RaceMotionId curMotion = _curMotion;
		if (curMotion != RaceMotionId.RunBlend)
		{
			return;
		}
		int num = ((!((double)rate < 1.0)) ? 2 : ((!(rate < 0f)) ? 1 : 0));
		RunFacial runFacial = _runFacial;
		if (runFacial != (RunFacial)num)
		{
			int num2 = 37445632 + 2164;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v65 @ X8_v5 (System.Int32)+v42 @ X20_v3 (System.Int32)*4]");
			FacialDrivenKeyID animationId = FacialDrivenKeyID.RunSlow;
			if (PlayFacialAnimation(animationId, 0f))
			{
				nint num3 = (nint)this;
				_runFacial = (RunFacial)num;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v120 @ X8_v6 (Il2CppClass<Gallop.RaceModelController>)+5A8]");
				object obj = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v120 @ X8_v6 (Il2CppClass<Gallop.RaceModelController>)+5B0]");
				object obj2 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v93 @ X6_v1 (should have been resolved before IL gen)");
			}
		}
	}

	protected virtual float GetMotionSpeedByDistance(float distance)
	{
		RaceManager instance = MonoSingleton<RaceManager>.get_Instance();
		float elapsedTime = instance.get_ElapsedTime();
		float val = distance / elapsedTime;
		float num = System.Math.Max(val, 10f);
		float num2 = UnityEngine.Random.Range(0f, 11f);
		float motionSpeedAdjustByHeight = _motionSpeedAdjustByHeight;
		float num3 = num2 + -5f;
		float num4 = num3 / 1.1120148E+09f;
		float num5 = num * 0.025f;
		float num6 = num5 + 0.5f;
		float num7 = motionSpeedAdjustByHeight * num6;
		return num4 + num7;
	}

	public Gallop.Model.Component.RaceShadowController GetRaceShadowController()
	{
		return _raceShadowController;
	}

	private void InitShadowComponent(bool isUseRealTimeShadow)
	{
		//IL_0025: Expected VT, but got Obj
		//IL_016f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0174: Expected Obj, but got Unknown
		//IL_017a: Unknown result type (might be due to invalid IL or missing references)
		//IL_017f: Expected Obj, but got Unknown
		//IL_0185: Unknown result type (might be due to invalid IL or missing references)
		//IL_018a: Expected Obj, but got Unknown
		//IL_020e: Expected VT, but got Obj
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		//IL_0149: Expected Obj, but got Unknown
		//IL_014f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Expected Obj, but got Unknown
		//IL_015a: Unknown result type (might be due to invalid IL or missing references)
		//IL_015f: Expected Obj, but got Unknown
		//IL_01ed: Expected Obj, but got I
		Context context;
		nint num;
		Gallop.Model.Component.RaceShadowController raceShadowController;
		if (!((ModelControllerBehaviour)(object)this).TryGetModelComponent(out Gallop.Model.Component.RaceShadowController _))
		{
			Func<float> func = () =>
			{
				PlayableAnimator raceAnimation = _raceAnimation;
				return raceAnimation.get_CurrentNormalizePlayTime();
			};
			context = (Context)func;
			if (_isStoryRaceModel)
			{
				if (!RaceQualitySettings.get_IsUseRealtimeShadowCommon())
				{
					goto IL_00dc;
				}
				StoryRaceShadowController storyRaceShadowController = new StoryRaceShadowController(ref context);
				raceShadowController = (Gallop.Model.Component.RaceShadowController)(object)storyRaceShadowController;
				num = 0;
			}
			else
			{
				if (!isUseRealTimeShadow)
				{
					goto IL_00dc;
				}
				RaceRealtimeShadowController raceRealtimeShadowController = new RaceRealtimeShadowController(ref context);
				raceShadowController = (Gallop.Model.Component.RaceShadowController)(object)raceRealtimeShadowController;
				num = 0;
			}
			goto IL_01e5;
		}
		goto IL_0244;
		IL_00dc:
		Gallop.Model.Component.RaceShadowController raceShadowController2 = new Gallop.Model.Component.RaceShadowController(ref context);
		num = 0;
		raceShadowController = raceShadowController2;
		goto IL_01e5;
		IL_01e5:
		object obj = num;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @50F0DBC");
		Gallop.Model.Component.RaceShadowController raceShadowController3 = default;
		_raceShadowController = raceShadowController3;
		goto IL_0244;
		IL_0244:
		RaceInfo raceInfo = RaceManager.<RaceInfo>k__BackingField;
		GroundType groundType = raceInfo.get_GroundType();
		Gallop.Model.Component.RaceShadowController raceShadowController4 = _raceShadowController;
		object obj2;
		object obj3;
		object obj4;
		if (groundType == GroundType.Turf)
		{
			obj2 = this + 1812;
			obj3 = this + 1800;
			obj4 = this + 1804;
		}
		else
		{
			obj2 = this + 1828;
			obj3 = this + 1816;
			obj4 = this + 1820;
		}
		Color color = (Color)obj3;
		object obj5 = obj4;
		object obj6 = obj2;
		raceShadowController4.<DefaultColor>k__BackingField = color;
		Gallop.Model.Component.RaceShadowController raceShadowController5 = _raceShadowController;
		Color color2 = raceShadowController5.<DefaultColor>k__BackingField;
		((ShadowController)raceShadowController5)._color = color2;
	}

	public void ChangeShadowController(bool isUseRealtimeShadow)
	{
		//IL_0034: Expected I, but got Obj
		//IL_0042: Expected I, but got Obj
		//IL_0052: Expected Obj, but got I
		//IL_0062: Expected Obj, but got I
		//IL_00a4: Expected Obj, but got I
		//IL_00cf: Expected Obj, but got I
		Gallop.Model.Component.RaceShadowController result = null;
		if (_isStoryRaceModel)
		{
			StoryRaceShadowController raceShadowController = (StoryRaceShadowController)(object)_raceShadowController;
			if (raceShadowController != null)
			{
				nint num = (nint)raceShadowController;
				nint num2 = (nint)typeof(StoryRaceShadowController);
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v93 @ X9_v3 (Il2CppClass<Gallop.Model.Component.StoryRaceShadowController>)+130]");
				object obj = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v97 @ X8_v13 (Il2CppClass<Gallop.Model.Component.StoryRaceShadowController>)+130]");
				object obj2 = 0;
				if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj) >= System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj2))
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v93 @ X9_v3 (Il2CppClass<Gallop.Model.Component.StoryRaceShadowController>)+C8]");
					object obj3 = 0;
					object obj4 = obj2 << 3;
					object obj5 = obj3 + obj4;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v112 @ X9_v5-8]");
					object obj6 = 0;
					if (obj6 == typeof(StoryRaceShadowController))
					{
						raceShadowController.ChangeUseShadow(isUseRealtimeShadow ? UseShadow.Realtime : UseShadow.Circle);
						return;
					}
				}
			}
		}
		if (((ModelControllerBehaviour)(object)this).TryGetModelComponent(out result))
		{
			((ModelControllerBehaviour)(object)this).RemoveModelComponent<Gallop.Model.Component.RaceShadowController>();
		}
		InitShadowComponent(isUseRealtimeShadow);
	}

	public void SetShadowOffsetRot(float offsetRotX, float offsetRotY, float offsetRotZ)
	{
		Gallop.Model.Component.RaceShadowController raceShadowController = _raceShadowController;
		if (raceShadowController != null)
		{
			raceShadowController.<RotationZ>k__BackingField = offsetRotZ;
			raceShadowController.<RotationX>k__BackingField = offsetRotX;
			raceShadowController.<RotationY>k__BackingField = offsetRotY;
		}
	}

	private void SetVisibleShadow(bool isVisible)
	{
		_raceShadowController?.SetEnableShadow(isVisible);
	}

	public void SetVisibleFootSmoke(bool isVisible)
	{
		//IL_0077: Expected I, but got Obj
		//IL_0087: Expected Obj, but got I
		//IL_0097: Expected Obj, but got I
		RaceFootSmokeController footSmokeController = _footSmokeController;
		if (footSmokeController != null)
		{
			_footSmokeVisible = isVisible;
			if (!((ModelController)(object)this).GetVisible())
			{
				int num = 0;
			}
			nint num2 = (nint)footSmokeController;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v91 @ X8_v3 (Il2CppClass<Gallop.Model.Component.RaceFootSmokeController>)+428]");
			object obj = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v91 @ X8_v3 (Il2CppClass<Gallop.Model.Component.RaceFootSmokeController>)+430]");
			object obj2 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v51 @ X3_v1 (should have been resolved before IL gen)");
			/*Error: End of method reached without returning.*/;
		}
	}

	private void UpdatePlayFootSE()
	{
		//IL_0018: Expected Obj, but got I4
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Expected Obj, but got Unknown
		//IL_0067: Expected Obj, but got I4
		RaceMotionId curMotion = _curMotion;
		object obj = curMotion - 9;
		bool flag = (nint)obj < 2;
		bool flag2 = !flag;
		object obj2 = obj - 2;
		bool flag3 = obj2 == null;
		bool flag4 = !flag3;
		object obj3 = flag2 & flag4;
		if (obj3 == null)
		{
			RacePlayableAnimation raceAnimation = _raceAnimation;
			float currentRunBlendNormalizePlayTimeWithLoop = raceAnimation.get_CurrentRunBlendNormalizePlayTimeWithLoop();
			ShouldFootSEPlay(AudioParts.FootR, currentRunBlendNormalizePlayTimeWithLoop);
			ShouldFootSEPlay(AudioParts.FootL, currentRunBlendNormalizePlayTimeWithLoop);
			_playFootMotionTime = currentRunBlendNormalizePlayTimeWithLoop;
		}
	}

	private void ShouldFootSEPlay(AudioParts index, float normalizeTimeWithLoop)
	{
		//IL_03c2: Expected I, but got Obj
		//IL_03d2: Expected Obj, but got I
		//IL_0084: Invalid comparison between F4 and I4
		//IL_003b: Invalid comparison between F4 and I4
		//IL_00a8: Expected F4, but got I8
		//IL_005f: Expected F4, but got I8
		//IL_00cd: Invalid comparison between F4 and I4
		//IL_00f1: Expected F4, but got I8
		//IL_011b: Invalid comparison between F4 and I4
		//IL_04c6: Invalid comparison between F4 and I4
		//IL_01a3: Invalid comparison between F4 and I4
		//IL_0234: Expected Obj, but got I
		//IL_023d: Invalid comparison between F4 and I4
		//IL_025b: Invalid comparison between F4 and I4
		//IL_026a: Invalid comparison between F4 and I4
		//IL_0278: Unknown result type (might be due to invalid IL or missing references)
		//IL_027d: Expected Obj, but got Unknown
		//IL_028a: Expected Obj, but got F4
		//IL_02cc: Expected Obj, but got I4
		//IL_02d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d9: Expected I4, but got Unknown
		//IL_01ea: Invalid comparison between F4 and I4
		//IL_0208: Expected Obj, but got I4
		//IL_02f1: Expected Obj, but got I4
		//IL_0307: Unknown result type (might be due to invalid IL or missing references)
		//IL_030c: Expected Obj, but got Unknown
		//IL_03a8: Expected Obj, but got I4
		//IL_0378: Expected Obj, but got I4
		float playFootMotionTime = _playFootMotionTime;
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @AC26CF0");
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @AC26CF0");
		nint num = (nint)typeof(System.Math);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v59 @ X0_v4 (Il2CppClass<System.Math>)+E0]");
		object obj = 0;
		float num2;
		if (obj != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"Instruction FRINTM not yet implemented.\"");
			num2 = ((normalizeTimeWithLoop != 2.139095E+09f) ? playFootMotionTime : 2.1474836E+09f);
		}
		else
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"Instruction FRINTM not yet implemented.\"");
			num2 = ((normalizeTimeWithLoop != 2.139095E+09f) ? playFootMotionTime : 2.1474836E+09f);
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"Instruction FRINTM not yet implemented.\"");
		float num3 = ((normalizeTimeWithLoop != 2.139095E+09f) ? normalizeTimeWithLoop : 2.1474836E+09f);
		float num4 = playFootMotionTime + -1f;
		int num6;
		if (num2 == num3)
		{
			float num5 = normalizeTimeWithLoop - playFootMotionTime;
			bool flag = num5 < 0f;
			num6 = (flag ? 1 : 0);
		}
		else
		{
			num6 = 1;
		}
		int num7 = ~num6;
		float num8 = ((~num7 != 0) ? num4 : playFootMotionTime);
		float num9 = normalizeTimeWithLoop + -0.5f;
		float num10 = num8 + -0.5f;
		if (index != AudioParts.FootL)
		{
			num10 = num8;
		}
		if (index != AudioParts.FootL)
		{
			num9 = normalizeTimeWithLoop;
		}
		int num11 = 35467264;
		if (!(num10 < 0f) && !(num10 > 0.1f))
		{
			goto IL_0216;
		}
		if (!(num9 < 0f))
		{
			bool flag2 = num9 < 0.1f;
			bool flag3 = !flag2;
			float num12 = num9 - 0.1f;
			bool flag4 = num12 == 0f;
			bool flag5 = !flag4;
			object obj2 = flag3 & flag5;
			if (obj2 == null)
			{
				goto IL_0216;
			}
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v211 @ X8_v9 (System.Int32)+22C]");
		object obj3 = 0;
		bool flag6 = num10 < 0f;
		float num13 = num9 - (float)obj3;
		bool flag7 = num13 < 0f;
		bool flag8 = num13 == 0f;
		object obj4 = num9 ^ obj3;
		object obj5 = num9 ^ num13;
		object obj6 = obj4 & obj5;
		bool flag9 = (nint)obj6 < 0;
		bool flag10 = flag7 == flag9;
		bool flag11 = !flag8;
		object obj7 = flag10 & flag11;
		int num14 = ((obj7 & flag6) ? 1 : 0);
		goto IL_04da;
		IL_04da:
		AudioInfo[] charaAudioArray = _charaAudioArray;
		object obj8 = (int)index << 4;
		object obj9 = (object)charaAudioArray + obj8;
		object obj10 = obj9 + 44;
		if (num14 != 0)
		{
			AudioInfo audioInfo = charaAudioArray[(int)index];
			if (!audioInfo.IsLoopedMotion)
			{
				obj10 = 1;
				if (index == AudioParts.FootL)
				{
					OnLeftFootCallback();
				}
				else
				{
					OnRightFootCallback();
				}
			}
		}
		else
		{
			obj10 = 0;
		}
		return;
		IL_0216:
		num14 = 1;
		goto IL_04da;
	}

	private void SetAudioDelayTime()
	{
		//IL_0283: Invalid comparison between F4 and I4
		//IL_029d: Invalid comparison between F4 and I4
		//IL_02bb: Expected Obj, but got I4
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Expected Obj, but got Unknown
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Expected Obj, but got Unknown
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Expected Obj, but got Unknown
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Expected Obj, but got Unknown
		//IL_00d1: Expected F4, but got I4
		//IL_00fa: Expected VT, but got F4
		//IL_010b: Invalid comparison between VT and I4
		//IL_0125: Invalid comparison between VT and I4
		//IL_0143: Expected Obj, but got I4
		//IL_01c5: Expected VT, but got F4
		//IL_01ce: Invalid comparison between VT and I4
		//IL_01e8: Invalid comparison between VT and I4
		//IL_0206: Expected Obj, but got I4
		float raceMotionSpeed = _raceMotionSpeed;
		object raceSoundParamData = _raceSoundParamData;
		double num = 1.0 / (double)raceMotionSpeed;
		bool flag = raceMotionSpeed < 0f;
		bool flag2 = !flag;
		bool flag3 = raceMotionSpeed == 0f;
		bool flag4 = !flag3;
		object obj = flag2 & flag4;
		object obj2 = ~obj;
		double num2 = ((obj2 != null) ? 1.0 : num);
		float minInclusive;
		float maxInclusive;
		object obj3;
		object obj4;
		if (raceSoundParamData != null)
		{
			RaceSoundParamData raceSoundParamData2 = _raceSoundParamData;
			minInclusive = raceSoundParamData2._charaAudioRandomRangeMin;
			maxInclusive = raceSoundParamData2._charaAudioRandomRangeMax;
			obj3 = raceSoundParamData2 + 188;
			obj4 = raceSoundParamData2 + 184;
		}
		else
		{
			float[] aUDIO_PARTS_DELAY_TIME = global::RaceModelController.AUDIO_PARTS_DELAY_TIME;
			obj3 = aUDIO_PARTS_DELAY_TIME + 44;
			obj4 = aUDIO_PARTS_DELAY_TIME + 32;
			maxInclusive = 0.2f;
			minInclusive = 0f;
		}
		AudioInfo[] charaAudioArray = _charaAudioArray;
		AudioInfo audioInfo = charaAudioArray[0];
		AudioInfo audioInfo2 = (AudioInfo)audioInfo.DelayTime;
		object obj5 = obj3;
		bool flag5 = audioInfo2 < (object)0;
		bool flag6 = !flag5;
		bool flag7 = audioInfo2 == (AudioInfo)(object)0;
		bool flag8 = !flag7;
		object obj6 = flag6 & flag8;
		if (obj6 == null)
		{
			object obj7 = obj4;
			float num3 = UnityEngine.Random.Range(minInclusive, maxInclusive);
			double num4 = num2 * (double)num3;
			double num5 = (double)obj7 + num4;
			charaAudioArray = _charaAudioArray;
		}
		AudioInfo audioInfo3 = charaAudioArray[3];
		AudioInfo audioInfo4 = (AudioInfo)audioInfo3.DelayTime;
		bool flag9 = audioInfo4 < (object)0;
		bool flag10 = !flag9;
		bool flag11 = audioInfo4 == (AudioInfo)(object)0;
		bool flag12 = !flag11;
		object obj8 = flag10 & flag12;
		if (obj8 == null)
		{
			float num6 = UnityEngine.Random.Range(minInclusive, maxInclusive);
			double num7 = num2 * (double)num6;
			double num8 = (double)obj5 + num7;
		}
	}

	private void OnRightFootCallback()
	{
		SetAudioDelayTime();
		AudioInfo[] charaAudioArray = _charaAudioArray;
		float[] aUDIO_PARTS_DELAY_TIME = global::RaceModelController.AUDIO_PARTS_DELAY_TIME;
		float num = aUDIO_PARTS_DELAY_TIME[2];
	}

	private void OnLeftFootCallback()
	{
		SetAudioDelayTime();
		AudioInfo[] charaAudioArray = _charaAudioArray;
		float[] aUDIO_PARTS_DELAY_TIME = global::RaceModelController.AUDIO_PARTS_DELAY_TIME;
		float num = aUDIO_PARTS_DELAY_TIME[1];
	}

	private void InitFootSmokeComponent()
	{
		//IL_003f: Expected Obj, but got I4
		//IL_006b: Expected VT, but got Obj
		bool isUseFootEffect = RaceQualitySettings.get_IsUseFootEffect();
		if (isUseFootEffect)
		{
			_footSmokeVisible = true;
			FootSmokeColorType footSmokeColorType = ((RaceModelController)isUseFootEffect).GettFootSmokeColorType();
			_footSmokeColorType = footSmokeColorType;
			Func<float> func = () =>
			{
				//IL_0017: Expected I, but got Obj
				//IL_0027: Expected Obj, but got I
				//IL_0037: Expected Obj, but got I
				RacePlayableAnimation raceAnimation = _raceAnimation;
				nint num = (nint)raceAnimation;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v5 @ X8_v1 (Il2CppClass<Gallop.RacePlayableAnimation>)+298]");
				object obj = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v5 @ X8_v1 (Il2CppClass<Gallop.RacePlayableAnimation>)+2A0]");
				object obj2 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v6 @ X2_v1 (should have been resolved before IL gen)");
				/*Error: End of method reached without returning.*/;
			};
			Context context = (Context)func;
			RaceFootSmokeController component = new RaceFootSmokeController(ref context);
			RaceFootSmokeController footSmokeController = ((ModelControllerBehaviour)(object)this).AddModelComponent(component);
			_footSmokeController = footSmokeController;
		}
	}

	private FootSmokeColorType GettFootSmokeColorType()
	{
		RaceInfo raceInfo = RaceManager.<RaceInfo>k__BackingField;
		MasterDataManager instance = Singleton<MasterDataManager>._instance;
		MasterRaceTrack masterRaceTrack = instance.<masterRaceTrack>k__BackingField;
		int raceTrackId = raceInfo.get_RaceTrackId();
		RaceTrack raceTrack = masterRaceTrack.Get(raceTrackId);
		if (raceTrack != null)
		{
			int footsmokeColorType = raceTrack.FootsmokeColorType;
			if (footsmokeColorType == 2)
			{
				Time time = raceInfo.<Time>k__BackingField;
				if (time == Time.Night)
				{
					return (FootSmokeColorType)2;
				}
				return (FootSmokeColorType)1;
			}
		}
		return (FootSmokeColorType)1;
	}

	public void PauseFootSmoke()
	{
		((Gallop.Model.Component.FootSmokeController)(object)_footSmokeController)?.Pause();
	}

	public void ResumeFootSmoke()
	{
		((Gallop.Model.Component.FootSmokeController)(object)_footSmokeController)?.Resume();
	}

	public void ResetFootSmoke()
	{
		((Gallop.Model.Component.FootSmokeController)(object)_footSmokeController)?.ResetParticle();
	}

	public void VisibleFootSmoke()
	{
		RaceFootSmokeController footSmokeController = _footSmokeController;
		if (footSmokeController != null)
		{
			LayerIndex static_ = global::RaceModelController.static_8;
			footSmokeController.SetLayer(static_);
		}
	}

	public void InVisibleFootSmoke()
	{
		RaceFootSmokeController footSmokeController = _footSmokeController;
		if (footSmokeController != null)
		{
			LayerIndex static_c = global::RaceModelController.static_c;
			footSmokeController.SetLayer(static_c);
		}
	}

	public void SetupDrawInMaskFootSmoke(int stencilId, CompareFunction stencilComp, StencilOp stencilOp)
	{
		//IL_004c: Expected VT, but got I4
		//IL_004c: Expected VT, but got I4
		//IL_004c: Expected VT, but got I4
		RaceFootSmokeController footSmokeController = _footSmokeController;
		if (footSmokeController != null)
		{
			int? num = stencilId;
			CompareFunction? compareFunction = stencilComp;
			StencilOp? stencilOp2 = stencilOp;
			footSmokeController.SetupDrawInMask((int?)(object)0, (CompareFunction?)(object)0, (StencilOp?)(object)0);
		}
	}

	public void ResetDrawInMaskFootSmoke()
	{
		_footSmokeController?.ResetDrawInMask();
	}

	public void SetFootSmokeSpeed(float speed)
	{
		((Gallop.Model.Component.FootSmokeController)(object)_footSmokeController)?.SetSpeed(speed);
	}

	public void SetFootSmokeSyncVisibleAndRenderer(bool isSync)
	{
		_footSmokeController?.SetSyncVisibleAndRenderer(isSync);
	}

	private void InitBreathSmokeComponent()
	{
		if (!RaceQualitySettings.get_IsUseRichFootEffect())
		{
			return;
		}
		RaceInfo raceInfo = RaceManager.<RaceInfo>k__BackingField;
		BgSeason bgSeason = raceInfo.<Season>k__BackingField;
		if (bgSeason == BgSeason.Winter)
		{
			Weather weather = raceInfo.<Weather>k__BackingField;
			if (weather == (Weather)4)
			{
				BreathSmokeController component = new BreathSmokeController();
				BreathSmokeController breathSmokeController = ((ModelControllerBehaviour)(object)this).AddModelComponent(component);
				_breathSmokeController = breathSmokeController;
			}
		}
	}

	public void PauseBreathSmoke()
	{
		_breathSmokeController?.Pause();
	}

	public void ResumeBreathSmoke()
	{
		_breathSmokeController?.Resume();
	}

	public void SetBreathSmokeSpeed(float speed)
	{
		_breathSmokeController?.SetSpeed(speed);
	}

	public void PlayBreathSmoke(EffectType effectType)
	{
		_breathSmokeController?.Play((EffectType)effectType);
	}

	private void SetVisibleBreathSmoke(bool isVisible)
	{
		//IL_003a: Expected I, but got Obj
		BreathSmokeController breathSmokeController = _breathSmokeController;
		if (breathSmokeController != null)
		{
			nint num = (nint)typeof(global::RaceModelController);
			bool flag = !isVisible;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v49 @ X8_v4 (Il2CppClass<RaceModelController>)+B8]");
			nint num2 = 0;
			if (!flag)
			{
				int num3 = 8;
			}
			else
			{
				int num3 = 12;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v57 @ X8_v5 (Il2CppStaticFields<RaceModelController>)+v80 @ X9_v2 (System.Int32)]");
			LayerIndex layer = (LayerIndex)0;
			breathSmokeController.SetLayer(layer);
		}
	}

	[SpecialName]
	public bool get_IsPause()
	{
		return _isPause;
	}

	[SpecialName]
	private void set_IsPause(bool value)
	{
		_isPause = value;
	}

	public virtual void Pause()
	{
		//IL_0010: Expected Obj, but got I
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ X0 (Gallop.RaceModelController)+348]");
		object obj = 0;
		if (obj != null)
		{
			((ModelController)(object)this).SetSkipUpdatePre(true);
		}
		((Gallop.Model.Component.FootSmokeController)(object)_footSmokeController)?.Pause();
		PauseFacial();
		((ModelControllerBehaviour)(object)this).PauseComponent(true);
		((ModelController)(object)this).PauseEyeHighlightAnimation();
		_charaColorEffectPause?.Pause(isWithChildren: true);
		_breathSmokeController?.Pause();
		_isPause = true;
	}

	public virtual void Resume()
	{
		//IL_0010: Expected Obj, but got I
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ X0 (Gallop.RaceModelController)+348]");
		object obj = 0;
		if (obj != null)
		{
			((ModelController)(object)this).SetSkipUpdatePre(false);
		}
		((Gallop.Model.Component.FootSmokeController)(object)_footSmokeController)?.Resume();
		ResumeFacial();
		((ModelControllerBehaviour)(object)this).PauseComponent(false);
		((ModelController)(object)this).ResumeEyeHighlightAnimation();
		_charaColorEffectPause?.Resume();
		_breathSmokeController?.Resume();
		_isPause = false;
	}

	private void PauseFacial()
	{
		//IL_0010: Expected Obj, but got I
		//IL_003d: Expected Obj, but got I
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ X0 (Gallop.RaceModelController)+388]");
		object obj = 0;
		if (obj != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ X0 (Gallop.RaceModelController)+390]");
			DrivenKeyComponent drivenKeyComponent = (DrivenKeyComponent)0;
			drivenKeyComponent.Pause();
		}
	}

	private void ResumeFacial()
	{
		//IL_0010: Expected Obj, but got I
		//IL_003d: Expected Obj, but got I
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ X0 (Gallop.RaceModelController)+388]");
		object obj = 0;
		if (obj != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ X0 (Gallop.RaceModelController)+390]");
			DrivenKeyComponent drivenKeyComponent = (DrivenKeyComponent)0;
			drivenKeyComponent.Resume();
		}
	}

	[SpecialName]
	public float get_BaseModelHeight()
	{
		//IL_0010: Expected F4, but got I
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ X0 (Gallop.RaceModelController)+624]");
		return 0f;
	}

	public virtual void SetVisible_Cheek(bool isVisible, int cheekIndex, float time, bool isPreviousVisible, int previousCheekIndex)
	{
		//IL_0144: Expected Obj, but got I4
		//IL_016b: Expected Obj, but got I4
		//IL_0068: Expected Obj, but got I4
		bool isUseCheek = RaceQualitySettings.get_IsUseCheek();
		bool flag = !isUseCheek;
		bool flag2 = !flag;
		bool isVisible2 = isVisible;
		if (!flag2)
		{
			RaceManager instance = MonoSingleton<RaceManager>.get_Instance();
			RaceState state = instance.get_State();
			object obj = state - 4;
			bool flag3 = obj == null;
			bool flag4 = !flag3;
			isVisible2 = flag4 & isVisible;
		}
		LODType lodType = _lodType;
		bool flag5 = lodType < LODType.Hide;
		bool flag6 = !flag5;
		object obj2 = lodType - 4;
		bool flag7 = obj2 == null;
		bool flag8 = !flag7;
		object obj3 = flag6 & flag8;
		if (obj3 == null)
		{
			int num = 1 << (int)lodType;
			if ((num & 0x13) != 0)
			{
				((ModelController)(object)this).SetVisible_Cheek(isVisible2, cheekIndex, time, isPreviousVisible, previousCheekIndex);
			}
			else
			{
				((ModelController)(object)this).SetVisible_Cheek(false, cheekIndex, time, isPreviousVisible, previousCheekIndex);
			}
		}
	}

	private void UpdateLevelOfDetail()
	{
		//IL_0032: Expected Obj, but got I4
		//IL_0059: Expected Obj, but got I4
		//IL_0086: Expected Obj, but got I
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Expected I4, but got Unknown
		LODType lodType = _lodType;
		bool flag = lodType < LODType.Hide;
		bool flag2 = !flag;
		object obj = lodType - 4;
		bool flag3 = obj == null;
		bool flag4 = !flag3;
		object obj2 = flag2 & flag4;
		if (obj2 == null)
		{
			int num = 37445632 + 2132;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v20 @ X9_v2 (System.Int32)+v6 @ X8_v1 (Gallop.LODType)]");
			object obj3 = 0;
			object obj4 = obj3 << 2;
			int num2 = 140047236 + obj4;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v24 @ X10_v2 (System.Int32) (should have been resolved before IL gen)");
		}
	}

	private void OnShaderFromGraphicSettingsRace()
	{
		//IL_0024: Expected Obj, but got I
		//IL_025e: Expected Obj, but got I4
		//IL_0285: Expected Obj, but got I4
		//IL_0065: Expected I, but got Obj
		//IL_0075: Expected Obj, but got I
		//IL_00b3: Expected Obj, but got I
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Expected I4, but got Unknown
		//IL_01bb: Expected Obj, but got I
		LODType prevLodType = _prevLodType;
		LODType lodType = _lodType;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ X0 (Gallop.RaceModelController)+614]");
		object obj = 0;
		if (prevLodType != lodType)
		{
			if (prevLodType == LODType.Hide)
			{
				nint num = (nint)this;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v66 @ X8_v13 (Il2CppClass<Gallop.RaceModelController>)+1A0]");
				object obj2 = 0;
				SetVisible(visible: true, force: false);
				lodType = _lodType;
			}
			Shader[] normalShaders = _normalShaders;
			bool flag = lodType < LODType.Low;
			bool flag2 = !flag;
			object obj3 = lodType - 3;
			bool flag3 = obj3 == null;
			bool flag4 = !flag3;
			object obj4 = flag2 & flag4;
			if (obj4 == null)
			{
				int num2 = 37445632 + 2137;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v104 @ X9_v5 (System.Int32)+v90 @ X8_v10 (Gallop.LODType)]");
				object obj5 = 0;
				object obj6 = obj5 << 2;
				int num3 = 140048072 + obj6;
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v108 @ X10_v2 (System.Int32) (should have been resolved before IL gen)");
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ X0 (Gallop.RaceModelController)+614]");
			ShaderType shaderType = ShaderType.Unlit;
			((ModelController)(object)this).SetShader(shaderType, normalShaders);
			UpdateLevelOfDetail();
			LODType lodType2 = _lodType;
			_prevLodType = lodType2;
		}
		if (_isLightProbe)
		{
			LightProbeController lightProbeController = _lightProbeController;
			lightProbeController.DoUpdate();
			UpdateMaterialFromLightProbe();
		}
		((ModelController)(object)this).UpdateMaterialPropertyBlockRim();
		((ModelController)(object)this).UpdateMaterialPropertyBlockToonColor();
		((ModelController)(object)this).UpdateMaterialPropertyBlockOutline();
		if (_isSweat && _isSweatCalc && !_isStoryRaceModel)
		{
			GallopSweatController sweatController = _sweatController;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ X0 (Gallop.RaceModelController)+614]");
			object obj7 = 0;
			bool isSweatEnable = _isSweatEnable;
			object obj8 = obj7 - obj;
			bool flag5 = obj8 == null;
			bool forceUpdate = !flag5;
			sweatController.UpdateLocatorFromMoveDistanceCalc(forceUpdate, isSweatEnable);
		}
		((ModelController)(object)this).ReflectMaterialPropertyToRenderer();
	}

	public virtual void SetShaderFromGraphisSettings()
	{
		OnShaderFromGraphicSettingsRace();
	}

	public void OnChangeGroundType(GameObject[] footEffectPrefabArray, GroundType groundType)
	{
		CreateFootSmokeEffect(footEffectPrefabArray, groundType);
	}

	public void OnChangeCorner(int corner)
	{
		if (corner >= 1 && _isSweat && !_sweatExternalControlMode)
		{
			_isSweatCalc = true;
		}
	}

	public virtual void SetVisible(bool visible, bool force)
	{
		//IL_0198: Expected Obj, but got I
		//IL_01dc: Expected I, but got Obj
		bool visible2 = ((ModelController)(object)this).GetVisible();
		bool force2 = default;
		((ModelController)(object)this).SetVisible(visible, force2);
		bool visible3 = ((ModelController)(object)this).GetVisible();
		if (visible2 != visible3)
		{
			RaceFootSmokeController footSmokeController = _footSmokeController;
			if (footSmokeController != null)
			{
				int isVisible;
				if (visible)
				{
					bool footSmokeVisible = _footSmokeVisible;
					bool flag = !footSmokeVisible;
					bool flag2 = !flag;
					isVisible = (flag2 ? 1 : 0);
				}
				else
				{
					isVisible = 0;
				}
				nint num = (nint)footSmokeController;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v109 @ X8_v10 (Il2CppClass<Gallop.Model.Component.RaceFootSmokeController>)+430]");
				force2 = false;
				footSmokeController.set_IsVisible((byte)isVisible != 0);
			}
			_raceShadowController?.set_IsVisible(visible);
			_breathSmokeController?.set_IsVisible(visible);
			if (!visible)
			{
				RacePlayableAnimation raceAnimation = _raceAnimation;
				raceAnimation.RemoveAddMotion();
			}
			SetVisibleCharaColorEffect(visible);
		}
		if (!_mayuVisible)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ X0 (Gallop.RaceModelController)+E8]");
			CharaPartsHolder charaPartsHolder = (CharaPartsHolder)0;
			charaPartsHolder.set_IsMayuVisible(value: false);
		}
	}

	public void SetDynamicCameraTarget(bool isOn)
	{
		//IL_0018: Expected Obj, but got I4
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Expected I4, but got Unknown
		_isDynamicCameraTarget = isOn;
		object obj = (isOn ? 1 : 0) ^ 1;
		bool flag = (byte)(obj & 1) != 0;
		SetHeadAndHairVisible(flag);
		_raceShadowController?.SetEnableShadow(flag);
	}

	public void SetHeadAndHairVisible(bool visible)
	{
		//IL_0010: Expected Obj, but got I
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ X0 (Gallop.RaceModelController)+80]");
		Gallop.Model.Component.RendererHolder rendererHolder = (Gallop.Model.Component.RendererHolder)0;
		rendererHolder.SetVisible(PartsType.Ear, visible);
		SetVisibleBreathSmoke(visible);
	}

	public void SetStencilMaskEffect(int? stencilId, CompareFunction? stencilComp, StencilOp? stencilOp)
	{
		//IL_0114: Expected Obj, but got I
		//IL_015b: Expected Obj, but got I
		_footSmokeController?.SetupDrawInMask(stencilId, stencilComp, stencilOp);
		_raceShadowController?.SetupDrawInMask(stencilId, stencilComp, stencilOp);
		_breathSmokeController?.SetDrawInMask(stencilId, stencilComp, stencilOp);
		_sweatController?.SetStencilForMultiCamera(stencilId, stencilComp, stencilOp);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ X0 (Gallop.RaceModelController)+3F0]");
		((TearController)(object)0)?.SetupDrawInMask(stencilId, stencilComp, stencilOp);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ X0 (Gallop.RaceModelController)+98]");
		((CheekController)(object)0)?.SetupDrawInMask(stencilId, stencilComp, stencilOp);
	}

	public void ResetStencilEffect()
	{
		//IL_00e4: Expected Obj, but got I
		//IL_011f: Expected Obj, but got I
		_footSmokeController?.ResetDrawInMask();
		_raceShadowController?.ResetDrawInMask();
		_breathSmokeController?.ResetDrawInMask();
		_sweatController?.ResetStencil();
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ X0 (Gallop.RaceModelController)+3F0]");
		((TearController)(object)0)?.ResetDrawInMask();
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ X0 (Gallop.RaceModelController)+98]");
		((CheekController)(object)0)?.ResetDrawInMask();
	}

	public void ResetStencilEffect(PropertyId propertyId)
	{
		//IL_00f4: Expected Obj, but got I
		//IL_0133: Expected Obj, but got I
		_footSmokeController?.ResetDrawInMask(propertyId);
		_raceShadowController?.ResetDrawInMask(propertyId);
		_breathSmokeController?.ResetDrawInMask(propertyId);
		_sweatController?.ResetStencil(propertyId);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ X0 (Gallop.RaceModelController)+3F0]");
		((TearController)(object)0)?.ResetDrawInMask(propertyId);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ X0 (Gallop.RaceModelController)+98]");
		((CheekController)(object)0)?.ResetDrawInMask(propertyId);
	}

	public void SetShadowColor(GroundType groundType)
	{
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Expected Obj, but got Unknown
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Expected Obj, but got Unknown
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Expected Obj, but got Unknown
		//IL_00a3: Expected VT, but got Obj
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Expected Obj, but got Unknown
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Expected Obj, but got Unknown
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Expected Obj, but got Unknown
		Gallop.Model.Component.RaceShadowController raceShadowController = _raceShadowController;
		object obj;
		object obj2;
		object obj3;
		if (groundType == GroundType.Turf)
		{
			obj = this + 1812;
			obj2 = this + 1800;
			obj3 = this + 1804;
		}
		else
		{
			obj = this + 1828;
			obj2 = this + 1816;
			obj3 = this + 1820;
		}
		Color color = (Color)obj2;
		object obj4 = obj3;
		object obj5 = obj;
		raceShadowController.<DefaultColor>k__BackingField = color;
		Gallop.Model.Component.RaceShadowController raceShadowController2 = _raceShadowController;
		Color color2 = raceShadowController2.<DefaultColor>k__BackingField;
		((ShadowController)raceShadowController2)._color = color2;
	}

	public void CreateFootSmokeEffect(GameObject[] footEffectPrefabArray, GroundType groundType)
	{
		//IL_004a: Expected I, but got Obj
		//IL_005a: Expected Obj, but got I
		//IL_006a: Expected Obj, but got I
		_groundType = groundType;
		GameObject footEffectPrefab = RaceFootSmokeController.GetFootEffectPrefab(footEffectPrefabArray, (GroundType)groundType);
		RaceFootSmokeController footSmokeController = _footSmokeController;
		if (footSmokeController != null)
		{
			nint num = (nint)footSmokeController;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v14 @ X9_v1 (Il2CppClass<Gallop.Model.Component.RaceFootSmokeController>)+438]");
			object obj = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v14 @ X9_v1 (Il2CppClass<Gallop.Model.Component.RaceFootSmokeController>)+440]");
			object obj2 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v17 @ X3_v1 (should have been resolved before IL gen)");
		}
	}

	public void CreateBreathSmokeEffect(GameObject[] breathEffectPrefabArray)
	{
		BreathSmokeController breathSmokeController = _breathSmokeController;
		if (breathSmokeController != null)
		{
			Transform mouthTrans = <MouthTrans>k__BackingField;
			breathSmokeController.CreateBreathSmokeEffect(breathEffectPrefabArray, mouthTrans);
		}
	}

	public void ReflectEnvColor(GroundType groundType)
	{
		SetShadowColor(groundType);
		FootSmokeColorType footSmokeColorType = _footSmokeColorType;
		if (footSmokeColorType == (FootSmokeColorType)1)
		{
			Gallop.Model.Component.FootSmokeController footSmokeController = (Gallop.Model.Component.FootSmokeController)(object)_footSmokeController;
			if (footSmokeController != null)
			{
				Color backgroundLightColor = _backgroundLightColor;
				footSmokeController.SetProbeColor(backgroundLightColor);
			}
		}
	}

	public void SetPlayFacialMotionType(FacialMotionType type)
	{
		_playFacialMotionType = type;
	}

	public FacialMotionType GetCurrentPlayFacialMotionType()
	{
		return _playFacialMotionType;
	}

	public void ChangePlayFacialMotion(FacialMotionType type)
	{
		FacialMotionType playFacialMotionType = _playFacialMotionType;
		if (playFacialMotionType != type)
		{
			FacialDrivenKeyID currentFacialAnimId = _currentFacialAnimId;
			_playFacialMotionType = type;
			bool flag = PlayFacialAnimation(currentFacialAnimId, 0f);
		}
	}

	public FacialDrivenKeyID GetFacialAnimationId()
	{
		return _currentFacialAnimId;
	}

	public bool PlayFacialAnimation(FacialDrivenKeyID animationId, float normalizedTime)
	{
		//IL_0073: Expected Obj, but got I4
		//IL_0044: Expected I, but got Obj
		//IL_00dd: Expected Obj, but got I
		//IL_0203: Expected Obj, but got I
		//IL_015b: Expected I, but got Obj
		//IL_045f: Expected Obj, but got I4
		//IL_048f: Expected Obj, but got I4
		//IL_010a: Expected Obj, but got I
		//IL_0571: Expected I4, but got I8
		//IL_017f: Expected Obj, but got I
		//IL_0196: Unknown result type (might be due to invalid IL or missing references)
		//IL_019b: Expected I4, but got Unknown
		//IL_0279: Expected I4, but got Obj
		//IL_0345: Expected Obj, but got I
		//IL_0310: Expected Obj, but got I
		//IL_0367: Expected Obj, but got I4
		//IL_04c8: Expected Obj, but got I4
		//IL_04d8: Expected Obj, but got I
		//IL_03b8: Expected Obj, but got I
		//IL_03e5: Expected Obj, but got I
		bool result;
		if (MonoSingleton<RaceCameraManager>.HasInstance())
		{
			RaceCameraManager instance = MonoSingleton<RaceCameraManager>.get_Instance();
			bool flag = instance.IsPlayingEventCamera(forceSetting: false);
			bool flag2 = !flag;
			bool flag3 = !flag2;
			nint num = unchecked((nint)null);
			result = false;
			if (flag3)
			{
				goto IL_0432;
			}
		}
		FacialMotionType playFacialMotionType = _playFacialMotionType;
		object obj = animationId - 6;
		bool flag4 = (nint)obj < 4;
		bool flag5 = !flag4;
		_currentFacialAnimId = animationId;
		if (flag5 && playFacialMotionType != FacialMotionType.DrivenKeyAnimation)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ X0 (Gallop.RaceModelController)+388]");
			object obj2 = 0;
			if (obj2 != null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ X0 (Gallop.RaceModelController)+390]");
				DrivenKeyComponent drivenKeyComponent = (DrivenKeyComponent)0;
				bool isPlayingAnim = drivenKeyComponent._isPlayingAnim;
				drivenKeyComponent._onEndAnimationAction = null;
				if (isPlayingAnim)
				{
					drivenKeyComponent.Stop();
				}
			}
			nint num2 = (nint)typeof(FaceType);
			bool flag6 = animationId < FacialDrivenKeyID.Sweat;
			bool flag7 = !flag6;
			object obj3 = animationId - 5;
			bool flag8 = obj3 == null;
			FaceType faceType = FaceType.Base;
			bool flag9 = !flag8;
			object obj4 = flag7 & flag9;
			if (obj4 != null)
			{
				((ModelController)(object)this).SetFace(faceType, 1f, (FaceGroupSet)(-1), 0.1f, false, false, false);
				((ModelController)(object)this).SetEar(EarType.Base, 1f, 0.1f, false, false, false);
				goto IL_04a2;
			}
			int num3 = 37445632 + 2126;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v422 @ X10_v14 (System.Int32)+animationId @ X1 (FacialDrivenKeyID)]");
			object obj5 = 0;
			object obj6 = obj5 << 2;
			int num4 = 140040968 + obj6;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v419 @ X11_v2 (System.Int32) (should have been resolved before IL gen)");
		}
		DrivenKeyAnimation[] raceFacialDrivenKeyClips = _raceFacialDrivenKeyClips;
		int num6;
		if (raceFacialDrivenKeyClips != null)
		{
			DrivenKeyAnimation[] raceEarDrivenKeyClips = _raceEarDrivenKeyClips;
			if (raceEarDrivenKeyClips != null)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ X0 (Gallop.RaceModelController)+388]");
				object obj7 = 0;
				if (obj7 != null)
				{
					int num5;
					if (animationId > FacialDrivenKeyID.WarmingUp)
					{
						num5 = 0;
					}
					else
					{
						num5 = (int)raceFacialDrivenKeyClips[(int)animationId];
						object x = raceEarDrivenKeyClips[(int)animationId];
						if (x != null)
						{
							DrivenKeyAnimation[] raceEarDrivenKeyClips2 = _raceEarDrivenKeyClips;
							DrivenKeyAnimation drivenKeyAnim = raceEarDrivenKeyClips2[(int)animationId];
							((ModelController)(object)this).PlayEarDrivenKey(drivenKeyAnim, 0f, normalizedTime, false);
						}
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ X0 (Gallop.RaceModelController)+388]");
						object obj8 = 0;
						bool flag10 = obj8 == null;
						num6 = num5;
						if (flag10)
						{
							goto IL_035d;
						}
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ X0 (Gallop.RaceModelController)+390]");
					object obj9 = 0;
					_ = 0;
					num6 = num5;
					goto IL_035d;
				}
			}
		}
		result = false;
		goto IL_0432;
		IL_035d:
		if (num6 != null)
		{
			if (animationId == FacialDrivenKeyID.Sweat)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ X0 (Gallop.RaceModelController)+388]");
				object obj10 = 0;
				if (obj10 != null)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ X0 (Gallop.RaceModelController)+390]");
					object obj11 = 0;
					Action<ModelControllerBehaviour> static_ = <>c.static_8;
					if (static_ == null)
					{
						object obj12 = <>c.<>9;
						static_ = (<>c.static_8 = ((<>c)obj12).<PlayFacialAnimation>b__353_0);
					}
				}
			}
			((ModelController)(object)this).PlayDrivenKey((DrivenKeyAnimation)num6, normalizedTime, 0f, true);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ X0 (Gallop.RaceModelController)+390]");
			DrivenKeyComponent drivenKeyComponent2 = (DrivenKeyComponent)0;
			drivenKeyComponent2.UpdateAnimator(0f);
		}
		goto IL_04a2;
		IL_04a2:
		result = true;
		goto IL_0432;
		IL_0432:
		return result;
	}

	private static bool Is1stFavorite(int popularity)
	{
		return popularity == 0;
	}

	private static bool Is2ndFavorite(int popularity)
	{
		int num = popularity - 1;
		return num == 0;
	}

	private static bool IsBoss(RaceNpcType npcType)
	{
		//IL_000e: Expected Obj, but got I4
		object obj = npcType - 3;
		return obj == null;
	}

	private static int GetOverRunFinishOrderCategoryFacial(int charaId, int finishOrder, bool isStoryRace, bool isPlayer)
	{
		if (isStoryRace && !isPlayer)
		{
			return 2;
		}
		if (TryGetDisableOverRunWinnerMotion(charaId, finishOrder, out var category))
		{
			return (int)category;
		}
		return (int)GetOverRunFinishOrderCategory(charaId, finishOrder);
	}

	private static int GetOverRunFinishOrderCategoryMotion(EditableCharacterBuildInfo buildInfo, bool isStoryRace)
	{
		//IL_00b8: Expected Obj, but got I4
		int result;
		if (buildInfo != null)
		{
			if (!buildInfo._isPlayer)
			{
				bool flag = !isStoryRace;
				bool flag2 = !flag;
				result = 2;
				if (flag2)
				{
					goto IL_011b;
				}
			}
			int finishOrder = buildInfo.<FinishOrder>k__BackingField;
			int charaId = ((CharacterBuildInfo)buildInfo)._charaId;
			OverRunFinishOrderCategory overRunFinishOrderCategory = GetOverRunFinishOrderCategory(charaId, finishOrder);
			object obj = overRunFinishOrderCategory - 2;
			result = ((obj == null) ? 2 : (2 + 1));
		}
		else
		{
			result = 2;
		}
		goto IL_011b;
		IL_011b:
		return result;
	}

	private static int GetOverRunFinishOrderCategoryMotion(int charaId, int finishOrder, bool isStoryRace, bool isPlayer)
	{
		//IL_006a: Expected Obj, but got I4
		if (isStoryRace && !isPlayer)
		{
			return 2;
		}
		OverRunFinishOrderCategory overRunFinishOrderCategory = GetOverRunFinishOrderCategory(charaId, finishOrder);
		object obj = overRunFinishOrderCategory - 2;
		if (obj != null)
		{
			return 2 + 1;
		}
		return 2;
	}

	public static OverRunFinishOrderCategory GetOverRunFinishOrderCategory(int charaId, int finishOrder)
	{
		//IL_00a2: Expected Obj, but got I4
		//IL_00cf: Expected Obj, but got I
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Expected I4, but got Unknown
		int overRunPattern = GetOverRunPattern(charaId);
		MasterDataManager instance = Singleton<MasterDataManager>._instance;
		MasterRaceOverrunPattern masterRaceOverrunPattern = instance.<masterRaceOverrunPattern>k__BackingField;
		RaceOverrunPattern raceOverrunPattern = masterRaceOverrunPattern.Get(overRunPattern);
		if (raceOverrunPattern != null)
		{
			bool flag = finishOrder < 4;
			bool flag2 = !flag;
			int num = finishOrder - 4;
			bool flag3 = num == 0;
			bool flag4 = !flag3;
			object obj = flag2 & flag4;
			if (obj != null)
			{
				return (OverRunFinishOrderCategory)raceOverrunPattern.FinishOrderLoseType;
			}
			int num2 = 37445632 + 2141;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v126 @ X9_v3 (System.Int32)+finishOrder @ X1 (System.Int32)]");
			object obj2 = 0;
			object obj3 = obj2 << 2;
			int num3 = 140050696 + obj3;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v85 @ X10_v2 (System.Int32) (should have been resolved before IL gen)");
		}
		return OverRunFinishOrderCategory.Best;
	}

	private static bool TryGetDisableOverRunWinnerMotion(int charaId, int finishOrder, out OverRunFinishOrderCategory category)
	{
		//IL_01b4: Expected VT, but got Obj
		category.value__ = 4;
		if (finishOrder == 0)
		{
			IReadOnlyCollection<DisableWinnerOverRunMotionCondition> self;
			if (MonoSingleton<RaceManager>.HasInstance())
			{
				RaceManager instance = MonoSingleton<RaceManager>.get_Instance();
				RaceLoaderManager raceLoaderManager = instance.<RaceLoader>k__BackingField;
				RaceParamDefine raceParamDefine = raceLoaderManager.get_RaceParamDefine();
				DisableWinnerOverRunMotionCondition[] disableWinnerOverRunMotionConditionArray = raceParamDefine.DisableWinnerOverRunMotionConditionArray;
				self = disableWinnerOverRunMotionConditionArray;
			}
			else
			{
				self = null;
			}
			if (!CollectionExtensions.IsNullOrEmpty(self))
			{
				WorkDataManager instance2 = Singleton<WorkDataManager>._instance;
				WorkSingleModeData workSingleModeData = instance2.<SingleMode>k__BackingField;
				MasterDataManager instance3 = Singleton<MasterDataManager>._instance;
				MasterSingleModeRaceUniqueCondition masterSingleModeRaceUniqueCondition = instance3.<masterSingleModeRaceUniqueCondition>k__BackingField;
				List<SingleModeRaceUniqueCondition> listWithCharaIdOrderByIdAsc = masterSingleModeRaceUniqueCondition.GetListWithCharaIdOrderByIdAsc(charaId);
				MasterDataManager instance4 = Singleton<MasterDataManager>._instance;
				int size = listWithCharaIdOrderByIdAsc._size;
				if (size >= 1)
				{
					MasterSingleModeScenario masterSingleModeScenario = instance4.<masterSingleModeScenario>k__BackingField;
					int finishOrder2 = default;
					finishOrder2.m_value = finishOrder2.m_value;
					int num = 0;
					object obj = default;
					bool flag7;
					do
					{
						SingleModeRaceUniqueCondition singleModeRaceUniqueCondition = listWithCharaIdOrderByIdAsc.get_Item(num);
						RaceInfo raceInfo = RaceManager.<RaceInfo>k__BackingField;
						int num2 = raceInfo.<SingleRaceProgramId>k__BackingField;
						int raceProgramId = singleModeRaceUniqueCondition.RaceProgramId;
						bool flag = num2 != raceProgramId;
						finishOrder2.m_value = finishOrder2.m_value;
						if (!flag)
						{
							Type typeFromHandle = System.Type.GetTypeFromHandle((RuntimeTypeHandle)typeof(OverRunFinishOrderCategory));
							finishOrder2 = singleModeRaceUniqueCondition.FinishOrder0;
							Cpp2ILHelpers.NoteDecompilerIssue("Method not found @46E5B74");
							bool flag2 = Enum.IsDefined(typeFromHandle, obj);
							bool flag3 = !flag2;
							finishOrder2.m_value = finishOrder2;
							if (!flag3)
							{
								ScenarioId scenarioId = workSingleModeData.GetScenarioId();
								SingleModeYearMonthAndHalf currentYearMonthAndHalf = workSingleModeData.GetCurrentYearMonthAndHalf();
								SingleModeScenario singleModeScenario = masterSingleModeScenario.Get((int)scenarioId);
								bool needChangeCharaProgram = singleModeScenario.get_NeedChangeCharaProgram();
								bool flag4 = !needChangeCharaProgram;
								bool flag5 = !flag4;
								finishOrder2.m_value = finishOrder2;
								if (!flag5)
								{
									DegreeType degreeType = currentYearMonthAndHalf.<Year>k__BackingField;
									int year = singleModeRaceUniqueCondition.Year;
									bool flag6 = degreeType == (DegreeType)year;
									finishOrder2.m_value = finishOrder2;
									if (flag6)
									{
										int finishOrder3 = singleModeRaceUniqueCondition.FinishOrder0;
										category.value__ = finishOrder3;
										return true;
									}
								}
							}
						}
						int size2 = listWithCharaIdOrderByIdAsc._size;
						num++;
						flag7 = num < size2;
						finishOrder2.m_value = finishOrder2.m_value;
					}
					while (flag7);
				}
			}
		}
		return false;
	}

	private static int GetOverRunPattern(int charaId)
	{
		MasterDataManager instance = Singleton<MasterDataManager>._instance;
		MasterCharaType masterCharaType = instance.<masterCharaType>k__BackingField;
		CharaType charaType = masterCharaType.Get(charaId, 1, 3, 0);
		bool flag = charaType == null;
		int result = 1;
		if (!flag)
		{
			result = charaType.Value;
		}
		return result;
	}

	public void SetEnableTailCySpring(bool enable)
	{
		CySpringRootBone[] tailSpringChache = _tailSpringChache;
		if (tailSpringChache != null && tailSpringChache.Length != 0)
		{
			CySpringRootBone cySpringRootBone = tailSpringChache[0];
			cySpringRootBone.SetRootShouldReflectCalcResult(enable);
		}
	}

	public void SetEnableBodyCySpring(bool enable)
	{
		//IL_0010: Expected Obj, but got I
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ X0 (Gallop.RaceModelController)+330]");
		CySpringController cySpringController = (CySpringController)0;
		cySpringController.SetEnableCySpringBone(enable, (Parts)1);
	}

	public void SetSkirtExpressionSpesialBone(bool isEnable)
	{
		//IL_0010: Expected Obj, but got I
		//IL_003d: Expected Obj, but got I
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ X0 (Gallop.RaceModelController)+4A8]");
		object obj = 0;
		if (obj != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ X0 (Gallop.RaceModelController)+4A0]");
			SkirtController skirtController = (SkirtController)0;
			skirtController.SetSkirtExpressionBoneForRaceRun(isEnable);
		}
	}

	private void InitLightProbeComponent()
	{
		//IL_0023: Expected Obj, but got I
		GameObject gameObject = ((Component)(object)this).get_gameObject();
		object obj = gameObject.AddComponent<LightProbeController>();
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ X0 (Gallop.RaceModelController)+188]");
		Component component = (Component)0;
		_lightProbeController = (LightProbeController)obj;
		_isLightProbe = true;
		GameObject gameObject2 = component.get_gameObject();
		((LightProbeController)obj).set_LightProbeTarget(gameObject2);
	}

	private void UpdateMaterialFromLightProbe()
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Expected Obj, but got Unknown
		//IL_00a1: Expected Obj, but got I
		//IL_00b1: Expected Obj, but got I
		//IL_00ba: Invalid comparison between F4 and I4
		//IL_0046: Expected Obj, but got I
		//IL_0056: Expected Obj, but got I
		//IL_0070: Expected VT, but got Obj
		//IL_0186: Expected Obj, but got I
		//IL_01c7: Expected VT, but got Obj
		bool flag = <IsIgnoreLightProbe>k__BackingField;
		object obj = this + 1032;
		Color color;
		if (flag)
		{
			object obj2 = obj;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v15 @ X20_v1+10]");
			object obj3 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v15 @ X20_v1+84]");
			object obj4 = 0;
			object obj5 = obj2 + obj3;
			color = (Color)(obj4 * obj5);
		}
		else
		{
			LightProbeController lightProbeController = _lightProbeController;
			Color lightColor = lightProbeController.get_LightColor();
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v15 @ X20_v1+320]");
			object obj6 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v15 @ X20_v1+84]");
			object obj7 = 0;
			float num = default;
			bool flag2 = num < 0f;
			float num2 = System.Math.Min(num, 1f);
			if (!flag2)
			{
			}
			object obj8 = obj;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v15 @ X20_v1+10]");
			object obj9 = 0;
			object obj10 = obj7 - obj6;
			object obj12 = default;
			object obj11 = obj10 * obj12;
			object obj13 = obj6 + obj11;
			object obj14 = obj13 * obj8;
			color = (Color)(obj14 + obj9);
		}
		((ModelController)(object)this).UpdateMaterialPropertyBlockLightProbeColor(color);
		FootSmokeColorType footSmokeColorType = _footSmokeColorType;
		if (footSmokeColorType == (FootSmokeColorType)2)
		{
			((Gallop.Model.Component.FootSmokeController)(object)_footSmokeController)?.SetProbeColor(color);
		}
	}

	public void UpdateMotion(float deltaTime)
	{
		//IL_0039: Expected I4, but got F4
		PlayableAnimator raceAnimation = _raceAnimation;
		bool isPause = _isPause;
		float raceMotionSpeed = _raceMotionSpeed;
		int num = ((!isPause) ? ((int)deltaTime) : 0);
		float deltaTime2 = raceMotionSpeed * (float)num;
		raceAnimation.UpdateMotion(deltaTime2);
	}

	public virtual void AlterLateUpdatePost()
	{
		if ((((ModelController)(object)this).GetVisible() || _isUpdateInvisible) && (!_isPause || _isStoryRaceModel))
		{
			((ModelController)(object)this).AlterLateUpdatePost();
			if (_isDelayDisableEyeTraceController)
			{
				Gallop.Model.Component.EyeTraceController eyeTraceController = _eyeTraceController;
				eyeTraceController._isValid = false;
				_isDelayDisableEyeTraceController = false;
			}
			UpdatePrefabAttach();
			UpdateEyeReflection();
			UpdateFaceShadow();
		}
		else
		{
			((ModelController)(object)this).WaitJobAll();
		}
	}

	private void UpdateEyeReflection()
	{
		//IL_0202: Expected Obj, but got I
		//IL_021c: Expected Obj, but got I
		//IL_022c: Expected Obj, but got I
		//IL_0241: Unknown result type (might be due to invalid IL or missing references)
		//IL_0246: Expected Obj, but got Unknown
		//IL_024e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0253: Expected Obj, but got Unknown
		//IL_0287: Expected VT, but got Obj
		if (!_isStoryRaceModel)
		{
			return;
		}
		EyeReflectionController eyeReflectionController = _eyeReflectionController;
		if (eyeReflectionController == null)
		{
			return;
		}
		if (_eyeReflectionWorldSpace)
		{
			goto IL_006d;
		}
		if (eyeReflectionController._isShakeReduction)
		{
			ReductionMode reductionMode = eyeReflectionController._reductionMode;
			if (reductionMode == ReductionMode.Tracking)
			{
				goto IL_006d;
			}
		}
		Transform eyeReflectionParentTransform = _eyeReflectionParentTransform;
		Transform transform = eyeReflectionController._transform;
		Vector3 position = eyeReflectionParentTransform.get_position();
		Transform eyeReflectionParentTransform2 = _eyeReflectionParentTransform;
		Quaternion localRotation = eyeReflectionParentTransform2.get_localRotation();
		Vector3 eyeReflectionPosition = _eyeReflectionPosition;
		Quaternion quaternion = default;
		Vector3 vector = quaternion * eyeReflectionPosition;
		object obj2 = default;
		object obj = obj2 + obj2;
		object obj4 = default;
		object obj3 = obj4 + obj4;
		Vector3 vector2 = (Vector3)(quaternion + quaternion);
		transform.set_localPosition(vector2);
		EyeReflectionController eyeReflectionController2 = _eyeReflectionController;
		Transform eyeReflectionParentTransform3 = _eyeReflectionParentTransform;
		Transform transform2 = eyeReflectionController2._transform;
		Quaternion rotation = eyeReflectionParentTransform3.get_rotation();
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ X0 (Gallop.RaceModelController)+7A0]");
		object obj5 = 0;
		Quaternion eyeReflectionRotation = _eyeReflectionRotation;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ X0 (Gallop.RaceModelController)+798]");
		object obj6 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ X0 (Gallop.RaceModelController)+79C]");
		object obj7 = 0;
		object obj8 = obj3 * obj7;
		object obj9 = vector2 * obj5;
		object obj11 = default;
		object obj10 = obj11 * eyeReflectionRotation;
		object obj12 = obj * obj6;
		object obj13 = obj10 + obj9;
		object obj14 = obj8 + obj13;
		Quaternion localRotation2 = (Quaternion)(obj14 - obj12);
		goto IL_0296;
		IL_006d:
		Transform transform3 = eyeReflectionController._transform;
		Vector3 eyeReflectionPosition2 = _eyeReflectionPosition;
		transform3.set_localPosition(eyeReflectionPosition2);
		EyeReflectionController eyeReflectionController3 = _eyeReflectionController;
		transform2 = eyeReflectionController3._transform;
		localRotation2 = _eyeReflectionRotation;
		goto IL_0296;
		IL_0296:
		transform2.set_localRotation(localRotation2);
		EyeReflectionController eyeReflectionController4 = _eyeReflectionController;
		eyeReflectionController4.AlterLateUpdate();
	}

	private void UpdatePrefabAttach()
	{
		//IL_08e6: Invalid comparison between VT and I4
		//IL_034f: Expected Obj, but got I
		//IL_0371: Expected Obj, but got I
		//IL_0389: Expected Obj, but got VT
		//IL_0423: Expected VT, but got I
		//IL_01dd: Expected Obj, but got I
		//IL_0444: Expected I, but got Obj
		//IL_0454: Expected Obj, but got I
		//IL_03bd: Expected I, but got Obj
		//IL_03cd: Expected VT, but got I
		//IL_011e: Expected Obj, but got I
		//IL_046a: Expected Obj, but got VT
		//IL_0472: Expected VT, but got F4
		//IL_0480: Expected I, but got Obj
		//IL_0406: Expected Obj, but got VT
		//IL_040e: Expected VT, but got F4
		//IL_017f: Expected Obj, but got I
		//IL_0720: Expected Obj, but got VT
		//IL_02a6: Expected Obj, but got I
		//IL_02b6: Expected Obj, but got I
		//IL_049a: Expected Obj, but got I
		//IL_04aa: Expected Obj, but got I
		//IL_04ba: Expected VT, but got I
		//IL_07e8: Expected Obj, but got VT
		//IL_030c: Expected VT, but got I
		//IL_04cf: Expected Obj, but got I
		//IL_04f1: Expected Obj, but got I
		//IL_0501: Expected Obj, but got I
		//IL_0511: Expected Obj, but got I
		//IL_0521: Expected Obj, but got I
		//IL_052c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0531: Expected Obj, but got Unknown
		//IL_057a: Unknown result type (might be due to invalid IL or missing references)
		//IL_057f: Expected Obj, but got Unknown
		//IL_0587: Unknown result type (might be due to invalid IL or missing references)
		//IL_058c: Expected Obj, but got Unknown
		//IL_0635: Expected VT, but got Obj
		//IL_0661: Expected Obj, but got I
		//IL_0683: Expected Obj, but got I
		//IL_0693: Expected Obj, but got I
		//IL_06a3: Expected Obj, but got I
		//IL_06c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ca: Expected VT, but got Unknown
		//IL_06e7: Expected F4, but got VT
		bool isStoryRaceModel = _isStoryRaceModel;
		if (!isStoryRaceModel)
		{
			return;
		}
		List<PrefabInfo> storyPrefabInfoList = _storyPrefabInfoList;
		int size = storyPrefabInfoList._size;
		bool flag = size < 1;
		if (flag)
		{
			return;
		}
		nint num = (isStoryRaceModel ? 1 : 0);
		int num2 = 0;
		object obj = default;
		object obj4 = default;
		Quaternion quaternion = default;
		object obj6 = default;
		object obj19 = default;
		while (true)
		{
			PrefabInfo prefabInfo = storyPrefabInfoList.get_Item(num2);
			bool flag3;
			object obj2;
			PrefabInfo prefabInfo2;
			if (prefabInfo != (PrefabInfo)(object)0)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v401 @ X0_v7 (PrefabInfo)+178]");
				num = 0;
				bool flag2 = num == 0;
				prefabInfo2 = prefabInfo;
				if (!flag2)
				{
					if ((num2 & 0x100) == 0)
					{
						object attachTrans = _attachTrans;
						if (!(attachTrans == null))
						{
							CharaAttachTransform charaAttachTransform = <_attachType>k__BackingField;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v401 @ X0_v7 (PrefabInfo)+16C]");
							obj = 0;
							flag = (nint)charaAttachTransform != (nint)obj;
							if (!flag)
							{
								flag3 = charaAttachTransform != CharaAttachTransform.BoneNameInput;
								obj2 = obj;
								if (!flag3)
								{
									string attachName = _attachName;
									Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v401 @ X0_v7 (PrefabInfo)+170]");
									string b = (string)0;
									bool flag4 = attachName != b;
									bool flag5 = !flag4;
									flag = flag3;
									obj2 = obj;
									if (!flag5)
									{
										goto IL_01bd;
									}
								}
								goto IL_087a;
							}
						}
						goto IL_01bd;
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ X0 (Gallop.RaceModelController)+50]");
					Transform transform = (Transform)0;
					Vector3 position = transform.get_position();
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v401 @ X0_v7 (PrefabInfo)+160]");
					object obj3 = 0;
					float num3 = (float)obj4 + (float)obj3;
					if (((PrefabWork)prefabInfo).get_IsParticleSystem())
					{
						nint num4 = (nint)typeof(ShaderManager);
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v401 @ X0_v7 (PrefabInfo)+30]");
						prefabInfo2 = (PrefabInfo)0;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v511 @ X0_v23 (Il2CppClass<Gallop.ShaderManager>)+E0]");
						num = 0;
						int propertyId = ShaderManager.GetPropertyId(PropertyId._Height);
						((MaterialPropertyBlock)prefabInfo2).SetFloat(propertyId, num3);
						quaternion = (Quaternion)num3;
					}
					else
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v401 @ X0_v7 (PrefabInfo)+28]");
						prefabInfo2 = (PrefabInfo)0;
						int propertyId2 = ShaderManager.GetPropertyId(PropertyId._Height);
						nint num5 = (nint)typeof(RenderUtils);
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v453 @ X8_v10 (Il2CppClass<Gallop.RenderPipeline.RenderUtils>)+E0]");
						obj = 0;
						RenderUtils.SetFloat((Material[])prefabInfo2, propertyId2, num3);
						quaternion = (Quaternion)num3;
						num = (nint)typeof(RenderUtils);
					}
				}
			}
			goto IL_081d;
			IL_087a:
			object attachTrans2 = _attachTrans;
			bool flag6 = attachTrans2 != null;
			bool flag7 = !flag6;
			object obj5 = obj6;
			object obj7 = obj4;
			Quaternion quaternion2 = quaternion;
			if (!flag7)
			{
				Transform attachTrans3 = _attachTrans;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v401 @ X0_v7 (PrefabInfo)+18]");
				Transform transform2 = (Transform)0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v401 @ X0_v7 (PrefabInfo)+158]");
				object obj8 = 0;
				Vector3 position2 = attachTrans3.get_position();
				object obj9;
				object obj10;
				Quaternion quaternion3;
				if (obj8 != null)
				{
					Transform attachTrans4 = _attachTrans;
					Quaternion rotation = attachTrans4.get_rotation();
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v401 @ X0_v7 (PrefabInfo)+D8]");
					Vector3 point = (Vector3)0;
					Vector3 vector = quaternion * point;
					obj9 = obj6;
					obj10 = obj4;
					quaternion3 = quaternion;
				}
				else
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v401 @ X0_v7 (PrefabInfo)+DC]");
					obj10 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v401 @ X0_v7 (PrefabInfo)+E0]");
					obj9 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v401 @ X0_v7 (PrefabInfo)+D8]");
					quaternion3 = (Quaternion)0;
				}
				object obj11 = obj6 + obj9;
				object obj12 = obj4 + obj10;
				Vector3 vector2 = (Vector3)(quaternion + quaternion3);
				transform2.set_localPosition(vector2);
				Transform attachTrans5 = _attachTrans;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v401 @ X0_v7 (PrefabInfo)+18]");
				Transform transform3 = (Transform)0;
				Quaternion rotation2 = attachTrans5.get_rotation();
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v401 @ X0_v7 (PrefabInfo)+EC]");
				object obj13 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v401 @ X0_v7 (PrefabInfo)+F0]");
				object obj14 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v401 @ X0_v7 (PrefabInfo)+E4]");
				object obj15 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v401 @ X0_v7 (PrefabInfo)+E8]");
				object obj16 = 0;
				object obj17 = vector2 * obj16;
				object obj18 = obj19 * obj13;
				object obj20 = obj11 * obj14;
				object obj21 = obj12 * obj15;
				object obj22 = obj12 * obj14;
				object obj23 = obj12 * obj13;
				object obj24 = vector2 * obj13;
				object obj25 = vector2 * obj14;
				object obj26 = obj11 * obj15;
				object obj27 = obj19 * obj15;
				object obj28 = obj19 * obj16;
				object obj29 = obj11 * obj16;
				object obj30 = obj18 + obj20;
				object obj31 = obj28 + obj22;
				object obj32 = obj27 + obj25;
				object obj33 = obj17 + obj30;
				object obj34 = obj26 + obj31;
				object obj35 = obj23 + obj32;
				object obj36 = obj33 - obj21;
				object obj37 = obj34 - obj24;
				Quaternion quaternion4 = (Quaternion)(obj35 - obj29);
				transform3.set_localRotation(quaternion4);
				Transform attachTrans6 = _attachTrans;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v401 @ X0_v7 (PrefabInfo)+18]");
				attachTrans2 = 0;
				Vector3 localScale = attachTrans6.get_localScale();
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v401 @ X0_v7 (PrefabInfo)+F8]");
				object obj38 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v401 @ X0_v7 (PrefabInfo)+FC]");
				obj19 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v401 @ X0_v7 (PrefabInfo)+F4]");
				object obj39 = 0;
				obj5 = obj36 + obj19;
				obj7 = obj37 + obj38;
				Vector3 vector3 = (Vector3)(quaternion4 + obj39);
				((Transform)attachTrans2).set_localScale(vector3);
				quaternion2 = (Quaternion)vector3;
				float num3 = (float)quaternion;
			}
			if ((num2 & 1) != 0)
			{
				((PrefabWork)prefabInfo).PlayEffect();
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v401 @ X0_v7 (PrefabInfo)+159]");
			num = 0;
			bool flag8 = num == 0;
			obj6 = obj5;
			obj4 = obj7;
			quaternion = quaternion2;
			obj = obj2;
			prefabInfo2 = prefabInfo;
			flag = flag3;
			if (!flag8)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v401 @ X0_v7 (PrefabInfo)+164]");
				num = 0;
				bool flag9 = num == 0;
				obj6 = obj5;
				obj4 = obj7;
				quaternion = quaternion2;
				obj = obj2;
				prefabInfo2 = prefabInfo;
				flag = flag3;
				if (!flag9)
				{
					((PrefabWork)prefabInfo).UpdateCharaAttachEffect();
					obj6 = obj5;
					obj4 = obj7;
					quaternion = quaternion2;
					obj = obj2;
					prefabInfo2 = prefabInfo;
					flag = flag3;
				}
			}
			goto IL_081d;
			IL_01bd:
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v401 @ X0_v7 (PrefabInfo)+16C]");
			CharaAttachTransform type = CharaAttachTransform.Root;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v401 @ X0_v7 (PrefabInfo)+170]");
			string boneName = (string)0;
			string name = ((UnityEngine.Object)(object)(_attachTrans = GetPrefabAttachTransform(type, boneName))).get_name();
			_attachName = name;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v401 @ X0_v7 (PrefabInfo)+16C]");
			CharaAttachTransform charaAttachTransform2 = CharaAttachTransform.Root;
			<_attachType>k__BackingField = charaAttachTransform2;
			obj2 = obj;
			flag3 = flag;
			goto IL_087a;
			IL_081d:
			num2++;
			if (size != num2)
			{
				storyPrefabInfoList = _storyPrefabInfoList;
				continue;
			}
			break;
		}
	}

	private void UpdateFaceShadow()
	{
		//IL_0010: Expected Obj, but got I
		//IL_0046: Expected Obj, but got I
		//IL_0071: Expected F4, but got I4
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ X0 (Gallop.RaceModelController)+308]");
		object obj = 0;
		if (obj != null)
		{
			float deltaTime = UnityEngine.Time.get_deltaTime();
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ X0 (Gallop.RaceModelController)+310]");
			Gallop.Model.Component.FaceShadowController faceShadowController = (Gallop.Model.Component.FaceShadowController)0;
			if (_isPause)
			{
				deltaTime = 0f;
			}
			faceShadowController.UpdateDirect(deltaTime);
		}
	}

	public Transform GetPrefabAttachTransform(CharaAttachTransform type, string boneName)
	{
		//IL_0028: Expected Obj, but got I4
		//IL_004f: Expected Obj, but got I4
		//IL_007c: Expected Obj, but got I
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Expected I4, but got Unknown
		bool flag = type < CharaAttachTransform.Nose;
		bool flag2 = !flag;
		object obj = type - 11;
		bool flag3 = obj == null;
		bool flag4 = !flag3;
		object obj2 = flag2 & flag4;
		if (obj2 == null)
		{
			int num = 37445632 + 2146;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v14 @ X9_v2 (System.Int32)+type @ X1 (CharaAttachTransform)]");
			object obj3 = 0;
			object obj4 = obj3 << 2;
			int num2 = 140052964 + obj4;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v18 @ X10_v2 (System.Int32) (should have been resolved before IL gen)");
		}
		if (type == CharaAttachTransform.BoneNameInput)
		{
			return ((ModelControllerBehaviour)(object)this).FindTransform(boneName);
		}
		return null;
	}

	private unsafe void UpdateNodeFromStoryRace()
	{
		//IL_005e: Expected I4, but got Obj
		//IL_010f: Expected I4, but got Obj
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Expected I4, but got Unknown
		//IL_0131: Expected Obj, but got I
		//IL_0141: Expected Obj, but got I
		//IL_0151: Expected Obj, but got I
		//IL_0167: Expected Obj, but got I4
		//IL_0173: Unknown result type (might be due to invalid IL or missing references)
		//IL_0178: Expected I4, but got Unknown
		//IL_0180: Unknown result type (might be due to invalid IL or missing references)
		//IL_0185: Expected I4, but got Unknown
		//IL_018d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0192: Expected I4, but got Unknown
		//IL_01a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ac: Expected I4, but got Unknown
		//IL_01b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b9: Expected Obj, but got Unknown
		//IL_01c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c6: Expected I4, but got Unknown
		//IL_01ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d3: Expected Obj, but got Unknown
		//IL_01db: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e0: Expected Obj, but got Unknown
		//IL_01e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ed: Expected I4, but got Unknown
		//IL_020f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0214: Expected I4, but got Unknown
		//IL_021c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0221: Expected I4, but got Unknown
		//IL_0229: Unknown result type (might be due to invalid IL or missing references)
		//IL_022e: Expected I4, but got Unknown
		//IL_0236: Unknown result type (might be due to invalid IL or missing references)
		//IL_023b: Expected I4, but got Unknown
		//IL_026a: Unknown result type (might be due to invalid IL or missing references)
		//IL_026f: Expected I4, but got Unknown
		//IL_0284: Unknown result type (might be due to invalid IL or missing references)
		//IL_0289: Expected I4, but got Unknown
		//IL_02b0: Expected VT, but got I4
		//IL_02c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ca: Expected I4, but got Unknown
		//IL_02e4: Expected Obj, but got I4
		//IL_0383: Unknown result type (might be due to invalid IL or missing references)
		//IL_0388: Expected I4, but got Unknown
		//IL_0398: Expected Obj, but got I
		//IL_03ad: Expected Obj, but got I
		//IL_03bd: Expected Obj, but got I
		//IL_03cd: Expected Obj, but got I
		//IL_03dd: Expected Obj, but got I
		//IL_03ed: Expected Obj, but got I
		//IL_0456: Expected VT, but got I
		//IL_07b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_07b5: Expected I4, but got Unknown
		//IL_07bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_07c2: Expected I4, but got Unknown
		//IL_07ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_07cf: Expected VT, but got Unknown
		//IL_0468: Unknown result type (might be due to invalid IL or missing references)
		//IL_046d: Expected I4, but got Unknown
		//IL_048a: Expected Obj, but got I
		//IL_049a: Expected Obj, but got I
		//IL_04aa: Expected Obj, but got I
		//IL_04ba: Expected Obj, but got I
		//IL_05af: Expected Obj, but got I
		//IL_05bf: Expected Obj, but got I
		//IL_05cf: Expected Obj, but got I
		//IL_05df: Expected Obj, but got I
		//IL_0688: Expected I4, but got Obj
		//IL_0695: Expected VT, but got Obj
		//IL_04ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f1: Expected Obj, but got Unknown
		//IL_04f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_04fe: Expected I4, but got Unknown
		//IL_0506: Unknown result type (might be due to invalid IL or missing references)
		//IL_050b: Expected I4, but got Unknown
		//IL_0513: Unknown result type (might be due to invalid IL or missing references)
		//IL_0518: Expected Obj, but got Unknown
		//IL_0520: Unknown result type (might be due to invalid IL or missing references)
		//IL_0525: Expected I4, but got Unknown
		//IL_052d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0532: Expected I4, but got Unknown
		//IL_053a: Unknown result type (might be due to invalid IL or missing references)
		//IL_053f: Expected I4, but got Unknown
		//IL_0547: Unknown result type (might be due to invalid IL or missing references)
		//IL_054c: Expected I4, but got Unknown
		//IL_0554: Unknown result type (might be due to invalid IL or missing references)
		//IL_0559: Expected I4, but got Unknown
		//IL_0561: Unknown result type (might be due to invalid IL or missing references)
		//IL_0566: Expected I4, but got Unknown
		//IL_058d: Expected VT, but got I4
		//IL_06a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ac: Expected I4, but got Unknown
		//IL_06bc: Expected VT, but got I
		//IL_06e6: Expected VT, but got Ref
		if (!_isStoryRaceModel)
		{
			return;
		}
		bool isZeroPositionNode = _isZeroPositionNode;
		bool flag = !isZeroPositionNode;
		int num = 243630080;
		if (!flag)
		{
			Transform positionNode = ((ModelController)(object)this).get_PositionNode();
			Vector3 vECTOR3_ZERO = Math.VECTOR3_ZERO;
			positionNode.set_localPosition(vECTOR3_ZERO);
			num = (int)positionNode;
		}
		Transform positionNode2 = ((ModelController)(object)this).get_PositionNode();
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ X0 (Gallop.RaceModelController)+82C]");
		int num2 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ X0 (Gallop.RaceModelController)+828]");
		int num3 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ X0 (Gallop.RaceModelController)+824]");
		int num4 = 0;
		Quaternion quaternion = _positionNodeLocalRotation;
		positionNode2.set_localRotation(quaternion);
		int num5 = 44;
		int num6 = 0;
		do
		{
			int addLocalRotationFlag = _addLocalRotationFlag;
			int num7 = addLocalRotationFlag >> num6;
			if ((num7 & 1) != 0)
			{
				Transform[] addLocalTransform = _addLocalTransform;
				Quaternion[] addLocalRotation = _addLocalRotation;
				num = (int)addLocalTransform[num6];
				int num8 = addLocalRotation + num5;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v604 @ X8_v25 (System.Int32)-C]");
				object obj = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v604 @ X8_v25 (System.Int32)-8]");
				object obj2 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v604 @ X8_v25 (System.Int32)-4]");
				object obj3 = 0;
				int value = num8.m_value;
				Quaternion localRotation = ((Transform)num).get_localRotation();
				int num9 = value * quaternion;
				int num10 = obj * num2;
				int num11 = obj3 * num4;
				int num12 = value * num4;
				int num13 = obj2 * num2;
				object obj4 = obj3 * quaternion;
				int num14 = obj * num4;
				object obj5 = obj * quaternion;
				object obj6 = obj2 * quaternion;
				int num15 = obj2 * num4;
				int num16 = value * num3;
				int num17 = value * num2;
				int num18 = obj3 * num2;
				int num19 = obj2 * num3;
				int num20 = obj * num3;
				int num21 = obj3 * num3;
				int num22 = num9 + num10;
				int num23 = num12 + num13;
				int num24 = num16 + num18;
				int num25 = num17 - obj5;
				int num26 = num19 + num22;
				int num27 = obj4 + num23;
				int num28 = num14 + num24;
				int num29 = num25 - num15;
				quaternion = (Quaternion)(num26 - num11);
				num4 = num27 - num20;
				num3 = num28 - obj6;
				num2 = num29 - num21;
				((Transform)num).set_localRotation(quaternion);
			}
			num5 += 16;
			num6++;
		}
		while (num5 != 124);
		int nameNodeParameterNum = _nameNodeParameterNum;
		if (nameNodeParameterNum < 1)
		{
			return;
		}
		int num30 = default;
		num30.m_value = num30.m_value;
		int num31 = 81;
		int num32 = 0;
		int num47 = default;
		bool flag2;
		do
		{
			NodeParameter[] nameNodeParameter = _nameNodeParameter;
			int num33 = nameNodeParameter + num31;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v535 @ X8_v17 (System.Int32)-31]");
			object obj7 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v65 @ X23_v6+10]");
			Transform transform = (Transform)0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v535 @ X8_v17 (System.Int32)-1]");
			object obj8 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v535 @ X8_v17 (System.Int32)-29]");
			object obj9 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v535 @ X8_v17 (System.Int32)-25]");
			object obj10 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v535 @ X8_v17 (System.Int32)-21]");
			object obj11 = 0;
			if (obj8 != null)
			{
				Vector3 localPosition = transform.get_localPosition();
			}
			else
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v65 @ X23_v6+1C]");
				num4 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v65 @ X23_v6+20]");
				num3 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v65 @ X23_v6+18]");
				quaternion = (Quaternion)0;
			}
			int num34 = obj11 + num3;
			int num35 = obj10 + num4;
			Vector3 vector = (Vector3)(obj9 + quaternion);
			transform.set_localPosition(vector);
			NodeParameter[] nameNodeParameter2 = _nameNodeParameter;
			int value2 = (nameNodeParameter2 + num31).m_value;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v643 @ X8_v19 (System.Int32)-1D]");
			object obj12 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v643 @ X8_v19 (System.Int32)-19]");
			object obj13 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v643 @ X8_v19 (System.Int32)-15]");
			object obj14 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v643 @ X8_v19 (System.Int32)-11]");
			object obj15 = 0;
			Quaternion localRotation3;
			if (value2 != 0)
			{
				Quaternion localRotation2 = transform.get_localRotation();
				object obj16 = obj15 * vector;
				int num36 = obj12 * num2;
				int num37 = obj14 * num35;
				object obj17 = obj12 * vector;
				int num38 = obj13 * num35;
				int num39 = obj15 * num2;
				int num40 = obj13 * num34;
				int num41 = obj14 * num34;
				int num42 = obj16 + num36;
				int num43 = num39 - obj17;
				int num44 = num40 + num42;
				int num45 = num43 - num38;
				localRotation3 = (Quaternion)(num44 - num37);
				num2 = num45 - num41;
			}
			else
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v65 @ X23_v6+2C]");
				object obj18 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v65 @ X23_v6+30]");
				object obj19 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v65 @ X23_v6+24]");
				object obj20 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v65 @ X23_v6+28]");
				object obj21 = 0;
				object obj22 = obj15 * obj19;
				object obj23 = obj12 * obj20;
				object obj24 = obj14 * obj18;
				object obj25 = obj13 * obj18;
				object obj26 = obj12 * obj19;
				object obj27 = obj15 * obj20;
				object obj28 = obj13 * obj21;
				object obj29 = obj14 * obj21;
				object obj30 = obj22 - obj23;
				object obj31 = obj27 + obj26;
				object obj32 = obj30 - obj28;
				object obj33 = obj25 + obj31;
				num2 = obj32 - obj24;
				localRotation3 = (Quaternion)(obj33 - obj29);
			}
			transform.set_localRotation(localRotation3);
			NodeParameter[] nameNodeParameter3 = _nameNodeParameter;
			int num46 = nameNodeParameter3 + num31;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v711 @ X8_v21 (System.Int32)-11]");
			quaternion = (Quaternion)0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v711 @ X8_v21 (System.Int32)-21]");
			num4 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v711 @ X8_v21 (System.Int32)-31]");
			num30 = 0;
			<UpdateNodeFromStoryRace>g__SetNodeScale|379_0((NodeParameter)(&num47));
			int nameNodeParameterNum2 = _nameNodeParameterNum;
			num32++;
			num31 += 56;
			flag2 = num32 < nameNodeParameterNum2;
			num30.m_value = num30;
			num3 = num30;
		}
		while (flag2);
	}

	public virtual void SetScaleFactor(float scaleFactor)
	{
		((ModelController)(object)this).SetScaleFactor(scaleFactor);
		if (_isStoryRaceModel)
		{
			Gallop.Model.Component.EyeTraceController eyeTraceController = _eyeTraceController;
			float totalScale = ((ModelController)(object)this).GetTotalScale();
			eyeTraceController.SetScale(totalScale);
		}
	}

	private void LateUpdateOriginalDirectionalLightFromPostFilmParamSet()
	{
		//IL_004d: Expected Obj, but got I
		//IL_007f: Expected I, but got Obj
		//IL_040a: Expected Obj, but got I
		//IL_041a: Expected Obj, but got I
		//IL_0589: Expected Obj, but got VT
		//IL_05fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0602: Expected I4, but got Unknown
		//IL_0610: Expected I, but got Obj
		//IL_0427: Unknown result type (might be due to invalid IL or missing references)
		//IL_042c: Expected I4, but got Unknown
		//IL_044e: Invalid comparison between I4 and F4
		//IL_0627: Invalid comparison between F8 and I4
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Expected I4, but got Unknown
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Expected Obj, but got Unknown
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Expected I4, but got Unknown
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Expected I4, but got Unknown
		//IL_010a: Invalid comparison between F4 and I4
		//IL_020b: Expected Obj, but got I
		//IL_016b: Expected I4, but got F8
		//IL_0243: Expected Obj, but got I
		//IL_04d6: Expected I4, but got I8
		//IL_0533: Expected I, but got Obj
		//IL_055e: Expected Obj, but got I
		//IL_056e: Expected Obj, but got I
		//IL_0507: Expected F4, but got I4
		//IL_051a: Expected VT, but got I4
		//IL_0271: Expected Obj, but got I4
		//IL_032b: Expected F4, but got I4
		//IL_0339: Expected VT, but got I4
		//IL_034b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0350: Expected VT, but got Unknown
		//IL_0387: Expected I, but got Obj
		//IL_0397: Expected Obj, but got I
		//IL_03a7: Expected Obj, but got I
		if (!MonoSingleton<RaceCameraManager>.HasInstance())
		{
			return;
		}
		RaceCameraManager instance = MonoSingleton<RaceCameraManager>.get_Instance();
		PostFilmParamSet postFilmParamSet = instance._postFilmParamSet;
		if (postFilmParamSet == null)
		{
			return;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v202 @ X0_v20 (Gallop.RaceModelController)+50]");
		Transform transform = (Transform)0;
		Vector3 forward = transform.get_forward();
		Vector3 forward2 = transform.get_forward();
		nint num = (nint)typeof(Math);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v254 @ X0_v14 (Il2CppClass<Gallop.Math>)+B8]");
		nint num2 = 0;
		Vector3 vECTOR3_FORWARD = Math.VECTOR3_FORWARD;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v256 @ X8_v5 (Il2CppStaticFields<Gallop.Math>)+8C]");
		object obj = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v256 @ X8_v5 (Il2CppStaticFields<Gallop.Math>)+90]");
		object obj2 = 0;
		object obj3 = vECTOR3_FORWARD * vECTOR3_FORWARD;
		object obj4 = obj * obj;
		object obj5 = obj3 + obj4;
		object obj6 = obj2 * obj2;
		object obj7 = obj6 + obj5;
		object obj9 = default;
		object obj8 = obj9 * obj9;
		double num4 = default;
		double num3 = num4 * num4;
		object obj10 = obj9 * obj2;
		double num5 = num4 * (double)vECTOR3_FORWARD;
		int num6 = (int)(num3 + obj8);
		nint num7 = (nint)typeof(System.Math);
		int num8 = num6 * obj7;
		Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"Instruction FSQRT not yet implemented.\"");
		double num9 = (double)obj10 - num5;
		bool flag = (float)num8 < 1E-15f;
		int num10 = 0;
		float num11 = 1E-15f;
		if (!flag)
		{
			int num12 = obj * 0;
			object obj11 = obj9 * vECTOR3_FORWARD;
			double num13 = num4 * (double)obj2;
			int num14 = obj11 + num12;
			int num15 = (int)(num13 + num14);
			float num16 = (float)num15 / (float)num8;
			float num17 = System.Math.Min(num16, 1f);
			float num18 = num16 - -1f;
			double num19 = ((num18 < 0f) ? (-1.0) : ((double)num17));
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @AC26CC0");
			num10 = (int)(num19 * 57.295780181884766);
			double num20 = 1.0;
			num11 = 57.29578f;
		}
		int num21 = -num10;
		int num22 = ((!(num9 < 0.0)) ? num10 : num21);
		int num24 = default;
		if (num22 < 0)
		{
			int num23 = num22;
			num23 = num24;
			do
			{
				num22 = num23 + 1135869952;
			}
			while (num22 < 0);
		}
		if (num22 >= 1135869952)
		{
			int num25 = num22;
			num25 = num24;
			do
			{
				num22 = (int)(num25 + 3283353600L);
			}
			while (num22 >= 1135869952);
		}
		global::DirectionalLightParam directionalLightParam = postFilmParamSet.DirectionalLightParam;
		bool flag2 = directionalLightParam == null;
		RaceModelController raceModelController = (RaceModelController)num7;
		if (!flag2)
		{
			bool isDynamicCameraTarget = _isDynamicCameraTarget;
			Vector3[] splitAngleArray = directionalLightParam.LocalAngleArray;
			bool flag3 = !isDynamicCameraTarget;
			RaceModelController raceModelController2 = (RaceModelController)num7;
			if (!flag3)
			{
				bool flag4 = RaceUtil.IsPlayingDynamicCamera();
				bool flag5 = !flag4;
				raceModelController2 = (RaceModelController)flag4;
				if (!flag5)
				{
					RaceCameraManager instance2 = MonoSingleton<RaceCameraManager>.get_Instance();
					DynamicCamera dynamicCamera = instance2._dynamicCamera;
					splitAngleArray = dynamicCamera._overrideOwnDirectionalLightLocalAngleArray;
					raceModelController2 = (RaceModelController)(object)instance2;
				}
			}
			Quaternion rotationFromSplitAngleArray = raceModelController2.GetRotationFromSplitAngleArray(num22, splitAngleArray);
			((ModelController)(object)this).SetAllLightRotation(true, (Quaternion)num22);
			raceModelController = this;
		}
		CharacterParam characterParam = postFilmParamSet.CharacterParam;
		Vector3 euler;
		float num26;
		double num27;
		object obj12;
		object obj13;
		if (characterParam != null && characterParam.UseFaceDirectionalLight != UseOriginalDirectionalLight.Off)
		{
			Vector3[] faceDirectionalLightLocalAngleArray = characterParam.FaceDirectionalLightLocalAngleArray;
			Quaternion rotationFromSplitAngleArray2 = raceModelController.GetRotationFromSplitAngleArray(num22, faceDirectionalLightLocalAngleArray);
			Vector3 vector = Quaternion.Internal_ToEulerRad((Quaternion)num22);
			euler = (Vector3)(num22 * 57.29578f);
			num26 = num11 * 57.29578f;
			num27 = -1.0 * 57.295780181884766;
			Vector3 vector2 = Quaternion.Internal_MakePositive(euler);
			nint num28 = (nint)this;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v515 @ X8_v21 (Il2CppClass<Gallop.RaceModelController>)+808]");
			obj12 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v515 @ X8_v21 (Il2CppClass<Gallop.RaceModelController>)+810]");
			obj13 = 0;
			float num29 = 57.29578f;
			goto IL_0524;
		}
		goto IL_052e;
		IL_0524:
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v112 @ X3_v1 (should have been resolved before IL gen)");
		goto IL_052e;
		IL_052e:
		nint num30 = (nint)this;
		euler = Math.VECTOR3_ZERO;
		num26 = Math.static_c;
		num27 = Math.static_10;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v495 @ X9_v6 (Il2CppClass<Gallop.RaceModelController>)+808]");
		obj12 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v495 @ X9_v6 (Il2CppClass<Gallop.RaceModelController>)+810]");
		obj13 = 0;
		int num31 = 0;
		goto IL_0524;
	}

	private Quaternion GetRotationFromSplitAngleArray(float targetAngle, Vector3[] splitAngleArray)
	{
		//IL_0035: Invalid comparison between F4 and I4
		//IL_016d: Invalid comparison between F4 and I4
		//IL_0059: Expected F4, but got I8
		//IL_0074: Expected F4, but got I4
		//IL_00bc: Expected VT, but got F4
		//IL_0129: Expected VT, but got F4
		int num = splitAngleArray.Length;
		int num2 = 1135869952 / num;
		float num3 = targetAngle / (float)num2;
		float num4 = ((num3 != 2.139095E+09f) ? num3 : 2.1474836E+09f);
		float num5 = num4 + 1f;
		float num6 = ((num5 < (float)num) ? (num4 + 1f) : 0f);
		Vector3 vector = splitAngleArray[num4];
		float x = vector.x;
		Vector3 vector2 = (Vector3)(x * ((float)System.Math.PI / 180f));
		Quaternion quaternion = Quaternion.Internal_FromEulerRad(vector2);
		Vector3 vector3 = splitAngleArray[num6];
		float x2 = vector3.x;
		float num7 = (float)num2 * num4;
		float num8 = targetAngle - num7;
		float t = num8 / (float)num2;
		Vector3 vector4 = (Vector3)(x2 * ((float)System.Math.PI / 180f));
		Quaternion quaternion2 = Quaternion.Internal_FromEulerRad(vector4);
		return Quaternion.Slerp((Quaternion)vector2, (Quaternion)vector4, t);
	}

	private unsafe void UpdateExecuteCharaAudio()
	{
		//IL_00a5: Expected I4, but got F4
		//IL_07fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0801: Expected Obj, but got Unknown
		//IL_0826: Expected Obj, but got I4
		//IL_082f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0834: Expected Obj, but got Unknown
		//IL_01b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bc: Expected I4, but got Unknown
		//IL_01cc: Expected F4, but got I
		//IL_01d5: Invalid comparison between F4 and I4
		//IL_0282: Invalid comparison between F4 and I4
		//IL_029c: Invalid comparison between F4 and I4
		//IL_02bf: Expected Obj, but got I4
		//IL_03d7: Expected Obj, but got I4
		//IL_05b1: Expected I4, but got F4
		//IL_04a3: Expected I4, but got F4
		//IL_0652: Expected F4, but got I4
		//IL_069e: Expected VT, but got Ref
		//IL_06b8: Expected F4, but got I4
		//IL_06c5: Expected F4, but got I4
		//IL_0708: Expected F4, but got I4
		//IL_0710: Expected F4, but got I4
		//IL_0720: Expected I4, but got Obj
		AudioInfo info = default;
		if (!MonoSingleton<RaceManager>.HasInstance())
		{
			return;
		}
		RaceManager instance = MonoSingleton<RaceManager>.get_Instance();
		if (!instance.<IsInitialized>k__BackingField)
		{
			return;
		}
		CharaAudio charaAudio = _charaAudio;
		if (charaAudio == null)
		{
			return;
		}
		RaceManager instance2 = MonoSingleton<RaceManager>.get_Instance();
		float elapsedTime = instance2.get_ElapsedTime();
		bool isPause = _isPause;
		bool isExecuteCharaAudio = _isExecuteCharaAudio;
		int num = ((!isPause) ? ((int)elapsedTime) : 0);
		if (isExecuteCharaAudio)
		{
			int maxDistance = default;
			((float*)(&maxDistance))->m_value = 0f;
			bool flag = RaceUtil.IsPlayingDynamicCamera();
			AudioInfo audioInfo = default;
			int num2 = (int)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref audioInfo, 40));
			int value = default;
			value.m_value = value.m_value;
			int value2 = default;
			((float*)(&value2))->m_value = ((float*)(&value2))->m_value;
			((float*)(&value2))->m_value = ((float*)(&value2))->m_value;
			value.m_value = value.m_value;
			SEPriority footSEPriority = default;
			footSEPriority.value__ = footSEPriority.value__;
			float minDistance = default;
			minDistance.m_value = minDistance.m_value;
			string cueName = info.CueName;
			int num3 = 0;
			((float*)(&maxDistance))->m_value = ((float*)(&maxDistance))->m_value;
			bool flag2 = flag;
			int num4 = (int)(&audioInfo);
			int num5 = 0;
			float num8 = default;
			bool flag15;
			do
			{
				bool flag3 = num5 == 0;
				value.m_value = value.m_value;
				((float*)(&value2))->m_value = ((float*)(&value2))->m_value;
				((float*)(&value2))->m_value = ((float*)(&value2))->m_value;
				value.m_value = value.m_value;
				footSEPriority.value__ = footSEPriority.value__;
				minDistance.m_value = minDistance.m_value;
				((float*)(&maxDistance))->m_value = ((float*)(&maxDistance))->m_value;
				if (!flag3)
				{
					AudioInfo[] charaAudioArray = _charaAudioArray;
					isExecuteCharaAudio = (byte)charaAudioArray.Length != 0;
					num4 = charaAudioArray + num3;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v193 @ X8_v14 (System.Int32)+24]");
					elapsedTime = 0f;
					bool flag4 = !(elapsedTime > 0f);
					value.m_value = value.m_value;
					((float*)(&value2))->m_value = ((float*)(&value2))->m_value;
					((float*)(&value2))->m_value = ((float*)(&value2))->m_value;
					value.m_value = value.m_value;
					footSEPriority.value__ = footSEPriority.value__;
					minDistance.m_value = minDistance.m_value;
					((float*)(&maxDistance))->m_value = ((float*)(&maxDistance))->m_value;
					if (!flag4)
					{
						elapsedTime -= (float)num;
						bool flag5 = elapsedTime < 0f;
						bool flag6 = !flag5;
						bool flag7 = elapsedTime == 0f;
						bool flag8 = !flag7;
						object obj = flag6 & flag8;
						value.m_value = value.m_value;
						((float*)(&value2))->m_value = ((float*)(&value2))->m_value;
						((float*)(&value2))->m_value = ((float*)(&value2))->m_value;
						value.m_value = value.m_value;
						footSEPriority.value__ = footSEPriority.value__;
						minDistance.m_value = minDistance.m_value;
						((float*)(&maxDistance))->m_value = ((float*)(&maxDistance))->m_value;
						if (obj == null)
						{
							CharaAudio charaAudio2 = _charaAudio;
							audioInfo = charaAudio2.GetAudioInfo(num5);
							Cpp2ILHelpers.NoteDecompilerIssue("Method not found @AC26C70");
							num4 = num5 - 1;
							bool flag9 = num4 < 1;
							bool flag10 = !flag9;
							int num6 = num4 - 1;
							bool flag11 = num6 == 0;
							bool flag12 = !flag11;
							object obj2 = flag10 & flag12;
							if (obj2 == null)
							{
								GroundType groundType = _groundType;
								SEPriority footSEPriority2 = FootSEPriority;
								int num7 = num5 - 1;
								bool isLeftLeg = num7 == 0;
								string footSeCueSheet = RaceSoundReplay.GetFootSeCueSheet((GroundType)groundType, footSEPriority2, isLeftLeg, flag);
								footSEPriority = FootSEPriority;
								RaceUtil.Get3DSoundMinMaxDistance(footSeCueSheet, out minDistance, out *(float*)(&maxDistance));
								CharaAudio charaAudio3 = _charaAudio;
								charaAudio3.OverrideAudioInfo(num5, ref info);
								footSEPriority.value__ = (int)footSEPriority;
								minDistance = minDistance.m_value;
								cueName = footSeCueSheet;
								maxDistance.m_value = (int)((float*)(&maxDistance))->m_value;
							}
							else
							{
								CharaAudio charaAudio4 = _charaAudio;
								flag2 = charaAudio4.IsPlay(num5);
								bool flag13 = !flag2;
								bool flag14 = !flag13;
								value.m_value = value.m_value;
								((float*)(&value2))->m_value = ((float*)(&value2))->m_value;
								((float*)(&value2))->m_value = ((float*)(&value2))->m_value;
								value.m_value = value.m_value;
								footSEPriority.value__ = footSEPriority.value__;
								minDistance.m_value = minDistance.m_value;
								((float*)(&maxDistance))->m_value = ((float*)(&maxDistance))->m_value;
								if (flag14)
								{
									goto IL_0725;
								}
								RaceUtil.Get3DSoundMinMaxDistance(cueName, out minDistance, out *(float*)(&maxDistance));
								footSEPriority.value__ = footSEPriority.value__;
								minDistance = minDistance.m_value;
								maxDistance.m_value = (int)((float*)(&maxDistance))->m_value;
							}
							AudioInfo[] charaAudioArray2 = _charaAudioArray;
							isExecuteCharaAudio = (byte)charaAudioArray2.Length != 0;
							CharaAudio charaAudio5 = _charaAudio;
							int value3 = maxDistance.m_value;
							AudioInfo audioInfo2 = charaAudioArray2[num5];
							AudioPlayType playType = audioInfo2.PlayType;
							int audioIndex = audioInfo2.AudioIndex;
							charaAudio5.PlayFromIndex(audioIndex, playType, loop: false, 0f, 0f, minDistance, value3, useLowLatencyVoicePool: false, 1f);
							Cpp2ILHelpers.NoteDecompilerIssue("Method not found @AC26C70");
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v121 @ X25_v5 (System.Int32)+10]");
							value = 0;
							value2 = num2.m_value;
							RaceInfo raceInfo = RaceManager.<RaceInfo>k__BackingField;
							RaceGimmickType raceGimmickType = raceInfo.<MainStoryRaceGimmickType>k__BackingField;
							RaceUtil.UpdateExAisac((AudioPlayback)(&num8), raceGimmickType);
							value.m_value = value;
							((float*)(&value2))->m_value = value2;
							((float*)(&value2))->m_value = value2;
							value.m_value = value;
							footSEPriority.value__ = footSEPriority.value__;
							minDistance.m_value = minDistance;
							((float*)(&maxDistance))->m_value = maxDistance.m_value;
							elapsedTime = value2;
							flag2 = (byte)(&num8) != 0;
							num4 = (int)raceInfo;
						}
					}
				}
				goto IL_0725;
				IL_0725:
				num5++;
				num3 += 16;
				flag15 = num5 != 4;
				value.m_value = value.m_value;
				((float*)(&value2))->m_value = ((float*)(&value2))->m_value;
				((float*)(&value2))->m_value = ((float*)(&value2))->m_value;
				value.m_value = value.m_value;
				footSEPriority.value__ = footSEPriority.value__;
				minDistance.m_value = minDistance.m_value;
				((float*)(&maxDistance))->m_value = ((float*)(&maxDistance))->m_value;
			}
			while (flag15);
		}
		else
		{
			AudioInfo[] charaAudioArray3 = _charaAudioArray;
			object obj3 = charaAudioArray3 + 36;
			int num9 = 0;
			do
			{
				num9++;
				obj3 = 0;
				obj3 += 16;
			}
			while (num9 != 4);
		}
	}

	private unsafe void SetUpdateStateFromLOD()
	{
		//IL_0038: Expected Obj, but got I
		//IL_004d: Expected Obj, but got I
		//IL_011e: Expected Obj, but got I
		//IL_01bb: Expected Obj, but got I
		//IL_01df: Expected VT, but got Ref
		//IL_056f: Expected Obj, but got I
		//IL_025f: Expected Obj, but got I
		//IL_0447: Expected Obj, but got I
		Gallop.Model.Component.EyeTraceController eyeTraceController = _eyeTraceController;
		object obj2;
		bool flag;
		ModelComponentBase eyeTraceController3;
		bool isEnable;
		if (((ModelController)(object)this).GetVisible() || _isUpdateInvisible)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ X0 (Gallop.RaceModelController)+390]");
			object obj = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v56 @ X8_v7+B0]");
			obj2 = 0;
			_ = 1;
			if (eyeTraceController != null && IsEnableEyeTraceLOD)
			{
				ModelComponentBase eyeTraceController2 = _eyeTraceController;
				eyeTraceController2.set_IsEnable(value: true);
			}
			if (!MonoSingleton<RaceCameraManager>.HasInstance())
			{
				return;
			}
			if (_isUpdateInvisible)
			{
				flag = true;
			}
			else
			{
				RaceCameraManager instance = MonoSingleton<RaceCameraManager>.get_Instance();
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ X0 (Gallop.RaceModelController)+188]");
				UnityEngine.Renderer renderer = (UnityEngine.Renderer)0;
				Bounds bounds = renderer.get_bounds();
				object obj3 = default;
				flag = instance.IsInsideBounds((Bounds)(&obj3));
			}
			if (flag)
			{
				bool bodyDrawRender = _bodyDrawRender;
				if (bodyDrawRender != flag)
				{
					PlayableAnimator raceAnimation = _raceAnimation;
					raceAnimation.Evaluate();
					UpdateNodeFromStoryRace();
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ X0 (Gallop.RaceModelController)+330]");
					CySpringController cySpringController = (CySpringController)0;
					cySpringController.ReserveWarmingUpCySpring(0.0666666f, 0, null);
				}
			}
			bool isStoryRaceModel = _isStoryRaceModel;
			_bodyDrawRender = flag;
			bool enableCySpring;
			if (isStoryRaceModel)
			{
				int num = 1;
				enableCySpring = true;
			}
			else
			{
				bool useCySpringAutoEnable = UseCySpringAutoEnable;
				bool flag2 = !useCySpringAutoEnable;
				enableCySpring = flag2 | flag;
				if (!flag2)
				{
					int num = (flag ? 1 : 0);
				}
				else
				{
					int num = 1;
				}
			}
			SetEnableCySpring(enableCySpring);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ X0 (Gallop.RaceModelController)+388]");
			object obj4 = 0;
			if (obj4 != null)
			{
				LODType lodType = _lodType;
				bool flag3 = lodType < LODType.Low;
				bool flag4 = !flag3;
				bool flag5 = lodType == LODType.Low;
				if (!flag4)
				{
					goto IL_03a1;
				}
				if (!flag5)
				{
					if (lodType == LODType.Hide)
					{
						goto IL_03a1;
					}
				}
				else if (eyeTraceController != null)
				{
					eyeTraceController3 = _eyeTraceController;
					isEnable = false;
					goto IL_0591;
				}
				goto IL_0437;
			}
			goto IL_04ac;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ X0 (Gallop.RaceModelController)+390]");
		object obj5 = 0;
		_ = 0;
		if (eyeTraceController != null)
		{
			ModelComponentBase eyeTraceController4 = _eyeTraceController;
			eyeTraceController4.set_IsEnable(value: false);
		}
		if (UseCySpringAutoEnable)
		{
			SetEnableCySpring(enable: false);
			_ = 0;
		}
		_bodyDrawRender = false;
		return;
		IL_03a1:
		if (eyeTraceController == null || !IsEnableEyeTraceLOD)
		{
			goto IL_0437;
		}
		eyeTraceController3 = _eyeTraceController;
		isEnable = flag;
		goto IL_0591;
		IL_04ac:
		bool isEnabled;
		if (flag)
		{
			bool isEyeBlinkEnable = _isEyeBlinkEnable;
			bool flag6 = !isEyeBlinkEnable;
			bool flag7 = !flag6;
			isEnabled = flag7;
		}
		else
		{
			isEnabled = false;
		}
		((ModelController)(object)this).SetAutoBlinkEnable(isEnabled, true);
		return;
		IL_0437:
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ X0 (Gallop.RaceModelController)+390]");
		DrivenKeyComponent drivenKeyComponent = (DrivenKeyComponent)0;
		drivenKeyComponent._isEnable = flag;
		if (obj2 == null && flag)
		{
			drivenKeyComponent.EvaluateAnimation();
		}
		goto IL_04ac;
		IL_0591:
		eyeTraceController3.set_IsEnable(isEnable);
		goto IL_0437;
	}

	public virtual void AlterLateUpdatePre()
	{
		if (_isStoryRaceModel)
		{
			UpdateNodeFromStoryRace();
		}
		else
		{
			LateUpdateOriginalDirectionalLightFromPostFilmParamSet();
		}
		((ModelControllerBehaviour)(object)this).AlterLateUpdatePre();
	}

	public virtual void AlterFixedLateUpdatePost()
	{
		((ModelController)(object)this).AlterFixedLateUpdatePost();
	}

	public virtual int OnPostJobProcess()
	{
		SetUpdateStateFromLOD();
		return ((ModelControllerBehaviour)(object)this).OnPostJobProcess();
	}

	public virtual void AlterLateUpdate()
	{
		//IL_0128: Expected I, but got Obj
		//IL_0138: Expected Obj, but got I
		//IL_0148: Expected Obj, but got I
		if (!_isStoryRaceModel)
		{
			UpdatePlayFootSE();
			UpdateExecuteCharaAudio();
		}
		CharaAudio charaAudio;
		if (((ModelController)(object)this).GetVisible() || _isUpdateInvisible)
		{
			bool isPause = _isPause;
			_ = 0;
			if (isPause)
			{
				if (!_isStoryRaceModel)
				{
					charaAudio = _charaAudio;
					if (charaAudio != null)
					{
						goto IL_0120;
					}
					return;
				}
				((ModelController)(object)this).set_OriginalDeltaTime(0f);
				_ = 1;
			}
			UpdateSlopeInvRotation();
			((ModelController)(object)this).AlterLateUpdate();
			return;
		}
		goto IL_0152;
		IL_0152:
		_charaAudio?.LateUpdate();
		CharaAudioAisacController charaAudioAisac = _charaAudioAisac;
		bool flag = charaAudioAisac == null;
		bool flag2 = !flag;
		charaAudio = (CharaAudio)(object)charaAudioAisac;
		if (!flag2)
		{
			return;
		}
		goto IL_0120;
		IL_0120:
		nint num = (nint)charaAudio;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v84 @ X8_v5 (Il2CppClass<Gallop.Model.Component.CharaAudio>)+3C8]");
		object obj = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v84 @ X8_v5 (Il2CppClass<Gallop.Model.Component.CharaAudio>)+3D0]");
		object obj2 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v85 @ X2_v1 (should have been resolved before IL gen)");
		goto IL_0152;
	}

	private void UpdateSlopeInvRotation()
	{
		//IL_00ce: Expected F8, but got I4
		//IL_02a6: Invalid comparison between F4 and I4
		//IL_02f0: Expected F4, but got VT
		//IL_0146: Expected VT, but got F4
		//IL_00ae: Expected F8, but got I4
		//IL_0182: Unknown result type (might be due to invalid IL or missing references)
		//IL_0187: Expected VT, but got Unknown
		//IL_01a1: Invalid comparison between VT and I8
		//IL_01d3: Invalid comparison between VT and I4
		//IL_0208: Unsupported input type for neg.
		//IL_0208: Unknown result type (might be due to invalid IL or missing references)
		//IL_020d: Expected I8, but got Unknown
		//IL_0371: Invalid comparison between F4 and I4
		//IL_01f3: Expected I8, but got I4
		//IL_0307: Unknown result type (might be due to invalid IL or missing references)
		//IL_030c: Expected I8, but got Unknown
		//IL_0331: Unknown result type (might be due to invalid IL or missing references)
		//IL_0336: Expected VT, but got Unknown
		//IL_021a: Expected I4, but got F4
		if (_isStoryRaceModel)
		{
			RaceMotionId curMotion = _curMotion;
			if (curMotion >= RaceMotionId.Count)
			{
				_slopeOverrideMotion = true;
				return;
			}
			if (_slopeOverrideMotion)
			{
				SlopeType slopeType = _slopeType;
				_slopeOverrideMotion = false;
				double num = ((slopeType != SlopeType.Null) ? 1.0 : 0.0);
				_slopeInvRotXInterpRate = (float)num;
			}
		}
		SlopeType slopeType2 = _slopeType;
		float num2 = _slopeInvRotXInterpRate;
		double num3 = ((slopeType2 != SlopeType.Null) ? 1.0 : 0.0);
		if ((double)num2 > num3)
		{
			float deltaTime = UnityEngine.Time.get_deltaTime();
			num2 -= deltaTime;
		}
		else if ((double)num2 < num3)
		{
			float deltaTime2 = UnityEngine.Time.get_deltaTime();
			num2 += deltaTime2;
		}
		bool flag = num2 < 0f;
		float num4 = System.Math.Min(num2, 1f);
		Quaternion quaternion = (flag ? default(Quaternion) : ((Quaternion)num4));
		_slopeInvRotXInterpRate = (float)quaternion;
		Transform transform = ((Component)(object)this).get_transform();
		Quaternion localRotation = transform.get_localRotation();
		Vector3 vector = Quaternion.Internal_ToEulerRad(quaternion);
		Vector3 vector2 = (Vector3)(quaternion * 57.29578f);
		Vector3 vector3 = Quaternion.Internal_MakePositive(vector2);
		long num5;
		long num6;
		if (vector2 < (object)3274964992L)
		{
			num5 = 3283353600L;
		}
		else
		{
			if (vector2 <= (object)1127481344)
			{
				num6 = 0 - vector2;
				goto IL_0348;
			}
			num5 = 1135869952L;
		}
		num6 = num5 - vector2;
		goto IL_0348;
		IL_0348:
		float slopeInvRotXInterpRate = _slopeInvRotXInterpRate;
		float num7 = System.Math.Min(slopeInvRotXInterpRate, 1f);
		int num8 = ((!(slopeInvRotXInterpRate < 0f)) ? ((int)num7) : 0);
		Transform slopeInvRotTrans = _slopeInvRotTrans;
		long num9 = num6 * num8;
		Vector3 vector4 = (Vector3)(num9 * ((float)System.Math.PI / 180f));
		Quaternion quaternion2 = Quaternion.Internal_FromEulerRad(vector4);
		slopeInvRotTrans.set_localRotation((Quaternion)vector4);
	}

	private void SetEnableCySpring(bool enable)
	{
		//IL_0010: Expected Obj, but got I
		//IL_0080: Expected Obj, but got I
		//IL_0060: Expected Obj, but got I
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ X0 (Gallop.RaceModelController)+348]");
		object obj = 0;
		if (obj != null)
		{
			if (enable)
			{
				OnResumeCySpring();
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ X0 (Gallop.RaceModelController)+330]");
				CySpringController cySpringController = (CySpringController)0;
				cySpringController.Resume();
			}
			else
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ X0 (Gallop.RaceModelController)+330]");
				CySpringController cySpringController2 = (CySpringController)0;
				cySpringController2.Pause();
			}
		}
	}

	private void OnResumeCySpring()
	{
		//IL_0010: Expected Obj, but got I
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ X0 (Gallop.RaceModelController)+330]");
		CySpringController cySpringController = (CySpringController)0;
		if (!cySpringController._isPlaying && !_isStoryRaceModel)
		{
			cySpringController.ResetParts((Parts)0);
		}
	}

	public virtual void Delete()
	{
		//IL_0101: Expected Obj, but got I
		//IL_006f: Expected Obj, but got I
		object lightProbeController = _lightProbeController;
		if (lightProbeController != null)
		{
			object lightProbeController2 = _lightProbeController;
			UnityEngine.Object.Destroy(lightProbeController2);
			_lightProbeController = null;
			_isLightProbe = false;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ X0 (Gallop.RaceModelController)+388]");
		object obj = 0;
		if (obj != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ X0 (Gallop.RaceModelController)+390]");
			DrivenKeyComponent drivenKeyComponent = (DrivenKeyComponent)0;
			drivenKeyComponent.DestroyDrivenKeyLocator();
		}
		_raceAnimation?.Release();
		((ModelController)(object)this).ReleaseDrawInMaskMaterialList();
		_charaColorEffect = null;
		_hasCharaColorEffect = false;
		_charaColorEffectParticleArray = null;
		((ModelController)(object)this).Delete();
	}

	public void SetCourseCameraState()
	{
		//IL_011a: Expected Obj, but got I
		//IL_0162: Expected Obj, but got I
		Gallop.Model.Component.EyeTraceController eyeTraceController = _eyeTraceController;
		eyeTraceController.set_IsDefault(value: false);
		Gallop.Model.Component.EyeTraceController eyeTraceController2 = _eyeTraceController;
		eyeTraceController2.SetDelayRate(0.85f);
		Gallop.Model.Component.EyeTraceController eyeTraceController3 = _eyeTraceController;
		eyeTraceController3.SetRate(0, 0f, 0f);
		Gallop.Model.Component.EyeTraceController eyeTraceController4 = _eyeTraceController;
		eyeTraceController4.SetRate(1, 0f, 0f);
		Gallop.Model.Component.EyeTraceController eyeTraceController5 = _eyeTraceController;
		eyeTraceController5.ResetTargetObject();
		FacialMotionType playFacialMotionType = _playFacialMotionType;
		_isDelayDisableEyeTraceController = true;
		<IsFacialUpdate>k__BackingField = true;
		if (playFacialMotionType != FacialMotionType.DrivenKeyFaceType)
		{
			FacialDrivenKeyID currentFacialAnimId = _currentFacialAnimId;
			_playFacialMotionType = FacialMotionType.DrivenKeyFaceType;
			bool flag = PlayFacialAnimation(currentFacialAnimId, 0f);
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ X0 (Gallop.RaceModelController)+3C0]");
		object obj = 0;
		_isEyeBlinkEnable = true;
		if (obj != null)
		{
			((ModelController)(object)this).SetAutoBlinkEnable(true, true);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ X0 (Gallop.RaceModelController)+3B8]");
			ModelComponentBase modelComponentBase = (ModelComponentBase)0;
			modelComponentBase.set_IsEnable(value: true);
		}
	}

	public unsafe void SetEventCameraState()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected Ref, but got Unknown
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected Ref, but got Unknown
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Expected Ref, but got Unknown
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Expected Ref, but got Unknown
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Expected Ref, but got Unknown
		//IL_00d2: Expected Obj, but got I
		//IL_010a: Expected Obj, but got I
		//IL_0142: Expected Obj, but got I
		FacePartsCache.Clear(ref *(FacePartsCache*)(this + 2400));
		FacePartsCache.Clear(ref *(FacePartsCache*)(this + 2416));
		FacePartsCache.Clear(ref *(FacePartsCache*)(this + 2432));
		FacePartsCache.Clear(ref *(FacePartsCache*)(this + 2448));
		FacePartsCache.Clear(ref *(FacePartsCache*)(this + 2464));
		FacialMotionType playFacialMotionType = _playFacialMotionType;
		if (playFacialMotionType != FacialMotionType.DrivenKeyAnimation)
		{
			FacialDrivenKeyID currentFacialAnimId = _currentFacialAnimId;
			_playFacialMotionType = FacialMotionType.DrivenKeyAnimation;
			bool flag = PlayFacialAnimation(currentFacialAnimId, 0f);
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ X0 (Gallop.RaceModelController)+3C0]");
		object obj = 0;
		_isEyeBlinkEnable = false;
		if (obj != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ X0 (Gallop.RaceModelController)+3B8]");
			Gallop.Model.Component.EyeBlinkController eyeBlinkController = (Gallop.Model.Component.EyeBlinkController)0;
			eyeBlinkController.SetFaceEyePrevEyeBlink(0f);
			((ModelController)(object)this).SetAutoBlinkEnable(false, true);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ X0 (Gallop.RaceModelController)+3B8]");
			ModelComponentBase modelComponentBase = (ModelComponentBase)0;
			modelComponentBase.set_IsEnable(value: false);
		}
	}

	public void SetDynamicCameraState()
	{
		SetEventCameraState();
	}

	public void CheckAndOverrideOutlineParamForDynamicCamera(int horseIndex)
	{
		RaceInfo raceInfo = RaceManager.<RaceInfo>k__BackingField;
		int playerHorseIndex = raceInfo.get_PlayerHorseIndex();
		if (playerHorseIndex == horseIndex && RaceUtil.IsDynamicCameraSetting())
		{
			if (RaceUtil.IsPlayingDynamicCamera())
			{
				RaceCameraManager instance = MonoSingleton<RaceCameraManager>.get_Instance();
				DynamicCamera dynamicCamera = instance._dynamicCamera;
				float overrideOwnOutlineParameter = dynamicCamera._overrideOwnOutlineParameter;
			}
			else
			{
				float overrideOwnOutlineParameter = 0.325f;
			}
		}
	}

	public unsafe void SetFaceFromContext(ref UpdateRaceFaceContext faceParameter)
	{
		//IL_150b: Expected Obj, but got I
		//IL_00ce: Expected Obj, but got I
		//IL_086c: Expected Obj, but got I8
		//IL_152e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1533: Expected Ref, but got Unknown
		//IL_0a7a: Expected Obj, but got I
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
		//IL_015c: Expected Obj, but got Unknown
		//IL_0162: Unknown result type (might be due to invalid IL or missing references)
		//IL_0167: Expected Obj, but got Unknown
		//IL_016d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0172: Expected Obj, but got Unknown
		//IL_0122: Expected Obj, but got Ref
		//IL_0130: Expected Obj, but got Ref
		//IL_014c: Expected Obj, but got Ref
		//IL_11e6: Expected Obj, but got I
		//IL_08ce: Expected F4, but got VT
		//IL_08de: Expected F4, but got I
		//IL_01d8: Expected Obj, but got I
		//IL_01e8: Expected Obj, but got I
		//IL_0212: Expected F4, but got VT
		//IL_0a58: Expected F4, but got I4
		//IL_1278: Expected Obj, but got I
		//IL_0910: Expected F4, but got VT
		//IL_0920: Expected F4, but got I
		//IL_1598: Unknown result type (might be due to invalid IL or missing references)
		//IL_159d: Expected Ref, but got Unknown
		//IL_1345: Expected Obj, but got I
		//IL_1213: Expected Obj, but got I
		//IL_0c25: Expected Obj, but got I
		//IL_0ad2: Expected Obj, but got I
		//IL_025b: Expected Obj, but got I
		//IL_0285: Expected F4, but got VT
		//IL_1491: Expected Obj, but got I
		//IL_12a5: Expected Obj, but got I
		//IL_0c3a: Expected Obj, but got I
		//IL_0b93: Expected Obj, but got I
		//IL_0ae7: Expected Obj, but got I
		//IL_15d3: Expected I4, but got Obj
		//IL_15d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_15de: Expected Ref, but got Unknown
		//IL_15e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_15e9: Expected Ref, but got Unknown
		//IL_14a6: Expected Obj, but got I
		//IL_1372: Expected Obj, but got I
		//IL_12c7: Expected Obj, but got I
		//IL_0c94: Expected Obj, but got I
		//IL_0ba8: Expected Obj, but got I
		//IL_02f9: Expected F4, but got VT
		//IL_1394: Expected Obj, but got I
		//IL_0c68: Expected F4, but got I4
		//IL_0c02: Expected F4, but got I4
		//IL_1615: Unknown result type (might be due to invalid IL or missing references)
		//IL_161a: Expected Ref, but got Unknown
		//IL_1620: Unknown result type (might be due to invalid IL or missing references)
		//IL_1625: Expected Ref, but got Unknown
		//IL_162b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1630: Expected Ref, but got Unknown
		//IL_0bd5: Expected Obj, but got I
		//IL_0401: Unknown result type (might be due to invalid IL or missing references)
		//IL_0406: Expected Ref, but got Unknown
		//IL_07a6: Expected Obj, but got I
		//IL_064f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0654: Expected Ref, but got Unknown
		//IL_0f95: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f9a: Expected I4, but got Unknown
		//IL_1003: Unknown result type (might be due to invalid IL or missing references)
		//IL_1008: Expected I4, but got Unknown
		//IL_1071: Unknown result type (might be due to invalid IL or missing references)
		//IL_1076: Expected I4, but got Unknown
		//IL_10df: Unknown result type (might be due to invalid IL or missing references)
		//IL_10e4: Expected I4, but got Unknown
		//IL_112e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1133: Expected I4, but got Unknown
		//IL_1143: Expected Obj, but got I
		//IL_116a: Expected F4, but got I
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ X0 (Gallop.RaceModelController)+388]");
		object obj = 0;
		if (obj != null)
		{
			bool enableEye = faceParameter.EnableEye;
			if (enableEye || faceParameter.EnableEyebrow || faceParameter.EnableMouth || faceParameter.EnableEar)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ X0 (Gallop.RaceModelController)+390]");
				DrivenKeyComponent drivenKeyComponent = (DrivenKeyComponent)0;
				if (drivenKeyComponent._isPlayingAnim)
				{
					drivenKeyComponent.Stop();
					enableEye = faceParameter.EnableEye;
				}
				ref FacePartsBlendCache reference = ref *(FacePartsBlendCache*)(this + 2496);
				_playFacialMotionType = FacialMotionType.DrivenKeyFaceType;
				object obj2;
				object obj3;
				ref FacePartsBlendCache reference2;
				object obj4;
				if (enableEye)
				{
					obj2 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref faceParameter, 64));
					obj3 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref faceParameter, 56));
					reference2 = ref System.Runtime.CompilerServices.Unsafe.As<UpdateRaceFaceContext, FacePartsBlendCache>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref faceParameter, 4));
					obj4 = (object)System.Runtime.CompilerServices.Unsafe.AsPointer(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref faceParameter, 8));
				}
				else
				{
					obj2 = this + 2408;
					obj3 = this + 2424;
					obj4 = this + 2500;
					reference2 = ref reference;
				}
				float durationTime;
				InterpolateType interpolateType;
				FaceParts[] array;
				FaceParts[] array2;
				if (faceParameter.EnableEyebrow)
				{
					FaceParts[] eyebrowR = faceParameter.EyebrowR;
					FaceParts[] eyebrowL = faceParameter.EyebrowL;
					durationTime = faceParameter.EyebrowDurationSec;
					interpolateType = faceParameter.EyebrowInterpolationType;
					array = eyebrowR;
					array2 = eyebrowL;
				}
				else
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ X0 (Gallop.RaceModelController)+998]");
					FaceParts[] array3 = (FaceParts[])0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ X0 (Gallop.RaceModelController)+988]");
					array2 = (FaceParts[])0;
					FacePartsBlendCache prevEyebrowBlend = _prevEyebrowBlend;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ X0 (Gallop.RaceModelController)+9CC]");
					interpolateType = InterpolateType.Linear;
					array = array3;
					durationTime = (float)prevEyebrowBlend;
				}
				bool enableMouth = faceParameter.EnableMouth;
				FaceParts[] array4 = (FaceParts[])obj2;
				ref FacePartsCache cache = ref *(FacePartsCache*)(this + 2400);
				float durationTime2;
				InterpolateType interpolateType2;
				FaceParts[] array5;
				if (enableMouth)
				{
					FaceParts[] mouth = faceParameter.Mouth;
					durationTime2 = faceParameter.MouthDurationSec;
					interpolateType2 = faceParameter.MouthInterpolationType;
					array5 = mouth;
				}
				else
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ X0 (Gallop.RaceModelController)+9A8]");
					FaceParts[] array6 = (FaceParts[])0;
					FacePartsBlendCache prevMouthBlend = _prevMouthBlend;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ X0 (Gallop.RaceModelController)+9D4]");
					interpolateType2 = InterpolateType.Linear;
					array5 = array6;
					durationTime2 = (float)prevMouthBlend;
				}
				FaceParts[] array7 = (FaceParts[])obj3;
				bool enableEar = faceParameter.EnableEar;
				InterpolateType interpolateType3 = (InterpolateType)obj4;
				ref FacePartsCache cache2 = ref *(FacePartsCache*)(this + 2416);
				ref FacePartsCache cache3 = ref *(FacePartsCache*)(this + 2432);
				EarType earType;
				float num;
				float num2;
				InterpolateType interpolateType4;
				if (enableEar)
				{
					earType = faceParameter.EarType;
					num = faceParameter.EarDurationSec;
					num2 = faceParameter.EarWeight;
					interpolateType4 = faceParameter.EarInterpolationType;
				}
				else
				{
					earType = _prevEarType;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ X0 (Gallop.RaceModelController)+9BC]");
					interpolateType4 = InterpolateType.Linear;
					num2 = _prevEarWeight;
					FacePartsBlendCache prevEarBlend = _prevEarBlend;
					num = (float)prevEarBlend;
				}
				float durationTime3 = reference2.DurationTime;
				ref FacePartsCache cache4 = ref *(FacePartsCache*)(this + 2464);
				ref FacePartsCache cache5 = ref *(FacePartsCache*)(this + 2448);
				ref FacePartsBlendCache cache6 = ref *(FacePartsBlendCache*)(this + 2504);
				if (!FacePartsCache.IsEqualFacePartsArray(ref cache, array4) || !FacePartsCache.IsEqualFacePartsArray(ref cache2, array7) || !FacePartsBlendCache.IsEqual(ref reference, durationTime3, interpolateType3))
				{
					((ModelController)(object)this).SetFaceEyeType(array4, FaceGroupType.EyeL, durationTime3, false, false);
					((ModelController)(object)this).SetFaceEyeType(array7, FaceGroupType.EyeR, durationTime3, false, false);
					((ModelController)(object)this).SetFaceInterpolateType(FaceGroupType.EyeL, interpolateType3);
					((ModelController)(object)this).SetFaceInterpolateType(FaceGroupType.EyeR, interpolateType3);
					FacePartsCache.CopyFacePartsArray(ref cache, array4);
					FacePartsCache.CopyFacePartsArray(ref cache2, array7);
					FacePartsBlendCache.Set(ref reference, durationTime3, interpolateType3);
				}
				ref FacePartsBlendCache cache7 = ref *(FacePartsBlendCache*)(this + 2512);
				if (!FacePartsCache.IsEqualFacePartsArray(ref cache3, array2) || !FacePartsCache.IsEqualFacePartsArray(ref cache5, array) || !FacePartsBlendCache.IsEqual(ref cache6, durationTime3, interpolateType3))
				{
					((ModelController)(object)this).SetFaceEyebrowType(array2, FaceGroupType.EyebrowL, durationTime, false, false);
					((ModelController)(object)this).SetFaceEyebrowType(array, FaceGroupType.EyebrowR, durationTime, false, false);
					((ModelController)(object)this).SetFaceInterpolateType(FaceGroupType.EyebrowL, interpolateType);
					((ModelController)(object)this).SetFaceInterpolateType(FaceGroupType.EyebrowR, interpolateType);
					FacePartsCache.CopyFacePartsArray(ref cache3, array2);
					FacePartsCache.CopyFacePartsArray(ref cache5, array);
					FacePartsBlendCache.Set(ref cache6, durationTime, interpolateType);
				}
				if (!FacePartsCache.IsEqualFacePartsArray(ref cache4, array5) || !FacePartsBlendCache.IsEqual(ref cache7, durationTime2, interpolateType2))
				{
					FacePartsSet facePartsSet = FacePartsSet.Base();
					FaceParts[] mouth2 = facePartsSet._mouth;
					((ModelController)(object)this).SetFaceMouthType(array5, true, mouth2, FaceGroupType.Mouth, durationTime2, false, false);
					((ModelController)(object)this).SetFaceInterpolateType(FaceGroupType.Mouth, interpolateType2);
					FacePartsCache.CopyFacePartsArray(ref cache4, array5);
					FacePartsBlendCache.Set(ref cache7, durationTime2, interpolateType2);
				}
				if (faceParameter.EnableEar)
				{
					EarType prevEarType = _prevEarType;
					ref FacePartsBlendCache cache8 = ref *(FacePartsBlendCache*)(this + 2488);
					float num3;
					if (earType == prevEarType)
					{
						float prevEarWeight = _prevEarWeight;
						if (Math.IsFloatEqualLight(prevEarWeight, num2))
						{
							bool flag = FacePartsBlendCache.IsEqual(ref cache8, num, interpolateType4);
							bool flag2 = !flag;
							bool flag3 = !flag2;
							num3 = num2;
							if (flag3)
							{
								goto IL_165e;
							}
						}
					}
					((ModelController)(object)this).SetEar(earType, FaceGroupType.EarL, num2, num, false, false, true);
					((ModelController)(object)this).SetEar(earType, FaceGroupType.EarR, num2, num, false, false, true);
					((ModelController)(object)this).SetFaceInterpolateType(FaceGroupType.EarL, interpolateType4);
					((ModelController)(object)this).SetFaceInterpolateType(FaceGroupType.EarR, interpolateType4);
					_prevEarType = earType;
					_prevEarWeight = num2;
					FacePartsBlendCache.Set(ref cache8, num, interpolateType4);
					num3 = num;
				}
				else
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ X0 (Gallop.RaceModelController)+390]");
					DrivenKeyComponent drivenKeyComponent2 = (DrivenKeyComponent)0;
					int blendEarNum = drivenKeyComponent2.get_BlendEarNum();
					if (blendEarNum >= 2)
					{
						((ModelController)(object)this).SetEar(EarType.Base, 1f, 0.15f, false, false, false);
						float num3 = 0.15f;
					}
				}
				goto IL_165e;
			}
			((ModelController)(object)this).EnableEyePupli(true);
			if (!_isStoryRaceModel)
			{
				goto IL_1481;
			}
			DrivenKeyAnimation[] raceFacialDrivenKeyClips = _raceFacialDrivenKeyClips;
			if (raceFacialDrivenKeyClips != null)
			{
				DrivenKeyAnimation[] raceEarDrivenKeyClips = _raceEarDrivenKeyClips;
				if (raceEarDrivenKeyClips != null)
				{
					goto IL_1481;
				}
			}
		}
		goto IL_080b;
		IL_080b:
		Gallop.Model.Component.EyeTraceController eyeTraceController = _eyeTraceController;
		double num4;
		if (eyeTraceController._isValid = faceParameter.EnableEyeTarget)
		{
			EyeTargetType eyeTargetType = faceParameter.EyeTargetType;
			object obj5 = (long)eyeTargetType & 0xFFFFFFFEL;
			if ((nint)obj5 == 2)
			{
				eyeTraceController.set_IsDefault(value: true);
				Gallop.Model.Component.EyeTraceController eyeTraceController2 = _eyeTraceController;
				eyeTraceController2.SetDurationTimeZero();
				Gallop.Model.Component.EyeTraceController eyeTraceController3 = _eyeTraceController;
				float horizontal = (float)faceParameter.EyeLeftRatio;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [faceParameter @ X1 (Gallop.UpdateRaceFaceContext&)+6C]");
				float vertical = 0f;
				eyeTraceController3.SetRate(0, horizontal, vertical);
				Gallop.Model.Component.EyeTraceController eyeTraceController4 = _eyeTraceController;
				float horizontal2 = (float)faceParameter.EyeRightRatio;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [faceParameter @ X1 (Gallop.UpdateRaceFaceContext&)+74]");
				float num3 = 0f;
				eyeTraceController4.SetRate(1, horizontal2, num3);
				Gallop.Model.Component.EyeTraceController eyeTraceController5 = _eyeTraceController;
				eyeTraceController5.SetTargetObject(null);
				eyeTraceController = _eyeTraceController;
			}
			float eyeRange = faceParameter.EyeRange;
			eyeTraceController.SetEyeRange(eyeRange);
			num4 = eyeRange;
		}
		else
		{
			eyeTraceController.set_IsDefault(value: false);
			Gallop.Model.Component.EyeTraceController eyeTraceController6 = _eyeTraceController;
			eyeTraceController6.SetDelayRate(0.85f);
			Gallop.Model.Component.EyeTraceController eyeTraceController7 = _eyeTraceController;
			eyeTraceController7.SetRate(0, 0f, 0f);
			Gallop.Model.Component.EyeTraceController eyeTraceController8 = _eyeTraceController;
			eyeTraceController8.SetRate(1, 0f, 0f);
			Gallop.Model.Component.EyeTraceController eyeTraceController9 = _eyeTraceController;
			eyeTraceController9.ResetTargetObject();
			Gallop.Model.Component.EyeTraceController eyeTraceController10 = _eyeTraceController;
			eyeTraceController10.SetEyeRange(1f);
			Gallop.Model.Component.EyeTraceController eyeTraceController11 = _eyeTraceController;
			eyeTraceController11.ResetOffsetImmediately();
			float num3 = 0f;
			num4 = 1.0;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ X0 (Gallop.RaceModelController)+A0]");
		object obj6 = 0;
		bool flag4 = obj6 == null;
		float num5 = (float)num4;
		int num6;
		if (!flag4)
		{
			if (<IsSetCheekOld>k__BackingField)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ X0 (Gallop.RaceModelController)+98]");
				object obj7 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v588 @ X8_v67+84]");
				object obj8 = 0;
				int cheekIndex = faceParameter.CheekIndex;
				bool flag5 = (nint)obj8 == cheekIndex;
				num5 = (float)num4;
				if (!flag5)
				{
					num6 = cheekIndex - 1;
					if (cheekIndex >= 1)
					{
						goto IL_0bf9;
					}
					goto IL_0c5f;
				}
			}
			else
			{
				int cheekIndex2 = faceParameter.CheekIndex;
				num6 = cheekIndex2 - 1;
				if (cheekIndex2 >= 1)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ X0 (Gallop.RaceModelController)+98]");
					object obj9 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v589 @ X8_v65+82]");
					object obj10 = 0;
					if (obj10 != null)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v589 @ X8_v65+84]");
						object obj11 = 0;
						bool flag6 = (nint)obj11 == num6;
						num5 = (float)num4;
						if (flag6)
						{
							goto IL_0c84;
						}
					}
					goto IL_0bf9;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ X0 (Gallop.RaceModelController)+98]");
				object obj12 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v590 @ X8_v63+82]");
				object obj13 = 0;
				bool flag7 = obj13 == null;
				num5 = (float)num4;
				if (!flag7)
				{
					goto IL_0c5f;
				}
			}
			goto IL_0c84;
		}
		goto IL_0cde;
		IL_0c84:
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ X0 (Gallop.RaceModelController)+98]");
		CheekController cheekController = (CheekController)0;
		if (cheekController._isCheekVisible)
		{
			num5 = faceParameter.CheekWeight;
			cheekController.SetCheekRate(num5);
		}
		goto IL_0cde;
		IL_0cde:
		if (_isSweat && faceParameter.EnableSweat)
		{
			GallopSweatController sweatController = _sweatController;
			bool[] showSweat = faceParameter.ShowSweat;
			sweatController.ShowLocatorFromArray(showSweat);
			UpdateRaceFaceSweatContext[] sweatContextArray = faceParameter.SweatContextArray;
			if (sweatContextArray != null)
			{
				GallopSweatController sweatController2 = _sweatController;
				SweatLocatorInfo[] locatorInfoArray = sweatController2.get_LocatorInfoArray();
				int num7 = sweatContextArray.Length;
				int num8 = locatorInfoArray.Length;
				int num9 = num7 - num8;
				bool flag8 = num9 < 0;
				int num10 = num7 ^ num8;
				int num11 = num7 ^ num9;
				int num12 = num10 & num11;
				bool flag9 = num12 < 0;
				if (flag8 == flag9)
				{
					num7 = num8;
				}
				int num13 = showSweat.Length;
				int num14 = num7 - num13;
				bool flag10 = num14 < 0;
				int num15 = num7 ^ num13;
				int num16 = num7 ^ num14;
				int num17 = num15 & num16;
				bool flag11 = num17 < 0;
				if (flag10 == flag11)
				{
					num7 = num13;
				}
				if (num7 >= 1)
				{
					int num18 = num7 * 40;
					int num19 = num18 - 40;
					int num20 = 0;
					int num21 = 0;
					int num22 = 0;
					int num23 = 40;
					while (true)
					{
						if (showSweat[num21])
						{
							GallopSweatController sweatController3 = _sweatController;
							SweatLocatorInfo[] locatorInfoArray2 = sweatController3.get_LocatorInfoArray();
							UpdateRaceFaceSweatContext[] sweatContextArray2 = faceParameter.SweatContextArray;
							UpdateRaceFaceSweatContext updateRaceFaceSweatContext = sweatContextArray2[num21];
							Color color = updateRaceFaceSweatContext.Color;
							int num24 = locatorInfoArray2 + num22;
							GallopSweatController sweatController4 = _sweatController;
							SweatLocatorInfo[] locatorInfoArray3 = sweatController4.get_LocatorInfoArray();
							UpdateRaceFaceSweatContext[] sweatContextArray3 = faceParameter.SweatContextArray;
							UpdateRaceFaceSweatContext updateRaceFaceSweatContext2 = sweatContextArray3[num21];
							float colorPower = updateRaceFaceSweatContext2.ColorPower;
							int num25 = locatorInfoArray3 + num22;
							GallopSweatController sweatController5 = _sweatController;
							SweatLocatorInfo[] locatorInfoArray4 = sweatController5.get_LocatorInfoArray();
							UpdateRaceFaceSweatContext[] sweatContextArray4 = faceParameter.SweatContextArray;
							UpdateRaceFaceSweatContext updateRaceFaceSweatContext3 = sweatContextArray4[num21];
							float strength = updateRaceFaceSweatContext3.Strength;
							int num26 = locatorInfoArray4 + num22;
							GallopSweatController sweatController6 = _sweatController;
							SweatLocatorInfo[] locatorInfoArray5 = sweatController6.get_LocatorInfoArray();
							UpdateRaceFaceSweatContext[] sweatContextArray5 = faceParameter.SweatContextArray;
							UpdateRaceFaceSweatContext updateRaceFaceSweatContext4 = sweatContextArray5[num21];
							float threshold = updateRaceFaceSweatContext4.Threshold;
							int num27 = locatorInfoArray5 + num22;
							GallopSweatController sweatController7 = _sweatController;
							SweatLocatorInfo[] locatorInfoArray6 = sweatController7.get_LocatorInfoArray();
							UpdateRaceFaceSweatContext[] sweatContextArray6 = faceParameter.SweatContextArray;
							num23 = locatorInfoArray6 + num22;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v846 @ X9_v17 (System.Int32)+58]");
							Transform transform = (Transform)0;
							UpdateRaceFaceSweatContext updateRaceFaceSweatContext5 = sweatContextArray6[num21];
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [arrayElement @ ARRAYELEM (Gallop.UpdateRaceFaceSweatContext)+20]");
							float num3 = 0f;
							Vector3 offset = updateRaceFaceSweatContext5.Offset;
							transform.set_localPosition(offset);
						}
						if (num19 == num20)
						{
							break;
						}
						num21++;
						num20 += 40;
						num22 += 80;
					}
				}
			}
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ X0 (Gallop.RaceModelController)+2E8]");
		object obj14 = 0;
		if (obj14 != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ X0 (Gallop.RaceModelController)+2F0]");
			Gallop.Model.Component.EyeHighlightController eyeHighlightController = (Gallop.Model.Component.EyeHighlightController)0;
			TimeComparisonType twinkleTimeComparisonType = faceParameter.TwinkleTimeComparisonType;
			eyeHighlightController.<ComparisonType>k__BackingField = twinkleTimeComparisonType;
			HighlightAnimationId eyeHighlight = faceParameter.EyeHighlight;
			float eyeHighlightPlaySpeed = faceParameter.EyeHighlightPlaySpeed;
			eyeHighlightController.PlayAnimation(eyeHighlight, isImmediate: false, null, eyeHighlightPlaySpeed);
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ X0 (Gallop.RaceModelController)+3E8]");
		object obj15 = 0;
		if (obj15 != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ X0 (Gallop.RaceModelController)+3F0]");
			object obj16 = 0;
			bool tearVisible = faceParameter.TearVisible;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v505 @ X9_v9+66]");
			object obj17 = 0;
			if ((tearVisible ? 1 : 0) != (nint)obj17)
			{
				bool flag12 = !tearVisible;
				bool visibleTear = !flag12;
				((ModelController)(object)this).SetVisibleTear(visibleTear);
				tearVisible = faceParameter.TearVisible;
			}
			if (tearVisible)
			{
				float tearWeight = faceParameter.TearWeight;
				((ModelController)(object)this).SetTearAlpha(tearWeight);
			}
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ X0 (Gallop.RaceModelController)+308]");
		object obj18 = 0;
		if (obj18 != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ X0 (Gallop.RaceModelController)+310]");
			object obj19 = 0;
			bool faceShadowVisible = faceParameter.FaceShadowVisible;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v506 @ X9_v7+64]");
			object obj20 = 0;
			if ((faceShadowVisible ? 1 : 0) != (nint)obj20)
			{
				bool flag13 = !faceShadowVisible;
				bool isVisible = !flag13;
				((ModelController)(object)this).SetFaceShadowVisible(isVisible, false);
				faceShadowVisible = faceParameter.FaceShadowVisible;
			}
			if (faceShadowVisible)
			{
				((ModelController)(object)this).SetFaceShadowColor(ref System.Runtime.CompilerServices.Unsafe.As<UpdateRaceFaceContext, Color>(ref System.Runtime.CompilerServices.Unsafe.AddByteOffset(ref faceParameter, 164)));
			}
		}
		return;
		IL_0c5f:
		num5 = 0f;
		num6 = 0;
		bool isVisible2 = false;
		ModelController modelController = (ModelController)(object)this;
		goto IL_167a;
		IL_167a:
		modelController.SetVisible_Cheek(isVisible2, num6, num5, isPreviousVisible: false, 0);
		goto IL_0c84;
		IL_165e:
		bool isEyePupli = faceParameter.IsEyePupli;
		((ModelController)(object)this).EnableEyePupli(isEyePupli);
		goto IL_080b;
		IL_0bf9:
		num5 = 0f;
		isVisible2 = true;
		modelController = (ModelController)(object)this;
		goto IL_167a;
		IL_1481:
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ X0 (Gallop.RaceModelController)+390]");
		object obj21 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v606 @ X8_v95+F2]");
		object obj22 = 0;
		if (obj22 == null)
		{
			FacialDrivenKeyID currentFacialAnimId = _currentFacialAnimId;
			_playFacialMotionType = FacialMotionType.DrivenKeyAnimation;
			bool flag14 = PlayFacialAnimation(currentFacialAnimId, 0f);
		}
		goto IL_080b;
	}

	[SpecialName]
	public bool get_IsStoryRaceFarMotionDisable()
	{
		return <IsStoryRaceFarMotionDisable>k__BackingField;
	}

	[SpecialName]
	private void set_IsStoryRaceFarMotionDisable(bool value)
	{
		<IsStoryRaceFarMotionDisable>k__BackingField = value;
	}

	private void SetAddBlendRateFromCameraDistance(bool isDisable)
	{
		bool flag = <IsStoryRaceFarMotionDisable>k__BackingField;
		bool flag2 = !flag;
		bool flag3 = !flag2;
		if (flag3 != isDisable)
		{
			<IsStoryRaceFarMotionDisable>k__BackingField = isDisable;
			RaceCameraManager instance = MonoSingleton<RaceCameraManager>.get_Instance();
			Camera currentCamera = instance._currentCamera;
			CameraMode cameraMode = instance._cameraMode;
			UpdateCameraDistanceBlendRate(currentCamera, cameraMode, isFinished: false);
		}
	}

	private void UpdateStoryRaceMotion(IHorseRaceInfo horse, CharacterParameter characterParameter)
	{
		//IL_000d: Expected I, but got Obj
		//IL_001d: Expected Obj, but got I
		//IL_00ac: Expected Obj, but got I4
		//IL_055d: Expected I, but got Obj
		//IL_056d: Expected Obj, but got I
		//IL_004a: Expected Obj, but got I
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Expected Obj, but got Unknown
		//IL_0130: Expected Obj, but got I4
		//IL_0526: Expected Obj, but got I
		//IL_05d1: Expected I, but got Obj
		//IL_05e1: Expected Obj, but got I
		//IL_00ce: Expected Obj, but got I
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Expected Obj, but got Unknown
		//IL_01a7: Expected Obj, but got I4
		//IL_059a: Expected Obj, but got I
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Expected Obj, but got Unknown
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Expected Obj, but got Unknown
		//IL_0145: Expected Obj, but got I
		//IL_014e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0153: Expected Obj, but got Unknown
		//IL_060e: Expected Obj, but got I
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Expected Obj, but got Unknown
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Expected Obj, but got Unknown
		//IL_02aa: Expected Obj, but got I
		//IL_02dc: Expected I4, but got Obj
		//IL_0161: Unknown result type (might be due to invalid IL or missing references)
		//IL_0166: Expected Obj, but got Unknown
		//IL_016f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0174: Expected Obj, but got Unknown
		nint num = (nint)horse;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v53 @ X8_v4 (Il2CppClass<Gallop.IHorseRaceInfo>)+12E]");
		object obj = 0;
		if (obj == null)
		{
			goto IL_0099;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v53 @ X8_v4 (Il2CppClass<Gallop.IHorseRaceInfo>)+B0]");
		object obj2 = 0;
		object obj3 = obj2 + 8;
		while (true)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v201 @ X10_v18-8]");
			object obj4 = 0;
			if (obj4 == typeof(IHorseRaceInfo))
			{
				break;
			}
			obj--;
			obj3 += 16;
			if ((nint)obj != 1)
			{
				continue;
			}
			goto IL_0099;
		}
		CharacterParameter characterParameter2 = characterParameter;
		goto IL_0548;
		IL_04ea:
		UpdateStoryRaceSecondaryMotion(characterParameter);
		bool isFarMotionBlendDisable = characterParameter.IsFarMotionBlendDisable;
		SetAddBlendRateFromCameraDistance(isFarMotionBlendDisable);
		return;
		IL_0630:
		float runMotionRate = horse.get_RunMotionRate();
		CancelTransform prevOffsetCheckTarget = _prevOffsetCheckTarget;
		CancelTransform cancelOffsetCheckTarget = characterParameter.CancelOffsetCheckTarget;
		if (prevOffsetCheckTarget != cancelOffsetCheckTarget)
		{
			TransformCanceler transformCanceler = _transformCanceler;
			Transform cancelTransform = GetCancelTransform(cancelOffsetCheckTarget);
			transformCanceler.<OffsetCheckTarget>k__BackingField = cancelTransform;
			CancelTransform cancelOffsetCheckTarget2 = characterParameter.CancelOffsetCheckTarget;
			_prevOffsetCheckTarget = cancelOffsetCheckTarget2;
		}
		TransformCanceler transformCanceler2 = _transformCanceler;
		bool isCancelX = characterParameter.IsCancelX;
		transformCanceler2.<IsCancelX>k__BackingField = isCancelX;
		bool isCancelY = characterParameter.IsCancelY;
		transformCanceler2.<IsCancelY>k__BackingField = isCancelY;
		bool isCancelZ = characterParameter.IsCancelZ;
		transformCanceler2.<IsCancelZ>k__BackingField = isCancelZ;
		float cancelRate = characterParameter.CancelRate;
		transformCanceler2.<CancelRate>k__BackingField = cancelRate;
		Vector3 cancelFixPos = characterParameter.CancelFixPos;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [characterParameter @ X2 (CharacterParameter)+1A8]");
		object obj5 = 0;
		transformCanceler2.<CancelFixPos>k__BackingField = cancelFixPos;
		bool isValidTransformExpression = characterParameter.IsValidTransformExpression;
		bool flag = !isValidTransformExpression;
		int delayFrame = (int)characterParameter2;
		if (!flag)
		{
			bool isEnableBodyExpression = characterParameter.IsEnableBodyExpression;
			((ModelController)(object)this).SetEnableBodyExpression(isEnableBodyExpression);
			bool isEnableHeadExpression = characterParameter.IsEnableHeadExpression;
			((ModelController)(object)this).SetEnableHeadExpression(isEnableHeadExpression);
			delayFrame = 0;
		}
		bool isRunMotion = characterParameter.isRunMotion;
		bool flag2 = !isRunMotion;
		float num2 = default;
		float runMotionSpeed = num2;
		float rate = num2;
		RaceMotionId raceMotion;
		RaceMotionId motionId = raceMotion;
		if (!flag2)
		{
			if (characterParameter.IsSetSpecialMotion)
			{
				Transform positionNode = ((ModelController)(object)this).get_PositionNode();
				Quaternion qUATERNION_IDENTITY = Math.QUATERNION_IDENTITY;
				positionNode.set_localRotation(qUATERNION_IDENTITY);
				_curMotion = RaceMotionId.Count;
				characterParameter.IsSetSpecialMotion = false;
			}
			if (characterParameter.IsSpecialMotion)
			{
				float motionHeadTime = characterParameter.MotionHeadTime;
				float motionKeyTotalTime = characterParameter.MotionKeyTotalTime;
				float motionKeyTime = characterParameter.MotionKeyTime;
				SetAnimationSpeed(0f);
				RacePlayableAnimation raceAnimation = _raceAnimation;
				AnimationClip specialMotion = characterParameter.SpecialMotion;
				float num3 = motionHeadTime + motionKeyTotalTime;
				float startTime = num3 + motionKeyTime;
				raceAnimation.PlayOneShot(specialMotion, startTime);
				Gallop.Model.Component.RaceShadowController raceShadowController = _raceShadowController;
				if (raceShadowController != null)
				{
					float runMotionSpeed2 = characterParameter.runMotionSpeed;
					raceShadowController._speedRate = runMotionSpeed2;
					if (raceMotion == RaceMotionId.RunBlend)
					{
						raceShadowController.SetMotion(RaceMotionId.RunBlend);
					}
				}
				goto IL_04ea;
			}
			motionId = characterParameter.runMotionId;
			runMotionSpeed = characterParameter.runMotionSpeed;
			rate = characterParameter.runBlendRate;
		}
		SetMotionByDistance(motionId, runMotionSpeed, delayFrame, isForceUpdate: false, isPlayFacial: false);
		SetRunMotionBlendRate(rate, isUpdateFace: false);
		goto IL_04ea;
		IL_011d:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @46C9C04");
		characterParameter2 = (CharacterParameter)60;
		goto IL_05bc;
		IL_0194:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @46C9C04");
		characterParameter2 = (CharacterParameter)58;
		goto IL_0630;
		IL_0099:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @46C9C04");
		characterParameter2 = (CharacterParameter)59;
		goto IL_0548;
		IL_0548:
		raceMotion = horse.get_RaceMotion();
		nint num4 = (nint)horse;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v301 @ X8_v7 (Il2CppClass<Gallop.IHorseRaceInfo>)+12E]");
		object obj6 = 0;
		if (obj6 == null)
		{
			goto IL_011d;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v301 @ X8_v7 (Il2CppClass<Gallop.IHorseRaceInfo>)+B0]");
		object obj7 = 0;
		object obj8 = obj7 + 8;
		while (true)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v344 @ X10_v13-8]");
			object obj9 = 0;
			if (obj9 == typeof(IHorseRaceInfo))
			{
				break;
			}
			obj6--;
			obj8 += 16;
			if ((nint)obj6 != 1)
			{
				continue;
			}
			goto IL_011d;
		}
		goto IL_05bc;
		IL_05bc:
		float runMotionSpeed3 = horse.get_RunMotionSpeed();
		nint num5 = (nint)horse;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v381 @ X8_v10 (Il2CppClass<Gallop.IHorseRaceInfo>)+12E]");
		object obj10 = 0;
		if (obj10 == null)
		{
			goto IL_0194;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v381 @ X8_v10 (Il2CppClass<Gallop.IHorseRaceInfo>)+B0]");
		object obj11 = 0;
		object obj12 = obj11 + 8;
		while (true)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v424 @ X10_v8-8]");
			object obj13 = 0;
			if (obj13 == typeof(IHorseRaceInfo))
			{
				break;
			}
			obj10--;
			obj12 += 16;
			if ((nint)obj10 != 1)
			{
				continue;
			}
			goto IL_0194;
		}
		goto IL_0630;
	}

	private void UpdateStoryRaceSecondaryMotion(CharacterParameter characterParameter)
	{
		if (characterParameter.EnableSecondaryMotion)
		{
			object secondaryMotion = characterParameter.SecondaryMotion;
			if (!(secondaryMotion == null))
			{
				RacePlayableAnimation raceAnimation = _raceAnimation;
				float secondaryMotionHeadTime = characterParameter.SecondaryMotionHeadTime;
				float secondaryMotionKeyTotalTime = characterParameter.SecondaryMotionKeyTotalTime;
				float secondaryMotionKeyTime = characterParameter.SecondaryMotionKeyTime;
				AnimationClip secondaryMotion2 = characterParameter.SecondaryMotion;
				float num = secondaryMotionHeadTime + secondaryMotionKeyTotalTime;
				float fixedTime = num + secondaryMotionKeyTime;
				raceAnimation.PlaySecondaryMotion(secondaryMotion2, fixedTime, 1f);
				return;
			}
		}
		RacePlayableAnimation raceAnimation2 = _raceAnimation;
		raceAnimation2.RemoveSecondaryMotion();
	}

	private void UpdateStoryRaceCySpringWind(CharacterParameter characterParameter)
	{
		if (characterParameter.IsEnableWind)
		{
			CySpringWindParam windParam = characterParameter.WindParam;
			if (windParam != null)
			{
				((ModelController)(object)this).SetEnableCySpringWind(true);
				CySpringWindParam windParam2 = characterParameter.WindParam;
				((ModelController)(object)this).BeginWind(windParam2);
			}
			return;
		}
		ModelController modelController;
		bool enableCySpringWind;
		if (characterParameter.IsEnableRaceWind)
		{
			modelController = (ModelController)(object)this;
			enableCySpringWind = true;
		}
		else
		{
			modelController = (ModelController)(object)this;
			enableCySpringWind = false;
		}
		modelController.SetEnableCySpringWind(enableCySpringWind);
		((ModelController)(object)this).EndWind();
	}

	private Transform GetCancelTransform(CancelTransform type)
	{
		//IL_005f: Expected Obj, but got I4
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Expected Obj, but got Unknown
		//IL_00ae: Expected Obj, but got I4
		//IL_0024: Expected Obj, but got I
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Expected I4, but got Unknown
		object obj = type - 1;
		bool flag = (nint)obj < 4;
		bool flag2 = !flag;
		object obj2 = obj - 4;
		bool flag3 = obj2 == null;
		bool flag4 = !flag3;
		object obj3 = flag2 & flag4;
		if (obj3 == null)
		{
			int num = 37445632 + 2158;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v54 @ X9_v2 (System.Int32)+v38 @ X8_v3]");
			object obj4 = 0;
			object obj5 = obj4 << 2;
			int num2 = 140062800 + obj5;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v58 @ X10_v2 (System.Int32) (should have been resolved before IL gen)");
		}
		return null;
	}

	private void UpdateStoryRaceTransform(IHorseRaceInfo horse, CharacterParameter characterParameter)
	{
		//IL_05eb: Expected VT, but got I4
		//IL_05eb: Expected VT, but got I4
		//IL_0073: Expected Obj, but got I
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Expected VT, but got Unknown
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Expected VT, but got Unknown
		//IL_0513: Unknown result type (might be due to invalid IL or missing references)
		//IL_0518: Expected Obj, but got Unknown
		//IL_02c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cc: Expected I4, but got Unknown
		//IL_030a: Expected Obj, but got I
		//IL_032d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0332: Expected I4, but got Unknown
		//IL_039c: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a1: Expected I4, but got Unknown
		//IL_03ee: Expected Obj, but got I
		//IL_0416: Unknown result type (might be due to invalid IL or missing references)
		//IL_041b: Expected I4, but got Unknown
		//IL_0485: Unknown result type (might be due to invalid IL or missing references)
		//IL_048a: Expected I4, but got Unknown
		float horseRotZ = default;
		horseRotZ.m_value = 0f;
		Quaternion rotation = default;
		rotation.z = 0f;
		CalcTransform(horse, characterParameter, out var horseRotY, out horseRotZ, out var _, out rotation);
		((ModelController)(object)this).SetTransform((Vector3)0, (Quaternion)0);
		float slopeAngle = horse.get_SlopeAngle();
		Gallop.Model.Component.RaceShadowController raceShadowController = _raceShadowController;
		if (raceShadowController != null)
		{
			float value = horseRotZ.m_value;
			raceShadowController.<RotationX>k__BackingField = 0f;
			float num = 0f - value;
			float num2 = 0f - horseRotY;
			raceShadowController.<RotationY>k__BackingField = num2;
			raceShadowController.<RotationZ>k__BackingField = num;
		}
		Quaternion rotationOffset = characterParameter.rotationOffset;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [characterParameter @ X2 (CharacterParameter)+40]");
		object obj = 0;
		Vector3 vector = Quaternion.Internal_ToEulerRad(rotationOffset);
		Vector3 vector2 = (Vector3)(rotationOffset * 57.29578f);
		float num3 = (float)obj * 57.29578f;
		Vector3 vector3 = Quaternion.Internal_MakePositive(vector2);
		if (!characterParameter.IsCalcRotationOld)
		{
			Quaternion quaternion = (Quaternion)(vector2 * ((float)System.Math.PI / 180f));
			float num4 = num3 * ((float)System.Math.PI / 180f);
			Quaternion quaternion2 = Quaternion.Internal_FromEulerRad((Vector3)quaternion);
			_positionNodeLocalRotation = quaternion;
			_ = 0;
			_ = 57.29578f;
		}
		else
		{
			Quaternion qUATERNION_IDENTITY = Math.QUATERNION_IDENTITY;
			_positionNodeLocalRotation = qUATERNION_IDENTITY;
		}
		bool isZeroPositionNode = ((!characterParameter.IsClipAnimation && _isStoryRaceModel) ? true : false);
		_isZeroPositionNode = isZeroPositionNode;
		int addLocalRotationFlag = characterParameter.AddLocalRotationFlag;
		_addLocalRotationFlag = addLocalRotationFlag;
		int num5 = 2;
		do
		{
			Quaternion[] addLocalRotation = characterParameter.AddLocalRotation;
			Quaternion[] addLocalRotation2 = _addLocalRotation;
			int num6 = num5 - 2;
			Quaternion quaternion3 = addLocalRotation[num6];
			int num7 = num5 - 2;
			addLocalRotation2[num7] = quaternion3;
			num5++;
		}
		while (num5 != 7);
		_nameNodeParameterNum = 0;
		int nodeParameterNum = characterParameter.NodeParameterNum;
		if (nodeParameterNum >= 1)
		{
			int num8 = 0;
			int nodeParameterNum2;
			do
			{
				NameNodeParam[] nodeParameterArray = characterParameter.NodeParameterArray;
				Dictionary<int, InitializeNodeTransform> initialNodeTransform = _initialNodeTransform;
				NameNodeParam nameNodeParam = nodeParameterArray[num8];
				int nameHash = nameNodeParam.NameHash;
				if (initialNodeTransform.TryGetValue(nameHash, out var _))
				{
					NodeParameter[] nameNodeParameter = _nameNodeParameter;
					int nameNodeParameterNum = _nameNodeParameterNum;
					int num9 = nameNodeParameterNum * 56;
					int num10 = nameNodeParameter + num9;
					NameNodeParam[] nodeParameterArray2 = characterParameter.NodeParameterArray;
					NameNodeParam nameNodeParam2 = nodeParameterArray2[num8];
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [arrayElement @ ARRAYELEM (NameNodeParam)+C]");
					object obj2 = 0;
					Vector3 position2 = nameNodeParam2.Position;
					int num11 = nameNodeParameterNum * 56;
					int num12 = nameNodeParameter + num11;
					NodeParameter[] nameNodeParameter2 = _nameNodeParameter;
					NameNodeParam[] nodeParameterArray3 = characterParameter.NodeParameterArray;
					NameNodeParam nameNodeParam3 = nodeParameterArray3[num8];
					Quaternion rotation2 = nameNodeParam3.Rotation;
					int num13 = nameNodeParameterNum * 56;
					int num14 = nameNodeParameter2 + num13;
					NodeParameter[] nameNodeParameter3 = _nameNodeParameter;
					NameNodeParam[] nodeParameterArray4 = characterParameter.NodeParameterArray;
					NameNodeParam nameNodeParam4 = nodeParameterArray4[num8];
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [arrayElement @ ARRAYELEM (NameNodeParam)+28]");
					object obj3 = 0;
					Vector3 scale = nameNodeParam4.Scale;
					int num15 = nameNodeParameterNum * 56;
					int num16 = nameNodeParameter3 + num15;
					NodeParameter[] nameNodeParameter4 = _nameNodeParameter;
					NameNodeParam[] nodeParameterArray5 = characterParameter.NodeParameterArray;
					NameNodeParam nameNodeParam5 = nodeParameterArray5[num8];
					bool addTransformPosition = nameNodeParam5.AddTransformPosition;
					int num17 = nameNodeParameterNum * 56;
					int num18 = nameNodeParameter4 + num17;
					bool addTransformRotation = nameNodeParam5.AddTransformRotation;
					bool addTransformScale = nameNodeParam5.AddTransformScale;
					int nameNodeParameterNum2 = _nameNodeParameterNum;
					int nameNodeParameterNum3 = nameNodeParameterNum2 + 1;
					_nameNodeParameterNum = nameNodeParameterNum3;
				}
				nodeParameterNum2 = characterParameter.NodeParameterNum;
				num8++;
			}
			while (num8 < nodeParameterNum2);
		}
		UpdateMaterialPropertyBlockFromCharacterParameter(characterParameter);
		if (characterParameter.isEnabledToon)
		{
			object obj4 = characterParameter + 584;
			object obj5 = obj4;
			float eyeToonStep = characterParameter.EyeToonStep;
			float saturation = characterParameter.Saturation;
			((ModelController)(object)this).SetSaturation(saturation);
			if (characterParameter.IsEnabledFaceDirectionalLight)
			{
				UseOriginalDirectionalLight useOriginalDirectionalLight = characterParameter.useOriginalDirectionalLight;
				Vector3 originalDirectionalLightDir = characterParameter.originalDirectionalLightDir;
				((ModelController)(object)this).SetFaceDirectionalLightAngle(useOriginalDirectionalLight, originalDirectionalLightDir);
			}
		}
		UpdateWarmupCysring(characterParameter);
		UpdateStoryRaceCircleShadow(characterParameter);
		UpdateLayer(characterParameter);
	}

	private void UpdateStoryRaceCircleShadow(CharacterParameter characterParameter)
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Expected Obj, but got Unknown
		//IL_0046: Expected VT, but got Obj
		//IL_0117: Expected I, but got Obj
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Expected Obj, but got Unknown
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Expected Obj, but got Unknown
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Expected Obj, but got Unknown
		//IL_01bd: Expected Obj, but got I
		//IL_01cb: Expected Obj, but got I
		//IL_01d9: Expected Obj, but got I
		//IL_0175: Expected VT, but got Obj
		//IL_017d: Expected VT, but got Obj
		//IL_0185: Expected VT, but got Obj
		Gallop.Model.Component.RaceShadowController raceShadowController = _raceShadowController;
		if (raceShadowController == null)
		{
			return;
		}
		Gallop.Model.Component.RaceShadowController raceShadowController3;
		object obj2;
		object obj3;
		object obj4;
		if (characterParameter.IsShadowOverride)
		{
			object obj = characterParameter + 744;
			Color color = (Color)obj;
			((ShadowController)raceShadowController)._color = color;
			Gallop.Model.Component.RaceShadowController raceShadowController2 = _raceShadowController;
			ShadowType shadowType = characterParameter.ShadowType;
			raceShadowController2.SetShadowType(shadowType);
			raceShadowController3 = _raceShadowController;
			obj2 = characterParameter + 716;
			obj3 = characterParameter + 728;
			obj4 = characterParameter + 704;
		}
		else
		{
			raceShadowController.ResetColor();
			raceShadowController3 = _raceShadowController;
			bool isOffset = raceShadowController3._isOffset;
			bool isShadowOverride = characterParameter.IsShadowOverride;
			if (isShadowOverride == isOffset)
			{
				goto IL_011c;
			}
			nint num = (nint)typeof(Math);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v260 @ X0_v10 (Il2CppClass<Gallop.Math>)+B8]");
			nint num2 = 0;
			obj4 = num2 + 8;
			obj3 = num2 + 196;
			obj2 = num2 + 76;
		}
		Vector3 scale = (Vector3)obj2;
		Quaternion rotation = (Quaternion)obj3;
		Vector3 position = (Vector3)obj4;
		raceShadowController3.SetOffset(position, rotation, scale);
		goto IL_011c;
		IL_011c:
		Gallop.Model.Component.RaceShadowController raceShadowController4 = _raceShadowController;
		bool isShadowOverride2 = characterParameter.IsShadowOverride;
		raceShadowController4.set_IsOffset(isShadowOverride2);
	}

	private void UpdateWarmupCysring(CharacterParameter characterParameter)
	{
		//IL_021b: Expected Obj, but got I
		//IL_00a7: Expected F4, but got I4
		float warmupCyspringTime = _warmupCyspringTime;
		float warmupCyspringTime2 = characterParameter.WarmupCyspringTime;
		if (!Math.IsFloatEqualLight(warmupCyspringTime, warmupCyspringTime2))
		{
			bool enable;
			float length;
			ModelController modelController;
			if (characterParameter.DoWarmupCyspring)
			{
				((ModelController)(object)this).ReserveWarmingUpCySpring(0.5f, 0, (System.Action)null);
				enable = true;
				length = 0f;
				modelController = (ModelController)(object)this;
			}
			else
			{
				enable = false;
				length = 1f;
				modelController = (ModelController)(object)this;
			}
			modelController.SetSuppression(enable, length);
			float warmupCyspringTime3 = characterParameter.WarmupCyspringTime;
			_warmupCyspringTime = warmupCyspringTime3;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ X0 (Gallop.RaceModelController)+330]");
		object obj = 0;
		bool isAffectOwnerRotationCySpring = characterParameter.IsAffectOwnerRotationCySpring;
		if (characterParameter.IsUpdateEnableTailCySpring || characterParameter.IsUpdateSpecifyIndividualBone)
		{
			bool enableTailCySpring = characterParameter.EnableTailCySpring;
			SetEnableTailCySpring(enableTailCySpring);
			characterParameter.IsUpdateEnableTailCySpring = false;
		}
		if (characterParameter.IsUpdateEnableHeadCySpring || characterParameter.IsUpdateSpecifyIndividualBone)
		{
			bool enableHeadCySpring = characterParameter.EnableHeadCySpring;
			((ModelController)(object)this).SetEnableHeadCySpring(enableHeadCySpring);
			characterParameter.IsUpdateEnableHeadCySpring = false;
		}
		if (characterParameter.IsUpdateEnableBodyCySpring || characterParameter.IsUpdateSpecifyIndividualBone)
		{
			bool enableBodyCySpring = characterParameter.EnableBodyCySpring;
			SetEnableBodyCySpring(enableBodyCySpring);
			characterParameter.IsUpdateEnableBodyCySpring = false;
		}
		UpdateSpecifyIndividualBone(characterParameter);
	}

	public void UpdateSpecifyIndividualBone(CharacterParameter characterParameter)
	{
		if (characterParameter.EnableSpecifyIndividualBone)
		{
			List<string> targetCySpringBornNameList = characterParameter.TargetCySpringBornNameList;
			List<bool> targetCySpringBornEnableList = characterParameter.TargetCySpringBornEnableList;
			int num = targetCySpringBornNameList._size;
			int size = targetCySpringBornEnableList._size;
			int num2 = num - size;
			bool flag = num2 < 0;
			int num3 = num ^ size;
			int num4 = num ^ num2;
			int num5 = num3 & num4;
			bool flag2 = num5 < 0;
			if (flag == flag2)
			{
				num = size;
			}
			int num6 = num - 1;
			if (num >= 1)
			{
				int num7 = 0;
				while (true)
				{
					bool enable = targetCySpringBornEnableList.get_Item(num7);
					List<string> targetCySpringBornNameList2 = characterParameter.TargetCySpringBornNameList;
					string boneName = targetCySpringBornNameList2.get_Item(num7);
					((ModelController)(object)this).SetEnableCySpringBone(enable, boneName, false);
					if (num6 == num7)
					{
						break;
					}
					targetCySpringBornEnableList = characterParameter.TargetCySpringBornEnableList;
					num7++;
				}
			}
		}
		characterParameter.IsUpdateSpecifyIndividualBone = false;
	}

	public void ResetWarmupCyspringTime()
	{
		_warmupCyspringTime = -1f;
	}

	public virtual void SetLayerToRenderer(LayerIndex layerIndex)
	{
		int layer = GraphicSettings.GetLayer((LayerIndex)layerIndex);
		((ModelControllerBehaviour)(object)this).SetLayerToRenderer(layerIndex);
		Gallop.Model.Component.RaceShadowController raceShadowController = _raceShadowController;
		if (raceShadowController == null)
		{
			return;
		}
		UnityEngine.Renderer[] shadowRendererArray = ((ShadowController)raceShadowController)._shadowRendererArray;
		if (shadowRendererArray == null)
		{
			return;
		}
		int num = shadowRendererArray.Length;
		if (num >= 1)
		{
			int num2 = 0;
			int num3;
			do
			{
				Component component = shadowRendererArray[num2];
				GameObject gameObject = component.get_gameObject();
				gameObject.set_layer(layer);
				num3 = shadowRendererArray.Length;
				num2++;
			}
			while (num2 < num3);
		}
	}

	public void RestoreLayer()
	{
		//IL_0051: Expected I, but got Obj
		//IL_002c: Expected I, but got Obj
		//IL_0034: Expected Obj, but got I
		//IL_0066: Expected Obj, but got I
		//IL_0076: Expected Obj, but got I
		//IL_000a: Expected I, but got Obj
		//IL_001a: Expected Obj, but got I
		bool isTransparent = _isTransparent;
		nint num = (nint)typeof(global::RaceModelController);
		while (true)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v44 @ X0_v3 (Il2CppClass<RaceModelController>)+B8]");
			nint num2 = 0;
			if (isTransparent)
			{
				nint num3 = (nint)this;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v46 @ X8_v4 (Il2CppStaticFields<RaceModelController>)+4]");
				object obj = 0;
				nint num4 = num3;
			}
			else
			{
				nint num4 = (nint)this;
				object obj = num2;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v53 @ X9_v1 (Il2CppClass<Gallop.RaceModelController>)+178]");
			object obj2 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v53 @ X9_v1 (Il2CppClass<Gallop.RaceModelController>)+180]");
			object obj3 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v54 @ X3_v1 (should have been resolved before IL gen)");
		}
	}

	public void SetRendererEnable(int rendererHash, bool isEnable)
	{
		//IL_006a: Expected Obj, but got I
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ X0 (Gallop.RaceModelController)+80]");
		Gallop.Model.Component.RendererHolder rendererHolder = (Gallop.Model.Component.RendererHolder)0;
		if (rendererHolder != null)
		{
			Renderer renderer = rendererHolder.FindRenderer(rendererHash);
			if (!(renderer == null))
			{
				((UnityEngine.Renderer)(object)renderer).set_enabled(isEnable);
			}
		}
	}

	private void UpdateStoryRaceFace(CharacterParameter characterParameter)
	{
		//IL_0024: Expected VT, but got I4
		//IL_005a: Expected Obj, but got I
		//IL_00ba: Expected Obj, but got I
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @AC26C80");
		bool enableEye = characterParameter.enableEye;
		UpdateRaceFaceContext faceParameter = (UpdateRaceFaceContext)enableEye;
		float earWeight = characterParameter.earWeight;
		Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"REV64_2S\"");
		SetFaceFromContext(ref faceParameter);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ X0 (Gallop.RaceModelController)+1E0]");
		object obj = 0;
		if (obj != null)
		{
			bool mayuVisible = _mayuVisible;
			bool mayuVisible2 = characterParameter.mayuVisible;
			if (mayuVisible != mayuVisible2)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ X0 (Gallop.RaceModelController)+E8]");
				CharaPartsHolder charaPartsHolder = (CharaPartsHolder)0;
				_mayuVisible = mayuVisible2;
				bool flag = !mayuVisible2;
				bool isMayuVisible = !flag;
				charaPartsHolder.set_IsMayuVisible(isMayuVisible);
			}
		}
		bool usePartsScale = characterParameter.UsePartsScale;
		((ModelController)(object)this).SetFacePartsScaleEnabled(usePartsScale);
	}

	public void UpdateTransform(IHorseRaceInfo horse, CharacterParameter characterParameter)
	{
		UpdateStoryRaceMotion(horse, characterParameter);
		UpdateStoryRaceCySpringWind(characterParameter);
		UpdateStoryRaceTransform(horse, characterParameter);
		UpdateStoryRaceFace(characterParameter);
		UpdateStoryRacePrefab(characterParameter);
		UpdateEyeReflectionCamera(characterParameter);
	}

	private void UpdateStoryRacePrefab(CharacterParameter characterParameter)
	{
		//IL_0177: Unknown result type (might be due to invalid IL or missing references)
		//IL_017c: Expected I4, but got Unknown
		List<PrefabInfo> storyPrefabInfoList = _storyPrefabInfoList;
		int size = storyPrefabInfoList._size;
		int version = storyPrefabInfoList._version;
		int version2 = version + 1;
		storyPrefabInfoList._size = 0;
		storyPrefabInfoList._version = version2;
		if (size >= 1)
		{
			PrefabInfo[] items = storyPrefabInfoList._items;
			Array.Clear(items, 0, size);
		}
		List<PrefabInfo> prefabInfoList = characterParameter.PrefabInfoList;
		global::Enumerator<PrefabInfo> enumerator = prefabInfoList.GetEnumerator();
		PrefabInfo prefabInfo = default;
		while (enumerator.MoveNext())
		{
			List<PrefabInfo> storyPrefabInfoList2 = _storyPrefabInfoList;
			int version3 = storyPrefabInfoList2._version;
			PrefabInfo current = enumerator._current;
			bool isPlayEffect = prefabInfo.IsPlayEffect;
			PrefabInfo[] items2 = storyPrefabInfoList2._items;
			int version4 = version3 + 1;
			storyPrefabInfoList2._version = version4;
			int size2 = storyPrefabInfoList2._size;
			int num = items2.Length;
			if (size2 < num)
			{
				int size3 = size2 + 1;
				int num2 = size2 << 4;
				int num3 = items2 + num2;
				storyPrefabInfoList2._size = size3;
			}
			else
			{
				storyPrefabInfoList2.AddWithResize(current);
			}
		}
		enumerator.Dispose();
	}

	public void UpdateOtherCharacter(CharacterParameter characterParameter)
	{
		UpdateStoryRaceOtherCharacterMotion(characterParameter);
		UpdateStoryRaceCySpringWind(characterParameter);
		UpdateStoryRaceOtherCharacterTransform(characterParameter);
		UpdateStoryRaceFace(characterParameter);
		UpdateStoryRacePrefab(characterParameter);
		UpdateEyeReflectionCamera(characterParameter);
	}

	private void UpdateStoryRaceOtherCharacterMotion(CharacterParameter characterParameter)
	{
		if (characterParameter.isRunMotion)
		{
			if (characterParameter.IsSetSpecialMotion)
			{
				Transform positionNode = ((ModelController)(object)this).get_PositionNode();
				Quaternion qUATERNION_IDENTITY = Math.QUATERNION_IDENTITY;
				positionNode.set_localRotation(qUATERNION_IDENTITY);
				_curMotion = RaceMotionId.Count;
				characterParameter.IsSetSpecialMotion = false;
			}
			if (characterParameter.IsSpecialMotion)
			{
				float motionHeadTime = characterParameter.MotionHeadTime;
				float motionKeyTotalTime = characterParameter.MotionKeyTotalTime;
				float motionKeyTime = characterParameter.MotionKeyTime;
				SetAnimationSpeed(0f);
				RacePlayableAnimation raceAnimation = _raceAnimation;
				AnimationClip specialMotion = characterParameter.SpecialMotion;
				float num = motionHeadTime + motionKeyTotalTime;
				float startTime = num + motionKeyTime;
				raceAnimation.PlayOneShot(specialMotion, startTime);
			}
		}
		UpdateStoryRaceSecondaryMotion(characterParameter);
	}

	private void UpdateStoryRaceOtherCharacterTransform(CharacterParameter characterParameter)
	{
		//IL_0022: Expected Obj, but got I
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Expected VT, but got Unknown
		//IL_05ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f2: Expected VT, but got Unknown
		//IL_04fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0500: Expected Obj, but got Unknown
		//IL_029e: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a3: Expected I4, but got Unknown
		//IL_02e1: Expected Obj, but got I
		//IL_0304: Unknown result type (might be due to invalid IL or missing references)
		//IL_0309: Expected I4, but got Unknown
		//IL_0373: Unknown result type (might be due to invalid IL or missing references)
		//IL_0378: Expected I4, but got Unknown
		//IL_03c5: Expected Obj, but got I
		//IL_03ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f2: Expected I4, but got Unknown
		//IL_042f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0434: Expected I4, but got Unknown
		//IL_0444: Expected Obj, but got I
		//IL_045a: Unknown result type (might be due to invalid IL or missing references)
		//IL_045f: Expected I4, but got Unknown
		//IL_0474: Expected Obj, but got I
		//IL_0489: Expected Obj, but got I
		//IL_04bd: Expected F4, but got VT
		Quaternion rotationOffset = characterParameter.rotationOffset;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [characterParameter @ X1 (CharacterParameter)+40]");
		object obj = 0;
		Vector3 vector = Quaternion.Internal_ToEulerRad(rotationOffset);
		Vector3 vector2 = (Vector3)(rotationOffset * 57.29578f);
		float num = (float)obj * 57.29578f;
		Vector3 vector3 = Quaternion.Internal_MakePositive(vector2);
		Quaternion rotation;
		Vector3 position;
		if (!characterParameter.IsClipAnimation)
		{
			Transform positionNode = ((ModelController)(object)this).get_PositionNode();
			Vector3 localPosition = positionNode.get_localPosition();
			Transform positionNode2 = ((ModelController)(object)this).get_PositionNode();
			Quaternion localRotation = positionNode2.get_localRotation();
			CalcTransform(characterParameter, vector2, (Quaternion)vector2, vector2, out var resultPosition, out var resultRotation);
			rotation = resultRotation;
			position = resultPosition;
		}
		else
		{
			Vector3 vECTOR3_ZERO = Math.VECTOR3_ZERO;
			Quaternion qUATERNION_IDENTITY = Math.QUATERNION_IDENTITY;
			CalcTransform(characterParameter, vECTOR3_ZERO, qUATERNION_IDENTITY, vector2, out var resultPosition2, out var resultRotation2);
			rotation = resultRotation2;
			position = resultPosition2;
		}
		((ModelController)(object)this).SetTransform(position, rotation);
		Quaternion quaternion = (Quaternion)(vector2 * ((float)System.Math.PI / 180f));
		float num2 = num * ((float)System.Math.PI / 180f);
		Quaternion quaternion2 = Quaternion.Internal_FromEulerRad((Vector3)quaternion);
		_positionNodeLocalRotation = quaternion;
		_ = 0;
		int addLocalRotationFlag = characterParameter.AddLocalRotationFlag;
		_addLocalRotationFlag = addLocalRotationFlag;
		int num3 = 2;
		Quaternion[] addLocalRotation2;
		do
		{
			Quaternion[] addLocalRotation = characterParameter.AddLocalRotation;
			int num4 = num3 - 2;
			addLocalRotation2 = _addLocalRotation;
			int num5 = num3 - 2;
			Quaternion quaternion3 = addLocalRotation[num5];
			int num6 = num3 - 2;
			addLocalRotation2[num6] = quaternion3;
			num3++;
		}
		while (num3 != 7);
		_nameNodeParameterNum = 0;
		int nodeParameterNum = characterParameter.NodeParameterNum;
		if (nodeParameterNum >= 1)
		{
			Quaternion rotation2 = default;
			rotation2.x = rotation2.x;
			int num7 = 0;
			int num8 = 0;
			Quaternion[] array = addLocalRotation2;
			bool flag3;
			do
			{
				NameNodeParam[] nodeParameterArray = characterParameter.NodeParameterArray;
				Dictionary<int, InitializeNodeTransform> initialNodeTransform = _initialNodeTransform;
				NameNodeParam nameNodeParam = nodeParameterArray[num7];
				int nameHash = nameNodeParam.NameHash;
				bool flag = initialNodeTransform.TryGetValue(nameHash, out var _);
				bool flag2 = !flag;
				rotation2.x = rotation2.x;
				if (!flag2)
				{
					NodeParameter[] nameNodeParameter = _nameNodeParameter;
					int nameNodeParameterNum = _nameNodeParameterNum;
					int num9 = nameNodeParameterNum * 56;
					int num10 = nameNodeParameter + num9;
					NameNodeParam[] nodeParameterArray2 = characterParameter.NodeParameterArray;
					NameNodeParam nameNodeParam2 = nodeParameterArray2[num7];
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [arrayElement @ ARRAYELEM (NameNodeParam)+C]");
					object obj2 = 0;
					Vector3 position2 = nameNodeParam2.Position;
					int num11 = nameNodeParameterNum * 56;
					int num12 = nameNodeParameter + num11;
					NodeParameter[] nameNodeParameter2 = _nameNodeParameter;
					NameNodeParam[] nodeParameterArray3 = characterParameter.NodeParameterArray;
					NameNodeParam nameNodeParam3 = nodeParameterArray3[num7];
					rotation2 = nameNodeParam3.Rotation;
					int num13 = nameNodeParameterNum * 56;
					int num14 = nameNodeParameter2 + num13;
					NodeParameter[] nameNodeParameter3 = _nameNodeParameter;
					NameNodeParam[] nodeParameterArray4 = characterParameter.NodeParameterArray;
					NameNodeParam nameNodeParam4 = nodeParameterArray4[num7];
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [arrayElement @ ARRAYELEM (NameNodeParam)+28]");
					object obj3 = 0;
					Vector3 scale = nameNodeParam4.Scale;
					int num15 = nameNodeParameterNum * 56;
					int num16 = nameNodeParameter3 + num15;
					NodeParameter[] nameNodeParameter4 = _nameNodeParameter;
					NameNodeParam[] nodeParameterArray5 = characterParameter.NodeParameterArray;
					int num4 = nodeParameterArray5 + num8;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v637 @ X10_v7 (System.Int32)+4C]");
					array = (Quaternion[])0;
					int num17 = nameNodeParameterNum * 56;
					int num18 = nameNodeParameter4 + num17;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v637 @ X10_v7 (System.Int32)+4D]");
					object obj4 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v637 @ X10_v7 (System.Int32)+4E]");
					object obj5 = 0;
					int nameNodeParameterNum2 = _nameNodeParameterNum;
					int nameNodeParameterNum3 = nameNodeParameterNum2 + 1;
					_nameNodeParameterNum = nameNodeParameterNum3;
					rotation2.x = (float)rotation2;
				}
				int nodeParameterNum2 = characterParameter.NodeParameterNum;
				num7++;
				num8 += 48;
				flag3 = num7 < nodeParameterNum2;
				rotation2.x = rotation2.x;
			}
			while (flag3);
		}
		UpdateMaterialPropertyBlockFromCharacterParameter(characterParameter);
		if (characterParameter.isEnabledToon)
		{
			object obj6 = characterParameter + 584;
			object obj7 = obj6;
			float eyeToonStep = characterParameter.EyeToonStep;
			float saturation = characterParameter.Saturation;
			((ModelController)(object)this).SetSaturation(saturation);
			if (characterParameter.IsEnabledFaceDirectionalLight)
			{
				UseOriginalDirectionalLight useOriginalDirectionalLight = characterParameter.useOriginalDirectionalLight;
				Vector3 originalDirectionalLightDir = characterParameter.originalDirectionalLightDir;
				((ModelController)(object)this).SetFaceDirectionalLightAngle(useOriginalDirectionalLight, originalDirectionalLightDir);
			}
		}
		UpdateWarmupCysring(characterParameter);
		UpdateStoryRaceCircleShadow(characterParameter);
		UpdateLayer(characterParameter);
	}

	private void UpdateLayer(CharacterParameter characterParameter)
	{
		if (!characterParameter.isProbeColor)
		{
			return;
		}
		bool isTransparent = characterParameter.IsTransparent;
		bool isTransparent2 = _isTransparent;
		LayerIndex layerToRenderer;
		if (isTransparent)
		{
			if (isTransparent2)
			{
				goto IL_00a8;
			}
			layerToRenderer = global::RaceModelController.static_4;
		}
		else
		{
			if (!isTransparent2)
			{
				goto IL_00a8;
			}
			layerToRenderer = global::RaceModelController.static_0;
		}
		SetLayerToRenderer(layerToRenderer);
		goto IL_00a8;
		IL_00a8:
		bool isTransparent3 = characterParameter.IsTransparent;
		_isTransparent = isTransparent3;
	}

	private static void CalcFinalRot(float horseRotY, float horseRotZ, ref Quaternion laneRot, out Quaternion retRot)
	{
		//IL_005e: Expected VT, but got I4
		float x = laneRot.x;
		float y = laneRot.y;
		float z = laneRot.z;
		float w = laneRot.w;
		float num = horseRotY * ((float)System.Math.PI / 180f);
		float num2 = horseRotZ * ((float)System.Math.PI / 180f);
		Quaternion quaternion = Quaternion.Internal_FromEulerRad((Vector3)0);
		float num3 = w * 0f;
		float num4 = x * num;
		float num5 = w * num;
		float num6 = y * num;
		float num7 = x * 0f;
		float num8 = w * num2;
		float num9 = w * num;
		float num10 = z * num;
		float num11 = y * num2;
		float num12 = z * num;
		float num13 = z * 0f;
		float num14 = x * num;
		float num15 = y * num;
		float num16 = num3 + num4;
		float num17 = num5 + num6;
		float num18 = num8 + num10;
		float num19 = num9 - num7;
		float num20 = x * num2;
		float num21 = y * 0f;
		float num22 = z * num2;
		float num23 = num11 + num16;
		float num24 = num13 + num17;
		float num25 = num14 + num18;
		float num26 = num19 - num15;
		float x2 = num23 - num12;
		float y2 = num24 - num20;
		float z2 = num25 - num21;
		float w2 = num26 - num22;
		retRot.x = x2;
		retRot.y = y2;
		retRot.z = z2;
		retRot.w = w2;
	}

	public void UpdateTransform(IHorseRaceInfo horse)
	{
		//IL_00cc: Expected F4, but got VT
		//IL_0017: Unsupported input type for neg.
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Expected F4, but got Unknown
		//IL_0036: Expected F4, but got VT
		float rotY = horse.GetRotY();
		float rotZ = horse.GetRotZ();
		float curveRotZ = horse.GetCurveRotZ();
		Quaternion quaternion = default;
		float num = (float)quaternion + (float)quaternion;
		Quaternion rotationFacingFront = horse.GetRotationFacingFront();
		Quaternion laneRot = quaternion;
		CalcFinalRot((float)quaternion, num, ref laneRot, out var retRot);
		Vector3 position = horse.GetPosition();
		((ModelController)(object)this).SetTransform((Vector3)quaternion, retRot);
		float slopeAngle = horse.get_SlopeAngle();
		Gallop.Model.Component.RaceShadowController raceShadowController = _raceShadowController;
		if (raceShadowController != null)
		{
			float num2 = 0f - num;
			float num3 = 0 - quaternion;
			raceShadowController.<RotationZ>k__BackingField = num2;
			raceShadowController.<RotationX>k__BackingField = (float)quaternion;
			raceShadowController.<RotationY>k__BackingField = num3;
		}
		SlopeType slopeType = horse.get_SlopeType();
		_slopeType = slopeType;
		if (RaceUtil.IsPlayingDynamicCamera())
		{
			UpdateCollectTailLengthForDynamicCamera(horse);
		}
	}

	private Transform GetTailSpringBoneRoot()
	{
		CySpringRootBone[] tailSpringChache = _tailSpringChache;
		Transform result;
		if (tailSpringChache != null)
		{
			int num = tailSpringChache.Length;
			if (num >= 1)
			{
				CySpringRootBone cySpringRootBone = tailSpringChache[0];
				List<CySpringBoneBase> childBoneList = cySpringRootBone._childBoneList;
				bool flag = childBoneList == null;
				result = (Transform)(object)childBoneList;
				if (!flag)
				{
					int size = childBoneList._size;
					if (size < 1)
					{
						goto IL_00c9;
					}
					CySpringBoneBase cySpringBoneBase = childBoneList.get_Item(0);
					result = cySpringBoneBase._transform;
				}
				goto IL_00fa;
			}
		}
		goto IL_00c9;
		IL_00fa:
		return result;
		IL_00c9:
		result = null;
		goto IL_00fa;
	}

	public void UpdateCollectTailLengthForDynamicCamera(IHorseRaceInfo horseInfo)
	{
		//IL_02aa: Invalid comparison between F4 and I4
		//IL_02e0: Expected VT, but got F8
		//IL_01a8: Invalid comparison between F4 and I4
		if (!MonoSingleton<RaceManager>.HasInstance())
		{
			return;
		}
		RaceManager instance = MonoSingleton<RaceManager>.get_Instance();
		RaceState state = instance.get_State();
		if (state != (RaceState)4)
		{
			RaceManager instance2 = MonoSingleton<RaceManager>.get_Instance();
			RaceState state2 = instance2.get_State();
			if (state2 != (RaceState)5)
			{
				return;
			}
		}
		RaceManager instance3 = MonoSingleton<RaceManager>.get_Instance();
		IHorseRaceInfo playerHorseInfo = instance3.GetPlayerHorseInfo();
		int horseIndex = horseInfo.get_HorseIndex();
		int horseIndex2 = playerHorseInfo.get_HorseIndex();
		if (horseIndex == horseIndex2)
		{
			return;
		}
		CySpringRootBone[] tailSpringChache = _tailSpringChache;
		if (tailSpringChache == null)
		{
			return;
		}
		int num = tailSpringChache.Length;
		if (num < 1)
		{
			return;
		}
		Transform tailSpringBoneRoot = GetTailSpringBoneRoot();
		float distance = horseInfo.GetDistance();
		float distance2 = playerHorseInfo.GetDistance();
		float num3 = default;
		float num2 = num3 - num3;
		float laneDistance = horseInfo.GetLaneDistance();
		float laneDistance2 = playerHorseInfo.GetLaneDistance();
		double num8;
		if (num2 > 0f && num2 < 1.8f)
		{
			float num4 = System.Math.Abs(num3);
			if (num4 < 1f / 18f)
			{
				float num5 = num2 + -1.2f;
				float val = num5 / 0.5999999f;
				float num6 = System.Math.Max(val, 0f);
				float num7 = System.Math.Min(num6, 1f);
				if (!(num6 < 0f))
				{
				}
				num8 = 1.0;
				goto IL_02d3;
			}
		}
		num8 = 1.0;
		goto IL_02d3;
		IL_02d3:
		tailSpringBoneRoot.set_localScale((Vector3)num8);
	}

	public static void CalcTransform(CharacterParameter characterParameter, Vector3 position, Quaternion rotation, Vector3 offsetAngle, out Vector3 resultPosition, out Quaternion resultRotation)
	{
		//IL_000d: Expected F4, but got VT
		//IL_0049: Expected Obj, but got I
		//IL_0075: Expected Obj, but got I
		//IL_00c7: Expected VT, but got I4
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Expected Obj, but got Unknown
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Expected Obj, but got Unknown
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Expected Obj, but got Unknown
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Expected Obj, but got Unknown
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0160: Expected I4, but got Unknown
		//IL_0178: Unknown result type (might be due to invalid IL or missing references)
		//IL_017d: Expected I4, but got Unknown
		//IL_01e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e5: Expected I4, but got Unknown
		//IL_01ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f3: Expected I4, but got Unknown
		resultPosition.x = (float)position;
		float num = default;
		resultPosition.y = num;
		float num2 = default;
		resultPosition.z = num2;
		Vector3 positionOffset = characterParameter.positionOffset;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [characterParameter @ X0 (CharacterParameter)+34]");
		object obj = 0;
		float x = (float)position + (float)positionOffset;
		resultPosition.x = x;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [characterParameter @ X0 (CharacterParameter)+30]");
		object obj2 = 0;
		float z = num2 + (float)obj;
		float y = num + (float)obj2;
		resultPosition.y = y;
		resultPosition.z = z;
		object obj3 = default;
		float num3 = (float)obj3 * ((float)System.Math.PI / 180f);
		Quaternion quaternion = Quaternion.Internal_FromEulerRad((Vector3)0);
		float num4 = (float)rotation * ((float)System.Math.PI / 180f);
		object obj5 = default;
		object obj4 = obj5 * 0;
		object obj6 = default;
		float num5 = (float)obj6 * ((float)System.Math.PI / 180f);
		float num6 = (float)obj5 * num3;
		object obj8 = default;
		object obj7 = obj8 * 0;
		object obj9 = obj6 * 0;
		object obj10 = rotation * 0;
		float num7 = (float)obj8 * ((float)System.Math.PI / 180f);
		float num8 = (float)obj5 * ((float)System.Math.PI / 180f);
		int num9 = obj5 * 0;
		float num10 = (float)obj8 * num3;
		int num11 = rotation * 0;
		float num12 = (float)rotation * num3;
		float num13 = (float)obj6 * num3;
		float num14 = num4 + (float)obj4;
		float num15 = num5 + num6;
		float num16 = num7 + (float)num9;
		float num17 = num8 - (float)obj10;
		int num18 = obj6 * 0;
		int num19 = obj8 * 0;
		float num20 = num10 + num14;
		float num21 = (float)num11 + num15;
		float num22 = (float)obj9 + num16;
		float num23 = num17 - num13;
		float x2 = num20 - (float)num18;
		float y2 = num21 - (float)obj7;
		float z2 = num22 - num12;
		float w = num23 - (float)num19;
		resultRotation.x = x2;
		resultRotation.y = y2;
		resultRotation.z = z2;
		resultRotation.w = w;
	}

	public unsafe static void CalcTransform(IHorseRaceInfo horse, CharacterParameter characterParameter, out float horseRotY, out float horseRotZ, out Vector3 position, out Quaternion rotation)
	{
		//IL_0617: Expected Obj, but got I
		//IL_0627: Expected Obj, but got I
		//IL_063d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0642: Expected VT, but got Unknown
		//IL_039e: Expected F4, but got VT
		//IL_009f: Expected Obj, but got I
		//IL_00af: Expected Obj, but got I
		//IL_00bf: Expected Obj, but got I
		//IL_0562: Expected VT, but got F4
		//IL_059f: Expected Obj, but got I
		//IL_00ed: Expected VT, but got I4
		//IL_015c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0161: Expected I4, but got Unknown
		//IL_0188: Unknown result type (might be due to invalid IL or missing references)
		//IL_018d: Expected I4, but got Unknown
		//IL_0202: Unknown result type (might be due to invalid IL or missing references)
		//IL_0207: Expected I4, but got Unknown
		//IL_0210: Unknown result type (might be due to invalid IL or missing references)
		//IL_0215: Expected I4, but got Unknown
		//IL_023b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0240: Expected I4, but got Unknown
		//IL_0275: Unknown result type (might be due to invalid IL or missing references)
		//IL_027a: Expected I4, but got Unknown
		PositionType positionType = characterParameter.positionType;
		bool flag = positionType != PositionType.No;
		IHorseRaceInfo horseRaceInfo = horse;
		if (!flag)
		{
			RaceManager instance = MonoSingleton<RaceManager>.get_Instance();
			int positionValue = characterParameter.positionValue;
			IHorseRaceInfo horseInfo = instance.GetHorseInfo(positionValue);
			horseRaceInfo = horseInfo;
		}
		float rotY = horse.GetRotY();
		float num = default;
		horseRotY.m_value = num;
		float rotZ = horse.GetRotZ();
		horseRotZ.m_value = num;
		if (characterParameter.IsBank)
		{
			float curveRotZ = horse.GetCurveRotZ();
			float value = num + num;
			horseRotZ.m_value = value;
		}
		Quaternion rotationOffset = characterParameter.rotationOffset;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [characterParameter @ X1 (CharacterParameter)+3C]");
		object obj = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [characterParameter @ X1 (CharacterParameter)+40]");
		object obj2 = 0;
		Vector3 vector = Quaternion.Internal_ToEulerRad(rotationOffset);
		Vector3 euler = (Vector3)(rotationOffset * 57.29578f);
		float num2 = (float)obj * 57.29578f;
		float num3 = (float)obj2 * 57.29578f;
		Vector3 vector2 = Quaternion.Internal_MakePositive(euler);
		float num4 = (float)Math.QUATERNION_IDENTITY;
		float laneRot = default;
		if (characterParameter.IsCalcRotationOld)
		{
			Quaternion rotationOffset2 = characterParameter.rotationOffset;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [characterParameter @ X1 (CharacterParameter)+3C]");
			object obj3 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [characterParameter @ X1 (CharacterParameter)+40]");
			object obj4 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [characterParameter @ X1 (CharacterParameter)+44]");
			object obj5 = 0;
			Quaternion rotationFacingFront = horseRaceInfo.GetRotationFacingFront();
			float num5 = (float)obj5 * num4;
			float num6 = (float)rotationOffset2 * 57.29578f;
			float num7 = (float)obj3 * num3;
			float num8 = (float)obj5 * num3;
			float num9 = (float)obj4 * 57.29578f;
			float num10 = num5 + num6;
			float num11 = (float)obj4 * num2;
			float num12 = (float)rotationOffset2 * num2;
			float num13 = num8 + num9;
			float num14 = num7 + num10;
			float num15 = (float)obj3 * num4;
			float num16 = num12 + num13;
			float x = num14 - num11;
			num3 = num16 - num15;
			((Quaternion*)(&laneRot))->x = x;
			((Quaternion*)(&laneRot))->x = ((Quaternion*)(&laneRot))->x;
		}
		else
		{
			Quaternion rotationFacingFront2 = horseRaceInfo.GetRotationFacingFront();
			laneRot.m_value = num4;
			((Quaternion*)(&laneRot))->x = laneRot.m_value;
		}
		float value2 = horseRotY.m_value;
		float value3 = horseRotZ.m_value;
		CalcFinalRot(value2, value3, ref *(Quaternion*)(&laneRot), out rotation);
		Vector3 position2 = horseRaceInfo.GetPosition();
		position.x = value2;
		position.y = value3;
		position.z = num3;
		float x2 = rotation.x;
		float w = rotation.w;
		Vector3 positionOffset = characterParameter.positionOffset;
		Vector3 vector3 = (Quaternion)x2 * positionOffset;
		float x3 = position.x;
		float x4 = x3 + x2;
		position.x = x4;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [characterParameter @ X1 (CharacterParameter)+30]");
		object obj6 = 0;
		float y = position.y;
		float y2 = y + (float)obj6;
		position.y = y2;
		if (!characterParameter.IsCalcRotationOld)
		{
			float num17 = num2 * ((float)System.Math.PI / 180f);
			Quaternion quaternion = Quaternion.Internal_FromEulerRad((Vector3)0);
			float x5 = rotation.x;
			float y3 = rotation.y;
			float z = rotation.z;
			float w2 = rotation.w;
			float num18 = w * x5;
			float num19 = 0f * w2;
			float num20 = num17 * z;
			int num21 = (int)(0 * y3);
			float num22 = w * y3;
			float num23 = num17 * w2;
			int num24 = (int)(0 * x5);
			float num25 = 0f * z;
			float num26 = 0f * y3;
			float num27 = 0f * x5;
			float num28 = num17 * x5;
			float num29 = num17 * y3;
			float num30 = w * z;
			float num31 = w * w2;
			int num32 = (int)(0 * w2);
			int num33 = (int)(0 * z);
			float num34 = num18 + num19;
			float num35 = num22 + num23;
			int num36 = (int)(num30 + num32);
			float num37 = num31 - num27;
			float num38 = num20 + num34;
			float num39 = (float)num24 + num35;
			int num40 = (int)(num26 + num36);
			float num41 = num37 - num29;
			float x6 = num38 - (float)num21;
			float y4 = num39 - num25;
			float z2 = (float)num40 - num28;
			float w3 = num41 - (float)num33;
			rotation.x = x6;
			rotation.y = y4;
			rotation.z = z2;
			rotation.w = w3;
		}
	}

	public static float GetStoryRaceMotionTime(CharacterParameter characterParameter)
	{
		float motionHeadTime = characterParameter.MotionHeadTime;
		float motionKeyTotalTime = characterParameter.MotionKeyTotalTime;
		float motionKeyTime = characterParameter.MotionKeyTime;
		float num = motionHeadTime + motionKeyTotalTime;
		return num + motionKeyTime;
	}

	public static float GetStoryRaceSecondaryMotionTime(CharacterParameter characterParameter)
	{
		float secondaryMotionHeadTime = characterParameter.SecondaryMotionHeadTime;
		float secondaryMotionKeyTotalTime = characterParameter.SecondaryMotionKeyTotalTime;
		float secondaryMotionKeyTime = characterParameter.SecondaryMotionKeyTime;
		float num = secondaryMotionHeadTime + secondaryMotionKeyTotalTime;
		return num + secondaryMotionKeyTime;
	}

	public void UpdateAnimationGoalRun(float deltaTime)
	{
		UpdateMotion(deltaTime);
		PlayableAnimator raceAnimation = _raceAnimation;
		raceAnimation.Evaluate();
		((ModelControllerBehaviour)(object)this).AlterUpdate();
		((ModelControllerBehaviour)(object)this).AlterUpdatePost();
		UpdateCySpringGoalRun();
	}

	private void UpdateCySpringGoalRun()
	{
		//IL_0010: Expected Obj, but got I
		//IL_003d: Expected Obj, but got I
		//IL_005b: Expected Obj, but got I
		//IL_0079: Expected Obj, but got I
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ X0 (Gallop.RaceModelController)+348]");
		object obj = 0;
		if (obj != null)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ X0 (Gallop.RaceModelController)+340]");
			CySpringUpdater cySpringUpdater = (CySpringUpdater)0;
			cySpringUpdater.BeginSimulation();
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ X0 (Gallop.RaceModelController)+340]");
			CySpringUpdater cySpringUpdater2 = (CySpringUpdater)0;
			cySpringUpdater2.EndSimulation();
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ X0 (Gallop.RaceModelController)+340]");
			CySpringUpdater cySpringUpdater3 = (CySpringUpdater)0;
			cySpringUpdater3.AfterEndSimulation();
		}
	}

	public void SetCharaColorEffect(GameObject charaColorEffect)
	{
		_charaColorEffect = charaColorEffect;
		bool hasCharaColorEffect = charaColorEffect != null;
		GameObject charaColorEffect2 = _charaColorEffect;
		_hasCharaColorEffect = hasCharaColorEffect;
		object componentsInChildren = charaColorEffect2.GetComponentsInChildren<ParticleSystem>();
		_charaColorEffectParticleArray = (ParticleSystem[])componentsInChildren;
	}

	public void InitCharaColorEffectPauseController()
	{
		if (_hasCharaColorEffect)
		{
			GameObject charaColorEffect = _charaColorEffect;
			GameObject gameObject = charaColorEffect.get_gameObject();
			ParticlePauseController charaColorEffectPause = new ParticlePauseController(gameObject);
			_charaColorEffectPause = charaColorEffectPause;
		}
	}

	public void SetVisibleCharaColorEffect(bool isVisible)
	{
		if (_hasCharaColorEffect)
		{
			GameObject charaColorEffect = _charaColorEffect;
			GameObject gameObject = charaColorEffect.get_gameObject();
			gameObject.SetActive(isVisible);
		}
	}

	private void PauseCharaColorEffect()
	{
		_charaColorEffectPause?.Pause(isWithChildren: true);
	}

	private void ResumeCharaColorEffect()
	{
		_charaColorEffectPause?.Resume();
	}

	public unsafe void SetCharaColorEffectSpeed(float speed)
	{
		//IL_00bf: Expected I4, but got VT
		//IL_00eb: Expected Obj, but got I4
		int num = default;
		((MainModule*)(&num))->m_ParticleSystem = null;
		ParticleSystem[] charaColorEffectParticleArray = _charaColorEffectParticleArray;
		if (charaColorEffectParticleArray == null)
		{
			return;
		}
		int num2 = 0;
		ParticleSystem[] array = charaColorEffectParticleArray;
		((MainModule*)(&num))->m_ParticleSystem = ((MainModule*)(&num))->m_ParticleSystem;
		while (true)
		{
			int num3 = array.Length;
			if (num2 < num3)
			{
				ParticleSystem particleSystem = array[num2];
				bool isPlaying = particleSystem.get_isPlaying();
				bool flag = !isPlaying;
				((MainModule*)(&num))->m_ParticleSystem = ((MainModule*)(&num))->m_ParticleSystem;
				if (!flag)
				{
					int value = (int)particleSystem.get_main();
					num.m_value = value;
					((MainModule*)(&num))->set_simulationSpeed(speed);
					((MainModule*)(&num))->m_ParticleSystem = (ParticleSystem)num.m_value;
				}
				ParticleSystem[] charaColorEffectParticleArray2 = _charaColorEffectParticleArray;
				num2++;
				array = charaColorEffectParticleArray2;
				((MainModule*)(&num))->m_ParticleSystem = ((MainModule*)(&num))->m_ParticleSystem;
				continue;
			}
			break;
		}
	}

	private static List<string> GetBodyMotionPath(CharacterBuildInfo buildInfo, bool isAllMotionPath, bool isStoryRace, bool isMyHorse)
	{
		RaceInfo raceInfo = RaceManager.<RaceInfo>k__BackingField;
		Rotation rotation = raceInfo.get_Rotation();
		return GetBodyMotionPath(buildInfo, isAllMotionPath, (Rotation)rotation, isStoryRace, isMyHorse);
	}

	private static List<string> GetBodyMotionPath(CharacterBuildInfo buildInfo, bool isAllMotionPath, Rotation rotation, bool isStoryRace, bool myHorse)
	{
		//IL_016e: Expected VT, but got Obj
		//IL_000e: Expected I, but got Obj
		List<string> list = new List<string>();
		<>c__DisplayClass459_0 obj = (<>c__DisplayClass459_0)list;
		bool flag = buildInfo == null;
		CharacterBuildInfo characterBuildInfo = buildInfo;
		if (!flag)
		{
			nint num = (nint)buildInfo;
			characterBuildInfo = ((num != (nint)typeof(EditableCharacterBuildInfo)) ? null : buildInfo);
		}
		RaceSwapMotionData swapAssetData = ResourceManager.LoadOnView<RaceSwapMotionData>("Race/RaceMain/ast_race_swap_motion", ViewId.None);
		if (myHorse)
		{
			int cardId = characterBuildInfo._cardId;
			int dressId = characterBuildInfo._dressId;
			int num2 = <GetBodyMotionPath>g__GetChangeDressID|459_0(cardId, dressId, swapAssetData);
			int dressId2 = characterBuildInfo._dressId;
			if (dressId2 != num2)
			{
				EditableCharacterBuildInfo editableCharacterBuildInfo = new EditableCharacterBuildInfo((EditableCharacterBuildInfo)characterBuildInfo);
				((CharacterBuildInfo)editableCharacterBuildInfo)._dressId = num2;
				<GetBodyMotionPath>g__RegisterMotionAllFromBuildInfo|459_1(editableCharacterBuildInfo, ref obj);
			}
		}
		<GetBodyMotionPath>g__RegisterMotionAllFromBuildInfo|459_1((EditableCharacterBuildInfo)characterBuildInfo, ref obj);
		string characterRaceAddMotionPath = ResourcePath.GetCharacterRaceAddMotionPath();
		list.Add(characterRaceAddMotionPath);
		ResourceManager.UnloadFromView("Race/RaceMain/ast_race_swap_motion", ViewId.None);
		return list;
	}

	private static void AddGateInMotionPath(MotionPathInfo pathInfo, List<string> pathList, EditableCharacterBuildInfo editBuildInfo, RaceSwapMotionData swapData)
	{
		RaceInfo raceInfo = RaceManager.<RaceInfo>k__BackingField;
		RaceType raceType = raceInfo.<RaceType>k__BackingField;
		if (raceType == (RaceType)3)
		{
			return;
		}
		string[] prefixArray = pathInfo.PrefixArray;
		int num = prefixArray.Length;
		bool isSwapData = swapData != null;
		if (num < 1)
		{
			return;
		}
		int num2 = 0;
		do
		{
			if (num2 != 0)
			{
				AddGateInBodyMotionPath(pathList, editBuildInfo, isSwapData, swapData);
			}
			else
			{
				AddGateInFootMotionPath(pathList, editBuildInfo, isSwapData, swapData);
			}
			num2++;
		}
		while (num != num2);
	}

	private static bool IsNeedGateInMotion(RaceType raceType)
	{
		//IL_000e: Expected Obj, but got I4
		object obj = raceType - 3;
		bool flag = obj == null;
		return !flag;
	}

	private static void AddGateInFootMotionPath(List<string> pathList, EditableCharacterBuildInfo editBuildInfo, bool isSwapData, RaceSwapMotionData swapData)
	{
		string[] gateInMotionType = global::RaceModelController.GateInMotionType;
		string position = gateInMotionType[0];
		AddGateInMotionPath(pathList, editBuildInfo, isSwapData, swapData, (DefaultPersonalityType)0, position, RaceSwapCategory.GateInFoot);
	}

	private static void AddGateInBodyMotionPath(List<string> pathList, EditableCharacterBuildInfo editBuildInfo, bool isSwapData, RaceSwapMotionData swapData)
	{
		DefaultPersonalityType raceGateInPersonalityType = ((CharacterBuildInfo)editBuildInfo)._raceGateInPersonalityType;
		string gateInPosition = GetGateInPosition(editBuildInfo);
		AddGateInMotionPath(pathList, editBuildInfo, isSwapData, swapData, raceGateInPersonalityType, gateInPosition, RaceSwapCategory.GateInBody);
	}

	private static void AddGateInMotionPath(List<string> pathList, CharacterBuildInfo editBuildInfo, bool isSwapData, RaceSwapMotionData swapData, DefaultPersonalityType personality, string position, RaceSwapCategory swapCategory)
	{
		//IL_0047: Expected I4, but got I8
		while (true)
		{
			string item = ((!isSwapData) ? ResourcePath.GetCharacterRaceGateInMotionPath(personality, position, -1) : swapData.GetGateInMotionPath(editBuildInfo, personality, position, swapCategory));
			pathList.Add(item);
		}
	}

	private static string GetGateInPosition(EditableCharacterBuildInfo editBuildInfo)
	{
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Expected Obj, but got Unknown
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Expected Obj, but got Unknown
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Expected Obj, but got Unknown
		string[] gateInMotionType = global::RaceModelController.GateInMotionType;
		int gateInMotionNo = editBuildInfo._gateInMotionNo;
		object result;
		if (!editBuildInfo._isPlayer)
		{
			RaceNpcType npcType = ((CharacterBuildInfo)editBuildInfo)._npcType;
			if (npcType != RaceNpcType.Boss)
			{
				int num = editBuildInfo.<GateInPopularity>k__BackingField;
				if (num == 1)
				{
					string[] gateInMotionPosition = global::RaceModelController.GateInMotionPosition;
					result = gateInMotionPosition + 40;
					goto IL_0149;
				}
				if (num != 0)
				{
					return gateInMotionType[gateInMotionNo];
				}
			}
			string[] gateInMotionPosition2 = global::RaceModelController.GateInMotionPosition;
			result = gateInMotionPosition2 + 32;
		}
		else
		{
			string[] gateInMotionPosition3 = global::RaceModelController.GateInMotionPosition;
			result = gateInMotionPosition3 + 48;
		}
		goto IL_0149;
		IL_0149:
		return (string)result;
	}

	private static void AddBodyMotionPath(MotionPathInfo pathInfo, List<string> pathList, bool isAllPath, EditableCharacterBuildInfo editBuildInfo, Rotation rotation, bool isStoryRace, RaceSwapMotionData swapData)
	{
		string category = pathInfo.Category;
		bool isSwapData = swapData != null;
		string[] prefixArray = pathInfo.PrefixArray;
		int num = prefixArray.Length;
		if (num < 1)
		{
			return;
		}
		int num2 = 0;
		int num3;
		do
		{
			string text = prefixArray[num2];
			if (text.Contains("_overRun"))
			{
				AddOverRunPath(pathList, isAllPath, editBuildInfo, rotation, isStoryRace, isSwapData, swapData, text, category);
			}
			else
			{
				AddRunningPath(pathInfo, pathList, editBuildInfo, isSwapData, swapData, text, category);
			}
			num3 = prefixArray.Length;
			num2++;
		}
		while (num2 < num3);
	}

	private static void AddOverRunPath(List<string> pathList, bool isAllPath, EditableCharacterBuildInfo editBuildInfo, Rotation rotation, bool isStoryRace, bool isSwapData, RaceSwapMotionData swapData, string prefix, string category)
	{
		List<string> resultPathList = default;
		bool isSwapData2 = default;
		if (prefix.Contains("_overRun{0:00}"))
		{
			Rotation rotation2;
			string prefix3;
			EditableCharacterBuildInfo buildInfo;
			string category2;
			if (isAllPath)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @46E5B74");
				object arg = default;
				string prefix2 = TextUtil.Format(prefix, arg);
				AddOverRunPath(resultPathList, editBuildInfo, category, prefix2, rotation, isSwapData2, swapData);
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @46E5B74");
				object arg2 = default;
				string text = TextUtil.Format(prefix, arg2);
				rotation2 = rotation;
				prefix3 = text;
				buildInfo = editBuildInfo;
				category2 = category;
			}
			else
			{
				int overRunFinishOrderCategoryMotion = GetOverRunFinishOrderCategoryMotion(editBuildInfo, isStoryRace);
				int num = overRunFinishOrderCategoryMotion;
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @46E5B74");
				object arg3 = default;
				string text2 = TextUtil.Format(prefix, arg3);
				rotation2 = rotation;
				prefix3 = text2;
				buildInfo = editBuildInfo;
				category2 = category;
			}
			AddOverRunPath(resultPathList, buildInfo, category2, prefix3, rotation2, isSwapData2, swapData);
		}
		else
		{
			AddOverRunPath(resultPathList, editBuildInfo, category, prefix, rotation, isSwapData2, swapData);
		}
	}

	private static void AddOverRunPath(List<string> resultPathList, EditableCharacterBuildInfo buildInfo, string category, string prefix, Rotation rotation, bool isSwapData, RaceSwapMotionData swapData)
	{
		string overRunPath = GetOverRunPath(buildInfo, category, prefix, rotation, isSwapData, swapData);
		int version = resultPathList._version;
		string[] items = resultPathList._items;
		int version2 = version + 1;
		resultPathList._version = version2;
		int size = resultPathList._size;
		int num = items.Length;
		if (size < num)
		{
			int size2 = size + 1;
			resultPathList._size = size2;
			items[size] = overRunPath;
		}
		else
		{
			resultPathList.AddWithResize(overRunPath);
		}
	}

	private static string GetOverRunPath(EditableCharacterBuildInfo buildInfo, string category, string prefix, Rotation rotation, bool isSwapData, RaceSwapMotionData swapData)
	{
		//IL_0061: Expected I4, but got I8
		if (isSwapData)
		{
			return swapData.GetOverrunMotionPath(buildInfo, category, prefix, rotation);
		}
		RacePersonalityType raceOverRunPersonalityType = ((CharacterBuildInfo)buildInfo)._raceOverRunPersonalityType;
		return ResourcePath.GetCharacterRaceOverRunMotionPath(raceOverRunPersonalityType, category, prefix, rotation, -1);
	}

	private static void AddRunningPath(MotionPathInfo pathInfo, List<string> pathList, EditableCharacterBuildInfo editBuildInfo, bool isSwapData, RaceSwapMotionData swapData, string prefix, string category)
	{
		ReplaceType replace = pathInfo.Replace;
		bool flag = replace != ReplaceType.RunningType;
		string prefix2 = prefix;
		if (!flag)
		{
			RaceRunningType raceRunningType = ((CharacterBuildInfo)editBuildInfo)._raceRunningType;
			string arg = ModelLoader.RaceRunningType2String(raceRunningType);
			string text = TextUtil.Format(prefix, arg);
			prefix2 = text;
		}
		AddRunningPath(pathList, editBuildInfo, isSwapData, swapData, prefix2, category);
	}

	private static void AddRunningPath(List<string> pathList, EditableCharacterBuildInfo editBuildInfo, bool isSwapData, RaceSwapMotionData swapData, string prefix, string category)
	{
		//IL_005d: Expected I4, but got I8
		while (true)
		{
			RaceSwapCategory runningSwapCategory = GetRunningSwapCategory(prefix);
			string item;
			if (isSwapData)
			{
				item = swapData.GetRunningMotionPath(editBuildInfo, category, prefix, runningSwapCategory);
			}
			else
			{
				RacePersonalityType raceRunPersonalityType = ((CharacterBuildInfo)editBuildInfo)._raceRunPersonalityType;
				item = ResourcePath.GetCharacterRaceMotionPath(raceRunPersonalityType, category, prefix, -1);
			}
			pathList.Add(item);
		}
	}

	private static RaceSwapCategory GetRunningSwapCategory(string prefix)
	{
		if (prefix.Contains("run"))
		{
			return RaceSwapCategory.Running;
		}
		if (prefix.Contains("start"))
		{
			return RaceSwapCategory.Start;
		}
		return (RaceSwapCategory)(-1);
	}

	public RaceModelController()
	{
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Expected Obj, but got Unknown
		//IL_014a: Expected Obj, but got VT
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		//IL_015e: Expected Obj, but got Unknown
		//IL_0166: Expected Obj, but got VT
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Expected Obj, but got Unknown
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Expected Obj, but got Unknown
		//IL_00bb: Expected Obj, but got VT
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Expected Obj, but got Unknown
		//IL_00d7: Expected Obj, but got VT
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Expected Obj, but got Unknown
		//IL_00f3: Expected Obj, but got VT
		//IL_0107: Expected Obj, but got I4
		//IL_01ff: Expected I4, but got I8
		Color dEFAULT_TOON_BRIGHT_COLOR = global::ModelController.DEFAULT_TOON_BRIGHT_COLOR;
		object obj = this + 1676;
		obj = dEFAULT_TOON_BRIGHT_COLOR;
		Color dEFAULT_TOON_DARK_COLOR = global::ModelController.DEFAULT_TOON_DARK_COLOR;
		object obj2 = this + 1692;
		obj2 = dEFAULT_TOON_DARK_COLOR;
		_envNosePretenseThreshold = 0.775f;
		AudioInfo[] charaAudioArray = new AudioInfo[4];
		_charaAudioArray = charaAudioArray;
		FootSEPriority = SEPriority.Foot;
		<IsFacialUpdate>k__BackingField = true;
		object obj3 = this + 1852;
		Color cOLOR_BLACK = GameDefine.COLOR_BLACK;
		object obj4 = this + 1800;
		obj4 = cOLOR_BLACK;
		Color cOLOR_BLACK2 = GameDefine.COLOR_BLACK;
		object obj5 = this + 1816;
		obj5 = cOLOR_BLACK2;
		Color cOLOR_WHITE = GameDefine.COLOR_WHITE;
		object obj6 = this + 1832;
		obj6 = cOLOR_WHITE;
		_isEyeBlinkEnable = true;
		obj3 = 0;
		<IsEnabledPostFilmSetRim>k__BackingField = true;
		_bodyDrawRender = true;
		_raceMotionSpeed = 1f;
		Quaternion qUATERNION_IDENTITY = Math.QUATERNION_IDENTITY;
		_positionNodeLocalRotation = qUATERNION_IDENTITY;
		_warmupCyspringTime = -1f;
		_rightFootFirst = true;
		_attachName = "";
		MotionState[] overRunFinishOrderFacial = new MotionState[0];
		_overRunFinishOrderFacial = overRunFinishOrderFacial;
		_runFacial = (RunFacial)3;
		_footSmokeColorType = (FootSmokeColorType)1;
		FacePartsCache prevEyeLFaceParts = FacePartsCache.CreateInstance();
		_prevEyeLFaceParts = prevEyeLFaceParts;
		_ = 0;
		FacePartsCache prevEyeRFaceParts = FacePartsCache.CreateInstance();
		_prevEyeRFaceParts = prevEyeRFaceParts;
		_ = 0;
		_prevEyebrowLFaceParts = FacePartsCache.CreateInstance();
		_ = 0;
		_prevEyebrowRFaceParts = FacePartsCache.CreateInstance();
		_ = 0;
		_prevMouthFaceParts = FacePartsCache.CreateInstance();
		_ = 0;
		_storyPrefabInfoList = new List<PrefabInfo>(4);
		((ModelController)(object)this)..ctor();
	}

	private float <InitShadowComponent>b__287_0()
	{
		PlayableAnimator raceAnimation = _raceAnimation;
		return raceAnimation.get_CurrentNormalizePlayTime();
	}

	private float <InitFootSmokeComponent>b__301_0()
	{
		//IL_0017: Expected I, but got Obj
		//IL_0027: Expected Obj, but got I
		//IL_0037: Expected Obj, but got I
		RacePlayableAnimation raceAnimation = _raceAnimation;
		nint num = (nint)raceAnimation;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v5 @ X8_v1 (Il2CppClass<Gallop.RacePlayableAnimation>)+298]");
		object obj = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v5 @ X8_v1 (Il2CppClass<Gallop.RacePlayableAnimation>)+2A0]");
		object obj2 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v6 @ X2_v1 (should have been resolved before IL gen)");
		/*Error: End of method reached without returning.*/;
	}

	private void <UpdateNodeFromStoryRace>g__SetNodeScale|379_0(NodeParameter node)
	{
		//IL_005f: Expected F4, but got I
		//IL_006c: Expected F4, but got VT
		//IL_0118: Expected F4, but got VT
		//IL_0132: Expected Obj, but got I
		InitializeNodeTransform nodeTransform = node.NodeTransform;
		object cacheTransform = nodeTransform.cacheTransform;
		Transform positionNode = ((ModelController)(object)this).get_PositionNode();
		if (cacheTransform == positionNode)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ X0 (Gallop.RaceModelController)+620]");
			float value = 0f;
			float value2 = (float)node.Scale;
			if (!Math.IsFloatEqual(value, value2))
			{
				float scaleFactor = (float)node.Scale;
				SetScaleFactor(scaleFactor);
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ X0 (Gallop.RaceModelController)+D8]");
				MaterialPropertyBlock materialPropertyBlock = (MaterialPropertyBlock)0;
				int propertyId = ShaderManager.GetPropertyId(PropertyId._NormalizeNormal);
				materialPropertyBlock.SetFloat(propertyId, 1f);
			}
		}
		else
		{
			InitializeNodeTransform nodeTransform2 = node.NodeTransform;
			bool addTransformScale = node.AddTransformScale;
			Transform cacheTransform2 = nodeTransform2.cacheTransform;
			Vector3 scale = default;
			if (!addTransformScale)
			{
				scale = nodeTransform2.Scale;
			}
			else
			{
				Vector3 localScale = cacheTransform2.get_localScale();
			}
			Vector3 scale2 = node.Scale;
			Vector3 localScale2 = (Vector3)(scale * scale2);
			cacheTransform2.set_localScale(localScale2);
		}
	}

	internal static int <GetBodyMotionPath>g__GetChangeDressID|459_0(int cardId, int defaultDressId, RaceSwapMotionData swapAssetData)
	{
		WorkDataManager instance = Singleton<WorkDataManager>._instance;
		WorkCardData workCardData = instance.<CardData>k__BackingField;
		bool flag = workCardData.TryGetChangedModelDressId(cardId, out var changedModelDressId);
		bool flag2 = changedModelDressId < 1;
		int result = defaultDressId;
		if (!flag2)
		{
			SwapData[] swapDataArray = swapAssetData.SwapDataArray;
			int num = swapDataArray.Length;
			bool flag3 = num < 1;
			result = defaultDressId;
			if (!flag3)
			{
				int num2 = 0;
				while (true)
				{
					SwapData swapData = swapDataArray[num2];
					int dressId = swapData.DressId;
					if (dressId != changedModelDressId)
					{
						num2++;
						if (num2 >= num)
						{
							result = defaultDressId;
							break;
						}
						continue;
					}
					result = changedModelDressId;
					break;
				}
			}
		}
		return result;
	}

	internal static void <GetBodyMotionPath>g__RegisterMotionAllFromBuildInfo|459_1(EditableCharacterBuildInfo buildInfo, ref <>c__DisplayClass459_0 P_1)
	{
		MotionPathInfo[] bODY_PREFIX_ARRAY = global::RaceModelController.BODY_PREFIX_ARRAY;
		int num = bODY_PREFIX_ARRAY.Length;
		if (num < 1)
		{
			return;
		}
		int num2 = 0;
		int num3;
		do
		{
			MotionPathInfo motionPathInfo = bODY_PREFIX_ARRAY[num2];
			string category = motionPathInfo.Category;
			bool flag = category.Equals("gat");
			List<string> pathList = P_1.pathList;
			if (flag)
			{
				RaceSwapMotionData swapAssetData = P_1.swapAssetData;
				AddGateInMotionPath(motionPathInfo, pathList, buildInfo, swapAssetData);
			}
			else
			{
				bool isAllMotionPath = P_1.isAllMotionPath;
				Rotation rotation = P_1.rotation;
				bool isStoryRace = P_1.isStoryRace;
				RaceSwapMotionData swapAssetData2 = P_1.swapAssetData;
				AddBodyMotionPath(motionPathInfo, pathList, isAllMotionPath, buildInfo, rotation, isStoryRace, swapAssetData2);
			}
			num3 = bODY_PREFIX_ARRAY.Length;
			num2++;
		}
		while (num2 < num3);
	}
}

