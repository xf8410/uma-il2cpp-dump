
// ===== chunk: 27 types from umamusume.dll =====
using System;
using System.Collections;
using Cpp2ILInjected;
using UnityEngine;

namespace Gallop;

public class ReceViewLegendReplay : global::RaceViewReplay
{
	private const float SECOND_CUTIN_ZOOMOUT_TIME_OFFSET = 0.8f;

	private const float SECOND_CUTIN_ZOOMOUT_TIME = 0.4f;

	protected virtual float GetWarmingUpMotionStartTime()
	{
		//IL_0010: Expected Obj, but got I
		//IL_0025: Expected F4, but got I
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ X0 (Gallop.ReceViewLegendReplay)+D0]");
		object obj = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2 @ X8_v1+184]");
		return 0f;
	}

	protected virtual void OnEndSecondCutIn()
	{
		//IL_0021: Expected Obj, but got I
		//IL_003c: Expected Obj, but got I
		//IL_004c: Expected Obj, but got I
		((RaceViewReplay)(object)this).CullingIntro();
		((RaceViewReplay)(object)this).FinalizeGateInCutIn();
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ X0 (Gallop.ReceViewLegendReplay)+D0]");
		object obj = 0;
		_ = 9;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v9 @ X8_v1+184]");
		object obj2 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [21D322C]");
		object obj3 = 0;
		object obj4 = obj2 + obj3;
	}

	protected virtual void SetupSecondCutInSecondCameraViewport()
	{
		//IL_002c: Expected Obj, but got I
		//IL_0041: Expected VT, but got I
		GateCamera gateCamera = ((RaceViewBase)(object)this).get_GateCamera();
		Rect secondCameraViewport = gateCamera.GetSecondCameraViewport();
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ X0 (Gallop.ReceViewLegendReplay)+D0]");
		object obj = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v29 @ X8_v2+16C]");
		Rect secondCameraViewport2 = (Rect)0;
		GateCamera gateCamera2 = ((RaceViewBase)(object)this).get_GateCamera();
		gateCamera2.SetSecondCameraViewport(secondCameraViewport2);
	}

	protected virtual void ShowSecondCutInHorseUI()
	{
		//IL_0894: Expected Obj, but got I
		//IL_001f: Expected I, but got Obj
		//IL_002f: Expected Obj, but got I
		//IL_08e3: Expected Obj, but got I
		//IL_08fd: Expected Obj, but got I
		//IL_005c: Expected Obj, but got I
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Expected Obj, but got Unknown
		//IL_08a9: Expected Obj, but got I
		//IL_010a: Expected I, but got Obj
		//IL_011a: Expected Obj, but got I
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Expected Obj, but got Unknown
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Expected Obj, but got Unknown
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Expected Obj, but got Unknown
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Expected Obj, but got Unknown
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Expected Obj, but got Unknown
		//IL_094c: Expected Obj, but got I
		//IL_0148: Expected Obj, but got I
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_0156: Expected Obj, but got Unknown
		//IL_0912: Expected Obj, but got I
		//IL_01b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bc: Expected Obj, but got Unknown
		//IL_01c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c9: Expected Obj, but got Unknown
		//IL_01d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d7: Expected Obj, but got Unknown
		//IL_0164: Unknown result type (might be due to invalid IL or missing references)
		//IL_0169: Expected Obj, but got Unknown
		//IL_0172: Unknown result type (might be due to invalid IL or missing references)
		//IL_0177: Expected Obj, but got Unknown
		//IL_039a: Expected Obj, but got I
		//IL_03b9: Expected I, but got Obj
		//IL_03c9: Expected Obj, but got I
		//IL_0a0f: Expected Obj, but got I
		//IL_0a29: Expected Obj, but got I
		//IL_03f6: Expected Obj, but got I
		//IL_03ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0404: Expected Obj, but got Unknown
		//IL_0254: Expected I, but got Obj
		//IL_09d5: Expected Obj, but got I
		//IL_05d6: Expected I, but got Obj
		//IL_05e6: Expected Obj, but got I
		//IL_0597: Unknown result type (might be due to invalid IL or missing references)
		//IL_059c: Expected Obj, but got Unknown
		//IL_05a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a9: Expected Obj, but got Unknown
		//IL_05b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b7: Expected Obj, but got Unknown
		//IL_0296: Expected Obj, but got I
		//IL_0412: Unknown result type (might be due to invalid IL or missing references)
		//IL_0417: Expected Obj, but got Unknown
		//IL_0420: Unknown result type (might be due to invalid IL or missing references)
		//IL_0425: Expected Obj, but got Unknown
		//IL_0ad0: Expected Obj, but got I
		//IL_0aea: Expected Obj, but got I
		//IL_0613: Expected Obj, but got I
		//IL_061c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0621: Expected Obj, but got Unknown
		//IL_02b5: Expected I, but got Obj
		//IL_02c5: Expected Obj, but got I
		//IL_02d5: Expected Obj, but got I
		//IL_02e5: Expected Obj, but got I
		//IL_0a96: Expected Obj, but got I
		//IL_06c1: Expected I, but got Obj
		//IL_06d1: Expected Obj, but got I
		//IL_0682: Unknown result type (might be due to invalid IL or missing references)
		//IL_0687: Expected Obj, but got Unknown
		//IL_068f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0694: Expected Obj, but got Unknown
		//IL_069d: Unknown result type (might be due to invalid IL or missing references)
		//IL_06a2: Expected Obj, but got Unknown
		//IL_09a6: Expected Obj, but got I
		//IL_09c0: Expected Obj, but got I
		//IL_032c: Expected Obj, but got I
		//IL_0335: Unknown result type (might be due to invalid IL or missing references)
		//IL_033a: Expected Obj, but got Unknown
		//IL_062f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0634: Expected Obj, but got Unknown
		//IL_063d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0642: Expected Obj, but got Unknown
		//IL_096c: Expected Obj, but got I
		//IL_0b39: Expected Obj, but got I
		//IL_0b53: Expected Obj, but got I
		//IL_06fe: Expected Obj, but got I
		//IL_0707: Unknown result type (might be due to invalid IL or missing references)
		//IL_070c: Expected Obj, but got Unknown
		//IL_04a4: Expected I, but got Obj
		//IL_04b4: Expected Obj, but got I
		//IL_04c4: Expected Obj, but got I
		//IL_0465: Unknown result type (might be due to invalid IL or missing references)
		//IL_046a: Expected Obj, but got Unknown
		//IL_0472: Unknown result type (might be due to invalid IL or missing references)
		//IL_0477: Expected Obj, but got Unknown
		//IL_0480: Unknown result type (might be due to invalid IL or missing references)
		//IL_0485: Expected Obj, but got Unknown
		//IL_0aff: Expected Obj, but got I
		//IL_0348: Unknown result type (might be due to invalid IL or missing references)
		//IL_034d: Expected Obj, but got Unknown
		//IL_0356: Unknown result type (might be due to invalid IL or missing references)
		//IL_035b: Expected Obj, but got Unknown
		//IL_07ac: Expected I, but got Obj
		//IL_07bc: Expected Obj, but got I
		//IL_076d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0772: Expected Obj, but got Unknown
		//IL_077a: Unknown result type (might be due to invalid IL or missing references)
		//IL_077f: Expected Obj, but got Unknown
		//IL_0788: Unknown result type (might be due to invalid IL or missing references)
		//IL_078d: Expected Obj, but got Unknown
		//IL_0a78: Expected Obj, but got I
		//IL_04f2: Expected Obj, but got I
		//IL_04fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0500: Expected Obj, but got Unknown
		//IL_071a: Unknown result type (might be due to invalid IL or missing references)
		//IL_071f: Expected Obj, but got Unknown
		//IL_0728: Unknown result type (might be due to invalid IL or missing references)
		//IL_072d: Expected Obj, but got Unknown
		//IL_0a3e: Expected Obj, but got I
		//IL_0ba2: Expected Obj, but got I
		//IL_07e9: Expected Obj, but got I
		//IL_07f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_07f7: Expected Obj, but got Unknown
		//IL_0561: Unknown result type (might be due to invalid IL or missing references)
		//IL_0566: Expected Obj, but got Unknown
		//IL_056e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0573: Expected Obj, but got Unknown
		//IL_057c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0581: Expected Obj, but got Unknown
		//IL_0b68: Expected Obj, but got I
		//IL_050e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0513: Expected Obj, but got Unknown
		//IL_051c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0521: Expected Obj, but got Unknown
		//IL_0858: Unknown result type (might be due to invalid IL or missing references)
		//IL_085d: Expected Obj, but got Unknown
		//IL_0865: Unknown result type (might be due to invalid IL or missing references)
		//IL_086a: Expected Obj, but got Unknown
		//IL_0873: Unknown result type (might be due to invalid IL or missing references)
		//IL_0878: Expected Obj, but got Unknown
		//IL_0805: Unknown result type (might be due to invalid IL or missing references)
		//IL_080a: Expected Obj, but got Unknown
		//IL_0813: Unknown result type (might be due to invalid IL or missing references)
		//IL_0818: Expected Obj, but got Unknown
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ X0 (Gallop.ReceViewLegendReplay)+28]");
		RaceMainViewController raceMainViewController = (RaceMainViewController)0;
		IRaceIntroHorseUI raceIntroHorseUI = raceMainViewController.get_RaceIntroHorseUI();
		nint num = (nint)raceIntroHorseUI;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v261 @ X8_v4 (Il2CppClass<Gallop.IRaceIntroHorseUI>)+12E]");
		object obj = 0;
		if (obj == null)
		{
			goto IL_00ab;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v261 @ X8_v4 (Il2CppClass<Gallop.IRaceIntroHorseUI>)+B0]");
		object obj2 = 0;
		object obj3 = obj2 + 8;
		while (true)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v358 @ X10_v49-8]");
			object obj4 = 0;
			if (obj4 == typeof(IRaceIntroHorseUI))
			{
				break;
			}
			obj--;
			obj3 += 16;
			if ((nint)obj != 1)
			{
				continue;
			}
			goto IL_00ab;
		}
		object obj5 = obj3;
		object obj6 = obj5 + 3;
		object obj7 = num + obj6;
		object obj8 = obj7 + 312;
		goto IL_08cb;
		IL_0445:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @46C9C04");
		goto IL_09f7;
		IL_09f7:
		object obj10 = default;
		object obj9 = obj10;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v535 @ X0_v21+8]");
		object obj11 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: v244 @ X8_v21 (should have been resolved before IL gen)");
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ X0 (Gallop.ReceViewLegendReplay)+28]");
		RaceMainViewController raceMainViewController2 = (RaceMainViewController)0;
		IRaceIntroHorseUI raceIntroHorseUI2 = raceMainViewController2.get_RaceIntroHorseUI();
		nint num2 = (nint)raceIntroHorseUI2;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v539 @ X8_v22 (Il2CppClass<Gallop.IRaceIntroHorseUI>)+12E]");
		object obj12 = 0;
		if (obj12 == null)
		{
			goto IL_0662;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v539 @ X8_v22 (Il2CppClass<Gallop.IRaceIntroHorseUI>)+B0]");
		object obj13 = 0;
		object obj14 = obj13 + 8;
		while (true)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v618 @ X10_v22-8]");
			object obj15 = 0;
			if (obj15 == typeof(IRaceIntroHorseUI))
			{
				break;
			}
			obj12--;
			obj14 += 16;
			if ((nint)obj12 != 1)
			{
				continue;
			}
			goto IL_0662;
		}
		object obj16 = obj14;
		object obj17 = obj16 + 4;
		object obj18 = num2 + obj17;
		object obj19 = obj18 + 312;
		goto IL_0ab8;
		IL_0b8a:
		object obj21 = default;
		object obj20 = obj21;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v902 @ X0_v36+8]");
		object obj22 = 0;
		int num3 = 1140916224;
		int num4 = 1;
		goto IL_0bb9;
		IL_098e:
		object obj24 = default;
		object obj23 = obj24;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v667 @ X0_v58+8]");
		object obj25 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: v243 @ X8_v43 (should have been resolved before IL gen)");
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ X0 (Gallop.ReceViewLegendReplay)+28]");
		RaceMainViewController raceMainViewController3 = (RaceMainViewController)0;
		IRaceIntroHorseUI raceIntroHorseUI3 = raceMainViewController3.get_RaceIntroHorseUI();
		nint num5 = (nint)raceIntroHorseUI3;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [21D3BE0]");
		object obj26 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v675 @ X8_v44 (Il2CppClass<Gallop.IRaceIntroHorseUI>)+12E]");
		object obj27 = 0;
		if (obj27 == null)
		{
			goto IL_0541;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v675 @ X8_v44 (Il2CppClass<Gallop.IRaceIntroHorseUI>)+B0]");
		object obj28 = 0;
		object obj29 = obj28 + 8;
		while (true)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v772 @ X10_v34-8]");
			object obj30 = 0;
			if (obj30 == typeof(IRaceIntroHorseUI))
			{
				break;
			}
			obj27--;
			obj29 += 16;
			if ((nint)obj27 != 1)
			{
				continue;
			}
			goto IL_0541;
		}
		object obj31 = obj29;
		object obj32 = obj31 + 4;
		object obj33 = num5 + obj32;
		object obj34 = obj33 + 312;
		goto IL_0a60;
		IL_00ab:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @46C9C04");
		goto IL_08cb;
		IL_08cb:
		object obj35 = obj8;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v375 @ X0_v6+8]");
		object obj36 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: v237 @ X8_v6 (should have been resolved before IL gen)");
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ X0 (Gallop.ReceViewLegendReplay)+28]");
		RaceMainViewController raceMainViewController4 = (RaceMainViewController)0;
		IRaceIntroHorseUI raceIntroHorseUI4 = raceMainViewController4.get_RaceIntroHorseUI();
		nint num6 = (nint)raceIntroHorseUI4;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v379 @ X8_v7 (Il2CppClass<Gallop.IRaceIntroHorseUI>)+12E]");
		object obj37 = 0;
		if (obj37 == null)
		{
			goto IL_0197;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v379 @ X8_v7 (Il2CppClass<Gallop.IRaceIntroHorseUI>)+B0]");
		object obj38 = 0;
		object obj39 = obj38 + 8;
		while (true)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v423 @ X10_v44-8]");
			object obj40 = 0;
			if (obj40 == typeof(IRaceIntroHorseUI))
			{
				break;
			}
			obj37--;
			obj39 += 16;
			if ((nint)obj37 != 1)
			{
				continue;
			}
			goto IL_0197;
		}
		object obj41 = obj39;
		object obj42 = obj41 + 3;
		object obj43 = num6 + obj42;
		object obj44 = obj43 + 312;
		goto IL_0934;
		IL_0662:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @46C9C04");
		goto IL_0ab8;
		IL_0a60:
		obj20 = obj34;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v812 @ X0_v63+8]");
		obj22 = 0;
		num4 = 1;
		goto IL_0bb9;
		IL_0541:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @46C9C04");
		goto IL_0a60;
		IL_0b21:
		object obj46 = default;
		object obj45 = obj46;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v790 @ X0_v31+8]");
		object obj47 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: v246 @ X8_v27 (should have been resolved before IL gen)");
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ X0 (Gallop.ReceViewLegendReplay)+28]");
		RaceMainViewController raceMainViewController5 = (RaceMainViewController)0;
		raceIntroHorseUI3 = raceMainViewController5.get_RaceIntroHorseUI();
		nint num7 = (nint)raceIntroHorseUI3;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v843 @ X8_v28 (Il2CppClass<Gallop.IRaceIntroHorseUI>)+12E]");
		object obj48 = 0;
		if (obj48 == null)
		{
			goto IL_0838;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v843 @ X8_v28 (Il2CppClass<Gallop.IRaceIntroHorseUI>)+B0]");
		object obj49 = 0;
		object obj50 = obj49 + 8;
		while (true)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v885 @ X10_v12-8]");
			object obj51 = 0;
			if (obj51 == typeof(IRaceIntroHorseUI))
			{
				break;
			}
			obj48--;
			obj50 += 16;
			if ((nint)obj48 != 1)
			{
				continue;
			}
			goto IL_0838;
		}
		object obj52 = obj50;
		object obj53 = obj52 + 5;
		object obj54 = num7 + obj53;
		obj21 = obj54 + 312;
		goto IL_0b8a;
		IL_0197:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @46C9C04");
		goto IL_0934;
		IL_0934:
		object obj55 = obj44;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v440 @ X0_v11+8]");
		object obj56 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: v442 @ X8_v9 (should have been resolved before IL gen)");
		TempData instance = Singleton<TempData>._instance;
		RaceTempData raceData = instance.RaceData;
		if (raceData.<IsRaceLandscape>k__BackingField)
		{
			UnityEngine.Canvas gameCanvas = UIManager.get_GameCanvas();
			Transform transform = gameCanvas.get_transform();
			nint num8 = (nint)transform;
			if (num8 == (nint)typeof(RectTransform))
			{
				Rect rect = ((RectTransform)transform).get_rect();
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ X0 (Gallop.ReceViewLegendReplay)+28]");
				RaceMainViewController raceMainViewController6 = (RaceMainViewController)0;
				IRaceIntroHorseUI raceIntroHorseUI5 = raceMainViewController6.get_RaceIntroHorseUI();
				nint num9 = (nint)raceIntroHorseUI5;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [21D3388]");
				object obj57 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [21D3748]");
				object obj58 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v543 @ X8_v41 (Il2CppClass<Gallop.IRaceIntroHorseUI>)+12E]");
				object obj59 = 0;
				object obj61 = default;
				object obj60 = obj61 / obj57;
				object obj62 = obj60 * obj58;
				if (obj59 == null)
				{
					goto IL_037b;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v543 @ X8_v41 (Il2CppClass<Gallop.IRaceIntroHorseUI>)+B0]");
				object obj63 = 0;
				object obj64 = obj63 + 8;
				while (true)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v639 @ X10_v39-8]");
					object obj65 = 0;
					if (obj65 == typeof(IRaceIntroHorseUI))
					{
						break;
					}
					obj59--;
					obj64 += 16;
					if ((nint)obj59 != 1)
					{
						continue;
					}
					goto IL_037b;
				}
				object obj66 = obj64;
				object obj67 = obj66 + 4;
				object obj68 = num9 + obj67;
				obj24 = obj68 + 312;
				goto IL_098e;
			}
			throw new NullReferenceException();
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ X0 (Gallop.ReceViewLegendReplay)+28]");
		RaceMainViewController raceMainViewController7 = (RaceMainViewController)0;
		IRaceIntroHorseUI raceIntroHorseUI6 = raceMainViewController7.get_RaceIntroHorseUI();
		nint num10 = (nint)raceIntroHorseUI6;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v470 @ X8_v19 (Il2CppClass<Gallop.IRaceIntroHorseUI>)+12E]");
		object obj69 = 0;
		if (obj69 == null)
		{
			goto IL_0445;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v470 @ X8_v19 (Il2CppClass<Gallop.IRaceIntroHorseUI>)+B0]");
		object obj70 = 0;
		object obj71 = obj70 + 8;
		while (true)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v516 @ X10_v27-8]");
			object obj72 = 0;
			if (obj72 == typeof(IRaceIntroHorseUI))
			{
				break;
			}
			obj69--;
			obj71 += 16;
			if ((nint)obj69 != 1)
			{
				continue;
			}
			goto IL_0445;
		}
		object obj73 = obj71;
		object obj74 = obj73 + 4;
		object obj75 = num10 + obj74;
		obj10 = obj75 + 312;
		goto IL_09f7;
		IL_0ab8:
		object obj76 = obj19;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v657 @ X0_v26+8]");
		object obj77 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: v245 @ X8_v24 (should have been resolved before IL gen)");
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ X0 (Gallop.ReceViewLegendReplay)+28]");
		RaceMainViewController raceMainViewController8 = (RaceMainViewController)0;
		IRaceIntroHorseUI raceIntroHorseUI7 = raceMainViewController8.get_RaceIntroHorseUI();
		nint num11 = (nint)raceIntroHorseUI7;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v671 @ X8_v25 (Il2CppClass<Gallop.IRaceIntroHorseUI>)+12E]");
		object obj78 = 0;
		if (obj78 == null)
		{
			goto IL_074d;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v671 @ X8_v25 (Il2CppClass<Gallop.IRaceIntroHorseUI>)+B0]");
		object obj79 = 0;
		object obj80 = obj79 + 8;
		while (true)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v751 @ X10_v17-8]");
			object obj81 = 0;
			if (obj81 == typeof(IRaceIntroHorseUI))
			{
				break;
			}
			obj78--;
			obj80 += 16;
			if ((nint)obj78 != 1)
			{
				continue;
			}
			goto IL_074d;
		}
		object obj82 = obj80;
		object obj83 = obj82 + 5;
		object obj84 = num11 + obj83;
		obj46 = obj84 + 312;
		goto IL_0b21;
		IL_037b:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @46C9C04");
		goto IL_098e;
		IL_0bb9:
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v268 @ X3_v4 (should have been resolved before IL gen)");
		/*Error: End of method reached without returning.*/;
		IL_0838:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @46C9C04");
		goto IL_0b8a;
		IL_074d:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @46C9C04");
		goto IL_0b21;
	}

	protected virtual IEnumerator SecondCutinRoutine()
	{
		<SecondCutinRoutine>d__6 obj = new <SecondCutinRoutine>d__6();
		obj.<>1__state = 0;
		obj.<>4__this = this;
		return obj;
	}

	public ReceViewLegendReplay()
	{
		((RaceViewReplay)(object)this)..ctor();
	}
}

namespace Gallop;

public struct SkillBuildInfo
{
	public readonly global::SkillData masterSkill;

	public readonly int Level;

	public SkillBuildInfo(global::SkillData masterSkill, int level)
	{
		SkillBuildInfo skillBuildInfo = default;
		skillBuildInfo.masterSkill = masterSkill;
		skillBuildInfo.Level = level;
	}
}

internal sealed class <>c
{
	public static readonly <>c <>9;

	public static ProcessAbility <>9__16_0;

	public static ProcessAbility <>9__16_1;

	public static ProcessAbility <>9__16_2;

	static <>c()
	{
		<>c obj = new <>c();
		<>9 = (<>c)(object)obj;
	}

	internal void <SetupDetail>b__16_0(SkillAbilityType abilityType, SkillAbilityValueUsage abilityValueUsage, SkillAbilityValueLevelUsage abilityValueLevelUsage, SkillAbilityAdditionalActivateType additionalActivateType, float abilityValue, SkillTargetType targetType, int targetValue)
	{
	}

	internal void <SetupDetail>b__16_1(SkillAbilityType abilityType, SkillAbilityValueUsage abilityValueUsage, SkillAbilityValueLevelUsage abilityValueLevelUsage, SkillAbilityAdditionalActivateType additionalActivateType, float abilityValue, SkillTargetType targetType, int targetValue)
	{
	}

	internal void <SetupDetail>b__16_2(SkillAbilityType abilityType, SkillAbilityValueUsage abilityValueUsage, SkillAbilityValueLevelUsage abilityValueLevelUsage, SkillAbilityAdditionalActivateType additionalActivateType, float abilityValue, SkillTargetType targetType, int targetValue)
	{
	}
}

using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Cpp2ILInjected;
using StandaloneSimulator;

namespace Gallop;

public class SkillBase
{
	private List<ISkillDetail> <Details>k__BackingField;

	private global::SkillData <SkillMaster>k__BackingField;

	private int <Level>k__BackingField;

	[SpecialName]
	public List<ISkillDetail> get_Details()
	{
		return <Details>k__BackingField;
	}

	[SpecialName]
	private void set_Details(List<ISkillDetail> value)
	{
		<Details>k__BackingField = value;
	}

	[SpecialName]
	public global::SkillData get_SkillMaster()
	{
		return <SkillMaster>k__BackingField;
	}

	[SpecialName]
	private void set_SkillMaster(global::SkillData value)
	{
		<SkillMaster>k__BackingField = value;
	}

	[SpecialName]
	public int get_SkillMasterId()
	{
		global::SkillData skillData = <SkillMaster>k__BackingField;
		return skillData.Id;
	}

	[SpecialName]
	public int get_Level()
	{
		return <Level>k__BackingField;
	}

	[SpecialName]
	private void set_Level(int value)
	{
		<Level>k__BackingField = value;
	}

	public SkillBase(ref SkillBuildInfo buildInfo)
	{
		global::SkillData masterSkill = buildInfo.masterSkill;
		<SkillMaster>k__BackingField = masterSkill;
		int level = buildInfo.Level;
		<Level>k__BackingField = level;
		SetupDetail();
	}

	private ISkillDetail CreateSkillDetail()
	{
		global::SkillData masterSkill = <SkillMaster>k__BackingField;
		int skillLevel = <Level>k__BackingField;
		return new SkillDetail(masterSkill, skillLevel);
	}

