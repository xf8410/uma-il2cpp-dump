# rt54 反编译 issue 基线（自动生成）

- 反编译 .cs 文件数：1
- issue 总数：**228**
- 涉及方法数：50

## 按消息种类

| 消息 | 次数 |
|---|---|
| `Method not found @46E5B70` | 10 |
| `Method not found @46E5A50` | 10 |
| `Method not found @46C9C04` | 10 |
| `Unmanaged memory load: [this @ X0 (Gallop.ReceViewLegendReplay)+28]` | 8 |
| `Method not found @46E5B74` | 8 |
| `Indirect jump: v51 @ X10_v2 (System.Int32) (should have been resolved before IL gen)` | 7 |
| `Unmanaged memory load: [v47 @ X9_v2 (System.Int32)+v34 @ X8_v3]` | 5 |
| `Method not found @4257A50` | 4 |
| `Unmanaged memory load: [this @ X0 (Gallop.ReceViewLegendReplay)+D0]` | 3 |
| `Not implemented instruction: \"Instruction EXT not yet implemented.\"` | 3 |
| `Unmanaged memory load: [v170 @ X0_v13 (System.Object)+18]` | 2 |
| `Unmanaged memory load: [this @ X0 (Gallop.CourseLaneAnim)+30]` | 2 |
| `Unmanaged memory load: [response @ X2 (CommonResponse)+30]` | 2 |
| `Unmanaged memory load: [response @ X2 (CommonResponse)+38]` | 2 |
| `Unmanaged memory load: [v58 @ X19_v2 (Gallop.RaceViewStoryReplay)+19C]` | 1 |
| `Unmanaged memory load: [v58 @ X19_v2 (Gallop.RaceViewStoryReplay)+198]` | 1 |
| `Unmanaged memory load: [v58 @ X19_v2 (Gallop.RaceViewStoryReplay)+194]` | 1 |
| `Unmanaged memory load: [v993 @ X8_v37 (Il2CppClass<Gallop.RaceModelController[]>)+40]` | 1 |
| `Unmanaged memory load: [v689 @ X8_v19 (Gallop.RaceModelController)+A8]` | 1 |
| `Unmanaged memory load: [v79 @ X0_v6 (Parameter&)+10]` | 1 |
| `Unmanaged memory load: [v425 @ X21_v13 (System.Object)+5C8]` | 1 |
| `Unmanaged memory load: [v425 @ X21_v13 (System.Object)+7E3]` | 1 |
| `Unmanaged memory load: [v755 @ X8_v34 (Il2CppClass<System.Object>)+678]` | 1 |
| `Unmanaged memory load: [v755 @ X8_v34 (Il2CppClass<System.Object>)+680]` | 1 |
| `Indirect call: v741 @ X9_v20 (should have been resolved before IL gen)` | 1 |
| `Unmanaged memory load: [v426 @ X21_v12 (System.Object)+5C8]` | 1 |
| `Unmanaged memory load: [v426 @ X21_v12 (System.Object)+7E3]` | 1 |
| `Unmanaged memory load: [v811 @ X8_v25 (Il2CppClass<System.Object>)+678]` | 1 |
| `Unmanaged memory load: [v811 @ X8_v25 (Il2CppClass<System.Object>)+680]` | 1 |
| `Indirect call: v797 @ X9_v17 (should have been resolved before IL gen)` | 1 |
| `Unmanaged memory load: [v18 @ X8_v1 (Il2CppClass<Gallop.RaceViewStoryReplay>)+6B8]` | 1 |
| `Unmanaged memory load: [v18 @ X8_v1 (Il2CppClass<Gallop.RaceViewStoryReplay>)+6C0]` | 1 |
| `Indirect jump: v20 @ X3_v1 (should have been resolved before IL gen)` | 1 |
| `Unmanaged memory load: [v247 @ X9_v4 (Il2CppClass<Gallop.RaceManager>)+130]` | 1 |
| `Unmanaged memory load: [v248 @ X8_v10 (Il2CppClass<Gallop.RaceManagerStoryReplay>)+130]` | 1 |
| `Unmanaged memory load: [v247 @ X9_v4 (Il2CppClass<Gallop.RaceManager>)+C8]` | 1 |
| `Unmanaged memory load: [v349 @ X9_v6-8]` | 1 |
| `Unmanaged memory load: [v73 @ X0_v5 (Gallop.RaceManager)+224]` | 1 |
| `Unmanaged memory load: [v432 @ X8_v19 (Il2CppClass<System.Object>)+838]` | 1 |
| `Unmanaged memory load: [v432 @ X8_v19 (Il2CppClass<System.Object>)+840]` | 1 |
| `Indirect call: v434 @ X9_v12 (should have been resolved before IL gen)` | 1 |
| `Unmanaged memory load: [v446 @ X8_v23 (Il2CppClass<System.Object>)+188]` | 1 |
| `Unmanaged memory load: [v446 @ X8_v23 (Il2CppClass<System.Object>)+190]` | 1 |
| `Indirect call: v448 @ X9_v13 (should have been resolved before IL gen)` | 1 |
| `Unmanaged memory load: [v453 @ X8_v30 (Il2CppClass<System.Object>)+198]` | 1 |
| `Unmanaged memory load: [v453 @ X8_v30 (Il2CppClass<System.Object>)+1A0]` | 1 |
| `Indirect call: v457 @ X9_v15 (should have been resolved before IL gen)` | 1 |
| `Unmanaged memory load: [v38 @ X8_v3 (Il2CppClass<Gallop.RaceManager>)+B18]` | 1 |
| `Unmanaged memory load: [v38 @ X8_v3 (Il2CppClass<Gallop.RaceManager>)+B20]` | 1 |
| `Indirect jump: v41 @ X2_v1 (should have been resolved before IL gen)` | 1 |
| `Unmanaged memory load: [v64 @ X9_v2 (System.Int32)+v50 @ X8_v3 (System.Int32)]` | 1 |
| `Indirect jump: v68 @ X10_v2 (System.Int32) (should have been resolved before IL gen)` | 1 |
| `Unmanaged memory load: [v2 @ X8_v1+184]` | 1 |
| `Unmanaged memory load: [v9 @ X8_v1+184]` | 1 |
| `Unmanaged memory load: [v29 @ X8_v2+16C]` | 1 |
| `Unmanaged memory load: [v361 @ X8_v32 (Il2CppClass<Gallop.EffectTransForm[]>)+40]` | 1 |
| `Unmanaged memory load: [v119 @ X8_v6 (Gallop.RaceModelController)+48C]` | 1 |
| `Unmanaged memory load: [v71 @ X8_v5 (Il2CppClass<Gallop.IRaceHorseAccessor>)+12E]` | 1 |
| `Unmanaged memory load: [v71 @ X8_v5 (Il2CppClass<Gallop.IRaceHorseAccessor>)+B0]` | 1 |
| `Unmanaged memory load: [v294 @ X10_v24-8]` | 1 |
| `Unmanaged memory load: [v445 @ X8_v20 (Il2CppClass<Gallop.IRaceHorseAccessor>)+12E]` | 1 |
| `Unmanaged memory load: [v445 @ X8_v20 (Il2CppClass<Gallop.IRaceHorseAccessor>)+B0]` | 1 |
| `Unmanaged memory load: [v490 @ X10_v19-8]` | 1 |
| `Unmanaged memory load: [v543 @ X8_v24 (Il2CppClass<Gallop.IHorseRaceInfo>)+12E]` | 1 |
| `Unmanaged memory load: [v543 @ X8_v24 (Il2CppClass<Gallop.IHorseRaceInfo>)+B0]` | 1 |
| `Unmanaged memory load: [v628 @ X10_v14-8]` | 1 |
| `Unmanaged memory load: [v649 @ X8_v18 (Il2CppClass<EffectCache[]>)+40]` | 1 |
| `Unmanaged memory load: [v183 @ X8_v14 (System.Int32)+20]` | 1 |
| `Unmanaged memory load: [v251 @ X23_v8 (Il2CppClass<System.Collections.Generic.List`1<Gallop.SetParamMaterial>>)+1C]` | 1 |
| `Unmanaged memory load: [v251 @ X23_v8 (Il2CppClass<System.Collections.Generic.List`1<Gallop.SetParamMaterial>>)+10]` | 1 |
| `Unmanaged memory load: [v251 @ X23_v8 (Il2CppClass<System.Collections.Generic.List`1<Gallop.SetParamMaterial>>)+18]` | 1 |
| `Unmanaged memory load: [v185 @ X8_v16+18]` | 1 |
| `Unmanaged memory load: [v160 @ X8_v16 (System.Int32)+18]` | 1 |
| `Unmanaged memory load: [this @ X0 (Gallop.SkillSEPlayer)+20]` | 1 |
| `Unmanaged memory load: [this @ X0 (Gallop.SkillSEPlayer)+18]` | 1 |
| `Unmanaged memory load: [v255 @ X8_v11 (Il2CppClass<System.IO.Compression.GZipStream>)+12E]` | 1 |
| `Unmanaged memory load: [v255 @ X8_v11 (Il2CppClass<System.IO.Compression.GZipStream>)+B0]` | 1 |
| `Unmanaged memory load: [v340 @ X10_v15-8]` | 1 |
| `Unmanaged memory load: [v371 @ X0_v19+8]` | 1 |
| `Unmanaged memory load: [v536 @ X8_v5 (Il2CppClass<System.IO.MemoryStream>)+12E]` | 1 |
| `Unmanaged memory load: [v536 @ X8_v5 (Il2CppClass<System.IO.MemoryStream>)+B0]` | 1 |
| `Unmanaged memory load: [v621 @ X10_v7-8]` | 1 |
| `Unmanaged memory load: [v707 @ X0_v11+8]` | 1 |
| `Unmanaged memory load: [v435 @ X8_v19 (Il2CppClass<System.IO.MemoryStream>)+12E]` | 1 |
| `Unmanaged memory load: [v435 @ X8_v19 (Il2CppClass<System.IO.MemoryStream>)+B0]` | 1 |
| `Unmanaged memory load: [v470 @ X10_v23-8]` | 1 |
| `Unmanaged memory load: [v1044 @ X0_v21+8]` | 1 |
| `Unmanaged memory load: [v1047 @ X8_v7 (Il2CppClass<System.IO.MemoryStream>)+12E]` | 1 |
| `Unmanaged memory load: [v1047 @ X8_v7 (Il2CppClass<System.IO.MemoryStream>)+B0]` | 1 |
| `Unmanaged memory load: [v1126 @ X10_v7-8]` | 1 |
| `Unmanaged memory load: [v1151 @ X0_v13+8]` | 1 |
| `Unmanaged memory load: [v514 @ X0_v29+8]` | 1 |
| `Unmanaged memory load: [v753 @ X8_v13 (Il2CppClass<System.IO.Compression.GZipStream>)+12E]` | 1 |
| `Unmanaged memory load: [v753 @ X8_v13 (Il2CppClass<System.IO.Compression.GZipStream>)+B0]` | 1 |
| `Unmanaged memory load: [v952 @ X10_v15-8]` | 1 |
| `Unmanaged memory load: [v483 @ X10_v13+20]` | 1 |
| `Unmanaged memory load: [v488 @ X9_v12+20]` | 1 |
| `Unmanaged memory load: [v380 @ X8_v17+20]` | 1 |
| `Method not found @8E0AB4C` | 1 |
| `Unmanaged memory load: [v452 @ X10_v6 (System.Int32)+20]` | 1 |
| `Unmanaged memory load: [v470 @ X10_v9 (System.Int32)+20]` | 1 |
| `Unmanaged memory load: [v379 @ X8_v13 (System.Int32)+20]` | 1 |
| `Unmanaged memory load: [B2A7850]` | 1 |
| `Unmanaged memory load: [B2A7858]` | 1 |
| `Unmanaged memory load: [B2A7860]` | 1 |
| `Unmanaged memory load: [B2A7870]` | 1 |
| `Unmanaged memory load: [v47 @ X9_v2 (System.Int32)+v31 @ X0_v1 (Weather)]` | 1 |
| `Unmanaged memory load: [v79 @ X9_v2 (System.Int32)+v31 @ X0_v1 (Audience)]` | 1 |
| `Indirect jump: v83 @ X10_v2 (System.Int32) (should have been resolved before IL gen)` | 1 |
| `Unmanaged memory load: [v47 @ X9_v2 (System.Int32)+v31 @ X0_v1 (Time)]` | 1 |
| `Unmanaged memory load: [v48 @ X9_v2 (System.Int32)+v35 @ X8_v4]` | 1 |
| `Indirect jump: v52 @ X10_v2 (System.Int32) (should have been resolved before IL gen)` | 1 |
| `Unmanaged memory load: [v90 @ X8_v12 (Il2CppClass<CrossTime[]>)+40]` | 1 |
| `Unmanaged memory load: [B2A7890]` | 1 |
| `Unmanaged memory load: [B2A78A0]` | 1 |
| `Method not found @AC258DC` | 1 |
| `Unmanaged memory load: [v376 @ X8_v47 (Il2CppClass<Gallop.IHorseRaceInfo[]>)+40]` | 1 |
| `Unmanaged memory load: [v243 @ X8_v24+80]` | 1 |
| `Unmanaged memory load: [v104 @ X27_v7 (System.Int32)+v473 @ X8_v44 (StandaloneSimulator.SimulateEventType)*2]` | 1 |
| `Indirect jump: v447 @ X9_v37 (System.Int32) (should have been resolved before IL gen)` | 1 |
| `Method not found @620E654` | 1 |
| `Unmanaged memory load: [v477 @ X8_v16 (Il2CppClass<Gallop.IHorseRaceInfo>)+12E]` | 1 |
| `Unmanaged memory load: [v477 @ X8_v16 (Il2CppClass<Gallop.IHorseRaceInfo>)+B0]` | 1 |
| `Unmanaged memory load: [v531 @ X10_v15-8]` | 1 |
| `Unmanaged memory load: [B2A7998]` | 1 |
| `Unmanaged memory load: [v75 @ X0_v8 (System.Object)+18]` | 1 |
| `Unmanaged memory load: [v37 @ X8_v3 (Il2CppClass<Gallop.IHorseRaceInfo>)+12E]` | 1 |
| `Unmanaged memory load: [v37 @ X8_v3 (Il2CppClass<Gallop.IHorseRaceInfo>)+B0]` | 1 |
| `Unmanaged memory load: [v140 @ X10_v7-8]` | 1 |
| `Unmanaged memory load: [v61 @ X8_v4+10]` | 1 |
| `Unmanaged memory load: [response @ X2 (CommonResponse)+28]` | 1 |
| `Unmanaged memory load: [v169 @ X8_v14+10]` | 1 |
| `Unmanaged memory load: [v2 @ X8_v1 (RaceInstance)+10]` | 1 |
| `Unmanaged memory load: [v2 @ X8_v1 (Race)+10]` | 1 |
| `Unmanaged memory load: [v422 @ X8_v63 (Il2CppClass<System.Object[]>)+40]` | 1 |
| `Unmanaged memory load: [v423 @ X8_v62 (Il2CppClass<System.Object[]>)+40]` | 1 |
| `Unmanaged memory load: [v102 @ X8_v11 (Il2CppClass<System.Object[]>)+40]` | 1 |
| `Unmanaged memory load: [v182 @ X8_v10 (Il2CppClass<System.Object[]>)+40]` | 1 |
| `Unmanaged memory load: [v183 @ X8_v19 (Il2CppClass<System.Object[]>)+40]` | 1 |
| `Unmanaged memory load: [v184 @ X8_v18 (Il2CppClass<System.Object[]>)+40]` | 1 |
| `Unmanaged memory load: [v185 @ X8_v17 (Il2CppClass<System.Object[]>)+40]` | 1 |
| `Unmanaged memory load: [v2 @ X8_v1 (Race)+14]` | 1 |
| `Unmanaged memory load: [v2 @ X8_v1 (Race)+18]` | 1 |
| `Unmanaged memory load: [v2 @ X8_v1 (Race)+78]` | 1 |
| `Unmanaged memory load: [v39 @ X8_v3 (Race)+40]` | 1 |
| `Unmanaged memory load: [v39 @ X8_v3 (Race)+30]` | 1 |
| `Unmanaged memory load: [v65 @ X8_v11 (Race)+40]` | 1 |
| `Unmanaged memory load: [v39 @ X8_v3 (Race)+38]` | 1 |
| `Unmanaged memory load: [v39 @ X8_v3 (Race)+28]` | 1 |
| `Unmanaged memory load: [v65 @ X8_v11 (Race)+38]` | 1 |
| `Unmanaged memory load: [v202 @ X8_v29 (RaceInstance)+14]` | 1 |
| `Unmanaged memory load: [v204 @ X8_v37 (Race)+1C]` | 1 |
| `Unmanaged memory load: [v212 @ X8_v61 (Race)+10]` | 1 |
| `Unmanaged memory load: [v212 @ X8_v61 (Race)+18]` | 1 |
| `Not implemented instruction: \"Instruction ZIP2 not yet implemented.\"` | 1 |
| `Unmanaged memory load: [v213 @ X8_v62 (RaceInstance)+20]` | 1 |
| `Unmanaged memory load: [v213 @ X8_v62 (RaceInstance)+28]` | 1 |
| `Unmanaged memory load: [masterRaceInstance @ X1 (RaceInstance)+20]` | 1 |
| `Method not found @509CF20` | 1 |
| `Unmanaged memory load: [v416 @ X0_v10 (System.Object)+18]` | 1 |
| `Unmanaged memory load: [v122 @ SHIFTED_v5 (System.Int32)+20]` | 1 |
| `Unmanaged memory load: [v92 @ X16_v4 (System.Int32)+v139 @ X9_v10 (System.Int32)*4]` | 1 |
| `Unmanaged memory load: [v94 @ X15_v4 (System.Int32)+v139 @ X9_v10 (System.Int32)*4]` | 1 |
| `Unmanaged memory load: [v93 @ X14_v4 (System.Int32)+v139 @ X9_v10 (System.Int32)*4]` | 1 |
| `Unmanaged memory load: [v390 @ X0_v59 (System.Object)+10]` | 1 |
| `Unmanaged memory load: [v528 @ X0_v20 (System.Object)+10]` | 1 |