	private void SetupDetail()
	{
		//IL_0085: Expected I, but got Obj
		//IL_0095: Expected Obj, but got I
		//IL_214c: Expected Obj, but got I
		//IL_00c2: Expected Obj, but got I
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Expected Obj, but got Unknown
		//IL_0178: Expected I, but got Obj
		//IL_0188: Expected Obj, but got I
		//IL_2112: Expected Obj, but got I
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Expected Obj, but got Unknown
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0143: Expected Obj, but got Unknown
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0151: Expected Obj, but got Unknown
		//IL_21af: Expected Obj, but got I
		//IL_01b5: Expected Obj, but got I
		//IL_01be: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c3: Expected Obj, but got Unknown
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Expected Obj, but got Unknown
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Expected Obj, but got Unknown
		//IL_026b: Expected I, but got Obj
		//IL_027b: Expected Obj, but got I
		//IL_2175: Expected Obj, but got I
		//IL_0224: Unknown result type (might be due to invalid IL or missing references)
		//IL_0229: Expected Obj, but got Unknown
		//IL_0231: Unknown result type (might be due to invalid IL or missing references)
		//IL_0236: Expected Obj, but got Unknown
		//IL_023f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0244: Expected Obj, but got Unknown
		//IL_2224: Expected I, but got Obj
		//IL_2234: Expected Obj, but got I
		//IL_02a8: Expected Obj, but got I
		//IL_02b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b6: Expected Obj, but got Unknown
		//IL_01d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d6: Expected Obj, but got Unknown
		//IL_01df: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e4: Expected Obj, but got Unknown
		//IL_21d8: Expected Obj, but got I
		//IL_229b: Expected Obj, but got I
		//IL_22ad: Expected I, but got Obj
		//IL_22bd: Expected Obj, but got I
		//IL_034c: Expected Obj, but got I
		//IL_0355: Unknown result type (might be due to invalid IL or missing references)
		//IL_035a: Expected Obj, but got Unknown
		//IL_0317: Unknown result type (might be due to invalid IL or missing references)
		//IL_031c: Expected Obj, but got Unknown
		//IL_0324: Unknown result type (might be due to invalid IL or missing references)
		//IL_0329: Expected Obj, but got Unknown
		//IL_0332: Unknown result type (might be due to invalid IL or missing references)
		//IL_0337: Expected Obj, but got Unknown
		//IL_2261: Expected Obj, but got I
		//IL_02c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c9: Expected Obj, but got Unknown
		//IL_02d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d7: Expected Obj, but got Unknown
		//IL_2324: Expected Obj, but got I
		//IL_03f9: Expected Obj, but got I
		//IL_0402: Unknown result type (might be due to invalid IL or missing references)
		//IL_0407: Expected Obj, but got Unknown
		//IL_03c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c9: Expected Obj, but got Unknown
		//IL_03d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d6: Expected Obj, but got Unknown
		//IL_03df: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e4: Expected Obj, but got Unknown
		//IL_049f: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a4: Expected I4, but got Unknown
		//IL_04bd: Expected I, but got Obj
		//IL_04cd: Expected Obj, but got I
		//IL_22ea: Expected Obj, but got I
		//IL_0368: Unknown result type (might be due to invalid IL or missing references)
		//IL_036d: Expected Obj, but got Unknown
		//IL_0376: Unknown result type (might be due to invalid IL or missing references)
		//IL_037b: Expected Obj, but got Unknown
		//IL_0471: Unknown result type (might be due to invalid IL or missing references)
		//IL_0476: Expected Obj, but got Unknown
		//IL_047e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0483: Expected Obj, but got Unknown
		//IL_048c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0491: Expected Obj, but got Unknown
		//IL_238f: Expected I, but got Obj
		//IL_239f: Expected Obj, but got I
		//IL_04fa: Expected Obj, but got I
		//IL_0503: Unknown result type (might be due to invalid IL or missing references)
		//IL_0508: Expected Obj, but got Unknown
		//IL_0415: Unknown result type (might be due to invalid IL or missing references)
		//IL_041a: Expected Obj, but got Unknown
		//IL_0423: Unknown result type (might be due to invalid IL or missing references)
		//IL_0428: Expected Obj, but got Unknown
		//IL_2343: Expected Obj, but got I
		//IL_2406: Expected Obj, but got I
		//IL_2418: Expected I, but got Obj
		//IL_2428: Expected Obj, but got I
		//IL_059e: Expected Obj, but got I
		//IL_05a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ac: Expected Obj, but got Unknown
		//IL_0569: Unknown result type (might be due to invalid IL or missing references)
		//IL_056e: Expected Obj, but got Unknown
		//IL_0576: Unknown result type (might be due to invalid IL or missing references)
		//IL_057b: Expected Obj, but got Unknown
		//IL_0584: Unknown result type (might be due to invalid IL or missing references)
		//IL_0589: Expected Obj, but got Unknown
		//IL_23cc: Expected Obj, but got I
		//IL_0516: Unknown result type (might be due to invalid IL or missing references)
		//IL_051b: Expected Obj, but got Unknown
		//IL_0524: Unknown result type (might be due to invalid IL or missing references)
		//IL_0529: Expected Obj, but got Unknown
		//IL_248f: Expected Obj, but got I
		//IL_24a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_24a7: Expected I4, but got Unknown
		//IL_24c0: Expected I, but got Obj
		//IL_24d0: Expected Obj, but got I
		//IL_064b: Expected Obj, but got I
		//IL_0654: Unknown result type (might be due to invalid IL or missing references)
		//IL_0659: Expected Obj, but got Unknown
		//IL_0616: Unknown result type (might be due to invalid IL or missing references)
		//IL_061b: Expected Obj, but got Unknown
		//IL_0623: Unknown result type (might be due to invalid IL or missing references)
		//IL_0628: Expected Obj, but got Unknown
		//IL_0631: Unknown result type (might be due to invalid IL or missing references)
		//IL_0636: Expected Obj, but got Unknown
		//IL_2455: Expected Obj, but got I
		//IL_05ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_05bf: Expected Obj, but got Unknown
		//IL_05c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_05cd: Expected Obj, but got Unknown
		//IL_2549: Expected I, but got Obj
		//IL_2559: Expected Obj, but got I
		//IL_06f8: Expected Obj, but got I
		//IL_0701: Unknown result type (might be due to invalid IL or missing references)
		//IL_0706: Expected Obj, but got Unknown
		//IL_06c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_06c8: Expected Obj, but got Unknown
		//IL_06d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_06d5: Expected Obj, but got Unknown
		//IL_06de: Unknown result type (might be due to invalid IL or missing references)
		//IL_06e3: Expected Obj, but got Unknown
		//IL_24fd: Expected Obj, but got I
		//IL_0667: Unknown result type (might be due to invalid IL or missing references)
		//IL_066c: Expected Obj, but got Unknown
		//IL_0675: Unknown result type (might be due to invalid IL or missing references)
		//IL_067a: Expected Obj, but got Unknown
		//IL_25c0: Expected Obj, but got I
		//IL_25d2: Expected I, but got Obj
		//IL_25e2: Expected Obj, but got I
		//IL_079c: Expected Obj, but got I
		//IL_07a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_07aa: Expected Obj, but got Unknown
		//IL_0767: Unknown result type (might be due to invalid IL or missing references)
		//IL_076c: Expected Obj, but got Unknown
		//IL_0774: Unknown result type (might be due to invalid IL or missing references)
		//IL_0779: Expected Obj, but got Unknown
		//IL_0782: Unknown result type (might be due to invalid IL or missing references)
		//IL_0787: Expected Obj, but got Unknown
		//IL_2586: Expected Obj, but got I
		//IL_0714: Unknown result type (might be due to invalid IL or missing references)
		//IL_0719: Expected Obj, but got Unknown
		//IL_0722: Unknown result type (might be due to invalid IL or missing references)
		//IL_0727: Expected Obj, but got Unknown
		//IL_2649: Expected Obj, but got I
		//IL_265c: Unknown result type (might be due to invalid IL or missing references)
		//IL_2661: Expected I4, but got Unknown
		//IL_267a: Expected I, but got Obj
		//IL_268a: Expected Obj, but got I
		//IL_0849: Expected Obj, but got I
		//IL_0852: Unknown result type (might be due to invalid IL or missing references)
		//IL_0857: Expected Obj, but got Unknown
		//IL_0814: Unknown result type (might be due to invalid IL or missing references)
		//IL_0819: Expected Obj, but got Unknown
		//IL_0821: Unknown result type (might be due to invalid IL or missing references)
		//IL_0826: Expected Obj, but got Unknown
		//IL_082f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0834: Expected Obj, but got Unknown
		//IL_260f: Expected Obj, but got I
		//IL_07b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_07bd: Expected Obj, but got Unknown
		//IL_07c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_07cb: Expected Obj, but got Unknown
		//IL_2703: Expected I, but got Obj
		//IL_2713: Expected Obj, but got I
		//IL_08f6: Expected Obj, but got I
		//IL_08ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0904: Expected Obj, but got Unknown
		//IL_08c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_08c6: Expected Obj, but got Unknown
		//IL_08ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_08d3: Expected Obj, but got Unknown
		//IL_08dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_08e1: Expected Obj, but got Unknown
		//IL_26b7: Expected Obj, but got I
		//IL_0865: Unknown result type (might be due to invalid IL or missing references)
		//IL_086a: Expected Obj, but got Unknown
		//IL_0873: Unknown result type (might be due to invalid IL or missing references)
		//IL_0878: Expected Obj, but got Unknown
		//IL_277a: Expected Obj, but got I
		//IL_278d: Unknown result type (might be due to invalid IL or missing references)
		//IL_2792: Expected I4, but got Unknown
		//IL_27a7: Expected I, but got Obj
		//IL_27b7: Expected Obj, but got I
		//IL_099a: Expected Obj, but got I
		//IL_09a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_09a8: Expected Obj, but got Unknown
		//IL_0965: Unknown result type (might be due to invalid IL or missing references)
		//IL_096a: Expected Obj, but got Unknown
		//IL_0972: Unknown result type (might be due to invalid IL or missing references)
		//IL_0977: Expected Obj, but got Unknown
		//IL_0980: Unknown result type (might be due to invalid IL or missing references)
		//IL_0985: Expected Obj, but got Unknown
		//IL_2740: Expected Obj, but got I
		//IL_0912: Unknown result type (might be due to invalid IL or missing references)
		//IL_0917: Expected Obj, but got Unknown
		//IL_0920: Unknown result type (might be due to invalid IL or missing references)
		//IL_0925: Expected Obj, but got Unknown
		//IL_281e: Expected Obj, but got I
		//IL_0a47: Expected Obj, but got I
		//IL_0a50: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a55: Expected Obj, but got Unknown
		//IL_0a12: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a17: Expected Obj, but got Unknown
		//IL_0a1f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a24: Expected Obj, but got Unknown
		//IL_0a2d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a32: Expected Obj, but got Unknown
		//IL_27e4: Expected Obj, but got I
		//IL_09b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_09bb: Expected Obj, but got Unknown
		//IL_09c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_09c9: Expected Obj, but got Unknown
		//IL_0ab6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0abb: Expected Obj, but got Unknown
		//IL_0ac3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ac8: Expected Obj, but got Unknown
		//IL_0ad1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ad6: Expected Obj, but got Unknown
		//IL_0a63: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a68: Expected Obj, but got Unknown
		//IL_0a71: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a76: Expected Obj, but got Unknown
		//IL_0b7b: Expected I, but got Obj
		//IL_0b8b: Expected Obj, but got I
		//IL_28c3: Expected Obj, but got I
		//IL_0bb8: Expected Obj, but got I
		//IL_0bc1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bc6: Expected Obj, but got Unknown
		//IL_0c6e: Expected I, but got Obj
		//IL_0c7e: Expected Obj, but got I
		//IL_2889: Expected Obj, but got I
		//IL_0c27: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c2c: Expected Obj, but got Unknown
		//IL_0c34: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c39: Expected Obj, but got Unknown
		//IL_0c42: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c47: Expected Obj, but got Unknown
		//IL_2926: Expected Obj, but got I
		//IL_0cab: Expected Obj, but got I
		//IL_0cb4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cb9: Expected Obj, but got Unknown
		//IL_0bd4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bd9: Expected Obj, but got Unknown
		//IL_0be2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0be7: Expected Obj, but got Unknown
		//IL_0d61: Expected I, but got Obj
		//IL_0d71: Expected Obj, but got I
		//IL_28ec: Expected Obj, but got I
		//IL_0d1a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d1f: Expected Obj, but got Unknown
		//IL_0d27: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d2c: Expected Obj, but got Unknown
		//IL_0d35: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d3a: Expected Obj, but got Unknown
		//IL_299b: Expected I, but got Obj
		//IL_29ab: Expected Obj, but got I
		//IL_0d9e: Expected Obj, but got I
		//IL_0da7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dac: Expected Obj, but got Unknown
		//IL_0cc7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ccc: Expected Obj, but got Unknown
		//IL_0cd5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cda: Expected Obj, but got Unknown
		//IL_294f: Expected Obj, but got I
		//IL_2a12: Expected Obj, but got I
		//IL_2a24: Expected I, but got Obj
		//IL_2a34: Expected Obj, but got I
		//IL_0e42: Expected Obj, but got I
		//IL_0e4b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e50: Expected Obj, but got Unknown
		//IL_0e0d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e12: Expected Obj, but got Unknown
		//IL_0e1a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e1f: Expected Obj, but got Unknown
		//IL_0e28: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e2d: Expected Obj, but got Unknown
		//IL_29d8: Expected Obj, but got I
		//IL_0dba: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dbf: Expected Obj, but got Unknown
		//IL_0dc8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dcd: Expected Obj, but got Unknown
		//IL_2a9b: Expected Obj, but got I
		//IL_0eef: Expected Obj, but got I
		//IL_0ef8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0efd: Expected Obj, but got Unknown
		//IL_0eba: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ebf: Expected Obj, but got Unknown
		//IL_0ec7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ecc: Expected Obj, but got Unknown
		//IL_0ed5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0eda: Expected Obj, but got Unknown
		//IL_0f95: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f9a: Expected I4, but got Unknown
		//IL_0fb3: Expected I, but got Obj
		//IL_0fc3: Expected Obj, but got I
		//IL_2a61: Expected Obj, but got I
		//IL_0e5e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e63: Expected Obj, but got Unknown
		//IL_0e6c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e71: Expected Obj, but got Unknown
		//IL_0f67: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f6c: Expected Obj, but got Unknown
		//IL_0f74: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f79: Expected Obj, but got Unknown
		//IL_0f82: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f87: Expected Obj, but got Unknown
		//IL_2b06: Expected I, but got Obj
		//IL_2b16: Expected Obj, but got I
		//IL_0ff0: Expected Obj, but got I
		//IL_0ff9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ffe: Expected Obj, but got Unknown
		//IL_0f0b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f10: Expected Obj, but got Unknown
		//IL_0f19: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f1e: Expected Obj, but got Unknown
		//IL_2aba: Expected Obj, but got I
		//IL_2b7d: Expected Obj, but got I
		//IL_2b8f: Expected I, but got Obj
		//IL_2b9f: Expected Obj, but got I
		//IL_1094: Expected Obj, but got I
		//IL_109d: Unknown result type (might be due to invalid IL or missing references)
		//IL_10a2: Expected Obj, but got Unknown
		//IL_105f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1064: Expected Obj, but got Unknown
		//IL_106c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1071: Expected Obj, but got Unknown
		//IL_107a: Unknown result type (might be due to invalid IL or missing references)
		//IL_107f: Expected Obj, but got Unknown
		//IL_2b43: Expected Obj, but got I
		//IL_100c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1011: Expected Obj, but got Unknown
		//IL_101a: Unknown result type (might be due to invalid IL or missing references)
		//IL_101f: Expected Obj, but got Unknown
		//IL_2c06: Expected Obj, but got I
		//IL_2c19: Unknown result type (might be due to invalid IL or missing references)
		//IL_2c1e: Expected I4, but got Unknown
		//IL_2c37: Expected I, but got Obj
		//IL_2c47: Expected Obj, but got I
		//IL_1141: Expected Obj, but got I
		//IL_114a: Unknown result type (might be due to invalid IL or missing references)
		//IL_114f: Expected Obj, but got Unknown
		//IL_110c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1111: Expected Obj, but got Unknown
		//IL_1119: Unknown result type (might be due to invalid IL or missing references)
		//IL_111e: Expected Obj, but got Unknown
		//IL_1127: Unknown result type (might be due to invalid IL or missing references)
		//IL_112c: Expected Obj, but got Unknown
		//IL_2bcc: Expected Obj, but got I
		//IL_10b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_10b5: Expected Obj, but got Unknown
		//IL_10be: Unknown result type (might be due to invalid IL or missing references)
		//IL_10c3: Expected Obj, but got Unknown
		//IL_2cc0: Expected I, but got Obj
		//IL_2cd0: Expected Obj, but got I
		//IL_11ee: Expected Obj, but got I
		//IL_11f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_11fc: Expected Obj, but got Unknown
		//IL_11b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_11be: Expected Obj, but got Unknown
		//IL_11c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_11cb: Expected Obj, but got Unknown
		//IL_11d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_11d9: Expected Obj, but got Unknown
		//IL_2c74: Expected Obj, but got I
		//IL_115d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1162: Expected Obj, but got Unknown
		//IL_116b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1170: Expected Obj, but got Unknown
		//IL_2d37: Expected Obj, but got I
		//IL_2d49: Expected I, but got Obj
		//IL_2d59: Expected Obj, but got I
		//IL_1292: Expected Obj, but got I
		//IL_129b: Unknown result type (might be due to invalid IL or missing references)
		//IL_12a0: Expected Obj, but got Unknown
		//IL_125d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1262: Expected Obj, but got Unknown
		//IL_126a: Unknown result type (might be due to invalid IL or missing references)
		//IL_126f: Expected Obj, but got Unknown
		//IL_1278: Unknown result type (might be due to invalid IL or missing references)
		//IL_127d: Expected Obj, but got Unknown
		//IL_2cfd: Expected Obj, but got I
		//IL_120a: Unknown result type (might be due to invalid IL or missing references)
		//IL_120f: Expected Obj, but got Unknown
		//IL_1218: Unknown result type (might be due to invalid IL or missing references)
		//IL_121d: Expected Obj, but got Unknown
		//IL_2dc0: Expected Obj, but got I
		//IL_2dd3: Unknown result type (might be due to invalid IL or missing references)
		//IL_2dd8: Expected I4, but got Unknown
		//IL_2df1: Expected I, but got Obj
		//IL_2e01: Expected Obj, but got I
		//IL_133f: Expected Obj, but got I
		//IL_1348: Unknown result type (might be due to invalid IL or missing references)
		//IL_134d: Expected Obj, but got Unknown
		//IL_130a: Unknown result type (might be due to invalid IL or missing references)
		//IL_130f: Expected Obj, but got Unknown
		//IL_1317: Unknown result type (might be due to invalid IL or missing references)
		//IL_131c: Expected Obj, but got Unknown
		//IL_1325: Unknown result type (might be due to invalid IL or missing references)
		//IL_132a: Expected Obj, but got Unknown
		//IL_2d86: Expected Obj, but got I
		//IL_12ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_12b3: Expected Obj, but got Unknown
		//IL_12bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_12c1: Expected Obj, but got Unknown
		//IL_2e7a: Expected I, but got Obj
		//IL_2e8a: Expected Obj, but got I
		//IL_13ec: Expected Obj, but got I
		//IL_13f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_13fa: Expected Obj, but got Unknown
		//IL_13b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_13bc: Expected Obj, but got Unknown
		//IL_13c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_13c9: Expected Obj, but got Unknown
		//IL_13d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_13d7: Expected Obj, but got Unknown
		//IL_2e2e: Expected Obj, but got I
		//IL_135b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1360: Expected Obj, but got Unknown
		//IL_1369: Unknown result type (might be due to invalid IL or missing references)
		//IL_136e: Expected Obj, but got Unknown
		//IL_2ef1: Expected Obj, but got I
		//IL_2f04: Unknown result type (might be due to invalid IL or missing references)
		//IL_2f09: Expected I4, but got Unknown
		//IL_2f1e: Expected I, but got Obj
		//IL_2f2e: Expected Obj, but got I
		//IL_1490: Expected Obj, but got I
		//IL_1499: Unknown result type (might be due to invalid IL or missing references)
		//IL_149e: Expected Obj, but got Unknown
		//IL_145b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1460: Expected Obj, but got Unknown
		//IL_1468: Unknown result type (might be due to invalid IL or missing references)
		//IL_146d: Expected Obj, but got Unknown
		//IL_1476: Unknown result type (might be due to invalid IL or missing references)
		//IL_147b: Expected Obj, but got Unknown
		//IL_2eb7: Expected Obj, but got I
		//IL_1408: Unknown result type (might be due to invalid IL or missing references)
		//IL_140d: Expected Obj, but got Unknown
		//IL_1416: Unknown result type (might be due to invalid IL or missing references)
		//IL_141b: Expected Obj, but got Unknown
		//IL_2f95: Expected Obj, but got I
		//IL_153d: Expected Obj, but got I
		//IL_1546: Unknown result type (might be due to invalid IL or missing references)
		//IL_154b: Expected Obj, but got Unknown
		//IL_1508: Unknown result type (might be due to invalid IL or missing references)
		//IL_150d: Expected Obj, but got Unknown
		//IL_1515: Unknown result type (might be due to invalid IL or missing references)
		//IL_151a: Expected Obj, but got Unknown
		//IL_1523: Unknown result type (might be due to invalid IL or missing references)
		//IL_1528: Expected Obj, but got Unknown
		//IL_2f5b: Expected Obj, but got I
		//IL_14ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_14b1: Expected Obj, but got Unknown
		//IL_14ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_14bf: Expected Obj, but got Unknown
		//IL_15ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_15b1: Expected Obj, but got Unknown
		//IL_15b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_15be: Expected Obj, but got Unknown
		//IL_15c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_15cc: Expected Obj, but got Unknown
		//IL_1559: Unknown result type (might be due to invalid IL or missing references)
		//IL_155e: Expected Obj, but got Unknown
		//IL_1567: Unknown result type (might be due to invalid IL or missing references)
		//IL_156c: Expected Obj, but got Unknown
		//IL_1671: Expected I, but got Obj
		//IL_1681: Expected Obj, but got I
		//IL_303a: Expected Obj, but got I
		//IL_16ae: Expected Obj, but got I
		//IL_16b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_16bc: Expected Obj, but got Unknown
		//IL_1764: Expected I, but got Obj
		//IL_1774: Expected Obj, but got I
		//IL_3000: Expected Obj, but got I
		//IL_171d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1722: Expected Obj, but got Unknown
		//IL_172a: Unknown result type (might be due to invalid IL or missing references)
		//IL_172f: Expected Obj, but got Unknown
		//IL_1738: Unknown result type (might be due to invalid IL or missing references)
		//IL_173d: Expected Obj, but got Unknown
		//IL_309d: Expected Obj, but got I
		//IL_17a1: Expected Obj, but got I
		//IL_17aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_17af: Expected Obj, but got Unknown
		//IL_16ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_16cf: Expected Obj, but got Unknown
		//IL_16d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_16dd: Expected Obj, but got Unknown
		//IL_1857: Expected I, but got Obj
		//IL_1867: Expected Obj, but got I
		//IL_3063: Expected Obj, but got I
		//IL_1810: Unknown result type (might be due to invalid IL or missing references)
		//IL_1815: Expected Obj, but got Unknown
		//IL_181d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1822: Expected Obj, but got Unknown
		//IL_182b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1830: Expected Obj, but got Unknown
		//IL_3112: Expected I, but got Obj
		//IL_3122: Expected Obj, but got I
		//IL_1894: Expected Obj, but got I
		//IL_189d: Unknown result type (might be due to invalid IL or missing references)
		//IL_18a2: Expected Obj, but got Unknown
		//IL_17bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_17c2: Expected Obj, but got Unknown
		//IL_17cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_17d0: Expected Obj, but got Unknown
		//IL_30c6: Expected Obj, but got I
		//IL_3189: Expected Obj, but got I
		//IL_319b: Expected I, but got Obj
		//IL_31ab: Expected Obj, but got I
		//IL_1938: Expected Obj, but got I
		//IL_1941: Unknown result type (might be due to invalid IL or missing references)
		//IL_1946: Expected Obj, but got Unknown
		//IL_1903: Unknown result type (might be due to invalid IL or missing references)
		//IL_1908: Expected Obj, but got Unknown
		//IL_1910: Unknown result type (might be due to invalid IL or missing references)
		//IL_1915: Expected Obj, but got Unknown
		//IL_191e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1923: Expected Obj, but got Unknown
		//IL_314f: Expected Obj, but got I
		//IL_18b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_18b5: Expected Obj, but got Unknown
		//IL_18be: Unknown result type (might be due to invalid IL or missing references)
		//IL_18c3: Expected Obj, but got Unknown
		//IL_3212: Expected Obj, but got I
		//IL_19e5: Expected Obj, but got I
		//IL_19ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_19f3: Expected Obj, but got Unknown
		//IL_19b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_19b5: Expected Obj, but got Unknown
		//IL_19bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_19c2: Expected Obj, but got Unknown
		//IL_19cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_19d0: Expected Obj, but got Unknown
		//IL_1a8b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a90: Expected I4, but got Unknown
		//IL_1aa9: Expected I, but got Obj
		//IL_1ab9: Expected Obj, but got I
		//IL_31d8: Expected Obj, but got I
		//IL_1954: Unknown result type (might be due to invalid IL or missing references)
		//IL_1959: Expected Obj, but got Unknown
		//IL_1962: Unknown result type (might be due to invalid IL or missing references)
		//IL_1967: Expected Obj, but got Unknown
		//IL_1a5d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a62: Expected Obj, but got Unknown
		//IL_1a6a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a6f: Expected Obj, but got Unknown
		//IL_1a78: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a7d: Expected Obj, but got Unknown
		//IL_327d: Expected I, but got Obj
		//IL_328d: Expected Obj, but got I
		//IL_1ae6: Expected Obj, but got I
		//IL_1aef: Unknown result type (might be due to invalid IL or missing references)
		//IL_1af4: Expected Obj, but got Unknown
		//IL_1a01: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a06: Expected Obj, but got Unknown
		//IL_1a0f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a14: Expected Obj, but got Unknown
		//IL_3231: Expected Obj, but got I
		//IL_32f4: Expected Obj, but got I
		//IL_3306: Expected I, but got Obj
		//IL_3316: Expected Obj, but got I
		//IL_1b8a: Expected Obj, but got I
		//IL_1b93: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b98: Expected Obj, but got Unknown
		//IL_1b55: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b5a: Expected Obj, but got Unknown
		//IL_1b62: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b67: Expected Obj, but got Unknown
		//IL_1b70: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b75: Expected Obj, but got Unknown
		//IL_32ba: Expected Obj, but got I
		//IL_1b02: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b07: Expected Obj, but got Unknown
		//IL_1b10: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b15: Expected Obj, but got Unknown
		//IL_337d: Expected Obj, but got I
		//IL_3390: Unknown result type (might be due to invalid IL or missing references)
		//IL_3395: Expected I4, but got Unknown
		//IL_33ae: Expected I, but got Obj
		//IL_33be: Expected Obj, but got I
		//IL_1c37: Expected Obj, but got I
		//IL_1c40: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c45: Expected Obj, but got Unknown
		//IL_1c02: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c07: Expected Obj, but got Unknown
		//IL_1c0f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c14: Expected Obj, but got Unknown
		//IL_1c1d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c22: Expected Obj, but got Unknown
		//IL_3343: Expected Obj, but got I
		//IL_1ba6: Unknown result type (might be due to invalid IL or missing references)
		//IL_1bab: Expected Obj, but got Unknown
		//IL_1bb4: Unknown result type (might be due to invalid IL or missing references)
		//IL_1bb9: Expected Obj, but got Unknown
		//IL_3437: Expected I, but got Obj
		//IL_3447: Expected Obj, but got I
		//IL_1ce4: Expected Obj, but got I
		//IL_1ced: Unknown result type (might be due to invalid IL or missing references)
		//IL_1cf2: Expected Obj, but got Unknown
		//IL_1caf: Unknown result type (might be due to invalid IL or missing references)
		//IL_1cb4: Expected Obj, but got Unknown
		//IL_1cbc: Unknown result type (might be due to invalid IL or missing references)
		//IL_1cc1: Expected Obj, but got Unknown
		//IL_1cca: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ccf: Expected Obj, but got Unknown
		//IL_33eb: Expected Obj, but got I
		//IL_1c53: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c58: Expected Obj, but got Unknown
		//IL_1c61: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c66: Expected Obj, but got Unknown
		//IL_34ae: Expected Obj, but got I
		//IL_34c0: Expected I, but got Obj
		//IL_34d0: Expected Obj, but got I
		//IL_1d88: Expected Obj, but got I
		//IL_1d91: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d96: Expected Obj, but got Unknown
		//IL_1d53: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d58: Expected Obj, but got Unknown
		//IL_1d60: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d65: Expected Obj, but got Unknown
		//IL_1d6e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d73: Expected Obj, but got Unknown
		//IL_3474: Expected Obj, but got I
		//IL_1d00: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d05: Expected Obj, but got Unknown
		//IL_1d0e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d13: Expected Obj, but got Unknown
		//IL_3537: Expected Obj, but got I
		//IL_354a: Unknown result type (might be due to invalid IL or missing references)
		//IL_354f: Expected I4, but got Unknown
		//IL_3568: Expected I, but got Obj
		//IL_3578: Expected Obj, but got I
		//IL_1e35: Expected Obj, but got I
		//IL_1e3e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1e43: Expected Obj, but got Unknown
		//IL_1e00: Unknown result type (might be due to invalid IL or missing references)
		//IL_1e05: Expected Obj, but got Unknown
		//IL_1e0d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1e12: Expected Obj, but got Unknown
		//IL_1e1b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1e20: Expected Obj, but got Unknown
		//IL_34fd: Expected Obj, but got I
		//IL_1da4: Unknown result type (might be due to invalid IL or missing references)
		//IL_1da9: Expected Obj, but got Unknown
		//IL_1db2: Unknown result type (might be due to invalid IL or missing references)
		//IL_1db7: Expected Obj, but got Unknown
		//IL_35f1: Expected I, but got Obj
		//IL_3601: Expected Obj, but got I
		//IL_1ee2: Expected Obj, but got I
		//IL_1eeb: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ef0: Expected Obj, but got Unknown
		//IL_1ead: Unknown result type (might be due to invalid IL or missing references)
		//IL_1eb2: Expected Obj, but got Unknown
		//IL_1eba: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ebf: Expected Obj, but got Unknown
		//IL_1ec8: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ecd: Expected Obj, but got Unknown
		//IL_35a5: Expected Obj, but got I
		//IL_1e51: Unknown result type (might be due to invalid IL or missing references)
		//IL_1e56: Expected Obj, but got Unknown
		//IL_1e5f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1e64: Expected Obj, but got Unknown
		//IL_3668: Expected Obj, but got I
		//IL_367b: Unknown result type (might be due to invalid IL or missing references)
		//IL_3680: Expected I4, but got Unknown
		//IL_3695: Expected I, but got Obj
		//IL_36a5: Expected Obj, but got I
		//IL_1f86: Expected Obj, but got I
		//IL_1f8f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f94: Expected Obj, but got Unknown
		//IL_1f51: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f56: Expected Obj, but got Unknown
		//IL_1f5e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f63: Expected Obj, but got Unknown
		//IL_1f6c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f71: Expected Obj, but got Unknown
		//IL_362e: Expected Obj, but got I
		//IL_1efe: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f03: Expected Obj, but got Unknown
		//IL_1f0c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f11: Expected Obj, but got Unknown
		//IL_370c: Expected Obj, but got I
		//IL_2033: Expected Obj, but got I
		//IL_203c: Unknown result type (might be due to invalid IL or missing references)
		//IL_2041: Expected Obj, but got Unknown
		//IL_1ffe: Unknown result type (might be due to invalid IL or missing references)
		//IL_2003: Expected Obj, but got Unknown
		//IL_200b: Unknown result type (might be due to invalid IL or missing references)
		//IL_2010: Expected Obj, but got Unknown
		//IL_2019: Unknown result type (might be due to invalid IL or missing references)
		//IL_201e: Expected Obj, but got Unknown
		//IL_36d2: Expected Obj, but got I
		//IL_1fa2: Unknown result type (might be due to invalid IL or missing references)
		//IL_1fa7: Expected Obj, but got Unknown
		//IL_1fb0: Unknown result type (might be due to invalid IL or missing references)
		//IL_1fb5: Expected Obj, but got Unknown
		//IL_20a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_20a7: Expected Obj, but got Unknown
		//IL_20af: Unknown result type (might be due to invalid IL or missing references)
		//IL_20b4: Expected Obj, but got Unknown
		//IL_20bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_20c2: Expected Obj, but got Unknown
		//IL_204f: Unknown result type (might be due to invalid IL or missing references)
		//IL_2054: Expected Obj, but got Unknown
		//IL_205d: Unknown result type (might be due to invalid IL or missing references)
		//IL_2062: Expected Obj, but got Unknown
		List<ISkillDetail> list = new List<ISkillDetail>(3);
		<Details>k__BackingField = list;
		ISkillDetail skillDetail = CreateSkillDetail();
		List<ISkillDetail> list2 = <Details>k__BackingField;
		list2.Add(skillDetail);
		global::SkillData skillData = <SkillMaster>k__BackingField;
		SkillAbilityType abilityType = (SkillAbilityType)skillData.AbilityType11;
		int floatAbilityValue = skillData.FloatAbilityValue11;
		float abilityValue = Math.MasterInt2Float(floatAbilityValue);
		bool flag = StandaloneSimulator.RaceUtil.IsDebuff(abilityType, abilityValue);
		nint num = (nint)skillDetail;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v478 @ X8_v6 (Il2CppClass<StandaloneSimulator.ISkillDetail>)+12E]");
		object obj = 0;
		if (obj == null)
		{
			goto IL_0111;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v478 @ X8_v6 (Il2CppClass<StandaloneSimulator.ISkillDetail>)+B0]");
		object obj2 = 0;
		object obj3 = obj2 + 8;
		while (true)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v520 @ X10_v260-8]");
			object obj4 = 0;
			if (obj4 == typeof(ISkillDetail))
			{
				break;
			}
			obj--;
			obj3 += 16;
			if ((nint)obj != 1)
			{
				continue;
			}
			goto IL_0111;
		}
		object obj5 = obj3;
		object obj6 = obj5 + 13;
		object obj7 = num + obj6;
		object obj8 = obj7 + 312;
		goto IL_2134;
		IL_2b65:
		object obj10 = default;
		object obj9 = obj10;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2162 @ X0_v106+8]");
		object obj11 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: v2164 @ X8_v79 (should have been resolved before IL gen)");
		ISkillDetail skillDetail2;
		nint num2 = (nint)skillDetail2;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2168 @ X8_v80 (Il2CppClass<StandaloneSimulator.ISkillDetail>)+12E]");
		object obj12 = 0;
		if (obj12 == null)
		{
			goto IL_1190;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2168 @ X8_v80 (Il2CppClass<StandaloneSimulator.ISkillDetail>)+B0]");
		object obj13 = 0;
		object obj14 = obj13 + 8;
		while (true)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2211 @ X10_v154-8]");
			object obj15 = 0;
			if (obj15 == typeof(ISkillDetail))
			{
				break;
			}
			obj12--;
			obj14 += 16;
			if ((nint)obj12 != 1)
			{
				continue;
			}
			goto IL_1190;
		}
		object obj16 = obj14;
		object obj17 = obj16 + 14;
		object obj18 = num2 + obj17;
		object obj19 = obj18 + 312;
		goto IL_2bee;
		IL_10e3:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @46C9C04");
		int num3 = 12;
		goto IL_2b65;
		IL_3253:
		object obj21 = default;
		object obj20 = obj21;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v3229 @ X0_v170+8]");
		int num4 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: v3231 @ X8_v126 (should have been resolved before IL gen)");
		ISkillDetail skillDetail3;
		nint num5 = (nint)skillDetail3;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v3236 @ X8_v127 (Il2CppClass<StandaloneSimulator.ISkillDetail>)+12E]");
		object obj22 = 0;
		if (obj22 == null)
		{
			goto IL_1bd9;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v3236 @ X8_v127 (Il2CppClass<StandaloneSimulator.ISkillDetail>)+B0]");
		object obj23 = 0;
		object obj24 = obj23 + 8;
		while (true)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v3278 @ X10_v88-8]");
			object obj25 = 0;
			if (obj25 == typeof(ISkillDetail))
			{
				break;
			}
			obj22--;
			obj24 += 16;
			if ((nint)obj22 != 1)
			{
				continue;
			}
			goto IL_1bd9;
		}
		object obj26 = obj24;
		object obj27 = obj26 + 12;
		object obj28 = num5 + obj27;
		object obj29 = obj28 + 312;
		goto IL_32dc;
		IL_3171:
		object obj31 = default;
		object obj30 = obj31;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v3060 @ X0_v161+8]");
		object obj32 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: v3062 @ X8_v119 (should have been resolved before IL gen)");
		nint num6 = (nint)skillDetail3;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v3066 @ X8_v120 (Il2CppClass<StandaloneSimulator.ISkillDetail>)+12E]");
		object obj33 = 0;
		if (obj33 == null)
		{
			goto IL_1a34;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v3066 @ X8_v120 (Il2CppClass<StandaloneSimulator.ISkillDetail>)+B0]");
		object obj34 = 0;
		object obj35 = obj34 + 8;
		while (true)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v3109 @ X10_v98-8]");
			object obj36 = 0;
			if (obj36 == typeof(ISkillDetail))
			{
				break;
			}
			obj33--;
			obj35 += 16;
			if ((nint)obj33 != 1)
			{
				continue;
			}
			goto IL_1a34;
		}
		object obj37 = obj35;
		object obj38 = obj37 + 14;
		object obj39 = num6 + obj38;
		object obj40 = obj39 + 312;
		goto IL_31fa;
		IL_0111:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @46C9C04");
		goto IL_2134;
		IL_2134:
		object obj41 = obj8;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v538 @ X0_v14+8]");
		object obj42 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: v540 @ X8_v8 (should have been resolved before IL gen)");
		global::SkillData skillData2 = <SkillMaster>k__BackingField;
		SkillAbilityType abilityType2 = (SkillAbilityType)skillData2.AbilityType11;
		SkillCategory skillCategory = StandaloneSimulator.RaceUtil.GetSkillCategory(abilityType2);
		nint num7 = (nint)skillDetail;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v545 @ X8_v10 (Il2CppClass<StandaloneSimulator.ISkillDetail>)+12E]");
		object obj43 = 0;
		if (obj43 == null)
		{
			goto IL_0204;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v545 @ X8_v10 (Il2CppClass<StandaloneSimulator.ISkillDetail>)+B0]");
		object obj44 = 0;
		object obj45 = obj44 + 8;
		while (true)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v587 @ X10_v255-8]");
			object obj46 = 0;
			if (obj46 == typeof(ISkillDetail))
			{
				break;
			}
			obj43--;
			obj45 += 16;
			if ((nint)obj43 != 1)
			{
				continue;
			}
			goto IL_0204;
		}
		object obj47 = obj45;
		object obj48 = obj47 + 15;
		object obj49 = num7 + obj48;
		object obj50 = obj49 + 312;
		goto IL_2197;
		IL_138e:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @46C9C04");
		int num8 = 14;
		goto IL_2da8;
		IL_2da8:
		object obj52 = default;
		object obj51 = obj52;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2482 @ X0_v120+8]");
		object obj53 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: v2484 @ X8_v91 (should have been resolved before IL gen)");
		object obj54 = default;
		bool isDebuff = (byte)(obj54 & 1) != 0;
		SkillCategory category = default;
		string skillMainAudioId = ResourcePath.GetSkillMainAudioId(isDebuff, category);
		nint num9 = (nint)skillDetail2;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2492 @ X8_v92 (Il2CppClass<StandaloneSimulator.ISkillDetail>)+12E]");
		object obj55 = 0;
		if (obj55 == null)
		{
			goto IL_143b;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2492 @ X8_v92 (Il2CppClass<StandaloneSimulator.ISkillDetail>)+B0]");
		object obj56 = 0;
		object obj57 = obj56 + 8;
		while (true)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2535 @ X10_v134-8]");
			object obj58 = 0;
			if (obj58 == typeof(ISkillDetail))
			{
				break;
			}
			obj55--;
			obj57 += 16;
			if ((nint)obj55 != 1)
			{
				continue;
			}
			goto IL_143b;
		}
		object obj59 = obj57;
		object obj60 = obj59 + 6;
		object obj61 = num9 + obj60;
		object obj62 = obj61 + 312;
		goto IL_2e50;
		IL_1dd7:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @46C9C04");
		int num10 = 12;
		goto IL_3496;
		IL_1bd9:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @46C9C04");
		num4 = 12;
		goto IL_32dc;
		IL_0204:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @46C9C04");
		goto IL_2197;
		IL_2197:
		object obj63 = obj50;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v605 @ X0_v19+8]");
		object obj64 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: v607 @ X8_v12 (should have been resolved before IL gen)");
		global::SkillData skillData3 = <SkillMaster>k__BackingField;
		SkillAbilityType abilityType3 = (SkillAbilityType)skillData3.AbilityType11;
		SkillIconCategory skillIconCategory = StandaloneSimulator.RaceUtil.GetSkillIconCategory(abilityType3);
		nint num11 = (nint)skillDetail;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v612 @ X8_v14 (Il2CppClass<StandaloneSimulator.ISkillDetail>)+12E]");
		object obj65 = 0;
		if (obj65 == null)
		{
			goto IL_02f7;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v612 @ X8_v14 (Il2CppClass<StandaloneSimulator.ISkillDetail>)+B0]");
		object obj66 = 0;
		object obj67 = obj66 + 8;
		while (true)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v655 @ X10_v250-8]");
			object obj68 = 0;
			if (obj68 == typeof(ISkillDetail))
			{
				break;
			}
			obj65--;
			obj67 += 16;
			if ((nint)obj65 != 1)
			{
				continue;
			}
			goto IL_02f7;
		}
		object obj69 = obj67;
		object obj70 = obj69 + 17;
		object obj71 = num11 + obj70;
		object obj72 = obj71 + 312;
		goto IL_21fa;
		IL_0c07:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @46C9C04");
		goto IL_28ab;
		IL_28ab:
		object obj74 = default;
		object obj73 = obj74;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1687 @ X0_v81+8]");
		object obj75 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: v1689 @ X8_v58 (should have been resolved before IL gen)");
		global::SkillData skillData4 = <SkillMaster>k__BackingField;
		SkillAbilityType abilityType4 = (SkillAbilityType)skillData4.AbilityType21;
		SkillCategory skillCategory2 = StandaloneSimulator.RaceUtil.GetSkillCategory(abilityType4);
		nint num12 = (nint)skillDetail2;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1694 @ X8_v60 (Il2CppClass<StandaloneSimulator.ISkillDetail>)+12E]");
		object obj76 = 0;
		if (obj76 == null)
		{
			goto IL_0cfa;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1694 @ X8_v60 (Il2CppClass<StandaloneSimulator.ISkillDetail>)+B0]");
		object obj77 = 0;
		object obj78 = obj77 + 8;
		while (true)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1736 @ X10_v184-8]");
			object obj79 = 0;
			if (obj79 == typeof(ISkillDetail))
			{
				break;
			}
			obj76--;
			obj78 += 16;
			if ((nint)obj76 != 1)
			{
				continue;
			}
			goto IL_0cfa;
		}
		object obj80 = obj78;
		object obj81 = obj80 + 15;
		object obj82 = num12 + obj81;
		object obj83 = obj82 + 312;
		goto IL_290e;
		IL_351f:
		object obj85 = default;
		object obj84 = obj85;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v3628 @ X0_v187+8]");
		object obj86 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: v3630 @ X8_v141 (should have been resolved before IL gen)");
		object obj87 = default;
		bool isDebuff2 = (byte)(obj87 & 1) != 0;
		SkillCategory category2 = default;
		string skillMainAudioId2 = ResourcePath.GetSkillMainAudioId(isDebuff2, category2);
		nint num13 = (nint)skillDetail3;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v3638 @ X8_v142 (Il2CppClass<StandaloneSimulator.ISkillDetail>)+12E]");
		object obj88 = 0;
		if (obj88 == null)
		{
			goto IL_1f31;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v3638 @ X8_v142 (Il2CppClass<StandaloneSimulator.ISkillDetail>)+B0]");
		object obj89 = 0;
		object obj90 = obj89 + 8;
		while (true)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v3681 @ X10_v63-8]");
			object obj91 = 0;
			if (obj91 == typeof(ISkillDetail))
			{
				break;
			}
			obj88--;
			obj90 += 16;
			if ((nint)obj88 != 1)
			{
				continue;
			}
			goto IL_1f31;
		}
		object obj92 = obj90;
		object obj93 = obj92 + 6;
		object obj94 = num13 + obj93;
		object obj95 = obj94 + 312;
		goto IL_35c7;
		IL_1c86:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @46C9C04");
		num4 = 14;
		goto IL_3365;
		IL_02f7:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @46C9C04");
		goto IL_21fa;
		IL_21fa:
		object obj96 = obj72;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v685 @ X0_v24+8]");
		int num14 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: v687 @ X8_v16 (should have been resolved before IL gen)");
		nint num15 = (nint)skillDetail;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v692 @ X8_v17 (Il2CppClass<StandaloneSimulator.ISkillDetail>)+12E]");
		object obj97 = 0;
		if (obj97 == null)
		{
			goto IL_039b;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v692 @ X8_v17 (Il2CppClass<StandaloneSimulator.ISkillDetail>)+B0]");
		object obj98 = 0;
		object obj99 = obj98 + 8;
		while (true)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v734 @ X10_v245-8]");
			object obj100 = 0;
			if (obj100 == typeof(ISkillDetail))
			{
				break;
			}
			obj97--;
			obj99 += 16;
			if ((nint)obj97 != 1)
			{
				continue;
			}
			goto IL_039b;
		}
		object obj101 = obj99;
		object obj102 = obj101 + 12;
		object obj103 = num15 + obj102;
		object obj104 = obj103 + 312;
		goto IL_2283;
		IL_1190:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @46C9C04");
		num3 = 14;
		goto IL_2bee;
		IL_2bee:
		object obj105 = obj19;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2241 @ X0_v109+8]");
		object obj106 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: v2243 @ X8_v82 (should have been resolved before IL gen)");
		object obj107 = default;
		bool isDebuff3 = (byte)(obj107 & 1) != 0;
		SkillCategory category3 = default;
		string skillActivateEffectName = ResourcePath.GetSkillActivateEffectName(isDebuff3, category3);
		nint num16 = (nint)skillDetail2;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2251 @ X8_v83 (Il2CppClass<StandaloneSimulator.ISkillDetail>)+12E]");
		object obj108 = 0;
		if (obj108 == null)
		{
			goto IL_123d;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2251 @ X8_v83 (Il2CppClass<StandaloneSimulator.ISkillDetail>)+B0]");
		object obj109 = 0;
		object obj110 = obj109 + 8;
		while (true)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2294 @ X10_v149-8]");
			object obj111 = 0;
			if (obj111 == typeof(ISkillDetail))
			{
				break;
			}
			obj108--;
			obj110 += 16;
			if ((nint)obj108 != 1)
			{
				continue;
			}
			goto IL_123d;
		}
		object obj112 = obj110;
		object obj113 = obj112 + 4;
		object obj114 = num16 + obj113;
		object obj115 = obj114 + 312;
		goto IL_2c96;
		IL_3496:
		object obj117 = default;
		object obj116 = obj117;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v3549 @ X0_v184+8]");
		object obj118 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: v3551 @ X8_v138 (should have been resolved before IL gen)");
		nint num17 = (nint)skillDetail3;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v3555 @ X8_v139 (Il2CppClass<StandaloneSimulator.ISkillDetail>)+12E]");
		object obj119 = 0;
		if (obj119 == null)
		{
			goto IL_1e84;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v3555 @ X8_v139 (Il2CppClass<StandaloneSimulator.ISkillDetail>)+B0]");
		object obj120 = 0;
		object obj121 = obj120 + 8;
		while (true)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v3598 @ X10_v68-8]");
			object obj122 = 0;
			if (obj122 == typeof(ISkillDetail))
			{
				break;
			}
			obj119--;
			obj121 += 16;
			if ((nint)obj119 != 1)
			{
				continue;
			}
			goto IL_1e84;
		}
		object obj123 = obj121;
		object obj124 = obj123 + 14;
		object obj125 = num17 + obj124;
		obj85 = obj125 + 312;
		goto IL_351f;
		IL_3365:
		object obj127 = default;
		object obj126 = obj127;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v3387 @ X0_v176+8]");
		object obj128 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: v3389 @ X8_v132 (should have been resolved before IL gen)");
		object obj129 = default;
		bool isDebuff4 = (byte)(obj129 & 1) != 0;
		SkillCategory category4 = default;
		string skillActivateEffectName2 = ResourcePath.GetSkillActivateEffectName(isDebuff4, category4);
		nint num18 = (nint)skillDetail3;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v3397 @ X8_v133 (Il2CppClass<StandaloneSimulator.ISkillDetail>)+12E]");
		object obj130 = 0;
		if (obj130 == null)
		{
			goto IL_1d33;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v3397 @ X8_v133 (Il2CppClass<StandaloneSimulator.ISkillDetail>)+B0]");
		object obj131 = 0;
		object obj132 = obj131 + 8;
		while (true)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v3440 @ X10_v78-8]");
			object obj133 = 0;
			if (obj133 == typeof(ISkillDetail))
			{
				break;
			}
			obj130--;
			obj132 += 16;
			if ((nint)obj130 != 1)
			{
				continue;
			}
			goto IL_1d33;
		}
		object obj134 = obj132;
		object obj135 = obj134 + 4;
		object obj136 = num18 + obj135;
		object obj137 = obj136 + 312;
		goto IL_340d;
		IL_039b:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @46C9C04");
		num14 = 12;
		goto IL_2283;
		IL_2283:
		object obj138 = obj104;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v764 @ X0_v27+8]");
		object obj139 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: v766 @ X8_v19 (should have been resolved before IL gen)");
		nint num19 = (nint)skillDetail;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v771 @ X8_v20 (Il2CppClass<StandaloneSimulator.ISkillDetail>)+12E]");
		object obj140 = 0;
		if (obj140 == null)
		{
			goto IL_0448;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v771 @ X8_v20 (Il2CppClass<StandaloneSimulator.ISkillDetail>)+B0]");
		object obj141 = 0;
		object obj142 = obj141 + 8;
		while (true)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v814 @ X10_v240-8]");
			object obj143 = 0;
			if (obj143 == typeof(ISkillDetail))
			{
				break;
			}
			obj140--;
			obj142 += 16;
			if ((nint)obj140 != 1)
			{
				continue;
			}
			goto IL_0448;
		}
		object obj144 = obj142;
		object obj145 = obj144 + 14;
		object obj146 = num19 + obj145;
		object obj147 = obj146 + 312;
		goto IL_230c;
		IL_0cfa:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @46C9C04");
		goto IL_290e;
		IL_290e:
		object obj148 = obj83;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1754 @ X0_v86+8]");
		object obj149 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: v1756 @ X8_v62 (should have been resolved before IL gen)");
		global::SkillData skillData5 = <SkillMaster>k__BackingField;
		SkillAbilityType abilityType5 = (SkillAbilityType)skillData5.AbilityType21;
		SkillIconCategory skillIconCategory2 = StandaloneSimulator.RaceUtil.GetSkillIconCategory(abilityType5);
		nint num20 = (nint)skillDetail2;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1761 @ X8_v64 (Il2CppClass<StandaloneSimulator.ISkillDetail>)+12E]");
		object obj150 = 0;
		if (obj150 == null)
		{
			goto IL_0ded;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1761 @ X8_v64 (Il2CppClass<StandaloneSimulator.ISkillDetail>)+B0]");
		object obj151 = 0;
		object obj152 = obj151 + 8;
		while (true)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1804 @ X10_v179-8]");
			object obj153 = 0;
			if (obj153 == typeof(ISkillDetail))
			{
				break;
			}
			obj150--;
			obj152 += 16;
			if ((nint)obj150 != 1)
			{
				continue;
			}
			goto IL_0ded;
		}
		object obj154 = obj152;
		object obj155 = obj154 + 17;
		object obj156 = num20 + obj155;
		object obj157 = obj156 + 312;
		goto IL_2971;
		IL_1f31:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @46C9C04");
		goto IL_35c7;
		IL_17f0:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @46C9C04");
		goto IL_3085;
		IL_0448:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @46C9C04");
		num14 = 14;
		goto IL_230c;
		IL_230c:
		object obj158 = obj147;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v844 @ X0_v30+8]");
		object obj159 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: v846 @ X8_v22 (should have been resolved before IL gen)");
		object obj160 = default;
		bool isDebuff5 = (byte)(obj160 & 1) != 0;
		SkillCategory category5 = default;
		string skillEffectName = ResourcePath.GetSkillEffectName(isDebuff5, category5);
		nint num21 = (nint)skillDetail;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v862 @ X8_v24 (Il2CppClass<StandaloneSimulator.ISkillDetail>)+12E]");
		object obj161 = 0;
		if (obj161 == null)
		{
			goto IL_0549;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v862 @ X8_v24 (Il2CppClass<StandaloneSimulator.ISkillDetail>)+B0]");
		object obj162 = 0;
		object obj163 = obj162 + 8;
		while (true)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v905 @ X10_v235-8]");
			object obj164 = 0;
			if (obj164 == typeof(ISkillDetail))
			{
				break;
			}
			obj161--;
			obj163 += 16;
			if ((nint)obj161 != 1)
			{
				continue;
			}
			goto IL_0549;
		}
		object obj165 = obj163;
		object obj166 = obj165 + 2;
		object obj167 = num21 + obj166;
		object obj168 = obj167 + 312;
		goto IL_2365;
		IL_14df:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @46C9C04");
		int num22 = 12;
		goto IL_2ed9;
		IL_2ed9:
		object obj170 = default;
		object obj169 = obj170;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2644 @ X0_v128+8]");
		object obj171 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: v2646 @ X8_v97 (should have been resolved before IL gen)");
		object obj172 = default;
		bool isDebuff6 = (byte)(obj172 & 1) != 0;
		string skillActivateAudioId = ResourcePath.GetSkillActivateAudioId(isDebuff6);
		nint num23 = (nint)skillDetail2;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2653 @ X8_v98 (Il2CppClass<StandaloneSimulator.ISkillDetail>)+12E]");
		object obj173 = 0;
		if (obj173 == null)
		{
			goto IL_158c;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2653 @ X8_v98 (Il2CppClass<StandaloneSimulator.ISkillDetail>)+B0]");
		object obj174 = 0;
		object obj175 = obj174 + 8;
		while (true)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2696 @ X10_v124-8]");
			object obj176 = 0;
			if (obj176 == typeof(ISkillDetail))
			{
				break;
			}
			obj173--;
			obj175 += 16;
			if ((nint)obj173 != 1)
			{
				continue;
			}
			goto IL_158c;
		}
		object obj177 = obj175;
		object obj178 = obj177 + 8;
		object obj179 = num23 + obj178;
		object obj180 = obj179 + 312;
		goto IL_2f7d;
		IL_3085:
		object obj182 = default;
		object obj181 = obj182;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2901 @ X0_v153+8]");
		object obj183 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: v2903 @ X8_v112 (should have been resolved before IL gen)");
		global::SkillData skillData6 = <SkillMaster>k__BackingField;
		SkillAbilityType abilityType6 = (SkillAbilityType)skillData6.AbilityType31;
		SkillIconCategory skillIconCategory3 = StandaloneSimulator.RaceUtil.GetSkillIconCategory(abilityType6);
		nint num24 = (nint)skillDetail3;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2908 @ X8_v114 (Il2CppClass<StandaloneSimulator.ISkillDetail>)+12E]");
		object obj184 = 0;
		if (obj184 == null)
		{
			goto IL_18e3;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2908 @ X8_v114 (Il2CppClass<StandaloneSimulator.ISkillDetail>)+B0]");
		object obj185 = 0;
		object obj186 = obj185 + 8;
		while (true)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2951 @ X10_v108-8]");
			object obj187 = 0;
			if (obj187 == typeof(ISkillDetail))
			{
				break;
			}
			obj184--;
			obj186 += 16;
			if ((nint)obj184 != 1)
			{
				continue;
			}
			goto IL_18e3;
		}
		object obj188 = obj186;
		object obj189 = obj188 + 17;
		object obj190 = num24 + obj189;
		object obj191 = obj190 + 312;
		goto IL_30e8;
		IL_16fd:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @46C9C04");
		goto IL_3022;
		IL_0549:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @46C9C04");
		goto IL_2365;
		IL_2365:
		object obj192 = obj168;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v935 @ X0_v36+8]");
		int num25 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: v937 @ X8_v26 (should have been resolved before IL gen)");
		nint num26 = (nint)skillDetail;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v942 @ X8_v27 (Il2CppClass<StandaloneSimulator.ISkillDetail>)+12E]");
		object obj193 = 0;
		if (obj193 == null)
		{
			goto IL_05ed;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v942 @ X8_v27 (Il2CppClass<StandaloneSimulator.ISkillDetail>)+B0]");
		object obj194 = 0;
		object obj195 = obj194 + 8;
		while (true)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v984 @ X10_v230-8]");
			object obj196 = 0;
			if (obj196 == typeof(ISkillDetail))
			{
				break;
			}
			obj193--;
			obj195 += 16;
			if ((nint)obj193 != 1)
			{
				continue;
			}
			goto IL_05ed;
		}
		object obj197 = obj195;
		object obj198 = obj197 + 12;
		object obj199 = num26 + obj198;
		object obj200 = obj199 + 312;
		goto IL_23ee;
		IL_0ded:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @46C9C04");
		goto IL_2971;
		IL_2971:
		object obj201 = obj157;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1834 @ X0_v91+8]");
		int num27 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: v1836 @ X8_v66 (should have been resolved before IL gen)");
		nint num28 = (nint)skillDetail2;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1841 @ X8_v67 (Il2CppClass<StandaloneSimulator.ISkillDetail>)+12E]");
		object obj202 = 0;
		if (obj202 == null)
		{
			goto IL_0e91;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1841 @ X8_v67 (Il2CppClass<StandaloneSimulator.ISkillDetail>)+B0]");
		object obj203 = 0;
		object obj204 = obj203 + 8;
		while (true)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1883 @ X10_v174-8]");
			object obj205 = 0;
			if (obj205 == typeof(ISkillDetail))
			{
				break;
			}
			obj202--;
			obj204 += 16;
			if ((nint)obj202 != 1)
			{
				continue;
			}
			goto IL_0e91;
		}
		object obj206 = obj204;
		object obj207 = obj206 + 12;
		object obj208 = num28 + obj207;
		object obj209 = obj208 + 312;
		goto IL_29fa;
		IL_3650:
		object obj211 = default;
		object obj210 = obj211;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v3790 @ X0_v195+8]");
		object obj212 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: v3792 @ X8_v147 (should have been resolved before IL gen)");
		object obj213 = default;
		bool isDebuff7 = (byte)(obj213 & 1) != 0;
		string skillActivateAudioId2 = ResourcePath.GetSkillActivateAudioId(isDebuff7);
		nint num29 = (nint)skillDetail3;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v3799 @ X8_v148 (Il2CppClass<StandaloneSimulator.ISkillDetail>)+12E]");
		object obj214 = 0;
		if (obj214 == null)
		{
			goto IL_2082;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v3799 @ X8_v148 (Il2CppClass<StandaloneSimulator.ISkillDetail>)+B0]");
		object obj215 = 0;
		object obj216 = obj215 + 8;
		while (true)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v3842 @ X10_v53-8]");
			object obj217 = 0;
			if (obj217 == typeof(ISkillDetail))
			{
				break;
			}
			obj214--;
			obj216 += 16;
			if ((nint)obj214 != 1)
			{
				continue;
			}
			goto IL_2082;
		}
		object obj218 = obj216;
		object obj219 = obj218 + 8;
		object obj220 = num29 + obj219;
		object obj221 = obj220 + 312;
		goto IL_36f4;
		IL_3022:
		object obj223 = default;
		object obj222 = obj223;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2834 @ X0_v148+8]");
		object obj224 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: v2836 @ X8_v108 (should have been resolved before IL gen)");
		global::SkillData skillData7 = <SkillMaster>k__BackingField;
		SkillAbilityType abilityType7 = (SkillAbilityType)skillData7.AbilityType31;
		SkillCategory skillCategory3 = StandaloneSimulator.RaceUtil.GetSkillCategory(abilityType7);
		nint num30 = (nint)skillDetail3;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2841 @ X8_v110 (Il2CppClass<StandaloneSimulator.ISkillDetail>)+12E]");
		object obj225 = 0;
		if (obj225 == null)
		{
			goto IL_17f0;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2841 @ X8_v110 (Il2CppClass<StandaloneSimulator.ISkillDetail>)+B0]");
		object obj226 = 0;
		object obj227 = obj226 + 8;
		while (true)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2883 @ X10_v113-8]");
			object obj228 = 0;
			if (obj228 == typeof(ISkillDetail))
			{
				break;
			}
			obj225--;
			obj227 += 16;
			if ((nint)obj225 != 1)
			{
				continue;
			}
			goto IL_17f0;
		}
		object obj229 = obj227;
		object obj230 = obj229 + 15;
		object obj231 = num30 + obj230;
		obj182 = obj231 + 312;
		goto IL_3085;
		IL_05ed:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @46C9C04");
		num25 = 12;
		goto IL_23ee;
		IL_23ee:
		object obj232 = obj200;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1014 @ X0_v39+8]");
		object obj233 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: v1016 @ X8_v29 (should have been resolved before IL gen)");
		nint num31 = (nint)skillDetail;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1020 @ X8_v30 (Il2CppClass<StandaloneSimulator.ISkillDetail>)+12E]");
		object obj234 = 0;
		if (obj234 == null)
		{
			goto IL_069a;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1020 @ X8_v30 (Il2CppClass<StandaloneSimulator.ISkillDetail>)+B0]");
		object obj235 = 0;
		object obj236 = obj235 + 8;
		while (true)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1063 @ X10_v225-8]");
			object obj237 = 0;
			if (obj237 == typeof(ISkillDetail))
			{
				break;
			}
			obj234--;
			obj236 += 16;
			if ((nint)obj234 != 1)
			{
				continue;
			}
			goto IL_069a;
		}
		object obj238 = obj236;
		object obj239 = obj238 + 14;
		object obj240 = num31 + obj239;
		object obj241 = obj240 + 312;
		goto IL_2477;
		IL_123d:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @46C9C04");
		goto IL_2c96;
		IL_2c96:
		object obj242 = obj115;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2324 @ X0_v114+8]");
		num8 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: v2326 @ X8_v85 (should have been resolved before IL gen)");
		nint num32 = (nint)skillDetail2;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2331 @ X8_v86 (Il2CppClass<StandaloneSimulator.ISkillDetail>)+12E]");
		object obj243 = 0;
		if (obj243 == null)
		{
			goto IL_12e1;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2331 @ X8_v86 (Il2CppClass<StandaloneSimulator.ISkillDetail>)+B0]");
		object obj244 = 0;
		object obj245 = obj244 + 8;
		while (true)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2373 @ X10_v144-8]");
			object obj246 = 0;
			if (obj246 == typeof(ISkillDetail))
			{
				break;
			}
			obj243--;
			obj245 += 16;
			if ((nint)obj243 != 1)
			{
				continue;
			}
			goto IL_12e1;
		}
		object obj247 = obj245;
		object obj248 = obj247 + 12;
		object obj249 = num32 + obj248;
		object obj250 = obj249 + 312;
		goto IL_2d1f;
		IL_18e3:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @46C9C04");
		goto IL_30e8;
		IL_32dc:
		object obj251 = obj29;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v3308 @ X0_v173+8]");
		object obj252 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: v3310 @ X8_v129 (should have been resolved before IL gen)");
		nint num33 = (nint)skillDetail3;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v3314 @ X8_v130 (Il2CppClass<StandaloneSimulator.ISkillDetail>)+12E]");
		object obj253 = 0;
		if (obj253 == null)
		{
			goto IL_1c86;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v3314 @ X8_v130 (Il2CppClass<StandaloneSimulator.ISkillDetail>)+B0]");
		object obj254 = 0;
		object obj255 = obj254 + 8;
		while (true)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v3357 @ X10_v83-8]");
			object obj256 = 0;
			if (obj256 == typeof(ISkillDetail))
			{
				break;
			}
			obj253--;
			obj255 += 16;
			if ((nint)obj253 != 1)
			{
				continue;
			}
			goto IL_1c86;
		}
		object obj257 = obj255;
		object obj258 = obj257 + 14;
		object obj259 = num33 + obj258;
		obj127 = obj259 + 312;
		goto IL_3365;
		IL_069a:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @46C9C04");
		num25 = 14;
		goto IL_2477;
		IL_2477:
		object obj260 = obj241;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1093 @ X0_v42+8]");
		object obj261 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: v1095 @ X8_v32 (should have been resolved before IL gen)");
		object obj262 = default;
		bool isDebuff8 = (byte)(obj262 & 1) != 0;
		SkillCategory category6 = default;
		string skillActivateEffectName3 = ResourcePath.GetSkillActivateEffectName(isDebuff8, category6);
		nint num34 = (nint)skillDetail;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1103 @ X8_v33 (Il2CppClass<StandaloneSimulator.ISkillDetail>)+12E]");
		object obj263 = 0;
		if (obj263 == null)
		{
			goto IL_0747;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1103 @ X8_v33 (Il2CppClass<StandaloneSimulator.ISkillDetail>)+B0]");
		object obj264 = 0;
		object obj265 = obj264 + 8;
		while (true)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1146 @ X10_v220-8]");
			object obj266 = 0;
			if (obj266 == typeof(ISkillDetail))
			{
				break;
			}
			obj263--;
			obj265 += 16;
			if ((nint)obj263 != 1)
			{
				continue;
			}
			goto IL_0747;
		}
		object obj267 = obj265;
		object obj268 = obj267 + 4;
		object obj269 = num34 + obj268;
		object obj270 = obj269 + 312;
		goto IL_251f;
		IL_0e91:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @46C9C04");
		num27 = 12;
		goto IL_29fa;
		IL_29fa:
		object obj271 = obj209;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1913 @ X0_v94+8]");
		object obj272 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: v1915 @ X8_v69 (should have been resolved before IL gen)");
		nint num35 = (nint)skillDetail2;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1919 @ X8_v70 (Il2CppClass<StandaloneSimulator.ISkillDetail>)+12E]");
		object obj273 = 0;
		if (obj273 == null)
		{
			goto IL_0f3e;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1919 @ X8_v70 (Il2CppClass<StandaloneSimulator.ISkillDetail>)+B0]");
		object obj274 = 0;
		object obj275 = obj274 + 8;
		while (true)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1962 @ X10_v169-8]");
			object obj276 = 0;
			if (obj276 == typeof(ISkillDetail))
			{
				break;
			}
			obj273--;
			obj275 += 16;
			if ((nint)obj273 != 1)
			{
				continue;
			}
			goto IL_0f3e;
		}
		object obj277 = obj275;
		object obj278 = obj277 + 14;
		object obj279 = num35 + obj278;
		object obj280 = obj279 + 312;
		goto IL_2a83;
		IL_36f4:
		object obj281 = obj221;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v3861 @ X0_v200+8]");
		object obj282 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: v3863 @ X8_v150 (should have been resolved before IL gen)");
		global::SkillData skillData8 = <SkillMaster>k__BackingField;
		ProcessAbility processAbility = <>c.<>9__16_2;
		if (processAbility == null)
		{
			object CS$<>8__locals0 = <>c.<>9;
			processAbility = (<>c.<>9__16_2 = (SkillAbilityType skillAbilityType, SkillAbilityValueUsage abilityValueUsage, SkillAbilityValueLevelUsage abilityValueLevelUsage, SkillAbilityAdditionalActivateType additionalActivateType, float num56, SkillTargetType targetType, int targetValue) =>
			{
			});
		}
		skillData8.ProcessDetail3(processAbility);
		return;
		IL_1d33:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @46C9C04");
		goto IL_340d;
		IL_0747:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @46C9C04");
		goto IL_251f;
		IL_251f:
		object obj283 = obj270;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1176 @ X0_v47+8]");
		int num36 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: v1178 @ X8_v35 (should have been resolved before IL gen)");
		nint num37 = (nint)skillDetail;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1183 @ X8_v36 (Il2CppClass<StandaloneSimulator.ISkillDetail>)+12E]");
		object obj284 = 0;
		if (obj284 == null)
		{
			goto IL_07eb;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1183 @ X8_v36 (Il2CppClass<StandaloneSimulator.ISkillDetail>)+B0]");
		object obj285 = 0;
		object obj286 = obj285 + 8;
		while (true)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1225 @ X10_v215-8]");
			object obj287 = 0;
			if (obj287 == typeof(ISkillDetail))
			{
				break;
			}
			obj284--;
			obj286 += 16;
			if ((nint)obj284 != 1)
			{
				continue;
			}
			goto IL_07eb;
		}
		object obj288 = obj286;
		object obj289 = obj288 + 12;
		object obj290 = num37 + obj289;
		object obj291 = obj290 + 312;
		goto IL_25a8;
		IL_143b:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @46C9C04");
		goto IL_2e50;
		IL_2e50:
		object obj292 = obj62;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2565 @ X0_v125+8]");
		num22 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: v2567 @ X8_v94 (should have been resolved before IL gen)");
		nint num38 = (nint)skillDetail2;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2572 @ X8_v95 (Il2CppClass<StandaloneSimulator.ISkillDetail>)+12E]");
		object obj293 = 0;
		if (obj293 == null)
		{
			goto IL_14df;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2572 @ X8_v95 (Il2CppClass<StandaloneSimulator.ISkillDetail>)+B0]");
		object obj294 = 0;
		object obj295 = obj294 + 8;
		while (true)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2614 @ X10_v129-8]");
			object obj296 = 0;
			if (obj296 == typeof(ISkillDetail))
			{
				break;
			}
			obj293--;
			obj295 += 16;
			if ((nint)obj293 != 1)
			{
				continue;
			}
			goto IL_14df;
		}
		object obj297 = obj295;
		object obj298 = obj297 + 12;
		object obj299 = num38 + obj298;
		obj170 = obj299 + 312;
		goto IL_2ed9;
		IL_30e8:
		object obj300 = obj191;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2981 @ X0_v158+8]");
		int num39 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: v2983 @ X8_v116 (should have been resolved before IL gen)");
		nint num40 = (nint)skillDetail3;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2988 @ X8_v117 (Il2CppClass<StandaloneSimulator.ISkillDetail>)+12E]");
		object obj301 = 0;
		if (obj301 == null)
		{
			goto IL_1987;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2988 @ X8_v117 (Il2CppClass<StandaloneSimulator.ISkillDetail>)+B0]");
		object obj302 = 0;
		object obj303 = obj302 + 8;
		while (true)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v3030 @ X10_v103-8]");
			object obj304 = 0;
			if (obj304 == typeof(ISkillDetail))
			{
				break;
			}
			obj301--;
			obj303 += 16;
			if ((nint)obj301 != 1)
			{
				continue;
			}
			goto IL_1987;
		}
		object obj305 = obj303;
		object obj306 = obj305 + 12;
		object obj307 = num40 + obj306;
		obj31 = obj307 + 312;
		goto IL_3171;
		IL_340d:
		object obj308 = obj137;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v3470 @ X0_v181+8]");
		num10 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: v3472 @ X8_v135 (should have been resolved before IL gen)");
		nint num41 = (nint)skillDetail3;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v3477 @ X8_v136 (Il2CppClass<StandaloneSimulator.ISkillDetail>)+12E]");
		object obj309 = 0;
		if (obj309 == null)
		{
			goto IL_1dd7;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v3477 @ X8_v136 (Il2CppClass<StandaloneSimulator.ISkillDetail>)+B0]");
		object obj310 = 0;
		object obj311 = obj310 + 8;
		while (true)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v3519 @ X10_v73-8]");
			object obj312 = 0;
			if (obj312 == typeof(ISkillDetail))
			{
				break;
			}
			obj309--;
			obj311 += 16;
			if ((nint)obj309 != 1)
			{
				continue;
			}
			goto IL_1dd7;
		}
		object obj313 = obj311;
		object obj314 = obj313 + 12;
		object obj315 = num41 + obj314;
		obj117 = obj315 + 312;
		goto IL_3496;
		IL_07eb:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @46C9C04");
		num36 = 12;
		goto IL_25a8;
		IL_25a8:
		object obj316 = obj291;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1255 @ X0_v50+8]");
		object obj317 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: v1257 @ X8_v38 (should have been resolved before IL gen)");
		nint num42 = (nint)skillDetail;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1261 @ X8_v39 (Il2CppClass<StandaloneSimulator.ISkillDetail>)+12E]");
		object obj318 = 0;
		if (obj318 == null)
		{
			goto IL_0898;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1261 @ X8_v39 (Il2CppClass<StandaloneSimulator.ISkillDetail>)+B0]");
		object obj319 = 0;
		object obj320 = obj319 + 8;
		while (true)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1304 @ X10_v210-8]");
			object obj321 = 0;
			if (obj321 == typeof(ISkillDetail))
			{
				break;
			}
			obj318--;
			obj320 += 16;
			if ((nint)obj318 != 1)
			{
				continue;
			}
			goto IL_0898;
		}
		object obj322 = obj320;
		object obj323 = obj322 + 14;
		object obj324 = num42 + obj323;
		object obj325 = obj324 + 312;
		goto IL_2631;
		IL_0f3e:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @46C9C04");
		num27 = 14;
		goto IL_2a83;
		IL_2a83:
		object obj326 = obj280;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1992 @ X0_v97+8]");
		object obj327 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: v1994 @ X8_v72 (should have been resolved before IL gen)");
		object obj328 = default;
		bool isDebuff9 = (byte)(obj328 & 1) != 0;
		SkillCategory category7 = default;
		string skillEffectName2 = ResourcePath.GetSkillEffectName(isDebuff9, category7);
		nint num43 = (nint)skillDetail2;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2010 @ X8_v74 (Il2CppClass<StandaloneSimulator.ISkillDetail>)+12E]");
		object obj329 = 0;
		if (obj329 == null)
		{
			goto IL_103f;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2010 @ X8_v74 (Il2CppClass<StandaloneSimulator.ISkillDetail>)+B0]");
		object obj330 = 0;
		object obj331 = obj330 + 8;
		while (true)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2053 @ X10_v164-8]");
			object obj332 = 0;
			if (obj332 == typeof(ISkillDetail))
			{
				break;
			}
			obj329--;
			obj331 += 16;
			if ((nint)obj329 != 1)
			{
				continue;
			}
			goto IL_103f;
		}
		object obj333 = obj331;
		object obj334 = obj333 + 2;
		object obj335 = num43 + obj334;
		object obj336 = obj335 + 312;
		goto IL_2adc;
		IL_1b35:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @46C9C04");
		goto IL_3253;
		IL_1fd5:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @46C9C04");
		int num44 = 12;
		goto IL_3650;
		IL_0898:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @46C9C04");
		num36 = 14;
		goto IL_2631;
		IL_2631:
		object obj337 = obj325;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1334 @ X0_v53+8]");
		object obj338 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: v1336 @ X8_v41 (should have been resolved before IL gen)");
		object obj339 = default;
		bool isDebuff10 = (byte)(obj339 & 1) != 0;
		SkillCategory category8 = default;
		string skillMainAudioId3 = ResourcePath.GetSkillMainAudioId(isDebuff10, category8);
		nint num45 = (nint)skillDetail;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1344 @ X8_v42 (Il2CppClass<StandaloneSimulator.ISkillDetail>)+12E]");
		object obj340 = 0;
		if (obj340 == null)
		{
			goto IL_0945;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1344 @ X8_v42 (Il2CppClass<StandaloneSimulator.ISkillDetail>)+B0]");
		object obj341 = 0;
		object obj342 = obj341 + 8;
		while (true)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1387 @ X10_v205-8]");
			object obj343 = 0;
			if (obj343 == typeof(ISkillDetail))
			{
				break;
			}
			obj340--;
			obj342 += 16;
			if ((nint)obj340 != 1)
			{
				continue;
			}
			goto IL_0945;
		}
		object obj344 = obj342;
		object obj345 = obj344 + 6;
		object obj346 = num45 + obj345;
		object obj347 = obj346 + 312;
		goto IL_26d9;
		IL_12e1:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @46C9C04");
		num8 = 12;
		goto IL_2d1f;
		IL_2d1f:
		object obj348 = obj250;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2403 @ X0_v117+8]");
		object obj349 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: v2405 @ X8_v88 (should have been resolved before IL gen)");
		nint num46 = (nint)skillDetail2;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2409 @ X8_v89 (Il2CppClass<StandaloneSimulator.ISkillDetail>)+12E]");
		object obj350 = 0;
		if (obj350 == null)
		{
			goto IL_138e;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2409 @ X8_v89 (Il2CppClass<StandaloneSimulator.ISkillDetail>)+B0]");
		object obj351 = 0;
		object obj352 = obj351 + 8;
		while (true)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2452 @ X10_v139-8]");
			object obj353 = 0;
			if (obj353 == typeof(ISkillDetail))
			{
				break;
			}
			obj350--;
			obj352 += 16;
			if ((nint)obj350 != 1)
			{
				continue;
			}
			goto IL_138e;
		}
		object obj354 = obj352;
		object obj355 = obj354 + 14;
		object obj356 = num46 + obj355;
		obj52 = obj356 + 312;
		goto IL_2da8;
		IL_2082:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @46C9C04");
		goto IL_36f4;
		IL_1a34:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @46C9C04");
		num39 = 14;
		goto IL_31fa;
		IL_0945:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @46C9C04");
		goto IL_26d9;
		IL_26d9:
		object obj357 = obj347;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1417 @ X0_v58+8]");
		int num47 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: v1419 @ X8_v44 (should have been resolved before IL gen)");
		nint num48 = (nint)skillDetail;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1424 @ X8_v45 (Il2CppClass<StandaloneSimulator.ISkillDetail>)+12E]");
		object obj358 = 0;
		if (obj358 == null)
		{
			goto IL_09e9;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1424 @ X8_v45 (Il2CppClass<StandaloneSimulator.ISkillDetail>)+B0]");
		object obj359 = 0;
		object obj360 = obj359 + 8;
		while (true)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1466 @ X10_v200-8]");
			object obj361 = 0;
			if (obj361 == typeof(ISkillDetail))
			{
				break;
			}
			obj358--;
			obj360 += 16;
			if ((nint)obj358 != 1)
			{
				continue;
			}
			goto IL_09e9;
		}
		object obj362 = obj360;
		object obj363 = obj362 + 12;
		object obj364 = num48 + obj363;
		object obj365 = obj364 + 312;
		goto IL_2762;
		IL_103f:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @46C9C04");
		goto IL_2adc;
		IL_2adc:
		object obj366 = obj336;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2083 @ X0_v103+8]");
		num3 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: v2085 @ X8_v76 (should have been resolved before IL gen)");
		nint num49 = (nint)skillDetail2;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2090 @ X8_v77 (Il2CppClass<StandaloneSimulator.ISkillDetail>)+12E]");
		object obj367 = 0;
		if (obj367 == null)
		{
			goto IL_10e3;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2090 @ X8_v77 (Il2CppClass<StandaloneSimulator.ISkillDetail>)+B0]");
		object obj368 = 0;
		object obj369 = obj368 + 8;
		while (true)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2132 @ X10_v159-8]");
			object obj370 = 0;
			if (obj370 == typeof(ISkillDetail))
			{
				break;
			}
			obj367--;
			obj369 += 16;
			if ((nint)obj367 != 1)
			{
				continue;
			}
			goto IL_10e3;
		}
		object obj371 = obj369;
		object obj372 = obj371 + 12;
		object obj373 = num49 + obj372;
		obj10 = obj373 + 312;
		goto IL_2b65;
		IL_35c7:
		object obj374 = obj95;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v3711 @ X0_v192+8]");
		num44 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: v3713 @ X8_v144 (should have been resolved before IL gen)");
		nint num50 = (nint)skillDetail3;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v3718 @ X8_v145 (Il2CppClass<StandaloneSimulator.ISkillDetail>)+12E]");
		object obj375 = 0;
		if (obj375 == null)
		{
			goto IL_1fd5;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v3718 @ X8_v145 (Il2CppClass<StandaloneSimulator.ISkillDetail>)+B0]");
		object obj376 = 0;
		object obj377 = obj376 + 8;
		while (true)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v3760 @ X10_v58-8]");
			object obj378 = 0;
			if (obj378 == typeof(ISkillDetail))
			{
				break;
			}
			obj375--;
			obj377 += 16;
			if ((nint)obj375 != 1)
			{
				continue;
			}
			goto IL_1fd5;
		}
		object obj379 = obj377;
		object obj380 = obj379 + 12;
		object obj381 = num50 + obj380;
		obj211 = obj381 + 312;
		goto IL_3650;
		IL_31fa:
		object obj382 = obj40;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v3139 @ X0_v164+8]");
		object obj383 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: v3141 @ X8_v122 (should have been resolved before IL gen)");
		object obj384 = default;
		bool isDebuff11 = (byte)(obj384 & 1) != 0;
		SkillCategory category9 = default;
		string skillEffectName3 = ResourcePath.GetSkillEffectName(isDebuff11, category9);
		nint num51 = (nint)skillDetail3;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v3156 @ X8_v124 (Il2CppClass<StandaloneSimulator.ISkillDetail>)+12E]");
		object obj385 = 0;
		if (obj385 == null)
		{
			goto IL_1b35;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v3156 @ X8_v124 (Il2CppClass<StandaloneSimulator.ISkillDetail>)+B0]");
		object obj386 = 0;
		object obj387 = obj386 + 8;
		while (true)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v3199 @ X10_v93-8]");
			object obj388 = 0;
			if (obj388 == typeof(ISkillDetail))
			{
				break;
			}
			obj385--;
			obj387 += 16;
			if ((nint)obj385 != 1)
			{
				continue;
			}
			goto IL_1b35;
		}
		object obj389 = obj387;
		object obj390 = obj389 + 2;
		object obj391 = num51 + obj390;
		obj21 = obj391 + 312;
		goto IL_3253;
		IL_09e9:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @46C9C04");
		num47 = 12;
		goto IL_2762;
		IL_2762:
		object obj392 = obj365;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1496 @ X0_v61+8]");
		object obj393 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: v1498 @ X8_v47 (should have been resolved before IL gen)");
		object obj394 = default;
		bool isDebuff12 = (byte)(obj394 & 1) != 0;
		string skillActivateAudioId3 = ResourcePath.GetSkillActivateAudioId(isDebuff12);
		nint num52 = (nint)skillDetail;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1506 @ X8_v48 (Il2CppClass<StandaloneSimulator.ISkillDetail>)+12E]");
		object obj395 = 0;
		if (obj395 == null)
		{
			goto IL_0a96;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1506 @ X8_v48 (Il2CppClass<StandaloneSimulator.ISkillDetail>)+B0]");
		object obj396 = 0;
		object obj397 = obj396 + 8;
		while (true)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1549 @ X10_v195-8]");
			object obj398 = 0;
			if (obj398 == typeof(ISkillDetail))
			{
				break;
			}
			obj395--;
			obj397 += 16;
			if ((nint)obj395 != 1)
			{
				continue;
			}
			goto IL_0a96;
		}
		object obj399 = obj397;
		object obj400 = obj399 + 8;
		object obj401 = num52 + obj400;
		object obj402 = obj401 + 312;
		goto IL_2806;
		IL_158c:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @46C9C04");
		goto IL_2f7d;
		IL_2f7d:
		object obj403 = obj180;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2715 @ X0_v133+8]");
		object obj404 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: v2717 @ X8_v100 (should have been resolved before IL gen)");
		global::SkillData skillData9 = <SkillMaster>k__BackingField;
		ProcessAbility processAbility2 = <>c.<>9__16_1;
		if (processAbility2 == null)
		{
			object CS$<>8__locals1 = <>c.<>9;
			ProcessAbility processAbility3 = (<>c.<>9__16_1 = (SkillAbilityType skillAbilityType, SkillAbilityValueUsage abilityValueUsage, SkillAbilityValueLevelUsage abilityValueLevelUsage, SkillAbilityAdditionalActivateType additionalActivateType, float num56, SkillTargetType targetType, int targetValue) =>
			{
			});
			int num53 = 0;
			processAbility2 = processAbility3;
		}
		skillData9.ProcessDetail2(processAbility2);
		skillDetail3 = CreateSkillDetail();
		List<ISkillDetail> list3 = <Details>k__BackingField;
		list3.Add(skillDetail3);
		global::SkillData skillData10 = <SkillMaster>k__BackingField;
		SkillAbilityType abilityType8 = (SkillAbilityType)skillData10.AbilityType31;
		int floatAbilityValue2 = skillData10.FloatAbilityValue31;
		float abilityValue2 = Math.MasterInt2Float(floatAbilityValue2);
		bool flag2 = StandaloneSimulator.RaceUtil.IsDebuff(abilityType8, abilityValue2);
		nint num54 = (nint)skillDetail3;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2774 @ X8_v106 (Il2CppClass<StandaloneSimulator.ISkillDetail>)+12E]");
		object obj405 = 0;
		if (obj405 == null)
		{
			goto IL_16fd;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2774 @ X8_v106 (Il2CppClass<StandaloneSimulator.ISkillDetail>)+B0]");
		object obj406 = 0;
		object obj407 = obj406 + 8;
		while (true)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2816 @ X10_v118-8]");
			object obj408 = 0;
			if (obj408 == typeof(ISkillDetail))
			{
				break;
			}
			obj405--;
			obj407 += 16;
			if ((nint)obj405 != 1)
			{
				continue;
			}
			goto IL_16fd;
		}
		object obj409 = obj407;
		object obj410 = obj409 + 13;
		object obj411 = num54 + obj410;
		obj223 = obj411 + 312;
		goto IL_3022;
		IL_1e84:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @46C9C04");
		num10 = 14;
		goto IL_351f;
		IL_1987:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @46C9C04");
		num39 = 12;
		goto IL_3171;
		IL_0a96:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @46C9C04");
		goto IL_2806;
		IL_2806:
		object obj412 = obj402;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1568 @ X0_v66+8]");
		object obj413 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: v1570 @ X8_v50 (should have been resolved before IL gen)");
		global::SkillData skillData11 = <SkillMaster>k__BackingField;
		ProcessAbility processAbility4 = <>c.<>9__16_0;
		if (processAbility4 == null)
		{
			object CS$<>8__locals2 = <>c.<>9;
			ProcessAbility processAbility5 = (<>c.<>9__16_0 = (SkillAbilityType skillAbilityType, SkillAbilityValueUsage abilityValueUsage, SkillAbilityValueLevelUsage abilityValueLevelUsage, SkillAbilityAdditionalActivateType additionalActivateType, float num56, SkillTargetType targetType, int targetValue) =>
			{
			});
			int num53 = 0;
			processAbility4 = processAbility5;
		}
		skillData11.ProcessDetail1(processAbility4);
		skillDetail2 = CreateSkillDetail();
		List<ISkillDetail> list4 = <Details>k__BackingField;
		list4.Add(skillDetail2);
		global::SkillData skillData12 = <SkillMaster>k__BackingField;
		SkillAbilityType abilityType9 = (SkillAbilityType)skillData12.AbilityType21;
		int floatAbilityValue3 = skillData12.FloatAbilityValue21;
		float abilityValue3 = Math.MasterInt2Float(floatAbilityValue3);
		bool flag3 = StandaloneSimulator.RaceUtil.IsDebuff(abilityType9, abilityValue3);
		nint num55 = (nint)skillDetail2;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1627 @ X8_v56 (Il2CppClass<StandaloneSimulator.ISkillDetail>)+12E]");
		object obj414 = 0;
		if (obj414 == null)
		{
			goto IL_0c07;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1627 @ X8_v56 (Il2CppClass<StandaloneSimulator.ISkillDetail>)+B0]");
		object obj415 = 0;
		object obj416 = obj415 + 8;
		while (true)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1669 @ X10_v189-8]");
			object obj417 = 0;
			if (obj417 == typeof(ISkillDetail))
			{
				break;
			}
			obj414--;
			obj416 += 16;
			if ((nint)obj414 != 1)
			{
				continue;
			}
			goto IL_0c07;
		}
		object obj418 = obj416;
		object obj419 = obj418 + 13;
		object obj420 = num55 + obj419;
		obj74 = obj420 + 312;
		goto IL_28ab;
	}
}

using System;
using System.Collections.Generic;
using Cpp2ILInjected;

namespace Gallop;

public abstract class SkillManager
{
	protected readonly IHorseRaceInfo _ownerInfo;

	private List<SkillBase> _skills;

	private SkillBase[] _skillArray;

	private readonly List<int> _usedSkillIdList = new List<int>(10);

	protected ISkillView _skillView;

	public SkillManager(IHorseRaceInfo owner)
	{
		//IL_0025: Expected I, but got Obj
		//IL_003f: Expected Obj, but got I
		//IL_004f: Expected Obj, but got I
		_ownerInfo = owner;
		List<SkillBase> skills = new List<SkillBase>();
		nint num = (nint)this;
		_skills = skills;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v73 @ X8_v3 (Il2CppClass<Gallop.SkillManager>)+178]");
		object obj = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v73 @ X8_v3 (Il2CppClass<Gallop.SkillManager>)+180]");
		object obj2 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: v75 @ X9_v1 (should have been resolved before IL gen)");
		ISkillView skillView = default;
		_skillView = skillView;
		InitSkillSE();
	}

	protected abstract ISkillView CreateSkillView();

	public void AddSkill(ref SkillBuildInfo buildInfo)
	{
		global::SkillData masterSkill = buildInfo.masterSkill;
		int id = masterSkill.Id;
		SkillBase skill = GetSkill(id);
		if (skill == null)
		{
			SkillBase skillBase = new SkillBase();
			global::SkillData masterSkill2 = buildInfo.masterSkill;
			skillBase.<SkillMaster>k__BackingField = masterSkill2;
			int level = buildInfo.Level;
			skillBase.<Level>k__BackingField = level;
			skillBase.SetupDetail();
			List<SkillBase> skills = _skills;
			int version = skills._version;
			SkillBase[] items = skills._items;
			int version2 = version + 1;
			skills._version = version2;
			int size = skills._size;
			int num = items.Length;
			if (size < num)
			{
				int size2 = size + 1;
				skills._size = size2;
				items[size] = skillBase;
			}
			else
			{
				skills.AddWithResize(skillBase);
			}
		}
	}

	public SkillBase GetSkill(int skillID)
	{
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Expected Obj, but got Unknown
		//IL_007a: Expected Obj, but got I
		SkillBase[] skillArray = _skillArray;
		SkillBase skillBase;
		if (skillArray != null)
		{
			int num = skillArray.Length;
			if (num >= 1)
			{
				object obj = skillArray + 32;
				int num2 = 0;
				while (true)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v57 @ X10_v4+v63 @ X9_v4 (System.Int32)*8]");
					skillBase = (SkillBase)0;
					global::SkillData skillData = skillBase.<SkillMaster>k__BackingField;
					int id = skillData.Id;
					if (id == skillID)
					{
						break;
					}
					num2++;
					if (num2 >= num)
					{
						goto IL_00e4;
					}
				}
				goto IL_00ee;
			}
		}
		goto IL_00e4;
		IL_00e4:
		skillBase = null;
		goto IL_00ee;
		IL_00ee:
		return skillBase;
	}

	public SkillBase[] GetSkills()
	{
		return _skillArray;
	}

	public void CreateSkillArray()
	{
		List<SkillBase> skills = _skills;
		SkillBase[] skillArray = skills.ToArray();
		_skillArray = skillArray;
	}

	public void ClearSkills()
	{
		List<SkillBase> skills = _skills;
		int size = skills._size;
		int version = skills._version;
		int version2 = version + 1;
		skills._size = 0;
		skills._version = version2;
		if (size >= 1)
		{
			Array items = skills._items;
			Array.Clear(items, 0, size);
		}
	}

	public void AddUsedSkillId(int skillId)
	{
		List<int> usedSkillIdList = _usedSkillIdList;
		if (!usedSkillIdList.Contains(skillId))
		{
			List<int> usedSkillIdList2 = _usedSkillIdList;
			int version = usedSkillIdList2._version;
			int[] items = usedSkillIdList2._items;
			int version2 = version + 1;
			usedSkillIdList2._version = version2;
			int size = usedSkillIdList2._size;
			int num = items.Length;
			if (size < num)
			{
				int size2 = size + 1;
				usedSkillIdList2._size = size2;
				items[size] = skillId;
			}
			else
			{
				usedSkillIdList2.AddWithResize(skillId);
			}
		}
	}

	public List<int> GetUsedSkillIdList()
	{
		return _usedSkillIdList;
	}

	public abstract void UpdateFirstGroup(float deltaTime);

	public abstract void UpdateSecondGroup(float deltaTime);

	public void InitSkillEffect(ISkillEffectPool effectPool)
	{
		//IL_000d: Expected I, but got Obj
		//IL_001d: Expected Obj, but got I
		//IL_0137: Expected Obj, but got I
		//IL_004a: Expected Obj, but got I
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Expected Obj, but got Unknown
		//IL_00fd: Expected Obj, but got I
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Expected Obj, but got Unknown
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Expected Obj, but got Unknown
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Expected Obj, but got Unknown
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Expected Obj, but got Unknown
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Expected Obj, but got Unknown
		ISkillView skillView = _skillView;
		nint num = (nint)skillView;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v40 @ X8_v3 (Il2CppClass<Gallop.ISkillView>)+12E]");
		object obj = 0;
		if (obj == null)
		{
			goto IL_0099;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v40 @ X8_v3 (Il2CppClass<Gallop.ISkillView>)+B0]");
		object obj2 = 0;
		object obj3 = obj2 + 8;
		while (true)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v96 @ X10_v7-8]");
			object obj4 = 0;
			if (obj4 == typeof(ISkillView))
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
		object obj5 = obj3;
		object obj6 = obj5 + 1;
		object obj7 = num + obj6;
		object obj8 = obj7 + 312;
		goto IL_011f;
		IL_0099:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @46C9C04");
		goto IL_011f;
		IL_011f:
		object obj9 = obj8;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v157 @ X0_v3+8]");
		object obj10 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v109 @ X3_v1 (should have been resolved before IL gen)");
		/*Error: End of method reached without returning.*/;
	}

	private void InitSkillSE()
	{
		//IL_000d: Expected I, but got Obj
		//IL_001d: Expected Obj, but got I
		//IL_0137: Expected Obj, but got I
		//IL_004a: Expected Obj, but got I
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Expected Obj, but got Unknown
		//IL_00fd: Expected Obj, but got I
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Expected Obj, but got Unknown
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Expected Obj, but got Unknown
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Expected Obj, but got Unknown
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Expected Obj, but got Unknown
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Expected Obj, but got Unknown
		ISkillView skillView = _skillView;
		nint num = (nint)skillView;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v37 @ X8_v3 (Il2CppClass<Gallop.ISkillView>)+12E]");
		object obj = 0;
		if (obj == null)
		{
			goto IL_0099;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v37 @ X8_v3 (Il2CppClass<Gallop.ISkillView>)+B0]");
		object obj2 = 0;
		object obj3 = obj2 + 8;
		while (true)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v93 @ X10_v7-8]");
			object obj4 = 0;
			if (obj4 == typeof(ISkillView))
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
		object obj5 = obj3;
		object obj6 = obj5 + 11;
		object obj7 = num + obj6;
		object obj8 = obj7 + 312;
		goto IL_011f;
		IL_0099:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @46C9C04");
		goto IL_011f;
		IL_011f:
		object obj9 = obj8;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v150 @ X0_v3+8]");
		object obj10 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v108 @ X2_v2 (should have been resolved before IL gen)");
		/*Error: End of method reached without returning.*/;
	}

	public void PlaySkillEffect(string activateEffectName, string effectName, int targetFlags)
	{
		//IL_000d: Expected I, but got Obj
		//IL_001d: Expected Obj, but got I
		//IL_0137: Expected Obj, but got I
		//IL_004a: Expected Obj, but got I
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Expected Obj, but got Unknown
		//IL_00fd: Expected Obj, but got I
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Expected Obj, but got Unknown
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Expected Obj, but got Unknown
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Expected Obj, but got Unknown
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Expected Obj, but got Unknown
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Expected Obj, but got Unknown
		ISkillView skillView = _skillView;
		nint num = (nint)skillView;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v46 @ X8_v3 (Il2CppClass<Gallop.ISkillView>)+12E]");
		object obj = 0;
		if (obj == null)
		{
			goto IL_0099;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v46 @ X8_v3 (Il2CppClass<Gallop.ISkillView>)+B0]");
		object obj2 = 0;
		object obj3 = obj2 + 8;
		while (true)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v102 @ X10_v7-8]");
			object obj4 = 0;
			if (obj4 == typeof(ISkillView))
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
		object obj5 = obj3;
		object obj6 = obj5 + 2;
		object obj7 = num + obj6;
		object obj8 = obj7 + 312;
		goto IL_011f;
		IL_0099:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @46C9C04");
		goto IL_011f;
		IL_011f:
		object obj9 = obj8;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v171 @ X0_v3+8]");
		object obj10 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v119 @ X5_v1 (should have been resolved before IL gen)");
		/*Error: End of method reached without returning.*/;
	}

	public void PlaySkillEffect(string effectName, float delayTime, RaceModelController model, float lifeTime)
	{
		//IL_000d: Expected I, but got Obj
		//IL_001d: Expected Obj, but got I
		//IL_0137: Expected Obj, but got I
		//IL_004a: Expected Obj, but got I
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Expected Obj, but got Unknown
		//IL_00fd: Expected Obj, but got I
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Expected Obj, but got Unknown
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Expected Obj, but got Unknown
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Expected Obj, but got Unknown
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Expected Obj, but got Unknown
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Expected Obj, but got Unknown
		ISkillView skillView = _skillView;
		nint num = (nint)skillView;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v49 @ X8_v3 (Il2CppClass<Gallop.ISkillView>)+12E]");
		object obj = 0;
		if (obj == null)
		{
			goto IL_0099;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v49 @ X8_v3 (Il2CppClass<Gallop.ISkillView>)+B0]");
		object obj2 = 0;
		object obj3 = obj2 + 8;
		while (true)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v105 @ X10_v7-8]");
			object obj4 = 0;
			if (obj4 == typeof(ISkillView))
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
		object obj5 = obj3;
		object obj6 = obj5 + 3;
		object obj7 = num + obj6;
		object obj8 = obj7 + 312;
		goto IL_011f;
		IL_0099:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @46C9C04");
		goto IL_011f;
		IL_011f:
		object obj9 = obj8;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v178 @ X0_v3+8]");
		object obj10 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v124 @ X4_v1 (should have been resolved before IL gen)");
		/*Error: End of method reached without returning.*/;
	}

	public void ClearDelayPlayEffect()
	{
		//IL_000d: Expected I, but got Obj
		//IL_001d: Expected Obj, but got I
		//IL_0137: Expected Obj, but got I
		//IL_004a: Expected Obj, but got I
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Expected Obj, but got Unknown
		//IL_00fd: Expected Obj, but got I
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Expected Obj, but got Unknown
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Expected Obj, but got Unknown
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Expected Obj, but got Unknown
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Expected Obj, but got Unknown
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Expected Obj, but got Unknown
		ISkillView skillView = _skillView;
		nint num = (nint)skillView;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v37 @ X8_v3 (Il2CppClass<Gallop.ISkillView>)+12E]");
		object obj = 0;
		if (obj == null)
		{
			goto IL_0099;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v37 @ X8_v3 (Il2CppClass<Gallop.ISkillView>)+B0]");
		object obj2 = 0;
		object obj3 = obj2 + 8;
		while (true)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v93 @ X10_v7-8]");
			object obj4 = 0;
			if (obj4 == typeof(ISkillView))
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
		object obj5 = obj3;
		object obj6 = obj5 + 4;
		object obj7 = num + obj6;
		object obj8 = obj7 + 312;
		goto IL_011f;
		IL_0099:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @46C9C04");
		goto IL_011f;
		IL_011f:
		object obj9 = obj8;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v150 @ X0_v3+8]");
		object obj10 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v108 @ X2_v2 (should have been resolved before IL gen)");
		/*Error: End of method reached without returning.*/;
	}

	public void StopEffect()
	{
		//IL_000d: Expected I, but got Obj
		//IL_001d: Expected Obj, but got I
		//IL_0137: Expected Obj, but got I
		//IL_004a: Expected Obj, but got I
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Expected Obj, but got Unknown
		//IL_00fd: Expected Obj, but got I
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Expected Obj, but got Unknown
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Expected Obj, but got Unknown
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Expected Obj, but got Unknown
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Expected Obj, but got Unknown
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Expected Obj, but got Unknown
		ISkillView skillView = _skillView;
		nint num = (nint)skillView;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v37 @ X8_v3 (Il2CppClass<Gallop.ISkillView>)+12E]");
		object obj = 0;
		if (obj == null)
		{
			goto IL_0099;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v37 @ X8_v3 (Il2CppClass<Gallop.ISkillView>)+B0]");
		object obj2 = 0;
		object obj3 = obj2 + 8;
		while (true)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v93 @ X10_v7-8]");
			object obj4 = 0;
			if (obj4 == typeof(ISkillView))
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
		object obj5 = obj3;
		object obj6 = obj5 + 5;
		object obj7 = num + obj6;
		object obj8 = obj7 + 312;
		goto IL_011f;
		IL_0099:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @46C9C04");
		goto IL_011f;
		IL_011f:
		object obj9 = obj8;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v150 @ X0_v3+8]");
		object obj10 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v108 @ X2_v2 (should have been resolved before IL gen)");
		/*Error: End of method reached without returning.*/;
	}

	public void PauseEffect()
	{
		//IL_000d: Expected I, but got Obj
		//IL_001d: Expected Obj, but got I
		//IL_0137: Expected Obj, but got I
		//IL_004a: Expected Obj, but got I
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Expected Obj, but got Unknown
		//IL_00fd: Expected Obj, but got I
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Expected Obj, but got Unknown
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Expected Obj, but got Unknown
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Expected Obj, but got Unknown
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Expected Obj, but got Unknown
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Expected Obj, but got Unknown
		ISkillView skillView = _skillView;
		nint num = (nint)skillView;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v37 @ X8_v3 (Il2CppClass<Gallop.ISkillView>)+12E]");
		object obj = 0;
		if (obj == null)
		{
			goto IL_0099;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v37 @ X8_v3 (Il2CppClass<Gallop.ISkillView>)+B0]");
		object obj2 = 0;
		object obj3 = obj2 + 8;
		while (true)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v93 @ X10_v7-8]");
			object obj4 = 0;
			if (obj4 == typeof(ISkillView))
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
		object obj5 = obj3;
		object obj6 = obj5 + 6;
		object obj7 = num + obj6;
		object obj8 = obj7 + 312;
		goto IL_011f;
		IL_0099:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @46C9C04");
		goto IL_011f;
		IL_011f:
		object obj9 = obj8;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v150 @ X0_v3+8]");
		object obj10 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v108 @ X2_v2 (should have been resolved before IL gen)");
		/*Error: End of method reached without returning.*/;
	}

	public void ResumeEffect()
	{
		//IL_000d: Expected I, but got Obj
		//IL_001d: Expected Obj, but got I
		//IL_0137: Expected Obj, but got I
		//IL_004a: Expected Obj, but got I
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Expected Obj, but got Unknown
		//IL_00fd: Expected Obj, but got I
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Expected Obj, but got Unknown
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Expected Obj, but got Unknown
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Expected Obj, but got Unknown
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Expected Obj, but got Unknown
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Expected Obj, but got Unknown
		ISkillView skillView = _skillView;
		nint num = (nint)skillView;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v37 @ X8_v3 (Il2CppClass<Gallop.ISkillView>)+12E]");
		object obj = 0;
		if (obj == null)
		{
			goto IL_0099;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v37 @ X8_v3 (Il2CppClass<Gallop.ISkillView>)+B0]");
		object obj2 = 0;
		object obj3 = obj2 + 8;
		while (true)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v93 @ X10_v7-8]");
			object obj4 = 0;
			if (obj4 == typeof(ISkillView))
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
		object obj5 = obj3;
		object obj6 = obj5 + 7;
		object obj7 = num + obj6;
		object obj8 = obj7 + 312;
		goto IL_011f;
		IL_0099:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @46C9C04");
		goto IL_011f;
		IL_011f:
		object obj9 = obj8;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v150 @ X0_v3+8]");
		object obj10 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v108 @ X2_v2 (should have been resolved before IL gen)");
		/*Error: End of method reached without returning.*/;
	}

	public void SetEffectSpeed(float speed)
	{
		//IL_000d: Expected I, but got Obj
		//IL_001d: Expected Obj, but got I
		//IL_0137: Expected Obj, but got I
		//IL_004a: Expected Obj, but got I
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Expected Obj, but got Unknown
		//IL_00fd: Expected Obj, but got I
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Expected Obj, but got Unknown
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Expected Obj, but got Unknown
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Expected Obj, but got Unknown
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Expected Obj, but got Unknown
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Expected Obj, but got Unknown
		ISkillView skillView = _skillView;
		nint num = (nint)skillView;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v40 @ X8_v3 (Il2CppClass<Gallop.ISkillView>)+12E]");
		object obj = 0;
		if (obj == null)
		{
			goto IL_0099;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v40 @ X8_v3 (Il2CppClass<Gallop.ISkillView>)+B0]");
		object obj2 = 0;
		object obj3 = obj2 + 8;
		while (true)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v96 @ X10_v7-8]");
			object obj4 = 0;
			if (obj4 == typeof(ISkillView))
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
		object obj5 = obj3;
		object obj6 = obj5 + 8;
		object obj7 = num + obj6;
		object obj8 = obj7 + 312;
		goto IL_011f;
		IL_0099:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @46C9C04");
		goto IL_011f;
		IL_011f:
		object obj9 = obj8;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v157 @ X0_v3+8]");
		object obj10 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v113 @ X2_v2 (should have been resolved before IL gen)");
		/*Error: End of method reached without returning.*/;
	}

	public void UpdateEffectVisible(bool isVisible)
	{
		//IL_000d: Expected I, but got Obj
		//IL_001d: Expected Obj, but got I
		//IL_0137: Expected Obj, but got I
		//IL_004a: Expected Obj, but got I
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Expected Obj, but got Unknown
		//IL_00fd: Expected Obj, but got I
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Expected Obj, but got Unknown
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Expected Obj, but got Unknown
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Expected Obj, but got Unknown
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Expected Obj, but got Unknown
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Expected Obj, but got Unknown
		ISkillView skillView = _skillView;
		nint num = (nint)skillView;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v40 @ X8_v3 (Il2CppClass<Gallop.ISkillView>)+12E]");
		object obj = 0;
		if (obj == null)
		{
			goto IL_0099;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v40 @ X8_v3 (Il2CppClass<Gallop.ISkillView>)+B0]");
		object obj2 = 0;
		object obj3 = obj2 + 8;
		while (true)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v96 @ X10_v7-8]");
			object obj4 = 0;
			if (obj4 == typeof(ISkillView))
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
		object obj5 = obj3;
		object obj6 = obj5 + 9;
		object obj7 = num + obj6;
		object obj8 = obj7 + 312;
		goto IL_011f;
		IL_0099:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @46C9C04");
		goto IL_011f;
		IL_011f:
		object obj9 = obj8;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v157 @ X0_v3+8]");
		object obj10 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v109 @ X3_v1 (should have been resolved before IL gen)");
		/*Error: End of method reached without returning.*/;
	}

	public void SetEffectInterlockOwnerUpdateInvisible(bool isInterlockOwnerUpdateInvisible)
	{
		//IL_000d: Expected I, but got Obj
		//IL_001d: Expected Obj, but got I
		//IL_0137: Expected Obj, but got I
		//IL_004a: Expected Obj, but got I
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Expected Obj, but got Unknown
		//IL_00fd: Expected Obj, but got I
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Expected Obj, but got Unknown
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Expected Obj, but got Unknown
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Expected Obj, but got Unknown
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Expected Obj, but got Unknown
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Expected Obj, but got Unknown
		ISkillView skillView = _skillView;
		nint num = (nint)skillView;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v40 @ X8_v3 (Il2CppClass<Gallop.ISkillView>)+12E]");
		object obj = 0;
		if (obj == null)
		{
			goto IL_0099;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v40 @ X8_v3 (Il2CppClass<Gallop.ISkillView>)+B0]");
		object obj2 = 0;
		object obj3 = obj2 + 8;
		while (true)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v96 @ X10_v7-8]");
			object obj4 = 0;
			if (obj4 == typeof(ISkillView))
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
		object obj5 = obj3;
		object obj6 = obj5 + 10;
		object obj7 = num + obj6;
		object obj8 = obj7 + 312;
		goto IL_011f;
		IL_0099:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @46C9C04");
		goto IL_011f;
		IL_011f:
		object obj9 = obj8;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v157 @ X0_v3+8]");
		object obj10 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v109 @ X3_v1 (should have been resolved before IL gen)");
		/*Error: End of method reached without returning.*/;
	}

	public void PlaySkillSE(string activateCueName, string mainCueName)
	{
		//IL_000d: Expected I, but got Obj
		//IL_001d: Expected Obj, but got I
		//IL_0137: Expected Obj, but got I
		//IL_004a: Expected Obj, but got I
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Expected Obj, but got Unknown
		//IL_00fd: Expected Obj, but got I
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Expected Obj, but got Unknown
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Expected Obj, but got Unknown
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Expected Obj, but got Unknown
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Expected Obj, but got Unknown
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Expected Obj, but got Unknown
		ISkillView skillView = _skillView;
		nint num = (nint)skillView;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v43 @ X8_v3 (Il2CppClass<Gallop.ISkillView>)+12E]");
		object obj = 0;
		if (obj == null)
		{
			goto IL_0099;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v43 @ X8_v3 (Il2CppClass<Gallop.ISkillView>)+B0]");
		object obj2 = 0;
		object obj3 = obj2 + 8;
		while (true)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v99 @ X10_v7-8]");
			object obj4 = 0;
			if (obj4 == typeof(ISkillView))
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
		object obj5 = obj3;
		object obj6 = obj5 + 12;
		object obj7 = num + obj6;
		object obj8 = obj7 + 312;
		goto IL_011f;
		IL_0099:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @46C9C04");
		goto IL_011f;
		IL_011f:
		object obj9 = obj8;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v164 @ X0_v3+8]");
		object obj10 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v114 @ X4_v1 (should have been resolved before IL gen)");
		/*Error: End of method reached without returning.*/;
	}

	public void StopSE()
	{
		//IL_000d: Expected I, but got Obj
		//IL_001d: Expected Obj, but got I
		//IL_0137: Expected Obj, but got I
		//IL_004a: Expected Obj, but got I
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Expected Obj, but got Unknown
		//IL_00fd: Expected Obj, but got I
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Expected Obj, but got Unknown
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Expected Obj, but got Unknown
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Expected Obj, but got Unknown
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Expected Obj, but got Unknown
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Expected Obj, but got Unknown
		ISkillView skillView = _skillView;
		nint num = (nint)skillView;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v37 @ X8_v3 (Il2CppClass<Gallop.ISkillView>)+12E]");
		object obj = 0;
		if (obj == null)
		{
			goto IL_0099;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v37 @ X8_v3 (Il2CppClass<Gallop.ISkillView>)+B0]");
		object obj2 = 0;
		object obj3 = obj2 + 8;
		while (true)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v93 @ X10_v7-8]");
			object obj4 = 0;
			if (obj4 == typeof(ISkillView))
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
		object obj5 = obj3;
		object obj6 = obj5 + 13;
		object obj7 = num + obj6;
		object obj8 = obj7 + 312;
		goto IL_011f;
		IL_0099:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @46C9C04");
		goto IL_011f;
		IL_011f:
		object obj9 = obj8;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v150 @ X0_v3+8]");
		object obj10 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v108 @ X2_v2 (should have been resolved before IL gen)");
		/*Error: End of method reached without returning.*/;
	}
}