## 按方法（前 40）

| 方法 | issue 数 |
|---|---|
| `LocalizeExtention.Format` | 19 |
| `InitByScenarioForUI` | 19 |
| `Text` | 16 |
| `get_Rotation` | 15 |
| `if` | 14 |
| `CreateEffectCache` | 13 |
| `SetModelSpeedScale` | 10 |
| `UnCompress` | 10 |
| `System.Collections.IEnumerator.Reset` | 8 |
| `SecondCutinRoutine` | 8 |
| `Sample` | 8 |
| `InitializeEffectObject` | 7 |
| `unsafe` | 5 |
| `System.Collections.IEnumerator.get_Current` | 4 |
| `GetSkillEventParam` | 4 |
| `GetTeamMemberHorseInfoArray` | 4 |
| `get_FirstRewardArray` | 4 |
| `list.Contains` | 4 |
| `DecidePlayerHorseIndexByFinishOrder` | 4 |
| `IsNeedMarker` | 3 |
| `IsRaceChara` | 3 |
| `TriggerCreateFunc` | 3 |
| `get_FanfareCueName` | 3 |
| `RaceUtil.GetFanfareCueNameWithSuffix` | 3 |
| `OnEndSecondCutIn` | 2 |
| `SetupSecondCutInSecondCameraViewport` | 2 |
| `ShowSecondCutInHorseUI` | 2 |
| `UpdateElapsedTime` | 2 |
| `LocalizeExtention.Text` | 2 |
| `Description` | 2 |
| `get_PositionKeepContinueSectionExIntArray` | 2 |
| `GetCrossTime` | 2 |
| `GetScoreEventParam` | 2 |
| `InitHorseIndexByPopularity` | 2 |
| `get_HorseIndexByFinishOrder` | 2 |
| `Release` | 1 |
| `Play` | 1 |
| `StopImmediately` | 1 |
| `FindEmptyInfo` | 1 |
| `Distance2Time` | 1 |