using Cpp2ILInjected;

namespace Gallop;

public class SkillManagerReplay : SkillManager
{
	public SkillManagerReplay(IHorseRaceInfo owner)
		: base(owner)
	{
	}

	protected override ISkillView CreateSkillView()
	{
		if (RaceQualitySettings.get_IsUseSkillView())
		{
			RaceInfo raceInfo = RaceManager.<RaceInfo>k__BackingField;
			RaceType raceType = raceInfo.<RaceType>k__BackingField;
			if (raceType != (RaceType)3 && !RaceUtil.IsSkipToResult() && !RaceUtil.IsNeedGoalCapture() && !RaceUtil.IsCommercial())
			{
				IHorseRaceInfo ownerInfo = _ownerInfo;
				return new SkillView();
			}
		}
		return new SkillViewNull();
	}

	public override void UpdateFirstGroup(float deltaTime)
	{
	}

	public override void UpdateSecondGroup(float deltaTime)
	{
		//IL_000d: Expected I, but got Obj
		//IL_001d: Expected Obj, but got I
		//IL_0137: Expected Obj, but got I
		//IL_004a: Expected Obj, but got I
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Expected Obj, but got Unknown
		//IL_00fd: Expected Obj, but got I
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Expected Obj, but got Unknown
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Expected Obj, but got Unknown
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Expected Obj, but got Unknown
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Expected Obj, but got Unknown
		ISkillView skillView = _skillView;
		nint num = (nint)skillView;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v40 @ X8_v3 (Il2CppClass<Gallop.ISkillView>)+12E]");
		object obj = 0;
		if (obj == null)
		{
			goto IL_0099;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v40 @ X8_v3 (Il2CppClass<Gallop.ISkillView>)+B0]");
		object obj2 = 0;
		object obj3 = obj2 + 8;
		while (true)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v96 @ X10_v7-8]");
			object obj4 = 0;
			if (obj4 == typeof(ISkillView))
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
		object obj5 = obj3;
		object obj6 = obj5 << 4;
		object obj7 = num + obj6;
		object obj8 = obj7 + 312;
		goto IL_011f;
		IL_0099:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @46C9C04");
		goto IL_011f;
		IL_011f:
		object obj9 = obj8;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v160 @ X0_v3+8]");
		object obj10 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect jump: v116 @ X2_v2 (should have been resolved before IL gen)");
		/*Error: End of method reached without returning.*/;
	}
}

using UnityEngine.Rendering;

namespace Gallop;

public interface ISkillEffectPool
{
	void CreatePool(IRaceHorseAccessor horseAccessor);

	void ReleasePool();

	SkillEffect Borrow(string effectName);

	void Return(SkillEffect target);

	void StartWarmUp();

	void EndWarmUp();

	void SetStencilMask(int? stencilId, CompareFunction? stencilComp, StencilOp? stencilOp);

	void ResetStencilMask();
}

namespace Gallop;

public interface ISkillView
{
	void Update(float deltaTime);

	void InitSkillEffect(ISkillEffectPool effectPool);

	void PlaySkillEffect(string activateEffectName, string effectName, int targetFlags);

	void PlaySkillEffect(string effectName, float delayTime, RaceModelController model, float lifeTime);

	void ClearDelayPlayEffect();

	void StopEffect();

	void PauseEffect();

	void ResumeEffect();

	void SetEffectSpeed(float speed);

	void UpdateEffectVisible(bool isVisible);

	void SetEffectInterlockOwnerUpdateInvisible(bool isInterlockOwnerUpdateInvisible);

	void InitSkillSE();

	void PlaySkillSE(string activateCueName, string mainCueName);

	void StopSE();
}

using System;
using UnityEngine;

internal sealed class <>c
{
	public static readonly <>c <>9;

	private Func<, > <>9__35_0;

	private Func<, > <>9__35_1;

	static <>c()
	{
		<>c obj = new <>c();
		<>9 = (<>c)(object)obj;
	}

	internal bool <Initialize>b__35_0(ParticleSystem ps)
	{
		return ps.get_main().get_loop();
	}

	internal MainModule <Initialize>b__35_1(ParticleSystem ps)
	{
		return ps.get_main();
	}
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Cpp2ILInjected;
using UnityEngine;

namespace Gallop;

public class SkillEffect : MonoBehaviour
{
	private RaceModelController _owner;

	private EffectParam _effectParam;

	private EffectTransForm[] _effectTransForm;

	private ParticleSystem[] _particleSystems;

	private MainModule[] _loopParticleModules;

	private List<ParticleSystem> _pauseTargetParticleSystems;

	private TrailRenderer[] _trailRenderers;

	private UnityEngine.Renderer[] _renderer;

	private bool _isRenderer;

	private MaterialPropertyBlock _materialPropertyBlock;

	private float _lifeTime = float.MinValue;

	private bool <IsToEnd>k__BackingField;

	private bool <IsCompleteEnd>k__BackingField;

	private bool _isVisible = true;

	private bool _isVisibleOld;

	private bool _isInterlockOwnerUpdateInvisible;

	private bool _isFirstPlay = true;

	private int _lightProbeColorPropertyId;

	private UnityEngine.Renderer[] _lightProbeRenderers;

	private string <EffectName>k__BackingField;

	[SpecialName]
	public bool get_IsToEnd()
	{
		return <IsToEnd>k__BackingField;
	}

	[SpecialName]
	private void set_IsToEnd(bool value)
	{
		<IsToEnd>k__BackingField = value;
	}

	[SpecialName]
	public bool get_IsCompleteEnd()
	{
		return <IsCompleteEnd>k__BackingField;
	}

	[SpecialName]
	private void set_IsCompleteEnd(bool value)
	{
		<IsCompleteEnd>k__BackingField = value;
	}

	[SpecialName]
	public string get_EffectName()
	{
		return <EffectName>k__BackingField;
	}

	[SpecialName]
	private void set_EffectName(string value)
	{
		<EffectName>k__BackingField = value;
	}

	[SpecialName]
	public GameObject get_EffectObject()
	{
		return get_gameObject();
	}

	[SpecialName]
	public bool get_IsCharaScale()
	{
		object effectParam = _effectParam;
		if (null == effectParam)
		{
			return false;
		}
		EffectParam effectParam2 = _effectParam;
		bool isCharaScale = effectParam2._isCharaScale;
		bool flag = !isCharaScale;
		return !flag;
	}

	[SpecialName]
	public Transform get_AppearTransform()
	{
		EffectTransForm[] effectTransForm = _effectTransForm;
		Component component = effectTransForm[0];
		return component.get_transform();
	}

	public void Initialize(string effectName)
	{
		//IL_0122: Expected I, but got Obj
		//IL_0358: Expected Obj, but got I
		//IL_039e: Expected I, but got Obj
		int propertyId = ShaderManager.GetPropertyId(PropertyId._LightProbeColor);
		_lightProbeColorPropertyId = propertyId;
		MaterialPropertyBlock materialPropertyBlock = new MaterialPropertyBlock();
		_materialPropertyBlock = materialPropertyBlock;
		<EffectName>k__BackingField = effectName;
		if ((_effectParam = (EffectParam)GetComponent<EffectParam>()) == null)
		{
			GameObject gameObject = get_gameObject();
			object effectParam = gameObject.AddComponent<EffectParam>();
			_effectParam = (EffectParam)effectParam;
			TransFormParam[] array = new TransFormParam[1];
			EffectParam effectParam2 = _effectParam;
			TransFormParam[] transFormParam = effectParam2._transFormParam;
			TransFormParam transFormParam2 = new TransFormParam();
			if (transFormParam2 != null)
			{
				nint num = (nint)transFormParam;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v360 @ X8_v61 (Il2CppClass<TransFormParam[]>)+40]");
				bool flag = false;
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @46E5B70");
				object obj = default;
				if (obj == null)
				{
					goto IL_0435;
				}
			}
			transFormParam[0] = transFormParam2;
			EffectParam effectParam3 = _effectParam;
			TransFormParam[] transFormParam3 = effectParam3._transFormParam;
			TransFormParam transFormParam4 = transFormParam3[0];
			GameObject gameObject2 = get_gameObject();
			transFormParam4._obj = gameObject2;
		}
		GameObject gameObject3 = get_gameObject();
		object source = (_particleSystems = (ParticleSystem[])gameObject3.GetComponentsInChildren<ParticleSystem>());
		Func<, > func = <>c.static_8;
		if (func == null)
		{
			object CS$<>8__locals0 = <>c.<>9;
			func = (Func<, >)(object)(<>c.static_8 = (ParticleSystem ps) => ps.get_main().get_loop());
		}
		IEnumerable<ParticleSystem> source2 = Enumerable.Where((IEnumerable<ParticleSystem>)source, func);
		Func<ParticleSystem, MainModule> func2 = <>c.static_10;
		if (func2 == null)
		{
			object CS$<>8__locals1 = <>c.<>9;
			func2 = (<>c.static_10 = (ParticleSystem ps) => ps.get_main());
		}
		IEnumerable<ParticleSystem> source3 = Enumerable.Select(source2, func2);
		object loopParticleModules = Enumerable.ToArray((IEnumerable<MainModule>)source3);
		ParticleSystem[] particleSystems = _particleSystems;
		_loopParticleModules = (MainModule[])loopParticleModules;
		int capacity = default;
		List<ParticleSystem> pauseTargetParticleSystems = new List<ParticleSystem>(capacity);
		capacity = particleSystems.Length;
		_pauseTargetParticleSystems = pauseTargetParticleSystems;
		GameObject gameObject4 = get_gameObject();
		object componentsInChildren = gameObject4.GetComponentsInChildren<TrailRenderer>();
		_trailRenderers = (TrailRenderer[])componentsInChildren;
		GameObject gameObject5 = get_gameObject();
		object componentsInChildren2 = gameObject5.GetComponentsInChildren<UnityEngine.Renderer>(includeInactive: true);
		EffectParam effectParam4 = _effectParam;
		bool flag2 = componentsInChildren2 == null;
		bool isRenderer = !flag2;
		_renderer = (UnityEngine.Renderer[])componentsInChildren2;
		_isRenderer = isRenderer;
		UnityEngine.Renderer[] lightProbeTargetRenderer = effectParam4._lightProbeTargetRenderer;
		_lightProbeRenderers = lightProbeTargetRenderer;
		TransFormParam[] transFormParam5 = effectParam4._transFormParam;
		int num2 = transFormParam5.Length;
		EffectTransForm[] effectTransForm = new EffectTransForm[num2];
		_effectTransForm = effectTransForm;
		if (num2 < 1)
		{
			goto IL_0429;
		}
		int num3 = 0;
		while (true)
		{
			EffectParam effectParam5 = _effectParam;
			TransFormParam[] transFormParam6 = effectParam5._transFormParam;
			TransFormParam transFormParam7 = transFormParam6[num3];
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v266 @ X8_v28 (TransFormParam)+10]");
			GameObject gameObject6 = (GameObject)0;
			object obj2 = gameObject6.AddComponent<EffectTransForm>();
			EffectTransForm[] effectTransForm2 = _effectTransForm;
			if (obj2 != null)
			{
				nint num4 = (nint)effectTransForm2;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v361 @ X8_v32 (Il2CppClass<Gallop.EffectTransForm[]>)+40]");
				bool includeInactive = false;
				object componentsInChildren3 = ((GameObject)obj2).GetComponentsInChildren<UnityEngine.Renderer>(includeInactive);
				if (componentsInChildren3 == null)
				{
					break;
				}
			}
			int num5 = num3 + 1;
			effectTransForm2[num3] = (EffectTransForm)obj2;
			bool flag3 = num2 != num5;
			num3 = num5;
			if (flag3)
			{
				continue;
			}
			goto IL_0429;
		}
		goto IL_0435;
		IL_0429:
		_isFirstPlay = true;
		return;
		IL_0435:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @46E5CA8");
		throw new OutOfMemoryException();
	}

	public unsafe void Play(RaceModelController owner, float lifeTime)
	{
		//IL_008d: Expected VT, but got F4
		//IL_020e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0213: Expected VT, but got Unknown
		//IL_0230: Expected Ref, but got VT
		//IL_028b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0290: Expected I4, but got Unknown
		//IL_02a0: Expected Obj, but got I
		_owner = owner;
		_lifeTime = lifeTime;
		if (get_IsCharaScale())
		{
			GameObject gameObject = get_gameObject();
			Transform transform = gameObject.get_transform();
			Transform transform2 = ((Component)(object)owner).get_transform();
			Vector3 localScale = transform2.get_localScale();
			transform.set_localScale((Vector3)lifeTime);
		}
		EffectTransForm[] effectTransForm = _effectTransForm;
		if (effectTransForm != null)
		{
			int num = effectTransForm.Length;
			if (num >= 1)
			{
				int num2 = 0;
				do
				{
					EffectParam effectParam = _effectParam;
					TransFormParam[] transFormParam = effectParam._transFormParam;
					EffectTransForm[] effectTransForm2 = _effectTransForm;
					EffectTransForm effectTransForm3 = effectTransForm2[num2];
					TransFormParam param = transFormParam[num2];
					ModelController owner2 = (ModelController)(object)_owner;
					effectTransForm3.Init(owner2, param);
					num2++;
				}
				while (num != num2);
			}
		}
		if (!_isFirstPlay)
		{
			MainModule[] loopParticleModules = _loopParticleModules;
			int num3 = 0;
			while (true)
			{
				int num4 = loopParticleModules.Length;
				if (num3 >= num4)
				{
					break;
				}
				MainModule mainModule = (MainModule)(loopParticleModules + 32);
				num3++;
				((MainModule*)mainModule)->set_loop(value: true);
				loopParticleModules = _loopParticleModules;
			}
			ParticleSystem[] particleSystems = _particleSystems;
			int num5 = particleSystems.Length;
			if (num5 >= 1)
			{
				int num6 = 0;
				while (true)
				{
					int num7 = particleSystems + num6;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v206 @ X8_v10 (System.Int32)+20]");
					ParticleSystem particleSystem = (ParticleSystem)0;
					particleSystem.Play();
					num6++;
					if (num5 == num6)
					{
						break;
					}
					particleSystems = _particleSystems;
				}
			}
		}
		GameObject gameObject2 = get_gameObject();
		gameObject2.SetActive(value: true);
		_isFirstPlay = false;
		<IsToEnd>k__BackingField = false;
	}

	public void Update()
	{
		VisibleCheck();
		CheckEnd();
		if (CheckCompleteEnd())
		{
			StopSelf();
		}
		UpdateProbeColor();
	}

	private void CheckEnd()
	{
		//IL_0155: Invalid comparison between F4 and I4
		//IL_0043: Invalid comparison between F4 and I4
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Expected I4, but got Unknown
		//IL_00cc: Expected Obj, but got I
		float lifeTime = _lifeTime;
		if (lifeTime > 0f)
		{
			RaceManager instance = MonoSingleton<RaceManager>.get_Instance();
			float elapsedTime = instance.get_ElapsedTime();
			if ((_lifeTime = lifeTime - elapsedTime) < 0f)
			{
				ToEnd();
				StopSelf();
			}
		}
		ParticleSystem[] particleSystems = _particleSystems;
		int num = particleSystems.Length;
		if (num < 1)
		{
			return;
		}
		int num2 = 0;
		while (true)
		{
			int num3 = particleSystems + num2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v124 @ X8_v9 (System.Int32)+20]");
			ParticleSystem particleSystem = (ParticleSystem)0;
			if (particleSystem.IsAlive())
			{
				break;
			}
			int num4 = particleSystems.Length;
			num2++;
			if (num2 >= num4)
			{
				return;
			}
		}
		ToEnd();
	}

	private void UpdateProbeColor()
	{
		//IL_00be: Expected VT, but got I
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Expected I4, but got Unknown
		//IL_0135: Expected Obj, but got I
		object owner = _owner;
		if (owner == null || <IsToEnd>k__BackingField)
		{
			return;
		}
		UnityEngine.Renderer[] lightProbeRenderers = _lightProbeRenderers;
		if (lightProbeRenderers == null)
		{
			return;
		}
		RaceModelController owner2 = _owner;
		MaterialPropertyBlock materialPropertyBlock = _materialPropertyBlock;
		int lightProbeColorPropertyId = _lightProbeColorPropertyId;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v116 @ X8_v6 (Gallop.RaceModelController)+48C]");
		Color value = (Color)0;
		int num = lightProbeRenderers.Length;
		materialPropertyBlock.SetColor(lightProbeColorPropertyId, value);
		if (num >= 1)
		{
			int num2 = 0;
			do
			{
				UnityEngine.Renderer[] lightProbeRenderers2 = _lightProbeRenderers;
				MaterialPropertyBlock materialPropertyBlock2 = _materialPropertyBlock;
				int num3 = lightProbeRenderers2 + num2;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v117 @ X8_v11 (System.Int32)+20]");
				UnityEngine.Renderer renderer = (UnityEngine.Renderer)0;
				MaterialPropertyBlock propertyBlock = (MaterialPropertyBlock)(object)materialPropertyBlock2._propertyBlock;
				renderer.SetPropertyBlock(propertyBlock);
				num2++;
			}
			while (num != num2);
		}
	}

	public void StopImmediately()
	{
		ToEnd();
		StopSelf();
	}

	private void StopSelf()
	{
		List<ParticleSystem> pauseTargetParticleSystems = _pauseTargetParticleSystems;
		<IsCompleteEnd>k__BackingField = true;
		int size = pauseTargetParticleSystems._size;
		int version = pauseTargetParticleSystems._version;
		int version2 = version + 1;
		pauseTargetParticleSystems._size = 0;
		pauseTargetParticleSystems._version = version2;
		if (size >= 1)
		{
			Array items = pauseTargetParticleSystems._items;
			Array.Clear(items, 0, size);
		}
		GameObject gameObject = get_gameObject();
		gameObject.SetActive(value: false);
	}

	private void VisibleCheck()
	{
		//IL_0075: Expected I, but got Obj
		//IL_0085: Expected Obj, but got I
		//IL_0095: Expected Obj, but got I
		object owner = _owner;
		if (!(owner == null))
		{
			int num2 = default;
			if (_isVisible)
			{
				RaceModelController owner2 = _owner;
				nint num = (nint)owner2;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v123 @ X8_v8 (Il2CppClass<Gallop.RaceModelController>)+188]");
				object obj = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v123 @ X8_v8 (Il2CppClass<Gallop.RaceModelController>)+190]");
				object obj2 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: v124 @ X9_v3 (should have been resolved before IL gen)");
			}
			else
			{
				num2 = 0;
			}
			bool isVisibleOld = _isVisibleOld;
			bool flag = (byte)(num2 & 1) != 0;
			if (isVisibleOld != flag)
			{
				UpdateVisibleInternal(flag);
			}
		}
	}

	public unsafe void ToEnd()
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Expected VT, but got Unknown
		//IL_0058: Expected Ref, but got VT
		MainModule[] loopParticleModules = _loopParticleModules;
		<IsToEnd>k__BackingField = true;
		int num = 0;
		while (true)
		{
			int num2 = loopParticleModules.Length;
			if (num < num2)
			{
				MainModule mainModule = (MainModule)(loopParticleModules + 32);
				num++;
				((MainModule*)mainModule)->set_loop(value: false);
				loopParticleModules = _loopParticleModules;
				continue;
			}
			break;
		}
	}

	private bool CheckCompleteEnd()
	{
		//IL_0042: Expected Obj, but got I
		//IL_0052: Expected Obj, but got I
		//IL_0075: Expected Obj, but got I
		//IL_00eb: Expected Obj, but got I
		//IL_0105: Invalid comparison between F4 and Obj
		if (<IsToEnd>k__BackingField)
		{
			TrailRenderer[] trailRenderers = _trailRenderers;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [21D3A7C]");
			object obj = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [21D322C]");
			object obj2 = 0;
			int num = 4;
			int num9 = default;
			int num11 = default;
			while (true)
			{
				int num2 = trailRenderers.Length;
				int num3 = num - 4;
				if (num3 < num2)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v175 @ X8_v7 (UnityEngine.TrailRenderer[])+v70 @ X21_v7 (System.Int32)*8]");
					TrailRenderer trailRenderer = (TrailRenderer)0;
					float time = trailRenderer.get_time();
					float num4 = 0f - time;
					float num5 = num4 * (float)obj;
					float time2 = time + num5;
					trailRenderer.set_time(time2);
					TrailRenderer[] trailRenderers2 = _trailRenderers;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v85 @ X8_v13 (UnityEngine.TrailRenderer[])+v70 @ X21_v7 (System.Int32)*8]");
					TrailRenderer trailRenderer2 = (TrailRenderer)0;
					float time3 = trailRenderer2.get_time();
					if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref (object)time3) > System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj2))
					{
						break;
					}
					trailRenderers = _trailRenderers;
					num++;
					continue;
				}
				ParticleSystem[] particleSystems = _particleSystems;
				int num6 = 0;
				int num8;
				int num10;
				while (true)
				{
					int num7 = particleSystems.Length;
					bool flag = num6 >= num7;
					num8 = num9;
					num10 = num11;
					if (flag)
					{
						break;
					}
					ParticleSystem particleSystem = particleSystems[num6];
					bool flag2 = particleSystem.IsAlive();
					bool flag3 = !flag2;
					bool flag4 = !flag3;
					num8 = num6;
					num10 = num7;
					if (flag4)
					{
						break;
					}
					particleSystems = _particleSystems;
					num6++;
				}
				int num12 = num8 - num10;
				bool flag5 = num12 < 0;
				int num13 = num8 ^ num10;
				int num14 = num8 ^ num12;
				int num15 = num13 & num14;
				bool flag6 = num15 < 0;
				return flag5 == flag6;
			}
		}
		return false;
	}

	public unsafe void SetSpeed(float speed)
	{
		//IL_0250: Expected Obj, but got I
		//IL_02a8: Invalid comparison between F8 and I4
		//IL_02b7: Invalid comparison between F8 and I4
		//IL_02ca: Expected Obj, but got F8
		//IL_02d7: Expected Obj, but got F8
		//IL_0319: Expected Obj, but got I4
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0120: Expected I4, but got Unknown
		//IL_0130: Expected Obj, but got I
		//IL_017e: Expected I4, but got VT
		//IL_01aa: Expected Obj, but got I4
		int num = default;
		((MainModule*)(&num))->m_ParticleSystem = null;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [21D36C0]");
		object obj = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"Instruction FABS not yet implemented.\"");
		Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"Instruction FMAXNM not yet implemented.\"");
		object obj2 = default;
		double num2 = (double)obj2 * (double)obj;
		float epsilon = Mathf.Epsilon;
		double num3 = (double)epsilon * 8.0;
		double num4 = num2 - num3;
		bool flag = num4 < 0.0;
		bool flag2 = num4 == 0.0;
		object obj3 = num2 ^ num3;
		object obj4 = num2 ^ num4;
		object obj5 = obj3 & obj4;
		bool flag3 = (nint)obj5 < 0;
		bool flag4 = flag == flag3;
		bool flag5 = !flag2;
		object obj6 = flag4 & flag5;
		object obj7 = ~obj6;
		if (obj7 != null)
		{
			num2 = num3;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"Instruction FABD not yet implemented.\"");
		if (num3 < num2)
		{
			Pause();
			return;
		}
		ParticleSystem[] particleSystems = _particleSystems;
		if (particleSystems == null)
		{
			return;
		}
		List<ParticleSystem> pauseTargetParticleSystems = _pauseTargetParticleSystems;
		bool flag6 = pauseTargetParticleSystems == null;
		ParticleSystem[] array = particleSystems;
		if (!flag6)
		{
			int size = pauseTargetParticleSystems._size;
			bool flag7 = size < 1;
			array = particleSystems;
			if (!flag7)
			{
				Resume();
				ParticleSystem[] particleSystems2 = _particleSystems;
				array = particleSystems2;
			}
		}
		int num5 = array.Length;
		if (num5 < 1)
		{
			return;
		}
		((MainModule*)(&num))->m_ParticleSystem = ((MainModule*)(&num))->m_ParticleSystem;
		int num6 = 0;
		while (true)
		{
			int num7 = array + num6;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v159 @ X8_v14 (System.Int32)+20]");
			ParticleSystem particleSystem = (ParticleSystem)0;
			bool isPlaying = particleSystem.get_isPlaying();
			bool flag8 = !isPlaying;
			((MainModule*)(&num))->m_ParticleSystem = ((MainModule*)(&num))->m_ParticleSystem;
			if (!flag8)
			{
				int value = (int)particleSystem.get_main();
				num.m_value = value;
				((MainModule*)(&num))->set_simulationSpeed(speed);
				((MainModule*)(&num))->m_ParticleSystem = (ParticleSystem)num.m_value;
			}
			num6++;
			if (num5 != num6)
			{
				ParticleSystem[] particleSystems3 = _particleSystems;
				((MainModule*)(&num))->m_ParticleSystem = ((MainModule*)(&num))->m_ParticleSystem;
				array = particleSystems3;
				continue;
			}
			break;
		}
	}

	public void Pause()
	{
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Expected I4, but got Unknown
		//IL_007f: Expected Obj, but got I
		ParticleSystem[] particleSystems = _particleSystems;
		if (particleSystems == null)
		{
			return;
		}
		List<ParticleSystem> pauseTargetParticleSystems = _pauseTargetParticleSystems;
		if (pauseTargetParticleSystems == null)
		{
			return;
		}
		int num = particleSystems.Length;
		if (num < 1)
		{
			return;
		}
		int num2 = 0;
		while (true)
		{
			int num3 = particleSystems + num2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v193 @ X8_v6 (System.Int32)+20]");
			ParticleSystem particleSystem = (ParticleSystem)0;
			if (particleSystem.get_isPlaying())
			{
				particleSystem.Pause(withChildren: true);
				List<ParticleSystem> pauseTargetParticleSystems2 = _pauseTargetParticleSystems;
				pauseTargetParticleSystems2.Add(particleSystem);
			}
			num2++;
			if (num != num2)
			{
				particleSystems = _particleSystems;
				continue;
			}
			break;
		}
	}

	public void Resume()
	{
		List<ParticleSystem> pauseTargetParticleSystems = _pauseTargetParticleSystems;
		if (pauseTargetParticleSystems != null)
		{
			int size = pauseTargetParticleSystems._size;
			int num = ~size;
			int num2 = size & num;
			for (int i = 0; num2 != i; i++)
			{
				ParticleSystem particleSystem = pauseTargetParticleSystems.get_Item(i);
				particleSystem.Play(withChildren: true);
				pauseTargetParticleSystems = _pauseTargetParticleSystems;
			}
			List<ParticleSystem> list = default;
			int size2 = list._size;
			int version = list._version;
			int version2 = version + 1;
			list._size = 0;
			list._version = version2;
			if (size2 >= 1)
			{
				Array items = list._items;
				Array.Clear(items, 0, size2);
			}
		}
	}

	public void SetVisible(bool isVisible)
	{
		_isVisible = isVisible;
	}

	public void SetInterlockOwnerUpdateInvisible(bool isInterlockOwnerUpdateInvisible)
	{
		_isInterlockOwnerUpdateInvisible = isInterlockOwnerUpdateInvisible;
	}

	private void UpdateVisibleInternal(bool isVisible)
	{
		UpdateVisible(isVisible);
		if (_isInterlockOwnerUpdateInvisible)
		{
			RaceModelController owner = _owner;
			if (owner._isUpdateInvisible)
			{
				goto IL_009c;
			}
		}
		if (!isVisible)
		{
			Pause();
			return;
		}
		goto IL_009c;
		IL_009c:
		Resume();
	}

	public void UpdateVisible(bool isVisible)
	{
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Expected I4, but got Unknown
		//IL_0084: Expected Obj, but got I
		if (!_isRenderer)
		{
			return;
		}
		UnityEngine.Renderer[] renderer = _renderer;
		int num = renderer.Length;
		if (num >= 1)
		{
			int num2 = 0;
			while (true)
			{
				int num3 = renderer + num2;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v135 @ X8_v8 (System.Int32)+20]");
				UnityEngine.Renderer renderer2 = (UnityEngine.Renderer)0;
				renderer2.set_enabled(isVisible);
				num2++;
				if (num == num2)
				{
					break;
				}
				renderer = _renderer;
			}
		}
		_isVisibleOld = isVisible;
	}
}

using Gallop;

internal struct DelayPlayInfo
{
	public float DelayTime;

	public readonly string SkillEffectName;

	public readonly Gallop.RaceModelController Owner;

	public readonly float LifeTime;

	public bool IsEnable;

	public DelayPlayInfo(float delayTime, string skillEffectName, RaceModelController model, float lifeTime)
	{
		DelayPlayInfo delayPlayInfo = default;
		delayPlayInfo.DelayTime = delayTime;
		delayPlayInfo.SkillEffectName = skillEffectName;
		delayPlayInfo.Owner = (Gallop.RaceModelController)(object)model;
		delayPlayInfo.IsEnable = true;
		delayPlayInfo.LifeTime = lifeTime;
	}

	public void Dispose()
	{
		DelayPlayInfo delayPlayInfo = default;
		delayPlayInfo.IsEnable = false;
	}
}

using System;
using System.Collections.Generic;
using Cpp2ILInjected;
using StandaloneSimulator;
using UnityEngine;

namespace Gallop;

public class SkillEffectPlayer
{
	private const int DELAY_BUFF_SIZE = 16;

	public const float DELAY_ACTIVATE_SEC = 0.5f;

	public const float EFFECT_PLAY_INTERVAL_SEC = 1f;

	public const float LIFE_TIME_NULL = -1f;

	private readonly ISkillEffectPool _effectPool;

	private List<DelayPlayInfo> _delayPlayList = new List<DelayPlayInfo>(16);

	private SkillEffect _playingEffect;

	private float _nextPlayInterval;

	private bool _isInterlockOwnerUpdateInvisible;

	public SkillEffectPlayer(ISkillEffectPool effectPool)
	{
		_effectPool = effectPool;
	}

	public unsafe void PlaySkillEffect(string skillEffectName, RaceModelController owner, float delayTime, float lifeTime)
	{
		//IL_0134: Invalid comparison between F4 and I4
		//IL_0125: Expected VT, but got Ref
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Expected I4, but got Unknown
		//IL_00d5: Expected VT, but got F4
		if (delayTime > 0f)
		{
			List<DelayPlayInfo> delayPlayList = _delayPlayList;
			int version = delayPlayList._version;
			DelayPlayInfo[] items = delayPlayList._items;
			int version2 = version + 1;
			delayPlayList._version = version2;
			int size = delayPlayList._size;
			int num = items.Length;
			if (size < num)
			{
				int size2 = size + 1;
				int num2 = size << 5;
				int num3 = items + num2;
				delayPlayList._size = size2;
				items[size] = (DelayPlayInfo)delayTime;
				_ = 0;
				_ = 1;
				_ = 0;
				_ = 0;
			}
			else
			{
				object obj = default;
				delayPlayList.AddWithResize((DelayPlayInfo)(&obj));
			}
		}
		else
		{
			PlayInternal(skillEffectName, owner, lifeTime);
		}
	}

	private void PlayInternal(string skillEffectName, RaceModelController owner, float lifeTime)
	{
		//IL_01c2: Invalid comparison between F4 and I4
		//IL_01dc: Invalid comparison between F4 and I4
		//IL_01fa: Expected Obj, but got I4
		//IL_0022: Expected I, but got Obj
		//IL_0032: Expected Obj, but got I
		//IL_0252: Expected Obj, but got I
		//IL_005f: Expected Obj, but got I
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Expected Obj, but got Unknown
		//IL_0218: Expected Obj, but got I
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Expected Obj, but got Unknown
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Expected Obj, but got Unknown
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Expected Obj, but got Unknown
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Expected Obj, but got Unknown
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Expected Obj, but got Unknown
		float nextPlayInterval = _nextPlayInterval;
		bool flag = nextPlayInterval < 0f;
		bool flag2 = !flag;
		bool flag3 = nextPlayInterval == 0f;
		bool flag4 = !flag3;
		object obj = flag2 & flag4;
		if (obj != null)
		{
			return;
		}
		Stop();
		ISkillEffectPool effectPool = _effectPool;
		nint num = (nint)effectPool;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v159 @ X8_v5 (Il2CppClass<Gallop.ISkillEffectPool>)+12E]");
		object obj2 = 0;
		if (obj2 == null)
		{
			goto IL_00ae;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v159 @ X8_v5 (Il2CppClass<Gallop.ISkillEffectPool>)+B0]");
		object obj3 = 0;
		object obj4 = obj3 + 8;
		while (true)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v209 @ X10_v9-8]");
			object obj5 = 0;
			if (obj5 == typeof(ISkillEffectPool))
			{
				break;
			}
			obj2--;
			obj4 += 16;
			if ((nint)obj2 != 1)
			{
				continue;
			}
			goto IL_00ae;
		}
		object obj6 = obj4;
		object obj7 = obj6 + 2;
		object obj8 = num + obj7;
		object obj9 = obj8 + 312;
		goto IL_023a;
		IL_023a:
		object obj10 = obj9;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v226 @ X0_v6+8]");
		object obj11 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: v228 @ X8_v7 (should have been resolved before IL gen)");
		object obj12 = default;
		if (!(obj12 == null))
		{
			_playingEffect = (SkillEffect)obj12;
			if (obj12 != null)
			{
				SkillEffect playingEffect = _playingEffect;
				bool isInterlockOwnerUpdateInvisible = _isInterlockOwnerUpdateInvisible;
				playingEffect._isInterlockOwnerUpdateInvisible = isInterlockOwnerUpdateInvisible;
				playingEffect.Play(owner, lifeTime);
			}
			_nextPlayInterval = 1f;
		}
		return;
		IL_00ae:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @46C9C04");
		goto IL_023a;
	}

	private bool CheckPlayable()
	{
		//IL_0013: Invalid comparison between F4 and I4
		//IL_002d: Invalid comparison between F4 and I4
		float nextPlayInterval = _nextPlayInterval;
		bool flag = nextPlayInterval < 0f;
		bool flag2 = !flag;
		bool flag3 = nextPlayInterval == 0f;
		bool flag4 = !flag2;
		return flag4 | flag3;
	}

	public Transform GetAppearTrnsform()
	{
		object playingEffect = _playingEffect;
		if (playingEffect == null)
		{
			return null;
		}
		SkillEffect playingEffect2 = _playingEffect;
		return playingEffect2.get_AppearTransform();
	}

	public void ClearDelayPlay()
	{
		List<DelayPlayInfo> delayPlayList = _delayPlayList;
		int size = delayPlayList._size;
		int version = delayPlayList._version;
		int version2 = version + 1;
		delayPlayList._size = 0;
		delayPlayList._version = version2;
		if (size >= 1)
		{
			Array items = delayPlayList._items;
			Array.Clear(items, 0, size);
		}
	}

	public void Stop()
	{
		//IL_0078: Expected I, but got Obj
		//IL_0092: Expected Obj, but got I
		//IL_01ad: Expected Obj, but got I
		//IL_00bf: Expected Obj, but got I
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Expected Obj, but got Unknown
		//IL_0173: Expected Obj, but got I
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Expected Obj, but got Unknown
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0140: Expected Obj, but got Unknown
		//IL_0149: Unknown result type (might be due to invalid IL or missing references)
		//IL_014e: Expected Obj, but got Unknown
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Expected Obj, but got Unknown
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Expected Obj, but got Unknown
		object playingEffect = _playingEffect;
		if (playingEffect == null)
		{
			return;
		}
		SkillEffect playingEffect2 = _playingEffect;
		playingEffect2.ToEnd();
		playingEffect2.StopSelf();
		ISkillEffectPool effectPool = _effectPool;
		nint num = (nint)effectPool;
		SkillEffect playingEffect3 = _playingEffect;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v140 @ X8_v5 (Il2CppClass<Gallop.ISkillEffectPool>)+12E]");
		object obj = 0;
		if (obj == null)
		{
			goto IL_010e;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v140 @ X8_v5 (Il2CppClass<Gallop.ISkillEffectPool>)+B0]");
		object obj2 = 0;
		object obj3 = obj2 + 8;
		while (true)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v184 @ X10_v8-8]");
			object obj4 = 0;
			if (obj4 == typeof(ISkillEffectPool))
			{
				break;
			}
			obj--;
			obj3 += 16;
			if ((nint)obj != 1)
			{
				continue;
			}
			goto IL_010e;
		}
		object obj5 = obj3;
		object obj6 = obj5 + 3;
		object obj7 = num + obj6;
		object obj8 = obj7 + 312;
		goto IL_0195;
		IL_0195:
		object obj9 = obj8;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v200 @ X0_v11+8]");
		object obj10 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: v102 @ X8_v7 (should have been resolved before IL gen)");
		_playingEffect = null;
		_nextPlayInterval = 0f;
		return;
		IL_010e:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @46C9C04");
		goto IL_0195;
	}

	public void Pause()
	{
		object playingEffect = _playingEffect;
		if (playingEffect != null)
		{
			SkillEffect playingEffect2 = _playingEffect;
			playingEffect2.Pause();
		}
	}

	public void Resume()
	{
		object playingEffect = _playingEffect;
		if (playingEffect != null)
		{
			SkillEffect playingEffect2 = _playingEffect;
			playingEffect2.Resume();
		}
	}

	public void SetSpeed(float speed)
	{
		object playingEffect = _playingEffect;
		if (playingEffect != null)
		{
			SkillEffect playingEffect2 = _playingEffect;
			playingEffect2.SetSpeed(speed);
		}
	}

	public void UpdateVisible(bool isVisible)
	{
		object playingEffect = _playingEffect;
		if (playingEffect != null)
		{
			SkillEffect playingEffect2 = _playingEffect;
			playingEffect2.UpdateVisible(isVisible);
		}
	}

	public void SetInterlockOwnerUpdateInvisible(bool isInterlockOwnerUpdateInvisible)
	{
		_isInterlockOwnerUpdateInvisible = isInterlockOwnerUpdateInvisible;
		object playingEffect = _playingEffect;
		if (playingEffect != null)
		{
			SkillEffect playingEffect2 = _playingEffect;
			playingEffect2._isInterlockOwnerUpdateInvisible = isInterlockOwnerUpdateInvisible;
		}
	}

	public void Update(float deltaTime)
	{
		UpdateDelayPlay(deltaTime);
		UpdatePlaying();
		UpdateElapsedTime(deltaTime);
	}

	private unsafe void UpdateDelayPlay(float deltaTime)
	{
		//IL_0093: Expected I4, but got VT
		//IL_011c: Expected VT, but got Ref
		//IL_0136: Expected F4, but got I4
		//IL_0184: Expected F4, but got I4
		int timeRemain = default;
		((float*)(&timeRemain))->m_value = 0f;
		List<int> list = new List<int>();
		List<DelayPlayInfo> delayPlayList = _delayPlayList;
		int size = delayPlayList._size;
		int num = ~size;
		int num2 = size & num;
		DelayPlayInfo delayPlayInfo = default;
		RaceModelController owner = delayPlayInfo.Owner;
		int value = default;
		((float*)(&value))->m_value = ((float*)(&value))->m_value;
		((float*)(&timeRemain))->m_value = ((float*)(&timeRemain))->m_value;
		List<DelayPlayInfo> list2 = delayPlayList;
		int num3 = 0;
		string skillEffectName = default;
		float lifeTime = default;
		while (num2 != num3)
		{
			delayPlayInfo = list2.get_Item(num3);
			timeRemain.m_value = (int)delayPlayInfo;
			if (StandaloneSimulator.RaceUtil.UpdateTimer(ref *(float*)(&timeRemain), deltaTime))
			{
				PlayInternal(skillEffectName, owner, lifeTime);
				list.Add(num3);
			}
			else
			{
				List<DelayPlayInfo> delayPlayList2 = _delayPlayList;
				value = timeRemain.m_value;
				delayPlayList2.set_Item(num3, (DelayPlayInfo)(&delayPlayInfo));
				delayPlayInfo.Owner = owner;
				((float*)(&value))->m_value = value;
			}
			List<DelayPlayInfo> delayPlayList3 = _delayPlayList;
			num3++;
			owner = delayPlayInfo.Owner;
			((float*)(&value))->m_value = ((float*)(&value))->m_value;
			((float*)(&timeRemain))->m_value = timeRemain.m_value;
			list2 = delayPlayList3;
		}
		int size2 = list2._size;
		int num4 = size2 - 1;
		if (size2 < 1)
		{
			return;
		}
		do
		{
			if (list.Contains(num4))
			{
				List<DelayPlayInfo> delayPlayList4 = _delayPlayList;
				delayPlayList4.RemoveAt(num4);
			}
			num4--;
		}
		while (num4 >= 1);
	}

	private void UpdatePlaying()
	{
		object playingEffect = _playingEffect;
		if (!(playingEffect == null))
		{
			SkillEffect playingEffect2 = _playingEffect;
			if (playingEffect2.<IsCompleteEnd>k__BackingField)
			{
				Stop();
			}
		}
	}

	private void UpdateElapsedTime(float deltaTime)
	{
		object playingEffect = _playingEffect;
		if (!(playingEffect == null))
		{
			float nextPlayInterval = _nextPlayInterval;
			float nextPlayInterval2 = nextPlayInterval - deltaTime;
			_nextPlayInterval = nextPlayInterval2;
		}
	}
}

using Gallop;

public class EffectInfo
{
	public bool IsUsing;

	public SkillEffect SkillEffect;
}

public class EffectCache
{
	public EffectInfo[] InstanceArray;

	public string EffectName;
}

using UnityEngine;

internal class EffectCacheMakeWork
{
	public string EffectName;

	public int Num;

	public GameObject EffectPrefab;
}

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Cpp2ILInjected;
using StandaloneSimulator;
using UnityEngine;
using UnityEngine.Rendering;

namespace Gallop;

public class SkillEffectPool : ISkillEffectPool
{
	private EffectCache[] _cacheEffects;

	private readonly int _layer;

	private readonly Transform _parent;

	private List<SetParamMaterial> _drawInMaskMaterialList;

	public SkillEffectPool(int layer, Transform parent)
	{
		_layer = layer;
		_parent = parent;
	}

	public void CreatePool(IRaceHorseAccessor horseAccessor)
	{
		//IL_000e: Expected I, but got Obj
		//IL_001e: Expected Obj, but got I
		//IL_052d: Expected Obj, but got I
		//IL_004b: Expected Obj, but got I
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Expected Obj, but got Unknown
		//IL_04f3: Expected Obj, but got I
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Expected Obj, but got Unknown
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Expected Obj, but got Unknown
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Expected Obj, but got Unknown
		//IL_062b: Expected I, but got Obj
		//IL_063b: Expected Obj, but got I
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Expected Obj, but got Unknown
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Expected Obj, but got Unknown
		//IL_011e: Expected Obj, but got I
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Expected Obj, but got Unknown
		//IL_0564: Expected Obj, but got I
		//IL_01da: Expected Obj, but got I
		//IL_0195: Unknown result type (might be due to invalid IL or missing references)
		//IL_019a: Expected Obj, but got Unknown
		//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a7: Expected Obj, but got Unknown
		//IL_01b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b5: Expected Obj, but got Unknown
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Expected Obj, but got Unknown
		//IL_0148: Unknown result type (might be due to invalid IL or missing references)
		//IL_014d: Expected Obj, but got Unknown
		//IL_0439: Expected I, but got Obj
		//IL_060f: Expected Obj, but got I
		//IL_0207: Expected Obj, but got I
		//IL_0210: Unknown result type (might be due to invalid IL or missing references)
		//IL_0215: Expected Obj, but got Unknown
		//IL_02c4: Expected Obj, but got I
		//IL_05d5: Expected Obj, but got I
		//IL_02d9: Expected Obj, but got I
		//IL_0287: Unknown result type (might be due to invalid IL or missing references)
		//IL_028c: Expected Obj, but got Unknown
		//IL_02a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a7: Expected Obj, but got Unknown
		//IL_0223: Unknown result type (might be due to invalid IL or missing references)
		//IL_0228: Expected Obj, but got Unknown
		//IL_0231: Unknown result type (might be due to invalid IL or missing references)
		//IL_0236: Expected Obj, but got Unknown
		//IL_02ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0304: Expected Obj, but got Unknown
		//IL_0322: Expected Obj, but got I
		//IL_0344: Expected Obj, but got I
		//IL_0370: Expected I, but got Obj
		List<EffectCacheMakeWork> list = new List<EffectCacheMakeWork>();
		nint num = (nint)horseAccessor;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v71 @ X8_v5 (Il2CppClass<Gallop.IRaceHorseAccessor>)+12E]");
		object obj = 0;
		if (obj == null)
		{
			goto IL_00a2;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v71 @ X8_v5 (Il2CppClass<Gallop.IRaceHorseAccessor>)+B0]");
		object obj2 = 0;
		object obj3 = obj2 + 8;
		object obj5;
		while (true)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v292 @ X10_v24-8]");
			object obj4 = 0;
			if (obj4 == typeof(IRaceHorseAccessor))
			{
				break;
			}
			obj--;
			obj5 = obj3 + 16;
			bool flag = (nint)obj != 1;
			obj3 = obj5;
			if (flag)
			{
				continue;
			}
			goto IL_00a2;
		}
		object obj6 = obj3;
		object obj7 = obj6 + 20;
		object obj8 = num + obj7;
		object obj9 = obj8 + 312;
		obj5 = obj3;
		goto IL_0515;
		IL_00a2:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @46C9C04");
		nint num2 = 20;
		goto IL_0515;
		IL_0515:
		object obj10 = obj9;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v323 @ X0_v8+8]");
		object obj11 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: v325 @ X8_v7 (should have been resolved before IL gen)");
		object obj12 = default;
		if ((nint)obj12 >= 1)
		{
			IRaceHorseAccessor raceHorseAccessor2 = default;
			IRaceHorseAccessor raceHorseAccessor = raceHorseAccessor2;
			int num3 = 0;
			object obj19 = default;
			object obj21 = default;
			object obj28 = default;
			do
			{
				nint num4 = (nint)horseAccessor;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v439 @ X8_v20 (Il2CppClass<Gallop.IRaceHorseAccessor>)+12E]");
				object obj13 = 0;
				if (obj13 == null)
				{
					goto IL_0175;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v439 @ X8_v20 (Il2CppClass<Gallop.IRaceHorseAccessor>)+B0]");
				object obj14 = 0;
				object obj15 = obj14 + 8;
				while (true)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v484 @ X10_v19-8]");
					object obj4 = 0;
					if (obj4 == typeof(IRaceHorseAccessor))
					{
						break;
					}
					obj13--;
					obj5 = obj15 + 16;
					bool flag2 = (nint)obj13 != 1;
					obj15 = obj5;
					if (flag2)
					{
						continue;
					}
					goto IL_0175;
				}
				object obj16 = obj15;
				object obj17 = obj16 + 9;
				object obj18 = num4 + obj17;
				obj19 = obj18 + 312;
				obj5 = obj15;
				goto IL_0586;
				IL_037e:
				num3++;
				continue;
				IL_025e:
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @46C9C04");
				num2 = 160;
				goto IL_05f7;
				IL_05f7:
				object obj20 = obj21;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v637 @ X0_v32+8]");
				object obj22 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: v178 @ X8_v26 (should have been resolved before IL gen)");
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v165 @ X0_v34+20]");
				object obj23 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v402 @ X24_v10+18]");
				object obj24 = 0;
				if ((nint)obj24 >= 1)
				{
					object obj25 = obj23 + 32;
					int num5 = 0;
					bool flag3;
					do
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v400 @ X28_v8+v656 @ X27_v10 (System.Int32)*8]");
						SkillBase skillBase = (SkillBase)0;
						MakeEffectCacheWorkSkill(list, skillBase, horseAccessor);
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v402 @ X24_v10+18]");
						object obj26 = 0;
						int num6 = num5 + 1;
						flag3 = num6 < (nint)obj26;
						raceHorseAccessor = horseAccessor;
						num2 = (nint)skillBase;
					}
					while (flag3);
				}
				goto IL_037e;
				IL_0175:
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @46C9C04");
				goto IL_0586;
				IL_0586:
				object obj27 = obj19;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v516 @ X0_v28+8]");
				num2 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: v518 @ X8_v22 (should have been resolved before IL gen)");
				if (obj28 == null)
				{
					goto IL_037e;
				}
				object obj29 = obj28;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v535 @ X8_v24+12E]");
				object obj30 = 0;
				if (obj30 == null)
				{
					goto IL_025e;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v535 @ X8_v24+B0]");
				object obj31 = 0;
				object obj32 = obj31 + 8;
				while (true)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v620 @ X10_v14-8]");
					object obj4 = 0;
					if (obj4 == typeof(IHorseRaceInfo))
					{
						break;
					}
					obj30--;
					obj5 = obj32 + 16;
					bool flag4 = (nint)obj30 != 1;
					obj32 = obj5;
					if (flag4)
					{
						continue;
					}
					goto IL_025e;
				}
				object obj33 = obj32;
				object obj34 = obj33 + 160;
				object obj35 = obj29 + obj34;
				obj21 = obj35 + 312;
				obj5 = obj32;
				goto IL_05f7;
			}
			while (num3 != (nint)obj12);
		}
		int size = list._size;
		EffectCache[] array = (_cacheEffects = new EffectCache[size]);
		int num7 = 0;
		while (true)
		{
			int num8 = array.Length;
			if (num7 < num8)
			{
				EffectCacheMakeWork work = list.get_Item(num7);
				EffectCache effectCache = CreateEffectCache(work);
				if (effectCache != null)
				{
					nint num9 = (nint)array;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v640 @ X8_v18 (Il2CppClass<EffectCache[]>)+40]");
					int index = 0;
					EffectCacheMakeWork effectCacheMakeWork = ((List<EffectCacheMakeWork>)(object)effectCache).get_Item(index);
					if (effectCacheMakeWork == null)
					{
						break;
					}
				}
				array[num7] = effectCache;
				array = _cacheEffects;
				num7++;
				continue;
			}
			CreateDrawInMaskMaterials(list);
			return;
		}
		EffectCacheMakeWork effectCacheMakeWork3 = default;
		int index2 = default;
		EffectCacheMakeWork effectCacheMakeWork2 = ((List<EffectCacheMakeWork>)(object)effectCacheMakeWork3).get_Item(index2);
		throw new OutOfMemoryException();
	}

	private EffectCache CreateEffectCache(EffectCacheMakeWork work)
	{
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Expected Obj, but got Unknown
		//IL_015e: Expected I, but got Obj
		//IL_016e: Expected Obj, but got I
		int num = work.Num;
		EffectCache effectCache = new EffectCache();
		string effectName = work.EffectName;
		effectCache.EffectName = effectName;
		EffectInfo[] array = (effectCache.InstanceArray = new EffectInfo[num]);
		if (num >= 1)
		{
			object obj = array + 32;
			int num2 = 0;
			object obj5 = default;
			do
			{
				EffectInfo effectInfo = new EffectInfo();
				effectInfo.IsUsing = false;
				object effectPrefab = work.EffectPrefab;
				if (effectPrefab != null)
				{
					object effectPrefab2 = work.EffectPrefab;
					object obj2 = UnityEngine.Object.Instantiate<GameObject>(effectPrefab2);
					InitializeEffectObject((GameObject)obj2);
					object obj3 = (effectInfo.SkillEffect = (SkillEffect)((GameObject)obj2).AddComponent<SkillEffect>());
					string effectName2 = work.EffectName;
					((SkillEffect)obj3).Initialize(effectName2);
				}
				nint num3 = (nint)array;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v171 @ X8_v13 (Il2CppClass<EffectInfo[]>)+40]");
				object obj4 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @46E5B70");
				if (obj5 != null)
				{
					num2++;
					continue;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @46E5CA8");
				throw new OutOfMemoryException();
			}
			while (num != num2);
		}
		return effectCache;
	}

	private void CreateDrawInMaskMaterials(List<EffectCacheMakeWork> effectWorkList)
	{
		//IL_0048: Expected I, but got Obj
		//IL_0082: Expected Obj, but got I
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Expected I4, but got Unknown
		//IL_00d2: Expected Obj, but got I
		//IL_00e1: Expected I, but got Obj
		//IL_011b: Expected Obj, but got I
		//IL_012b: Expected Obj, but got I
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Expected Obj, but got Unknown
		//IL_0159: Expected Obj, but got I
		//IL_0169: Expected Obj, but got I
		//IL_01d5: Expected Obj, but got I
		//IL_01ea: Expected Obj, but got I
		//IL_0199: Unknown result type (might be due to invalid IL or missing references)
		//IL_019e: Expected I, but got Unknown
		List<SetParamMaterial> drawInMaskMaterialList = new List<SetParamMaterial>();
		_drawInMaskMaterialList = drawInMaskMaterialList;
		int size = effectWorkList._size;
		if (size < 1)
		{
			return;
		}
		int num = 0;
		nint num2 = (nint)typeof(List<SetParamMaterial>);
		object obj2 = default;
		do
		{
			EffectCacheMakeWork effectCacheMakeWork = effectWorkList.get_Item(num);
			GameObject effectPrefab = effectCacheMakeWork.EffectPrefab;
			object componentsInChildren = effectPrefab.GetComponentsInChildren<UnityEngine.Renderer>();
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v170 @ X0_v13 (System.Object)+18]");
			object obj = 0;
			if ((nint)obj >= 1)
			{
				obj2 = obj2;
				int num3 = 0;
				bool flag;
				do
				{
					int num4 = componentsInChildren + num3;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v183 @ X8_v14 (System.Int32)+20]");
					UnityEngine.Renderer renderer = (UnityEngine.Renderer)0;
					num2 = (nint)_drawInMaskMaterialList;
					Material sharedMaterial = renderer.get_sharedMaterial();
					SetParamMaterial item = new SetParamMaterial(sharedMaterial, needReleaseMaterial: false);
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v251 @ X23_v8 (Il2CppClass<System.Collections.Generic.List`1<Gallop.SetParamMaterial>>)+1C]");
					object obj3 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v251 @ X23_v8 (Il2CppClass<System.Collections.Generic.List`1<Gallop.SetParamMaterial>>)+10]");
					object obj4 = 0;
					nint num5 = 0;
					object obj5 = obj3 + 1;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v251 @ X23_v8 (Il2CppClass<System.Collections.Generic.List`1<Gallop.SetParamMaterial>>)+18]");
					object obj6 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v185 @ X8_v16+18]");
					object obj7 = 0;
					if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj6) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj7))
					{
						num5 = (nint)(obj6 + 1);
						obj2 = obj6 << 3;
						object obj8 = obj4 + obj2;
					}
					else
					{
						((List<SetParamMaterial>)num2).AddWithResize(item);
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v170 @ X0_v13 (System.Object)+18]");
					object obj9 = 0;
					int num6 = num3 + 1;
					flag = num6 < (nint)obj9;
					num3 = num6;
				}
				while (flag);
			}
			num++;
		}
		while (num != size);
	}

	private void InitializeEffectObject(GameObject target)
	{
		int layer = _layer;
		GallopGameObjectExtensions.SetLayerRecursively(target, layer);
		Transform transform = target.get_transform();
		Transform parent = _parent;
		transform.SetParent(parent);
		target.SetActive(value: false);
	}

	private void MakeEffectCacheWorkSkill(List<EffectCacheMakeWork> effectWork, SkillBase skill, IRaceHorseAccessor horseAccessor)
	{
		if (skill == null)
		{
			return;
		}
		List<ISkillDetail> list = skill.<Details>k__BackingField;
		int size = list._size;
		if (size >= 1)
		{
			int num = 0;
			do
			{
				ISkillDetail skillDetail = list.get_Item(num);
				MakeEffectCacheWorkSkillDetail(effectWork, skillDetail, horseAccessor);
				num++;
			}
			while (size != num);
		}
	}

	private void MakeEffectCacheWorkSkillDetail(List<EffectCacheMakeWork> effectWork, ISkillDetail skillDetail, IRaceHorseAccessor horseAccessor)
	{
		//IL_000d: Expected I, but got Obj
		//IL_001d: Expected Obj, but got I
		//IL_00ac: Expected Obj, but got I4
		//IL_05df: Expected Obj, but got I
		//IL_004a: Expected Obj, but got I
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Expected Obj, but got Unknown
		//IL_0626: Expected I, but got Obj
		//IL_0636: Expected Obj, but got I
		//IL_05a5: Expected Obj, but got I
		//IL_035f: Expected Obj, but got I4
		//IL_00f7: Expected I, but got Obj
		//IL_0107: Expected Obj, but got I
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Expected Obj, but got Unknown
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Expected Obj, but got Unknown
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Expected Obj, but got Unknown
		//IL_079b: Expected Obj, but got I
		//IL_02fd: Expected Obj, but got I
		//IL_0306: Unknown result type (might be due to invalid IL or missing references)
		//IL_030b: Expected Obj, but got Unknown
		//IL_0196: Expected Obj, but got I4
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Expected Obj, but got Unknown
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Expected Obj, but got Unknown
		//IL_0761: Expected Obj, but got I
		//IL_069d: Expected Obj, but got I
		//IL_0134: Expected Obj, but got I
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Expected Obj, but got Unknown
		//IL_03a2: Expected I, but got Obj
		//IL_03b2: Expected Obj, but got I
		//IL_0375: Unknown result type (might be due to invalid IL or missing references)
		//IL_037a: Expected Obj, but got Unknown
		//IL_0382: Unknown result type (might be due to invalid IL or missing references)
		//IL_0387: Expected Obj, but got Unknown
		//IL_0390: Unknown result type (might be due to invalid IL or missing references)
		//IL_0395: Expected Obj, but got Unknown
		//IL_0663: Expected Obj, but got I
		//IL_0441: Expected Obj, but got I4
		//IL_0319: Unknown result type (might be due to invalid IL or missing references)
		//IL_031e: Expected Obj, but got Unknown
		//IL_0327: Unknown result type (might be due to invalid IL or missing references)
		//IL_032c: Expected Obj, but got Unknown
		//IL_01de: Expected I, but got Obj
		//IL_01fb: Expected Obj, but got I
		//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b1: Expected Obj, but got Unknown
		//IL_01b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01be: Expected Obj, but got Unknown
		//IL_01c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cc: Expected Obj, but got Unknown
		//IL_0825: Expected Obj, but got I
		//IL_03df: Expected Obj, but got I
		//IL_03e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ed: Expected Obj, but got Unknown
		//IL_028a: Expected Obj, but got I4
		//IL_0150: Unknown result type (might be due to invalid IL or missing references)
		//IL_0155: Expected Obj, but got Unknown
		//IL_015e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0163: Expected Obj, but got Unknown
		//IL_0484: Expected I, but got Obj
		//IL_0494: Expected Obj, but got I
		//IL_07eb: Expected Obj, but got I
		//IL_070b: Expected Obj, but got I
		//IL_0228: Expected Obj, but got I
		//IL_0231: Unknown result type (might be due to invalid IL or missing references)
		//IL_0236: Expected Obj, but got Unknown
		//IL_0523: Expected Obj, but got I4
		//IL_0457: Unknown result type (might be due to invalid IL or missing references)
		//IL_045c: Expected Obj, but got Unknown
		//IL_0464: Unknown result type (might be due to invalid IL or missing references)
		//IL_0469: Expected Obj, but got Unknown
		//IL_0472: Unknown result type (might be due to invalid IL or missing references)
		//IL_0477: Expected Obj, but got Unknown
		//IL_06d1: Expected Obj, but got I
		//IL_0893: Expected Obj, but got I
		//IL_04c1: Expected Obj, but got I
		//IL_04ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_04cf: Expected Obj, but got Unknown
		//IL_03fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0400: Expected Obj, but got Unknown
		//IL_0409: Unknown result type (might be due to invalid IL or missing references)
		//IL_040e: Expected Obj, but got Unknown
		//IL_02a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a5: Expected Obj, but got Unknown
		//IL_02ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b2: Expected Obj, but got Unknown
		//IL_02bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c0: Expected Obj, but got Unknown
		//IL_0859: Expected Obj, but got I
		//IL_0244: Unknown result type (might be due to invalid IL or missing references)
		//IL_0249: Expected Obj, but got Unknown
		//IL_0252: Unknown result type (might be due to invalid IL or missing references)
		//IL_0257: Expected Obj, but got Unknown
		//IL_0539: Unknown result type (might be due to invalid IL or missing references)
		//IL_053e: Expected Obj, but got Unknown
		//IL_0546: Unknown result type (might be due to invalid IL or missing references)
		//IL_054b: Expected Obj, but got Unknown
		//IL_0554: Unknown result type (might be due to invalid IL or missing references)
		//IL_0559: Expected Obj, but got Unknown
		//IL_04dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e2: Expected Obj, but got Unknown
		//IL_04eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f0: Expected Obj, but got Unknown
		if (skillDetail == null)
		{
			return;
		}
		nint num = (nint)skillDetail;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v49 @ X8_v4 (Il2CppClass<StandaloneSimulator.ISkillDetail>)+12E]");
		object obj = 0;
		if (obj == null)
		{
			goto IL_0099;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v49 @ X8_v4 (Il2CppClass<StandaloneSimulator.ISkillDetail>)+B0]");
		object obj2 = 0;
		object obj3 = obj2 + 8;
		while (true)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v219 @ X10_v42-8]");
			object obj4 = 0;
			if (obj4 == typeof(ISkillDetail))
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
		object obj5 = obj3;
		object obj6 = obj5 + 3;
		object obj7 = num + obj6;
		object obj8 = obj7 + 312;
		ISkillDetail skillDetail2 = skillDetail;
		goto IL_05c7;
		IL_0685:
		object obj10 = default;
		object obj9 = obj10;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v422 @ X0_v30+8]");
		object obj11 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: v424 @ X8_v23 (should have been resolved before IL gen)");
		SkillEffectPool skillEffectPool = default;
		EffectCacheMakeWork effectCacheMakeWork = skillEffectPool.FindOrAddEffectCacheMakeWork(effectWork, (string)(object)skillEffectPool);
		nint num2 = (nint)horseAccessor;
		int num3 = effectCacheMakeWork.Num;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v468 @ X8_v24 (Il2CppClass<Gallop.IRaceHorseAccessor>)+12E]");
		object obj12 = 0;
		if (obj12 == null)
		{
			goto IL_0277;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v468 @ X8_v24 (Il2CppClass<Gallop.IRaceHorseAccessor>)+B0]");
		object obj13 = 0;
		object obj14 = obj13 + 8;
		while (true)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v561 @ X10_v32-8]");
			object obj15 = 0;
			if (obj15 == typeof(IRaceHorseAccessor))
			{
				break;
			}
			obj12--;
			obj14 += 16;
			if ((nint)obj12 != 1)
			{
				continue;
			}
			goto IL_0277;
		}
		object obj16 = obj14;
		object obj17 = obj16 + 20;
		object obj18 = num2 + obj17;
		object obj19 = obj18 + 312;
		skillDetail2 = (ISkillDetail)skillEffectPool;
		goto IL_06f3;
		IL_034c:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @46C9C04");
		skillDetail2 = (ISkillDetail)1;
		goto IL_0783;
		IL_087b:
		object obj21 = default;
		object obj20 = obj21;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v666 @ X0_v16+8]");
		object obj22 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: v123 @ X8_v16 (should have been resolved before IL gen)");
		EffectCacheMakeWork effectCacheMakeWork2;
		int num4 = default;
		effectCacheMakeWork2.Num = num4;
		return;
		IL_061e:
		nint num5 = (nint)skillDetail;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v300 @ X8_v8 (Il2CppClass<StandaloneSimulator.ISkillDetail>)+12E]");
		object obj23 = 0;
		if (obj23 == null)
		{
			goto IL_034c;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v300 @ X8_v8 (Il2CppClass<StandaloneSimulator.ISkillDetail>)+B0]");
		object obj24 = 0;
		object obj25 = obj24 + 8;
		while (true)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v393 @ X10_v22-8]");
			object obj26 = 0;
			if (obj26 == typeof(ISkillDetail))
			{
				break;
			}
			obj23--;
			obj25 += 16;
			if ((nint)obj23 != 1)
			{
				continue;
			}
			goto IL_034c;
		}
		object obj27 = obj25;
		object obj28 = obj27 + 1;
		object obj29 = num5 + obj28;
		object obj30 = obj29 + 312;
		goto IL_0783;
		IL_0510:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @46C9C04");
		string text = (string)20;
		goto IL_087b;
		IL_0099:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @46C9C04");
		skillDetail2 = (ISkillDetail)3;
		goto IL_05c7;
		IL_05c7:
		object obj31 = obj8;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v248 @ X0_v3+8]");
		object obj32 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: v250 @ X8_v6 (should have been resolved before IL gen)");
		string value = default;
		if (string.IsNullOrEmpty(value))
		{
			goto IL_061e;
		}
		nint num6 = (nint)skillDetail;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v259 @ X8_v21 (Il2CppClass<StandaloneSimulator.ISkillDetail>)+12E]");
		object obj33 = 0;
		if (obj33 == null)
		{
			goto IL_0183;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v259 @ X8_v21 (Il2CppClass<StandaloneSimulator.ISkillDetail>)+B0]");
		object obj34 = 0;
		object obj35 = obj34 + 8;
		while (true)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v372 @ X10_v37-8]");
			object obj36 = 0;
			if (obj36 == typeof(ISkillDetail))
			{
				break;
			}
			obj33--;
			obj35 += 16;
			if ((nint)obj33 != 1)
			{
				continue;
			}
			goto IL_0183;
		}
		object obj37 = obj35;
		object obj38 = obj37 + 3;
		object obj39 = num6 + obj38;
		obj10 = obj39 + 312;
		goto IL_0685;
		IL_080d:
		object obj41 = default;
		object obj40 = obj41;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v578 @ X0_v12+8]");
		object obj42 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: v462 @ X8_v13 (should have been resolved before IL gen)");
		SkillEffectPool skillEffectPool2 = default;
		effectCacheMakeWork2 = skillEffectPool2.FindOrAddEffectCacheMakeWork(effectWork, (string)(object)skillEffectPool2);
		nint num7 = (nint)horseAccessor;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v606 @ X8_v14 (Il2CppClass<Gallop.IRaceHorseAccessor>)+12E]");
		object obj43 = 0;
		if (obj43 == null)
		{
			goto IL_0510;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v606 @ X8_v14 (Il2CppClass<Gallop.IRaceHorseAccessor>)+B0]");
		object obj44 = 0;
		object obj45 = obj44 + 8;
		while (true)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v650 @ X10_v12-8]");
			object obj46 = 0;
			if (obj46 == typeof(IRaceHorseAccessor))
			{
				break;
			}
			obj43--;
			obj45 += 16;
			if ((nint)obj43 != 1)
			{
				continue;
			}
			goto IL_0510;
		}
		object obj47 = obj45;
		object obj48 = obj47 + 20;
		object obj49 = num7 + obj48;
		obj21 = obj49 + 312;
		text = (string)(object)skillEffectPool2;
		goto IL_087b;
		IL_0277:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @46C9C04");
		skillDetail2 = (ISkillDetail)20;
		goto IL_06f3;
		IL_06f3:
		object obj50 = obj19;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v597 @ X0_v34+8]");
		object obj51 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: v599 @ X8_v26 (should have been resolved before IL gen)");
		int num8 = num3 + 1;
		int num10 = default;
		int num9 = ((num8 < num10) ? (num3 + 1) : num10);
		effectCacheMakeWork.Num = num9;
		goto IL_061e;
		IL_0783:
		object obj52 = obj30;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v436 @ X0_v8+8]");
		object obj53 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: v124 @ X8_v10 (should have been resolved before IL gen)");
		string value2 = default;
		if (string.IsNullOrEmpty(value2))
		{
			return;
		}
		nint num11 = (nint)skillDetail;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v463 @ X8_v11 (Il2CppClass<StandaloneSimulator.ISkillDetail>)+12E]");
		object obj54 = 0;
		if (obj54 == null)
		{
			goto IL_042e;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v463 @ X8_v11 (Il2CppClass<StandaloneSimulator.ISkillDetail>)+B0]");
		object obj55 = 0;
		object obj56 = obj55 + 8;
		while (true)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v540 @ X10_v17-8]");
			object obj57 = 0;
			if (obj57 == typeof(ISkillDetail))
			{
				break;
			}
			obj54--;
			obj56 += 16;
			if ((nint)obj54 != 1)
			{
				continue;
			}
			goto IL_042e;
		}
		object obj58 = obj56;
		object obj59 = obj58 + 1;
		object obj60 = num11 + obj59;
		obj41 = obj60 + 312;
		goto IL_080d;
		IL_042e:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @46C9C04");
		skillDetail2 = (ISkillDetail)1;
		goto IL_080d;
		IL_0183:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @46C9C04");
		skillDetail2 = (ISkillDetail)3;
		goto IL_0685;
	}

	private unsafe EffectCacheMakeWork FindOrAddEffectCacheMakeWork(List<EffectCacheMakeWork> effectWork, string effectName)
	{
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Expected Ref, but got Unknown
		EffectCacheMakeWork effectCacheMakeWork = FindEffectCacheMakeWork(effectWork, effectName);
		bool flag = effectCacheMakeWork == null;
		bool flag2 = !flag;
		EffectCacheMakeWork result = effectCacheMakeWork;
		if (!flag2)
		{
			EffectCacheMakeWork effectCacheMakeWork2 = new EffectCacheMakeWork();
			effectCacheMakeWork2.EffectName = effectName;
			effectCacheMakeWork2.Num = 0;
			RaceManager instance = MonoSingleton<RaceManager>.get_Instance();
			RaceLoaderManager raceLoaderManager = instance.<RaceLoader>k__BackingField;
			Dictionary<string, GameObject> skillEffectPrefabDic = raceLoaderManager.get_SkillEffectPrefabDic();
			bool flag3 = skillEffectPrefabDic.TryGetValue(effectName, out *(GameObject*)(effectCacheMakeWork2 + 32));
			effectWork.Add(effectCacheMakeWork2);
		}
		return result;
	}

	private static EffectCacheMakeWork FindEffectCacheMakeWork(List<EffectCacheMakeWork> effectWork, string effectName)
	{
		//IL_00d1: Expected Obj, but got I4
		//IL_007e: Expected I4, but got Obj
		int size = effectWork._size;
		if (size < 1)
		{
			goto IL_00b9;
		}
		int num = 0;
		int num2;
		while (true)
		{
			EffectCacheMakeWork effectCacheMakeWork = effectWork.get_Item(num);
			string effectName2 = effectCacheMakeWork.EffectName;
			bool flag = effectName2 == effectName;
			bool flag2 = !flag;
			bool flag3 = !flag2;
			num2 = (int)effectCacheMakeWork;
			if (flag3)
			{
				break;
			}
			num++;
			if (size != num)
			{
				continue;
			}
			goto IL_00b9;
		}
		goto IL_00cc;
		IL_00cc:
		return (EffectCacheMakeWork)num2;
		IL_00b9:
		num2 = 0;
		goto IL_00cc;
	}

	private EffectInfo FindInfo(SkillEffect skillEffect)
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Expected I4, but got Unknown
		//IL_0057: Expected Obj, but got I
		//IL_0071: Expected Obj, but got I
		//IL_00c7: Expected Obj, but got I
		//IL_00dc: Expected Obj, but got I
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Expected I4, but got Unknown
		//IL_0144: Expected Obj, but got I
		//IL_020f: Expected Obj, but got I4
		//IL_0192: Expected Obj, but got I
		EffectCache[] cacheEffects = _cacheEffects;
		int num = cacheEffects.Length;
		if (num >= 1)
		{
			int num2 = 0;
			int num7 = default;
			while (true)
			{
				int num3 = cacheEffects + num2;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v154 @ X8_v11 (System.Int32)+20]");
				object obj = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v158 @ X21_v9+18]");
				string a = (string)0;
				string b = skillEffect.<EffectName>k__BackingField;
				if (!(a != b))
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v158 @ X21_v9+10]");
					object obj2 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v77 @ X25_v8+18]");
					object obj3 = 0;
					if ((nint)obj3 >= 1)
					{
						int num4 = 0;
						bool flag;
						do
						{
							int num5 = obj2 + num4;
							int value = (num5 + 32).m_value;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v155 @ X8_v16 (System.Int32)+18]");
							object x = 0;
							if (!(x == skillEffect))
							{
								Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v77 @ X25_v8+18]");
								object obj4 = 0;
								int num6 = num4 + 1;
								flag = num6 < (nint)obj4;
								num4 = num6;
								continue;
							}
							return (EffectInfo)num7.m_value;
						}
						while (flag);
					}
				}
				num2++;
				if (num2 == num)
				{
					break;
				}
				cacheEffects = _cacheEffects;
			}
		}
		return null;
	}

	private EffectInfo FindEmptyInfo(string effectName)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected I4, but got Unknown
		//IL_003f: Expected Obj, but got I
		//IL_0054: Expected Obj, but got I
		//IL_009d: Expected Obj, but got I
		//IL_00b2: Expected Obj, but got I
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Expected I4, but got Unknown
		//IL_00fa: Expected Obj, but got I
		EffectCache[] cacheEffects = _cacheEffects;
		int num = 0;
		EffectInfo effectInfo;
		while (true)
		{
			int num2 = cacheEffects.Length;
			if (num < num2)
			{
				int num3 = cacheEffects + num;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v103 @ X8_v7 (System.Int32)+20]");
				object obj = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v90 @ X22_v7+18]");
				string a = (string)0;
				if (!(a != effectName))
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v90 @ X22_v7+10]");
					object obj2 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v104 @ X8_v10+18]");
					object obj3 = 0;
					if ((nint)obj3 >= 1)
					{
						int num4 = 0;
						while (true)
						{
							int num5 = obj2 + num4;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v21 @ X11_v8 (System.Int32)+20]");
							effectInfo = (EffectInfo)0;
							if (!effectInfo.IsUsing)
							{
								break;
							}
							int num6 = num4 + 1;
							bool flag = (nint)obj3 != num6;
							num4 = num6;
							if (!flag)
							{
								goto IL_015a;
							}
						}
						break;
					}
				}
				goto IL_015a;
			}
			effectInfo = null;
			break;
			IL_015a:
			cacheEffects = _cacheEffects;
			num++;
		}
		return effectInfo;
	}

	public void ReleasePool()
	{
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Expected I4, but got Unknown
		//IL_00ef: Expected Obj, but got I
		//IL_0104: Expected Obj, but got I
		//IL_0277: Expected Obj, but got I
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Expected I4, but got Unknown
		//IL_0147: Expected Obj, but got I
		//IL_015c: Expected Obj, but got I
		//IL_018c: Expected Obj, but got I
		//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b1: Expected I4, but got Unknown
		//IL_01c1: Expected Obj, but got I
		SetParamMaterial drawInMaskMaterialList = (SetParamMaterial)(object)_drawInMaskMaterialList;
		if (drawInMaskMaterialList != null)
		{
			string cacheMaterialName = drawInMaskMaterialList._cacheMaterialName;
			if ((nint)cacheMaterialName >= 1)
			{
				List<SetParamMaterial> list = (List<SetParamMaterial>)(object)drawInMaskMaterialList;
				int num = 0;
				while (true)
				{
					SetParamMaterial setParamMaterial = list.get_Item(num);
					setParamMaterial.Release();
					num++;
					if ((nint)cacheMaterialName == num)
					{
						break;
					}
					list = _drawInMaskMaterialList;
				}
			}
			_drawInMaskMaterialList = null;
			int num2 = num2;
		}
		EffectCache[] cacheEffects = _cacheEffects;
		if (cacheEffects == null)
		{
			return;
		}
		int num3 = cacheEffects.Length;
		if (num3 >= 1)
		{
			int num4 = 0;
			int num11;
			do
			{
				int num5 = cacheEffects + num4;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v370 @ X8_v9 (System.Int32)+20]");
				object obj = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v250 @ X24_v7+10]");
				object obj2 = 0;
				int num6 = 0;
				while (true)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v377 @ X8_v11+18]");
					object obj3 = 0;
					if (num6 >= (nint)obj3)
					{
						break;
					}
					int num7 = num6 << 3;
					int num8 = obj2 + num7;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v404 @ X8_v13 (System.Int32)+20]");
					object obj4 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v372 @ X8_v14+18]");
					Component component = (Component)0;
					GameObject gameObject = component.get_gameObject();
					UnityEngine.Object.Destroy(gameObject);
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v250 @ X24_v7+10]");
					obj2 = 0;
					int num2 = num6 << 3;
					int num9 = obj2 + num2;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v414 @ X9_v10 (System.Int32)+20]");
					object obj5 = 0;
					int num10 = num6 + 1;
					_ = 0;
					num6 = num10;
				}
				num11 = cacheEffects.Length;
				num4++;
			}
			while (num4 < num11);
		}
		_cacheEffects = null;
	}

	public SkillEffect Borrow(string effectName)
	{
		EffectInfo effectInfo = FindEmptyInfo(effectName);
		bool flag = effectInfo == null;
		SkillEffect result = (SkillEffect)(object)effectInfo;
		if (!flag)
		{
			result = effectInfo.SkillEffect;
			effectInfo.IsUsing = true;
		}
		return result;
	}

	public void Return(SkillEffect target)
	{
		EffectInfo effectInfo = FindInfo(target);
		if (effectInfo != null)
		{
			SkillEffect skillEffect = effectInfo.SkillEffect;
			effectInfo.IsUsing = false;
			GameObject gameObject = skillEffect.get_gameObject();
			gameObject.SetActive(value: false);
		}
	}

	public void StartWarmUp()
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Expected I4, but got Unknown
		//IL_003e: Expected Obj, but got I
		//IL_0053: Expected Obj, but got I
		//IL_0068: Expected Obj, but got I
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Expected I4, but got Unknown
		//IL_00b0: Expected Obj, but got I
		//IL_00d4: Expected Obj, but got I4
		//IL_0151: Expected Obj, but got I
		//IL_0115: Expected Obj, but got I4
		//IL_011e: Expected Obj, but got I4
		EffectCache[] cacheEffects = _cacheEffects;
		if (cacheEffects == null)
		{
			return;
		}
		int num = 0;
		int num2 = 243650560;
		while (true)
		{
			int num3 = cacheEffects.Length;
			if (num >= num3)
			{
				break;
			}
			int num4 = cacheEffects + num;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v192 @ X8_v7 (System.Int32)+20]");
			object obj = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v193 @ X8_v8+10]");
			object obj2 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v145 @ X23_v6+18]");
			object obj3 = 0;
			if ((nint)obj3 >= 1)
			{
				int num5 = 0;
				bool flag;
				do
				{
					int num6 = obj2 + num5;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v267 @ X8_v14 (System.Int32)+20]");
					object obj4 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v225 @ X8_v15+18]");
					num2 = 0;
					if (!(num2 == null))
					{
						((Behaviour)num2).set_enabled(value: false);
						GameObject gameObject = ((Component)num2).get_gameObject();
						gameObject.SetActive(value: true);
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v145 @ X23_v6+18]");
					object obj5 = 0;
					int num7 = num5 + 1;
					flag = num7 < (nint)obj5;
					num5 = num7;
				}
				while (flag);
			}
			cacheEffects = _cacheEffects;
			num++;
		}
	}

	public void EndWarmUp()
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Expected I4, but got Unknown
		//IL_003e: Expected Obj, but got I
		//IL_0053: Expected Obj, but got I
		//IL_0068: Expected Obj, but got I
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Expected I4, but got Unknown
		//IL_00b0: Expected Obj, but got I
		//IL_00d4: Expected Obj, but got I4
		//IL_0151: Expected Obj, but got I
		//IL_0115: Expected Obj, but got I4
		//IL_011e: Expected Obj, but got I4
		EffectCache[] cacheEffects = _cacheEffects;
		if (cacheEffects == null)
		{
			return;
		}
		int num = 0;
		int num2 = 243650560;
		while (true)
		{
			int num3 = cacheEffects.Length;
			if (num >= num3)
			{
				break;
			}
			int num4 = cacheEffects + num;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v192 @ X8_v7 (System.Int32)+20]");
			object obj = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v193 @ X8_v8+10]");
			object obj2 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v145 @ X23_v6+18]");
			object obj3 = 0;
			if ((nint)obj3 >= 1)
			{
				int num5 = 0;
				bool flag;
				do
				{
					int num6 = obj2 + num5;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v267 @ X8_v14 (System.Int32)+20]");
					object obj4 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v225 @ X8_v15+18]");
					num2 = 0;
					if (!(num2 == null))
					{
						((Behaviour)num2).set_enabled(value: true);
						GameObject gameObject = ((Component)num2).get_gameObject();
						gameObject.SetActive(value: false);
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v145 @ X23_v6+18]");
					object obj5 = 0;
					int num7 = num5 + 1;
					flag = num7 < (nint)obj5;
					num5 = num7;
				}
				while (flag);
			}
			cacheEffects = _cacheEffects;
			num++;
		}
	}

	public void SetStencilMask(int? stencilId, CompareFunction? stencilComp, StencilOp? stencilOp)
	{
		List<SetParamMaterial> drawInMaskMaterialList = _drawInMaskMaterialList;
		if (drawInMaskMaterialList == null)
		{
			return;
		}
		int size = drawInMaskMaterialList._size;
		if (size < 1)
		{
			return;
		}
		int num = 0;
		while (true)
		{
			SetParamMaterial setParamMaterial = drawInMaskMaterialList.get_Item(num);
			setParamMaterial.SetMaterialParams(stencilId, stencilComp, stencilOp);
			num++;
			if (size != num)
			{
				drawInMaskMaterialList = _drawInMaskMaterialList;
				continue;
			}
			break;
		}
	}

	public void ResetStencilMask()
	{
		List<SetParamMaterial> drawInMaskMaterialList = _drawInMaskMaterialList;
		if (drawInMaskMaterialList == null)
		{
			return;
		}
		int size = drawInMaskMaterialList._size;
		if (size < 1)
		{
			return;
		}
		int num = 0;
		while (true)
		{
			SetParamMaterial setParamMaterial = drawInMaskMaterialList.get_Item(num);
			setParamMaterial.ResetMaterialParams();
			num++;
			if (size != num)
			{
				drawInMaskMaterialList = _drawInMaskMaterialList;
				continue;
			}
			break;
		}
	}
}

using UnityEngine.Rendering;

namespace Gallop;

public class SkillEffectPoolNull : ISkillEffectPool
{
	public void CreatePool(IRaceHorseAccessor horseAccessor)
	{
	}

	public void ReleasePool()
	{
	}

	public SkillEffect Borrow(string effectName)
	{
		return null;
	}

	public void Return(SkillEffect target)
	{
	}

	public void StartWarmUp()
	{
	}

	public void EndWarmUp()
	{
	}

	public void SetStencilMask(int? stencilId, CompareFunction? stencilComp, StencilOp? stencilOp)
	{
	}

	public void ResetStencilMask()
	{
	}
}

using System;
using System.Collections.Generic;
using Cpp2ILInjected;
using StandaloneSimulator;

namespace Gallop;

public class SkillModifierReceiver
{
	private Dictionary<SkillModifierParam, List<ISkillParamModifier>> _modifier;

	private Dictionary<SkillModifierParam, List<ISkillParamModifier>> _oneTimeSkillModifier;

	public unsafe float ApplyModifier(SkillModifierParam type, float value)
	{
		//IL_006f: Expected native int or pointer, but got Obj
		//IL_0088: Expected Obj, but got I
		//IL_0158: Expected I4, but got Obj
		//IL_0265: Expected Obj, but got I
		//IL_00b5: Expected Obj, but got I
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Expected Obj, but got Unknown
		//IL_020c: Expected Obj, but got I
		//IL_017b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0180: Expected Obj, but got Unknown
		//IL_0188: Unknown result type (might be due to invalid IL or missing references)
		//IL_018d: Expected I4, but got Unknown
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Expected Obj, but got Unknown
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Expected Obj, but got Unknown
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Expected Obj, but got Unknown
		global::Enumerator<ISkillParamModifier> enumerator = default;
		enumerator._current = null;
		enumerator = default;
		Dictionary<SkillModifierParam, List<ISkillParamModifier>> modifier = _modifier;
		if (modifier.TryGetValue(type, out var value2))
		{
			enumerator = value2.GetEnumerator();
			ref List<ISkillParamModifier> reference = ref value2;
			bool value4;
			bool flag4;
			object obj9;
			bool flag2 = default;
			for (; enumerator.MoveNext(); value4 = flag4.m_value, Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v331 @ X0_v28 (System.Boolean)+8]"), obj9 = 0, Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: v260 @ X8_v20 (System.Boolean) (should have been resolved before IL gen)"))
			{
				ISkillParamModifier current = enumerator._current;
				int value3 = ((int*)(nint)current)->m_value;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v273 @ X8_v18 (System.Int32)+12E]");
				object obj = 0;
				if (obj != null)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v273 @ X8_v18 (System.Int32)+B0]");
					object obj2 = 0;
					object obj3 = obj2 + 8;
					bool flag = flag2;
					object obj6;
					while (true)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v315 @ X10_v8-8]");
						object obj4 = 0;
						object obj5 = obj4 - (object)typeof(ISkillParamModifier);
						if (obj4 == typeof(ISkillParamModifier))
						{
							break;
						}
						obj--;
						obj5 = obj - 1;
						bool flag3 = obj5 == null;
						obj6 = obj3 + 16;
						flag2 = (nint)obj != 1;
						flag = flag2;
						obj3 = obj6;
						if (flag2)
						{
							continue;
						}
						goto IL_0140;
					}
					object obj7 = obj3;
					object obj8 = obj7 + 4;
					int num = value3 + obj8;
					flag4 = (byte)(num + 312) != 0;
					flag2 = flag;
					obj6 = obj3;
					continue;
				}
				goto IL_0140;
				IL_0140:
				flag4 = ((Dictionary<SkillModifierParam, List<ISkillParamModifier>>)current).TryGetValue((SkillModifierParam)typeof(ISkillParamModifier), out *(List<ISkillParamModifier>*)4);
				reference = ref *(List<ISkillParamModifier>*)4;
			}
			enumerator.Dispose();
			return value;
		}
		return value;
	}

	public unsafe bool ApplyModifier(SkillModifierParam type, bool value)
	{
		//IL_006f: Expected native int or pointer, but got Obj
		//IL_0088: Expected Obj, but got I
		//IL_0158: Expected I4, but got Obj
		//IL_025c: Expected Obj, but got I
		//IL_00b5: Expected Obj, but got I
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Expected Obj, but got Unknown
		//IL_0203: Expected Obj, but got I
		//IL_0172: Unknown result type (might be due to invalid IL or missing references)
		//IL_0177: Expected Obj, but got Unknown
		//IL_017f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0184: Expected I4, but got Unknown
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Expected Obj, but got Unknown
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Expected Obj, but got Unknown
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Expected Obj, but got Unknown
		global::Enumerator<ISkillParamModifier> enumerator = new global::Enumerator<ISkillParamModifier>
		{
			_current = null
		};
		Dictionary<SkillModifierParam, List<ISkillParamModifier>> modifier = _modifier;
		if (modifier.TryGetValue(type, out var value2))
		{
			enumerator = value2.GetEnumerator();
			bool result;
			bool value4;
			bool flag4;
			object obj9;
			bool flag5 = default;
			bool flag2 = default;
			for (result = value; enumerator.MoveNext(); value4 = flag4.m_value, Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v320 @ X0_v29 (System.Boolean)+8]"), obj9 = 0, Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: v248 @ X8_v20 (System.Boolean) (should have been resolved before IL gen)"), result = flag5)
			{
				ISkillParamModifier current = enumerator._current;
				int value3 = ((int*)(nint)current)->m_value;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v261 @ X8_v18 (System.Int32)+12E]");
				object obj = 0;
				if (obj != null)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v261 @ X8_v18 (System.Int32)+B0]");
					object obj2 = 0;
					object obj3 = obj2 + 8;
					bool flag = flag2;
					object obj6;
					while (true)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v303 @ X10_v8-8]");
						object obj4 = 0;
						object obj5 = obj4 - (object)typeof(ISkillParamModifier);
						if (obj4 == typeof(ISkillParamModifier))
						{
							break;
						}
						obj--;
						obj5 = obj - 1;
						bool flag3 = obj5 == null;
						obj6 = obj3 + 16;
						flag2 = (nint)obj != 1;
						flag = flag2;
						obj3 = obj6;
						if (flag2)
						{
							continue;
						}
						goto IL_0140;
					}
					object obj7 = obj3;
					object obj8 = obj7 + 5;
					int num = value3 + obj8;
					flag4 = (byte)(num + 312) != 0;
					flag2 = flag;
					obj6 = obj3;
					continue;
				}
				goto IL_0140;
				IL_0140:
				flag4 = ((Dictionary<SkillModifierParam, List<ISkillParamModifier>>)current).TryGetValue((SkillModifierParam)typeof(ISkillParamModifier), out *(List<ISkillParamModifier>*)5);
			}
			enumerator.Dispose();
			return result;
		}
		return value;
	}

	public unsafe float ApplyOneTimeSkillModifier(SkillModifierParam type, float value)
	{
		//IL_00db: Expected I, but got Obj
		//IL_00eb: Expected Obj, but got I
		//IL_01bb: Expected I4, but got Obj
		//IL_033d: Expected Obj, but got I
		//IL_0118: Expected Obj, but got I
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Expected Obj, but got Unknown
		//IL_02e4: Expected Obj, but got I
		//IL_02f9: Expected I4, but got Obj
		//IL_01de: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e3: Expected Obj, but got Unknown
		//IL_01eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f0: Expected Obj, but got Unknown
		//IL_01f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fe: Expected I4, but got Unknown
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0141: Expected Obj, but got Unknown
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0151: Expected I4, but got Unknown
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0173: Expected Obj, but got Unknown
		Dictionary<SkillModifierParam, List<ISkillParamModifier>> oneTimeSkillModifier = _oneTimeSkillModifier;
		float result;
		if (oneTimeSkillModifier.TryGetValue(type, out var value2))
		{
			int size = value2._size;
			int num = size - 1;
			bool flag = num == 0;
			bool flag2 = size < 1;
			if (!flag2)
			{
				global::Enumerator<ISkillParamModifier> enumerator = value2.GetEnumerator();
				ISkillParamModifier current = enumerator._current;
				enumerator._current = current;
				ref List<ISkillParamModifier> reference = ref value2;
				bool value3;
				bool flag4;
				object obj9;
				for (; enumerator.MoveNext(); value3 = flag4.m_value, Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v424 @ X0_v31 (System.Boolean)+8]"), obj9 = 0, Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: v346 @ X8_v25 (System.Boolean) (should have been resolved before IL gen)"))
				{
					ISkillParamModifier current2 = enumerator._current;
					nint num2 = (nint)current2;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v366 @ X8_v23 (Il2CppClass<System.Collections.Generic.Dictionary`2<SkillModifierParam, System.Collections.Generic.List`1<StandaloneSimulator.ISkillParamModifier>>>)+12E]");
					object obj = 0;
					if (obj != null)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v366 @ X8_v23 (Il2CppClass<System.Collections.Generic.Dictionary`2<SkillModifierParam, System.Collections.Generic.List`1<StandaloneSimulator.ISkillParamModifier>>>)+B0]");
						object obj2 = 0;
						object obj3 = obj2 + 8;
						bool flag3 = flag2;
						object obj5;
						while (true)
						{
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v399 @ X10_v9-8]");
							object obj4 = 0;
							num = obj4 - (object)typeof(ISkillParamModifier);
							if (obj4 == typeof(ISkillParamModifier))
							{
								break;
							}
							obj--;
							num = obj - 1;
							flag = num == 0;
							obj5 = obj3 + 16;
							flag2 = (nint)obj != 1;
							obj3 = obj5;
							flag3 = flag2;
							if (flag2)
							{
								continue;
							}
							goto IL_01a3;
						}
						object obj6 = obj3;
						object obj7 = obj6 + 4;
						object obj8 = num2 + obj7;
						flag4 = (byte)(obj8 + 312) != 0;
						obj5 = obj3;
						flag2 = flag3;
						continue;
					}
					goto IL_01a3;
					IL_01a3:
					flag4 = ((Dictionary<SkillModifierParam, List<ISkillParamModifier>>)current2).TryGetValue((SkillModifierParam)typeof(ISkillParamModifier), out *(List<ISkillParamModifier>*)4);
					reference = ref *(List<ISkillParamModifier>*)4;
				}
				enumerator.Dispose();
				result = value;
				int size2 = value2._size;
				int version = value2._version;
				int version2 = version + 1;
				value2._size = 0;
				value2._version = version2;
				if (size2 >= 1)
				{
					ISkillParamModifier[] items = value2._items;
					Array.Clear(items, 0, size2);
				}
				goto IL_02c0;
			}
		}
		result = value;
		goto IL_02c0;
		IL_02c0:
		return result;
	}

	public SkillModifierReceiver()
	{
		Dictionary<SkillModifierParam, List<ISkillParamModifier>> modifier = new Dictionary<SkillModifierParam, List<ISkillParamModifier>>();
		_modifier = modifier;
		Dictionary<SkillModifierParam, List<ISkillParamModifier>> dictionary = new Dictionary<SkillModifierParam, List<ISkillParamModifier>>();
		dictionary..ctor();
		_oneTimeSkillModifier = dictionary;
		base..ctor();
	}
}

internal struct DelayPlayInfo
{
	public float DelayTime;

	public readonly string CueName;

	public bool IsEnable;

	public DelayPlayInfo(float delayTime, string cueName)
	{
		DelayPlayInfo delayPlayInfo = default;
		delayPlayInfo.DelayTime = delayTime;
		delayPlayInfo.IsEnable = true;
		delayPlayInfo.CueName = cueName;
	}

	public void Dispose()
	{
		DelayPlayInfo delayPlayInfo = default;
		delayPlayInfo.IsEnable = false;
	}
}

using System;
using Cpp2ILInjected;
using Cute.Cri;
using StandaloneSimulator;
using UnityEngine;

namespace Gallop;

public class SkillSEPlayer
{
	private const string SKILL_SE_CUE_SHEET_NAME = "snd_sfx_race_000";

	public const SEPriority ACTIVATE_PRIORITY = default(SEPriority);

	public const SEPriority MAIN_PRIORITY = default(SEPriority);

	private DelayPlayInfo _delayPlayInfo;

	private AudioPlayback _playingSE;

	private float _nextPlayInterval;

	private SEPriority _priority;

	private SkillEffectPlayer _effectPlayer;

	private float _minDistance;

	private float _maxDistance;

	private IHorseRaceInfo _ownerInfo;

	public SkillSEPlayer(IHorseRaceInfo owner)
	{
		_ownerInfo = owner;
	}

	public void Play(string cueName, float delayTime, SkillEffectPlayer effectPlayer, SEPriority priority)
	{
		//IL_0018: Invalid comparison between F4 and I4
		//IL_0032: Invalid comparison between F4 and I4
		//IL_0050: Expected Obj, but got I4
		//IL_01c9: Invalid comparison between F4 and I4
		//IL_0136: Expected VT, but got F4
		if (string.IsNullOrEmpty(cueName))
		{
			return;
		}
		float nextPlayInterval = _nextPlayInterval;
		bool flag = nextPlayInterval < 0f;
		bool flag2 = !flag;
		bool flag3 = nextPlayInterval == 0f;
		bool flag4 = !flag3;
		object obj = flag2 & flag4;
		if (obj != null)
		{
			return;
		}
		_priority = priority;
		SkillEffectPlayer effectPlayer2 = default;
		_effectPlayer = effectPlayer2;
		if (MonoSingleton<RaceManager>.HasInstance())
		{
			RaceManager instance = MonoSingleton<RaceManager>.get_Instance();
			RaceLoaderManager raceLoaderManager = instance.<RaceLoader>k__BackingField;
			RaceSoundParamData raceSoundParamData = raceLoaderManager.get_RaceSoundParamData();
			bool flag5 = raceSoundParamData != null;
			bool flag6 = !flag5;
			effectPlayer2 = null;
			if (!flag6)
			{
				float nearMaxDistance = raceSoundParamData.NearMaxDistance;
				Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"Instruction UNIMPLEMENTED not yet implemented.\"");
				_minDistance = nearMaxDistance;
				effectPlayer2 = null;
			}
		}
		if (delayTime > 0f)
		{
			_delayPlayInfo = (DelayPlayInfo)delayTime;
			_ = 0;
			_ = 0;
			_ = 1;
			_ = 0;
		}
		else
		{
			PlayInternal(cueName);
		}
		float nextPlayInterval2 = delayTime + 1f;
		_nextPlayInterval = nextPlayInterval2;
	}

	private unsafe void PlayInternal(string cueName)
	{
		//IL_009f: Expected I, but got Obj
		//IL_00bc: Expected Obj, but got I
		//IL_03b8: Expected Obj, but got I
		//IL_00e9: Expected Obj, but got I
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Expected Obj, but got Unknown
		//IL_01a1: Expected I, but got Obj
		//IL_01b1: Expected Obj, but got I
		//IL_037e: Expected Obj, but got I
		//IL_016b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0170: Expected Obj, but got Unknown
		//IL_0178: Unknown result type (might be due to invalid IL or missing references)
		//IL_017d: Expected Obj, but got Unknown
		//IL_0186: Unknown result type (might be due to invalid IL or missing references)
		//IL_018b: Expected Obj, but got Unknown
		//IL_0411: Expected Obj, but got I
		//IL_01de: Expected Obj, but got I
		//IL_01e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ec: Expected Obj, but got Unknown
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Expected Obj, but got Unknown
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Expected Obj, but got Unknown
		//IL_03d7: Expected Obj, but got I
		//IL_024d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0252: Expected Obj, but got Unknown
		//IL_025a: Unknown result type (might be due to invalid IL or missing references)
		//IL_025f: Expected Obj, but got Unknown
		//IL_0268: Unknown result type (might be due to invalid IL or missing references)
		//IL_026d: Expected Obj, but got Unknown
		//IL_01fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ff: Expected Obj, but got Unknown
		//IL_0208: Unknown result type (might be due to invalid IL or missing references)
		//IL_020d: Expected Obj, but got Unknown
		OnStop();
		SkillEffectPlayer effectPlayer = _effectPlayer;
		Transform trans3d;
		IRaceView raceView;
		object obj8 = default;
		int num2;
		if (effectPlayer != null)
		{
			Transform appearTrnsform = effectPlayer.GetAppearTrnsform();
			bool flag = appearTrnsform == null;
			bool flag2 = !flag;
			trans3d = appearTrnsform;
			if (!flag2)
			{
				bool flag3 = MonoSingleton<RaceManager>.HasInstance();
				bool flag4 = !flag3;
				trans3d = appearTrnsform;
				if (!flag4)
				{
					RaceManager instance = MonoSingleton<RaceManager>.get_Instance();
					IHorseRaceInfo ownerInfo = _ownerInfo;
					nint num = (nint)ownerInfo;
					raceView = instance.<RaceView>k__BackingField;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v289 @ X8_v15 (Il2CppClass<Gallop.IHorseRaceInfo>)+12E]");
					object obj = 0;
					if (obj == null)
					{
						goto IL_0138;
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v289 @ X8_v15 (Il2CppClass<Gallop.IHorseRaceInfo>)+B0]");
					object obj2 = 0;
					object obj3 = obj2 + 8;
					while (true)
					{
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v333 @ X10_v18-8]");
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
						goto IL_0138;
					}
					object obj5 = obj3;
					object obj6 = obj5 + 1;
					object obj7 = num + obj6;
					obj8 = obj7 + 312;
					num2 = 0;
					goto IL_03a0;
				}
			}
		}
		else
		{
			trans3d = null;
		}
		goto IL_0338;
		IL_0338:
		AudioManager instance2 = MonoSingleton<AudioManager>.get_Instance();
		float minDistance = _minDistance;
		float maxDistance = _maxDistance;
		SEPriority priority = _priority;
		int selectorInfo = 0;
		AudioPlayback playingSE = instance2.PlaySe("snd_sfx_race_000", cueName, loop: false, 0f, trans3d, 0f, minDistance, maxDistance, 0f, 0f, 1f, 0f, 0f, 0f, useLowLatencyVoicePool: false, 1f, (int)priority, AutoStopType.None, out *(SelectorInfo*)(&selectorInfo));
		int num3 = playingSE.<AtomSourceListIndex>k__BackingField;
		string text = playingSE.<CueName>k__BackingField;
		_playingSE = playingSE;
		return;
		IL_022d:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @46C9C04");
		goto IL_03f9;
		IL_03f9:
		object obj10 = default;
		object obj9 = obj10;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v413 @ X0_v21+8]");
		object obj11 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: v116 @ X8_v20 (should have been resolved before IL gen)");
		Transform transform = default;
		trans3d = transform;
		goto IL_0338;
		IL_0138:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @46C9C04");
		num2 = 1;
		goto IL_03a0;
		IL_03a0:
		object obj12 = obj8;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v349 @ X0_v18+8]");
		object obj13 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: v209 @ X8_v17 (should have been resolved before IL gen)");
		nint num4 = (nint)raceView;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v353 @ X8_v18 (Il2CppClass<Gallop.IRaceView>)+12E]");
		object obj14 = 0;
		if (obj14 == null)
		{
			goto IL_022d;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v353 @ X8_v18 (Il2CppClass<Gallop.IRaceView>)+B0]");
		object obj15 = 0;
		object obj16 = obj15 + 8;
		while (true)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v396 @ X10_v13-8]");
			object obj17 = 0;
			if (obj17 == typeof(IRaceView))
			{
				break;
			}
			obj14--;
			obj16 += 16;
			if ((nint)obj14 != 1)
			{
				continue;
			}
			goto IL_022d;
		}
		object obj18 = obj16;
		object obj19 = obj18 + 20;
		object obj20 = num4 + obj19;
		obj10 = obj20 + 312;
		goto IL_03f9;
	}

	private bool CheckPlayable()
	{
		//IL_0013: Invalid comparison between F4 and I4
		//IL_002d: Invalid comparison between F4 and I4
		float nextPlayInterval = _nextPlayInterval;
		bool flag = nextPlayInterval < 0f;
		bool flag2 = !flag;
		bool flag3 = nextPlayInterval == 0f;
		bool flag4 = !flag2;
		return flag4 | flag3;
	}

	private unsafe void OnStop()
	{
		//IL_0023: Expected VT, but got Ref
		AudioManager instance = MonoSingleton<AudioManager>.get_Instance();
		object obj = default;
		instance.StopSe((AudioPlayback)(&obj), 0f, (System.Action)null, true, Cute.Cri.FadeCurve.Linear);
		_nextPlayInterval = 0f;
	}

	public void Stop()
	{
		OnStop();
		_effectPlayer = null;
	}

	public void Update(float deltaTime)
	{
		UpdateDelayPlay(deltaTime);
		float nextPlayInterval = _nextPlayInterval;
		float nextPlayInterval2 = nextPlayInterval - deltaTime;
		Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"Instruction FMAX not yet implemented.\"");
		_nextPlayInterval = nextPlayInterval2;
	}

	private unsafe void UpdateDelayPlay(float deltaTime)
	{
		//IL_0010: Expected Obj, but got I
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Expected Ref, but got Unknown
		//IL_0076: Expected Obj, but got I
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ X0 (Gallop.SkillSEPlayer)+20]");
		object obj = 0;
		if (obj != null && StandaloneSimulator.RaceUtil.UpdateTimer(ref *(float*)(this + 16), deltaTime))
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ X0 (Gallop.SkillSEPlayer)+18]");
			string cueName = (string)0;
			PlayInternal(cueName);
			_ = 0;
		}
	}

	private void UpdateElapsedTime(float deltaTime)
	{
		float nextPlayInterval = _nextPlayInterval;
		float nextPlayInterval2 = nextPlayInterval - deltaTime;
		Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"Instruction FMAX not yet implemented.\"");
		_nextPlayInterval = nextPlayInterval2;
	}
}

using Cpp2ILInjected;

namespace Gallop;

public class SkillView : ISkillView
{
	private const float SKILL_EFFECT_LIFETIME = 2f;

	private readonly IHorseRaceInfo _ownerInfo;

	private SkillEffectPlayer _effectPlayerActivate;

	private SkillEffectPlayer _effectPlayerSkill;

	private SkillSEPlayer _sePlayerActivate;

	private SkillSEPlayer _sePlayerMain;

	public SkillView(IHorseRaceInfo owner)
	{
		_ownerInfo = owner;
	}

	public void Update(float deltaTime)
	{
		SkillEffectPlayer effectPlayerActivate = _effectPlayerActivate;
		effectPlayerActivate.Update(deltaTime);
		SkillEffectPlayer effectPlayerSkill = _effectPlayerSkill;
		effectPlayerSkill.Update(deltaTime);
		SkillSEPlayer sePlayerActivate = _sePlayerActivate;
		sePlayerActivate.UpdateDelayPlay(deltaTime);
		float nextPlayInterval = sePlayerActivate._nextPlayInterval;
		float nextPlayInterval2 = nextPlayInterval - deltaTime;
		Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"Instruction FMAX not yet implemented.\"");
		sePlayerActivate._nextPlayInterval = nextPlayInterval2;
		SkillSEPlayer sePlayerMain = _sePlayerMain;
		sePlayerMain.UpdateDelayPlay(deltaTime);
		float nextPlayInterval3 = sePlayerMain._nextPlayInterval;
		float nextPlayInterval4 = nextPlayInterval3 - deltaTime;
		Cpp2ILHelpers.NoteDecompilerIssue("Not implemented instruction: \"Instruction FMAX not yet implemented.\"");
		sePlayerMain._nextPlayInterval = nextPlayInterval4;
	}

	public void InitSkillEffect(ISkillEffectPool effectPool)
	{
		SkillEffectPlayer effectPlayerActivate = new SkillEffectPlayer(effectPool);
		_effectPlayerActivate = effectPlayerActivate;
		SkillEffectPlayer skillEffectPlayer = new SkillEffectPlayer(effectPool);
		skillEffectPlayer..ctor(effectPool);
		_effectPlayerSkill = skillEffectPlayer;
	}

	public void InitSkillSE()
	{
		IHorseRaceInfo ownerInfo = _ownerInfo;
		SkillSEPlayer skillSEPlayer = new SkillSEPlayer();
		skillSEPlayer._ownerInfo = ownerInfo;
		_sePlayerActivate = skillSEPlayer;
		IHorseRaceInfo ownerInfo2 = _ownerInfo;
		SkillSEPlayer skillSEPlayer2 = new SkillSEPlayer();
		skillSEPlayer2..ctor();
		skillSEPlayer2._ownerInfo = ownerInfo2;
		_sePlayerMain = skillSEPlayer2;
	}

	public void PlaySkillEffect(string activateEffectName, string effectName, int targetFlags)
	{
		//IL_001d: Expected I, but got Obj
		//IL_003a: Expected Obj, but got I
		//IL_00d1: Expected Obj, but got I4
		//IL_058c: Expected Obj, but got I
		//IL_0067: Expected Obj, but got I
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Expected Obj, but got Unknown
		//IL_0124: Expected I, but got Obj
		//IL_0134: Expected Obj, but got I
		//IL_0552: Expected Obj, but got I
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Expected Obj, but got Unknown
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Expected Obj, but got Unknown
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Expected Obj, but got Unknown
		//IL_05e5: Expected Obj, but got I
		//IL_0161: Expected Obj, but got I
		//IL_016a: Unknown result type (might be due to invalid IL or missing references)
		//IL_016f: Expected Obj, but got Unknown
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Expected Obj, but got Unknown
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Expected Obj, but got Unknown
		//IL_05ab: Expected Obj, but got I
		//IL_01d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dd: Expected Obj, but got Unknown
		//IL_01e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ea: Expected Obj, but got Unknown
		//IL_01f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f8: Expected Obj, but got Unknown
		//IL_0249: Expected F4, but got I4
		//IL_017d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0182: Expected Obj, but got Unknown
		//IL_018b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0190: Expected Obj, but got Unknown
		//IL_02f1: Expected I, but got Obj
		//IL_0301: Expected Obj, but got I
		//IL_032e: Expected Obj, but got I
		//IL_0337: Unknown result type (might be due to invalid IL or missing references)
		//IL_033c: Expected Obj, but got Unknown
		//IL_03da: Expected I, but got Obj
		//IL_03ea: Expected Obj, but got I
		//IL_0634: Expected Obj, but got I
		//IL_03a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_03aa: Expected Obj, but got Unknown
		//IL_03b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b7: Expected Obj, but got Unknown
		//IL_03c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c5: Expected Obj, but got Unknown
		//IL_06c7: Expected Obj, but got I
		//IL_0417: Expected Obj, but got I
		//IL_0420: Unknown result type (might be due to invalid IL or missing references)
		//IL_0425: Expected Obj, but got Unknown
		//IL_034a: Unknown result type (might be due to invalid IL or missing references)
		//IL_034f: Expected Obj, but got Unknown
		//IL_0358: Unknown result type (might be due to invalid IL or missing references)
		//IL_035d: Expected Obj, but got Unknown
		//IL_068d: Expected Obj, but got I
		//IL_0497: Unknown result type (might be due to invalid IL or missing references)
		//IL_049c: Expected Obj, but got Unknown
		//IL_04a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a9: Expected Obj, but got Unknown
		//IL_04b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b7: Expected Obj, but got Unknown
		//IL_0433: Unknown result type (might be due to invalid IL or missing references)
		//IL_0438: Expected Obj, but got Unknown
		//IL_0441: Unknown result type (might be due to invalid IL or missing references)
		//IL_0446: Expected Obj, but got Unknown
		RaceManager instance = MonoSingleton<RaceManager>.get_Instance();
		IHorseRaceInfo ownerInfo = _ownerInfo;
		nint num = (nint)ownerInfo;
		IRaceView raceView = instance.<RaceView>k__BackingField;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v209 @ X8_v4 (Il2CppClass<Gallop.IHorseRaceInfo>)+12E]");
		object obj = 0;
		if (obj == null)
		{
			goto IL_00be;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v209 @ X8_v4 (Il2CppClass<Gallop.IHorseRaceInfo>)+B0]");
		object obj2 = 0;
		object obj3 = obj2 + 8;
		object obj5;
		while (true)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v312 @ X10_v27-8]");
			object obj4 = 0;
			if (obj4 == typeof(IHorseRaceInfo))
			{
				break;
			}
			obj--;
			obj5 = obj3 + 16;
			bool flag = (nint)obj != 1;
			obj3 = obj5;
			if (flag)
			{
				continue;
			}
			goto IL_00be;
		}
		object obj6 = obj3;
		object obj7 = obj6 + 1;
		object obj8 = num + obj7;
		object obj9 = obj8 + 312;
		string text = effectName;
		obj5 = obj3;
		goto IL_0574;
		IL_00be:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @46C9C04");
		text = (string)1;
		goto IL_0574;
		IL_0574:
		object obj10 = obj9;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v328 @ X0_v6+8]");
		object obj11 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: v202 @ X8_v6 (should have been resolved before IL gen)");
		nint num2 = (nint)raceView;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v332 @ X8_v7 (Il2CppClass<Gallop.IRaceView>)+12E]");
		object obj12 = 0;
		if (obj12 == null)
		{
			goto IL_01b8;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v332 @ X8_v7 (Il2CppClass<Gallop.IRaceView>)+B0]");
		object obj13 = 0;
		object obj14 = obj13 + 8;
		while (true)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v376 @ X10_v22-8]");
			object obj4 = 0;
			if (obj4 == typeof(IRaceView))
			{
				break;
			}
			obj12--;
			obj5 = obj14 + 16;
			bool flag2 = (nint)obj12 != 1;
			obj14 = obj5;
			if (flag2)
			{
				continue;
			}
			goto IL_01b8;
		}
		object obj15 = obj14;
		obj12 = obj15 + 19;
		object obj16 = num2 + obj12;
		object obj17 = obj16 + 312;
		obj5 = obj14;
		goto IL_05cd;
		IL_05cd:
		object obj18 = obj17;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v393 @ X0_v9+8]");
		RaceModelController raceModelController = (RaceModelController)0;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: v200 @ X8_v9 (should have been resolved before IL gen)");
		if (!string.IsNullOrEmpty(activateEffectName))
		{
			SkillEffectPlayer effectPlayerActivate = _effectPlayerActivate;
			RaceModelController owner = default;
			effectPlayerActivate.PlaySkillEffect(activateEffectName, owner, 0f, -1f);
			double num3 = -1.0;
			float num4 = 0f;
		}
		if (string.IsNullOrEmpty(effectName))
		{
			return;
		}
		RaceManager instance2 = MonoSingleton<RaceManager>.get_Instance();
		int horseNumber = instance2.GetHorseNumber();
		if (horseNumber < 1)
		{
			return;
		}
		int num5 = 0;
		object obj25 = default;
		object obj31 = default;
		SkillManager skillManager = default;
		RaceModelController model = default;
		do
		{
			int num6 = targetFlags >> num5;
			if ((num6 & 1) == 0)
			{
				goto IL_0506;
			}
			RaceManager instance3 = MonoSingleton<RaceManager>.get_Instance();
			IHorseRaceInfo horseInfo = instance3.GetHorseInfo(num5);
			nint num7 = (nint)raceView;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v479 @ X8_v14 (Il2CppClass<Gallop.IRaceView>)+12E]");
			object obj19 = 0;
			if (obj19 == null)
			{
				goto IL_0385;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v479 @ X8_v14 (Il2CppClass<Gallop.IRaceView>)+B0]");
			object obj20 = 0;
			object obj21 = obj20 + 8;
			while (true)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v522 @ X10_v17-8]");
				object obj4 = 0;
				if (obj4 == typeof(IRaceView))
				{
					break;
				}
				obj19--;
				obj5 = obj21 + 16;
				bool flag3 = (nint)obj19 != 1;
				obj21 = obj5;
				if (flag3)
				{
					continue;
				}
				goto IL_0385;
			}
			object obj22 = obj21;
			object obj23 = obj22 + 19;
			object obj24 = num7 + obj23;
			obj25 = obj24 + 312;
			obj5 = obj21;
			goto IL_0656;
			IL_0656:
			object obj26 = obj25;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v539 @ X0_v26+8]");
			int num8 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: v203 @ X8_v16 (should have been resolved before IL gen)");
			nint num9 = (nint)horseInfo;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v542 @ X8_v17 (Il2CppClass<Gallop.RaceModelController>)+12E]");
			obj12 = 0;
			if (obj12 == null)
			{
				goto IL_046e;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v542 @ X8_v17 (Il2CppClass<Gallop.RaceModelController>)+B0]");
			object obj27 = 0;
			object obj28 = obj27 + 8;
			while (true)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v585 @ X10_v12-8]");
				object obj4 = 0;
				if (obj4 == typeof(IHorseRaceInfo))
				{
					break;
				}
				obj12--;
				obj5 = obj28 + 16;
				bool flag4 = (nint)obj12 != 1;
				obj28 = obj5;
				if (flag4)
				{
					continue;
				}
				goto IL_046e;
			}
			object obj29 = obj28;
			obj12 = obj29 + 160;
			object obj30 = num9 + obj12;
			obj31 = obj30 + 312;
			obj5 = obj28;
			goto IL_06af;
			IL_046e:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @46C9C04");
			num8 = 160;
			goto IL_06af;
			IL_06af:
			object obj32 = obj31;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v601 @ X0_v29+8]");
			object obj33 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: v204 @ X8_v19 (should have been resolved before IL gen)");
			skillManager.PlaySkillEffect(effectName, 0.5f, model, 2f);
			double num3 = 2.0;
			float num4 = 0.5f;
			goto IL_0506;
			IL_0506:
			num5++;
			continue;
			IL_0385:
			Cpp2ILHelpers.NoteDecompilerIssue("Method not found @46C9C04");
			goto IL_0656;
		}
		while (num5 != horseNumber);
		return;
		IL_01b8:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @46C9C04");
		goto IL_05cd;
	}

	public void PlaySkillEffect(string effectName, float delayTime, RaceModelController model, float lifeTime)
	{
		SkillEffectPlayer effectPlayerSkill = _effectPlayerSkill;
		effectPlayerSkill.PlaySkillEffect(effectName, model, delayTime, lifeTime);
	}

	public void ClearDelayPlayEffect()
	{
		SkillEffectPlayer effectPlayerActivate = _effectPlayerActivate;
		effectPlayerActivate.ClearDelayPlay();
		SkillEffectPlayer effectPlayerSkill = _effectPlayerSkill;
		effectPlayerSkill.ClearDelayPlay();
	}

	public void StopEffect()
	{
		SkillEffectPlayer effectPlayerActivate = _effectPlayerActivate;
		effectPlayerActivate.Stop();
		SkillEffectPlayer effectPlayerSkill = _effectPlayerSkill;
		effectPlayerSkill.Stop();
	}

	public void PauseEffect()
	{
		SkillEffectPlayer effectPlayerActivate = _effectPlayerActivate;
		effectPlayerActivate.Pause();
		SkillEffectPlayer effectPlayerSkill = _effectPlayerSkill;
		effectPlayerSkill.Pause();
	}

	public void ResumeEffect()
	{
		SkillEffectPlayer effectPlayerActivate = _effectPlayerActivate;
		effectPlayerActivate.Resume();
		SkillEffectPlayer effectPlayerSkill = _effectPlayerSkill;
		effectPlayerSkill.Resume();
	}

	public void SetEffectSpeed(float speed)
	{
		SkillEffectPlayer effectPlayerActivate = _effectPlayerActivate;
		effectPlayerActivate.SetSpeed(speed);
		SkillEffectPlayer effectPlayerSkill = _effectPlayerSkill;
		effectPlayerSkill.SetSpeed(speed);
	}

	public void UpdateEffectVisible(bool isVisible)
	{
		SkillEffectPlayer effectPlayerActivate = _effectPlayerActivate;
		effectPlayerActivate.UpdateVisible(isVisible);
		SkillEffectPlayer effectPlayerSkill = _effectPlayerSkill;
		effectPlayerSkill.UpdateVisible(isVisible);
	}

	public void SetEffectInterlockOwnerUpdateInvisible(bool isInterlockOwnerUpdateInvisible)
	{
		SkillEffectPlayer effectPlayerActivate = _effectPlayerActivate;
		effectPlayerActivate.SetInterlockOwnerUpdateInvisible(isInterlockOwnerUpdateInvisible);
		SkillEffectPlayer effectPlayerSkill = _effectPlayerSkill;
		effectPlayerSkill.SetInterlockOwnerUpdateInvisible(isInterlockOwnerUpdateInvisible);
	}

	public void PlaySkillSE(string activateCueName, string mainCueName)
	{
		if (!string.IsNullOrEmpty(activateCueName))
		{
			SkillSEPlayer sePlayerActivate = _sePlayerActivate;
			sePlayerActivate.Play(activateCueName, 0f, null, SEPriority.MessagePlate);
		}
		if (!string.IsNullOrEmpty(mainCueName))
		{
			SkillSEPlayer sePlayerMain = _sePlayerMain;
			SkillEffectPlayer effectPlayerSkill = _effectPlayerSkill;
			sePlayerMain.Play(mainCueName, 0.5f, effectPlayerSkill, SEPriority.Skill);
		}
	}

	public void StopSE()
	{
		SkillSEPlayer sePlayerActivate = _sePlayerActivate;
		sePlayerActivate.OnStop();
		sePlayerActivate._effectPlayer = null;
		SkillSEPlayer sePlayerMain = _sePlayerMain;
		sePlayerMain.OnStop();
		sePlayerMain._effectPlayer = null;
	}
}

namespace Gallop;

public class SkillViewNull : ISkillView
{
	public void Update(float deltaTime)
	{
	}

	public void InitSkillEffect(ISkillEffectPool effectPool)
	{
	}

	public void InitSkillSE()
	{
	}

	public void PlaySkillEffect(string activateEffectName, string effectName, int targetFlags)
	{
	}

	public void PlaySkillEffect(string effectName, float delayTime, RaceModelController model, float lifeTime)
	{
	}

	public void ClearDelayPlayEffect()
	{
	}

	public void StopEffect()
	{
	}

	public void PauseEffect()
	{
	}

	public void ResumeEffect()
	{
	}

	public void SetEffectSpeed(float speed)
	{
	}

	public void UpdateEffectVisible(bool isVisible)
	{
	}

	public void SetEffectInterlockOwnerUpdateInvisible(bool isInterlockOwnerUpdateInvisible)
	{
	}

	public void PlaySkillSE(string activateCueName, string mainCueName)
	{
	}

	public void StopSE()
	{
	}
}

namespace Gallop;

public class AroundHorse
{
	public IHorseRaceInfo info;

	public float distanceGap;

	public float distanceGapAbs;

	public float laneGap;

	public float laneGapAbs;

	public bool isBack;

	public float speedGap;

	public float speedGapAbs;

	public float CompeteFightCandidateContinueTime;
}

using System;
using System.IO;
using System.IO.Compression;
using Cpp2ILInjected;

namespace Gallop;

public abstract class CompressUtil
{
	public static byte[] Compress(byte[] unCompressed)
	{
		//IL_002a: Expected I, but got Obj
		//IL_0044: Expected Obj, but got I
		//IL_0054: Expected Obj, but got I
		//IL_0066: Expected I, but got Obj
		//IL_0076: Expected Obj, but got I
		//IL_0086: Expected Obj, but got I
		//IL_009d: Expected I, but got Obj
		//IL_00ad: Expected Obj, but got I
		//IL_00bd: Expected Obj, but got I
		//IL_0961: Expected I, but got Obj
		//IL_0971: Expected Obj, but got I
		//IL_0899: Expected I, but got Obj
		//IL_08a9: Expected Obj, but got I
		//IL_00fe: Expected Obj, but got I
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Expected Obj, but got Unknown
		//IL_086f: Expected Obj, but got I
		//IL_018b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0190: Expected Obj, but got Unknown
		//IL_0199: Unknown result type (might be due to invalid IL or missing references)
		//IL_019e: Expected Obj, but got Unknown
		//IL_01bc: Expected Obj, but got I4
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Expected Obj, but got Unknown
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Expected Obj, but got Unknown
		//IL_01c9: Expected I, but got Obj
		//IL_01d9: Expected Obj, but got I
		//IL_091a: Expected I, but got Obj
		//IL_092a: Expected Obj, but got I
		//IL_0206: Expected Obj, but got I
		//IL_020f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0214: Expected Obj, but got Unknown
		//IL_08f0: Expected Obj, but got I
		//IL_0293: Unknown result type (might be due to invalid IL or missing references)
		//IL_0298: Expected Obj, but got Unknown
		//IL_02a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a6: Expected Obj, but got Unknown
		//IL_0222: Unknown result type (might be due to invalid IL or missing references)
		//IL_0227: Expected Obj, but got Unknown
		//IL_0230: Unknown result type (might be due to invalid IL or missing references)
		//IL_0235: Expected Obj, but got Unknown
		MemoryStream memoryStream = new MemoryStream();
		GZipStream gZipStream = new GZipStream(memoryStream, CompressionMode.Compress);
		gZipStream..ctor(memoryStream, CompressionMode.Compress);
		nint num = (nint)gZipStream;
		int num2 = unCompressed.Length;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v132 @ X8_v30 (Il2CppClass<System.IO.Compression.GZipStream>)+378]");
		object obj = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v132 @ X8_v30 (Il2CppClass<System.IO.Compression.GZipStream>)+380]");
		object obj2 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: v134 @ X9_v36 (should have been resolved before IL gen)");
		nint num3 = (nint)gZipStream;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v140 @ X8_v31 (Il2CppClass<System.IO.Compression.GZipStream>)+270]");
		Stream stream = (Stream)0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v140 @ X8_v31 (Il2CppClass<System.IO.Compression.GZipStream>)+268]");
		object obj3 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: v142 @ X9_v37 (should have been resolved before IL gen)");
		nint num4 = (nint)memoryStream;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v172 @ X8_v32 (Il2CppClass<System.IO.MemoryStream>)+3E0]");
		object obj4 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v172 @ X8_v32 (Il2CppClass<System.IO.MemoryStream>)+3D8]");
		object obj5 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: v174 @ X9_v38 (should have been resolved before IL gen)");
		int num5 = 0;
		int num6 = 0;
		GZipStream gZipStream2 = gZipStream;
		int num8 = default;
		int num7 = num8;
		nint num9 = (nint)gZipStream2;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v255 @ X8_v11 (Il2CppClass<System.IO.Compression.GZipStream>)+12E]");
		object obj6 = 0;
		if (obj6 == null)
		{
			goto IL_0155;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v255 @ X8_v11 (Il2CppClass<System.IO.Compression.GZipStream>)+B0]");
		object obj7 = 0;
		object obj8 = obj7 + 8;
		object obj10;
		while (true)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v340 @ X10_v15-8]");
			object obj9 = 0;
			if (obj9 == typeof(IDisposable))
			{
				break;
			}
			obj6--;
			obj10 = obj8 + 16;
			bool flag = (nint)obj6 != 1;
			obj8 = obj10;
			if (flag)
			{
				continue;
			}
			goto IL_0155;
		}
		obj6 = obj8;
		object obj11 = obj6 << 4;
		object obj12 = num9 + obj11;
		object obj13 = obj12 + 312;
		obj10 = obj8;
		goto IL_0891;
		IL_0891:
		nint num10 = (nint)obj13;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v371 @ X0_v19+8]");
		Stream stream2 = (Stream)0;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: v201 @ X8_v27 (Il2CppClass<System.IO.Compression.GZipStream>) (should have been resolved before IL gen)");
		int num11;
		byte[] result;
		object obj17 = default;
		if (num6 == 0)
		{
			num11 = 0;
			result = (byte[])num7;
			if (memoryStream == null)
			{
				goto IL_08b8;
			}
			nint num12 = (nint)memoryStream;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v536 @ X8_v5 (Il2CppClass<System.IO.MemoryStream>)+12E]");
			obj6 = 0;
			if (obj6 == null)
			{
				goto IL_025d;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v536 @ X8_v5 (Il2CppClass<System.IO.MemoryStream>)+B0]");
			object obj14 = 0;
			object obj15 = obj14 + 8;
			while (true)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v621 @ X10_v7-8]");
				object obj9 = 0;
				if (obj9 == typeof(IDisposable))
				{
					break;
				}
				obj6--;
				obj10 = obj15 + 16;
				bool flag2 = (nint)obj6 != 1;
				obj15 = obj10;
				if (flag2)
				{
					continue;
				}
				goto IL_025d;
			}
			obj6 = obj15;
			obj11 = obj6 << 4;
			object obj16 = num12 + obj11;
			obj17 = obj16 + 312;
			obj10 = obj15;
			goto IL_0912;
		}
		throw new OutOfMemoryException();
		IL_025d:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @46C9C04");
		num5 = 0;
		goto IL_0912;
		IL_0912:
		num10 = (nint)obj17;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v707 @ X0_v11+8]");
		stream2 = (Stream)0;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: v201 @ X8_v27 (Il2CppClass<System.IO.Compression.GZipStream>) (should have been resolved before IL gen)");
		goto IL_08b8;
		IL_08b8:
		if (num11 == 0)
		{
			return result;
		}
		throw new OutOfMemoryException();
		IL_0155:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @46C9C04");
		num5 = 0;
		goto IL_0891;
	}

	public static byte[] UnCompress(byte[] compressed)
	{
		//IL_004b: Expected I, but got Obj
		//IL_0065: Expected Obj, but got I
		//IL_0075: Expected Obj, but got I
		//IL_00e8: Expected I, but got Obj
		//IL_00f8: Expected Obj, but got I
		//IL_0108: Expected Obj, but got I
		//IL_016a: Expected I, but got Obj
		//IL_1150: Expected I, but got Obj
		//IL_1160: Expected Obj, but got I
		//IL_00ac: Expected I, but got Obj
		//IL_00bc: Expected Obj, but got I
		//IL_00cc: Expected Obj, but got I
		//IL_0f4b: Expected I, but got Obj
		//IL_0f5b: Expected Obj, but got I
		//IL_0187: Expected Obj, but got I
		//IL_0190: Unknown result type (might be due to invalid IL or missing references)
		//IL_0195: Expected Obj, but got Unknown
		//IL_0f21: Expected Obj, but got I
		//IL_0214: Unknown result type (might be due to invalid IL or missing references)
		//IL_0219: Expected Obj, but got Unknown
		//IL_0222: Unknown result type (might be due to invalid IL or missing references)
		//IL_0227: Expected Obj, but got Unknown
		//IL_01a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a8: Expected Obj, but got Unknown
		//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b6: Expected Obj, but got Unknown
		//IL_131f: Expected I4, but got Obj
		//IL_0f8c: Expected Obj, but got I4
		//IL_04a2: Expected Obj, but got I4
		//IL_024a: Expected I, but got Obj
		//IL_025a: Expected Obj, but got I
		//IL_0345: Expected Obj, but got I4
		//IL_0fd4: Expected I, but got Obj
		//IL_0287: Expected Obj, but got I
		//IL_0290: Unknown result type (might be due to invalid IL or missing references)
		//IL_0295: Expected Obj, but got Unknown
		//IL_102e: Expected I4, but got Obj
		//IL_1044: Expected I, but got Obj
		//IL_0faa: Expected Obj, but got I
		//IL_0352: Expected I, but got Obj
		//IL_0362: Expected Obj, but got I
		//IL_0314: Unknown result type (might be due to invalid IL or missing references)
		//IL_0319: Expected Obj, but got Unknown
		//IL_0322: Unknown result type (might be due to invalid IL or missing references)
		//IL_0327: Expected Obj, but got Unknown
		//IL_02a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a8: Expected Obj, but got Unknown
		//IL_02b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b6: Expected Obj, but got Unknown
		//IL_108c: Expected I, but got Obj
		//IL_038f: Expected Obj, but got I
		//IL_0398: Unknown result type (might be due to invalid IL or missing references)
		//IL_039d: Expected Obj, but got Unknown
		//IL_1062: Expected Obj, but got I
		//IL_041c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0421: Expected Obj, but got Unknown
		//IL_042a: Unknown result type (might be due to invalid IL or missing references)
		//IL_042f: Expected Obj, but got Unknown
		//IL_03ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b0: Expected Obj, but got Unknown
		//IL_03b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_03be: Expected Obj, but got Unknown
		MemoryStream memoryStream = new MemoryStream(compressed);
		GZipStream gZipStream = new GZipStream(memoryStream, CompressionMode.Decompress);
		gZipStream..ctor(memoryStream, CompressionMode.Decompress);
		MemoryStream memoryStream2 = new MemoryStream();
		byte[] array = new byte[1024];
		nint num;
		object obj;
		object obj2;
		int num3 = default;
		while (true)
		{
			num = (nint)gZipStream;
			int num2 = array.Length;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v144 @ X8_v46 (Il2CppClass<System.IO.Compression.GZipStream>)+348]");
			obj = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v144 @ X8_v46 (Il2CppClass<System.IO.Compression.GZipStream>)+350]");
			obj2 = 0;
			Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: v127 @ X9_v54 (should have been resolved before IL gen)");
			if (num3 > 0)
			{
				nint num4 = (nint)memoryStream2;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v183 @ X8_v50 (Il2CppClass<System.IO.MemoryStream>)+378]");
				object obj3 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v183 @ X8_v50 (Il2CppClass<System.IO.MemoryStream>)+380]");
				object obj4 = 0;
				Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: v171 @ X9_v58 (should have been resolved before IL gen)");
				continue;
			}
			break;
		}
		nint num5 = (nint)memoryStream2;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v279 @ X8_v49 (Il2CppClass<System.IO.MemoryStream>)+3E0]");
		object obj5 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v279 @ X8_v49 (Il2CppClass<System.IO.MemoryStream>)+3D8]");
		object obj6 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: v281 @ X9_v57 (should have been resolved before IL gen)");
		object obj8 = default;
		object obj7 = obj8;
		object obj10 = default;
		object obj9 = obj10;
		object obj12 = default;
		object obj11 = obj12;
		int num6 = 0;
		object obj13 = obj2;
		MemoryStream memoryStream3 = memoryStream2;
		int num7 = num3;
		int num8 = 0;
		GZipStream gZipStream2 = gZipStream;
		nint num9 = (nint)typeof(GZipStream);
		int num11 = default;
		int num10 = num11;
		nint num12 = (nint)memoryStream3;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v435 @ X8_v19 (Il2CppClass<System.IO.MemoryStream>)+12E]");
		object obj14 = 0;
		if (obj14 == null)
		{
			goto IL_01de;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v435 @ X8_v19 (Il2CppClass<System.IO.MemoryStream>)+B0]");
		object obj15 = 0;
		object obj16 = obj15 + 8;
		while (true)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v470 @ X10_v23-8]");
			obj7 = 0;
			if (obj7 == typeof(IDisposable))
			{
				break;
			}
			obj14--;
			obj11 = obj16 + 16;
			bool flag = (nint)obj14 != 1;
			obj16 = obj11;
			if (flag)
			{
				continue;
			}
			goto IL_01de;
		}
		obj14 = obj16;
		obj9 = obj14 << 4;
		object obj17 = num12 + obj9;
		object obj18 = obj17 + 312;
		obj11 = obj16;
		goto IL_0f43;
		IL_03e6:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @46C9C04");
		num8 = 0;
		goto IL_1084;
		IL_0ff3:
		int num13;
		bool flag2 = num13 == 0;
		bool flag3 = !flag2;
		memoryStream3 = memoryStream2;
		num7 = num3;
		num8 = 0;
		int num14 = (int)array;
		gZipStream2 = gZipStream;
		num9 = (nint)typeof(GZipStream);
		byte[] result;
		if (!flag3)
		{
			return result;
		}
		obj7 = obj8;
		obj9 = obj10;
		obj11 = obj12;
		obj13 = obj2;
		obj14 = obj;
		nint num15 = num;
		throw new OutOfMemoryException();
		IL_02de:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @46C9C04");
		num8 = 0;
		goto IL_0fcc;
		IL_0fcc:
		object obj19 = default;
		num15 = (nint)obj19;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1044 @ X0_v21+8]");
		num14 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: v561 @ X8_v26 (Il2CppClass<System.IO.Compression.GZipStream>) (should have been resolved before IL gen)");
		goto IL_0f6a;
		IL_0f6a:
		int num16;
		bool flag4 = num16 == 0;
		bool flag5 = !flag4;
		memoryStream3 = (MemoryStream)num16;
		object obj23 = default;
		if (!flag5)
		{
			num13 = 0;
			result = (byte[])num10;
			if (memoryStream == null)
			{
				goto IL_0ff3;
			}
			nint num17 = (nint)memoryStream;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1047 @ X8_v7 (Il2CppClass<System.IO.MemoryStream>)+12E]");
			obj14 = 0;
			if (obj14 == null)
			{
				goto IL_03e6;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1047 @ X8_v7 (Il2CppClass<System.IO.MemoryStream>)+B0]");
			object obj20 = 0;
			object obj21 = obj20 + 8;
			while (true)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1126 @ X10_v7-8]");
				obj7 = 0;
				if (obj7 == typeof(IDisposable))
				{
					break;
				}
				obj14--;
				obj11 = obj21 + 16;
				bool flag6 = (nint)obj14 != 1;
				obj21 = obj11;
				if (flag6)
				{
					continue;
				}
				goto IL_03e6;
			}
			obj14 = obj21;
			obj9 = obj14 << 4;
			object obj22 = num17 + obj9;
			obj23 = obj22 + 312;
			obj11 = obj21;
			goto IL_1084;
		}
		byte[] array2 = (byte[])num14;
		throw new OutOfMemoryException();
		IL_1084:
		num15 = (nint)obj23;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1151 @ X0_v13+8]");
		num14 = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: v561 @ X8_v26 (Il2CppClass<System.IO.Compression.GZipStream>) (should have been resolved before IL gen)");
		goto IL_0ff3;
		IL_01de:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @46C9C04");
		num8 = 0;
		goto IL_0f43;
		IL_0f43:
		num15 = (nint)obj18;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v514 @ X0_v29+8]");
		array2 = (byte[])0;
		Cpp2ILHelpers.NoteDecompilerIssue("Indirect call: v561 @ X8_v26 (Il2CppClass<System.IO.Compression.GZipStream>) (should have been resolved before IL gen)");
		if (num6 == 0)
		{
			num16 = 0;
			bool flag7 = gZipStream2 == null;
			num14 = (int)array2;
			if (flag7)
			{
				goto IL_0f6a;
			}
			nint num18 = (nint)gZipStream2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v753 @ X8_v13 (Il2CppClass<System.IO.Compression.GZipStream>)+12E]");
			obj14 = 0;
			if (obj14 == null)
			{
				goto IL_02de;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v753 @ X8_v13 (Il2CppClass<System.IO.Compression.GZipStream>)+B0]");
			object obj24 = 0;
			object obj25 = obj24 + 8;
			while (true)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v952 @ X10_v15-8]");
				obj7 = 0;
				if (obj7 == typeof(IDisposable))
				{
					break;
				}
				obj14--;
				obj11 = obj25 + 16;
				bool flag8 = (nint)obj14 != 1;
				obj25 = obj11;
				if (flag8)
				{
					continue;
				}
				goto IL_02de;
			}
			obj14 = obj25;
			obj9 = obj14 << 4;
			object obj26 = num18 + obj9;
			obj19 = obj26 + 312;
			obj11 = obj25;
			goto IL_0fcc;
		}
		throw new OutOfMemoryException();
	}
}

using System.Numerics;
using System.Runtime.CompilerServices;
using Cpp2ILInjected;
using UnityEngine;

public struct Key
{
	public float[] valueX;

	public float[] valueY;

	public float[] valueZ;

	public UnityEngine.Quaternion[] rotation;

	private UnityEngine.Quaternion[] _rotationTmp;

	[SpecialName]
	public UnityEngine.Quaternion[] get_Rotation()
	{
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Expected I4, but got Unknown
		//IL_00a5: Expected F4, but got I
		//IL_00b5: Expected F4, but got I
		//IL_00c5: Expected F4, but got I
		//IL_00d5: Expected F4, but got I
		//IL_0132: Expected VT, but got I4
		Key key = default;
		UnityEngine.Quaternion[] rotationTmp = key._rotationTmp;
		bool flag = rotationTmp == null;
		UnityEngine.Quaternion[] result = rotationTmp;
		if (flag)
		{
			UnityEngine.Quaternion[] array = key.rotation;
			int num = array.Length;
			UnityEngine.Quaternion[] rotationTmp2 = (UnityEngine.Quaternion[])(object)new System.Numerics.Quaternion[num];
			UnityEngine.Quaternion[] array2 = key.rotation;
			key._rotationTmp = rotationTmp2;
			System.Numerics.Quaternion quaternion = default;
			quaternion.X = quaternion.X;
			int num2 = 0;
			int num3 = 0;
			UnityEngine.Quaternion[] array3 = array2;
			while (true)
			{
				int num4 = array3.Length;
				UnityEngine.Quaternion[] rotationTmp3 = key._rotationTmp;
				bool flag2 = num3 >= num4;
				result = rotationTmp3;
				if (flag2)
				{
					break;
				}
				int num5 = array3 + num2;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v220 @ X8_v8 (System.Int32)+20]");
				float x = 0f;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v220 @ X8_v8 (System.Int32)+24]");
				float y = 0f;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v220 @ X8_v8 (System.Int32)+28]");
				float z = 0f;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v220 @ X8_v8 (System.Int32)+2C]");
				float w = 0f;
				quaternion = default;
				quaternion = new System.Numerics.Quaternion(x, y, z, w);
				num3++;
				num2 += 16;
				rotationTmp3[num3] = (UnityEngine.Quaternion)0;
				UnityEngine.Quaternion[] array4 = key.rotation;
				quaternion.X = 0f;
				array3 = array4;
			}
		}
		return result;
	}

	[SpecialName]
	public int get_RotationLength()
	{
		Key key = default;
		UnityEngine.Quaternion[] array = key.rotation;
		return array.Length;
	}

	public unsafe UnityEngine.Quaternion GetRotation(int index)
	{
		//IL_0012: Expected I4, but got I8
		//IL_00b3: Expected VT, but got Ref
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Expected I4, but got Unknown
		//IL_00da: Expected F4, but got I
		//IL_00ea: Expected F4, but got I
		//IL_00fa: Expected F4, but got I
		//IL_010a: Expected F4, but got I
		//IL_012b: Expected VT, but got Ref
		//IL_00a9: Expected VT, but got Ref
		if ((int)(index & 0x80000000L) == 0)
		{
			Key key = default;
			UnityEngine.Quaternion[] array = key.rotation;
			int num = array.Length;
			if (num > index)
			{
				UnityEngine.Quaternion[] rotationTmp = key._rotationTmp;
				if (rotationTmp != null)
				{
					return (UnityEngine.Quaternion)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this);
				}
				int num2 = array + index;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v114 @ X8_v5 (System.Int32)+20]");
				float x = 0f;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v114 @ X8_v5 (System.Int32)+24]");
				float y = 0f;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v114 @ X8_v5 (System.Int32)+28]");
				float z = 0f;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v114 @ X8_v5 (System.Int32)+2C]");
				float w = 0f;
				System.Numerics.Quaternion quaternion = new System.Numerics.Quaternion(x, y, z, w);
				return (UnityEngine.Quaternion)(&quaternion);
			}
		}
		return (UnityEngine.Quaternion)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this);
	}
}

using System.Numerics;
using Cpp2ILInjected;
using StandaloneSimulator;
using UnityEngine;

namespace Gallop;

public class CourseLaneAnim : ScriptableObject
{
	public const float LANE_FRAME_NUM = 1000f;

	public float length;

	public int Distance;

	public Key key;

	private unsafe static System.Numerics.Quaternion GetRotation(Key key, float frame)
	{
		//IL_0016: Invalid comparison between F4 and I4
		//IL_003a: Expected F4, but got I8
		//IL_006c: Invalid comparison between I4 and F4
		//IL_00ee: Expected Ref, but got VT
		//IL_009f: Expected I4, but got F4
		//IL_009f: Expected Ref, but got VT
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Expected I4, but got Unknown
		//IL_00be: Expected Ref, but got VT
		//IL_00d8: Expected VT, but got F4
		//IL_00d8: Expected VT, but got F4
		UnityEngine.Quaternion[] rotation = key.rotation;
		float num = ((frame != 2.139095E+09f) ? frame : 2.1474836E+09f);
		int num2 = rotation.Length;
		int num3 = num2 - 1;
		if ((float)num3 > num)
		{
			float amount = frame - num;
			UnityEngine.Quaternion rotation2 = ((Key*)key)->GetRotation((int)num);
			int index = (int)(num + 1);
			UnityEngine.Quaternion rotation3 = ((Key*)key)->GetRotation(index);
			return (System.Numerics.Quaternion)System.Numerics.Quaternion.Lerp((UnityEngine.Quaternion)frame, (UnityEngine.Quaternion)frame, amount);
		}
		return (System.Numerics.Quaternion)((Key*)key)->GetRotation(num3);
	}

	private unsafe static System.Numerics.Vector3 GetPosition(Key key, float frame)
	{
		//IL_0404: Invalid comparison between F4 and I4
		//IL_0428: Unknown result type (might be due to invalid IL or missing references)
		//IL_042d: Expected Obj, but got Unknown
		//IL_0012: Expected F4, but got I8
		//IL_0468: Expected VT, but got Obj
		//IL_0048: Invalid comparison between F4 and I4
		//IL_0083: Invalid comparison between F4 and I4
		//IL_0103: Invalid comparison between I4 and F4
		//IL_00d6: Invalid comparison between F4 and I4
		//IL_018c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0191: Expected I4, but got Unknown
		//IL_01a1: Expected F4, but got I
		//IL_0326: Expected F4, but got I4
		//IL_01fc: Expected F4, but got I4
		//IL_0341: Unknown result type (might be due to invalid IL or missing references)
		//IL_0346: Expected I4, but got Unknown
		//IL_0356: Expected F4, but got I
		//IL_0373: Expected VT, but got Ref
		//IL_01d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01de: Expected I4, but got Unknown
		//IL_01ee: Expected F4, but got I
		//IL_027a: Expected Obj, but got F4
		//IL_02be: Expected F4, but got I
		//IL_0381: Expected F4, but got I4
		//IL_02fb: Expected Obj, but got F4
		//IL_0318: Expected F4, but got I
		//IL_0399: Expected Obj, but got F4
		//IL_03b6: Expected F4, but got I
		float num = ((frame != 2.139095E+09f) ? frame : 2.1474836E+09f);
		object obj = num & 0x80000000L;
		if (obj == null)
		{
			float[] valueX = key.valueX;
			int num2 = valueX.Length;
			if (num < (float)num2)
			{
				float[] valueZ = key.valueZ;
				int num3 = valueZ.Length;
				if (num < (float)num3)
				{
					float[] valueY = key.valueY;
					if (valueY != null)
					{
						int num4 = valueY.Length;
						if (!(num < (float)num4))
						{
							goto IL_045a;
						}
					}
					int num5 = num2 - 1;
					if ((float)num5 > num)
					{
						float x = valueX[num];
						float y = ((valueY == null) ? 0f : valueY[num]);
						float z = valueZ[num];
						System.Numerics.Vector3 vector = default;
						vector.Z = 0f;
						vector.X = 0f;
						vector = new System.Numerics.Vector3(x, y, z);
						float[] valueX2 = key.valueX;
						float num6 = num + 1f;
						object obj2 = num6 << 2;
						object obj3 = (object)valueX2 + obj2;
						float[] valueY2 = key.valueY;
						float x2 = vector.X;
						float y2 = vector.Y;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v483 @ X10_v13+20]");
						float x3 = 0f;
						float z2 = vector.Z;
						float y3;
						if (valueY2 != null)
						{
							object obj4 = num6 << 2;
							object obj5 = (object)valueY2 + obj4;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v488 @ X9_v12+20]");
							y3 = 0f;
						}
						else
						{
							y3 = 0f;
						}
						float[] valueZ2 = key.valueZ;
						object obj6 = num6 << 2;
						object obj7 = (object)valueZ2 + obj6;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v380 @ X8_v17+20]");
						float z3 = 0f;
						float num7 = frame - num;
						float y4 = new System.Numerics.Vector3(x3, y3, z3).Y;
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @8E0AB4C");
						System.Numerics.Vector3 result = default;
						return result;
					}
					int num8 = num5 << 2;
					int num9 = valueX + num8;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v452 @ X10_v6 (System.Int32)+20]");
					float x4 = 0f;
					float y5;
					if (valueY != null)
					{
						int num10 = num5 << 2;
						int num11 = valueY + num10;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v470 @ X10_v9 (System.Int32)+20]");
						y5 = 0f;
					}
					else
					{
						y5 = 0f;
					}
					int num12 = num5 << 2;
					int num13 = valueZ + num12;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v379 @ X8_v13 (System.Int32)+20]");
					float z4 = 0f;
					System.Numerics.Vector3 vector2 = new System.Numerics.Vector3(x4, y5, z4);
					return (System.Numerics.Vector3)(&vector2);
				}
			}
		}
		goto IL_045a;
		IL_045a:
		return (System.Numerics.Vector3)typeof(RaceUtilMath);
	}

	public unsafe void Sample(out UnityEngine.Vector3 position, out UnityEngine.Quaternion rotation, float time)
	{
		//IL_0017: Expected VT, but got Ref
		//IL_002b: Expected F4, but got I
		//IL_0038: Expected VT, but got Ref
		//IL_005b: Expected F4, but got VT
		Key key = this.key;
		object obj = default;
		System.Numerics.Vector3 position2 = GetPosition((Key)(&obj), time);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ X0 (Gallop.CourseLaneAnim)+30]");
		float y = 0f;
		object obj2 = default;
		System.Numerics.Quaternion rotation2 = GetRotation((Key)(&obj2), time);
		position.x = time;
		position.y = (float)key;
		float z = default;
		position.z = z;
		rotation.x = time;
		rotation.y = y;
		rotation.z = z;
		float w = default;
		rotation.w = w;
	}

	public unsafe void Sample(out System.Numerics.Vector3 position, out System.Numerics.Quaternion rotation, float time)
	{
		//IL_0017: Expected VT, but got Ref
		//IL_0035: Expected F4, but got VT
		//IL_0052: Expected F4, but got I
		//IL_005f: Expected VT, but got Ref
		Key key = this.key;
		object obj = default;
		System.Numerics.Vector3 position2 = GetPosition((Key)(&obj), time);
		position.X = time;
		position.Y = (float)key;
		float z = default;
		position.Z = z;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ X0 (Gallop.CourseLaneAnim)+30]");
		float y = 0f;
		object obj2 = default;
		System.Numerics.Quaternion rotation2 = GetRotation((Key)(&obj2), time);
		rotation.X = time;
		rotation.Y = y;
		rotation.Z = z;
		float w = default;
		rotation.W = w;
	}

	public float Distance2Time(float distance)
	{
		int distance2 = Distance;
		float num = distance / (float)distance2;
		return num * 1.1488461E+09f;
	}
}

namespace Gallop;

public class CourseSetInfoShared
{
	public int race_id;

	public int course_set;
}

