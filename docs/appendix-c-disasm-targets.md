# 附录 C：targets_slim 137 类的真实反汇编

来源：`dump.cs` 的 RVA（vaddr）+ `libil2cpp.so`（sha256 `e6ca38d1…`），vaddr→file 按 PT_LOAD 换算（Δ=0x4000）。
每个方法最多 12 条指令（遇 `ret` 提前结束）。

---

## Champions

### `public Void .ctor() { }`

RVA `0xa43979c` → file `0xa43579c`

```
  00a43979c  a9ba7bfd  stp x29, x30, [sp, #-96]
  00a4397a0  a9016ffc  stp x28, x27, [sp, #16]
  00a4397a4  a90267fa  stp x26, x25, [sp, #32]
  00a4397a8  a9035ff8  stp x24, x23, [sp, #48]
  00a4397ac  a90457f6  stp x22, x21, [sp, #64]
  00a4397b0  a9054ff4  stp x20, x19, [sp, #80]
  00a4397b4  f0022197  adrp x23, 0xe86c000
  00a4397b8  d0007196  adrp x22, 0xb26b000
  00a4397bc  90007195  adrp x21, 0xb269000
  00a4397c0  90007194  adrp x20, 0xb269000
  00a4397c4  f000717d  adrp x29, 0xb268000
  00a4397c8  b000719c  adrp x28, 0xb26a000
```

### `private static Void .cctor() { }`

RVA `0xa439a2c` → file `0xa435a2c`

```
  00a439a2c  f81e0ffe  .inst 0xf81e0ffe
  00a439a30  a9014ff4  stp x20, x19, [sp, #16]
  00a439a34  f0022193  adrp x19, 0xe86c000
  00a439a38  90007194  adrp x20, 0xb269000
  00a439a3c  397b1268  ldrb w8, [x19, #0xec4]
  00a439a40  f945b694  ldr x20, [x20, #0xb68]
  00a439a44  370000c8  tbnz x8, #0, 0xa439a5c
  00a439a48  90007180  adrp x0, 0xb269000
  00a439a4c  f945b400  ldr x0, [x0, #0xb68]
  00a439a50  968aaffb  bl 0x46e5a3c
  00a439a54  52800028  movz w8, #0x1
  00a439a58  393b1268  strb w8, [x19, #0xec4]
```

### `public Void .ctor() { }`

RVA `0xa43a82c` → file `0xa43682c`

```
  00a43a82c  aa1f03e1  mov x1, xzr
  00a43a830  1734a361  b 0x71635b4
  00a43a834  aa1f03e1  mov x1, xzr
  00a43a838  1734a35f  b 0x71635b4
  00a43a83c  aa1f03e1  mov x1, xzr
  00a43a840  1734a35d  b 0x71635b4
  00a43a844  aa1f03e1  mov x1, xzr
  00a43a848  1734a35b  b 0x71635b4
  00a43a84c  aa1f03e1  mov x1, xzr
  00a43a850  1734a359  b 0x71635b4
  00a43a854  aa1f03e1  mov x1, xzr
  00a43a858  1734a357  b 0x71635b4
```

### `private static Void .cctor() { }`

RVA `0xa43a88c` → file `0xa43688c`

```
  00a43a88c  f81d0ffe  .inst 0xf81d0ffe
  00a43a890  a90157f6  stp x22, x21, [sp, #16]
  00a43a894  a9024ff4  stp x20, x19, [sp, #32]
  00a43a898  d0022196  adrp x22, 0xe86c000
  00a43a89c  90007935  adrp x21, 0xb35e000
  00a43a8a0  90007933  adrp x19, 0xb35e000
  00a43a8a4  90006e54  adrp x20, 0xb202000
  00a43a8a8  397b4ac8  ldrb w8, [x22, #0xed2]
  00a43a8ac  f945a6b5  ldr x21, [x21, #0xb48]
  00a43a8b0  f945aa73  ldr x19, [x19, #0xb50]
  00a43a8b4  f9453694  ldr x20, [x20, #0xa68]
  00a43a8b8  37000308  tbnz x8, #0, 0xa43a918
```

### `public Void .ctor() { }`

RVA `0xa43a834` → file `0xa436834`

```
  00a43a834  aa1f03e1  mov x1, xzr
  00a43a838  1734a35f  b 0x71635b4
  00a43a83c  aa1f03e1  mov x1, xzr
  00a43a840  1734a35d  b 0x71635b4
  00a43a844  aa1f03e1  mov x1, xzr
  00a43a848  1734a35b  b 0x71635b4
  00a43a84c  aa1f03e1  mov x1, xzr
  00a43a850  1734a359  b 0x71635b4
  00a43a854  aa1f03e1  mov x1, xzr
  00a43a858  1734a357  b 0x71635b4
  00a43a85c  aa1f03e1  mov x1, xzr
  00a43a860  1734a355  b 0x71635b4
```

## Circle

### `public Void .ctor() { }`

RVA `0xa43a628` → file `0xa436628`

```
  00a43a628  a9ba7bfd  stp x29, x30, [sp, #-96]
  00a43a62c  a9016ffc  stp x28, x27, [sp, #16]
  00a43a630  a90267fa  stp x26, x25, [sp, #32]
  00a43a634  a9035ff8  stp x24, x23, [sp, #48]
  00a43a638  a90457f6  stp x22, x21, [sp, #64]
  00a43a63c  a9054ff4  stp x20, x19, [sp, #80]
  00a43a640  d0022196  adrp x22, 0xe86c000
  00a43a644  b0007195  adrp x21, 0xb26b000
  00a43a648  b0007194  adrp x20, 0xb26b000
  00a43a64c  f000719d  adrp x29, 0xb26d000
  00a43a650  d000719c  adrp x28, 0xb26c000
  00a43a654  d000719b  adrp x27, 0xb26c000
```

### `public Void .ctor() { }`

RVA `0xa43b470` → file `0xa437470`

```
  00a43b470  aa1f03e1  mov x1, xzr
  00a43b474  1734a050  b 0x71635b4
  00a43b478  aa1f03e1  mov x1, xzr
  00a43b47c  1734a04e  b 0x71635b4
  00a43b480  aa1f03e1  mov x1, xzr
  00a43b484  1734a04c  b 0x71635b4
  00a43b488  aa1f03e1  mov x1, xzr
  00a43b48c  1734a04a  b 0x71635b4
  00a43b490  f81e0ffe  .inst 0xf81e0ffe
  00a43b494  a9014ff4  stp x20, x19, [sp, #16]
  00a43b498  b0022193  adrp x19, 0xe86c000
  00a43b49c  f0007534  adrp x20, 0xb2e2000
```

### `private static Void .cctor() { }`

RVA `0xa43b490` → file `0xa437490`

```
  00a43b490  f81e0ffe  .inst 0xf81e0ffe
  00a43b494  a9014ff4  stp x20, x19, [sp, #16]
  00a43b498  b0022193  adrp x19, 0xe86c000
  00a43b49c  f0007534  adrp x20, 0xb2e2000
  00a43b4a0  397b8a68  ldrb w8, [x19, #0xee2]
  00a43b4a4  f9433e94  ldr x20, [x20, #0x678]
  00a43b4a8  37000128  tbnz x8, #0, 0xa43b4cc
  00a43b4ac  d0007180  adrp x0, 0xb26d000
  00a43b4b0  f9451000  ldr x0, [x0, #0xa20]
  00a43b4b4  968aa962  bl 0x46e5a3c
  00a43b4b8  f0007520  adrp x0, 0xb2e2000
  00a43b4bc  f9433c00  ldr x0, [x0, #0x678]
```

### `public Void .ctor() { }`

RVA `0xa43b478` → file `0xa437478`

```
  00a43b478  aa1f03e1  mov x1, xzr
  00a43b47c  1734a04e  b 0x71635b4
  00a43b480  aa1f03e1  mov x1, xzr
  00a43b484  1734a04c  b 0x71635b4
  00a43b488  aa1f03e1  mov x1, xzr
  00a43b48c  1734a04a  b 0x71635b4
  00a43b490  f81e0ffe  .inst 0xf81e0ffe
  00a43b494  a9014ff4  stp x20, x19, [sp, #16]
  00a43b498  b0022193  adrp x19, 0xe86c000
  00a43b49c  f0007534  adrp x20, 0xb2e2000
  00a43b4a0  397b8a68  ldrb w8, [x19, #0xee2]
  00a43b4a4  f9433e94  ldr x20, [x20, #0x678]
```

### `private static Void .cctor() { }`

RVA `0xa43b524` → file `0xa437524`

```
  00a43b524  f81e0ffe  .inst 0xf81e0ffe
  00a43b528  a9014ff4  stp x20, x19, [sp, #16]
  00a43b52c  b0022193  adrp x19, 0xe86c000
  00a43b530  b0007894  adrp x20, 0xb34c000
  00a43b534  397b8e68  ldrb w8, [x19, #0xee3]
  00a43b538  f946de94  ldr x20, [x20, #0xdb8]
  00a43b53c  370000c8  tbnz x8, #0, 0xa43b554
  00a43b540  b0007880  adrp x0, 0xb34c000
  00a43b544  f946dc00  ldr x0, [x0, #0xdb8]
  00a43b548  968aa93d  bl 0x46e5a3c
  00a43b54c  52800028  movz w8, #0x1
  00a43b550  393b8e68  strb w8, [x19, #0xee3]
```

## CodeStage.AntiCheat.ObscuredTypes.ObscuredInt

### `private Void .ctor(Int32 value) { }`

RVA `0x726d774` → file `0x7269774`

```
  00726d774  f81d0ffe  .inst 0xf81d0ffe
  00726d778  a90157f6  stp x22, x21, [sp, #16]
  00726d77c  a9024ff4  stp x20, x19, [sp, #32]
  00726d780  9003af36  adrp x22, 0xe851000
  00726d784  b001fcb5  adrp x21, 0xb202000
  00726d788  397ac2c8  ldrb w8, [x22, #0xeb0]
  00726d78c  f9430ab5  ldr x21, [x21, #0x610]
  00726d790  2a0103f4  mov w20, w1
  00726d794  aa0003f3  mov x19, x0
  00726d798  370000c8  tbnz x8, #0, 0x726d7b0
  00726d79c  b001fca0  adrp x0, 0xb202000
  00726d7a0  f9430800  ldr x0, [x0, #0x610]
```

### `public static Void SetNewCryptoKey(Int32 newKey) { }`

RVA `0x726d864` → file `0x7269864`

```
  00726d864  a9be57fe  stp x30, x21, [sp, #-32]
  00726d868  a9014ff4  stp x20, x19, [sp, #16]
  00726d86c  9003af35  adrp x21, 0xe851000
  00726d870  b001fcb4  adrp x20, 0xb202000
  00726d874  397ac6a8  ldrb w8, [x21, #0xeb1]
  00726d878  f9430a94  ldr x20, [x20, #0x610]
  00726d87c  2a0003f3  mov w19, w0
  00726d880  370000c8  tbnz x8, #0, 0x726d898
  00726d884  b001fca0  adrp x0, 0xb202000
  00726d888  f9430800  ldr x0, [x0, #0x610]
  00726d88c  9751e06c  bl 0x46e5a3c
  00726d890  52800028  movz w8, #0x1
```

### `public static Int32 Encrypt(Int32 value) { }`

RVA `0x726d80c` → file `0x726980c`

```
  00726d80c  a9be57fe  stp x30, x21, [sp, #-32]
  00726d810  a9014ff4  stp x20, x19, [sp, #16]
  00726d814  9003af34  adrp x20, 0xe851000
  00726d818  b001fcb5  adrp x21, 0xb202000
  00726d81c  397aca88  ldrb w8, [x20, #0xeb2]
  00726d820  f9430ab5  ldr x21, [x21, #0x610]
  00726d824  2a0003f3  mov w19, w0
  00726d828  370000c8  tbnz x8, #0, 0x726d840
  00726d82c  b001fca0  adrp x0, 0xb202000
  00726d830  f9430800  ldr x0, [x0, #0x610]
  00726d834  9751e082  bl 0x46e5a3c
  00726d838  52800028  movz w8, #0x1
```

### `public static Int32 Encrypt(Int32 value, Int32 key) { }`

RVA `0x726d8c0` → file `0x72698c0`

```
  00726d8c0  a9be57fe  stp x30, x21, [sp, #-32]
  00726d8c4  a9014ff4  stp x20, x19, [sp, #16]
  00726d8c8  9003af35  adrp x21, 0xe851000
  00726d8cc  397acea8  ldrb w8, [x21, #0xeb3]
  00726d8d0  2a0103f4  mov w20, w1
  00726d8d4  2a0003f3  mov w19, w0
  00726d8d8  370000c8  tbnz x8, #0, 0x726d8f0
  00726d8dc  b001fca0  adrp x0, 0xb202000
  00726d8e0  f9430800  ldr x0, [x0, #0x610]
  00726d8e4  9751e056  bl 0x46e5a3c
  00726d8e8  52800028  movz w8, #0x1
  00726d8ec  393acea8  strb w8, [x21, #0xeb3]
```

### `public static Int32 Decrypt(Int32 value) { }`

RVA `0x726d928` → file `0x7269928`

```
  00726d928  a9be57fe  stp x30, x21, [sp, #-32]
  00726d92c  a9014ff4  stp x20, x19, [sp, #16]
  00726d930  9003af34  adrp x20, 0xe851000
  00726d934  b001fcb5  adrp x21, 0xb202000
  00726d938  397ad288  ldrb w8, [x20, #0xeb4]
  00726d93c  f9430ab5  ldr x21, [x21, #0x610]
  00726d940  2a0003f3  mov w19, w0
  00726d944  370000c8  tbnz x8, #0, 0x726d95c
  00726d948  b001fca0  adrp x0, 0xb202000
  00726d94c  f9430800  ldr x0, [x0, #0x610]
  00726d950  9751e03b  bl 0x46e5a3c
  00726d954  52800028  movz w8, #0x1
```

## CommandType

### `public static Int32 get_PARAMETER_RADAR_CHART_MAX() { }`

RVA `0x941765c` → file `0x941365c`

```
  00941765c  f81e0ffe  .inst 0xf81e0ffe
  009417660  a9014ff4  stp x20, x19, [sp, #16]
  009417664  f002a254  adrp x20, 0xe862000
  009417668  b000ef73  adrp x19, 0xb204000
  00941766c  39508288  ldrb w8, [x20, #0x420]
  009417670  f940f673  ldr x19, [x19, #0x1e8]
  009417674  370000c8  tbnz x8, #0, 0x941768c
  009417678  b000ef60  adrp x0, 0xb204000
  00941767c  f940f400  ldr x0, [x0, #0x1e8]
  009417680  96cb38ef  bl 0x46e5a3c
  009417684  52800028  movz w8, #0x1
  009417688  39108288  strb w8, [x20, #0x420]
```

### `public static Boolean IsTeamRaceState(PlayingState state) { }`

RVA `0x94176f4` → file `0x94136f4`

```
  0094176f4  51001c08  sub w8, w0, #0x7
  0094176f8  71000d1f  cmp w8, #0x3
  0094176fc  1a9f27e0  csel w0, wzr, wzr, cs
  009417700  d65f03c0  ret
```

### `public static String GetEffectSuffixByGrade(FinalTrainingRank rank) { }`

RVA `0x9417704` → file `0x9413704`

```
  009417704  f81e0ffe  .inst 0xf81e0ffe
  009417708  a9014ff4  stp x20, x19, [sp, #16]
  00941770c  f002a254  adrp x20, 0xe862000
  009417710  39508688  ldrb w8, [x20, #0x421]
  009417714  2a0003f3  mov w19, w0
  009417718  370000c8  tbnz x8, #0, 0x9417730
  00941771c  9000f300  adrp x0, 0xb277000
  009417720  f944f000  ldr x0, [x0, #0x9e0]
  009417724  96cb38c6  bl 0x46e5a3c
  009417728  52800028  movz w8, #0x1
  00941772c  39108688  strb w8, [x20, #0x421]
  009417730  71004e7f  cmp w19, #0x13
```

### `public static Sprite GetParamTypeSprite(ParameterType type) { }`

RVA `0x94179cc` → file `0x94139cc`

```
  0094179cc  a9be57fe  stp x30, x21, [sp, #-32]
  0094179d0  a9014ff4  stp x20, x19, [sp, #16]
  0094179d4  f002a254  adrp x20, 0xe862000
  0094179d8  f000ef55  adrp x21, 0xb202000
  0094179dc  39508a88  ldrb w8, [x20, #0x422]
  0094179e0  f944cab5  ldr x21, [x21, #0x990]
  0094179e4  2a0003f3  mov w19, w0
  0094179e8  37000188  tbnz x8, #0, 0x9417a18
  0094179ec  9000f240  adrp x0, 0xb25f000
  0094179f0  f9441400  ldr x0, [x0, #0x828]
  0094179f4  96cb3812  bl 0x46e5a3c
  0094179f8  f000ef40  adrp x0, 0xb202000
```

### `public static Sprite GetParamTypeWhiteSprite(ParameterType type) { }`

RVA `0x9417aa0` → file `0x9413aa0`

```
  009417aa0  a9be57fe  stp x30, x21, [sp, #-32]
  009417aa4  a9014ff4  stp x20, x19, [sp, #16]
  009417aa8  f002a254  adrp x20, 0xe862000
  009417aac  f000ef55  adrp x21, 0xb202000
  009417ab0  39508e88  ldrb w8, [x20, #0x423]
  009417ab4  f944cab5  ldr x21, [x21, #0x990]
  009417ab8  2a0003f3  mov w19, w0
  009417abc  37000188  tbnz x8, #0, 0x9417aec
  009417ac0  9000f240  adrp x0, 0xb25f000
  009417ac4  f9441400  ldr x0, [x0, #0x828]
  009417ac8  96cb37dd  bl 0x46e5a3c
  009417acc  f000ef40  adrp x0, 0xb202000
```

## Cute.Core.Cryptographer

### `private static Int32 Random() { }`

RVA `0x984cc14` → file `0x9848c14`

```
  00984cc14  f81e0ffe  .inst 0xf81e0ffe
  00984cc18  a9014ff4  stp x20, x19, [sp, #16]
  00984cc1c  900280d4  adrp x20, 0xe864000
  00984cc20  d000d573  adrp x19, 0xb2fa000
  00984cc24  397a3e88  ldrb w8, [x20, #0xe8f]
  00984cc28  f9431673  ldr x19, [x19, #0x628]
  00984cc2c  370000c8  tbnz x8, #0, 0x984cc44
  00984cc30  d000d560  adrp x0, 0xb2fa000
  00984cc34  f9431400  ldr x0, [x0, #0x628]
  00984cc38  96ba6381  bl 0x46e5a3c
  00984cc3c  52800028  movz w8, #0x1
  00984cc40  393a3e88  strb w8, [x20, #0xe8f]
```

### `public static String GenerateIvString() { }`

RVA `0x984cc84` → file `0x9848c84`

```
  00984cc84  d10103ff  sub sp, sp, #0x40
  00984cc88  a9015ffe  stp x30, x23, [sp, #16]
  00984cc8c  a90257f6  stp x22, x21, [sp, #32]
  00984cc90  a9034ff4  stp x20, x19, [sp, #48]
  00984cc94  900280d4  adrp x20, 0xe864000
  00984cc98  9000ccf3  adrp x19, 0xb1e8000
  00984cc9c  397a4288  ldrb w8, [x20, #0xe90]
  00984cca0  f9454e73  ldr x19, [x19, #0xa98]
  00984cca4  370001e8  tbnz x8, #0, 0x984cce0
  00984cca8  d000d560  adrp x0, 0xb2fa000
  00984ccac  f9431400  ldr x0, [x0, #0x628]
  00984ccb0  96ba6363  bl 0x46e5a3c
```

### `public static String GenerateKeyString() { }`

RVA `0x984c180` → file `0x9848180`

```
  00984c180  f81c0ffe  .inst 0xf81c0ffe
  00984c184  a9015ff8  stp x24, x23, [sp, #16]
  00984c188  a90257f6  stp x22, x21, [sp, #32]
  00984c18c  a9034ff4  stp x20, x19, [sp, #48]
  00984c190  900280d4  adrp x20, 0xe864000
  00984c194  9000ccf3  adrp x19, 0xb1e8000
  00984c198  397a4688  ldrb w8, [x20, #0xe91]
  00984c19c  f9454e73  ldr x19, [x19, #0xa98]
  00984c1a0  37000248  tbnz x8, #0, 0x984c1e8
  00984c1a4  f000ccc0  adrp x0, 0xb1e7000
  00984c1a8  f9429400  ldr x0, [x0, #0x528]
  00984c1ac  96ba6624  bl 0x46e5a3c
```

### `public static String Encode(String dat) { }`

RVA `0x984b13c` → file `0x984713c`

```
  00984b13c  d10183ff  sub sp, sp, #0x60
  00984b140  a9016ffe  stp x30, x27, [sp, #16]
  00984b144  a90267fa  stp x26, x25, [sp, #32]
  00984b148  a9035ff8  stp x24, x23, [sp, #48]
  00984b14c  a90457f6  stp x22, x21, [sp, #64]
  00984b150  a9054ff4  stp x20, x19, [sp, #80]
  00984b154  b00280d4  adrp x20, 0xe864000
  00984b158  397a4a88  ldrb w8, [x20, #0xe92]
  00984b15c  aa0003f3  mov x19, x0
  00984b160  370002a8  tbnz x8, #0, 0x984b1b4
  00984b164  d000cd00  adrp x0, 0xb1ed000
  00984b168  f940cc00  ldr x0, [x0, #0x198]
```

### `public static String Decode(String dat) { }`

RVA `0x984a8a8` → file `0x98468a8`

```
  00984a8a8  d10143ff  sub sp, sp, #0x50
  00984a8ac  a90167fe  stp x30, x25, [sp, #16]
  00984a8b0  a9025ff8  stp x24, x23, [sp, #32]
  00984a8b4  a90357f6  stp x22, x21, [sp, #48]
  00984a8b8  a9044ff4  stp x20, x19, [sp, #64]
  00984a8bc  d00280d3  adrp x19, 0xe864000
  00984a8c0  397a4e68  ldrb w8, [x19, #0xe93]
  00984a8c4  aa0003f5  mov x21, x0
  00984a8c8  37000188  tbnz x8, #0, 0x984a8f8
  00984a8cc  f000cd00  adrp x0, 0xb1ed000
  00984a8d0  f940cc00  ldr x0, [x0, #0x198]
  00984a8d4  96ba6c5a  bl 0x46e5a3c
```

## Cute.Http.WWWRequest

### `public Byte[] get_bytes() { }`

RVA `0x4b02774` → file `0x4afe774`

```
  004b02774  f81f0ffe  .inst 0xf81f0ffe
  004b02778  f9400800  ldr x0, [x0, #0x10]
  004b0277c  b40000e0  cbz x0, 0x4b02798
  004b02780  aa1f03e1  mov x1, xzr
  004b02784  9580be4b  bl 0xab320b0
  004b02788  b4000080  cbz x0, 0x4b02798
  004b0278c  aa1f03e1  mov x1, xzr
  004b02790  f84107fe  .inst 0xf84107fe
  004b02794  1580ba00  b 0xab30f94
  004b02798  97ef8d3b  bl 0x46e5c84
  004b0279c  f81f0ffe  .inst 0xf81f0ffe
  004b027a0  f9400800  ldr x0, [x0, #0x10]
```

### `public Boolean get_isDone() { }`

RVA `0x4b0279c` → file `0x4afe79c`

```
  004b0279c  f81f0ffe  .inst 0xf81f0ffe
  004b027a0  f9400800  ldr x0, [x0, #0x10]
  004b027a4  b4000080  cbz x0, 0x4b027b4
  004b027a8  aa1f03e1  mov x1, xzr
  004b027ac  f84107fe  .inst 0xf84107fe
  004b027b0  1580c05c  b 0xab32920
  004b027b4  97ef8d34  bl 0x46e5c84
  004b027b8  f81f0ffe  .inst 0xf81f0ffe
  004b027bc  f9400800  ldr x0, [x0, #0x10]
  004b027c0  b4000080  cbz x0, 0x4b027d0
  004b027c4  aa1f03e1  mov x1, xzr
  004b027c8  f84107fe  .inst 0xf84107fe
```

### `public String get_error() { }`

RVA `0x4b027b8` → file `0x4afe7b8`

```
  004b027b8  f81f0ffe  .inst 0xf81f0ffe
  004b027bc  f9400800  ldr x0, [x0, #0x10]
  004b027c0  b4000080  cbz x0, 0x4b027d0
  004b027c4  aa1f03e1  mov x1, xzr
  004b027c8  f84107fe  .inst 0xf84107fe
  004b027cc  1580bf20  b 0xab3244c
  004b027d0  97ef8d2d  bl 0x46e5c84
  004b027d4  f81f0ffe  .inst 0xf81f0ffe
  004b027d8  f9400800  ldr x0, [x0, #0x10]
  004b027dc  b4000080  cbz x0, 0x4b027ec
  004b027e0  aa1f03e1  mov x1, xzr
  004b027e4  f84107fe  .inst 0xf84107fe
```

### `public Int64 get_responseCode() { }`

RVA `0x4b027d4` → file `0x4afe7d4`

```
  004b027d4  f81f0ffe  .inst 0xf81f0ffe
  004b027d8  f9400800  ldr x0, [x0, #0x10]
  004b027dc  b4000080  cbz x0, 0x4b027ec
  004b027e0  aa1f03e1  mov x1, xzr
  004b027e4  f84107fe  .inst 0xf84107fe
  004b027e8  1580bf91  b 0xab3262c
  004b027ec  97ef8d26  bl 0x46e5c84
  004b027f0  f81f0ffe  .inst 0xf81f0ffe
  004b027f4  f9400800  ldr x0, [x0, #0x10]
  004b027f8  b4000080  cbz x0, 0x4b02808
  004b027fc  aa1f03e1  mov x1, xzr
  004b02800  f84107fe  .inst 0xf84107fe
```

### `public Dictionary`2 get_responseHeaders() { }`

RVA `0x4b027f0` → file `0x4afe7f0`

```
  004b027f0  f81f0ffe  .inst 0xf81f0ffe
  004b027f4  f9400800  ldr x0, [x0, #0x10]
  004b027f8  b4000080  cbz x0, 0x4b02808
  004b027fc  aa1f03e1  mov x1, xzr
  004b02800  f84107fe  .inst 0xf84107fe
  004b02804  1580c0ec  b 0xab32bb4
  004b02808  97ef8d1f  bl 0x46e5c84
  004b0280c  f81f0ffe  .inst 0xf81f0ffe
  004b02810  f9400800  ldr x0, [x0, #0x10]
  004b02814  b4000080  cbz x0, 0x4b02824
  004b02818  aa1f03e1  mov x1, xzr
  004b0281c  f84107fe  .inst 0xf84107fe
```

## Cute.UI.Selectable

### `public static Selectable[] get_allSelectablesArray() { }`

RVA `0xab1384c` → file `0xab0f84c`

```
  00ab1384c  f81e0ffe  .inst 0xf81e0ffe
  00ab13850  a9014ff4  stp x20, x19, [sp, #16]
  00ab13854  d001eb14  adrp x20, 0xe875000
  00ab13858  900041f3  adrp x19, 0xb34f000
  00ab1385c  394b5688  ldrb w8, [x20, #0x2d5]
  00ab13860  f9440273  ldr x19, [x19, #0x800]
  00ab13864  37000128  tbnz x8, #0, 0xab13888
  00ab13868  b0004380  adrp x0, 0xb384000
  00ab1386c  f9479800  ldr x0, [x0, #0xf30]
  00ab13870  966f4873  bl 0x46e5a3c
  00ab13874  900041e0  adrp x0, 0xb34f000
  00ab13878  f9440000  ldr x0, [x0, #0x800]
```

### `public static Int32 get_allSelectableCount() { }`

RVA `0xab138e8` → file `0xab0f8e8`

```
  00ab138e8  f81e0ffe  .inst 0xf81e0ffe
  00ab138ec  a9014ff4  stp x20, x19, [sp, #16]
  00ab138f0  d001eb14  adrp x20, 0xe875000
  00ab138f4  900041f3  adrp x19, 0xb34f000
  00ab138f8  394b5a88  ldrb w8, [x20, #0x2d6]
  00ab138fc  f9440273  ldr x19, [x19, #0x800]
  00ab13900  370000c8  tbnz x8, #0, 0xab13918
  00ab13904  900041e0  adrp x0, 0xb34f000
  00ab13908  f9440000  ldr x0, [x0, #0x800]
  00ab1390c  966f484c  bl 0x46e5a3c
  00ab13910  52800028  movz w8, #0x1
  00ab13914  390b5a88  strb w8, [x20, #0x2d6]
```

### `public static List`1 get_allSelectables() { }`

RVA `0xab13940` → file `0xab0f940`

```
  00ab13940  f81e0ffe  .inst 0xf81e0ffe
  00ab13944  a9014ff4  stp x20, x19, [sp, #16]
  00ab13948  d001eb14  adrp x20, 0xe875000
  00ab1394c  900041f3  adrp x19, 0xb34f000
  00ab13950  394b5e88  ldrb w8, [x20, #0x2d7]
  00ab13954  f9440273  ldr x19, [x19, #0x800]
  00ab13958  37000188  tbnz x8, #0, 0xab13988
  00ab1395c  b0004380  adrp x0, 0xb384000
  00ab13960  f947b000  ldr x0, [x0, #0xf60]
  00ab13964  966f4836  bl 0x46e5a3c
  00ab13968  b0004380  adrp x0, 0xb384000
  00ab1396c  f947b400  ldr x0, [x0, #0xf68]
```

### `public static Int32 AllSelectablesNoAlloc(Selectable[] selectables) { }`

RVA `0xab139dc` → file `0xab0f9dc`

```
  00ab139dc  a9be57fe  stp x30, x21, [sp, #-32]
  00ab139e0  a9014ff4  stp x20, x19, [sp, #16]
  00ab139e4  d001eb14  adrp x20, 0xe875000
  00ab139e8  394b6288  ldrb w8, [x20, #0x2d8]
  00ab139ec  aa0003f3  mov x19, x0
  00ab139f0  370000c8  tbnz x8, #0, 0xab13a08
  00ab139f4  900041e0  adrp x0, 0xb34f000
  00ab139f8  f9440000  ldr x0, [x0, #0x800]
  00ab139fc  966f4810  bl 0x46e5a3c
  00ab13a00  52800028  movz w8, #0x1
  00ab13a04  390b6288  strb w8, [x20, #0x2d8]
  00ab13a08  b4000473  cbz x19, 0xab13a94
```

### `public Navigation get_navigation() { }`

RVA `0xab13a98` → file `0xab0fa98`

```
  00ab13a98  f9402409  ldr x9, [x0, #0x48]
  00ab13a9c  3cc38000  .inst 0x3cc38000
  00ab13aa0  3cc28001  .inst 0x3cc28001
  00ab13aa4  f9001109  str x9, [x8, #0x20]
  00ab13aa8  ad000101  stp x1, x0, [x8, #0]
  00ab13aac  d65f03c0  ret
```

## Cute.UI.Text

### `public override FormType GetFormType() { }`

RVA `0x85d2950` → file `0x85ce950`

```
  0085d2950  52800180  movz w0, #0xc
  0085d2954  d65f03c0  ret
```

### `public override ObjectParentType GetParentType() { }`

RVA `0x85d2958` → file `0x85ce958`

```
  0085d2958  52800020  movz w0, #0x1
  0085d295c  d65f03c0  ret
```

### `protected override Data CreateDialogData() { }`

RVA `0x85d2960` → file `0x85ce960`

```
  0085d2960  f81f0ffe  .inst 0xf81f0ffe
  0085d2964  aa1f03e1  mov x1, xzr
  0085d2968  94728e0d  bl 0xa27619c
  0085d296c  b4000100  cbz x0, 0x85d298c
  0085d2970  52800048  movz w8, #0x2
  0085d2974  52802029  movz w9, #0x101
  0085d2978  3903701f  strb wzr, [x0, #0xdc]
  0085d297c  b9006808  str w8, [x0, #0x68]
  0085d2980  7901bc09  strh w9, [x0, #0xde]
  0085d2984  f84107fe  .inst 0xf84107fe
  0085d2988  d65f03c0  ret
```

### `public static Void RegisterDownload(DownloadPathRegister register) { }`

RVA `0x85d2990` → file `0x85ce990`

```
  0085d2990  f81d0ffe  .inst 0xf81d0ffe
  0085d2994  a90157f6  stp x22, x21, [sp, #16]
  0085d2998  a9024ff4  stp x20, x19, [sp, #32]
  0085d299c  d0031434  adrp x20, 0xe858000
  0085d29a0  3961aa88  ldrb w8, [x20, #0x86a]
  0085d29a4  aa0003f3  mov x19, x0
  0085d29a8  370001e8  tbnz x8, #0, 0x85d29e4
  0085d29ac  90016180  adrp x0, 0xb202000
  0085d29b0  f946b400  ldr x0, [x0, #0xd68]
  0085d29b4  97044c22  bl 0x46e5a3c
  0085d29b8  b0016180  adrp x0, 0xb203000
  0085d29bc  f9441800  ldr x0, [x0, #0x830]
```

### `public static Void Open(League league, Group group, Text text, String note, Action onClose) { }`

RVA `0x85d2aa8` → file `0x85ceaa8`

```
  0085d2aa8  d10143ff  sub sp, sp, #0x50
  0085d2aac  a90167fe  stp x30, x25, [sp, #16]
  0085d2ab0  a9025ff8  stp x24, x23, [sp, #32]
  0085d2ab4  a90357f6  stp x22, x21, [sp, #48]
  0085d2ab8  a9044ff4  stp x20, x19, [sp, #64]
  0085d2abc  d0031437  adrp x23, 0xe858000
  0085d2ac0  f90007e3  str x3, [sp, #0x8]
  0085d2ac4  900164d8  adrp x24, 0xb26a000
  0085d2ac8  900164d9  adrp x25, 0xb26a000
  0085d2acc  3961aee8  ldrb w8, [x23, #0x86b]
  0085d2ad0  f9425718  ldr x24, [x24, #0x4a8]
  0085d2ad4  f9425b39  ldr x25, [x25, #0x4b0]
```

## Cysharp.Text.Int32

### `public Int32 CompareTo(Object value) { }`

RVA `0x711ee8c` → file `0x711ae8c`

```
  00711ee8c  a9be57fe  stp x30, x21, [sp, #-32]
  00711ee90  a9014ff4  stp x20, x19, [sp, #16]
  00711ee94  f003b995  adrp x21, 0xe851000
  00711ee98  3948a6a8  ldrb w8, [x21, #0x229]
  00711ee9c  aa0103f4  mov x20, x1
  00711eea0  aa0003f3  mov x19, x0
  00711eea4  370000c8  tbnz x8, #0, 0x711eebc
  00711eea8  d0020660  adrp x0, 0xb1ec000
  00711eeac  f947e800  ldr x0, [x0, #0xfd0]
  00711eeb0  97571ae3  bl 0x46e5a3c
  00711eeb4  52800028  movz w8, #0x1
  00711eeb8  3908a6a8  strb w8, [x21, #0x229]
```

### `public Int32 CompareTo(Int32 value) { }`

RVA `0x711ef58` → file `0x711af58`

```
  00711ef58  b9400008  ldr w8, [x0]
  00711ef5c  6b01011f  sub wzr, w8, w1
  00711ef60  5400006a  b.ge 0x711ef6c
  00711ef64  12800000  movn w0, #0x0
  00711ef68  d65f03c0  ret
```

### `public override Boolean Equals(Object obj) { }`

RVA `0x711ef74` → file `0x711af74`

```
  00711ef74  a9be57fe  stp x30, x21, [sp, #-32]
  00711ef78  a9014ff4  stp x20, x19, [sp, #16]
  00711ef7c  f003b995  adrp x21, 0xe851000
  00711ef80  3948aaa8  ldrb w8, [x21, #0x22a]
  00711ef84  aa0103f3  mov x19, x1
  00711ef88  aa0003f4  mov x20, x0
  00711ef8c  370000c8  tbnz x8, #0, 0x711efa4
  00711ef90  d0020660  adrp x0, 0xb1ec000
  00711ef94  f947e800  ldr x0, [x0, #0xfd0]
  00711ef98  97571aa9  bl 0x46e5a3c
  00711ef9c  52800028  movz w8, #0x1
  00711efa0  3908aaa8  strb w8, [x21, #0x22a]
```

### `public Boolean Equals(Int32 obj) { }`

RVA `0x711efec` → file `0x711afec`

```
  00711efec  b9400008  ldr w8, [x0]
  00711eff0  6b01011f  sub wzr, w8, w1
  00711eff4  1a9f17e0  csel w0, wzr, wzr, ne
  00711eff8  d65f03c0  ret
```

### `public override Int32 GetHashCode() { }`

RVA `0x711effc` → file `0x711affc`

```
  00711effc  b9400000  ldr w0, [x0]
  00711f000  d65f03c0  ret
```

## DG.Tweening.Core.TargetType

### `public Void .ctor() { }`

RVA `0x7479298` → file `0x7475298`

```
  007479298  a9bf4ffe  stp x30, x19, [sp, #-16]
  00747929c  aa1f03e1  mov x1, xzr
  0074792a0  aa0003f3  mov x19, x0
  0074792a4  97f3a8c4  bl 0x71635b4
  0074792a8  52800068  movz w8, #0x3
  0074792ac  b9001268  str w8, [x19, #0x10]
  0074792b0  a8c14ffe  ldp x30, x19, [sp, #16]!
  0074792b4  d65f03c0  ret
```

### `public Void .ctor() { }`

RVA `0x74792b8` → file `0x74752b8`

```
  0074792b8  a9bf4ffe  stp x30, x19, [sp, #-16]
  0074792bc  aa1f03e1  mov x1, xzr
  0074792c0  aa0003f3  mov x19, x0
  0074792c4  97f3a8bc  bl 0x71635b4
  0074792c8  52800088  movz w8, #0x4
  0074792cc  b9001268  str w8, [x19, #0x10]
  0074792d0  a8c14ffe  ldp x30, x19, [sp, #16]!
  0074792d4  d65f03c0  ret
```

### `public Void .ctor() { }`

RVA `0x74792d8` → file `0x74752d8`

```
  0074792d8  a9bf4ffe  stp x30, x19, [sp, #-16]
  0074792dc  aa1f03e1  mov x1, xzr
  0074792e0  aa0003f3  mov x19, x0
  0074792e4  97f3a8b4  bl 0x71635b4
  0074792e8  528000a8  movz w8, #0x5
  0074792ec  b9001268  str w8, [x19, #0x10]
  0074792f0  a8c14ffe  ldp x30, x19, [sp, #16]!
  0074792f4  d65f03c0  ret
```

### `public Void .ctor() { }`

RVA `0x74792f8` → file `0x74752f8`

```
  0074792f8  a9bf4ffe  stp x30, x19, [sp, #-16]
  0074792fc  52800028  movz w8, #0x1
  007479300  4f03f600  .inst 0x4f03f600
  007479304  aa1f03e1  mov x1, xzr
  007479308  aa0003f3  mov x19, x0
  00747930c  b9003008  str w8, [x0, #0x30]
  007479310  3c838000  .inst 0x3c838000
  007479314  97f3a8a8  bl 0x71635b4
  007479318  52800788  movz w8, #0x3c
  00747931c  b9001268  str w8, [x19, #0x10]
  007479320  a8c14ffe  ldp x30, x19, [sp, #16]!
  007479324  d65f03c0  ret
```

### `public Void .ctor() { }`

RVA `0x7479328` → file `0x7475328`

```
  007479328  a9bf4ffe  stp x30, x19, [sp, #-16]
  00747932c  52800028  movz w8, #0x1
  007479330  aa1f03e1  mov x1, xzr
  007479334  aa0003f3  mov x19, x0
  007479338  b9004008  str w8, [x0, #0x40]
  00747933c  97f3a89e  bl 0x71635b4
  007479340  528007a8  movz w8, #0x3d
  007479344  b9001268  str w8, [x19, #0x10]
  007479348  a8c14ffe  ldp x30, x19, [sp, #16]!
  00747934c  d65f03c0  ret
```

## Daily

### `public static String GetDifficultySpritePath(Difficulty diff) { }`

RVA `0x9091d04` → file `0x908dd04`

```
  009091d04  f81e0ffe  .inst 0xf81e0ffe
  009091d08  a9014ff4  stp x20, x19, [sp, #16]
  009091d0c  d002be74  adrp x20, 0xe85f000
  009091d10  395c7688  ldrb w8, [x20, #0x71d]
  009091d14  2a0003f3  mov w19, w0
  009091d18  37000248  tbnz x8, #0, 0x9091d60
  009091d1c  d0011140  adrp x0, 0xb2bb000
  009091d20  f947e800  ldr x0, [x0, #0xfd0]
  009091d24  96d94f46  bl 0x46e5a3c
  009091d28  d0011140  adrp x0, 0xb2bb000
  009091d2c  f947ec00  ldr x0, [x0, #0xfd8]
  009091d30  96d94f43  bl 0x46e5a3c
```

### `public static String GetTrainingButtonSpritePath(Boolean isTap) { }`

RVA `0x9091d94` → file `0x908dd94`

```
  009091d94  d10103ff  sub sp, sp, #0x40
  009091d98  a9015ffe  stp x30, x23, [sp, #16]
  009091d9c  a90257f6  stp x22, x21, [sp, #32]
  009091da0  a9034ff4  stp x20, x19, [sp, #48]
  009091da4  d002be74  adrp x20, 0xe85f000
  009091da8  d0011157  adrp x23, 0xb2bb000
  009091dac  f0010ad6  adrp x22, 0xb1ec000
  009091db0  d0010b95  adrp x21, 0xb203000
  009091db4  395c7a88  ldrb w8, [x20, #0x71e]
  009091db8  f947fef7  ldr x23, [x23, #0xff8]
  009091dbc  f947ead6  ldr x22, [x22, #0xfd0]
  009091dc0  f947deb5  ldr x21, [x21, #0xfb8]
```

### `public static String GetHomeTalkIconSpritePath(Boolean isBirthday) { }`

RVA `0x9091e4c` → file `0x908de4c`

```
  009091e4c  d10103ff  sub sp, sp, #0x40
  009091e50  a9015ffe  stp x30, x23, [sp, #16]
  009091e54  a90257f6  stp x22, x21, [sp, #32]
  009091e58  a9034ff4  stp x20, x19, [sp, #48]
  009091e5c  d002be73  adrp x19, 0xe85f000
  009091e60  f0011157  adrp x23, 0xb2bc000
  009091e64  f0010ad6  adrp x22, 0xb1ec000
  009091e68  d0010b95  adrp x21, 0xb203000
  009091e6c  395c7e68  ldrb w8, [x19, #0x71f]
  009091e70  f94002f7  ldr x23, [x23]
  009091e74  f947ead6  ldr x22, [x22, #0xfd0]
  009091e78  f947deb5  ldr x21, [x21, #0xfb8]
```

### `public static String GetHomeNotifyIconSpritePath(Boolean isBirthday) { }`

RVA `0x9091f0c` → file `0x908df0c`

```
  009091f0c  d10103ff  sub sp, sp, #0x40
  009091f10  a9015ffe  stp x30, x23, [sp, #16]
  009091f14  a90257f6  stp x22, x21, [sp, #32]
  009091f18  a9034ff4  stp x20, x19, [sp, #48]
  009091f1c  d002be73  adrp x19, 0xe85f000
  009091f20  f0011157  adrp x23, 0xb2bc000
  009091f24  f0010ad6  adrp x22, 0xb1ec000
  009091f28  d0010b95  adrp x21, 0xb203000
  009091f2c  395c8268  ldrb w8, [x19, #0x720]
  009091f30  f94006f7  ldr x23, [x23, #0x8]
  009091f34  f947ead6  ldr x22, [x22, #0xfd0]
  009091f38  f947deb5  ldr x21, [x21, #0xfb8]
```

### `public static String GetRankNumBigPath(Int32 num) { }`

RVA `0x9091fcc` → file `0x908dfcc`

```
  009091fcc  d100c3ff  sub sp, sp, #0x30
  009091fd0  a90157fe  stp x30, x21, [sp, #16]
  009091fd4  a9024ff4  stp x20, x19, [sp, #32]
  009091fd8  d002be75  adrp x21, 0xe85f000
  009091fdc  d0011154  adrp x20, 0xb2bb000
  009091fe0  395c86a8  ldrb w8, [x21, #0x721]
  009091fe4  f945de94  ldr x20, [x20, #0xbb8]
  009091fe8  2a0003f3  mov w19, w0
  009091fec  37000188  tbnz x8, #0, 0x909201c
  009091ff0  d0011140  adrp x0, 0xb2bb000
  009091ff4  f945dc00  ldr x0, [x0, #0xbb8]
  009091ff8  96d94e91  bl 0x46e5a3c
```

## Effect

### `public Boolean get_IsClearOnPlayCutInSupport() { }`

RVA `0x871996c` → file `0x871596c`

```
  00871996c  39414000  ldrb w0, [x0, #0x50]
  008719970  d65f03c0  ret
```

### `private Void set_IsClearOnPlayCutInSupport(Boolean value) { }`

RVA `0x8719974` → file `0x8715974`

```
  008719974  12000028  .inst 0x12000028
  008719978  39014008  strb w8, [x0, #0x50]
  00871997c  d65f03c0  ret
```

### `public Void Initialize(GameObject ins, LayerIndex layer, String seCueName, Boolean isClearOnPlayCutInSupport) `

RVA `0x8719980` → file `0x8715980`

```
  008719980  a9bc67fe  stp x30, x25, [sp, #-64]
  008719984  a9015ff8  stp x24, x23, [sp, #16]
  008719988  a90257f6  stp x22, x21, [sp, #32]
  00871998c  a9034ff4  stp x20, x19, [sp, #48]
  008719990  90030a19  adrp x25, 0xe859000
  008719994  f0015758  adrp x24, 0xb204000
  008719998  3956a728  ldrb w8, [x25, #0x5a9]
  00871999c  f942bb18  ldr x24, [x24, #0x570]
  0087199a0  2a0403f3  mov w19, w4
  0087199a4  aa0303f4  mov x20, x3
  0087199a8  2a0203f6  mov w22, w2
  0087199ac  aa0103f7  mov x23, x1
```

### `public Void Destroy() { }`

RVA `0x8719be8` → file `0x8715be8`

```
  008719be8  a9be57fe  stp x30, x21, [sp, #-32]
  008719bec  a9014ff4  stp x20, x19, [sp, #16]
  008719bf0  90030a14  adrp x20, 0xe859000
  008719bf4  b00156f5  adrp x21, 0xb1f6000
  008719bf8  3956aa88  ldrb w8, [x20, #0x5aa]
  008719bfc  f947f2b5  ldr x21, [x21, #0xfe0]
  008719c00  aa0003f3  mov x19, x0
  008719c04  370000c8  tbnz x8, #0, 0x8719c1c
  008719c08  b00156e0  adrp x0, 0xb1f6000
  008719c0c  f947f000  ldr x0, [x0, #0xfe0]
  008719c10  96ff2f8b  bl 0x46e5a3c
  008719c14  52800028  movz w8, #0x1
```

### `public Void SetLayer() { }`

RVA `0x8719aec` → file `0x8715aec`

```
  008719aec  f9401008  ldr x8, [x0, #0x20]
  008719af0  b9404001  ldr w1, [x0, #0x40]
  008719af4  aa1f03e2  mov x2, xzr
  008719af8  aa0803e0  mov x0, x8
  008719afc  1445acb5  b 0x9884dd0
  008719b00  a9bc67fe  stp x30, x25, [sp, #-64]
  008719b04  a9015ff8  stp x24, x23, [sp, #16]
  008719b08  a90257f6  stp x22, x21, [sp, #32]
  008719b0c  a9034ff4  stp x20, x19, [sp, #48]
  008719b10  90030a15  adrp x21, 0xe859000
  008719b14  3956b6a8  ldrb w8, [x21, #0x5ad]
  008719b18  2a0103f4  mov w20, w1
```

## EffectCategory

### `public Void .ctor(MasterSingleModeDatabase db) { }`

RVA `0x95af580` → file `0x95ab580`

```
  0095af580  a9bc67fe  stp x30, x25, [sp, #-64]
  0095af584  a9015ff8  stp x24, x23, [sp, #16]
  0095af588  a90257f6  stp x22, x21, [sp, #32]
  0095af58c  a9034ff4  stp x20, x19, [sp, #48]
  0095af590  900295b9  adrp x25, 0xe863000
  0095af594  f000e9b8  adrp x24, 0xb2e6000
  0095af598  f000e9b5  adrp x21, 0xb2e6000
  0095af59c  f000e9b7  adrp x23, 0xb2e6000
  0095af5a0  f000e9b6  adrp x22, 0xb2e6000
  0095af5a4  39541328  ldrb w8, [x25, #0x504]
  0095af5a8  f9471b18  ldr x24, [x24, #0xe30]
  0095af5ac  f9471eb5  ldr x21, [x21, #0xe38]
```

### `public SingleMode09ChipEffect Get(Int32 id) { }`

RVA `0x95af654` → file `0x95ab654`

```
  0095af654  d100c3ff  sub sp, sp, #0x30
  0095af658  a90157fe  stp x30, x21, [sp, #16]
  0095af65c  a9024ff4  stp x20, x19, [sp, #32]
  0095af660  900295b5  adrp x21, 0xe863000
  0095af664  395416a8  ldrb w8, [x21, #0x505]
  0095af668  2a0103f3  mov w19, w1
  0095af66c  aa0003f4  mov x20, x0
  0095af670  370002a8  tbnz x8, #0, 0x95af6c4
  0095af674  f000e9a0  adrp x0, 0xb2e6000
  0095af678  f9472800  ldr x0, [x0, #0xe50]
  0095af67c  96c4d8f0  bl 0x46e5a3c
  0095af680  f000e9a0  adrp x0, 0xb2e6000
```

### `private SingleMode09ChipEffect _SelectOne(Int32 id) { }`

RVA `0x95af7b8` → file `0x95ab7b8`

```
  0095af7b8  d101c3ff  sub sp, sp, #0x70
  0095af7bc  a9017bfd  stp x29, x30, [sp, #16]
  0095af7c0  a9026ffc  stp x28, x27, [sp, #32]
  0095af7c4  a90367fa  stp x26, x25, [sp, #48]
  0095af7c8  a9045ff8  stp x24, x23, [sp, #64]
  0095af7cc  a90557f6  stp x22, x21, [sp, #80]
  0095af7d0  a9064ff4  stp x20, x19, [sp, #96]
  0095af7d4  900295b5  adrp x21, 0xe863000
  0095af7d8  39541aa8  ldrb w8, [x21, #0x506]
  0095af7dc  2a0103f3  mov w19, w1
  0095af7e0  aa0003f4  mov x20, x0
  0095af7e4  370000c8  tbnz x8, #0, 0x95af7fc
```

### `public SingleMode09ChipEffect GetWithChipId(Int32 chipId) { }`

RVA `0x95af9e4` → file `0x95ab9e4`

```
  0095af9e4  a9be57fe  stp x30, x21, [sp, #-32]
  0095af9e8  a9014ff4  stp x20, x19, [sp, #16]
  0095af9ec  900295b5  adrp x21, 0xe863000
  0095af9f0  39541ea8  ldrb w8, [x21, #0x507]
  0095af9f4  2a0103f4  mov w20, w1
  0095af9f8  aa0003f3  mov x19, x0
  0095af9fc  37000188  tbnz x8, #0, 0x95afa2c
  0095afa00  f000e9a0  adrp x0, 0xb2e6000
  0095afa04  f9472800  ldr x0, [x0, #0xe50]
  0095afa08  96c4d80d  bl 0x46e5a3c
  0095afa0c  f000e9a0  adrp x0, 0xb2e6000
  0095afa10  f9473400  ldr x0, [x0, #0xe68]
```

### `private SingleMode09ChipEffect _SelectWithChipId(Int32 chipId) { }`

RVA `0x95afacc` → file `0x95abacc`

```
  0095afacc  a9be57fe  stp x30, x21, [sp, #-32]
  0095afad0  a9014ff4  stp x20, x19, [sp, #16]
  0095afad4  f9400800  ldr x0, [x0, #0x10]
  0095afad8  b40003c0  cbz x0, 0x95afb50
  0095afadc  2a0103f3  mov w19, w1
  0095afae0  aa1f03e1  mov x1, xzr
  0095afae4  97f02222  bl 0x91b836c
  0095afae8  b40002a0  cbz x0, 0x95afb3c
  0095afaec  52800021  movz w1, #0x1
  0095afaf0  2a1303e2  mov w2, w19
  0095afaf4  aa1f03e3  mov x3, xzr
  0095afaf8  aa0003f4  mov x20, x0
```

## EffectId

### `public Boolean get_IsPlayed() { }`

RVA `0x93acf88` → file `0x93a8f88`

```
  0093acf88  39404000  ldrb w0, [x0, #0x10]
  0093acf8c  d65f03c0  ret
```

### `public Void set_IsPlayed(Boolean value) { }`

RVA `0x93acf90` → file `0x93a8f90`

```
  0093acf90  12000028  .inst 0x12000028
  0093acf94  39004008  strb w8, [x0, #0x10]
  0093acf98  d65f03c0  ret
```

### `public Int32 get_Id() { }`

RVA `0x93acf9c` → file `0x93a8f9c`

```
  0093acf9c  b9401400  ldr w0, [x0, #0x14]
  0093acfa0  d65f03c0  ret
```

### `public Single get_StartSec() { }`

RVA `0x93acfa4` → file `0x93a8fa4`

```
  0093acfa4  bd401800  ldr s0, [x0, #0x6]
  0093acfa8  d65f03c0  ret
```

### `public String get_Path() { }`

RVA `0x93acfac` → file `0x93a8fac`

```
  0093acfac  f9401000  ldr x0, [x0, #0x20]
  0093acfb0  d65f03c0  ret
```

## Evaluation

### `public Int32 get_TargetId() { }`

RVA `0x9faed28` → file `0x9faad28`

```
  009faed28  d10183ff  sub sp, sp, #0x60
  009faed2c  a90457fe  stp x30, x21, [sp, #64]
  009faed30  a9054ff4  stp x20, x19, [sp, #80]
  009faed34  900245f5  adrp x21, 0xe86a000
  009faed38  900092b4  adrp x20, 0xb202000
  009faed3c  39431aa8  ldrb w8, [x21, #0xc6]
  009faed40  f9430a94  ldr x20, [x20, #0x610]
  009faed44  aa0003f3  mov x19, x0
  009faed48  370000c8  tbnz x8, #0, 0x9faed60
  009faed4c  900092a0  adrp x0, 0xb202000
  009faed50  f9430800  ldr x0, [x0, #0x610]
  009faed54  969cdb3a  bl 0x46e5a3c
```

### `public Int32 get_Value() { }`

RVA `0x9fbc504` → file `0x9fb8504`

```
  009fbc504  d10183ff  sub sp, sp, #0x60
  009fbc508  a90457fe  stp x30, x21, [sp, #64]
  009fbc50c  a9054ff4  stp x20, x19, [sp, #80]
  009fbc510  d0024575  adrp x21, 0xe86a000
  009fbc514  d0009234  adrp x20, 0xb202000
  009fbc518  39431ea8  ldrb w8, [x21, #0xc7]
  009fbc51c  f9430a94  ldr x20, [x20, #0x610]
  009fbc520  aa0003f3  mov x19, x0
  009fbc524  370000c8  tbnz x8, #0, 0x9fbc53c
  009fbc528  d0009220  adrp x0, 0xb202000
  009fbc52c  f9430800  ldr x0, [x0, #0x610]
  009fbc530  969ca543  bl 0x46e5a3c
```

### `public Boolean get_IsOuting() { }`

RVA `0x9fbc588` → file `0x9fb8588`

```
  009fbc588  a9be57fe  stp x30, x21, [sp, #-32]
  009fbc58c  a9014ff4  stp x20, x19, [sp, #16]
  009fbc590  d0024575  adrp x21, 0xe86a000
  009fbc594  d0009234  adrp x20, 0xb202000
  009fbc598  394322a8  ldrb w8, [x21, #0xc8]
  009fbc59c  f942fe94  ldr x20, [x20, #0x5f8]
  009fbc5a0  aa0003f3  mov x19, x0
  009fbc5a4  370000c8  tbnz x8, #0, 0x9fbc5bc
  009fbc5a8  d0009220  adrp x0, 0xb202000
  009fbc5ac  f942fc00  ldr x0, [x0, #0x5f8]
  009fbc5b0  969ca523  bl 0x46e5a3c
  009fbc5b4  52800028  movz w8, #0x1
```

### `public Int32 get_StoryStep() { }`

RVA `0x9fbc5ec` → file `0x9fb85ec`

```
  009fbc5ec  d10183ff  sub sp, sp, #0x60
  009fbc5f0  a90457fe  stp x30, x21, [sp, #64]
  009fbc5f4  a9054ff4  stp x20, x19, [sp, #80]
  009fbc5f8  d0024575  adrp x21, 0xe86a000
  009fbc5fc  d0009234  adrp x20, 0xb202000
  009fbc600  394326a8  ldrb w8, [x21, #0xc9]
  009fbc604  f9430a94  ldr x20, [x20, #0x610]
  009fbc608  aa0003f3  mov x19, x0
  009fbc60c  370000c8  tbnz x8, #0, 0x9fbc624
  009fbc610  d0009220  adrp x0, 0xb202000
  009fbc614  f9430800  ldr x0, [x0, #0x610]
  009fbc618  969ca509  bl 0x46e5a3c
```

### `public Boolean get_IsAppear() { }`

RVA `0x9fbc670` → file `0x9fb8670`

```
  009fbc670  a9be57fe  stp x30, x21, [sp, #-32]
  009fbc674  a9014ff4  stp x20, x19, [sp, #16]
  009fbc678  d0024575  adrp x21, 0xe86a000
  009fbc67c  d0009234  adrp x20, 0xb202000
  009fbc680  39432aa8  ldrb w8, [x21, #0xca]
  009fbc684  f942fe94  ldr x20, [x20, #0x5f8]
  009fbc688  aa0003f3  mov x19, x0
  009fbc68c  370000c8  tbnz x8, #0, 0x9fbc6a4
  009fbc690  d0009220  adrp x0, 0xb202000
  009fbc694  f942fc00  ldr x0, [x0, #0x5f8]
  009fbc698  969ca4e9  bl 0x46e5a3c
  009fbc69c  52800028  movz w8, #0x1
```

## EventChoiceBranchReward

### `public EventChoiceRewardGainParam[] get_GainParamArray() { }`

RVA `0x9f95d44` → file `0x9f91d44`

```
  009f95d44  f9400800  ldr x0, [x0, #0x10]
  009f95d48  d65f03c0  ret
```

### `public Void .ctor(EventChoiceReward srcData) { }`

RVA `0x9f95c08` → file `0x9f91c08`

```
  009f95c08  a9bc67fe  stp x30, x25, [sp, #-64]
  009f95c0c  a9015ff8  stp x24, x23, [sp, #16]
  009f95c10  a90257f6  stp x22, x21, [sp, #32]
  009f95c14  a9034ff4  stp x20, x19, [sp, #48]
  009f95c18  900246b5  adrp x21, 0xe869000
  009f95c1c  397ccaa8  ldrb w8, [x21, #0xf32]
  009f95c20  aa0103f4  mov x20, x1
  009f95c24  aa0003f3  mov x19, x0
  009f95c28  37000248  tbnz x8, #0, 0x9f95c70
  009f95c2c  90009d60  adrp x0, 0xb341000
  009f95c30  f9455800  ldr x0, [x0, #0xab0]
  009f95c34  969d3f82  bl 0x46e5a3c
```

### `public Int32 get_DisplayId() { }`

RVA `0x9f95f1c` → file `0x9f91f1c`

```
  009f95f1c  d10183ff  sub sp, sp, #0x60
  009f95f20  a90457fe  stp x30, x21, [sp, #64]
  009f95f24  a9054ff4  stp x20, x19, [sp, #80]
  009f95f28  900246b5  adrp x21, 0xe869000
  009f95f2c  b0009374  adrp x20, 0xb202000
  009f95f30  397cd6a8  ldrb w8, [x21, #0xf35]
  009f95f34  f9430a94  ldr x20, [x20, #0x610]
  009f95f38  aa0003f3  mov x19, x0
  009f95f3c  370000c8  tbnz x8, #0, 0x9f95f54
  009f95f40  b0009360  adrp x0, 0xb202000
  009f95f44  f9430800  ldr x0, [x0, #0x610]
  009f95f48  969d3ebd  bl 0x46e5a3c
```

### `public Int32 get_EffectValue0() { }`

RVA `0x9f95fa0` → file `0x9f91fa0`

```
  009f95fa0  d10183ff  sub sp, sp, #0x60
  009f95fa4  a90457fe  stp x30, x21, [sp, #64]
  009f95fa8  a9054ff4  stp x20, x19, [sp, #80]
  009f95fac  900246b5  adrp x21, 0xe869000
  009f95fb0  b0009374  adrp x20, 0xb202000
  009f95fb4  397cdaa8  ldrb w8, [x21, #0xf36]
  009f95fb8  f9430a94  ldr x20, [x20, #0x610]
  009f95fbc  aa0003f3  mov x19, x0
  009f95fc0  370000c8  tbnz x8, #0, 0x9f95fd8
  009f95fc4  b0009360  adrp x0, 0xb202000
  009f95fc8  f9430800  ldr x0, [x0, #0x610]
  009f95fcc  969d3e9c  bl 0x46e5a3c
```

### `public Int32 get_EffectValue1() { }`

RVA `0x9f96024` → file `0x9f92024`

```
  009f96024  d10183ff  sub sp, sp, #0x60
  009f96028  a90457fe  stp x30, x21, [sp, #64]
  009f9602c  a9054ff4  stp x20, x19, [sp, #80]
  009f96030  f0024695  adrp x21, 0xe869000
  009f96034  90009374  adrp x20, 0xb202000
  009f96038  397cdea8  ldrb w8, [x21, #0xf37]
  009f9603c  f9430a94  ldr x20, [x20, #0x610]
  009f96040  aa0003f3  mov x19, x0
  009f96044  370000c8  tbnz x8, #0, 0x9f9605c
  009f96048  90009360  adrp x0, 0xb202000
  009f9604c  f9430800  ldr x0, [x0, #0x610]
  009f96050  969d3e7b  bl 0x46e5a3c
```

## EventChoiceRewardGainParam

### `public Int32 get_DisplayId() { }`

RVA `0x9f95f1c` → file `0x9f91f1c`

```
  009f95f1c  d10183ff  sub sp, sp, #0x60
  009f95f20  a90457fe  stp x30, x21, [sp, #64]
  009f95f24  a9054ff4  stp x20, x19, [sp, #80]
  009f95f28  900246b5  adrp x21, 0xe869000
  009f95f2c  b0009374  adrp x20, 0xb202000
  009f95f30  397cd6a8  ldrb w8, [x21, #0xf35]
  009f95f34  f9430a94  ldr x20, [x20, #0x610]
  009f95f38  aa0003f3  mov x19, x0
  009f95f3c  370000c8  tbnz x8, #0, 0x9f95f54
  009f95f40  b0009360  adrp x0, 0xb202000
  009f95f44  f9430800  ldr x0, [x0, #0x610]
  009f95f48  969d3ebd  bl 0x46e5a3c
```

### `public Int32 get_EffectValue0() { }`

RVA `0x9f95fa0` → file `0x9f91fa0`

```
  009f95fa0  d10183ff  sub sp, sp, #0x60
  009f95fa4  a90457fe  stp x30, x21, [sp, #64]
  009f95fa8  a9054ff4  stp x20, x19, [sp, #80]
  009f95fac  900246b5  adrp x21, 0xe869000
  009f95fb0  b0009374  adrp x20, 0xb202000
  009f95fb4  397cdaa8  ldrb w8, [x21, #0xf36]
  009f95fb8  f9430a94  ldr x20, [x20, #0x610]
  009f95fbc  aa0003f3  mov x19, x0
  009f95fc0  370000c8  tbnz x8, #0, 0x9f95fd8
  009f95fc4  b0009360  adrp x0, 0xb202000
  009f95fc8  f9430800  ldr x0, [x0, #0x610]
  009f95fcc  969d3e9c  bl 0x46e5a3c
```

### `public Int32 get_EffectValue1() { }`

RVA `0x9f96024` → file `0x9f92024`

```
  009f96024  d10183ff  sub sp, sp, #0x60
  009f96028  a90457fe  stp x30, x21, [sp, #64]
  009f9602c  a9054ff4  stp x20, x19, [sp, #80]
  009f96030  f0024695  adrp x21, 0xe869000
  009f96034  90009374  adrp x20, 0xb202000
  009f96038  397cdea8  ldrb w8, [x21, #0xf37]
  009f9603c  f9430a94  ldr x20, [x20, #0x610]
  009f96040  aa0003f3  mov x19, x0
  009f96044  370000c8  tbnz x8, #0, 0x9f9605c
  009f96048  90009360  adrp x0, 0xb202000
  009f9604c  f9430800  ldr x0, [x0, #0x610]
  009f96050  969d3e7b  bl 0x46e5a3c
```

### `public Int32 get_EffectValue2() { }`

RVA `0x9f960a8` → file `0x9f920a8`

```
  009f960a8  d10183ff  sub sp, sp, #0x60
  009f960ac  a90457fe  stp x30, x21, [sp, #64]
  009f960b0  a9054ff4  stp x20, x19, [sp, #80]
  009f960b4  f0024695  adrp x21, 0xe869000
  009f960b8  90009374  adrp x20, 0xb202000
  009f960bc  397ce2a8  ldrb w8, [x21, #0xf38]
  009f960c0  f9430a94  ldr x20, [x20, #0x610]
  009f960c4  aa0003f3  mov x19, x0
  009f960c8  370000c8  tbnz x8, #0, 0x9f960e0
  009f960cc  90009360  adrp x0, 0xb202000
  009f960d0  f9430800  ldr x0, [x0, #0x610]
  009f960d4  969d3e5a  bl 0x46e5a3c
```

### `public Void .ctor(EventChoiceRewardGainParam srcData) { }`

RVA `0x9f95e08` → file `0x9f91e08`

```
  009f95e08  d10303ff  sub sp, sp, #0xc0
  009f95e0c  a90a57fe  stp x30, x21, [sp, #160]
  009f95e10  a90b4ff4  stp x20, x19, [sp, #176]
  009f95e14  900246b5  adrp x21, 0xe869000
  009f95e18  397ce6a8  ldrb w8, [x21, #0xf39]
  009f95e1c  aa0103f4  mov x20, x1
  009f95e20  aa0003f3  mov x19, x0
  009f95e24  370000c8  tbnz x8, #0, 0x9f95e3c
  009f95e28  b0009360  adrp x0, 0xb202000
  009f95e2c  f9430800  ldr x0, [x0, #0x610]
  009f95e30  969d3f03  bl 0x46e5a3c
  009f95e34  52800028  movz w8, #0x1
```

## Gallop.Cryptographer

### `private static Int32 Random() { }`

RVA `0x984cc14` → file `0x9848c14`

```
  00984cc14  f81e0ffe  .inst 0xf81e0ffe
  00984cc18  a9014ff4  stp x20, x19, [sp, #16]
  00984cc1c  900280d4  adrp x20, 0xe864000
  00984cc20  d000d573  adrp x19, 0xb2fa000
  00984cc24  397a3e88  ldrb w8, [x20, #0xe8f]
  00984cc28  f9431673  ldr x19, [x19, #0x628]
  00984cc2c  370000c8  tbnz x8, #0, 0x984cc44
  00984cc30  d000d560  adrp x0, 0xb2fa000
  00984cc34  f9431400  ldr x0, [x0, #0x628]
  00984cc38  96ba6381  bl 0x46e5a3c
  00984cc3c  52800028  movz w8, #0x1
  00984cc40  393a3e88  strb w8, [x20, #0xe8f]
```

### `public static String GenerateIvString() { }`

RVA `0x984cc84` → file `0x9848c84`

```
  00984cc84  d10103ff  sub sp, sp, #0x40
  00984cc88  a9015ffe  stp x30, x23, [sp, #16]
  00984cc8c  a90257f6  stp x22, x21, [sp, #32]
  00984cc90  a9034ff4  stp x20, x19, [sp, #48]
  00984cc94  900280d4  adrp x20, 0xe864000
  00984cc98  9000ccf3  adrp x19, 0xb1e8000
  00984cc9c  397a4288  ldrb w8, [x20, #0xe90]
  00984cca0  f9454e73  ldr x19, [x19, #0xa98]
  00984cca4  370001e8  tbnz x8, #0, 0x984cce0
  00984cca8  d000d560  adrp x0, 0xb2fa000
  00984ccac  f9431400  ldr x0, [x0, #0x628]
  00984ccb0  96ba6363  bl 0x46e5a3c
```

### `public static String GenerateKeyString() { }`

RVA `0x984c180` → file `0x9848180`

```
  00984c180  f81c0ffe  .inst 0xf81c0ffe
  00984c184  a9015ff8  stp x24, x23, [sp, #16]
  00984c188  a90257f6  stp x22, x21, [sp, #32]
  00984c18c  a9034ff4  stp x20, x19, [sp, #48]
  00984c190  900280d4  adrp x20, 0xe864000
  00984c194  9000ccf3  adrp x19, 0xb1e8000
  00984c198  397a4688  ldrb w8, [x20, #0xe91]
  00984c19c  f9454e73  ldr x19, [x19, #0xa98]
  00984c1a0  37000248  tbnz x8, #0, 0x984c1e8
  00984c1a4  f000ccc0  adrp x0, 0xb1e7000
  00984c1a8  f9429400  ldr x0, [x0, #0x528]
  00984c1ac  96ba6624  bl 0x46e5a3c
```

### `public static String Encode(String dat) { }`

RVA `0x984b13c` → file `0x984713c`

```
  00984b13c  d10183ff  sub sp, sp, #0x60
  00984b140  a9016ffe  stp x30, x27, [sp, #16]
  00984b144  a90267fa  stp x26, x25, [sp, #32]
  00984b148  a9035ff8  stp x24, x23, [sp, #48]
  00984b14c  a90457f6  stp x22, x21, [sp, #64]
  00984b150  a9054ff4  stp x20, x19, [sp, #80]
  00984b154  b00280d4  adrp x20, 0xe864000
  00984b158  397a4a88  ldrb w8, [x20, #0xe92]
  00984b15c  aa0003f3  mov x19, x0
  00984b160  370002a8  tbnz x8, #0, 0x984b1b4
  00984b164  d000cd00  adrp x0, 0xb1ed000
  00984b168  f940cc00  ldr x0, [x0, #0x198]
```

### `public static String Decode(String dat) { }`

RVA `0x984a8a8` → file `0x98468a8`

```
  00984a8a8  d10143ff  sub sp, sp, #0x50
  00984a8ac  a90167fe  stp x30, x25, [sp, #16]
  00984a8b0  a9025ff8  stp x24, x23, [sp, #32]
  00984a8b4  a90357f6  stp x22, x21, [sp, #48]
  00984a8b8  a9044ff4  stp x20, x19, [sp, #64]
  00984a8bc  d00280d3  adrp x19, 0xe864000
  00984a8c0  397a4e68  ldrb w8, [x19, #0xe93]
  00984a8c4  aa0003f5  mov x21, x0
  00984a8c8  37000188  tbnz x8, #0, 0x984a8f8
  00984a8cc  f000cd00  adrp x0, 0xb1ed000
  00984a8d0  f940cc00  ldr x0, [x0, #0x198]
  00984a8d4  96ba6c5a  bl 0x46e5a3c
```

## Gallop.EventChoiceRewardGainParam

### `public Int32 get_DisplayId() { }`

RVA `0x9f95f1c` → file `0x9f91f1c`

```
  009f95f1c  d10183ff  sub sp, sp, #0x60
  009f95f20  a90457fe  stp x30, x21, [sp, #64]
  009f95f24  a9054ff4  stp x20, x19, [sp, #80]
  009f95f28  900246b5  adrp x21, 0xe869000
  009f95f2c  b0009374  adrp x20, 0xb202000
  009f95f30  397cd6a8  ldrb w8, [x21, #0xf35]
  009f95f34  f9430a94  ldr x20, [x20, #0x610]
  009f95f38  aa0003f3  mov x19, x0
  009f95f3c  370000c8  tbnz x8, #0, 0x9f95f54
  009f95f40  b0009360  adrp x0, 0xb202000
  009f95f44  f9430800  ldr x0, [x0, #0x610]
  009f95f48  969d3ebd  bl 0x46e5a3c
```

### `public Int32 get_EffectValue0() { }`

RVA `0x9f95fa0` → file `0x9f91fa0`

```
  009f95fa0  d10183ff  sub sp, sp, #0x60
  009f95fa4  a90457fe  stp x30, x21, [sp, #64]
  009f95fa8  a9054ff4  stp x20, x19, [sp, #80]
  009f95fac  900246b5  adrp x21, 0xe869000
  009f95fb0  b0009374  adrp x20, 0xb202000
  009f95fb4  397cdaa8  ldrb w8, [x21, #0xf36]
  009f95fb8  f9430a94  ldr x20, [x20, #0x610]
  009f95fbc  aa0003f3  mov x19, x0
  009f95fc0  370000c8  tbnz x8, #0, 0x9f95fd8
  009f95fc4  b0009360  adrp x0, 0xb202000
  009f95fc8  f9430800  ldr x0, [x0, #0x610]
  009f95fcc  969d3e9c  bl 0x46e5a3c
```

### `public Int32 get_EffectValue1() { }`

RVA `0x9f96024` → file `0x9f92024`

```
  009f96024  d10183ff  sub sp, sp, #0x60
  009f96028  a90457fe  stp x30, x21, [sp, #64]
  009f9602c  a9054ff4  stp x20, x19, [sp, #80]
  009f96030  f0024695  adrp x21, 0xe869000
  009f96034  90009374  adrp x20, 0xb202000
  009f96038  397cdea8  ldrb w8, [x21, #0xf37]
  009f9603c  f9430a94  ldr x20, [x20, #0x610]
  009f96040  aa0003f3  mov x19, x0
  009f96044  370000c8  tbnz x8, #0, 0x9f9605c
  009f96048  90009360  adrp x0, 0xb202000
  009f9604c  f9430800  ldr x0, [x0, #0x610]
  009f96050  969d3e7b  bl 0x46e5a3c
```

### `public Int32 get_EffectValue2() { }`

RVA `0x9f960a8` → file `0x9f920a8`

```
  009f960a8  d10183ff  sub sp, sp, #0x60
  009f960ac  a90457fe  stp x30, x21, [sp, #64]
  009f960b0  a9054ff4  stp x20, x19, [sp, #80]
  009f960b4  f0024695  adrp x21, 0xe869000
  009f960b8  90009374  adrp x20, 0xb202000
  009f960bc  397ce2a8  ldrb w8, [x21, #0xf38]
  009f960c0  f9430a94  ldr x20, [x20, #0x610]
  009f960c4  aa0003f3  mov x19, x0
  009f960c8  370000c8  tbnz x8, #0, 0x9f960e0
  009f960cc  90009360  adrp x0, 0xb202000
  009f960d0  f9430800  ldr x0, [x0, #0x610]
  009f960d4  969d3e5a  bl 0x46e5a3c
```

### `public Void .ctor(EventChoiceRewardGainParam srcData) { }`

RVA `0x9f95e08` → file `0x9f91e08`

```
  009f95e08  d10303ff  sub sp, sp, #0xc0
  009f95e0c  a90a57fe  stp x30, x21, [sp, #160]
  009f95e10  a90b4ff4  stp x20, x19, [sp, #176]
  009f95e14  900246b5  adrp x21, 0xe869000
  009f95e18  397ce6a8  ldrb w8, [x21, #0xf39]
  009f95e1c  aa0103f4  mov x20, x1
  009f95e20  aa0003f3  mov x19, x0
  009f95e24  370000c8  tbnz x8, #0, 0x9f95e3c
  009f95e28  b0009360  adrp x0, 0xb202000
  009f95e2c  f9430800  ldr x0, [x0, #0x610]
  009f95e30  969d3f03  bl 0x46e5a3c
  009f95e34  52800028  movz w8, #0x1
```

## Gallop.GameSystem

### `public GameObject GetFunctionManagerRoot() { }`

RVA `0x98a8130` → file `0x98a4130`

```
  0098a8130  f9401400  ldr x0, [x0, #0x28]
  0098a8134  d65f03c0  ret
```

### `public SystemState get_State() { }`

RVA `0x98a8138` → file `0x98a4138`

```
  0098a8138  b9403000  ldr w0, [x0, #0x30]
  0098a813c  d65f03c0  ret
```

### `public Boolean get_IsColliderSyncTransform() { }`

RVA `0x98a8140` → file `0x98a4140`

```
  0098a8140  3940d000  ldrb w0, [x0, #0x34]
  0098a8144  d65f03c0  ret
```

### `public Void set_IsColliderSyncTransform(Boolean value) { }`

RVA `0x98a8148` → file `0x98a4148`

```
  0098a8148  f81d0ffe  .inst 0xf81d0ffe
  0098a814c  a90157f6  stp x22, x21, [sp, #16]
  0098a8150  a9024ff4  stp x20, x19, [sp, #32]
  0098a8154  b0027df6  adrp x22, 0xe865000
  0098a8158  39499ac8  ldrb w8, [x22, #0x266]
  0098a815c  2a0103f3  mov w19, w1
  0098a8160  aa0003f4  mov x20, x0
  0098a8164  12000035  .inst 0x12000035
  0098a8168  370000c8  tbnz x8, #0, 0x98a8180
  0098a816c  f000ca60  adrp x0, 0xb1f7000
  0098a8170  f9418000  ldr x0, [x0, #0x300]
  0098a8174  96b8f632  bl 0x46e5a3c
```

### `public Boolean get_IsOpenDownloadAllDialogWithTitle() { }`

RVA `0x98a81ec` → file `0x98a41ec`

```
  0098a81ec  3940d400  ldrb w0, [x0, #0x35]
  0098a81f0  d65f03c0  ret
```

## Gallop.HomeScene

### `public Void .ctor() { }`

RVA `0x88c96ec` → file `0x88c56ec`

```
  0088c96ec  aa1f03e1  mov x1, xzr
  0088c96f0  1440879c  b 0x98eb560
  0088c96f4  f9401000  ldr x0, [x0, #0x20]
  0088c96f8  d65f03c0  ret
```

### `public Void .ctor(Int32 <>1__state) { }`

RVA `0x88ca5f0` → file `0x88c65f0`

```
  0088ca5f0  f81e0ffe  .inst 0xf81e0ffe
  0088ca5f4  a9014ff4  stp x20, x19, [sp, #16]
  0088ca5f8  2a0103f3  mov w19, w1
  0088ca5fc  aa1f03e1  mov x1, xzr
  0088ca600  aa0003f4  mov x20, x0
  0088ca604  97a263ec  bl 0x71635b4
  0088ca608  b9001293  str w19, [x20, #0x10]
  0088ca60c  a9414ff4  ldp x20, x19, [sp, #16]
  0088ca610  f84207fe  .inst 0xf84207fe
  0088ca614  d65f03c0  ret
```

### `private Void System.IDisposable.Dispose() { }`

RVA `0x88cac48` → file `0x88c6c48`

```
  0088cac48  d65f03c0  ret
```

### `private Boolean MoveNext() { }`

RVA `0x88cac4c` → file `0x88c6c4c`

```
  0088cac4c  f81e0ffe  .inst 0xf81e0ffe
  0088cac50  a9014ff4  stp x20, x19, [sp, #16]
  0088cac54  9002fc94  adrp x20, 0xe85a000
  0088cac58  395eaa88  ldrb w8, [x20, #0x7aa]
  0088cac5c  aa0003f3  mov x19, x0
  0088cac60  370000c8  tbnz x8, #0, 0x88cac78
  0088cac64  90014dc0  adrp x0, 0xb282000
  0088cac68  f943d000  ldr x0, [x0, #0x7a0]
  0088cac6c  96f86b74  bl 0x46e5a3c
  0088cac70  52800028  movz w8, #0x1
  0088cac74  391eaa88  strb w8, [x20, #0x7aa]
  0088cac78  b9401268  ldr w8, [x19, #0x10]
```

### `private Object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }`

RVA `0x88cacdc` → file `0x88c6cdc`

```
  0088cacdc  f9400c00  ldr x0, [x0, #0x18]
  0088cace0  d65f03c0  ret
```

## Gallop.HttpHelper

### `public static Void Clear(HttpManager manager) { }`

RVA `0x98a9428` → file `0x98a5428`

```
  0098a9428  f81e0ffe  .inst 0xf81e0ffe
  0098a942c  a9014ff4  stp x20, x19, [sp, #16]
  0098a9430  90027df4  adrp x20, 0xe865000
  0098a9434  394c2288  ldrb w8, [x20, #0x308]
  0098a9438  aa0003f3  mov x19, x0
  0098a943c  370000c8  tbnz x8, #0, 0x98a9454
  0098a9440  f000c9e0  adrp x0, 0xb1e8000
  0098a9444  f9410c00  ldr x0, [x0, #0x218]
  0098a9448  96b8f17d  bl 0x46e5a3c
  0098a944c  52800028  movz w8, #0x1
  0098a9450  390c2288  strb w8, [x20, #0x308]
  0098a9454  b40001d3  cbz x19, 0x98a948c
```

### `public static Void Login(HttpManager manager, OnLoginFinish onLoginFinish) { }`

RVA `0x98b0ad8` → file `0x98acad8`

```
  0098b0ad8  d10103ff  sub sp, sp, #0x40
  0098b0adc  a90257fe  stp x30, x21, [sp, #32]
  0098b0ae0  a9034ff4  stp x20, x19, [sp, #48]
  0098b0ae4  b0027db3  adrp x19, 0xe865000
  0098b0ae8  b000d275  adrp x21, 0xb2fd000
  0098b0aec  394c2668  ldrb w8, [x19, #0x309]
  0098b0af0  f9411ab5  ldr x21, [x21, #0x230]
  0098b0af4  aa0103f4  mov x20, x1
  0098b0af8  37000248  tbnz x8, #0, 0x98b0b40
  0098b0afc  9000d260  adrp x0, 0xb2fc000
  0098b0b00  f9479800  ldr x0, [x0, #0xf30]
  0098b0b04  96b8d3ce  bl 0x46e5a3c
```

### `public static Void Signup(String credential, Int32 attestErrorCode, String attestErrorMessage, Action onSignup`

RVA `0x98aac98` → file `0x98a6c98`

```
  0098aac98  d10183ff  sub sp, sp, #0x60
  0098aac9c  a90267fe  stp x30, x25, [sp, #32]
  0098aaca0  a9035ff8  stp x24, x23, [sp, #48]
  0098aaca4  a90457f6  stp x22, x21, [sp, #64]
  0098aaca8  a9054ff4  stp x20, x19, [sp, #80]
  0098aacac  f0027dd7  adrp x23, 0xe865000
  0098aacb0  d000d299  adrp x25, 0xb2fc000
  0098aacb4  394c2ae8  ldrb w8, [x23, #0x30a]
  0098aacb8  f9479739  ldr x25, [x25, #0xf28]
  0098aacbc  aa0403f3  mov x19, x4
  0098aacc0  aa0303f8  mov x24, x3
  0098aacc4  aa0203f4  mov x20, x2
```

### `public static Void PreSignup(Action`1 onSuccess, Action`4 errorHook) { }`

RVA `0x98b1068` → file `0x98ad068`

```
  0098b1068  d10143ff  sub sp, sp, #0x50
  0098b106c  f90013fe  str x30, [sp, #0x20]
  0098b1070  a90357f6  stp x22, x21, [sp, #48]
  0098b1074  a9044ff4  stp x20, x19, [sp, #64]
  0098b1078  90027db4  adrp x20, 0xe865000
  0098b107c  9000d276  adrp x22, 0xb2fd000
  0098b1080  394c2e88  ldrb w8, [x20, #0x30b]
  0098b1084  f9414ed6  ldr x22, [x22, #0x298]
  0098b1088  aa0103f3  mov x19, x1
  0098b108c  aa0003f5  mov x21, x0
  0098b1090  37000248  tbnz x8, #0, 0x98b10d8
  0098b1094  9000d260  adrp x0, 0xb2fd000
```

### `private static Void _Login(OnLoginFinish onLoginFinish) { }`

RVA `0x98b79a8` → file `0x98b39a8`

```
  0098b79a8  d10143ff  sub sp, sp, #0x50
  0098b79ac  f90013fe  str x30, [sp, #0x20]
  0098b79b0  a90357f6  stp x22, x21, [sp, #48]
  0098b79b4  a9044ff4  stp x20, x19, [sp, #64]
  0098b79b8  d0027d74  adrp x20, 0xe865000
  0098b79bc  d000d235  adrp x21, 0xb2fd000
  0098b79c0  394c3288  ldrb w8, [x20, #0x30c]
  0098b79c4  f942aab5  ldr x21, [x21, #0x550]
  0098b79c8  aa0003f3  mov x19, x0
  0098b79cc  37000248  tbnz x8, #0, 0x98b7a14
  0098b79d0  d000d220  adrp x0, 0xb2fd000
  0098b79d4  f942ac00  ldr x0, [x0, #0x558]
```

## Gallop.MissionViewController

### `public Void .ctor() { }`

RVA `0xa449348` → file `0xa445348`

```
  00a449348  aa1f03e1  mov x1, xzr
  00a44934c  1734689a  b 0x71635b4
  00a449350  aa1f03e1  mov x1, xzr
  00a449354  17346898  b 0x71635b4
  00a449358  aa1f03e1  mov x1, xzr
  00a44935c  17346896  b 0x71635b4
  00a449360  aa1f03e1  mov x1, xzr
  00a449364  17346894  b 0x71635b4
  00a449368  aa1f03e1  mov x1, xzr
  00a44936c  17346892  b 0x71635b4
  00a449370  aa1f03e1  mov x1, xzr
  00a449374  17346890  b 0x71635b4
```

### `private static Void .cctor() { }`

RVA `0xa44a8f0` → file `0xa4468f0`

```
  00a44a8f0  a9bd5ffe  stp x30, x23, [sp, #-48]
  00a44a8f4  a90157f6  stp x22, x21, [sp, #16]
  00a44a8f8  a9024ff4  stp x20, x19, [sp, #32]
  00a44a8fc  d0022117  adrp x23, 0xe86c000
  00a44a900  f0006d16  adrp x22, 0xb1ed000
  00a44a904  b00078b3  adrp x19, 0xb35f000
  00a44a908  90007234  adrp x20, 0xb28e000
  00a44a90c  b00078b5  adrp x21, 0xb35f000
  00a44a910  397e16e8  ldrb w8, [x23, #0xf85]
  00a44a914  f94366d6  ldr x22, [x22, #0x6c8]
  00a44a918  f9421e73  ldr x19, [x19, #0x438]
  00a44a91c  f9401694  ldr x20, [x20, #0x28]
```

### `public Void .ctor() { }`

RVA `0xa449350` → file `0xa445350`

```
  00a449350  aa1f03e1  mov x1, xzr
  00a449354  17346898  b 0x71635b4
  00a449358  aa1f03e1  mov x1, xzr
  00a44935c  17346896  b 0x71635b4
  00a449360  aa1f03e1  mov x1, xzr
  00a449364  17346894  b 0x71635b4
  00a449368  aa1f03e1  mov x1, xzr
  00a44936c  17346892  b 0x71635b4
  00a449370  aa1f03e1  mov x1, xzr
  00a449374  17346890  b 0x71635b4
  00a449378  aa1f03e1  mov x1, xzr
  00a44937c  1734688e  b 0x71635b4
```

### `private static Void .cctor() { }`

RVA `0xa44a9c0` → file `0xa4469c0`

```
  00a44a9c0  f81d0ffe  .inst 0xf81d0ffe
  00a44a9c4  a90157f6  stp x22, x21, [sp, #16]
  00a44a9c8  a9024ff4  stp x20, x19, [sp, #32]
  00a44a9cc  d0022115  adrp x21, 0xe86c000
  00a44a9d0  d0007276  adrp x22, 0xb298000
  00a44a9d4  b00078b3  adrp x19, 0xb35f000
  00a44a9d8  b0007234  adrp x20, 0xb28f000
  00a44a9dc  397e1aa8  ldrb w8, [x21, #0xf86]
  00a44a9e0  f9409ed6  ldr x22, [x22, #0x138]
  00a44a9e4  f9422673  ldr x19, [x19, #0x448]
  00a44a9e8  f9446a94  ldr x20, [x20, #0x8d0]
  00a44a9ec  37000188  tbnz x8, #0, 0xa44aa1c
```

### `public Void .ctor() { }`

RVA `0xa449358` → file `0xa445358`

```
  00a449358  aa1f03e1  mov x1, xzr
  00a44935c  17346896  b 0x71635b4
  00a449360  aa1f03e1  mov x1, xzr
  00a449364  17346894  b 0x71635b4
  00a449368  aa1f03e1  mov x1, xzr
  00a44936c  17346892  b 0x71635b4
  00a449370  aa1f03e1  mov x1, xzr
  00a449374  17346890  b 0x71635b4
  00a449378  aa1f03e1  mov x1, xzr
  00a44937c  1734688e  b 0x71635b4
  00a449380  aa1f03e1  mov x1, xzr
  00a449384  1734688c  b 0x71635b4
```

## Gallop.MsgPack.Formatters.SingleModeRaceRandomProgramFormatter

### `public Void .ctor() { }`

RVA `0x7722e40` → file `0x771ee40`

```
  007722e40  a9bd5ffe  stp x30, x23, [sp, #-48]
  007722e44  a90157f6  stp x22, x21, [sp, #16]
  007722e48  a9024ff4  stp x20, x19, [sp, #32]
  007722e4c  d0038995  adrp x21, 0xe854000
  007722e50  9001d754  adrp x20, 0xb20a000
  007722e54  394782a8  ldrb w8, [x21, #0x1e0]
  007722e58  f940c694  ldr x20, [x20, #0x188]
  007722e5c  aa0003f3  mov x19, x0
  007722e60  370001e8  tbnz x8, #0, 0x7722e9c
  007722e64  9001d740  adrp x0, 0xb20a000
  007722e68  f940c400  ldr x0, [x0, #0x188]
  007722e6c  973f0af4  bl 0x46e5a3c
```

### `public Int32 Serialize(ref Byte[] bytes, Int32 offset, SingleModeRaceRandomProgram value, IFormatterResolver f`

RVA `0x7722f90` → file `0x771ef90`

```
  007722f90  f81c0ffe  .inst 0xf81c0ffe
  007722f94  a9015ff8  stp x24, x23, [sp, #16]
  007722f98  a90257f6  stp x22, x21, [sp, #32]
  007722f9c  a9034ff4  stp x20, x19, [sp, #48]
  007722fa0  d0038997  adrp x23, 0xe854000
  007722fa4  b001d718  adrp x24, 0xb203000
  007722fa8  394786e8  ldrb w8, [x23, #0x1e1]
  007722fac  f9403f18  ldr x24, [x24, #0x78]
  007722fb0  aa0303f5  mov x21, x3
  007722fb4  2a0203f3  mov w19, w2
  007722fb8  aa0103f4  mov x20, x1
  007722fbc  aa0003f6  mov x22, x0
```

### `public SingleModeRaceRandomProgram Deserialize(Byte[] bytes, Int32 offset, IFormatterResolver formatterResolve`

RVA `0x77230cc` → file `0x771f0cc`

```
  0077230cc  d101c3ff  sub sp, sp, #0x70
  0077230d0  a9017bfd  stp x29, x30, [sp, #16]
  0077230d4  a9026ffc  stp x28, x27, [sp, #32]
  0077230d8  a90367fa  stp x26, x25, [sp, #48]
  0077230dc  a9045ff8  stp x24, x23, [sp, #64]
  0077230e0  a90557f6  stp x22, x21, [sp, #80]
  0077230e4  a9064ff4  stp x20, x19, [sp, #96]
  0077230e8  b0038997  adrp x23, 0xe854000
  0077230ec  9001d71c  adrp x28, 0xb203000
  0077230f0  39478ae8  ldrb w8, [x23, #0x1e2]
  0077230f4  f9403f9c  ldr x28, [x28, #0x78]
  0077230f8  aa0403f3  mov x19, x4
```

### `public Void .ctor() { }`

RVA `0x7723378` → file `0x771f378`

```
  007723378  a9bd5ffe  stp x30, x23, [sp, #-48]
  00772337c  a90157f6  stp x22, x21, [sp, #16]
  007723380  a9024ff4  stp x20, x19, [sp, #32]
  007723384  b0038995  adrp x21, 0xe854000
  007723388  f001d734  adrp x20, 0xb20a000
  00772338c  39478ea8  ldrb w8, [x21, #0x1e3]
  007723390  f940c694  ldr x20, [x20, #0x188]
  007723394  aa0003f3  mov x19, x0
  007723398  370001e8  tbnz x8, #0, 0x77233d4
  00772339c  f001d720  adrp x0, 0xb20a000
  0077233a0  f940c400  ldr x0, [x0, #0x188]
  0077233a4  973f09a6  bl 0x46e5a3c
```

### `public Int32 Serialize(ref Byte[] bytes, Int32 offset, SingleModeRaceStartRequestCommon value, IFormatterResol`

RVA `0x77234c8` → file `0x771f4c8`

```
  0077234c8  f81c0ffe  .inst 0xf81c0ffe
  0077234cc  a9015ff8  stp x24, x23, [sp, #16]
  0077234d0  a90257f6  stp x22, x21, [sp, #32]
  0077234d4  a9034ff4  stp x20, x19, [sp, #48]
  0077234d8  b0038997  adrp x23, 0xe854000
  0077234dc  9001d718  adrp x24, 0xb203000
  0077234e0  394792e8  ldrb w8, [x23, #0x1e4]
  0077234e4  f9403f18  ldr x24, [x24, #0x78]
  0077234e8  aa0303f5  mov x21, x3
  0077234ec  2a0203f3  mov w19, w2
  0077234f0  aa0103f4  mov x20, x1
  0077234f4  aa0003f6  mov x22, x0
```

## Gallop.ObscuredSingleModeBreedersCommandInfo

### `public ObscuredInt get_CommandType() { }`

RVA `0x9f67f58` → file `0x9f63f58`

```
  009f67f58  b9402009  ldr w9, [x0, #0x20]
  009f67f5c  3dc00400  ldr h0, [x0, #0x1]
  009f67f60  b9001109  str w9, [x8, #0x10]
  009f67f64  3d800100  str b0, [x8, #0x0]
  009f67f68  d65f03c0  ret
```

### `private Void set_CommandType(ObscuredInt value) { }`

RVA `0x9f67f6c` → file `0x9f63f6c`

```
  009f67f6c  b9401028  ldr w8, [x1, #0x10]
  009f67f70  3dc00020  ldr b0, [x1, #0x0]
  009f67f74  b9002008  str w8, [x0, #0x20]
  009f67f78  3d800400  str h0, [x0, #0x1]
  009f67f7c  d65f03c0  ret
```

### `public ObscuredInt get_CommandId() { }`

RVA `0x9f67f80` → file `0x9f63f80`

```
  009f67f80  b9403409  ldr w9, [x0, #0x34]
  009f67f84  3cc24000  .inst 0x3cc24000
  009f67f88  b9001109  str w9, [x8, #0x10]
  009f67f8c  3d800100  str b0, [x8, #0x0]
  009f67f90  d65f03c0  ret
```

### `private Void set_CommandId(ObscuredInt value) { }`

RVA `0x9f67f94` → file `0x9f63f94`

```
  009f67f94  b9401028  ldr w8, [x1, #0x10]
  009f67f98  3dc00020  ldr b0, [x1, #0x0]
  009f67f9c  b9003408  str w8, [x0, #0x34]
  009f67fa0  3c824000  .inst 0x3c824000
  009f67fa4  d65f03c0  ret
```

### `public SingleModeParamsIncDecInfo[] get_ParamsIncDecInfoArray() { }`

RVA `0x9f67fa8` → file `0x9f63fa8`

```
  009f67fa8  f9401c00  ldr x0, [x0, #0x38]
  009f67fac  d65f03c0  ret
```

## Gallop.ObscuredSingleModeBreedersEnhanceGroup

### `public ObscuredInt get_GroupType() { }`

RVA `0x9f699d0` → file `0x9f659d0`

```
  009f699d0  b9402009  ldr w9, [x0, #0x20]
  009f699d4  3dc00400  ldr h0, [x0, #0x1]
  009f699d8  b9001109  str w9, [x8, #0x10]
  009f699dc  3d800100  str b0, [x8, #0x0]
  009f699e0  d65f03c0  ret
```

### `private Void set_GroupType(ObscuredInt value) { }`

RVA `0x9f699e4` → file `0x9f659e4`

```
  009f699e4  b9401028  ldr w8, [x1, #0x10]
  009f699e8  3dc00020  ldr b0, [x1, #0x0]
  009f699ec  b9002008  str w8, [x0, #0x20]
  009f699f0  3d800400  str h0, [x0, #0x1]
  009f699f4  d65f03c0  ret
```

### `public ObscuredInt get_Level() { }`

RVA `0x9f699f8` → file `0x9f659f8`

```
  009f699f8  b9403409  ldr w9, [x0, #0x34]
  009f699fc  3cc24000  .inst 0x3cc24000
  009f69a00  b9001109  str w9, [x8, #0x10]
  009f69a04  3d800100  str b0, [x8, #0x0]
  009f69a08  d65f03c0  ret
```

### `private Void set_Level(ObscuredInt value) { }`

RVA `0x9f69a0c` → file `0x9f65a0c`

```
  009f69a0c  b9401028  ldr w8, [x1, #0x10]
  009f69a10  3dc00020  ldr b0, [x1, #0x0]
  009f69a14  b9003408  str w8, [x0, #0x34]
  009f69a18  3c824000  .inst 0x3c824000
  009f69a1c  d65f03c0  ret
```

### `public Void .ctor(SingleModeBreedersEnhanceGroup src) { }`

RVA `0x9f69a20` → file `0x9f65a20`

```
  009f69a20  d101c3ff  sub sp, sp, #0x70
  009f69a24  a90557fe  stp x30, x21, [sp, #80]
  009f69a28  a9064ff4  stp x20, x19, [sp, #96]
  009f69a2c  90024815  adrp x21, 0xe869000
  009f69a30  397356a8  ldrb w8, [x21, #0xcd5]
  009f69a34  aa0103f4  mov x20, x1
  009f69a38  aa0003f3  mov x19, x0
  009f69a3c  370000c8  tbnz x8, #0, 0x9f69a54
  009f69a40  b00094c0  adrp x0, 0xb202000
  009f69a44  f9430800  ldr x0, [x0, #0x610]
  009f69a48  969deffd  bl 0x46e5a3c
  009f69a4c  52800028  movz w8, #0x1
```

## Gallop.ObscuredSingleModeBreedersTeamMemberInfo

### `public ObscuredInt get_MemberId() { }`

RVA `0x9f6a0ec` → file `0x9f660ec`

```
  009f6a0ec  b9402009  ldr w9, [x0, #0x20]
  009f6a0f0  3dc00400  ldr h0, [x0, #0x1]
  009f6a0f4  b9001109  str w9, [x8, #0x10]
  009f6a0f8  3d800100  str b0, [x8, #0x0]
  009f6a0fc  d65f03c0  ret
```

### `private Void set_MemberId(ObscuredInt value) { }`

RVA `0x9f6a100` → file `0x9f66100`

```
  009f6a100  b9401028  ldr w8, [x1, #0x10]
  009f6a104  3dc00020  ldr b0, [x1, #0x0]
  009f6a108  b9002008  str w8, [x0, #0x20]
  009f6a10c  3d800400  str h0, [x0, #0x1]
  009f6a110  d65f03c0  ret
```

### `public ObscuredInt get_CharaId() { }`

RVA `0x9f6a114` → file `0x9f66114`

```
  009f6a114  b9403409  ldr w9, [x0, #0x34]
  009f6a118  3cc24000  .inst 0x3cc24000
  009f6a11c  b9001109  str w9, [x8, #0x10]
  009f6a120  3d800100  str b0, [x8, #0x0]
  009f6a124  d65f03c0  ret
```

### `private Void set_CharaId(ObscuredInt value) { }`

RVA `0x9f6a128` → file `0x9f66128`

```
  009f6a128  b9401028  ldr w8, [x1, #0x10]
  009f6a12c  3dc00020  ldr b0, [x1, #0x0]
  009f6a130  b9003408  str w8, [x0, #0x34]
  009f6a134  3c824000  .inst 0x3c824000
  009f6a138  d65f03c0  ret
```

### `public ObscuredInt get_Rank() { }`

RVA `0x9f6a13c` → file `0x9f6613c`

```
  009f6a13c  b9404809  ldr w9, [x0, #0x48]
  009f6a140  3cc38000  .inst 0x3cc38000
  009f6a144  b9001109  str w9, [x8, #0x10]
  009f6a148  3d800100  str b0, [x8, #0x0]
  009f6a14c  d65f03c0  ret
```

## Gallop.ObscuredSingleModeBreedersTeamSpTrainingInfo

### `public ObscuredInt get_StockNum() { }`

RVA `0x9f6a65c` → file `0x9f6665c`

```
  009f6a65c  b9402009  ldr w9, [x0, #0x20]
  009f6a660  3dc00400  ldr h0, [x0, #0x1]
  009f6a664  b9001109  str w9, [x8, #0x10]
  009f6a668  3d800100  str b0, [x8, #0x0]
  009f6a66c  d65f03c0  ret
```

### `private Void set_StockNum(ObscuredInt value) { }`

RVA `0x9f6a670` → file `0x9f66670`

```
  009f6a670  b9401028  ldr w8, [x1, #0x10]
  009f6a674  3dc00020  ldr b0, [x1, #0x0]
  009f6a678  b9002008  str w8, [x0, #0x20]
  009f6a67c  3d800400  str h0, [x0, #0x1]
  009f6a680  d65f03c0  ret
```

### `public ObscuredInt get_StockMax() { }`

RVA `0x9f6a684` → file `0x9f66684`

```
  009f6a684  b9403409  ldr w9, [x0, #0x34]
  009f6a688  3cc24000  .inst 0x3cc24000
  009f6a68c  b9001109  str w9, [x8, #0x10]
  009f6a690  3d800100  str b0, [x8, #0x0]
  009f6a694  d65f03c0  ret
```

### `private Void set_StockMax(ObscuredInt value) { }`

RVA `0x9f6a698` → file `0x9f66698`

```
  009f6a698  b9401028  ldr w8, [x1, #0x10]
  009f6a69c  3dc00020  ldr b0, [x1, #0x0]
  009f6a6a0  b9003408  str w8, [x0, #0x34]
  009f6a6a4  3c824000  .inst 0x3c824000
  009f6a6a8  d65f03c0  ret
```

### `public ObscuredInt get_ActivatedState() { }`

RVA `0x9f6a6ac` → file `0x9f666ac`

```
  009f6a6ac  b9404809  ldr w9, [x0, #0x48]
  009f6a6b0  3cc38000  .inst 0x3cc38000
  009f6a6b4  b9001109  str w9, [x8, #0x10]
  009f6a6b8  3d800100  str b0, [x8, #0x0]
  009f6a6bc  d65f03c0  ret
```

## Gallop.ObscuredSingleModeRamenActiveEffectInfo

### `public ObscuredInt get_EffectCategory() { }`

RVA `0x9f70568` → file `0x9f6c568`

```
  009f70568  b9402009  ldr w9, [x0, #0x20]
  009f7056c  3dc00400  ldr h0, [x0, #0x1]
  009f70570  b9001109  str w9, [x8, #0x10]
  009f70574  3d800100  str b0, [x8, #0x0]
  009f70578  d65f03c0  ret
```

### `private Void set_EffectCategory(ObscuredInt value) { }`

RVA `0x9f7057c` → file `0x9f6c57c`

```
  009f7057c  b9401028  ldr w8, [x1, #0x10]
  009f70580  3dc00020  ldr b0, [x1, #0x0]
  009f70584  b9002008  str w8, [x0, #0x20]
  009f70588  3d800400  str h0, [x0, #0x1]
  009f7058c  d65f03c0  ret
```

### `public ObscuredInt get_EffectId() { }`

RVA `0x9f70590` → file `0x9f6c590`

```
  009f70590  b9403409  ldr w9, [x0, #0x34]
  009f70594  3cc24000  .inst 0x3cc24000
  009f70598  b9001109  str w9, [x8, #0x10]
  009f7059c  3d800100  str b0, [x8, #0x0]
  009f705a0  d65f03c0  ret
```

### `private Void set_EffectId(ObscuredInt value) { }`

RVA `0x9f705a4` → file `0x9f6c5a4`

```
  009f705a4  b9401028  ldr w8, [x1, #0x10]
  009f705a8  3dc00020  ldr b0, [x1, #0x0]
  009f705ac  b9003408  str w8, [x0, #0x34]
  009f705b0  3c824000  .inst 0x3c824000
  009f705b4  d65f03c0  ret
```

### `public ObscuredInt get_EffectValue() { }`

RVA `0x9f705b8` → file `0x9f6c5b8`

```
  009f705b8  b9404809  ldr w9, [x0, #0x48]
  009f705bc  3cc38000  .inst 0x3cc38000
  009f705c0  b9001109  str w9, [x8, #0x10]
  009f705c4  3d800100  str b0, [x8, #0x0]
  009f705c8  d65f03c0  ret
```

## Gallop.ObscuredSingleModeRamenCommandFeelingInfo

### `public ObscuredInt get_CommandType() { }`

RVA `0x9f71238` → file `0x9f6d238`

```
  009f71238  b9402009  ldr w9, [x0, #0x20]
  009f7123c  3dc00400  ldr h0, [x0, #0x1]
  009f71240  b9001109  str w9, [x8, #0x10]
  009f71244  3d800100  str b0, [x8, #0x0]
  009f71248  d65f03c0  ret
```

### `private Void set_CommandType(ObscuredInt value) { }`

RVA `0x9f7124c` → file `0x9f6d24c`

```
  009f7124c  b9401028  ldr w8, [x1, #0x10]
  009f71250  3dc00020  ldr b0, [x1, #0x0]
  009f71254  b9002008  str w8, [x0, #0x20]
  009f71258  3d800400  str h0, [x0, #0x1]
  009f7125c  d65f03c0  ret
```

### `public ObscuredInt get_CommandId() { }`

RVA `0x9f71260` → file `0x9f6d260`

```
  009f71260  b9403409  ldr w9, [x0, #0x34]
  009f71264  3cc24000  .inst 0x3cc24000
  009f71268  b9001109  str w9, [x8, #0x10]
  009f7126c  3d800100  str b0, [x8, #0x0]
  009f71270  d65f03c0  ret
```

### `private Void set_CommandId(ObscuredInt value) { }`

RVA `0x9f71274` → file `0x9f6d274`

```
  009f71274  b9401028  ldr w8, [x1, #0x10]
  009f71278  3dc00020  ldr b0, [x1, #0x0]
  009f7127c  b9003408  str w8, [x0, #0x34]
  009f71280  3c824000  .inst 0x3c824000
  009f71284  d65f03c0  ret
```

### `public ObscuredInt get_FeelingId() { }`

RVA `0x9f71288` → file `0x9f6d288`

```
  009f71288  b9404809  ldr w9, [x0, #0x48]
  009f7128c  3cc38000  .inst 0x3cc38000
  009f71290  b9001109  str w9, [x8, #0x10]
  009f71294  3d800100  str b0, [x8, #0x0]
  009f71298  d65f03c0  ret
```

## Gallop.ObscuredSingleModeRamenCommandInfo

### `public ObscuredInt get_CommandType() { }`

RVA `0x9f7158c` → file `0x9f6d58c`

```
  009f7158c  b9402009  ldr w9, [x0, #0x20]
  009f71590  3dc00400  ldr h0, [x0, #0x1]
  009f71594  b9001109  str w9, [x8, #0x10]
  009f71598  3d800100  str b0, [x8, #0x0]
  009f7159c  d65f03c0  ret
```

### `private Void set_CommandType(ObscuredInt value) { }`

RVA `0x9f715a0` → file `0x9f6d5a0`

```
  009f715a0  b9401028  ldr w8, [x1, #0x10]
  009f715a4  3dc00020  ldr b0, [x1, #0x0]
  009f715a8  b9002008  str w8, [x0, #0x20]
  009f715ac  3d800400  str h0, [x0, #0x1]
  009f715b0  d65f03c0  ret
```

### `public ObscuredInt get_CommandId() { }`

RVA `0x9f715b4` → file `0x9f6d5b4`

```
  009f715b4  b9403409  ldr w9, [x0, #0x34]
  009f715b8  3cc24000  .inst 0x3cc24000
  009f715bc  b9001109  str w9, [x8, #0x10]
  009f715c0  3d800100  str b0, [x8, #0x0]
  009f715c4  d65f03c0  ret
```

### `private Void set_CommandId(ObscuredInt value) { }`

RVA `0x9f715c8` → file `0x9f6d5c8`

```
  009f715c8  b9401028  ldr w8, [x1, #0x10]
  009f715cc  3dc00020  ldr b0, [x1, #0x0]
  009f715d0  b9003408  str w8, [x0, #0x34]
  009f715d4  3c824000  .inst 0x3c824000
  009f715d8  d65f03c0  ret
```

### `public SingleModeParamsIncDecInfo[] get_ParamsIncDecInfoArray() { }`

RVA `0x9f715dc` → file `0x9f6d5dc`

```
  009f715dc  f9401c00  ldr x0, [x0, #0x38]
  009f715e0  d65f03c0  ret
```

## Gallop.ObscuredSingleModeRamenFeeling

### `public ObscuredInt get_FeelingIndex() { }`

RVA `0x9f72d88` → file `0x9f6ed88`

```
  009f72d88  b9402009  ldr w9, [x0, #0x20]
  009f72d8c  3dc00400  ldr h0, [x0, #0x1]
  009f72d90  b9001109  str w9, [x8, #0x10]
  009f72d94  3d800100  str b0, [x8, #0x0]
  009f72d98  d65f03c0  ret
```

### `private Void set_FeelingIndex(ObscuredInt value) { }`

RVA `0x9f72d9c` → file `0x9f6ed9c`

```
  009f72d9c  b9401028  ldr w8, [x1, #0x10]
  009f72da0  3dc00020  ldr b0, [x1, #0x0]
  009f72da4  b9002008  str w8, [x0, #0x20]
  009f72da8  3d800400  str h0, [x0, #0x1]
  009f72dac  d65f03c0  ret
```

### `public ObscuredInt get_FeelingId() { }`

RVA `0x9f72db0` → file `0x9f6edb0`

```
  009f72db0  b9403409  ldr w9, [x0, #0x34]
  009f72db4  3cc24000  .inst 0x3cc24000
  009f72db8  b9001109  str w9, [x8, #0x10]
  009f72dbc  3d800100  str b0, [x8, #0x0]
  009f72dc0  d65f03c0  ret
```

### `private Void set_FeelingId(ObscuredInt value) { }`

RVA `0x9f72dc4` → file `0x9f6edc4`

```
  009f72dc4  b9401028  ldr w8, [x1, #0x10]
  009f72dc8  3dc00020  ldr b0, [x1, #0x0]
  009f72dcc  b9003408  str w8, [x0, #0x34]
  009f72dd0  3c824000  .inst 0x3c824000
  009f72dd4  d65f03c0  ret
```

### `public Void .ctor(SingleModeRamenFeeling src) { }`

RVA `0x9f72dd8` → file `0x9f6edd8`

```
  009f72dd8  d101c3ff  sub sp, sp, #0x70
  009f72ddc  a90557fe  stp x30, x21, [sp, #80]
  009f72de0  a9064ff4  stp x20, x19, [sp, #96]
  009f72de4  f00247b5  adrp x21, 0xe869000
  009f72de8  397632a8  ldrb w8, [x21, #0xd8c]
  009f72dec  aa0103f4  mov x20, x1
  009f72df0  aa0003f3  mov x19, x0
  009f72df4  370000c8  tbnz x8, #0, 0x9f72e0c
  009f72df8  90009480  adrp x0, 0xb202000
  009f72dfc  f9430800  ldr x0, [x0, #0x610]
  009f72e00  969dcb0f  bl 0x46e5a3c
  009f72e04  52800028  movz w8, #0x1
```

## Gallop.ObscuredSingleModeRamenFeelingReduceTurnInfo

### `public ObscuredInt get_CommandType() { }`

RVA `0x9f72ff0` → file `0x9f6eff0`

```
  009f72ff0  b9402009  ldr w9, [x0, #0x20]
  009f72ff4  3dc00400  ldr h0, [x0, #0x1]
  009f72ff8  b9001109  str w9, [x8, #0x10]
  009f72ffc  3d800100  str b0, [x8, #0x0]
  009f73000  d65f03c0  ret
```

### `private Void set_CommandType(ObscuredInt value) { }`

RVA `0x9f73004` → file `0x9f6f004`

```
  009f73004  b9401028  ldr w8, [x1, #0x10]
  009f73008  3dc00020  ldr b0, [x1, #0x0]
  009f7300c  b9002008  str w8, [x0, #0x20]
  009f73010  3d800400  str h0, [x0, #0x1]
  009f73014  d65f03c0  ret
```

### `public ObscuredInt get_CommandId() { }`

RVA `0x9f73018` → file `0x9f6f018`

```
  009f73018  b9403409  ldr w9, [x0, #0x34]
  009f7301c  3cc24000  .inst 0x3cc24000
  009f73020  b9001109  str w9, [x8, #0x10]
  009f73024  3d800100  str b0, [x8, #0x0]
  009f73028  d65f03c0  ret
```

### `private Void set_CommandId(ObscuredInt value) { }`

RVA `0x9f7302c` → file `0x9f6f02c`

```
  009f7302c  b9401028  ldr w8, [x1, #0x10]
  009f73030  3dc00020  ldr b0, [x1, #0x0]
  009f73034  b9003408  str w8, [x0, #0x34]
  009f73038  3c824000  .inst 0x3c824000
  009f7303c  d65f03c0  ret
```

### `public ObscuredSingleModeRamenReduceFeelingTurn[] get_FeelingTurnArray() { }`

RVA `0x9f73040` → file `0x9f6f040`

```
  009f73040  f9401c00  ldr x0, [x0, #0x38]
  009f73044  d65f03c0  ret
```

## Gallop.ObscuredSingleModeRamenFeelingTurnInfo

### `public ObscuredInt get_FeelingId() { }`

RVA `0x9f73310` → file `0x9f6f310`

```
  009f73310  b9402009  ldr w9, [x0, #0x20]
  009f73314  3dc00400  ldr h0, [x0, #0x1]
  009f73318  b9001109  str w9, [x8, #0x10]
  009f7331c  3d800100  str b0, [x8, #0x0]
  009f73320  d65f03c0  ret
```

### `private Void set_FeelingId(ObscuredInt value) { }`

RVA `0x9f73324` → file `0x9f6f324`

```
  009f73324  b9401028  ldr w8, [x1, #0x10]
  009f73328  3dc00020  ldr b0, [x1, #0x0]
  009f7332c  b9002008  str w8, [x0, #0x20]
  009f73330  3d800400  str h0, [x0, #0x1]
  009f73334  d65f03c0  ret
```

### `public ObscuredInt get_RemainTurn() { }`

RVA `0x9f73338` → file `0x9f6f338`

```
  009f73338  b9403409  ldr w9, [x0, #0x34]
  009f7333c  3cc24000  .inst 0x3cc24000
  009f73340  b9001109  str w9, [x8, #0x10]
  009f73344  3d800100  str b0, [x8, #0x0]
  009f73348  d65f03c0  ret
```

### `private Void set_RemainTurn(ObscuredInt value) { }`

RVA `0x9f7334c` → file `0x9f6f34c`

```
  009f7334c  b9401028  ldr w8, [x1, #0x10]
  009f73350  3dc00020  ldr b0, [x1, #0x0]
  009f73354  b9003408  str w8, [x0, #0x34]
  009f73358  3c824000  .inst 0x3c824000
  009f7335c  d65f03c0  ret
```

### `public Void .ctor(SingleModeRamenFeelingTurnInfo src) { }`

RVA `0x9f73360` → file `0x9f6f360`

```
  009f73360  d101c3ff  sub sp, sp, #0x70
  009f73364  a90557fe  stp x30, x21, [sp, #80]
  009f73368  a9064ff4  stp x20, x19, [sp, #96]
  009f7336c  d00247b5  adrp x21, 0xe869000
  009f73370  397652a8  ldrb w8, [x21, #0xd94]
  009f73374  aa0103f4  mov x20, x1
  009f73378  aa0003f3  mov x19, x0
  009f7337c  370000c8  tbnz x8, #0, 0x9f73394
  009f73380  f0009460  adrp x0, 0xb202000
  009f73384  f9430800  ldr x0, [x0, #0x610]
  009f73388  969dc9ad  bl 0x46e5a3c
  009f7338c  52800028  movz w8, #0x1
```

## Gallop.ObscuredSingleModeRamenUrafEffectInfo

### `public ObscuredInt get_UrafEffectType() { }`

RVA `0x9f74278` → file `0x9f70278`

```
  009f74278  b9402009  ldr w9, [x0, #0x20]
  009f7427c  3dc00400  ldr h0, [x0, #0x1]
  009f74280  b9001109  str w9, [x8, #0x10]
  009f74284  3d800100  str b0, [x8, #0x0]
  009f74288  d65f03c0  ret
```

### `private Void set_UrafEffectType(ObscuredInt value) { }`

RVA `0x9f7428c` → file `0x9f7028c`

```
  009f7428c  b9401028  ldr w8, [x1, #0x10]
  009f74290  3dc00020  ldr b0, [x1, #0x0]
  009f74294  b9002008  str w8, [x0, #0x20]
  009f74298  3d800400  str h0, [x0, #0x1]
  009f7429c  d65f03c0  ret
```

### `public ObscuredInt get_UrafEffectState() { }`

RVA `0x9f742a0` → file `0x9f702a0`

```
  009f742a0  b9403409  ldr w9, [x0, #0x34]
  009f742a4  3cc24000  .inst 0x3cc24000
  009f742a8  b9001109  str w9, [x8, #0x10]
  009f742ac  3d800100  str b0, [x8, #0x0]
  009f742b0  d65f03c0  ret
```

### `private Void set_UrafEffectState(ObscuredInt value) { }`

RVA `0x9f742b4` → file `0x9f702b4`

```
  009f742b4  b9401028  ldr w8, [x1, #0x10]
  009f742b8  3dc00020  ldr b0, [x1, #0x0]
  009f742bc  b9003408  str w8, [x0, #0x34]
  009f742c0  3c824000  .inst 0x3c824000
  009f742c4  d65f03c0  ret
```

### `public Void .ctor(SingleModeRamenUrafEffectInfo src) { }`

RVA `0x9f742c8` → file `0x9f702c8`

```
  009f742c8  d101c3ff  sub sp, sp, #0x70
  009f742cc  a90557fe  stp x30, x21, [sp, #80]
  009f742d0  a9064ff4  stp x20, x19, [sp, #96]
  009f742d4  b00247b5  adrp x21, 0xe869000
  009f742d8  3976b2a8  ldrb w8, [x21, #0xdac]
  009f742dc  aa0103f4  mov x20, x1
  009f742e0  aa0003f3  mov x19, x0
  009f742e4  370000c8  tbnz x8, #0, 0x9f742fc
  009f742e8  d0009460  adrp x0, 0xb202000
  009f742ec  f9430800  ldr x0, [x0, #0x610]
  009f742f0  969dc5d3  bl 0x46e5a3c
  009f742f4  52800028  movz w8, #0x1
```

## Gallop.RaceScene

### `public Void .ctor() { }`

RVA `0x8e5362c` → file `0x8e4f62c`

```
  008e5362c  aa1f03e1  mov x1, xzr
  008e53630  142a5fcc  b 0x98eb560
  008e53634  f9401000  ldr x0, [x0, #0x20]
  008e53638  d65f03c0  ret
```

### `public Void .ctor() { }`

RVA `0x8e53bcc` → file `0x8e4fbcc`

```
  008e53bcc  aa1f03e1  mov x1, xzr
  008e53bd0  178c3e79  b 0x71635b4
  008e53bd4  f81f0ffe  .inst 0xf81f0ffe
  008e53bd8  97ffff78  bl 0x8e539b8
  008e53bdc  f100001f  cmp x0, #0x0
  008e53be0  1a9f07e0  csel w0, wzr, wzr, eq
  008e53be4  f84107fe  .inst 0xf84107fe
  008e53be8  d65f03c0  ret
```

### `internal Boolean <GetMasterSingleModeRaceLive>b__0(SingleModeRaceLive rl) { }`

RVA `0x8e55244` → file `0x8e51244`

```
  008e55244  a9bf4ffe  stp x30, x19, [sp, #-16]
  008e55248  b4000141  cbz x1, 0x8e55270
  008e5524c  f9400800  ldr x0, [x0, #0x10]
  008e55250  b4000100  cbz x0, 0x8e55270
  008e55254  b9401833  ldr w19, [x1, #0x18]
  008e55258  aa1f03e1  mov x1, xzr
  008e5525c  97fec8ea  bl 0x8e07604
  008e55260  6b00027f  sub wzr, w19, w0
  008e55264  1a9f17e0  csel w0, wzr, wzr, ne
  008e55268  a8c14ffe  ldp x30, x19, [sp, #16]!
  008e5526c  d65f03c0  ret
```

### `internal Boolean <GetMasterSingleModeRaceLive>b__1(SingleModeRaceLive rl) { }`

RVA `0x8e55274` → file `0x8e51274`

```
  008e55274  f81e0ffe  .inst 0xf81e0ffe
  008e55278  a9014ff4  stp x20, x19, [sp, #16]
  008e5527c  b4000221  cbz x1, 0x8e552c0
  008e55280  f9400800  ldr x0, [x0, #0x10]
  008e55284  b40001e0  cbz x0, 0x8e552c0
  008e55288  b9401434  ldr w20, [x1, #0x14]
  008e5528c  aa0103f3  mov x19, x1
  008e55290  aa1f03e1  mov x1, xzr
  008e55294  97fecae8  bl 0x8e07e34
  008e55298  6b00029f  sub wzr, w20, w0
  008e5529c  540000a1  b.ne 0x8e552b0
  008e552a0  b9401a68  ldr w8, [x19, #0x18]
```

### `public Void .ctor(Int32 <>1__state) { }`

RVA `0x8e53860` → file `0x8e4f860`

```
  008e53860  f81e0ffe  .inst 0xf81e0ffe
  008e53864  a9014ff4  stp x20, x19, [sp, #16]
  008e53868  2a0103f3  mov w19, w1
  008e5386c  aa1f03e1  mov x1, xzr
  008e53870  aa0003f4  mov x20, x0
  008e53874  978c3f50  bl 0x71635b4
  008e53878  b9001293  str w19, [x20, #0x10]
  008e5387c  a9414ff4  ldp x20, x19, [sp, #16]
  008e53880  f84207fe  .inst 0xf84207fe
  008e53884  d65f03c0  ret
```

## Gallop.SingleMode.ScenarioRamen.ServingPracticeEffectRepositoryUtil

### `public static IReadOnlyList`1 GetMatchingObtainList(SingleMode14BasicEffect basicEffect) { }`

RVA `0x9c670b4` → file `0x9c630b4`

```
  009c670b4  a9be57fe  stp x30, x21, [sp, #-32]
  009c670b8  a9014ff4  stp x20, x19, [sp, #16]
  009c670bc  90026014  adrp x20, 0xe867000
  009c670c0  9000b635  adrp x21, 0xb32b000
  009c670c4  39642e88  ldrb w8, [x20, #0x90b]
  009c670c8  f94782b5  ldr x21, [x21, #0xf00]
  009c670cc  aa0003f3  mov x19, x0
  009c670d0  370000c8  tbnz x8, #0, 0x9c670e8
  009c670d4  9000b620  adrp x0, 0xb32b000
  009c670d8  f9478000  ldr x0, [x0, #0xf00]
  009c670dc  96a9fa58  bl 0x46e5a3c
  009c670e0  52800028  movz w8, #0x1
```

### `public static IReadOnlyList`1 GetMatchingObtainList(SingleMode14RegionEffect regionEffect) { }`

RVA `0x9c673f8` → file `0x9c633f8`

```
  009c673f8  a9be57fe  stp x30, x21, [sp, #-32]
  009c673fc  a9014ff4  stp x20, x19, [sp, #16]
  009c67400  90026014  adrp x20, 0xe867000
  009c67404  9000b635  adrp x21, 0xb32b000
  009c67408  39643288  ldrb w8, [x20, #0x90c]
  009c6740c  f94782b5  ldr x21, [x21, #0xf00]
  009c67410  aa0003f3  mov x19, x0
  009c67414  370000c8  tbnz x8, #0, 0x9c6742c
  009c67418  9000b620  adrp x0, 0xb32b000
  009c6741c  f9478000  ldr x0, [x0, #0xf00]
  009c67420  96a9f987  bl 0x46e5a3c
  009c67424  52800028  movz w8, #0x1
```

### `public static IReadOnlyList`1 GetMatchingObtainList(SingleMode14FinalsEffect urafEffect) { }`

RVA `0x9c674a0` → file `0x9c634a0`

```
  009c674a0  a9be57fe  stp x30, x21, [sp, #-32]
  009c674a4  a9014ff4  stp x20, x19, [sp, #16]
  009c674a8  90026014  adrp x20, 0xe867000
  009c674ac  9000b635  adrp x21, 0xb32b000
  009c674b0  39643688  ldrb w8, [x20, #0x90d]
  009c674b4  f94782b5  ldr x21, [x21, #0xf00]
  009c674b8  aa0003f3  mov x19, x0
  009c674bc  370000c8  tbnz x8, #0, 0x9c674d4
  009c674c0  9000b620  adrp x0, 0xb32b000
  009c674c4  f9478000  ldr x0, [x0, #0xf00]
  009c674c8  96a9f95d  bl 0x46e5a3c
  009c674cc  52800028  movz w8, #0x1
```

### `public static Int32 GetNeedEquipSupportTypeCount(SingleMode14BasicEffect basicEffect) { }`

RVA `0x9c6705c` → file `0x9c6305c`

```
  009c6705c  f81f0ffe  .inst 0xf81f0ffe
  009c67060  b4000280  cbz x0, 0x9c670b0
  009c67064  b9402008  ldr w8, [x0, #0x20]
  009c67068  7100191f  cmp w8, #0x6
  009c6706c  54000061  b.ne 0x9c67078
  009c67070  91009008  add x8, x0, #0x24
  009c67074  1400000a  b 0x9c6709c
  009c67078  b9402808  ldr w8, [x0, #0x28]
  009c6707c  7100191f  cmp w8, #0x6
  009c67080  54000061  b.ne 0x9c6708c
  009c67084  9100b008  add x8, x0, #0x2c
  009c67088  14000005  b 0x9c6709c
```

### `public static Int32 GetNeedEquipSupportTypeCount(SingleMode14RegionEffect regionEffect) { }`

RVA `0x9c67548` → file `0x9c63548`

```
  009c67548  f81f0ffe  .inst 0xf81f0ffe
  009c6754c  b4000280  cbz x0, 0x9c6759c
  009c67550  b9402408  ldr w8, [x0, #0x24]
  009c67554  7100191f  cmp w8, #0x6
  009c67558  54000061  b.ne 0x9c67564
  009c6755c  9100a008  add x8, x0, #0x28
  009c67560  1400000a  b 0x9c67588
  009c67564  b9402c08  ldr w8, [x0, #0x2c]
  009c67568  7100191f  cmp w8, #0x6
  009c6756c  54000061  b.ne 0x9c67578
  009c67570  9100c008  add x8, x0, #0x30
  009c67574  14000005  b 0x9c67588
```

## Gallop.SingleMode.ScenarioRamen.ServingPracticeEffectVO

### `protected virtual Type get_EqualityContract() { }`

RVA `0x9c771c8` → file `0x9c731c8`

```
  009c771c8  a9be57fe  stp x30, x21, [sp, #-32]
  009c771cc  a9014ff4  stp x20, x19, [sp, #16]
  009c771d0  90025f95  adrp x21, 0xe867000
  009c771d4  b000b5b3  adrp x19, 0xb32c000
  009c771d8  b000ab94  adrp x20, 0xb1e8000
  009c771dc  39684ea8  ldrb w8, [x21, #0xa13]
  009c771e0  f9448a73  ldr x19, [x19, #0x910]
  009c771e4  f9406294  ldr x20, [x20, #0xc0]
  009c771e8  37000128  tbnz x8, #0, 0x9c7720c
  009c771ec  b000b5a0  adrp x0, 0xb32c000
  009c771f0  f9448800  ldr x0, [x0, #0x910]
  009c771f4  96a9ba12  bl 0x46e5a3c
```

### `public Int32 get_EffectTextId() { }`

RVA `0x9c77234` → file `0x9c73234`

```
  009c77234  b9401800  ldr w0, [x0, #0x18]
  009c77238  d65f03c0  ret
```

### `public IReadOnlyList`1 get_ObtainParameterTypeList() { }`

RVA `0x9c7723c` → file `0x9c7323c`

```
  009c7723c  f9401000  ldr x0, [x0, #0x20]
  009c77240  d65f03c0  ret
```

### `public Boolean get_IsBasicEffect() { }`

RVA `0x9c77244` → file `0x9c73244`

```
  009c77244  b9401008  ldr w8, [x0, #0x10]
  009c77248  7100011f  cmp w8, #0x0
  009c7724c  1a9f17e0  csel w0, wzr, wzr, ne
  009c77250  d65f03c0  ret
```

### `public Boolean get_IsRegionEffect() { }`

RVA `0x9c77254` → file `0x9c73254`

```
  009c77254  b9401008  ldr w8, [x0, #0x10]
  009c77258  7100051f  cmp w8, #0x1
  009c7725c  1a9f17e0  csel w0, wzr, wzr, ne
  009c77260  d65f03c0  ret
```

## Gallop.SingleMode.ScenarioRamen.ServingPracticeRegionEffectBonusVO

### `private Type get_EqualityContract() { }`

RVA `0x9c77dd0` → file `0x9c73dd0`

```
  009c77dd0  a9be57fe  stp x30, x21, [sp, #-32]
  009c77dd4  a9014ff4  stp x20, x19, [sp, #16]
  009c77dd8  90025f95  adrp x21, 0xe867000
  009c77ddc  b000b5b3  adrp x19, 0xb32c000
  009c77de0  b000ab94  adrp x20, 0xb1e8000
  009c77de4  39687aa8  ldrb w8, [x21, #0xa1e]
  009c77de8  f944ce73  ldr x19, [x19, #0x998]
  009c77dec  f9406294  ldr x20, [x20, #0xc0]
  009c77df0  37000128  tbnz x8, #0, 0x9c77e14
  009c77df4  b000b5a0  adrp x0, 0xb32c000
  009c77df8  f944cc00  ldr x0, [x0, #0x998]
  009c77dfc  96a9b710  bl 0x46e5a3c
```

### `public Int32 get_EffectType() { }`

RVA `0x9c77e3c` → file `0x9c73e3c`

```
  009c77e3c  b9401000  ldr w0, [x0, #0x10]
  009c77e40  d65f03c0  ret
```

### `public Int32 get_AddValue() { }`

RVA `0x9c77e44` → file `0x9c73e44`

```
  009c77e44  b9401400  ldr w0, [x0, #0x14]
  009c77e48  d65f03c0  ret
```

### `public Void .ctor(Int32 effectType, Int32 addValue) { }`

RVA `0x9c6869c` → file `0x9c6469c`

```
  009c6869c  a9be57fe  stp x30, x21, [sp, #-32]
  009c686a0  a9014ff4  stp x20, x19, [sp, #16]
  009c686a4  2a0103f4  mov w20, w1
  009c686a8  aa1f03e1  mov x1, xzr
  009c686ac  2a0203f3  mov w19, w2
  009c686b0  aa0003f5  mov x21, x0
  009c686b4  9753ebc0  bl 0x71635b4
  009c686b8  29024eb4  stp w20, w19, [x21, #16]
  009c686bc  a9414ff4  ldp x20, x19, [sp, #16]
  009c686c0  a8c257fe  ldp x30, x21, [sp, #32]!
  009c686c4  d65f03c0  ret
```

### `public Boolean IsMatchEffectType(Int32 effectType) { }`

RVA `0x9c68ab8` → file `0x9c64ab8`

```
  009c68ab8  b9401008  ldr w8, [x0, #0x10]
  009c68abc  6b01011f  sub wzr, w8, w1
  009c68ac0  1a9f17e0  csel w0, wzr, wzr, ne
  009c68ac4  d65f03c0  ret
```

## Gallop.SingleMode.ScenarioRamen.ServingPracticeRegionEffectRepository

### `public static ServingPracticeRegionEffectEntity Get(RegionVO region) { }`

RVA `0x9c678ac` → file `0x9c638ac`

```
  009c678ac  f81d0ffe  .inst 0xf81d0ffe
  009c678b0  a90157f6  stp x22, x21, [sp, #16]
  009c678b4  a9024ff4  stp x20, x19, [sp, #32]
  009c678b8  90026014  adrp x20, 0xe867000
  009c678bc  9000acf5  adrp x21, 0xb203000
  009c678c0  39645288  ldrb w8, [x20, #0x914]
  009c678c4  f947dab5  ldr x21, [x21, #0xfb0]
  009c678c8  aa0003f3  mov x19, x0
  009c678cc  37000128  tbnz x8, #0, 0x9c678f0
  009c678d0  9000b620  adrp x0, 0xb32b000
  009c678d4  f947a800  ldr x0, [x0, #0xf50]
  009c678d8  96a9f859  bl 0x46e5a3c
```

### `public static ServingPracticeRegionEffectEntity GetWithCheckPointPt(RegionVO region, CheckPointPtVO checkPoint`

RVA `0x9c67be4` → file `0x9c63be4`

```
  009c67be4  f81d0ffe  .inst 0xf81d0ffe
  009c67be8  a90157f6  stp x22, x21, [sp, #16]
  009c67bec  a9024ff4  stp x20, x19, [sp, #32]
  009c67bf0  90026015  adrp x21, 0xe867000
  009c67bf4  9000acf6  adrp x22, 0xb203000
  009c67bf8  396456a8  ldrb w8, [x21, #0x915]
  009c67bfc  f947dad6  ldr x22, [x22, #0xfb0]
  009c67c00  aa0103f4  mov x20, x1
  009c67c04  aa0003f3  mov x19, x0
  009c67c08  37000128  tbnz x8, #0, 0x9c67c2c
  009c67c0c  9000b620  adrp x0, 0xb32b000
  009c67c10  f947a800  ldr x0, [x0, #0xf50]
```

### `public static ServingPracticeRegionEffectEntity GetWithMaxEffect(RegionVO region) { }`

RVA `0x9c67fe4` → file `0x9c63fe4`

```
  009c67fe4  f81d0ffe  .inst 0xf81d0ffe
  009c67fe8  a90157f6  stp x22, x21, [sp, #16]
  009c67fec  a9024ff4  stp x20, x19, [sp, #32]
  009c67ff0  90026014  adrp x20, 0xe867000
  009c67ff4  9000acf5  adrp x21, 0xb203000
  009c67ff8  39645a88  ldrb w8, [x20, #0x916]
  009c67ffc  f947dab5  ldr x21, [x21, #0xfb0]
  009c68000  aa0003f3  mov x19, x0
  009c68004  37000128  tbnz x8, #0, 0x9c68028
  009c68008  f000b600  adrp x0, 0xb32b000
  009c6800c  f947a800  ldr x0, [x0, #0xf50]
  009c68010  96a9f68b  bl 0x46e5a3c
```

### `private static IReadOnlyList`1 CreateEffectList(IReadOnlyList`1 masterRegionEffectList, IReadOnlyList`1 addReg`

RVA `0x9c679a0` → file `0x9c639a0`

```
  009c679a0  f81a0ffe  .inst 0xf81a0ffe
  009c679a4  a9016ffc  stp x28, x27, [sp, #16]
  009c679a8  a90267fa  stp x26, x25, [sp, #32]
  009c679ac  a9035ff8  stp x24, x23, [sp, #48]
  009c679b0  a90457f6  stp x22, x21, [sp, #64]
  009c679b4  a9054ff4  stp x20, x19, [sp, #80]
  009c679b8  90026014  adrp x20, 0xe867000
  009c679bc  9000b636  adrp x22, 0xb32b000
  009c679c0  39645e88  ldrb w8, [x20, #0x917]
  009c679c4  f947aed6  ldr x22, [x22, #0xf58]
  009c679c8  aa0103f5  mov x21, x1
  009c679cc  aa0003f3  mov x19, x0
```

### `private static RegionEffectSummaryVO CreateEffectSummaryList(RegionVO region, IReadOnlyList`1 masterRegionEffe`

RVA `0x9c67b6c` → file `0x9c63b6c`

```
  009c67b6c  a9be57fe  stp x30, x21, [sp, #-32]
  009c67b70  a9014ff4  stp x20, x19, [sp, #16]
  009c67b74  90026015  adrp x21, 0xe867000
  009c67b78  396462a8  ldrb w8, [x21, #0x918]
  009c67b7c  aa0103f3  mov x19, x1
  009c67b80  aa0003f4  mov x20, x0
  009c67b84  370000c8  tbnz x8, #0, 0x9c67b9c
  009c67b88  9000b620  adrp x0, 0xb32b000
  009c67b8c  f947c800  ldr x0, [x0, #0xf90]
  009c67b90  96a9f7ab  bl 0x46e5a3c
  009c67b94  52800028  movz w8, #0x1
  009c67b98  392462a8  strb w8, [x21, #0x918]
```

## Gallop.SingleMode.ScenarioRamen.ServingPracticeTransactionEntity

### `public IReadOnlyList`1 get_ConsumedFeelingList() { }`

RVA `0x9c5ea30` → file `0x9c5aa30`

```
  009c5ea30  f9400c00  ldr x0, [x0, #0x18]
  009c5ea34  d65f03c0  ret
```

### `public SpecialFeelingCountVO get_ConsumedSpecialFeelingNum() { }`

RVA `0x9c5ea38` → file `0x9c5aa38`

```
  009c5ea38  f9401000  ldr x0, [x0, #0x20]
  009c5ea3c  d65f03c0  ret
```

### `public RegionVO get_ActiveRegion() { }`

RVA `0x9c5ea40` → file `0x9c5aa40`

```
  009c5ea40  f9401400  ldr x0, [x0, #0x28]
  009c5ea44  d65f03c0  ret
```

### `public IReadOnlyList`1 get_ActiveEffectList() { }`

RVA `0x9c5ea48` → file `0x9c5aa48`

```
  009c5ea48  f9401800  ldr x0, [x0, #0x30]
  009c5ea4c  d65f03c0  ret
```

### `public Boolean get_HasActiveEffect() { }`

RVA `0x9c4c398` → file `0x9c48398`

```
  009c4c398  a9be57fe  stp x30, x21, [sp, #-32]
  009c4c39c  a9014ff4  stp x20, x19, [sp, #16]
  009c4c3a0  f00260d5  adrp x21, 0xe867000
  009c4c3a4  d000b6f4  adrp x20, 0xb32a000
  009c4c3a8  39627ea8  ldrb w8, [x21, #0x89f]
  009c4c3ac  f9455a94  ldr x20, [x20, #0xab0]
  009c4c3b0  aa0003f3  mov x19, x0
  009c4c3b4  370000c8  tbnz x8, #0, 0x9c4c3cc
  009c4c3b8  d000b6e0  adrp x0, 0xb32a000
  009c4c3bc  f9455800  ldr x0, [x0, #0xab0]
  009c4c3c0  96aa659f  bl 0x46e5a3c
  009c4c3c4  52800028  movz w8, #0x1
```

## Gallop.SingleMode.ScenarioRamen.TrainingFeelingEntity

### `public FeelingVO get_MainFeeling() { }`

RVA `0x9c5ebf0` → file `0x9c5abf0`

```
  009c5ebf0  f9400c00  ldr x0, [x0, #0x18]
  009c5ebf4  d65f03c0  ret
```

### `public TrainingCommandId get_TrainingCommandId() { }`

RVA `0x9c5ebf8` → file `0x9c5abf8`

```
  009c5ebf8  b9402000  ldr w0, [x0, #0x20]
  009c5ebfc  d65f03c0  ret
```

### `public FeelingGaugeGainCountVO GetGainCount(FeelingVO feeling) { }`

RVA `0x9c4e794` → file `0x9c4a794`

```
  009c4e794  a9be57fe  stp x30, x21, [sp, #-32]
  009c4e798  a9014ff4  stp x20, x19, [sp, #16]
  009c4e79c  b00260d5  adrp x21, 0xe867000
  009c4e7a0  39628ea8  ldrb w8, [x21, #0x8a3]
  009c4e7a4  aa0103f3  mov x19, x1
  009c4e7a8  aa0003f4  mov x20, x0
  009c4e7ac  370000c8  tbnz x8, #0, 0x9c4e7c4
  009c4e7b0  f000b6c0  adrp x0, 0xb329000
  009c4e7b4  f947f000  ldr x0, [x0, #0xfe0]
  009c4e7b8  96aa5ca1  bl 0x46e5a3c
  009c4e7bc  52800028  movz w8, #0x1
  009c4e7c0  39228ea8  strb w8, [x21, #0x8a3]
```

### `public Void .ctor(TrainingCommandId trainingCommandId, IReadOnlyDictionary`2 gaugeGainCountDict, FeelingVO mai`

RVA `0x9c5ec00` → file `0x9c5ac00`

```
  009c5ec00  f81d0ffe  .inst 0xf81d0ffe
  009c5ec04  a90157f6  stp x22, x21, [sp, #16]
  009c5ec08  a9024ff4  stp x20, x19, [sp, #32]
  009c5ec0c  2a0103f5  mov w21, w1
  009c5ec10  aa1f03e1  mov x1, xzr
  009c5ec14  aa0303f3  mov x19, x3
  009c5ec18  aa0203f4  mov x20, x2
  009c5ec1c  aa0003f6  mov x22, x0
  009c5ec20  97541265  bl 0x71635b4
  009c5ec24  b90022d5  str w21, [x22, #0x20]
  009c5ec28  a9014ed4  stp x20, x19, [x22, #16]
  009c5ec2c  a9424ff4  ldp x20, x19, [sp, #32]
```

### `public UrafEffectIdVO get_UrafEffectId() { }`

RVA `0x9c5ec3c` → file `0x9c5ac3c`

```
  009c5ec3c  f9400800  ldr x0, [x0, #0x10]
  009c5ec40  d65f03c0  ret
```

## Gallop.SingleModeArcGetChoiceRewardResponse

### `public Void .ctor() { }`

RVA `0x8020d8c` → file `0x801cd8c`

```
  008020d8c  aa1f03e1  mov x1, xzr
  008020d90  17edbc85  b 0x7b8ffa4
  008020d94  aa1f03e1  mov x1, xzr
  008020d98  17c50a07  b 0x71635b4
  008020d9c  2a1f03e0  mov w0, wzr
  008020da0  d65f03c0  ret
```

### `public Int32 get_CacheTime() { }`

RVA `0x8020d9c` → file `0x801cd9c`

```
  008020d9c  2a1f03e0  mov w0, wzr
  008020da0  d65f03c0  ret
```

### `public Boolean get_IsCompressed() { }`

RVA `0x8020da4` → file `0x801cda4`

```
  008020da4  52800020  movz w0, #0x1
  008020da8  d65f03c0  ret
```

### `public Void .ctor(SingleModeArcGetChoiceRewardRequest request, Action`1 onSuccess, Action`3 onError) { }`

RVA `0x8020c64` → file `0x801cc64`

```
  008020c64  f81b0ffe  .inst 0xf81b0ffe
  008020c68  a90167fa  stp x26, x25, [sp, #16]
  008020c6c  a9025ff8  stp x24, x23, [sp, #32]
  008020c70  a90357f6  stp x22, x21, [sp, #48]
  008020c74  a9044ff4  stp x20, x19, [sp, #64]
  008020c78  d00341b9  adrp x25, 0xe856000
  008020c7c  f0018e3a  adrp x26, 0xb1e7000
  008020c80  f0018e37  adrp x23, 0xb1e7000
  008020c84  b00191b8  adrp x24, 0xb255000
  008020c88  3957b728  ldrb w8, [x25, #0x5ed]
  008020c8c  f941cb5a  ldr x26, [x26, #0x390]
  008020c90  f941cef7  ldr x23, [x23, #0x398]
```

### `public Void SetHeader(String key, String value) { }`

RVA `0x8020dac` → file `0x801cdac`

```
  008020dac  f81d0ffe  .inst 0xf81d0ffe
  008020db0  a90157f6  stp x22, x21, [sp, #16]
  008020db4  a9024ff4  stp x20, x19, [sp, #32]
  008020db8  d00341b6  adrp x22, 0xe856000
  008020dbc  3957bac8  ldrb w8, [x22, #0x5ee]
  008020dc0  aa0203f3  mov x19, x2
  008020dc4  aa0103f4  mov x20, x1
  008020dc8  aa0003f5  mov x21, x0
  008020dcc  370000c8  tbnz x8, #0, 0x8020de4
  008020dd0  f0018e20  adrp x0, 0xb1e7000
  008020dd4  f945f000  ldr x0, [x0, #0xbe0]
  008020dd8  971b1319  bl 0x46e5a3c
```

## Gallop.SingleModeBreedersGetChoiceRewardResponse

### `public Void .ctor() { }`

RVA `0x802df64` → file `0x8029f64`

```
  00802df64  aa1f03e1  mov x1, xzr
  00802df68  17ed880f  b 0x7b8ffa4
  00802df6c  aa1f03e1  mov x1, xzr
  00802df70  17c4d591  b 0x71635b4
  00802df74  2a1f03e0  mov w0, wzr
  00802df78  d65f03c0  ret
```

### `public Int32 get_CacheTime() { }`

RVA `0x802df74` → file `0x8029f74`

```
  00802df74  2a1f03e0  mov w0, wzr
  00802df78  d65f03c0  ret
```

### `public Boolean get_IsCompressed() { }`

RVA `0x802df7c` → file `0x8029f7c`

```
  00802df7c  52800020  movz w0, #0x1
  00802df80  d65f03c0  ret
```

### `public Void .ctor(SingleModeBreedersGetChoiceRewardRequest request, Action`1 onSuccess, Action`3 onError) { }`

RVA `0x802de3c` → file `0x8029e3c`

```
  00802de3c  f81b0ffe  .inst 0xf81b0ffe
  00802de40  a90167fa  stp x26, x25, [sp, #16]
  00802de44  a9025ff8  stp x24, x23, [sp, #32]
  00802de48  a90357f6  stp x22, x21, [sp, #48]
  00802de4c  a9044ff4  stp x20, x19, [sp, #64]
  00802de50  b0034159  adrp x25, 0xe856000
  00802de54  d0018dda  adrp x26, 0xb1e7000
  00802de58  d0018dd7  adrp x23, 0xb1e7000
  00802de5c  90019158  adrp x24, 0xb255000
  00802de60  395ae728  ldrb w8, [x25, #0x6b9]
  00802de64  f941cb5a  ldr x26, [x26, #0x390]
  00802de68  f941cef7  ldr x23, [x23, #0x398]
```

### `public Void SetHeader(String key, String value) { }`

RVA `0x802df84` → file `0x8029f84`

```
  00802df84  f81d0ffe  .inst 0xf81d0ffe
  00802df88  a90157f6  stp x22, x21, [sp, #16]
  00802df8c  a9024ff4  stp x20, x19, [sp, #32]
  00802df90  b0034156  adrp x22, 0xe856000
  00802df94  395aeac8  ldrb w8, [x22, #0x6ba]
  00802df98  aa0203f3  mov x19, x2
  00802df9c  aa0103f4  mov x20, x1
  00802dfa0  aa0003f5  mov x21, x0
  00802dfa4  370000c8  tbnz x8, #0, 0x802dfbc
  00802dfa8  d0018dc0  adrp x0, 0xb1e7000
  00802dfac  f945f000  ldr x0, [x0, #0xbe0]
  00802dfb0  971adea3  bl 0x46e5a3c
```

## Gallop.SingleModeBreedersTeamMemberInfo

### `public Void .ctor() { }`

RVA `0x7b973bc` → file `0x7b933bc`

```
  007b973bc  aa1f03e1  mov x1, xzr
  007b973c0  17d7307d  b 0x71635b4
  007b973c4  aa1f03e1  mov x1, xzr
  007b973c8  17d7307b  b 0x71635b4
  007b973cc  aa1f03e1  mov x1, xzr
  007b973d0  17d73079  b 0x71635b4
  007b973d4  aa1f03e1  mov x1, xzr
  007b973d8  17d73077  b 0x71635b4
  007b973dc  aa1f03e1  mov x1, xzr
  007b973e0  17d73075  b 0x71635b4
  007b973e4  aa1f03e1  mov x1, xzr
  007b973e8  17d73073  b 0x71635b4
```

### `public Void .ctor() { }`

RVA `0x7b973c4` → file `0x7b933c4`

```
  007b973c4  aa1f03e1  mov x1, xzr
  007b973c8  17d7307b  b 0x71635b4
  007b973cc  aa1f03e1  mov x1, xzr
  007b973d0  17d73079  b 0x71635b4
  007b973d4  aa1f03e1  mov x1, xzr
  007b973d8  17d73077  b 0x71635b4
  007b973dc  aa1f03e1  mov x1, xzr
  007b973e0  17d73075  b 0x71635b4
  007b973e4  aa1f03e1  mov x1, xzr
  007b973e8  17d73073  b 0x71635b4
  007b973ec  aa1f03e1  mov x1, xzr
  007b973f0  17d73071  b 0x71635b4
```

### `public Void .ctor() { }`

RVA `0x7b973cc` → file `0x7b933cc`

```
  007b973cc  aa1f03e1  mov x1, xzr
  007b973d0  17d73079  b 0x71635b4
  007b973d4  aa1f03e1  mov x1, xzr
  007b973d8  17d73077  b 0x71635b4
  007b973dc  aa1f03e1  mov x1, xzr
  007b973e0  17d73075  b 0x71635b4
  007b973e4  aa1f03e1  mov x1, xzr
  007b973e8  17d73073  b 0x71635b4
  007b973ec  aa1f03e1  mov x1, xzr
  007b973f0  17d73071  b 0x71635b4
  007b973f4  aa1f03e1  mov x1, xzr
  007b973f8  17d7306f  b 0x71635b4
```

### `public Void .ctor() { }`

RVA `0x7b973d4` → file `0x7b933d4`

```
  007b973d4  aa1f03e1  mov x1, xzr
  007b973d8  17d73077  b 0x71635b4
  007b973dc  aa1f03e1  mov x1, xzr
  007b973e0  17d73075  b 0x71635b4
  007b973e4  aa1f03e1  mov x1, xzr
  007b973e8  17d73073  b 0x71635b4
  007b973ec  aa1f03e1  mov x1, xzr
  007b973f0  17d73071  b 0x71635b4
  007b973f4  aa1f03e1  mov x1, xzr
  007b973f8  17d7306f  b 0x71635b4
  007b973fc  aa1f03e1  mov x1, xzr
  007b97400  17d7306d  b 0x71635b4
```

### `public Void .ctor() { }`

RVA `0x7b973dc` → file `0x7b933dc`

```
  007b973dc  aa1f03e1  mov x1, xzr
  007b973e0  17d73075  b 0x71635b4
  007b973e4  aa1f03e1  mov x1, xzr
  007b973e8  17d73073  b 0x71635b4
  007b973ec  aa1f03e1  mov x1, xzr
  007b973f0  17d73071  b 0x71635b4
  007b973f4  aa1f03e1  mov x1, xzr
  007b973f8  17d7306f  b 0x71635b4
  007b973fc  aa1f03e1  mov x1, xzr
  007b97400  17d7306d  b 0x71635b4
  007b97404  aa1f03e1  mov x1, xzr
  007b97408  17d7306b  b 0x71635b4
```

## Gallop.SingleModeCookGetChoiceRewardResponse

### `public Void .ctor() { }`

RVA `0x812aa50` → file `0x8126a50`

```
  00812aa50  aa1f03e1  mov x1, xzr
  00812aa54  17e99554  b 0x7b8ffa4
  00812aa58  aa1f03e1  mov x1, xzr
  00812aa5c  17c0e2d6  b 0x71635b4
  00812aa60  2a1f03e0  mov w0, wzr
  00812aa64  d65f03c0  ret
```

### `public Int32 get_CacheTime() { }`

RVA `0x812aa60` → file `0x8126a60`

```
  00812aa60  2a1f03e0  mov w0, wzr
  00812aa64  d65f03c0  ret
```

### `public Boolean get_IsCompressed() { }`

RVA `0x812aa68` → file `0x8126a68`

```
  00812aa68  52800020  movz w0, #0x1
  00812aa6c  d65f03c0  ret
```

### `public Void .ctor(SingleModeCookGetChoiceRewardRequest request, Action`1 onSuccess, Action`3 onError) { }`

RVA `0x812a928` → file `0x8126928`

```
  00812a928  f81b0ffe  .inst 0xf81b0ffe
  00812a92c  a90167fa  stp x26, x25, [sp, #16]
  00812a930  a9025ff8  stp x24, x23, [sp, #32]
  00812a934  a90357f6  stp x22, x21, [sp, #48]
  00812a938  a9044ff4  stp x20, x19, [sp, #64]
  00812a93c  90033979  adrp x25, 0xe856000
  00812a940  b00185fa  adrp x26, 0xb1e7000
  00812a944  b00185f7  adrp x23, 0xb1e7000
  00812a948  b0018978  adrp x24, 0xb257000
  00812a94c  396ab328  ldrb w8, [x25, #0xaac]
  00812a950  f941cb5a  ldr x26, [x26, #0x390]
  00812a954  f941cef7  ldr x23, [x23, #0x398]
```

### `public Void SetHeader(String key, String value) { }`

RVA `0x812aa70` → file `0x8126a70`

```
  00812aa70  f81d0ffe  .inst 0xf81d0ffe
  00812aa74  a90157f6  stp x22, x21, [sp, #16]
  00812aa78  a9024ff4  stp x20, x19, [sp, #32]
  00812aa7c  90033976  adrp x22, 0xe856000
  00812aa80  396ab6c8  ldrb w8, [x22, #0xaad]
  00812aa84  aa0203f3  mov x19, x2
  00812aa88  aa0103f4  mov x20, x1
  00812aa8c  aa0003f5  mov x21, x0
  00812aa90  370000c8  tbnz x8, #0, 0x812aaa8
  00812aa94  b00185e0  adrp x0, 0xb1e7000
  00812aa98  f945f000  ldr x0, [x0, #0xbe0]
  00812aa9c  9716ebe8  bl 0x46e5a3c
```

## Gallop.SingleModeFreeGetChoiceRewardResponse

### `public Void .ctor() { }`

RVA `0x8238d44` → file `0x8234d44`

```
  008238d44  aa1f03e1  mov x1, xzr
  008238d48  17e55c97  b 0x7b8ffa4
  008238d4c  aa1f03e1  mov x1, xzr
  008238d50  17bcaa19  b 0x71635b4
  008238d54  2a1f03e0  mov w0, wzr
  008238d58  d65f03c0  ret
```

### `public Int32 get_CacheTime() { }`

RVA `0x8238d54` → file `0x8234d54`

```
  008238d54  2a1f03e0  mov w0, wzr
  008238d58  d65f03c0  ret
```

### `public Boolean get_IsCompressed() { }`

RVA `0x8238d5c` → file `0x8234d5c`

```
  008238d5c  52800020  movz w0, #0x1
  008238d60  d65f03c0  ret
```

### `public Void .ctor(SingleModeFreeGetChoiceRewardRequest request, Action`1 onSuccess, Action`3 onError) { }`

RVA `0x8238c1c` → file `0x8234c1c`

```
  008238c1c  f81b0ffe  .inst 0xf81b0ffe
  008238c20  a90167fa  stp x26, x25, [sp, #16]
  008238c24  a9025ff8  stp x24, x23, [sp, #32]
  008238c28  a90357f6  stp x22, x21, [sp, #48]
  008238c2c  a9044ff4  stp x20, x19, [sp, #64]
  008238c30  d00330f9  adrp x25, 0xe856000
  008238c34  f0017d7a  adrp x26, 0xb1e7000
  008238c38  f0017d77  adrp x23, 0xb1e7000
  008238c3c  b0018118  adrp x24, 0xb259000
  008238c40  397cef28  ldrb w8, [x25, #0xf3b]
  008238c44  f941cb5a  ldr x26, [x26, #0x390]
  008238c48  f941cef7  ldr x23, [x23, #0x398]
```

### `public Void SetHeader(String key, String value) { }`

RVA `0x8238d64` → file `0x8234d64`

```
  008238d64  f81d0ffe  .inst 0xf81d0ffe
  008238d68  a90157f6  stp x22, x21, [sp, #16]
  008238d6c  a9024ff4  stp x20, x19, [sp, #32]
  008238d70  d00330f6  adrp x22, 0xe856000
  008238d74  397cf2c8  ldrb w8, [x22, #0xf3c]
  008238d78  aa0203f3  mov x19, x2
  008238d7c  aa0103f4  mov x20, x1
  008238d80  aa0003f5  mov x21, x0
  008238d84  370000c8  tbnz x8, #0, 0x8238d9c
  008238d88  f0017d60  adrp x0, 0xb1e7000
  008238d8c  f945f000  ldr x0, [x0, #0xbe0]
  008238d90  9712b32b  bl 0x46e5a3c
```

## Gallop.SingleModeGetChoiceRewardResponse

### `public Void .ctor() { }`

RVA `0x823e9d8` → file `0x823a9d8`

```
  00823e9d8  aa1f03e1  mov x1, xzr
  00823e9dc  17e54572  b 0x7b8ffa4
  00823e9e0  aa1f03e1  mov x1, xzr
  00823e9e4  17bc92f4  b 0x71635b4
  00823e9e8  2a1f03e0  mov w0, wzr
  00823e9ec  d65f03c0  ret
```

### `public Int32 get_CacheTime() { }`

RVA `0x823e9e8` → file `0x823a9e8`

```
  00823e9e8  2a1f03e0  mov w0, wzr
  00823e9ec  d65f03c0  ret
```

### `public Boolean get_IsCompressed() { }`

RVA `0x823e9f0` → file `0x823a9f0`

```
  00823e9f0  52800020  movz w0, #0x1
  00823e9f4  d65f03c0  ret
```

### `public Void .ctor(SingleModeGetChoiceRewardRequest request, Action`1 onSuccess, Action`3 onError) { }`

RVA `0x823e8b0` → file `0x823a8b0`

```
  00823e8b0  f81b0ffe  .inst 0xf81b0ffe
  00823e8b4  a90167fa  stp x26, x25, [sp, #16]
  00823e8b8  a9025ff8  stp x24, x23, [sp, #32]
  00823e8bc  a90357f6  stp x22, x21, [sp, #48]
  00823e8c0  a9044ff4  stp x20, x19, [sp, #64]
  00823e8c4  900330d9  adrp x25, 0xe856000
  00823e8c8  b0017d5a  adrp x26, 0xb1e7000
  00823e8cc  b0017d57  adrp x23, 0xb1e7000
  00823e8d0  f00180d8  adrp x24, 0xb259000
  00823e8d4  397e5728  ldrb w8, [x25, #0xf95]
  00823e8d8  f941cb5a  ldr x26, [x26, #0x390]
  00823e8dc  f941cef7  ldr x23, [x23, #0x398]
```

### `public Void SetHeader(String key, String value) { }`

RVA `0x823e9f8` → file `0x823a9f8`

```
  00823e9f8  f81d0ffe  .inst 0xf81d0ffe
  00823e9fc  a90157f6  stp x22, x21, [sp, #16]
  00823ea00  a9024ff4  stp x20, x19, [sp, #32]
  00823ea04  900330d6  adrp x22, 0xe856000
  00823ea08  397e5ac8  ldrb w8, [x22, #0xf96]
  00823ea0c  aa0203f3  mov x19, x2
  00823ea10  aa0103f4  mov x20, x1
  00823ea14  aa0003f5  mov x21, x0
  00823ea18  370000c8  tbnz x8, #0, 0x823ea30
  00823ea1c  b0017d40  adrp x0, 0xb1e7000
  00823ea20  f945f000  ldr x0, [x0, #0xbe0]
  00823ea24  97129c06  bl 0x46e5a3c
```

## Gallop.SingleModeLegendGetChoiceRewardResponse

### `public Void .ctor() { }`

RVA `0x8244c98` → file `0x8240c98`

```
  008244c98  aa1f03e1  mov x1, xzr
  008244c9c  17e52cc2  b 0x7b8ffa4
  008244ca0  aa1f03e1  mov x1, xzr
  008244ca4  17bc7a44  b 0x71635b4
  008244ca8  2a1f03e0  mov w0, wzr
  008244cac  d65f03c0  ret
```

### `public Int32 get_CacheTime() { }`

RVA `0x8244ca8` → file `0x8240ca8`

```
  008244ca8  2a1f03e0  mov w0, wzr
  008244cac  d65f03c0  ret
```

### `public Boolean get_IsCompressed() { }`

RVA `0x8244cb0` → file `0x8240cb0`

```
  008244cb0  52800020  movz w0, #0x1
  008244cb4  d65f03c0  ret
```

### `public Void .ctor(SingleModeLegendGetChoiceRewardRequest request, Action`1 onSuccess, Action`3 onError) { }`

RVA `0x8244b70` → file `0x8240b70`

```
  008244b70  f81b0ffe  .inst 0xf81b0ffe
  008244b74  a90167fa  stp x26, x25, [sp, #16]
  008244b78  a9025ff8  stp x24, x23, [sp, #32]
  008244b7c  a90357f6  stp x22, x21, [sp, #48]
  008244b80  a9044ff4  stp x20, x19, [sp, #64]
  008244b84  d0033099  adrp x25, 0xe856000
  008244b88  f0017d1a  adrp x26, 0xb1e7000
  008244b8c  f0017d17  adrp x23, 0xb1e7000
  008244b90  d00180b8  adrp x24, 0xb25a000
  008244b94  397fd728  ldrb w8, [x25, #0xff5]
  008244b98  f941cb5a  ldr x26, [x26, #0x390]
  008244b9c  f941cef7  ldr x23, [x23, #0x398]
```

### `public Void SetHeader(String key, String value) { }`

RVA `0x8244cb8` → file `0x8240cb8`

```
  008244cb8  f81d0ffe  .inst 0xf81d0ffe
  008244cbc  a90157f6  stp x22, x21, [sp, #16]
  008244cc0  a9024ff4  stp x20, x19, [sp, #32]
  008244cc4  d0033096  adrp x22, 0xe856000
  008244cc8  397fdac8  ldrb w8, [x22, #0xff6]
  008244ccc  aa0203f3  mov x19, x2
  008244cd0  aa0103f4  mov x20, x1
  008244cd4  aa0003f5  mov x21, x0
  008244cd8  370000c8  tbnz x8, #0, 0x8244cf0
  008244cdc  f0017d00  adrp x0, 0xb1e7000
  008244ce0  f945f000  ldr x0, [x0, #0xbe0]
  008244ce4  97128356  bl 0x46e5a3c
```

## Gallop.SingleModeLiveGetChoiceRewardResponse

### `public Void .ctor() { }`

RVA `0x8349ffc` → file `0x8345ffc`

```
  008349ffc  aa1f03e1  mov x1, xzr
  00834a000  17e117e9  b 0x7b8ffa4
  00834a004  aa1f03e1  mov x1, xzr
  00834a008  17b8656b  b 0x71635b4
  00834a00c  2a1f03e0  mov w0, wzr
  00834a010  d65f03c0  ret
```

### `public Int32 get_CacheTime() { }`

RVA `0x834a00c` → file `0x834600c`

```
  00834a00c  2a1f03e0  mov w0, wzr
  00834a010  d65f03c0  ret
```

### `public Boolean get_IsCompressed() { }`

RVA `0x834a014` → file `0x8346014`

```
  00834a014  52800020  movz w0, #0x1
  00834a018  d65f03c0  ret
```

### `public Void .ctor(SingleModeLiveGetChoiceRewardRequest request, Action`1 onSuccess, Action`3 onError) { }`

RVA `0x8349ed4` → file `0x8345ed4`

```
  008349ed4  f81b0ffe  .inst 0xf81b0ffe
  008349ed8  a90167fa  stp x26, x25, [sp, #16]
  008349edc  a9025ff8  stp x24, x23, [sp, #32]
  008349ee0  a90357f6  stp x22, x21, [sp, #48]
  008349ee4  a9044ff4  stp x20, x19, [sp, #64]
  008349ee8  d0032879  adrp x25, 0xe857000
  008349eec  d00174fa  adrp x26, 0xb1e7000
  008349ef0  d00174f7  adrp x23, 0xb1e7000
  008349ef4  d0017898  adrp x24, 0xb25b000
  008349ef8  394ee328  ldrb w8, [x25, #0x3b8]
  008349efc  f941cb5a  ldr x26, [x26, #0x390]
  008349f00  f941cef7  ldr x23, [x23, #0x398]
```

### `public Void SetHeader(String key, String value) { }`

RVA `0x834a01c` → file `0x834601c`

```
  00834a01c  f81d0ffe  .inst 0xf81d0ffe
  00834a020  a90157f6  stp x22, x21, [sp, #16]
  00834a024  a9024ff4  stp x20, x19, [sp, #32]
  00834a028  b0032876  adrp x22, 0xe857000
  00834a02c  394ee6c8  ldrb w8, [x22, #0x3b9]
  00834a030  aa0203f3  mov x19, x2
  00834a034  aa0103f4  mov x20, x1
  00834a038  aa0003f5  mov x21, x0
  00834a03c  370000c8  tbnz x8, #0, 0x834a054
  00834a040  b00174e0  adrp x0, 0xb1e7000
  00834a044  f945f000  ldr x0, [x0, #0xbe0]
  00834a048  970e6e7d  bl 0x46e5a3c
```

## Gallop.SingleModeMainTrainingCuttController

### `private Boolean TryGetPioneerOverrideTrainingLevel(TrainingCommandId commandId, out Int32 level) { }`

RVA `0x8f6f270` → file `0x8f6b270`

```
  008f6f270  f81d0ffe  .inst 0xf81d0ffe
  008f6f274  a90157f6  stp x22, x21, [sp, #16]
  008f6f278  a9024ff4  stp x20, x19, [sp, #32]
  008f6f27c  f002c775  adrp x21, 0xe85e000
  008f6f280  f0011a16  adrp x22, 0xb2b2000
  008f6f284  396abea8  ldrb w8, [x21, #0xaaf]
  008f6f288  f9446ad6  ldr x22, [x22, #0x8d0]
  008f6f28c  aa0203f3  mov x19, x2
  008f6f290  2a0103f4  mov w20, w1
  008f6f294  370002a8  tbnz x8, #0, 0x8f6f2e8
  008f6f298  f0011a00  adrp x0, 0xb2b2000
  008f6f29c  f9446c00  ldr x0, [x0, #0x8d8]
```

### `private IEnumerator PlayExecTrainingBeforePlayCutScenarioPioneer(CuttPlayInfo playInfo) { }`

RVA `0x8f6f41c` → file `0x8f6b41c`

```
  008f6f41c  f81d0ffe  .inst 0xf81d0ffe
  008f6f420  a90157f6  stp x22, x21, [sp, #16]
  008f6f424  a9024ff4  stp x20, x19, [sp, #32]
  008f6f428  f002c775  adrp x21, 0xe85e000
  008f6f42c  f0011a16  adrp x22, 0xb2b2000
  008f6f430  396ac2a8  ldrb w8, [x21, #0xab0]
  008f6f434  f94482d6  ldr x22, [x22, #0x900]
  008f6f438  aa0103f3  mov x19, x1
  008f6f43c  aa0003f4  mov x20, x0
  008f6f440  370000c8  tbnz x8, #0, 0x8f6f458
  008f6f444  f0011a00  adrp x0, 0xb2b2000
  008f6f448  f9448000  ldr x0, [x0, #0x900]
```

### `private IEnumerator PlayExecTrainingBeforePlayCutPioneerShimaTraining(CuttPlayInfo playInfo) { }`

RVA `0x8f6f490` → file `0x8f6b490`

```
  008f6f490  f81d0ffe  .inst 0xf81d0ffe
  008f6f494  a90157f6  stp x22, x21, [sp, #16]
  008f6f498  a9024ff4  stp x20, x19, [sp, #32]
  008f6f49c  f002c775  adrp x21, 0xe85e000
  008f6f4a0  f0011a16  adrp x22, 0xb2b2000
  008f6f4a4  396ac6a8  ldrb w8, [x21, #0xab1]
  008f6f4a8  f94486d6  ldr x22, [x22, #0x908]
  008f6f4ac  aa0103f3  mov x19, x1
  008f6f4b0  aa0003f4  mov x20, x0
  008f6f4b4  370000c8  tbnz x8, #0, 0x8f6f4cc
  008f6f4b8  f0011a00  adrp x0, 0xb2b2000
  008f6f4bc  f9448400  ldr x0, [x0, #0x908]
```

### `private StartShimaTrainingCuttContext CreateStartShimaTrainingCuttContext(CuttPlayInfo playInfo) { }`

RVA `0x8f6f504` → file `0x8f6b504`

```
  008f6f504  a9be57fe  stp x30, x21, [sp, #-32]
  008f6f508  a9014ff4  stp x20, x19, [sp, #16]
  008f6f50c  f002c774  adrp x20, 0xe85e000
  008f6f510  f0011a15  adrp x21, 0xb2b2000
  008f6f514  396aca88  ldrb w8, [x20, #0xab2]
  008f6f518  f9447ab5  ldr x21, [x21, #0x8f0]
  008f6f51c  aa0103f3  mov x19, x1
  008f6f520  37000128  tbnz x8, #0, 0x8f6f544
  008f6f524  f0011a00  adrp x0, 0xb2b2000
  008f6f528  f9447800  ldr x0, [x0, #0x8f0]
  008f6f52c  96ddd944  bl 0x46e5a3c
  008f6f530  f0011a00  adrp x0, 0xb2b2000
```

### `private IEnumerator PlayTagTrainingPioneerShimaTraining(CuttPlayInfo playInfo) { }`

RVA `0x8f6f5c4` → file `0x8f6b5c4`

```
  008f6f5c4  f81d0ffe  .inst 0xf81d0ffe
  008f6f5c8  a90157f6  stp x22, x21, [sp, #16]
  008f6f5cc  a9024ff4  stp x20, x19, [sp, #32]
  008f6f5d0  f002c775  adrp x21, 0xe85e000
  008f6f5d4  f0011a16  adrp x22, 0xb2b2000
  008f6f5d8  396acea8  ldrb w8, [x21, #0xab3]
  008f6f5dc  f9448ed6  ldr x22, [x22, #0x918]
  008f6f5e0  aa0103f3  mov x19, x1
  008f6f5e4  aa0003f4  mov x20, x0
  008f6f5e8  370000c8  tbnz x8, #0, 0x8f6f600
  008f6f5ec  f0011a00  adrp x0, 0xb2b2000
  008f6f5f0  f9448c00  ldr x0, [x0, #0x918]
```

## Gallop.SingleModeMechaGetChoiceRewardResponse

### `public Void .ctor() { }`

RVA `0x83552f8` → file `0x83512f8`

```
  0083552f8  aa1f03e1  mov x1, xzr
  0083552fc  17e0eb2a  b 0x7b8ffa4
  008355300  aa1f03e1  mov x1, xzr
  008355304  17b838ac  b 0x71635b4
  008355308  2a1f03e0  mov w0, wzr
  00835530c  d65f03c0  ret
```

### `public Int32 get_CacheTime() { }`

RVA `0x8355308` → file `0x8351308`

```
  008355308  2a1f03e0  mov w0, wzr
  00835530c  d65f03c0  ret
```

### `public Boolean get_IsCompressed() { }`

RVA `0x8355310` → file `0x8351310`

```
  008355310  52800020  movz w0, #0x1
  008355314  d65f03c0  ret
```

### `public Void .ctor(SingleModeMechaGetChoiceRewardRequest request, Action`1 onSuccess, Action`3 onError) { }`

RVA `0x83551d0` → file `0x83511d0`

```
  0083551d0  f81b0ffe  .inst 0xf81b0ffe
  0083551d4  a90167fa  stp x26, x25, [sp, #16]
  0083551d8  a9025ff8  stp x24, x23, [sp, #32]
  0083551dc  a90357f6  stp x22, x21, [sp, #48]
  0083551e0  a9044ff4  stp x20, x19, [sp, #64]
  0083551e4  d0032819  adrp x25, 0xe857000
  0083551e8  d001749a  adrp x26, 0xb1e7000
  0083551ec  d0017497  adrp x23, 0xb1e7000
  0083551f0  f0017838  adrp x24, 0xb25c000
  0083551f4  39519b28  ldrb w8, [x25, #0x466]
  0083551f8  f941cb5a  ldr x26, [x26, #0x390]
  0083551fc  f941cef7  ldr x23, [x23, #0x398]
```

### `public Void SetHeader(String key, String value) { }`

RVA `0x8355318` → file `0x8351318`

```
  008355318  f81d0ffe  .inst 0xf81d0ffe
  00835531c  a90157f6  stp x22, x21, [sp, #16]
  008355320  a9024ff4  stp x20, x19, [sp, #32]
  008355324  d0032816  adrp x22, 0xe857000
  008355328  39519ec8  ldrb w8, [x22, #0x467]
  00835532c  aa0203f3  mov x19, x2
  008355330  aa0103f4  mov x20, x1
  008355334  aa0003f5  mov x21, x0
  008355338  370000c8  tbnz x8, #0, 0x8355350
  00835533c  d0017480  adrp x0, 0xb1e7000
  008355340  f945f000  ldr x0, [x0, #0xbe0]
  008355344  970e41be  bl 0x46e5a3c
```

## Gallop.SingleModeOnsenGetChoiceRewardResponse

### `public Void .ctor() { }`

RVA `0x74c192c` → file `0x74bd92c`

```
  0074c192c  aa1f03e1  mov x1, xzr
  0074c1930  141b399d  b 0x7b8ffa4
  0074c1934  aa1f03e1  mov x1, xzr
  0074c1938  17f2871f  b 0x71635b4
  0074c193c  2a1f03e0  mov w0, wzr
  0074c1940  d65f03c0  ret
```

### `public Int32 get_CacheTime() { }`

RVA `0x74c193c` → file `0x74bd93c`

```
  0074c193c  2a1f03e0  mov w0, wzr
  0074c1940  d65f03c0  ret
```

### `public Boolean get_IsCompressed() { }`

RVA `0x74c1944` → file `0x74bd944`

```
  0074c1944  52800020  movz w0, #0x1
  0074c1948  d65f03c0  ret
```

### `public Void .ctor(SingleModeOnsenGetChoiceRewardRequest request, Action`1 onSuccess, Action`3 onError) { }`

RVA `0x74c1804` → file `0x74bd804`

```
  0074c1804  f81b0ffe  .inst 0xf81b0ffe
  0074c1808  a90167fa  stp x26, x25, [sp, #16]
  0074c180c  a9025ff8  stp x24, x23, [sp, #32]
  0074c1810  a90357f6  stp x22, x21, [sp, #48]
  0074c1814  a9044ff4  stp x20, x19, [sp, #64]
  0074c1818  d0039c99  adrp x25, 0xe853000
  0074c181c  d001e93a  adrp x26, 0xb1e7000
  0074c1820  d001e937  adrp x23, 0xb1e7000
  0074c1824  b001eb58  adrp x24, 0xb22a000
  0074c1828  395cb328  ldrb w8, [x25, #0x72c]
  0074c182c  f941cb5a  ldr x26, [x26, #0x390]
  0074c1830  f941cef7  ldr x23, [x23, #0x398]
```

### `public Void SetHeader(String key, String value) { }`

RVA `0x74c194c` → file `0x74bd94c`

```
  0074c194c  f81d0ffe  .inst 0xf81d0ffe
  0074c1950  a90157f6  stp x22, x21, [sp, #16]
  0074c1954  a9024ff4  stp x20, x19, [sp, #32]
  0074c1958  d0039c96  adrp x22, 0xe853000
  0074c195c  395cb6c8  ldrb w8, [x22, #0x72d]
  0074c1960  aa0203f3  mov x19, x2
  0074c1964  aa0103f4  mov x20, x1
  0074c1968  aa0003f5  mov x21, x0
  0074c196c  370000c8  tbnz x8, #0, 0x74c1984
  0074c1970  d001e920  adrp x0, 0xb1e7000
  0074c1974  f945f000  ldr x0, [x0, #0xbe0]
  0074c1978  97489031  bl 0x46e5a3c
```

## Gallop.SingleModeParamsIncDecInfo

### `public Void .ctor() { }`

RVA `0x7b9780c` → file `0x7b9380c`

```
  007b9780c  aa1f03e1  mov x1, xzr
  007b97810  17d72f69  b 0x71635b4
  007b97814  aa1f03e1  mov x1, xzr
  007b97818  17d72f67  b 0x71635b4
  007b9781c  aa1f03e1  mov x1, xzr
  007b97820  17d72f65  b 0x71635b4
  007b97824  aa1f03e1  mov x1, xzr
  007b97828  17d72f63  b 0x71635b4
  007b9782c  aa1f03e1  mov x1, xzr
  007b97830  17d72f61  b 0x71635b4
  007b97834  aa1f03e1  mov x1, xzr
  007b97838  17d72f5f  b 0x71635b4
```

### `public Void .ctor() { }`

RVA `0x7b97814` → file `0x7b93814`

```
  007b97814  aa1f03e1  mov x1, xzr
  007b97818  17d72f67  b 0x71635b4
  007b9781c  aa1f03e1  mov x1, xzr
  007b97820  17d72f65  b 0x71635b4
  007b97824  aa1f03e1  mov x1, xzr
  007b97828  17d72f63  b 0x71635b4
  007b9782c  aa1f03e1  mov x1, xzr
  007b97830  17d72f61  b 0x71635b4
  007b97834  aa1f03e1  mov x1, xzr
  007b97838  17d72f5f  b 0x71635b4
  007b9783c  aa1f03e1  mov x1, xzr
  007b97840  17d72f5d  b 0x71635b4
```

### `public Void .ctor() { }`

RVA `0x7b9781c` → file `0x7b9381c`

```
  007b9781c  aa1f03e1  mov x1, xzr
  007b97820  17d72f65  b 0x71635b4
  007b97824  aa1f03e1  mov x1, xzr
  007b97828  17d72f63  b 0x71635b4
  007b9782c  aa1f03e1  mov x1, xzr
  007b97830  17d72f61  b 0x71635b4
  007b97834  aa1f03e1  mov x1, xzr
  007b97838  17d72f5f  b 0x71635b4
  007b9783c  aa1f03e1  mov x1, xzr
  007b97840  17d72f5d  b 0x71635b4
  007b97844  aa1f03e1  mov x1, xzr
  007b97848  17d72f5b  b 0x71635b4
```

### `public Void .ctor() { }`

RVA `0x7b97824` → file `0x7b93824`

```
  007b97824  aa1f03e1  mov x1, xzr
  007b97828  17d72f63  b 0x71635b4
  007b9782c  aa1f03e1  mov x1, xzr
  007b97830  17d72f61  b 0x71635b4
  007b97834  aa1f03e1  mov x1, xzr
  007b97838  17d72f5f  b 0x71635b4
  007b9783c  aa1f03e1  mov x1, xzr
  007b97840  17d72f5d  b 0x71635b4
  007b97844  aa1f03e1  mov x1, xzr
  007b97848  17d72f5b  b 0x71635b4
  007b9784c  aa1f03e1  mov x1, xzr
  007b97850  17d72f59  b 0x71635b4
```

### `public Void .ctor() { }`

RVA `0x7b9782c` → file `0x7b9382c`

```
  007b9782c  aa1f03e1  mov x1, xzr
  007b97830  17d72f61  b 0x71635b4
  007b97834  aa1f03e1  mov x1, xzr
  007b97838  17d72f5f  b 0x71635b4
  007b9783c  aa1f03e1  mov x1, xzr
  007b97840  17d72f5d  b 0x71635b4
  007b97844  aa1f03e1  mov x1, xzr
  007b97848  17d72f5b  b 0x71635b4
  007b9784c  aa1f03e1  mov x1, xzr
  007b97850  17d72f59  b 0x71635b4
  007b97854  aa1f03e1  mov x1, xzr
  007b97858  17d72f57  b 0x71635b4
```

## Gallop.SingleModePioneerGetChoiceRewardResponse

### `public Void .ctor() { }`

RVA `0x74cc5fc` → file `0x74c85fc`

```
  0074cc5fc  aa1f03e1  mov x1, xzr
  0074cc600  141b0e69  b 0x7b8ffa4
  0074cc604  aa1f03e1  mov x1, xzr
  0074cc608  17f25beb  b 0x71635b4
  0074cc60c  2a1f03e0  mov w0, wzr
  0074cc610  d65f03c0  ret
```

### `public Int32 get_CacheTime() { }`

RVA `0x74cc60c` → file `0x74c860c`

```
  0074cc60c  2a1f03e0  mov w0, wzr
  0074cc610  d65f03c0  ret
```

### `public Boolean get_IsCompressed() { }`

RVA `0x74cc614` → file `0x74c8614`

```
  0074cc614  52800020  movz w0, #0x1
  0074cc618  d65f03c0  ret
```

### `public Void .ctor(SingleModePioneerGetChoiceRewardRequest request, Action`1 onSuccess, Action`3 onError) { }`

RVA `0x74cc4d4` → file `0x74c84d4`

```
  0074cc4d4  f81b0ffe  .inst 0xf81b0ffe
  0074cc4d8  a90167fa  stp x26, x25, [sp, #16]
  0074cc4dc  a9025ff8  stp x24, x23, [sp, #32]
  0074cc4e0  a90357f6  stp x22, x21, [sp, #48]
  0074cc4e4  a9044ff4  stp x20, x19, [sp, #64]
  0074cc4e8  f0039c39  adrp x25, 0xe853000
  0074cc4ec  f001e8da  adrp x26, 0xb1e7000
  0074cc4f0  f001e8d7  adrp x23, 0xb1e7000
  0074cc4f4  d001eaf8  adrp x24, 0xb22a000
  0074cc4f8  395f5328  ldrb w8, [x25, #0x7d4]
  0074cc4fc  f941cb5a  ldr x26, [x26, #0x390]
  0074cc500  f941cef7  ldr x23, [x23, #0x398]
```

### `public Void SetHeader(String key, String value) { }`

RVA `0x74cc61c` → file `0x74c861c`

```
  0074cc61c  f81d0ffe  .inst 0xf81d0ffe
  0074cc620  a90157f6  stp x22, x21, [sp, #16]
  0074cc624  a9024ff4  stp x20, x19, [sp, #32]
  0074cc628  f0039c36  adrp x22, 0xe853000
  0074cc62c  395f56c8  ldrb w8, [x22, #0x7d5]
  0074cc630  aa0203f3  mov x19, x2
  0074cc634  aa0103f4  mov x20, x1
  0074cc638  aa0003f5  mov x21, x0
  0074cc63c  370000c8  tbnz x8, #0, 0x74cc654
  0074cc640  f001e8c0  adrp x0, 0xb1e7000
  0074cc644  f945f000  ldr x0, [x0, #0xbe0]
  0074cc648  974864fd  bl 0x46e5a3c
```

## Gallop.SingleModeRaceRandomProgram

### `public Void .ctor() { }`

RVA `0x7b978bc` → file `0x7b938bc`

```
  007b978bc  aa1f03e1  mov x1, xzr
  007b978c0  17d72f3d  b 0x71635b4
  007b978c4  aa1f03e1  mov x1, xzr
  007b978c8  17d72f3b  b 0x71635b4
  007b978cc  aa1f03e1  mov x1, xzr
  007b978d0  17d72f39  b 0x71635b4
  007b978d4  aa1f03e1  mov x1, xzr
  007b978d8  17d72f37  b 0x71635b4
  007b978dc  aa1f03e1  mov x1, xzr
  007b978e0  17d72f35  b 0x71635b4
  007b978e4  aa1f03e1  mov x1, xzr
  007b978e8  17d72f33  b 0x71635b4
```

### `public Void .ctor() { }`

RVA `0x7b978c4` → file `0x7b938c4`

```
  007b978c4  aa1f03e1  mov x1, xzr
  007b978c8  17d72f3b  b 0x71635b4
  007b978cc  aa1f03e1  mov x1, xzr
  007b978d0  17d72f39  b 0x71635b4
  007b978d4  aa1f03e1  mov x1, xzr
  007b978d8  17d72f37  b 0x71635b4
  007b978dc  aa1f03e1  mov x1, xzr
  007b978e0  17d72f35  b 0x71635b4
  007b978e4  aa1f03e1  mov x1, xzr
  007b978e8  17d72f33  b 0x71635b4
  007b978ec  aa1f03e1  mov x1, xzr
  007b978f0  17d72f31  b 0x71635b4
```

### `public Void .ctor() { }`

RVA `0x7b978cc` → file `0x7b938cc`

```
  007b978cc  aa1f03e1  mov x1, xzr
  007b978d0  17d72f39  b 0x71635b4
  007b978d4  aa1f03e1  mov x1, xzr
  007b978d8  17d72f37  b 0x71635b4
  007b978dc  aa1f03e1  mov x1, xzr
  007b978e0  17d72f35  b 0x71635b4
  007b978e4  aa1f03e1  mov x1, xzr
  007b978e8  17d72f33  b 0x71635b4
  007b978ec  aa1f03e1  mov x1, xzr
  007b978f0  17d72f31  b 0x71635b4
  007b978f4  aa1f03e1  mov x1, xzr
  007b978f8  17d72f2f  b 0x71635b4
```

### `public Void .ctor() { }`

RVA `0x7b978d4` → file `0x7b938d4`

```
  007b978d4  aa1f03e1  mov x1, xzr
  007b978d8  17d72f37  b 0x71635b4
  007b978dc  aa1f03e1  mov x1, xzr
  007b978e0  17d72f35  b 0x71635b4
  007b978e4  aa1f03e1  mov x1, xzr
  007b978e8  17d72f33  b 0x71635b4
  007b978ec  aa1f03e1  mov x1, xzr
  007b978f0  17d72f31  b 0x71635b4
  007b978f4  aa1f03e1  mov x1, xzr
  007b978f8  17d72f2f  b 0x71635b4
  007b978fc  aa1f03e1  mov x1, xzr
  007b97900  17d72f2d  b 0x71635b4
```

### `public Void .ctor() { }`

RVA `0x7b978dc` → file `0x7b938dc`

```
  007b978dc  aa1f03e1  mov x1, xzr
  007b978e0  17d72f35  b 0x71635b4
  007b978e4  aa1f03e1  mov x1, xzr
  007b978e8  17d72f33  b 0x71635b4
  007b978ec  aa1f03e1  mov x1, xzr
  007b978f0  17d72f31  b 0x71635b4
  007b978f4  aa1f03e1  mov x1, xzr
  007b978f8  17d72f2f  b 0x71635b4
  007b978fc  aa1f03e1  mov x1, xzr
  007b97900  17d72f2d  b 0x71635b4
  007b97904  aa1f03e1  mov x1, xzr
  007b97908  17d72f2b  b 0x71635b4
```

## Gallop.SingleModeRamenAPI

### `public Boolean IsDateChangeCheckAPI(Type request) { }`

RVA `0x92f5d90` → file `0x92f1d90`

```
  0092f5d90  a9bf4ffe  stp x30, x19, [sp, #-16]
  0092f5d94  aa0103f3  mov x19, x1
  0092f5d98  9400000b  bl 0x92f5dc4
  0092f5d9c  37000080  tbnz x0, #0, 0x92f5dac
  0092f5da0  aa1303e1  mov x1, x19
  0092f5da4  94000029  bl 0x92f5e48
  0092f5da8  36000080  tbz x0, #0, 0x92f5db8
  0092f5dac  52800020  movz w0, #0x1
  0092f5db0  a8c14ffe  ldp x30, x19, [sp, #16]!
  0092f5db4  d65f03c0  ret
```

### `private Boolean IsSingleModeRaceEndRequest(Type request) { }`

RVA `0x92f5dc4` → file `0x92f1dc4`

```
  0092f5dc4  f81d0ffe  .inst 0xf81d0ffe
  0092f5dc8  a90157f6  stp x22, x21, [sp, #16]
  0092f5dcc  a9024ff4  stp x20, x19, [sp, #32]
  0092f5dd0  9002ab76  adrp x22, 0xe861000
  0092f5dd4  f000fa34  adrp x20, 0xb23c000
  0092f5dd8  f000f795  adrp x21, 0xb1e8000
  0092f5ddc  3960bac8  ldrb w8, [x22, #0x82e]
  0092f5de0  f946ba94  ldr x20, [x20, #0xd70]
  0092f5de4  f94062b5  ldr x21, [x21, #0xc0]
  0092f5de8  aa0103f3  mov x19, x1
  0092f5dec  37000128  tbnz x8, #0, 0x92f5e10
  0092f5df0  f000fa20  adrp x0, 0xb23c000
```

### `private Boolean IsSingleModeFinishRequest(Type request) { }`

RVA `0x92f5e48` → file `0x92f1e48`

```
  0092f5e48  f81d0ffe  .inst 0xf81d0ffe
  0092f5e4c  a90157f6  stp x22, x21, [sp, #16]
  0092f5e50  a9024ff4  stp x20, x19, [sp, #32]
  0092f5e54  9002ab76  adrp x22, 0xe861000
  0092f5e58  f000fa34  adrp x20, 0xb23c000
  0092f5e5c  f000f795  adrp x21, 0xb1e8000
  0092f5e60  3960bec8  ldrb w8, [x22, #0x82f]
  0092f5e64  f9468294  ldr x20, [x20, #0xd00]
  0092f5e68  f94062b5  ldr x21, [x21, #0xc0]
  0092f5e6c  aa0103f3  mov x19, x1
  0092f5e70  37000128  tbnz x8, #0, 0x92f5e94
  0092f5e74  f000fa20  adrp x0, 0xb23c000
```

### `private Boolean IsSingleModeContinueRequest(Type request) { }`

RVA `0x92f5ecc` → file `0x92f1ecc`

```
  0092f5ecc  f81d0ffe  .inst 0xf81d0ffe
  0092f5ed0  a90157f6  stp x22, x21, [sp, #16]
  0092f5ed4  a9024ff4  stp x20, x19, [sp, #32]
  0092f5ed8  9002ab76  adrp x22, 0xe861000
  0092f5edc  f000fa34  adrp x20, 0xb23c000
  0092f5ee0  f000f795  adrp x21, 0xb1e8000
  0092f5ee4  3960c2c8  ldrb w8, [x22, #0x830]
  0092f5ee8  f9460a94  ldr x20, [x20, #0xc10]
  0092f5eec  f94062b5  ldr x21, [x21, #0xc0]
  0092f5ef0  aa0103f3  mov x19, x1
  0092f5ef4  37000128  tbnz x8, #0, 0x92f5f18
  0092f5ef8  f000fa20  adrp x0, 0xb23c000
```

### `public Void SendStart(SingleModeStartRequestCommon requestCommon, Action`1 onSuccess) { }`

RVA `0x92f5f50` → file `0x92f1f50`

```
  0092f5f50  d10103ff  sub sp, sp, #0x40
  0092f5f54  f9000bfe  str x30, [sp, #0x10]
  0092f5f58  a90257f6  stp x22, x21, [sp, #32]
  0092f5f5c  a9034ff4  stp x20, x19, [sp, #48]
  0092f5f60  9002ab75  adrp x21, 0xe861000
  0092f5f64  b000fef6  adrp x22, 0xb2d2000
  0092f5f68  3960c6a8  ldrb w8, [x21, #0x831]
  0092f5f6c  f941b6d6  ldr x22, [x22, #0x368]
  0092f5f70  aa0203f4  mov x20, x2
  0092f5f74  aa0103f3  mov x19, x1
  0092f5f78  37000248  tbnz x8, #0, 0x92f5fc0
  0092f5f7c  b000fee0  adrp x0, 0xb2d2000
```

## Gallop.SingleModeRamenGetChoiceRewardResponse

### `public Void .ctor() { }`

RVA `0x75d861c` → file `0x75d461c`

```
  0075d861c  aa1f03e1  mov x1, xzr
  0075d8620  1416de61  b 0x7b8ffa4
  0075d8624  aa1f03e1  mov x1, xzr
  0075d8628  17ee2be3  b 0x71635b4
  0075d862c  2a1f03e0  mov w0, wzr
  0075d8630  d65f03c0  ret
```

### `public Int32 get_CacheTime() { }`

RVA `0x75d862c` → file `0x75d462c`

```
  0075d862c  2a1f03e0  mov w0, wzr
  0075d8630  d65f03c0  ret
```

### `public Boolean get_IsCompressed() { }`

RVA `0x75d8634` → file `0x75d4634`

```
  0075d8634  52800020  movz w0, #0x1
  0075d8638  d65f03c0  ret
```

### `public Void .ctor(SingleModeRamenGetChoiceRewardRequest request, Action`1 onSuccess, Action`3 onError) { }`

RVA `0x75d84f4` → file `0x75d44f4`

```
  0075d84f4  f81b0ffe  .inst 0xf81b0ffe
  0075d84f8  a90167fa  stp x26, x25, [sp, #16]
  0075d84fc  a9025ff8  stp x24, x23, [sp, #32]
  0075d8500  a90357f6  stp x22, x21, [sp, #48]
  0075d8504  a9044ff4  stp x20, x19, [sp, #64]
  0075d8508  f00393d9  adrp x25, 0xe853000
  0075d850c  f001e07a  adrp x26, 0xb1e7000
  0075d8510  f001e077  adrp x23, 0xb1e7000
  0075d8514  b001e2b8  adrp x24, 0xb22d000
  0075d8518  396f2b28  ldrb w8, [x25, #0xbca]
  0075d851c  f941cb5a  ldr x26, [x26, #0x390]
  0075d8520  f941cef7  ldr x23, [x23, #0x398]
```

### `public Void SetHeader(String key, String value) { }`

RVA `0x75d863c` → file `0x75d463c`

```
  0075d863c  f81d0ffe  .inst 0xf81d0ffe
  0075d8640  a90157f6  stp x22, x21, [sp, #16]
  0075d8644  a9024ff4  stp x20, x19, [sp, #32]
  0075d8648  f00393d6  adrp x22, 0xe853000
  0075d864c  396f2ec8  ldrb w8, [x22, #0xbcb]
  0075d8650  aa0203f3  mov x19, x2
  0075d8654  aa0103f4  mov x20, x1
  0075d8658  aa0003f5  mov x21, x0
  0075d865c  370000c8  tbnz x8, #0, 0x75d8674
  0075d8660  f001e060  adrp x0, 0xb1e7000
  0075d8664  f945f000  ldr x0, [x0, #0xbe0]
  0075d8668  974434f5  bl 0x46e5a3c
```

## Gallop.SingleModeScenarioFestaCutInHelper

### `private Void Init(String cutInPath, Boolean useBackgroundOrthoCamera, Action onPlayAction, Action onEndAction,`

RVA `0x90ffdd8` → file `0x90fbdd8`

```
  0090ffdd8  a9bf4ffe  stp x30, x19, [sp, #-16]
  0090ffddc  12000048  .inst 0x12000048
  0090ffde0  f9015403  str x3, [x0, #0x2a8]
  0090ffde4  f9015804  str x4, [x0, #0x2b0]
  0090ffde8  f9015c05  str x5, [x0, #0x2b8]
  0090ffdec  aa0603e2  mov x2, x6
  0090ffdf0  aa1f03e3  mov x3, xzr
  0090ffdf4  aa1f03e4  mov x4, xzr
  0090ffdf8  2a0703e5  mov w5, w7
  0090ffdfc  aa1f03e6  mov x6, xzr
  0090ffe00  aa0003f3  mov x19, x0
  0090ffe04  390a8008  strb w8, [x0, #0x2a0]
```

### `public Void Init(String cutInPath, Boolean useBackgroundOrthoCamera, Action onPlayAction, Action onEndAction, `

RVA `0x91001ac` → file `0x90fc1ac`

```
  0091001ac  a9bc67fe  stp x30, x25, [sp, #-64]
  0091001b0  a9015ff8  stp x24, x23, [sp, #16]
  0091001b4  a90257f6  stp x22, x21, [sp, #32]
  0091001b8  a9034ff4  stp x20, x19, [sp, #48]
  0091001bc  aa0003f9  mov x25, x0
  0091001c0  aa0503e0  mov x0, x5
  0091001c4  2a0703f3  mov w19, w7
  0091001c8  aa0603f4  mov x20, x6
  0091001cc  aa0403f5  mov x21, x4
  0091001d0  aa0303f6  mov x22, x3
  0091001d4  2a0203f7  mov w23, w2
  0091001d8  aa0103f8  mov x24, x1
```

### `private static List`1 CreateModelList(ICharaInfoListContext charaInfoListContext) { }`

RVA `0x910021c` → file `0x90fc21c`

```
  00910021c  d10343ff  sub sp, sp, #0xd0
  009100220  a9077bfd  stp x29, x30, [sp, #112]
  009100224  a9086ffc  stp x28, x27, [sp, #128]
  009100228  a90967fa  stp x26, x25, [sp, #144]
  00910022c  a90a5ff8  stp x24, x23, [sp, #160]
  009100230  a90b57f6  stp x22, x21, [sp, #176]
  009100234  a90c4ff4  stp x20, x19, [sp, #192]
  009100238  f002baf4  adrp x20, 0xe85f000
  00910023c  39767e88  ldrb w8, [x20, #0xd9f]
  009100240  aa0003f3  mov x19, x0
  009100244  370004e8  tbnz x8, #0, 0x91002e0
  009100248  d0010ae0  adrp x0, 0xb25e000
```

### `public override Void CleanupPlaying() { }`

RVA `0x91005b8` → file `0x90fc5b8`

```
  0091005b8  d10203ff  sub sp, sp, #0x80
  0091005bc  f90023fe  str x30, [sp, #0x40]
  0091005c0  a9055ff8  stp x24, x23, [sp, #80]
  0091005c4  a90657f6  stp x22, x21, [sp, #96]
  0091005c8  a9074ff4  stp x20, x19, [sp, #112]
  0091005cc  f002baf4  adrp x20, 0xe85f000
  0091005d0  39768288  ldrb w8, [x20, #0xda0]
  0091005d4  aa0003f3  mov x19, x0
  0091005d8  370002a8  tbnz x8, #0, 0x910062c
  0091005dc  b0010d00  adrp x0, 0xb2a1000
  0091005e0  f942e400  ldr x0, [x0, #0x5c8]
  0091005e4  96d79516  bl 0x46e5a3c
```

### `public override Void RegisterCallback() { }`

RVA `0x91007f4` → file `0x90fc7f4`

```
  0091007f4  a9bd5ffe  stp x30, x23, [sp, #-48]
  0091007f8  a90157f6  stp x22, x21, [sp, #16]
  0091007fc  a9024ff4  stp x20, x19, [sp, #32]
  009100800  f002baf4  adrp x20, 0xe85f000
  009100804  b0010836  adrp x22, 0xb205000
  009100808  90010e15  adrp x21, 0xb2c0000
  00910080c  39768688  ldrb w8, [x20, #0xda1]
  009100810  f94706d6  ldr x22, [x22, #0xe08]
  009100814  f9468ab5  ldr x21, [x21, #0xd10]
  009100818  aa0003f3  mov x19, x0
  00910081c  37000248  tbnz x8, #0, 0x9100864
  009100820  b0010820  adrp x0, 0xb205000
```

## Gallop.SingleModeScene

### `public Transform get_CharacterPosition() { }`

RVA `0x9519c50` → file `0x9515c50`

```
  009519c50  f9401000  ldr x0, [x0, #0x20]
  009519c54  d65f03c0  ret
```

### `public CameraController get_FocusCamera() { }`

RVA `0x9519c58` → file `0x9515c58`

```
  009519c58  f9401400  ldr x0, [x0, #0x28]
  009519c5c  d65f03c0  ret
```

### `public Void .ctor() { }`

RVA `0x9519c60` → file `0x9515c60`

```
  009519c60  aa1f03e1  mov x1, xzr
  009519c64  140f463f  b 0x98eb560
  009519c68  a9be57fe  stp x30, x21, [sp, #-32]
  009519c6c  a9014ff4  stp x20, x19, [sp, #16]
  009519c70  b0029a55  adrp x21, 0xe862000
  009519c74  b000e6f4  adrp x20, 0xb1f6000
  009519c78  397b66a8  ldrb w8, [x21, #0xed9]
  009519c7c  f947f294  ldr x20, [x20, #0xfe0]
  009519c80  aa0003f3  mov x19, x0
  009519c84  370000c8  tbnz x8, #0, 0x9519c9c
  009519c88  b000e6e0  adrp x0, 0xb1f6000
  009519c8c  f947f000  ldr x0, [x0, #0xfe0]
```

### `public Void .ctor() { }`

RVA `0x951a798` → file `0x9516798`

```
  00951a798  aa1f03e1  mov x1, xzr
  00951a79c  17712386  b 0x71635b4
  00951a7a0  f81f0ffe  .inst 0xf81f0ffe
  00951a7a4  f9401000  ldr x0, [x0, #0x20]
  00951a7a8  b40000a0  cbz x0, 0x951a7bc
  00951a7ac  aa1f03e3  mov x3, xzr
  00951a7b0  97fd7e18  bl 0x947a010
  00951a7b4  b4000040  cbz x0, 0x951a7bc
  00951a7b8  f9401c00  ldr x0, [x0, #0x38]
  00951a7bc  f84107fe  .inst 0xf84107fe
  00951a7c0  d65f03c0  ret
```

### `internal Boolean <UpdateFocusCameraPosition>b__0(CorrectionPresetEntry a) { }`

RVA `0x951b6b8` → file `0x95176b8`

```
  00951b6b8  f81f0ffe  .inst 0xf81f0ffe
  00951b6bc  b40001a1  cbz x1, 0x951b6f0
  00951b6c0  b9401028  ldr w8, [x1, #0x10]
  00951b6c4  b9401009  ldr w9, [x0, #0x10]
  00951b6c8  6b09011f  sub wzr, w8, w9
  00951b6cc  540000c1  b.ne 0x951b6e4
  00951b6d0  b9401428  ldr w8, [x1, #0x14]
  00951b6d4  b9401409  ldr w9, [x0, #0x14]
  00951b6d8  6b09011f  sub wzr, w8, w9
  00951b6dc  1a9f17e0  csel w0, wzr, wzr, ne
  00951b6e0  14000002  b 0x951b6e8
  00951b6e4  2a1f03e0  mov w0, wzr
```

## Gallop.SingleModeSceneController

### `public Transform get_CharacterPosition() { }`

RVA `0x9519c68` → file `0x9515c68`

```
  009519c68  a9be57fe  stp x30, x21, [sp, #-32]
  009519c6c  a9014ff4  stp x20, x19, [sp, #16]
  009519c70  b0029a55  adrp x21, 0xe862000
  009519c74  b000e6f4  adrp x20, 0xb1f6000
  009519c78  397b66a8  ldrb w8, [x21, #0xed9]
  009519c7c  f947f294  ldr x20, [x20, #0xfe0]
  009519c80  aa0003f3  mov x19, x0
  009519c84  370000c8  tbnz x8, #0, 0x9519c9c
  009519c88  b000e6e0  adrp x0, 0xb1f6000
  009519c8c  f947f000  ldr x0, [x0, #0xfe0]
  009519c90  96c72f6b  bl 0x46e5a3c
  009519c94  52800028  movz w8, #0x1
```

### `public CameraController get_FocusCamera() { }`

RVA `0x9517cb4` → file `0x9513cb4`

```
  009517cb4  a9be57fe  stp x30, x21, [sp, #-32]
  009517cb8  a9014ff4  stp x20, x19, [sp, #16]
  009517cbc  f0029a55  adrp x21, 0xe862000
  009517cc0  f000e6f4  adrp x20, 0xb1f6000
  009517cc4  397b6aa8  ldrb w8, [x21, #0xeda]
  009517cc8  f947f294  ldr x20, [x20, #0xfe0]
  009517ccc  aa0003f3  mov x19, x0
  009517cd0  370000c8  tbnz x8, #0, 0x9517ce8
  009517cd4  f000e6e0  adrp x0, 0xb1f6000
  009517cd8  f947f000  ldr x0, [x0, #0xfe0]
  009517cdc  96c73758  bl 0x46e5a3c
  009517ce0  52800028  movz w8, #0x1
```

### `public Boolean get_IsUseRealtimeShadow() { }`

RVA `0x9519ce8` → file `0x9515ce8`

```
  009519ce8  a9be57fe  stp x30, x21, [sp, #-32]
  009519cec  a9014ff4  stp x20, x19, [sp, #16]
  009519cf0  b0029a55  adrp x21, 0xe862000
  009519cf4  b000e6f4  adrp x20, 0xb1f6000
  009519cf8  397b6ea8  ldrb w8, [x21, #0xedb]
  009519cfc  f947f294  ldr x20, [x20, #0xfe0]
  009519d00  aa0003f3  mov x19, x0
  009519d04  370000c8  tbnz x8, #0, 0x9519d1c
  009519d08  b000e6e0  adrp x0, 0xb1f6000
  009519d0c  f947f000  ldr x0, [x0, #0xfe0]
  009519d10  96c72f4b  bl 0x46e5a3c
  009519d14  52800028  movz w8, #0x1
```

### `private Void OnCreateTexture(LowResolutionCamera lowResolutionCamera) { }`

RVA `0x9519d48` → file `0x9515d48`

```
  009519d48  a9be57fe  stp x30, x21, [sp, #-32]
  009519d4c  a9014ff4  stp x20, x19, [sp, #16]
  009519d50  b0029a54  adrp x20, 0xe862000
  009519d54  b000e755  adrp x21, 0xb202000
  009519d58  397b7288  ldrb w8, [x20, #0xedc]
  009519d5c  f944cab5  ldr x21, [x21, #0x990]
  009519d60  aa0103f3  mov x19, x1
  009519d64  37000188  tbnz x8, #0, 0x9519d94
  009519d68  f000ea60  adrp x0, 0xb268000
  009519d6c  f944e000  ldr x0, [x0, #0x9c0]
  009519d70  96c72f33  bl 0x46e5a3c
  009519d74  b000e740  adrp x0, 0xb202000
```

### `private Void OnReleaseTexture(LowResolutionCamera lowResoCamera) { }`

RVA `0x9519e38` → file `0x9515e38`

```
  009519e38  f81e0ffe  .inst 0xf81e0ffe
  009519e3c  a9014ff4  stp x20, x19, [sp, #16]
  009519e40  b0029a53  adrp x19, 0xe862000
  009519e44  b000e754  adrp x20, 0xb202000
  009519e48  397b7668  ldrb w8, [x19, #0xedd]
  009519e4c  f944ca94  ldr x20, [x20, #0x990]
  009519e50  37000128  tbnz x8, #0, 0x9519e74
  009519e54  b000e740  adrp x0, 0xb202000
  009519e58  f944c800  ldr x0, [x0, #0x990]
  009519e5c  96c72ef8  bl 0x46e5a3c
  009519e60  b000e740  adrp x0, 0xb202000
  009519e64  f9467c00  ldr x0, [x0, #0xcf8]
```

## Gallop.SingleModeSportGetChoiceRewardResponse

### `public Void .ctor() { }`

RVA `0x75e57f4` → file `0x75e17f4`

```
  0075e57f4  aa1f03e1  mov x1, xzr
  0075e57f8  1416a9eb  b 0x7b8ffa4
  0075e57fc  aa1f03e1  mov x1, xzr
  0075e5800  17edf76d  b 0x71635b4
  0075e5804  2a1f03e0  mov w0, wzr
  0075e5808  d65f03c0  ret
```

### `public Int32 get_CacheTime() { }`

RVA `0x75e5804` → file `0x75e1804`

```
  0075e5804  2a1f03e0  mov w0, wzr
  0075e5808  d65f03c0  ret
```

### `public Boolean get_IsCompressed() { }`

RVA `0x75e580c` → file `0x75e180c`

```
  0075e580c  52800020  movz w0, #0x1
  0075e5810  d65f03c0  ret
```

### `public Void .ctor(SingleModeSportGetChoiceRewardRequest request, Action`1 onSuccess, Action`3 onError) { }`

RVA `0x75e56cc` → file `0x75e16cc`

```
  0075e56cc  f81b0ffe  .inst 0xf81b0ffe
  0075e56d0  a90167fa  stp x26, x25, [sp, #16]
  0075e56d4  a9025ff8  stp x24, x23, [sp, #32]
  0075e56d8  a90357f6  stp x22, x21, [sp, #48]
  0075e56dc  a9044ff4  stp x20, x19, [sp, #64]
  0075e56e0  d0039379  adrp x25, 0xe853000
  0075e56e4  d001e01a  adrp x26, 0xb1e7000
  0075e56e8  d001e017  adrp x23, 0xb1e7000
  0075e56ec  9001e258  adrp x24, 0xb22d000
  0075e56f0  39725b28  ldrb w8, [x25, #0xc96]
  0075e56f4  f941cb5a  ldr x26, [x26, #0x390]
  0075e56f8  f941cef7  ldr x23, [x23, #0x398]
```

### `public Void SetHeader(String key, String value) { }`

RVA `0x75e5814` → file `0x75e1814`

```
  0075e5814  f81d0ffe  .inst 0xf81d0ffe
  0075e5818  a90157f6  stp x22, x21, [sp, #16]
  0075e581c  a9024ff4  stp x20, x19, [sp, #32]
  0075e5820  d0039376  adrp x22, 0xe853000
  0075e5824  39725ec8  ldrb w8, [x22, #0xc97]
  0075e5828  aa0203f3  mov x19, x2
  0075e582c  aa0103f4  mov x20, x1
  0075e5830  aa0003f5  mov x21, x0
  0075e5834  370000c8  tbnz x8, #0, 0x75e584c
  0075e5838  d001e000  adrp x0, 0xb1e7000
  0075e583c  f945f000  ldr x0, [x0, #0xbe0]
  0075e5840  9744007f  bl 0x46e5a3c
```

## Gallop.SingleModeTeamGetChoiceRewardResponse

### `public Void .ctor() { }`

RVA `0x76eeb8c` → file `0x76eab8c`

```
  0076eeb8c  aa1f03e1  mov x1, xzr
  0076eeb90  14128505  b 0x7b8ffa4
  0076eeb94  aa1f03e1  mov x1, xzr
  0076eeb98  17e9d287  b 0x71635b4
  0076eeb9c  2a1f03e0  mov w0, wzr
  0076eeba0  d65f03c0  ret
```

### `public Int32 get_CacheTime() { }`

RVA `0x76eeb9c` → file `0x76eab9c`

```
  0076eeb9c  2a1f03e0  mov w0, wzr
  0076eeba0  d65f03c0  ret
```

### `public Boolean get_IsCompressed() { }`

RVA `0x76eeba4` → file `0x76eaba4`

```
  0076eeba4  52800020  movz w0, #0x1
  0076eeba8  d65f03c0  ret
```

### `public Void .ctor(SingleModeTeamGetChoiceRewardRequest request, Action`1 onSuccess, Action`3 onError) { }`

RVA `0x76eea64` → file `0x76eaa64`

```
  0076eea64  f81b0ffe  .inst 0xf81b0ffe
  0076eea68  a90167fa  stp x26, x25, [sp, #16]
  0076eea6c  a9025ff8  stp x24, x23, [sp, #32]
  0076eea70  a90357f6  stp x22, x21, [sp, #48]
  0076eea74  a9044ff4  stp x20, x19, [sp, #64]
  0076eea78  d0038b39  adrp x25, 0xe854000
  0076eea7c  b001d7da  adrp x26, 0xb1e7000
  0076eea80  b001d7d7  adrp x23, 0xb1e7000
  0076eea84  b001da18  adrp x24, 0xb22f000
  0076eea88  39411f28  ldrb w8, [x25, #0x47]
  0076eea8c  f941cb5a  ldr x26, [x26, #0x390]
  0076eea90  f941cef7  ldr x23, [x23, #0x398]
```

### `public Void SetHeader(String key, String value) { }`

RVA `0x76eebac` → file `0x76eabac`

```
  0076eebac  f81d0ffe  .inst 0xf81d0ffe
  0076eebb0  a90157f6  stp x22, x21, [sp, #16]
  0076eebb4  a9024ff4  stp x20, x19, [sp, #32]
  0076eebb8  d0038b36  adrp x22, 0xe854000
  0076eebbc  394122c8  ldrb w8, [x22, #0x48]
  0076eebc0  aa0203f3  mov x19, x2
  0076eebc4  aa0103f4  mov x20, x1
  0076eebc8  aa0003f5  mov x21, x0
  0076eebcc  370000c8  tbnz x8, #0, 0x76eebe4
  0076eebd0  b001d7c0  adrp x0, 0xb1e7000
  0076eebd4  f945f000  ldr x0, [x0, #0xbe0]
  0076eebd8  973fdb99  bl 0x46e5a3c
```

## Gallop.SingleModeTrainingFailureRateService

### `public static Int32 GetTrainingFailureRateIgnoreCharaEffect(ISingleModeTrainingCommandEntity trainingCommandEn`

RVA `0x9ef2fa0` → file `0x9eeefa0`

```
  009ef2fa0  a9be57fe  stp x30, x21, [sp, #-32]
  009ef2fa4  a9014ff4  stp x20, x19, [sp, #16]
  009ef2fa8  f0024bb5  adrp x21, 0xe869000
  009ef2fac  39552ea8  ldrb w8, [x21, #0x54b]
  009ef2fb0  aa0103f3  mov x19, x1
  009ef2fb4  aa0003f4  mov x20, x0
  009ef2fb8  37000128  tbnz x8, #0, 0x9ef2fdc
  009ef2fbc  b0009e00  adrp x0, 0xb2b3000
  009ef2fc0  f9406800  ldr x0, [x0, #0xd0]
  009ef2fc4  969fca9e  bl 0x46e5a3c
  009ef2fc8  900098a0  adrp x0, 0xb206000
  009ef2fcc  f9412c00  ldr x0, [x0, #0x258]
```

### `public static Int32 GetTrainingFailureRateIgnoreCharaEffect(Int32 trainingFailureRate, IReadOnlyList`1 charaEf`

RVA `0x9ef30c8` → file `0x9eef0c8`

```
  009ef30c8  f81c0ffe  .inst 0xf81c0ffe
  009ef30cc  a9015ff8  stp x24, x23, [sp, #16]
  009ef30d0  a90257f6  stp x22, x21, [sp, #32]
  009ef30d4  a9034ff4  stp x20, x19, [sp, #48]
  009ef30d8  d0024bb5  adrp x21, 0xe869000
  009ef30dc  b000a256  adrp x22, 0xb33c000
  009ef30e0  395532a8  ldrb w8, [x21, #0x54c]
  009ef30e4  f94732d6  ldr x22, [x22, #0xe60]
  009ef30e8  aa0103f4  mov x20, x1
  009ef30ec  2a0003f3  mov w19, w0
  009ef30f0  370002a8  tbnz x8, #0, 0x9ef3144
  009ef30f4  b000a240  adrp x0, 0xb33c000
```

### `public abstract CommandType get_CommandType() { }`

RVA `0x45cd798` → file `0x45c9798`

```
  0045cd798  f81f0ffe  .inst 0xf81f0ffe
  0045cd79c  f9400028  ldr x8, [x1]
  0045cd7a0  f9400829  ldr x9, [x1, #0x10]
  0045cd7a4  aa0003e2  mov x2, x0
  0045cd7a8  910033e4  add x4, sp, #0xc
  0045cd7ac  aa0803e0  mov x0, x8
  0045cd7b0  aa1f03e3  mov x3, xzr
  0045cd7b4  d63f0120  blr x9
  0045cd7b8  b9400fe0  ldr w0, [sp, #0xc]
  0045cd7bc  f84107fe  .inst 0xf84107fe
  0045cd7c0  d65f03c0  ret
```

### `public abstract TrainingCommandId get_CommandId() { }`

RVA `0x45cd798` → file `0x45c9798`

```
  0045cd798  f81f0ffe  .inst 0xf81f0ffe
  0045cd79c  f9400028  ldr x8, [x1]
  0045cd7a0  f9400829  ldr x9, [x1, #0x10]
  0045cd7a4  aa0003e2  mov x2, x0
  0045cd7a8  910033e4  add x4, sp, #0xc
  0045cd7ac  aa0803e0  mov x0, x8
  0045cd7b0  aa1f03e3  mov x3, xzr
  0045cd7b4  d63f0120  blr x9
  0045cd7b8  b9400fe0  ldr w0, [sp, #0xc]
  0045cd7bc  f84107fe  .inst 0xf84107fe
  0045cd7c0  d65f03c0  ret
```

### `public abstract TrainingCommandId get_BaseCommandId() { }`

RVA `0x45cd798` → file `0x45c9798`

```
  0045cd798  f81f0ffe  .inst 0xf81f0ffe
  0045cd79c  f9400028  ldr x8, [x1]
  0045cd7a0  f9400829  ldr x9, [x1, #0x10]
  0045cd7a4  aa0003e2  mov x2, x0
  0045cd7a8  910033e4  add x4, sp, #0xc
  0045cd7ac  aa0803e0  mov x0, x8
  0045cd7b0  aa1f03e3  mov x3, xzr
  0045cd7b4  d63f0120  blr x9
  0045cd7b8  b9400fe0  ldr w0, [sp, #0xc]
  0045cd7bc  f84107fe  .inst 0xf84107fe
  0045cd7c0  d65f03c0  ret
```

## Gallop.SingleModeUtils

### `public Void .ctor() { }`

RVA `0xa4806ec` → file `0xa47c6ec`

```
  00a4806ec  aa1f03e1  mov x1, xzr
  00a4806f0  17338bb1  b 0x71635b4
  00a4806f4  aa1f03e1  mov x1, xzr
  00a4806f8  17338baf  b 0x71635b4
  00a4806fc  aa1f03e1  mov x1, xzr
  00a480700  17338bad  b 0x71635b4
  00a480704  aa1f03e1  mov x1, xzr
  00a480708  17338bab  b 0x71635b4
  00a48070c  aa1f03e1  mov x1, xzr
  00a480710  17338ba9  b 0x71635b4
  00a480714  aa1f03e1  mov x1, xzr
  00a480718  17338ba7  b 0x71635b4
```

### `private static Void .cctor() { }`

RVA `0xa4826d4` → file `0xa47e6d4`

```
  00a4826d4  f81c0ffe  .inst 0xf81c0ffe
  00a4826d8  a9015ff8  stp x24, x23, [sp, #16]
  00a4826dc  a90257f6  stp x22, x21, [sp, #32]
  00a4826e0  a9034ff4  stp x20, x19, [sp, #48]
  00a4826e4  d0021f54  adrp x20, 0xe86c000
  00a4826e8  d0006f35  adrp x21, 0xb268000
  00a4826ec  d0006f33  adrp x19, 0xb268000
  00a4826f0  397f8288  ldrb w8, [x20, #0xfe0]
  00a4826f4  f94752b5  ldr x21, [x21, #0xea0]
  00a4826f8  f9474e73  ldr x19, [x19, #0xe98]
  00a4826fc  37000308  tbnz x8, #0, 0xa48275c
  00a482700  d0006f20  adrp x0, 0xb268000
```

### `public Void .ctor() { }`

RVA `0xa4806f4` → file `0xa47c6f4`

```
  00a4806f4  aa1f03e1  mov x1, xzr
  00a4806f8  17338baf  b 0x71635b4
  00a4806fc  aa1f03e1  mov x1, xzr
  00a480700  17338bad  b 0x71635b4
  00a480704  aa1f03e1  mov x1, xzr
  00a480708  17338bab  b 0x71635b4
  00a48070c  aa1f03e1  mov x1, xzr
  00a480710  17338ba9  b 0x71635b4
  00a480714  aa1f03e1  mov x1, xzr
  00a480718  17338ba7  b 0x71635b4
  00a48071c  aa1f03e1  mov x1, xzr
  00a480720  17338ba5  b 0x71635b4
```

### `private static Void .cctor() { }`

RVA `0xa482bbc` → file `0xa47ebbc`

```
  00a482bbc  fc1b0fea  .inst 0xfc1b0fea
  00a482bc0  6d0123e9  stp w9, w8, [sp, #8]
  00a482bc4  a9025ffe  stp x30, x23, [sp, #32]
  00a482bc8  a90357f6  stp x22, x21, [sp, #48]
  00a482bcc  a9044ff4  stp x20, x19, [sp, #64]
  00a482bd0  d0021f53  adrp x19, 0xe86c000
  00a482bd4  b00076f5  adrp x21, 0xb35f000
  00a482bd8  b00076f4  adrp x20, 0xb35f000
  00a482bdc  397f8668  ldrb w8, [x19, #0xfe1]
  00a482be0  f94476b5  ldr x21, [x21, #0x8e8]
  00a482be4  f9447a94  ldr x20, [x20, #0x8f0]
  00a482be8  370001e8  tbnz x8, #0, 0xa482c24
```

### `public Void .ctor() { }`

RVA `0xa4806fc` → file `0xa47c6fc`

```
  00a4806fc  aa1f03e1  mov x1, xzr
  00a480700  17338bad  b 0x71635b4
  00a480704  aa1f03e1  mov x1, xzr
  00a480708  17338bab  b 0x71635b4
  00a48070c  aa1f03e1  mov x1, xzr
  00a480710  17338ba9  b 0x71635b4
  00a480714  aa1f03e1  mov x1, xzr
  00a480718  17338ba7  b 0x71635b4
  00a48071c  aa1f03e1  mov x1, xzr
  00a480720  17338ba5  b 0x71635b4
  00a480724  aa1f03e1  mov x1, xzr
  00a480728  17338ba3  b 0x71635b4
```

## Gallop.SingleModeVenusGetChoiceRewardResponse

### `public Void .ctor() { }`

RVA `0x76fb738` → file `0x76f7738`

```
  0076fb738  aa1f03e1  mov x1, xzr
  0076fb73c  1412521a  b 0x7b8ffa4
  0076fb740  aa1f03e1  mov x1, xzr
  0076fb744  17e99f9c  b 0x71635b4
  0076fb748  2a1f03e0  mov w0, wzr
  0076fb74c  d65f03c0  ret
```

### `public Int32 get_CacheTime() { }`

RVA `0x76fb748` → file `0x76f7748`

```
  0076fb748  2a1f03e0  mov w0, wzr
  0076fb74c  d65f03c0  ret
```

### `public Boolean get_IsCompressed() { }`

RVA `0x76fb750` → file `0x76f7750`

```
  0076fb750  52800020  movz w0, #0x1
  0076fb754  d65f03c0  ret
```

### `public Void .ctor(SingleModeVenusGetChoiceRewardRequest request, Action`1 onSuccess, Action`3 onError) { }`

RVA `0x76fb610` → file `0x76f7610`

```
  0076fb610  f81b0ffe  .inst 0xf81b0ffe
  0076fb614  a90167fa  stp x26, x25, [sp, #16]
  0076fb618  a9025ff8  stp x24, x23, [sp, #32]
  0076fb61c  a90357f6  stp x22, x21, [sp, #48]
  0076fb620  a9044ff4  stp x20, x19, [sp, #64]
  0076fb624  b0038ad9  adrp x25, 0xe854000
  0076fb628  9001d77a  adrp x26, 0xb1e7000
  0076fb62c  9001d777  adrp x23, 0xb1e7000
  0076fb630  9001d9b8  adrp x24, 0xb22f000
  0076fb634  39443728  ldrb w8, [x25, #0x10d]
  0076fb638  f941cb5a  ldr x26, [x26, #0x390]
  0076fb63c  f941cef7  ldr x23, [x23, #0x398]
```

### `public Void SetHeader(String key, String value) { }`

RVA `0x76fb758` → file `0x76f7758`

```
  0076fb758  f81d0ffe  .inst 0xf81d0ffe
  0076fb75c  a90157f6  stp x22, x21, [sp, #16]
  0076fb760  a9024ff4  stp x20, x19, [sp, #32]
  0076fb764  b0038ad6  adrp x22, 0xe854000
  0076fb768  39443ac8  ldrb w8, [x22, #0x10e]
  0076fb76c  aa0203f3  mov x19, x2
  0076fb770  aa0103f4  mov x20, x1
  0076fb774  aa0003f5  mov x21, x0
  0076fb778  370000c8  tbnz x8, #0, 0x76fb790
  0076fb77c  9001d760  adrp x0, 0xb1e7000
  0076fb780  f945f000  ldr x0, [x0, #0xbe0]
  0076fb784  973fa8ae  bl 0x46e5a3c
```

## Gallop.SkillTips

### `public Void .ctor(SkillTips serverData) { }`

RVA `0x9fb3d6c` → file `0x9fafd6c`

```
  009fb3d6c  d10243ff  sub sp, sp, #0x90
  009fb3d70  a90757fe  stp x30, x21, [sp, #112]
  009fb3d74  a9084ff4  stp x20, x19, [sp, #128]
  009fb3d78  f00245b5  adrp x21, 0xe86a000
  009fb3d7c  39430ea8  ldrb w8, [x21, #0xc3]
  009fb3d80  aa0103f4  mov x20, x1
  009fb3d84  aa0003f3  mov x19, x0
  009fb3d88  370000c8  tbnz x8, #0, 0x9fb3da0
  009fb3d8c  f0009260  adrp x0, 0xb202000
  009fb3d90  f9430800  ldr x0, [x0, #0x610]
  009fb3d94  969cc72a  bl 0x46e5a3c
  009fb3d98  52800028  movz w8, #0x1
```

### `public ObscuredInt get_GroupId() { }`

RVA `0x9fbc3fc` → file `0x9fb83fc`

```
  009fbc3fc  b9402009  ldr w9, [x0, #0x20]
  009fbc400  3dc00400  ldr h0, [x0, #0x1]
  009fbc404  b9001109  str w9, [x8, #0x10]
  009fbc408  3d800100  str b0, [x8, #0x0]
  009fbc40c  d65f03c0  ret
```

### `private Void set_GroupId(ObscuredInt value) { }`

RVA `0x9fbc410` → file `0x9fb8410`

```
  009fbc410  b9401028  ldr w8, [x1, #0x10]
  009fbc414  3dc00020  ldr b0, [x1, #0x0]
  009fbc418  b9002008  str w8, [x0, #0x20]
  009fbc41c  3d800400  str h0, [x0, #0x1]
  009fbc420  d65f03c0  ret
```

### `public ObscuredInt get_Rarity() { }`

RVA `0x9fbc424` → file `0x9fb8424`

```
  009fbc424  b9403409  ldr w9, [x0, #0x34]
  009fbc428  3cc24000  .inst 0x3cc24000
  009fbc42c  b9001109  str w9, [x8, #0x10]
  009fbc430  3d800100  str b0, [x8, #0x0]
  009fbc434  d65f03c0  ret
```

### `private Void set_Rarity(ObscuredInt value) { }`

RVA `0x9fbc438` → file `0x9fb8438`

```
  009fbc438  b9401028  ldr w8, [x1, #0x10]
  009fbc43c  3dc00020  ldr b0, [x1, #0x0]
  009fbc440  b9003408  str w8, [x0, #0x34]
  009fbc444  3c824000  .inst 0x3c824000
  009fbc448  d65f03c0  ret
```

## Gallop.StoryChoiceButton

### `public Void .ctor() { }`

RVA `0xa48a0bc` → file `0xa4860bc`

```
  00a48a0bc  aa1f03e1  mov x1, xzr
  00a48a0c0  1733653d  b 0x71635b4
  00a48a0c4  aa1f03e1  mov x1, xzr
  00a48a0c8  1733653b  b 0x71635b4
  00a48a0cc  aa1f03e1  mov x1, xzr
  00a48a0d0  17336539  b 0x71635b4
  00a48a0d4  aa1f03e1  mov x1, xzr
  00a48a0d8  17336537  b 0x71635b4
  00a48a0dc  aa1f03e1  mov x1, xzr
  00a48a0e0  17336535  b 0x71635b4
  00a48a0e4  aa1f03e1  mov x1, xzr
  00a48a0e8  17336533  b 0x71635b4
```

### `private static Void .cctor() { }`

RVA `0xa48a16c` → file `0xa48616c`

```
  00a48a16c  f81e0ffe  .inst 0xf81e0ffe
  00a48a170  a9014ff4  stp x20, x19, [sp, #16]
  00a48a174  f0021f14  adrp x20, 0xe86d000
  00a48a178  d00072f3  adrp x19, 0xb2e8000
  00a48a17c  3940a288  ldrb w8, [x20, #0x28]
  00a48a180  f947f673  ldr x19, [x19, #0xfe8]
  00a48a184  370000c8  tbnz x8, #0, 0xa48a19c
  00a48a188  d00072e0  adrp x0, 0xb2e8000
  00a48a18c  f947f400  ldr x0, [x0, #0xfe8]
  00a48a190  96896e2b  bl 0x46e5a3c
  00a48a194  52800028  movz w8, #0x1
  00a48a198  3900a288  strb w8, [x20, #0x28]
```

### `public Void .ctor() { }`

RVA `0xa48a0c4` → file `0xa4860c4`

```
  00a48a0c4  aa1f03e1  mov x1, xzr
  00a48a0c8  1733653b  b 0x71635b4
  00a48a0cc  aa1f03e1  mov x1, xzr
  00a48a0d0  17336539  b 0x71635b4
  00a48a0d4  aa1f03e1  mov x1, xzr
  00a48a0d8  17336537  b 0x71635b4
  00a48a0dc  aa1f03e1  mov x1, xzr
  00a48a0e0  17336535  b 0x71635b4
  00a48a0e4  aa1f03e1  mov x1, xzr
  00a48a0e8  17336533  b 0x71635b4
  00a48a0ec  aa1f03e1  mov x1, xzr
  00a48a0f0  17336531  b 0x71635b4
```

### `public Void .ctor() { }`

RVA `0xa48a0cc` → file `0xa4860cc`

```
  00a48a0cc  aa1f03e1  mov x1, xzr
  00a48a0d0  17336539  b 0x71635b4
  00a48a0d4  aa1f03e1  mov x1, xzr
  00a48a0d8  17336537  b 0x71635b4
  00a48a0dc  aa1f03e1  mov x1, xzr
  00a48a0e0  17336535  b 0x71635b4
  00a48a0e4  aa1f03e1  mov x1, xzr
  00a48a0e8  17336533  b 0x71635b4
  00a48a0ec  aa1f03e1  mov x1, xzr
  00a48a0f0  17336531  b 0x71635b4
  00a48a0f4  aa1f03e1  mov x1, xzr
  00a48a0f8  1733652f  b 0x71635b4
```

### `private static Void .cctor() { }`

RVA `0xa48a270` → file `0xa486270`

```
  00a48a270  f81e0ffe  .inst 0xf81e0ffe
  00a48a274  a9014ff4  stp x20, x19, [sp, #16]
  00a48a278  f0021f13  adrp x19, 0xe86d000
  00a48a27c  f00072f4  adrp x20, 0xb2e9000
  00a48a280  3940a668  ldrb w8, [x19, #0x29]
  00a48a284  f944e294  ldr x20, [x20, #0x9c0]
  00a48a288  370000c8  tbnz x8, #0, 0xa48a2a0
  00a48a28c  f00072e0  adrp x0, 0xb2e9000
  00a48a290  f944e000  ldr x0, [x0, #0x9c0]
  00a48a294  96896dea  bl 0x46e5a3c
  00a48a298  52800028  movz w8, #0x1
  00a48a29c  3900a668  strb w8, [x19, #0x29]
```

## Gallop.StoryChoiceController

### `public Boolean get_IsWaitSelect() { }`

RVA `0x95fe3e4` → file `0x95fa3e4`

```
  0095fe3e4  39410000  ldrb w0, [x0, #0x40]
  0095fe3e8  d65f03c0  ret
```

### `public Void set_IsWaitSelect(Boolean value) { }`

RVA `0x95fe3ec` → file `0x95fa3ec`

```
  0095fe3ec  12000028  .inst 0x12000028
  0095fe3f0  39010008  strb w8, [x0, #0x40]
  0095fe3f4  d65f03c0  ret
```

### `public Int32 get_MaxCount() { }`

RVA `0x95fe3f8` → file `0x95fa3f8`

```
  0095fe3f8  b9404400  ldr w0, [x0, #0x44]
  0095fe3fc  d65f03c0  ret
```

### `public Void set_MaxCount(Int32 value) { }`

RVA `0x95fe400` → file `0x95fa400`

```
  0095fe400  b9004401  str w1, [x0, #0x44]
  0095fe404  d65f03c0  ret
```

### `private Void .ctor() { }`

RVA `0x95fe408` → file `0x95fa408`

```
  0095fe408  f81d0ffe  .inst 0xf81d0ffe
  0095fe40c  a90157f6  stp x22, x21, [sp, #16]
  0095fe410  a9024ff4  stp x20, x19, [sp, #32]
  0095fe414  b0029335  adrp x21, 0xe863000
  0095fe418  f000e756  adrp x22, 0xb2e9000
  0095fe41c  f000e754  adrp x20, 0xb2e9000
  0095fe420  39603ea8  ldrb w8, [x21, #0x80f]
  0095fe424  f94086d6  ldr x22, [x22, #0x108]
  0095fe428  f9408a94  ldr x20, [x20, #0x110]
  0095fe42c  aa0003f3  mov x19, x0
  0095fe430  37000128  tbnz x8, #0, 0x95fe454
  0095fe434  f000e740  adrp x0, 0xb2e9000
```

## Gallop.StoryChoiceParam

### `public String get_LabelText() { }`

RVA `0x95ff5d4` → file `0x95fb5d4`

```
  0095ff5d4  f9400c00  ldr x0, [x0, #0x18]
  0095ff5d8  d65f03c0  ret
```

### `private Void set_LabelText(String value) { }`

RVA `0x95ff5dc` → file `0x95fb5dc`

```
  0095ff5dc  f9000c01  str x1, [x0, #0x18]
  0095ff5e0  d65f03c0  ret
```

### `public GetNextBlockIndexDelegate get_GetNextBlockIndex() { }`

RVA `0x95ff5e4` → file `0x95fb5e4`

```
  0095ff5e4  f9401400  ldr x0, [x0, #0x28]
  0095ff5e8  d65f03c0  ret
```

### `public Void set_GetNextBlockIndex(GetNextBlockIndexDelegate value) { }`

RVA `0x95ff5ec` → file `0x95fb5ec`

```
  0095ff5ec  f9001401  str x1, [x0, #0x28]
  0095ff5f0  d65f03c0  ret
```

### `public OnSelectDelegate get_OnSelect() { }`

RVA `0x95ff5f4` → file `0x95fb5f4`

```
  0095ff5f4  f9401c00  ldr x0, [x0, #0x38]
  0095ff5f8  d65f03c0  ret
```

## Gallop.StoryManager

### `public Int32 get_StoryId() { }`

RVA `0x961a76c` → file `0x961676c`

```
  00961a76c  b9401000  ldr w0, [x0, #0x10]
  00961a770  d65f03c0  ret
```

### `public Void set_StoryId(Int32 value) { }`

RVA `0x961a774` → file `0x9616774`

```
  00961a774  b9001001  str w1, [x0, #0x10]
  00961a778  d65f03c0  ret
```

### `public Void SetPrevViewId(ViewId viewId) { }`

RVA `0x961a77c` → file `0x961677c`

```
  00961a77c  b9001401  str w1, [x0, #0x14]
  00961a780  d65f03c0  ret
```

### `public StoryTimelineController get_TimelineController() { }`

RVA `0x9613ff8` → file `0x960fff8`

```
  009613ff8  f81f0ffe  .inst 0xf81f0ffe
  009613ffc  f9401408  ldr x8, [x0, #0x28]
  009614000  b4000088  cbz x8, 0x9614010
  009614004  f940b900  ldr x0, [x8, #0x170]
  009614008  f84107fe  .inst 0xf84107fe
  00961400c  d65f03c0  ret
```

### `public Boolean get_HasTimelineController() { }`

RVA `0x9613f54` → file `0x960ff54`

```
  009613f54  a9be57fe  stp x30, x21, [sp, #-32]
  009613f58  a9014ff4  stp x20, x19, [sp, #16]
  009613f5c  90029294  adrp x20, 0xe863000
  009613f60  f000df15  adrp x21, 0xb1f6000
  009613f64  39644a88  ldrb w8, [x20, #0x912]
  009613f68  f947f2b5  ldr x21, [x21, #0xfe0]
  009613f6c  aa0003f3  mov x19, x0
  009613f70  370000c8  tbnz x8, #0, 0x9613f88
  009613f74  f000df00  adrp x0, 0xb1f6000
  009613f78  f947f000  ldr x0, [x0, #0xfe0]
  009613f7c  96c346b0  bl 0x46e5a3c
  009613f80  52800028  movz w8, #0x1
```

## Gallop.StoryViewController

### `private Boolean get_IsScenarioRamenSelectEvent() { }`

RVA `0x95d32c8` → file `0x95cf2c8`

```
  0095d32c8  a9bf4ffe  stp x30, x19, [sp, #-16]
  0095d32cc  90029493  adrp x19, 0xe863000
  0095d32d0  3959be68  ldrb w8, [x19, #0x66f]
  0095d32d4  37000128  tbnz x8, #0, 0x95d32f8
  0095d32d8  f000e4c0  adrp x0, 0xb26e000
  0095d32dc  f943cc00  ldr x0, [x0, #0x798]
  0095d32e0  96c449d7  bl 0x46e5a3c
  0095d32e4  f000e160  adrp x0, 0xb202000
  0095d32e8  f9469000  ldr x0, [x0, #0xd20]
  0095d32ec  96c449d4  bl 0x46e5a3c
  0095d32f0  52800028  movz w8, #0x1
  0095d32f4  3919be68  strb w8, [x19, #0x66f]
```

### `private Void InitNoSendCheckEventForScenarioRamenSelect() { }`

RVA `0x95d3460` → file `0x95cf460`

```
  0095d3460  a9bf4ffe  stp x30, x19, [sp, #-16]
  0095d3464  aa0003f3  mov x19, x0
  0095d3468  97ffff98  bl 0x95d32c8
  0095d346c  12000008  .inst 0x12000008
  0095d3470  3900c268  strb w8, [x19, #0x30]
  0095d3474  a8c14ffe  ldp x30, x19, [sp, #16]!
  0095d3478  d65f03c0  ret
```

### `private IEnumerator StartScenarioRamenSelectSequence() { }`

RVA `0x95d347c` → file `0x95cf47c`

```
  0095d347c  a9be57fe  stp x30, x21, [sp, #-32]
  0095d3480  a9014ff4  stp x20, x19, [sp, #16]
  0095d3484  90029494  adrp x20, 0xe863000
  0095d3488  9000e8b5  adrp x21, 0xb2e7000
  0095d348c  3959c288  ldrb w8, [x20, #0x670]
  0095d3490  f947a6b5  ldr x21, [x21, #0xf48]
  0095d3494  aa0003f3  mov x19, x0
  0095d3498  370000c8  tbnz x8, #0, 0x95d34b0
  0095d349c  9000e8a0  adrp x0, 0xb2e7000
  0095d34a0  f947a400  ldr x0, [x0, #0xf48]
  0095d34a4  96c44966  bl 0x46e5a3c
  0095d34a8  52800028  movz w8, #0x1
```

### `public Void .ctor() { }`

RVA `0x95d34e4` → file `0x95cf4e4`

```
  0095d34e4  d101c3ff  sub sp, sp, #0x70
  0095d34e8  a9017bfd  stp x29, x30, [sp, #16]
  0095d34ec  a9026ffc  stp x28, x27, [sp, #32]
  0095d34f0  a90367fa  stp x26, x25, [sp, #48]
  0095d34f4  a9045ff8  stp x24, x23, [sp, #64]
  0095d34f8  a90557f6  stp x22, x21, [sp, #80]
  0095d34fc  a9064ff4  stp x20, x19, [sp, #96]
  0095d3500  90029496  adrp x22, 0xe863000
  0095d3504  d000e578  adrp x24, 0xb281000
  0095d3508  d000e574  adrp x20, 0xb281000
  0095d350c  d000e577  adrp x23, 0xb281000
  0095d3510  d000e57d  adrp x29, 0xb281000
```

### `public Boolean get_IsNoSendCheckEvent() { }`

RVA `0x95d3d44` → file `0x95cfd44`

```
  0095d3d44  a9be57fe  stp x30, x21, [sp, #-32]
  0095d3d48  a9014ff4  stp x20, x19, [sp, #16]
  0095d3d4c  90029494  adrp x20, 0xe863000
  0095d3d50  b000e8b5  adrp x21, 0xb2e8000
  0095d3d54  3959ca88  ldrb w8, [x20, #0x672]
  0095d3d58  f94032b5  ldr x21, [x21, #0x60]
  0095d3d5c  aa0003f3  mov x19, x0
  0095d3d60  370000c8  tbnz x8, #0, 0x95d3d78
  0095d3d64  b000e8a0  adrp x0, 0xb2e8000
  0095d3d68  f9403000  ldr x0, [x0, #0x60]
  0095d3d6c  96c44734  bl 0x46e5a3c
  0095d3d70  52800028  movz w8, #0x1
```

## Gallop.TextCommon

### `public Boolean get_IsIgnoreParentColor() { }`

RVA `0xa25c78c` → file `0xa25878c`

```
  00a25c78c  39442000  ldrb w0, [x0, #0x108]
  00a25c790  d65f03c0  ret
```

### `public Void set_IsIgnoreParentColor(Boolean value) { }`

RVA `0xa25c794` → file `0xa258794`

```
  00a25c794  f81f0ffe  .inst 0xf81f0ffe
  00a25c798  39442009  ldrb w9, [x0, #0x108]
  00a25c79c  12000028  .inst 0x12000028
  00a25c7a0  6b08013f  sub wzr, w9, w8
  00a25c7a4  54000061  b.ne 0xa25c7b0
  00a25c7a8  f84107fe  .inst 0xf84107fe
  00a25c7ac  d65f03c0  ret
```

### `public Color get_recieveColor() { }`

RVA `0xa25c7c8` → file `0xa2587c8`

```
  00a25c7c8  bd410c00  ldr d0, [x0, #0x43]
  00a25c7cc  bd411001  ldr b1, [x0, #0x44]
  00a25c7d0  bd411402  ldr h2, [x0, #0x45]
  00a25c7d4  bd411803  ldr s3, [x0, #0x46]
  00a25c7d8  d65f03c0  ret
```

### `public Void set_recieveColor(Color value) { }`

RVA `0xa25c7dc` → file `0xa2587dc`

```
  00a25c7dc  bd010c00  str d0, [x0, #0x43]
  00a25c7e0  bd011001  str b1, [x0, #0x44]
  00a25c7e4  bd011402  str h2, [x0, #0x45]
  00a25c7e8  bd011803  str s3, [x0, #0x46]
  00a25c7ec  d65f03c0  ret
```

### `private Color get__recieveColorOld() { }`

RVA `0xa25c7f0` → file `0xa2587f0`

```
  00a25c7f0  bd411c00  ldr d0, [x0, #0x47]
  00a25c7f4  bd412001  ldr b1, [x0, #0x48]
  00a25c7f8  bd412402  ldr h2, [x0, #0x49]
  00a25c7fc  bd412803  ldr s3, [x0, #0x4a]
  00a25c800  d65f03c0  ret
```

## Gallop.TextMeshProUguiCommon

### `public Boolean get_IsIgnoreParentColor() { }`

RVA `0xa263370` → file `0xa25f370`

```
  00a263370  395e7400  ldrb w0, [x0, #0x79d]
  00a263374  d65f03c0  ret
```

### `public Void set_IsIgnoreParentColor(Boolean value) { }`

RVA `0xa263378` → file `0xa25f378`

```
  00a263378  f81f0ffe  .inst 0xf81f0ffe
  00a26337c  395e7409  ldrb w9, [x0, #0x79d]
  00a263380  12000028  .inst 0x12000028
  00a263384  6b08013f  sub wzr, w9, w8
  00a263388  54000061  b.ne 0xa263394
  00a26338c  f84107fe  .inst 0xf84107fe
  00a263390  d65f03c0  ret
```

### `public Color get_recieveColor() { }`

RVA `0xa2633ac` → file `0xa25f3ac`

```
  00a2633ac  bd47a000  ldr b0, [x0, #0x1e8]
  00a2633b0  bd47a401  ldr h1, [x0, #0x1e9]
  00a2633b4  bd47a802  ldr s2, [x0, #0x1ea]
  00a2633b8  bd47ac03  ldr d3, [x0, #0x1eb]
  00a2633bc  d65f03c0  ret
```

### `public Void set_recieveColor(Color value) { }`

RVA `0xa2633c0` → file `0xa25f3c0`

```
  00a2633c0  bd07a000  str b0, [x0, #0x1e8]
  00a2633c4  bd07a401  str h1, [x0, #0x1e9]
  00a2633c8  bd07a802  str s2, [x0, #0x1ea]
  00a2633cc  bd07ac03  str d3, [x0, #0x1eb]
  00a2633d0  d65f03c0  ret
```

### `public Boolean get_IsOverwritten() { }`

RVA `0xa2633d4` → file `0xa25f3d4`

```
  00a2633d4  395ec000  ldrb w0, [x0, #0x7b0]
  00a2633d8  d65f03c0  ret
```

## Gallop.WorkDataManager

### `public WorkUserData get_UserData() { }`

RVA `0xa00dc98` → file `0xa009c98`

```
  00a00dc98  f9400800  ldr x0, [x0, #0x10]
  00a00dc9c  d65f03c0  ret
```

### `public WorkFriendData get_FriendData() { }`

RVA `0xa00dca0` → file `0xa009ca0`

```
  00a00dca0  f9400c00  ldr x0, [x0, #0x18]
  00a00dca4  d65f03c0  ret
```

### `public WorkCardData get_CardData() { }`

RVA `0xa00dca8` → file `0xa009ca8`

```
  00a00dca8  f9401000  ldr x0, [x0, #0x20]
  00a00dcac  d65f03c0  ret
```

### `public WorkSupportCardData get_SupportCardData() { }`

RVA `0xa00dcb0` → file `0xa009cb0`

```
  00a00dcb0  f9401400  ldr x0, [x0, #0x28]
  00a00dcb4  d65f03c0  ret
```

### `public WorkCharaData get_CharaData() { }`

RVA `0xa00dcb8` → file `0xa009cb8`

```
  00a00dcb8  f9401800  ldr x0, [x0, #0x30]
  00a00dcbc  d65f03c0  ret
```

## Gallop.WorkSingleModeChangeParameterInfoScenarioBreeders

### `public IReadOnlyList`1 get_CommandInfoArray() { }`

RVA `0x9fa21bc` → file `0x9f9e1bc`

```
  009fa21bc  f81e0ffe  .inst 0xf81e0ffe
  009fa21c0  a9014ff4  stp x20, x19, [sp, #16]
  009fa21c4  f0024634  adrp x20, 0xe869000
  009fa21c8  397ea688  ldrb w8, [x20, #0xfa9]
  009fa21cc  aa0003f3  mov x19, x0
  009fa21d0  370000c8  tbnz x8, #0, 0x9fa21e8
  009fa21d4  d0009ce0  adrp x0, 0xb340000
  009fa21d8  f9444c00  ldr x0, [x0, #0x898]
  009fa21dc  969d0e18  bl 0x46e5a3c
  009fa21e0  52800028  movz w8, #0x1
  009fa21e4  393ea688  strb w8, [x20, #0xfa9]
  009fa21e8  f9400a68  ldr x8, [x19, #0x10]
```

### `public IReadOnlyList`1 get_TeamMemberInfoArray() { }`

RVA `0x9fa225c` → file `0x9f9e25c`

```
  009fa225c  f81e0ffe  .inst 0xf81e0ffe
  009fa2260  a9014ff4  stp x20, x19, [sp, #16]
  009fa2264  f0024634  adrp x20, 0xe869000
  009fa2268  397eaa88  ldrb w8, [x20, #0xfaa]
  009fa226c  aa0003f3  mov x19, x0
  009fa2270  370000c8  tbnz x8, #0, 0x9fa2288
  009fa2274  d0009ce0  adrp x0, 0xb340000
  009fa2278  f9445800  ldr x0, [x0, #0x8b0]
  009fa227c  969d0df0  bl 0x46e5a3c
  009fa2280  52800028  movz w8, #0x1
  009fa2284  393eaa88  strb w8, [x20, #0xfaa]
  009fa2288  f9400a68  ldr x8, [x19, #0x10]
```

### `public Int32 get_TeamRank() { }`

RVA `0x9fa22fc` → file `0x9f9e2fc`

```
  009fa22fc  d101c3ff  sub sp, sp, #0x70
  009fa2300  f9002bfe  str x30, [sp, #0x50]
  009fa2304  a9064ff4  stp x20, x19, [sp, #96]
  009fa2308  f0024634  adrp x20, 0xe869000
  009fa230c  397eae88  ldrb w8, [x20, #0xfab]
  009fa2310  aa0003f3  mov x19, x0
  009fa2314  370000c8  tbnz x8, #0, 0x9fa232c
  009fa2318  90009300  adrp x0, 0xb202000
  009fa231c  f9430800  ldr x0, [x0, #0x610]
  009fa2320  969d0dc7  bl 0x46e5a3c
  009fa2324  52800028  movz w8, #0x1
  009fa2328  393eae88  strb w8, [x20, #0xfab]
```

### `public Int32 get_TeamUnionProgress() { }`

RVA `0x9fa23bc` → file `0x9f9e3bc`

```
  009fa23bc  d101c3ff  sub sp, sp, #0x70
  009fa23c0  f9002bfe  str x30, [sp, #0x50]
  009fa23c4  a9064ff4  stp x20, x19, [sp, #96]
  009fa23c8  f0024634  adrp x20, 0xe869000
  009fa23cc  397eb288  ldrb w8, [x20, #0xfac]
  009fa23d0  aa0003f3  mov x19, x0
  009fa23d4  370000c8  tbnz x8, #0, 0x9fa23ec
  009fa23d8  90009300  adrp x0, 0xb202000
  009fa23dc  f9430800  ldr x0, [x0, #0x610]
  009fa23e0  969d0d97  bl 0x46e5a3c
  009fa23e4  52800028  movz w8, #0x1
  009fa23e8  393eb288  strb w8, [x20, #0xfac]
```

### `public Int32 get_HavingEnhancePoint() { }`

RVA `0x9fa247c` → file `0x9f9e47c`

```
  009fa247c  d101c3ff  sub sp, sp, #0x70
  009fa2480  f9002bfe  str x30, [sp, #0x50]
  009fa2484  a9064ff4  stp x20, x19, [sp, #96]
  009fa2488  f0024634  adrp x20, 0xe869000
  009fa248c  397eb688  ldrb w8, [x20, #0xfad]
  009fa2490  aa0003f3  mov x19, x0
  009fa2494  370000c8  tbnz x8, #0, 0x9fa24ac
  009fa2498  90009300  adrp x0, 0xb202000
  009fa249c  f9430800  ldr x0, [x0, #0x610]
  009fa24a0  969d0d67  bl 0x46e5a3c
  009fa24a4  52800028  movz w8, #0x1
  009fa24a8  393eb688  strb w8, [x20, #0xfad]
```

## Gallop.WorkSingleModeChangeParameterInfoScenarioRamen

### `public IReadOnlyList`1 get_EvaluationInfoArray() { }`

RVA `0x9fac6a0` → file `0x9fa86a0`

```
  009fac6a0  f81e0ffe  .inst 0xf81e0ffe
  009fac6a4  a9014ff4  stp x20, x19, [sp, #16]
  009fac6a8  d00245f4  adrp x20, 0xe86a000
  009fac6ac  39408a88  ldrb w8, [x20, #0x22]
  009fac6b0  aa0003f3  mov x19, x0
  009fac6b4  370000c8  tbnz x8, #0, 0x9fac6cc
  009fac6b8  90009ca0  adrp x0, 0xb340000
  009fac6bc  f9468000  ldr x0, [x0, #0xd00]
  009fac6c0  969ce4df  bl 0x46e5a3c
  009fac6c4  52800028  movz w8, #0x1
  009fac6c8  39008a88  strb w8, [x20, #0x22]
  009fac6cc  f9400a68  ldr x8, [x19, #0x10]
```

### `public IReadOnlyList`1 get_CommandInfoArray() { }`

RVA `0x9fac740` → file `0x9fa8740`

```
  009fac740  f81e0ffe  .inst 0xf81e0ffe
  009fac744  a9014ff4  stp x20, x19, [sp, #16]
  009fac748  d00245f4  adrp x20, 0xe86a000
  009fac74c  39408e88  ldrb w8, [x20, #0x23]
  009fac750  aa0003f3  mov x19, x0
  009fac754  370000c8  tbnz x8, #0, 0x9fac76c
  009fac758  90009ca0  adrp x0, 0xb340000
  009fac75c  f9467c00  ldr x0, [x0, #0xcf8]
  009fac760  969ce4b7  bl 0x46e5a3c
  009fac764  52800028  movz w8, #0x1
  009fac768  39008e88  strb w8, [x20, #0x23]
  009fac76c  f9400a68  ldr x8, [x19, #0x10]
```

### `public IReadOnlyList`1 get_FeelingTurnInfoArray() { }`

RVA `0x9fac7e0` → file `0x9fa87e0`

```
  009fac7e0  f81e0ffe  .inst 0xf81e0ffe
  009fac7e4  a9014ff4  stp x20, x19, [sp, #16]
  009fac7e8  d00245f4  adrp x20, 0xe86a000
  009fac7ec  39409288  ldrb w8, [x20, #0x24]
  009fac7f0  aa0003f3  mov x19, x0
  009fac7f4  370000c8  tbnz x8, #0, 0x9fac80c
  009fac7f8  90009ca0  adrp x0, 0xb340000
  009fac7fc  f9468800  ldr x0, [x0, #0xd10]
  009fac800  969ce48f  bl 0x46e5a3c
  009fac804  52800028  movz w8, #0x1
  009fac808  39009288  strb w8, [x20, #0x24]
  009fac80c  f9400a68  ldr x8, [x19, #0x10]
```

### `public IReadOnlyList`1 get_FeelingInfoArray() { }`

RVA `0x9fac880` → file `0x9fa8880`

```
  009fac880  f81e0ffe  .inst 0xf81e0ffe
  009fac884  a9014ff4  stp x20, x19, [sp, #16]
  009fac888  d00245f4  adrp x20, 0xe86a000
  009fac88c  39409688  ldrb w8, [x20, #0x25]
  009fac890  aa0003f3  mov x19, x0
  009fac894  370000c8  tbnz x8, #0, 0x9fac8ac
  009fac898  90009ca0  adrp x0, 0xb340000
  009fac89c  f9468c00  ldr x0, [x0, #0xd18]
  009fac8a0  969ce467  bl 0x46e5a3c
  009fac8a4  52800028  movz w8, #0x1
  009fac8a8  39009688  strb w8, [x20, #0x25]
  009fac8ac  f9400a68  ldr x8, [x19, #0x10]
```

### `public Int32 get_SpecialFeelingNum() { }`

RVA `0x9fac920` → file `0x9fa8920`

```
  009fac920  d101c3ff  sub sp, sp, #0x70
  009fac924  f9002bfe  str x30, [sp, #0x50]
  009fac928  a9064ff4  stp x20, x19, [sp, #96]
  009fac92c  d00245f4  adrp x20, 0xe86a000
  009fac930  39409a88  ldrb w8, [x20, #0x26]
  009fac934  aa0003f3  mov x19, x0
  009fac938  370000c8  tbnz x8, #0, 0x9fac950
  009fac93c  d00092a0  adrp x0, 0xb202000
  009fac940  f9430800  ldr x0, [x0, #0x610]
  009fac944  969ce43e  bl 0x46e5a3c
  009fac948  52800028  movz w8, #0x1
  009fac94c  39009a88  strb w8, [x20, #0x26]
```

## Gallop.WorkSingleModeCharaData

### `public Int32 get_Id() { }`

RVA `0x9faf85c` → file `0x9fab85c`

```
  009faf85c  d10183ff  sub sp, sp, #0x60
  009faf860  a90457fe  stp x30, x21, [sp, #64]
  009faf864  a9054ff4  stp x20, x19, [sp, #80]
  009faf868  f00245d5  adrp x21, 0xe86a000
  009faf86c  f0009294  adrp x20, 0xb202000
  009faf870  394106a8  ldrb w8, [x21, #0x41]
  009faf874  f9430a94  ldr x20, [x20, #0x610]
  009faf878  aa0003f3  mov x19, x0
  009faf87c  370000c8  tbnz x8, #0, 0x9faf894
  009faf880  f0009280  adrp x0, 0xb202000
  009faf884  f9430800  ldr x0, [x0, #0x610]
  009faf888  969cd86d  bl 0x46e5a3c
```

### `public Void set_Id(Int32 value) { }`

RVA `0x9faf8e0` → file `0x9fab8e0`

```
  009faf8e0  d101c3ff  sub sp, sp, #0x70
  009faf8e4  f90023fe  str x30, [sp, #0x40]
  009faf8e8  a90557f6  stp x22, x21, [sp, #80]
  009faf8ec  a9064ff4  stp x20, x19, [sp, #96]
  009faf8f0  f00245d5  adrp x21, 0xe86a000
  009faf8f4  f0009296  adrp x22, 0xb202000
  009faf8f8  39410aa8  ldrb w8, [x21, #0x42]
  009faf8fc  f9430ad6  ldr x22, [x22, #0x610]
  009faf900  2a0103f4  mov w20, w1
  009faf904  aa0003f3  mov x19, x0
  009faf908  370000c8  tbnz x8, #0, 0x9faf920
  009faf90c  f0009280  adrp x0, 0xb202000
```

### `public Int32 get_CardId() { }`

RVA `0x9faf96c` → file `0x9fab96c`

```
  009faf96c  d10183ff  sub sp, sp, #0x60
  009faf970  a90457fe  stp x30, x21, [sp, #64]
  009faf974  a9054ff4  stp x20, x19, [sp, #80]
  009faf978  f00245d5  adrp x21, 0xe86a000
  009faf97c  f0009294  adrp x20, 0xb202000
  009faf980  39410ea8  ldrb w8, [x21, #0x43]
  009faf984  f9430a94  ldr x20, [x20, #0x610]
  009faf988  aa0003f3  mov x19, x0
  009faf98c  370000c8  tbnz x8, #0, 0x9faf9a4
  009faf990  f0009280  adrp x0, 0xb202000
  009faf994  f9430800  ldr x0, [x0, #0x610]
  009faf998  969cd829  bl 0x46e5a3c
```

### `public Void set_CardId(Int32 value) { }`

RVA `0x9faf9f0` → file `0x9fab9f0`

```
  009faf9f0  d101c3ff  sub sp, sp, #0x70
  009faf9f4  f90023fe  str x30, [sp, #0x40]
  009faf9f8  a90557f6  stp x22, x21, [sp, #80]
  009faf9fc  a9064ff4  stp x20, x19, [sp, #96]
  009fafa00  f00245d5  adrp x21, 0xe86a000
  009fafa04  f0009296  adrp x22, 0xb202000
  009fafa08  394112a8  ldrb w8, [x21, #0x44]
  009fafa0c  f9430ad6  ldr x22, [x22, #0x610]
  009fafa10  2a0103f4  mov w20, w1
  009fafa14  aa0003f3  mov x19, x0
  009fafa18  370000c8  tbnz x8, #0, 0x9fafa30
  009fafa1c  f0009280  adrp x0, 0xb202000
```

### `public Int32 get_CharaId() { }`

RVA `0x9fafa7c` → file `0x9faba7c`

```
  009fafa7c  f81f0ffe  .inst 0xf81f0ffe
  009fafa80  94000006  bl 0x9fafa98
  009fafa84  b4000080  cbz x0, 0x9fafa94
  009fafa88  b9401400  ldr w0, [x0, #0x14]
  009fafa8c  f84107fe  .inst 0xf84107fe
  009fafa90  d65f03c0  ret
```

## Gallop.WorkSingleModeData

### `public SingleModeAutoPlayDefaultPlan[] get_AutoPlayDefaultPlanArray() { }`

RVA `0x9f7ff54` → file `0x9f7bf54`

```
  009f7ff54  f9400800  ldr x0, [x0, #0x10]
  009f7ff58  d65f03c0  ret
```

### `public SingleModeAutoPlayCustomPlan[] get_AutoPlayCustomPlanArray() { }`

RVA `0x9f7ff5c` → file `0x9f7bf5c`

```
  009f7ff5c  f9400c00  ldr x0, [x0, #0x18]
  009f7ff60  d65f03c0  ret
```

### `public ObscuredInt get_AutoPlaySelectedPlanId() { }`

RVA `0x9f7ff64` → file `0x9f7bf64`

```
  009f7ff64  b9403009  ldr w9, [x0, #0x30]
  009f7ff68  3dc00800  ldr s0, [x0, #0x2]
  009f7ff6c  b9001109  str w9, [x8, #0x10]
  009f7ff70  3d800100  str b0, [x8, #0x0]
  009f7ff74  d65f03c0  ret
```

### `private Void ApplyAutoPlayPlanData(SingleModeAutoPlayDefaultPlan[] autoPlayDefaultPlanArray, SingleModeAutoPla`

RVA `0x9f7ff78` → file `0x9f7bf78`

```
  009f7ff78  d10203ff  sub sp, sp, #0x80
  009f7ff7c  f90023fe  str x30, [sp, #0x40]
  009f7ff80  a9055ff8  stp x24, x23, [sp, #80]
  009f7ff84  a90657f6  stp x22, x21, [sp, #96]
  009f7ff88  a9074ff4  stp x20, x19, [sp, #112]
  009f7ff8c  d0024758  adrp x24, 0xe869000
  009f7ff90  f0009417  adrp x23, 0xb202000
  009f7ff94  3979bf08  ldrb w8, [x24, #0xe6f]
  009f7ff98  f9430af7  ldr x23, [x23, #0x610]
  009f7ff9c  2a0303f4  mov w20, w3
  009f7ffa0  aa0203f5  mov x21, x2
  009f7ffa4  aa0103f6  mov x22, x1
```

### `public Void ApplyAutoPlayDefaultPlanData(SingleModeAutoPlayDefaultPlan autoPlayDefaultPlan) { }`

RVA `0x9f80018` → file `0x9f7c018`

```
  009f80018  f81d0ffe  .inst 0xf81d0ffe
  009f8001c  a90157f6  stp x22, x21, [sp, #16]
  009f80020  a9024ff4  stp x20, x19, [sp, #32]
  009f80024  b0024754  adrp x20, 0xe869000
  009f80028  b0009e16  adrp x22, 0xb341000
  009f8002c  3979c288  ldrb w8, [x20, #0xe70]
  009f80030  f94122d6  ldr x22, [x22, #0x240]
  009f80034  aa0103f5  mov x21, x1
  009f80038  aa0003f3  mov x19, x0
  009f8003c  37000368  tbnz x8, #0, 0x9f800a8
  009f80040  b0009e00  adrp x0, 0xb341000
  009f80044  f9412400  ldr x0, [x0, #0x248]
```

## Gallop.WorkSingleModeHomeInfo

### `public IReadOnlyDictionary`2 get_TurnInfoListDic() { }`

RVA `0x9fbed0c` → file `0x9fbad0c`

```
  009fbed0c  f9400800  ldr x0, [x0, #0x10]
  009fbed10  d65f03c0  ret
```

### `public List`1 get_DisableCommandInfoList() { }`

RVA `0x9fbed14` → file `0x9fbad14`

```
  009fbed14  f9400c00  ldr x0, [x0, #0x18]
  009fbed18  d65f03c0  ret
```

### `public Int32 get_AvailableContinueNum() { }`

RVA `0x9fbed1c` → file `0x9fbad1c`

```
  009fbed1c  d10183ff  sub sp, sp, #0x60
  009fbed20  a90457fe  stp x30, x21, [sp, #64]
  009fbed24  a9054ff4  stp x20, x19, [sp, #80]
  009fbed28  90024575  adrp x21, 0xe86a000
  009fbed2c  90009234  adrp x20, 0xb202000
  009fbed30  394402a8  ldrb w8, [x21, #0x100]
  009fbed34  f9430a94  ldr x20, [x20, #0x610]
  009fbed38  aa0003f3  mov x19, x0
  009fbed3c  370000c8  tbnz x8, #0, 0x9fbed54
  009fbed40  90009220  adrp x0, 0xb202000
  009fbed44  f9430800  ldr x0, [x0, #0x610]
  009fbed48  969c9b3d  bl 0x46e5a3c
```

### `public Int32 get_AvailableFreeContinueNum() { }`

RVA `0x9fbeda0` → file `0x9fbada0`

```
  009fbeda0  d10183ff  sub sp, sp, #0x60
  009fbeda4  a90457fe  stp x30, x21, [sp, #64]
  009fbeda8  a9054ff4  stp x20, x19, [sp, #80]
  009fbedac  90024575  adrp x21, 0xe86a000
  009fbedb0  90009234  adrp x20, 0xb202000
  009fbedb4  394406a8  ldrb w8, [x21, #0x101]
  009fbedb8  f9430a94  ldr x20, [x20, #0x610]
  009fbedbc  aa0003f3  mov x19, x0
  009fbedc0  370000c8  tbnz x8, #0, 0x9fbedd8
  009fbedc4  90009220  adrp x0, 0xb202000
  009fbedc8  f9430800  ldr x0, [x0, #0x610]
  009fbedcc  969c9b1c  bl 0x46e5a3c
```

### `public Int32 get_FreeContinueNum() { }`

RVA `0x9fbee24` → file `0x9fbae24`

```
  009fbee24  d10183ff  sub sp, sp, #0x60
  009fbee28  a90457fe  stp x30, x21, [sp, #64]
  009fbee2c  a9054ff4  stp x20, x19, [sp, #80]
  009fbee30  90024575  adrp x21, 0xe86a000
  009fbee34  90009234  adrp x20, 0xb202000
  009fbee38  39440aa8  ldrb w8, [x21, #0x102]
  009fbee3c  f9430a94  ldr x20, [x20, #0x610]
  009fbee40  aa0003f3  mov x19, x0
  009fbee44  370000c8  tbnz x8, #0, 0x9fbee5c
  009fbee48  90009220  adrp x0, 0xb202000
  009fbee4c  f9430800  ldr x0, [x0, #0x610]
  009fbee50  969c9afb  bl 0x46e5a3c
```

## Gallop.WorkSingleModeHomeInfoData

### `public SingleModeCommandInfoData[] get_CommandInfoArray() { }`

RVA `0x9fc1594` → file `0x9fbd594`

```
  009fc1594  f9400800  ldr x0, [x0, #0x10]
  009fc1598  d65f03c0  ret
```

### `public ObscuredInt get_RaceEntryRestriction() { }`

RVA `0x9fc159c` → file `0x9fbd59c`

```
  009fc159c  b9402809  ldr w9, [x0, #0x28]
  009fc15a0  3cc18000  .inst 0x3cc18000
  009fc15a4  b9001109  str w9, [x8, #0x10]
  009fc15a8  3d800100  str b0, [x8, #0x0]
  009fc15ac  d65f03c0  ret
```

### `public WorkDisableCommandInfo[] get_SingleModeHomeInfoArray() { }`

RVA `0x9fc15b0` → file `0x9fbd5b0`

```
  009fc15b0  f9401800  ldr x0, [x0, #0x30]
  009fc15b4  d65f03c0  ret
```

### `public ObscuredInt get_AvailableContinueNum() { }`

RVA `0x9fc15b8` → file `0x9fbd5b8`

```
  009fc15b8  b9404809  ldr w9, [x0, #0x48]
  009fc15bc  3cc38000  .inst 0x3cc38000
  009fc15c0  b9001109  str w9, [x8, #0x10]
  009fc15c4  3d800100  str b0, [x8, #0x0]
  009fc15c8  d65f03c0  ret
```

### `public ObscuredInt get_AvailableFreeContinueNum() { }`

RVA `0x9fc15cc` → file `0x9fbd5cc`

```
  009fc15cc  b9405c09  ldr w9, [x0, #0x5c]
  009fc15d0  3cc4c000  .inst 0x3cc4c000
  009fc15d4  b9001109  str w9, [x8, #0x10]
  009fc15d8  3d800100  str b0, [x8, #0x0]
  009fc15dc  d65f03c0  ret
```

## Gallop.WorkSingleModeScenarioArc

### `public ObscuredInt get_ApprovalRate() { }`

RVA `0x9fc339c` → file `0x9fbf39c`

```
  009fc339c  b9402009  ldr w9, [x0, #0x20]
  009fc33a0  3dc00400  ldr h0, [x0, #0x1]
  009fc33a4  b9001109  str w9, [x8, #0x10]
  009fc33a8  3d800100  str b0, [x8, #0x0]
  009fc33ac  d65f03c0  ret
```

### `private Void set_ApprovalRate(ObscuredInt value) { }`

RVA `0x9fc33b0` → file `0x9fbf3b0`

```
  009fc33b0  b9401028  ldr w8, [x1, #0x10]
  009fc33b4  3dc00020  ldr b0, [x1, #0x0]
  009fc33b8  b9002008  str w8, [x0, #0x20]
  009fc33bc  3d800400  str h0, [x0, #0x1]
  009fc33c0  d65f03c0  ret
```

### `public ObscuredInt get_GlobalExp() { }`

RVA `0x9fc33c4` → file `0x9fbf3c4`

```
  009fc33c4  b9403409  ldr w9, [x0, #0x34]
  009fc33c8  3cc24000  .inst 0x3cc24000
  009fc33cc  b9001109  str w9, [x8, #0x10]
  009fc33d0  3d800100  str b0, [x8, #0x0]
  009fc33d4  d65f03c0  ret
```

### `private Void set_GlobalExp(ObscuredInt value) { }`

RVA `0x9fc33d8` → file `0x9fbf3d8`

```
  009fc33d8  b9401028  ldr w8, [x1, #0x10]
  009fc33dc  3dc00020  ldr b0, [x1, #0x0]
  009fc33e0  b9003408  str w8, [x0, #0x34]
  009fc33e4  3c824000  .inst 0x3c824000
  009fc33e8  d65f03c0  ret
```

### `public List`1 get_ApprovalInfoList() { }`

RVA `0x9fc33ec` → file `0x9fbf3ec`

```
  009fc33ec  f9401c00  ldr x0, [x0, #0x38]
  009fc33f0  d65f03c0  ret
```

## Gallop.WorkSingleModeScenarioBreeders

### `public WorkSingleModeScenarioBreedersDataSet get_DataSet() { }`

RVA `0x9fc6498` → file `0x9fc2498`

```
  009fc6498  f9400800  ldr x0, [x0, #0x10]
  009fc649c  d65f03c0  ret
```

### `private Void set_DataSet(WorkSingleModeScenarioBreedersDataSet value) { }`

RVA `0x9fc64a0` → file `0x9fc24a0`

```
  009fc64a0  f9000801  str x1, [x0, #0x10]
  009fc64a4  d65f03c0  ret
```

### `public Void ApplyDataSetCommon(SingleModeBreedersDataSet dataSet) { }`

RVA `0x9fc64a8` → file `0x9fc24a8`

```
  009fc64a8  d10543ff  sub sp, sp, #0x150
  009fc64ac  a9117bfd  stp x29, x30, [sp, #272]
  009fc64b0  a9125ff8  stp x24, x23, [sp, #288]
  009fc64b4  a91357f6  stp x22, x21, [sp, #304]
  009fc64b8  a9144ff4  stp x20, x19, [sp, #320]
  009fc64bc  90024535  adrp x21, 0xe86a000
  009fc64c0  394582a8  ldrb w8, [x21, #0x160]
  009fc64c4  aa0103f4  mov x20, x1
  009fc64c8  aa0003f3  mov x19, x0
  009fc64cc  37000128  tbnz x8, #0, 0x9fc64f0
  009fc64d0  900091e0  adrp x0, 0xb202000
  009fc64d4  f9430800  ldr x0, [x0, #0x610]
```

### `public Void ApplyDataSetStart(SingleModeBreedersDataSetStart dataSet) { }`

RVA `0x9fc6a78` → file `0x9fc2a78`

```
  009fc6a78  d10183ff  sub sp, sp, #0x60
  009fc6a7c  f9001bfe  str x30, [sp, #0x30]
  009fc6a80  a90457f6  stp x22, x21, [sp, #64]
  009fc6a84  a9054ff4  stp x20, x19, [sp, #80]
  009fc6a88  90024535  adrp x21, 0xe86a000
  009fc6a8c  394586a8  ldrb w8, [x21, #0x161]
  009fc6a90  aa0103f4  mov x20, x1
  009fc6a94  aa0003f3  mov x19, x0
  009fc6a98  37000128  tbnz x8, #0, 0x9fc6abc
  009fc6a9c  900091e0  adrp x0, 0xb202000
  009fc6aa0  f9430800  ldr x0, [x0, #0x610]
  009fc6aa4  969c7be6  bl 0x46e5a3c
```

### `public Void ApplyDataSetLoad(SingleModeBreedersDataSetLoad dataSet) { }`

RVA `0x9fc6b84` → file `0x9fc2b84`

```
  009fc6b84  d10183ff  sub sp, sp, #0x60
  009fc6b88  f9001bfe  str x30, [sp, #0x30]
  009fc6b8c  a90457f6  stp x22, x21, [sp, #64]
  009fc6b90  a9054ff4  stp x20, x19, [sp, #80]
  009fc6b94  90024535  adrp x21, 0xe86a000
  009fc6b98  39458aa8  ldrb w8, [x21, #0x162]
  009fc6b9c  aa0103f4  mov x20, x1
  009fc6ba0  aa0003f3  mov x19, x0
  009fc6ba4  37000128  tbnz x8, #0, 0x9fc6bc8
  009fc6ba8  900091e0  adrp x0, 0xb202000
  009fc6bac  f9430800  ldr x0, [x0, #0x610]
  009fc6bb0  969c7ba3  bl 0x46e5a3c
```

## Gallop.WorkSingleModeScenarioBreedersDataSet

### `protected virtual Type get_EqualityContract() { }`

RVA `0x9fc6dc8` → file `0x9fc2dc8`

```
  009fc6dc8  a9be57fe  stp x30, x21, [sp, #-32]
  009fc6dcc  a9014ff4  stp x20, x19, [sp, #16]
  009fc6dd0  90024535  adrp x21, 0xe86a000
  009fc6dd4  b0009bf3  adrp x19, 0xb343000
  009fc6dd8  d0009114  adrp x20, 0xb1e8000
  009fc6ddc  394596a8  ldrb w8, [x21, #0x165]
  009fc6de0  f9417a73  ldr x19, [x19, #0x2f0]
  009fc6de4  f9406294  ldr x20, [x20, #0xc0]
  009fc6de8  37000128  tbnz x8, #0, 0x9fc6e0c
  009fc6dec  d0009100  adrp x0, 0xb1e8000
  009fc6df0  f9406000  ldr x0, [x0, #0xc0]
  009fc6df4  969c7b12  bl 0x46e5a3c
```

### `public ObscuredSingleModeBreedersCommandInfo[] get_CommandInfoArray() { }`

RVA `0x9fc6e34` → file `0x9fc2e34`

```
  009fc6e34  f9400800  ldr x0, [x0, #0x10]
  009fc6e38  d65f03c0  ret
```

### `public Void set_CommandInfoArray(ObscuredSingleModeBreedersCommandInfo[] value) { }`

RVA `0x9fc6e3c` → file `0x9fc2e3c`

```
  009fc6e3c  f9000801  str x1, [x0, #0x10]
  009fc6e40  d65f03c0  ret
```

### `public ObscuredSingleModeBreedersTeamMemberInfo[] get_TeamMemberInfoArray() { }`

RVA `0x9fc6e44` → file `0x9fc2e44`

```
  009fc6e44  f9400c00  ldr x0, [x0, #0x18]
  009fc6e48  d65f03c0  ret
```

### `public Void set_TeamMemberInfoArray(ObscuredSingleModeBreedersTeamMemberInfo[] value) { }`

RVA `0x9fc6e4c` → file `0x9fc2e4c`

```
  009fc6e4c  f9000c01  str x1, [x0, #0x18]
  009fc6e50  d65f03c0  ret
```

## Gallop.WorkSingleModeScenarioCook

### `public MaterialInfoData[] get_MaterialInfoDataArray() { }`

RVA `0x9fc84e8` → file `0x9fc44e8`

```
  009fc84e8  f9400800  ldr x0, [x0, #0x10]
  009fc84ec  d65f03c0  ret
```

### `public CommandMaterialCareInfoData[] get_CommandMaterialCareInfoArray() { }`

RVA `0x9fc84f0` → file `0x9fc44f0`

```
  009fc84f0  f9400c00  ldr x0, [x0, #0x18]
  009fc84f4  d65f03c0  ret
```

### `private Void set_CommandMaterialCareInfoArray(CommandMaterialCareInfoData[] value) { }`

RVA `0x9fc84f8` → file `0x9fc44f8`

```
  009fc84f8  f9000c01  str x1, [x0, #0x18]
  009fc84fc  d65f03c0  ret
```

### `public CookInfoData get_CookInfo() { }`

RVA `0x9fc8500` → file `0x9fc4500`

```
  009fc8500  f9401000  ldr x0, [x0, #0x20]
  009fc8504  d65f03c0  ret
```

### `public ResultInfoData[] get_ResultInfoArray() { }`

RVA `0x9fc8508` → file `0x9fc4508`

```
  009fc8508  f9401400  ldr x0, [x0, #0x28]
  009fc850c  d65f03c0  ret
```

## Gallop.WorkSingleModeScenarioFesta

### `public WorkSingleModeScenarioFestaDataSet get_DataSet() { }`

RVA `0x9fcb198` → file `0x9fc7198`

```
  009fcb198  f9400800  ldr x0, [x0, #0x10]
  009fcb19c  d65f03c0  ret
```

### `private Void set_DataSet(WorkSingleModeScenarioFestaDataSet value) { }`

RVA `0x9fcb1a0` → file `0x9fc71a0`

```
  009fcb1a0  f9000801  str x1, [x0, #0x10]
  009fcb1a4  d65f03c0  ret
```

### `public Void ApplyDataSetCommon(SingleModeFestaDataSet dataSet) { }`

RVA `0x9fcb1a8` → file `0x9fc71a8`

```
  009fcb1a8  a9be57fe  stp x30, x21, [sp, #-32]
  009fcb1ac  a9014ff4  stp x20, x19, [sp, #16]
  009fcb1b0  f00244f4  adrp x20, 0xe86a000
  009fcb1b4  39464688  ldrb w8, [x20, #0x191]
  009fcb1b8  aa0103f5  mov x21, x1
  009fcb1bc  aa0003f3  mov x19, x0
  009fcb1c0  370000c8  tbnz x8, #0, 0x9fcb1d8
  009fcb1c4  90009bc0  adrp x0, 0xb343000
  009fcb1c8  f942e800  ldr x0, [x0, #0x5d0]
  009fcb1cc  969c6a1c  bl 0x46e5a3c
  009fcb1d0  52800028  movz w8, #0x1
  009fcb1d4  39064688  strb w8, [x20, #0x191]
```

### `public Void ApplyAdviceInfo(SingleModeFestaDataSetFusion festaDataSetFusion) { }`

RVA `0x9fcb344` → file `0x9fc7344`

```
  009fcb344  a9be57fe  stp x30, x21, [sp, #-32]
  009fcb348  a9014ff4  stp x20, x19, [sp, #16]
  009fcb34c  f00244f5  adrp x21, 0xe86a000
  009fcb350  39464aa8  ldrb w8, [x21, #0x192]
  009fcb354  aa0103f4  mov x20, x1
  009fcb358  aa0003f3  mov x19, x0
  009fcb35c  370000c8  tbnz x8, #0, 0x9fcb374
  009fcb360  90009bc0  adrp x0, 0xb343000
  009fcb364  f942e800  ldr x0, [x0, #0x5d0]
  009fcb368  969c69b5  bl 0x46e5a3c
  009fcb36c  52800028  movz w8, #0x1
  009fcb370  39064aa8  strb w8, [x21, #0x192]
```

### `public Void ApplyAutoSettingInfo(SingleModeFestaAutoSettingInfo autoSettingInfo) { }`

RVA `0x9fcb410` → file `0x9fc7410`

```
  009fcb410  a9be57fe  stp x30, x21, [sp, #-32]
  009fcb414  a9014ff4  stp x20, x19, [sp, #16]
  009fcb418  f00244f5  adrp x21, 0xe86a000
  009fcb41c  39464ea8  ldrb w8, [x21, #0x193]
  009fcb420  aa0103f4  mov x20, x1
  009fcb424  aa0003f3  mov x19, x0
  009fcb428  370000c8  tbnz x8, #0, 0x9fcb440
  009fcb42c  90009bc0  adrp x0, 0xb343000
  009fcb430  f942e800  ldr x0, [x0, #0x5d0]
  009fcb434  969c6982  bl 0x46e5a3c
  009fcb438  52800028  movz w8, #0x1
  009fcb43c  39064ea8  strb w8, [x21, #0x193]
```

## Gallop.WorkSingleModeScenarioFestaDataSet

### `protected virtual Type get_EqualityContract() { }`

RVA `0x9fcb784` → file `0x9fc7784`

```
  009fcb784  a9be57fe  stp x30, x21, [sp, #-32]
  009fcb788  a9014ff4  stp x20, x19, [sp, #16]
  009fcb78c  f00244f5  adrp x21, 0xe86a000
  009fcb790  90009bd3  adrp x19, 0xb343000
  009fcb794  b00090f4  adrp x20, 0xb1e8000
  009fcb798  39465aa8  ldrb w8, [x21, #0x196]
  009fcb79c  f942fe73  ldr x19, [x19, #0x5f8]
  009fcb7a0  f9406294  ldr x20, [x20, #0xc0]
  009fcb7a4  37000128  tbnz x8, #0, 0x9fcb7c8
  009fcb7a8  b00090e0  adrp x0, 0xb1e8000
  009fcb7ac  f9406000  ldr x0, [x0, #0xc0]
  009fcb7b0  969c68a3  bl 0x46e5a3c
```

### `public ObscuredSingleModeFestaInfo get_FestaInfo() { }`

RVA `0x9fcb7f0` → file `0x9fc77f0`

```
  009fcb7f0  f9400800  ldr x0, [x0, #0x10]
  009fcb7f4  d65f03c0  ret
```

### `public Void set_FestaInfo(ObscuredSingleModeFestaInfo value) { }`

RVA `0x9fcb7f8` → file `0x9fc77f8`

```
  009fcb7f8  f9000801  str x1, [x0, #0x10]
  009fcb7fc  d65f03c0  ret
```

### `public ObscuredSingleModeFestaCommandInfo[] get_CommandInfoArray() { }`

RVA `0x9fcb800` → file `0x9fc7800`

```
  009fcb800  f9400c00  ldr x0, [x0, #0x18]
  009fcb804  d65f03c0  ret
```

### `public Void set_CommandInfoArray(ObscuredSingleModeFestaCommandInfo[] value) { }`

RVA `0x9fcb808` → file `0x9fc7808`

```
  009fcb808  f9000c01  str x1, [x0, #0x18]
  009fcb80c  d65f03c0  ret
```

## Gallop.WorkSingleModeScenarioFree

### `public Int32 get_CoinNum() { }`

RVA `0x9fcc2c4` → file `0x9fc82c4`

```
  009fcc2c4  d10183ff  sub sp, sp, #0x60
  009fcc2c8  a90457fe  stp x30, x21, [sp, #64]
  009fcc2cc  a9054ff4  stp x20, x19, [sp, #80]
  009fcc2d0  d00244f5  adrp x21, 0xe86a000
  009fcc2d4  d00091b4  adrp x20, 0xb202000
  009fcc2d8  394676a8  ldrb w8, [x21, #0x19d]
  009fcc2dc  f9430a94  ldr x20, [x20, #0x610]
  009fcc2e0  aa0003f3  mov x19, x0
  009fcc2e4  370000c8  tbnz x8, #0, 0x9fcc2fc
  009fcc2e8  d00091a0  adrp x0, 0xb202000
  009fcc2ec  f9430800  ldr x0, [x0, #0x610]
  009fcc2f0  969c65d3  bl 0x46e5a3c
```

### `public Int32 get_GainedCoinNum() { }`

RVA `0x9fcc348` → file `0x9fc8348`

```
  009fcc348  d10183ff  sub sp, sp, #0x60
  009fcc34c  a90457fe  stp x30, x21, [sp, #64]
  009fcc350  a9054ff4  stp x20, x19, [sp, #80]
  009fcc354  d00244f5  adrp x21, 0xe86a000
  009fcc358  d00091b4  adrp x20, 0xb202000
  009fcc35c  39467aa8  ldrb w8, [x21, #0x19e]
  009fcc360  f9430a94  ldr x20, [x20, #0x610]
  009fcc364  aa0003f3  mov x19, x0
  009fcc368  370000c8  tbnz x8, #0, 0x9fcc380
  009fcc36c  d00091a0  adrp x0, 0xb202000
  009fcc370  f9430800  ldr x0, [x0, #0x610]
  009fcc374  969c65b2  bl 0x46e5a3c
```

### `public SingleModeFreeUserItem[] get_UserItemInfoArray() { }`

RVA `0x9fcc3cc` → file `0x9fc83cc`

```
  009fcc3cc  f9401c00  ldr x0, [x0, #0x38]
  009fcc3d0  d65f03c0  ret
```

### `public Int32 get_ShopId() { }`

RVA `0x9fcc3d4` → file `0x9fc83d4`

```
  009fcc3d4  d10183ff  sub sp, sp, #0x60
  009fcc3d8  a90457fe  stp x30, x21, [sp, #64]
  009fcc3dc  a9054ff4  stp x20, x19, [sp, #80]
  009fcc3e0  d00244f5  adrp x21, 0xe86a000
  009fcc3e4  d00091b4  adrp x20, 0xb202000
  009fcc3e8  39467ea8  ldrb w8, [x21, #0x19f]
  009fcc3ec  f9430a94  ldr x20, [x20, #0x610]
  009fcc3f0  aa0003f3  mov x19, x0
  009fcc3f4  370000c8  tbnz x8, #0, 0x9fcc40c
  009fcc3f8  d00091a0  adrp x0, 0xb202000
  009fcc3fc  f9430800  ldr x0, [x0, #0x610]
  009fcc400  969c658f  bl 0x46e5a3c
```

### `public Int32 get_SaleValue() { }`

RVA `0x9fcc458` → file `0x9fc8458`

```
  009fcc458  d10183ff  sub sp, sp, #0x60
  009fcc45c  a90457fe  stp x30, x21, [sp, #64]
  009fcc460  a9054ff4  stp x20, x19, [sp, #80]
  009fcc464  d00244f5  adrp x21, 0xe86a000
  009fcc468  d00091b4  adrp x20, 0xb202000
  009fcc46c  394682a8  ldrb w8, [x21, #0x1a0]
  009fcc470  f9430a94  ldr x20, [x20, #0x610]
  009fcc474  aa0003f3  mov x19, x0
  009fcc478  370000c8  tbnz x8, #0, 0x9fcc490
  009fcc47c  d00091a0  adrp x0, 0xb202000
  009fcc480  f9430800  ldr x0, [x0, #0x610]
  009fcc484  969c656e  bl 0x46e5a3c
```

## Gallop.WorkSingleModeScenarioLegend

### `public IReadOnlyList`1 get_LegendTrainingDataList() { }`

RVA `0x9fcf254` → file `0x9fcb254`

```
  009fcf254  f9400800  ldr x0, [x0, #0x10]
  009fcf258  d65f03c0  ret
```

### `private Void set_LegendTrainingDataList(IReadOnlyList`1 value) { }`

RVA `0x9fcf25c` → file `0x9fcb25c`

```
  009fcf25c  f9000801  str x1, [x0, #0x10]
  009fcf260  d65f03c0  ret
```

### `public IReadOnlyList`1 get_LegendGaugeDataList() { }`

RVA `0x9fcf264` → file `0x9fcb264`

```
  009fcf264  f9400c00  ldr x0, [x0, #0x18]
  009fcf268  d65f03c0  ret
```

### `private Void set_LegendGaugeDataList(IReadOnlyList`1 value) { }`

RVA `0x9fcf26c` → file `0x9fcb26c`

```
  009fcf26c  f9000c01  str x1, [x0, #0x18]
  009fcf270  d65f03c0  ret
```

### `public IReadOnlyList`1 get_BuffDataInfoList() { }`

RVA `0x9fcf274` → file `0x9fcb274`

```
  009fcf274  f9401000  ldr x0, [x0, #0x20]
  009fcf278  d65f03c0  ret
```

## Gallop.WorkSingleModeScenarioLive

### `public Int32 get_NextMusicNum() { }`

RVA `0x9fd129c` → file `0x9fcd29c`

```
  009fd129c  f81f0ffe  .inst 0xf81f0ffe
  009fd12a0  f9400808  ldr x8, [x0, #0x10]
  009fd12a4  b4000088  cbz x8, 0x9fd12b4
  009fd12a8  b9401900  ldr w0, [x8, #0x18]
  009fd12ac  f84107fe  .inst 0xf84107fe
  009fd12b0  d65f03c0  ret
```

### `public ObscuredInt[] get_NextMusicIdArray() { }`

RVA `0x9fd12b8` → file `0x9fcd2b8`

```
  009fd12b8  f9400800  ldr x0, [x0, #0x10]
  009fd12bc  d65f03c0  ret
```

### `private Void set_NextMusicIdArray(ObscuredInt[] value) { }`

RVA `0x9fd12c0` → file `0x9fcd2c0`

```
  009fd12c0  f9000801  str x1, [x0, #0x10]
  009fd12c4  d65f03c0  ret
```

### `public Int32 get_TotalMusicNum() { }`

RVA `0x9fd12c8` → file `0x9fcd2c8`

```
  009fd12c8  f81f0ffe  .inst 0xf81f0ffe
  009fd12cc  f9400c08  ldr x8, [x0, #0x18]
  009fd12d0  b4000088  cbz x8, 0x9fd12e0
  009fd12d4  b9401900  ldr w0, [x8, #0x18]
  009fd12d8  f84107fe  .inst 0xf84107fe
  009fd12dc  d65f03c0  ret
```

### `public ObscuredInt[] get_TotalMusicIdArray() { }`

RVA `0x9fd12e4` → file `0x9fcd2e4`

```
  009fd12e4  f9400c00  ldr x0, [x0, #0x18]
  009fd12e8  d65f03c0  ret
```

## Gallop.WorkSingleModeScenarioMecha

### `public List`1 get_BoardInfoList() { }`

RVA `0x9fd396c` → file `0x9fcf96c`

```
  009fd396c  f9400800  ldr x0, [x0, #0x10]
  009fd3970  d65f03c0  ret
```

### `public WorkBoardInfo GetBoardInfo(Int32 boardId) { }`

RVA `0x9fd3974` → file `0x9fcf974`

```
  009fd3974  f81d0ffe  .inst 0xf81d0ffe
  009fd3978  a90157f6  stp x22, x21, [sp, #16]
  009fd397c  a9024ff4  stp x20, x19, [sp, #32]
  009fd3980  f00244b5  adrp x21, 0xe86a000
  009fd3984  90009b96  adrp x22, 0xb343000
  009fd3988  394842a8  ldrb w8, [x21, #0x210]
  009fd398c  f94552d6  ldr x22, [x22, #0xaa0]
  009fd3990  2a0103f4  mov w20, w1
  009fd3994  aa0003f3  mov x19, x0
  009fd3998  370001e8  tbnz x8, #0, 0x9fd39d4
  009fd399c  90009b80  adrp x0, 0xb343000
  009fd39a0  f9455400  ldr x0, [x0, #0xaa8]
```

### `private WorkChipInfo GetChipInfo(Int32 chipId) { }`

RVA `0x9fd3a54` → file `0x9fcfa54`

```
  009fd3a54  d101c3ff  sub sp, sp, #0x70
  009fd3a58  f90013fe  str x30, [sp, #0x20]
  009fd3a5c  a90367fa  stp x26, x25, [sp, #48]
  009fd3a60  a9045ff8  stp x24, x23, [sp, #64]
  009fd3a64  a90557f6  stp x22, x21, [sp, #80]
  009fd3a68  a9064ff4  stp x20, x19, [sp, #96]
  009fd3a6c  f00244b6  adrp x22, 0xe86a000
  009fd3a70  90009b93  adrp x19, 0xb343000
  009fd3a74  394846c8  ldrb w8, [x22, #0x211]
  009fd3a78  f9456273  ldr x19, [x19, #0xac0]
  009fd3a7c  2a0103f5  mov w21, w1
  009fd3a80  aa0003f4  mov x20, x0
```

### `public Int32 GetChipInfoPoint(Int32 chipId) { }`

RVA `0x9fd3c68` → file `0x9fcfc68`

```
  009fd3c68  d101c3ff  sub sp, sp, #0x70
  009fd3c6c  a90557fe  stp x30, x21, [sp, #80]
  009fd3c70  a9064ff4  stp x20, x19, [sp, #96]
  009fd3c74  f00244b5  adrp x21, 0xe86a000
  009fd3c78  39484aa8  ldrb w8, [x21, #0x212]
  009fd3c7c  2a0103f3  mov w19, w1
  009fd3c80  aa0003f4  mov x20, x0
  009fd3c84  370000c8  tbnz x8, #0, 0x9fd3c9c
  009fd3c88  f0009160  adrp x0, 0xb202000
  009fd3c8c  f9430800  ldr x0, [x0, #0x610]
  009fd3c90  969c476b  bl 0x46e5a3c
  009fd3c94  52800028  movz w8, #0x1
```

### `public ObscuredInt get_TuningPoint() { }`

RVA `0x9fd3d34` → file `0x9fcfd34`

```
  009fd3d34  b9402809  ldr w9, [x0, #0x28]
  009fd3d38  3cc18000  .inst 0x3cc18000
  009fd3d3c  b9001109  str w9, [x8, #0x10]
  009fd3d40  3d800100  str b0, [x8, #0x0]
  009fd3d44  d65f03c0  ret
```

## Gallop.WorkSingleModeScenarioOnsen

### `public WorkSingleModeScenarioOnsenDataSet get_DataSet() { }`

RVA `0x9fd7144` → file `0x9fd3144`

```
  009fd7144  f9400800  ldr x0, [x0, #0x10]
  009fd7148  d65f03c0  ret
```

### `private Void set_DataSet(WorkSingleModeScenarioOnsenDataSet value) { }`

RVA `0x9fd714c` → file `0x9fd314c`

```
  009fd714c  f9000801  str x1, [x0, #0x10]
  009fd7150  d65f03c0  ret
```

### `public Void Apply(SingleModeOnsenDataSet dataSet) { }`

RVA `0x9fd7154` → file `0x9fd3154`

```
  009fd7154  d10203ff  sub sp, sp, #0x80
  009fd7158  f9002bfe  str x30, [sp, #0x50]
  009fd715c  a90657f6  stp x22, x21, [sp, #96]
  009fd7160  a9074ff4  stp x20, x19, [sp, #112]
  009fd7164  f0024495  adrp x21, 0xe86a000
  009fd7168  3948faa8  ldrb w8, [x21, #0x23e]
  009fd716c  aa0103f4  mov x20, x1
  009fd7170  aa0003f3  mov x19, x0
  009fd7174  37000128  tbnz x8, #0, 0x9fd7198
  009fd7178  f0009140  adrp x0, 0xb202000
  009fd717c  f9430800  ldr x0, [x0, #0x610]
  009fd7180  969c3a2f  bl 0x46e5a3c
```

### `public Void .ctor() { }`

RVA `0x9fd76f4` → file `0x9fd36f4`

```
  009fd76f4  aa1f03e1  mov x1, xzr
  009fd76f8  17462faf  b 0x71635b4
  009fd76fc  a9be57fe  stp x30, x21, [sp, #-32]
  009fd7700  a9014ff4  stp x20, x19, [sp, #16]
  009fd7704  f0024495  adrp x21, 0xe86a000
  009fd7708  90009b73  adrp x19, 0xb343000
  009fd770c  b0009094  adrp x20, 0xb1e8000
  009fd7710  3948fea8  ldrb w8, [x21, #0x23f]
  009fd7714  f9469273  ldr x19, [x19, #0xd20]
  009fd7718  f9406294  ldr x20, [x20, #0xc0]
  009fd771c  37000128  tbnz x8, #0, 0x9fd7740
  009fd7720  b0009080  adrp x0, 0xb1e8000
```

### `protected virtual Type get_EqualityContract() { }`

RVA `0x9fd76fc` → file `0x9fd36fc`

```
  009fd76fc  a9be57fe  stp x30, x21, [sp, #-32]
  009fd7700  a9014ff4  stp x20, x19, [sp, #16]
  009fd7704  f0024495  adrp x21, 0xe86a000
  009fd7708  90009b73  adrp x19, 0xb343000
  009fd770c  b0009094  adrp x20, 0xb1e8000
  009fd7710  3948fea8  ldrb w8, [x21, #0x23f]
  009fd7714  f9469273  ldr x19, [x19, #0xd20]
  009fd7718  f9406294  ldr x20, [x20, #0xc0]
  009fd771c  37000128  tbnz x8, #0, 0x9fd7740
  009fd7720  b0009080  adrp x0, 0xb1e8000
  009fd7724  f9406000  ldr x0, [x0, #0xc0]
  009fd7728  969c38c5  bl 0x46e5a3c
```

## Gallop.WorkSingleModeScenarioOnsenDataSet

### `protected virtual Type get_EqualityContract() { }`

RVA `0x9fd76fc` → file `0x9fd36fc`

```
  009fd76fc  a9be57fe  stp x30, x21, [sp, #-32]
  009fd7700  a9014ff4  stp x20, x19, [sp, #16]
  009fd7704  f0024495  adrp x21, 0xe86a000
  009fd7708  90009b73  adrp x19, 0xb343000
  009fd770c  b0009094  adrp x20, 0xb1e8000
  009fd7710  3948fea8  ldrb w8, [x21, #0x23f]
  009fd7714  f9469273  ldr x19, [x19, #0xd20]
  009fd7718  f9406294  ldr x20, [x20, #0xc0]
  009fd771c  37000128  tbnz x8, #0, 0x9fd7740
  009fd7720  b0009080  adrp x0, 0xb1e8000
  009fd7724  f9406000  ldr x0, [x0, #0xc0]
  009fd7728  969c38c5  bl 0x46e5a3c
```

### `public ObscuredSingleModeOnsenCommandInfo[] get_CommandInfoArray() { }`

RVA `0x9fd7768` → file `0x9fd3768`

```
  009fd7768  f9400800  ldr x0, [x0, #0x10]
  009fd776c  d65f03c0  ret
```

### `public Void set_CommandInfoArray(ObscuredSingleModeOnsenCommandInfo[] value) { }`

RVA `0x9fd7770` → file `0x9fd3770`

```
  009fd7770  f9000801  str x1, [x0, #0x10]
  009fd7774  d65f03c0  ret
```

### `public ObscuredSingleModeOnsenBathingInfo get_BathingInfo() { }`

RVA `0x9fd7778` → file `0x9fd3778`

```
  009fd7778  f9400c00  ldr x0, [x0, #0x18]
  009fd777c  d65f03c0  ret
```

### `public Void set_BathingInfo(ObscuredSingleModeOnsenBathingInfo value) { }`

RVA `0x9fd7780` → file `0x9fd3780`

```
  009fd7780  f9000c01  str x1, [x0, #0x18]
  009fd7784  d65f03c0  ret
```

## Gallop.WorkSingleModeScenarioPioneer

### `public PioneerInfoData get_PioneerInfo() { }`

RVA `0x9fd8728` → file `0x9fd4728`

```
  009fd8728  f9400800  ldr x0, [x0, #0x10]
  009fd872c  d65f03c0  ret
```

### `private Void set_PioneerInfo(PioneerInfoData value) { }`

RVA `0x9fd8730` → file `0x9fd4730`

```
  009fd8730  f9000801  str x1, [x0, #0x10]
  009fd8734  d65f03c0  ret
```

### `public IReadOnlyList`1 get_PioneerCommandInfoList() { }`

RVA `0x9fd8738` → file `0x9fd4738`

```
  009fd8738  f9400c00  ldr x0, [x0, #0x18]
  009fd873c  d65f03c0  ret
```

### `private Void set_PioneerCommandInfoList(IReadOnlyList`1 value) { }`

RVA `0x9fd8740` → file `0x9fd4740`

```
  009fd8740  f9000c01  str x1, [x0, #0x18]
  009fd8744  d65f03c0  ret
```

### `public IReadOnlyList`1 get_PioneerEvaluationInfoList() { }`

RVA `0x9fd8748` → file `0x9fd4748`

```
  009fd8748  f9401000  ldr x0, [x0, #0x20]
  009fd874c  d65f03c0  ret
```

## Gallop.WorkSingleModeScenarioRamen

### `public WorkSingleModeScenarioRamenDataSet get_DataSet() { }`

RVA `0x9fdb72c` → file `0x9fd772c`

```
  009fdb72c  f9400800  ldr x0, [x0, #0x10]
  009fdb730  d65f03c0  ret
```

### `private Void set_DataSet(WorkSingleModeScenarioRamenDataSet value) { }`

RVA `0x9fdb734` → file `0x9fd7734`

```
  009fdb734  f9000801  str x1, [x0, #0x10]
  009fdb738  d65f03c0  ret
```

### `private WorkSingleModeScenarioRamenDataSet GetOrCreate() { }`

RVA `0x9fdb73c` → file `0x9fd773c`

```
  009fdb73c  f81e0ffe  .inst 0xf81e0ffe
  009fdb740  a9014ff4  stp x20, x19, [sp, #16]
  009fdb744  f0024474  adrp x20, 0xe86a000
  009fdb748  3949e288  ldrb w8, [x20, #0x278]
  009fdb74c  aa0003f3  mov x19, x0
  009fdb750  370000c8  tbnz x8, #0, 0x9fdb768
  009fdb754  b0009b40  adrp x0, 0xb344000
  009fdb758  f9402c00  ldr x0, [x0, #0x58]
  009fdb75c  969c28b8  bl 0x46e5a3c
  009fdb760  52800028  movz w8, #0x1
  009fdb764  3909e288  strb w8, [x20, #0x278]
  009fdb768  f9400a60  ldr x0, [x19, #0x10]
```

### `public Void ApplyDataSetCommon(SingleModeRamenDataSet dataSet) { }`

RVA `0x9fdbdac` → file `0x9fd7dac`

```
  009fdbdac  d10183ff  sub sp, sp, #0x60
  009fdbdb0  f9001bfe  str x30, [sp, #0x30]
  009fdbdb4  a90457f6  stp x22, x21, [sp, #64]
  009fdbdb8  a9054ff4  stp x20, x19, [sp, #80]
  009fdbdbc  f0024475  adrp x21, 0xe86a000
  009fdbdc0  3949e6a8  ldrb w8, [x21, #0x279]
  009fdbdc4  aa0103f4  mov x20, x1
  009fdbdc8  aa0003f3  mov x19, x0
  009fdbdcc  37000128  tbnz x8, #0, 0x9fdbdf0
  009fdbdd0  f0009120  adrp x0, 0xb202000
  009fdbdd4  f942fc00  ldr x0, [x0, #0x5f8]
  009fdbdd8  969c2719  bl 0x46e5a3c
```

### `public Void ApplyRamenDataSetStart(SingleModeRamenDataSetStart dataSetStart) { }`

RVA `0x9fdc000` → file `0x9fd8000`

```
  009fdc000  f81d0ffe  .inst 0xf81d0ffe
  009fdc004  a90157f6  stp x22, x21, [sp, #16]
  009fdc008  a9024ff4  stp x20, x19, [sp, #32]
  009fdc00c  d0024475  adrp x21, 0xe86a000
  009fdc010  3949eaa8  ldrb w8, [x21, #0x27a]
  009fdc014  aa0103f4  mov x20, x1
  009fdc018  aa0003f3  mov x19, x0
  009fdc01c  370000c8  tbnz x8, #0, 0x9fdc034
  009fdc020  d0009120  adrp x0, 0xb202000
  009fdc024  f942fc00  ldr x0, [x0, #0x5f8]
  009fdc028  969c2685  bl 0x46e5a3c
  009fdc02c  52800028  movz w8, #0x1
```

## Gallop.WorkSingleModeScenarioSport

### `public List`1 get_SportTrainingDataList() { }`

RVA `0x9fde95c` → file `0x9fda95c`

```
  009fde95c  f9400800  ldr x0, [x0, #0x10]
  009fde960  d65f03c0  ret
```

### `public List`1 get_SportCommandInfoList() { }`

RVA `0x9fde964` → file `0x9fda964`

```
  009fde964  f9400c00  ldr x0, [x0, #0x18]
  009fde968  d65f03c0  ret
```

### `public List`1 get_ItemIdList() { }`

RVA `0x9fde96c` → file `0x9fda96c`

```
  009fde96c  f81e0ffe  .inst 0xf81e0ffe
  009fde970  a9014ff4  stp x20, x19, [sp, #16]
  009fde974  90024474  adrp x20, 0xe86a000
  009fde978  394a3a88  ldrb w8, [x20, #0x28e]
  009fde97c  aa0003f3  mov x19, x0
  009fde980  37000128  tbnz x8, #0, 0x9fde9a4
  009fde984  f0009440  adrp x0, 0xb269000
  009fde988  f943d400  ldr x0, [x0, #0x7a8]
  009fde98c  969c1c2c  bl 0x46e5a3c
  009fde990  f0009440  adrp x0, 0xb269000
  009fde994  f943d800  ldr x0, [x0, #0x7b0]
  009fde998  969c1c29  bl 0x46e5a3c
```

### `public List`1 get_EffectedItemIdList() { }`

RVA `0x9fde9e4` → file `0x9fda9e4`

```
  009fde9e4  f81e0ffe  .inst 0xf81e0ffe
  009fde9e8  a9014ff4  stp x20, x19, [sp, #16]
  009fde9ec  90024474  adrp x20, 0xe86a000
  009fde9f0  394a3e88  ldrb w8, [x20, #0x28f]
  009fde9f4  aa0003f3  mov x19, x0
  009fde9f8  37000128  tbnz x8, #0, 0x9fdea1c
  009fde9fc  f0009440  adrp x0, 0xb269000
  009fdea00  f943d400  ldr x0, [x0, #0x7a8]
  009fdea04  969c1c0e  bl 0x46e5a3c
  009fdea08  f0009440  adrp x0, 0xb269000
  009fdea0c  f943d800  ldr x0, [x0, #0x7b0]
  009fdea10  969c1c0b  bl 0x46e5a3c
```

### `public List`1 get_SportCompetitionResultList() { }`

RVA `0x9fdea5c` → file `0x9fdaa5c`

```
  009fdea5c  f9401800  ldr x0, [x0, #0x30]
  009fdea60  d65f03c0  ret
```

## Gallop.WorkSingleModeScenarioTeamRace

### `public String get_TeamName() { }`

RVA `0x9fe0364` → file `0x9fdc364`

```
  009fe0364  f9400800  ldr x0, [x0, #0x10]
  009fe0368  d65f03c0  ret
```

### `private Void set_TeamName(String value) { }`

RVA `0x9fe036c` → file `0x9fdc36c`

```
  009fe036c  f9000801  str x1, [x0, #0x10]
  009fe0370  d65f03c0  ret
```

### `public Int32 get_TeamNameId() { }`

RVA `0x9fe0374` → file `0x9fdc374`

```
  009fe0374  b9401800  ldr w0, [x0, #0x18]
  009fe0378  d65f03c0  ret
```

### `private Void set_TeamNameId(Int32 value) { }`

RVA `0x9fe037c` → file `0x9fdc37c`

```
  009fe037c  b9001801  str w1, [x0, #0x18]
  009fe0380  d65f03c0  ret
```

### `public RoundResultType get_FinalWinType() { }`

RVA `0x9fe0384` → file `0x9fdc384`

```
  009fe0384  b9401c00  ldr w0, [x0, #0x1c]
  009fe0388  d65f03c0  ret
```

## Gallop.WorkSingleModeScenarioURA

### `public Int32 get_VersusLevel() { }`

RVA `0x9fe6518` → file `0x9fe2518`

```
  009fe6518  d10183ff  sub sp, sp, #0x60
  009fe651c  a90457fe  stp x30, x21, [sp, #64]
  009fe6520  a9054ff4  stp x20, x19, [sp, #80]
  009fe6524  90024435  adrp x21, 0xe86a000
  009fe6528  900090f4  adrp x20, 0xb202000
  009fe652c  394b96a8  ldrb w8, [x21, #0x2e5]
  009fe6530  f9430a94  ldr x20, [x20, #0x610]
  009fe6534  aa0003f3  mov x19, x0
  009fe6538  370000c8  tbnz x8, #0, 0x9fe6550
  009fe653c  900090e0  adrp x0, 0xb202000
  009fe6540  f9430800  ldr x0, [x0, #0x610]
  009fe6544  969bfd3e  bl 0x46e5a3c
```

### `public Void ApplySingleModeURADataSet(SingleModeUraDataSet dataSet) { }`

RVA `0x9fe659c` → file `0x9fe259c`

```
  009fe659c  d10183ff  sub sp, sp, #0x60
  009fe65a0  a90457fe  stp x30, x21, [sp, #64]
  009fe65a4  a9054ff4  stp x20, x19, [sp, #80]
  009fe65a8  90024435  adrp x21, 0xe86a000
  009fe65ac  394b9aa8  ldrb w8, [x21, #0x2e6]
  009fe65b0  aa0103f4  mov x20, x1
  009fe65b4  aa0003f3  mov x19, x0
  009fe65b8  370000c8  tbnz x8, #0, 0x9fe65d0
  009fe65bc  900090e0  adrp x0, 0xb202000
  009fe65c0  f9430800  ldr x0, [x0, #0x610]
  009fe65c4  969bfd1e  bl 0x46e5a3c
  009fe65c8  52800028  movz w8, #0x1
```

### `public Void .ctor() { }`

RVA `0x9fe662c` → file `0x9fe262c`

```
  009fe662c  aa1f03e1  mov x1, xzr
  009fe6630  1745f3e1  b 0x71635b4
  009fe6634  f9400800  ldr x0, [x0, #0x10]
  009fe6638  d65f03c0  ret
```

### `private static Void .cctor() { }`

RVA `0x9fe7028` → file `0x9fe3028`

```
  009fe7028  f81e0ffe  .inst 0xf81e0ffe
  009fe702c  a9014ff4  stp x20, x19, [sp, #16]
  009fe7030  f0024413  adrp x19, 0xe86a000
  009fe7034  b0009af4  adrp x20, 0xb344000
  009fe7038  394bae68  ldrb w8, [x19, #0x2eb]
  009fe703c  f9432e94  ldr x20, [x20, #0x658]
  009fe7040  370000c8  tbnz x8, #0, 0x9fe7058
  009fe7044  b0009ae0  adrp x0, 0xb344000
  009fe7048  f9432c00  ldr x0, [x0, #0x658]
  009fe704c  969bfa7c  bl 0x46e5a3c
  009fe7050  52800028  movz w8, #0x1
  009fe7054  390bae68  strb w8, [x19, #0x2eb]
```

### `public Void .ctor() { }`

RVA `0x9fe7084` → file `0x9fe3084`

```
  009fe7084  aa1f03e1  mov x1, xzr
  009fe7088  1745f14b  b 0x71635b4
  009fe708c  f81f0ffe  .inst 0xf81f0ffe
  009fe7090  b4000081  cbz x1, 0x9fe70a0
  009fe7094  b9401420  ldr w0, [x1, #0x14]
  009fe7098  f84107fe  .inst 0xf84107fe
  009fe709c  d65f03c0  ret
```

## Gallop.WorkSingleModeScenarioVenus

### `public SingleModeVenusSpiritInfo[] get_SpiritInfoArray() { }`

RVA `0x9fe6634` → file `0x9fe2634`

```
  009fe6634  f9400800  ldr x0, [x0, #0x10]
  009fe6638  d65f03c0  ret
```

### `public SingleModeVenusActiveSpiritEffect[] get_VenusSpiritActiveEffectInfoArray() { }`

RVA `0x9fe663c` → file `0x9fe263c`

```
  009fe663c  f9400c00  ldr x0, [x0, #0x18]
  009fe6640  d65f03c0  ret
```

### `public SingleModeVenusCharaInfo[] get_VenusCharaInfoArray() { }`

RVA `0x9fe6644` → file `0x9fe2644`

```
  009fe6644  f9401000  ldr x0, [x0, #0x20]
  009fe6648  d65f03c0  ret
```

### `public SingleModeVenusCharaCommandInfo[] get_VenusCharaCommandInfoArray() { }`

RVA `0x9fe664c` → file `0x9fe264c`

```
  009fe664c  f9401400  ldr x0, [x0, #0x28]
  009fe6650  d65f03c0  ret
```

### `public SingleModeVenusRaceHistory[] get_VenusRaceHistryArray() { }`

RVA `0x9fe6654` → file `0x9fe2654`

```
  009fe6654  f9401800  ldr x0, [x0, #0x30]
  009fe6658  d65f03c0  ret
```

## Gallop.WorkTrainedCharaData

### `public List`1 get_TrialList() { }`

RVA `0xa095adc` → file `0xa091adc`

```
  00a095adc  f9401000  ldr x0, [x0, #0x20]
  00a095ae0  d65f03c0  ret
```

### `private Void set_TrialList(List`1 value) { }`

RVA `0xa095ae4` → file `0xa091ae4`

```
  00a095ae4  f9001001  str x1, [x0, #0x20]
  00a095ae8  d65f03c0  ret
```

### `public List`1 get_List() { }`

RVA `0xa095aec` → file `0xa091aec`

```
  00a095aec  f9401400  ldr x0, [x0, #0x28]
  00a095af0  d65f03c0  ret
```

### `private Void set_List(List`1 value) { }`

RVA `0xa095af4` → file `0xa091af4`

```
  00a095af4  f9001401  str x1, [x0, #0x28]
  00a095af8  d65f03c0  ret
```

### `public static Int32 get_TrainedCharaExtendSaveNum() { }`

RVA `0xa095afc` → file `0xa091afc`

```
  00a095afc  f81e0ffe  .inst 0xf81e0ffe
  00a095b00  a9014ff4  stp x20, x19, [sp, #16]
  00a095b04  b0023eb3  adrp x19, 0xe86a000
  00a095b08  b0008fb4  adrp x20, 0xb28a000
  00a095b0c  396b5268  ldrb w8, [x19, #0xad4]
  00a095b10  f9411294  ldr x20, [x20, #0x220]
  00a095b14  370000c8  tbnz x8, #0, 0xa095b2c
  00a095b18  b0008fa0  adrp x0, 0xb28a000
  00a095b1c  f9411000  ldr x0, [x0, #0x220]
  00a095b20  96993fc7  bl 0x46e5a3c
  00a095b24  52800028  movz w8, #0x1
  00a095b28  392b5268  strb w8, [x19, #0xad4]
```

## Honor

### `public Int32 get_Id() { }`

RVA `0xa049fa8` → file `0xa045fa8`

```
  00a049fa8  b9401000  ldr w0, [x0, #0x10]
  00a049fac  d65f03c0  ret
```

### `private Void set_Id(Int32 value) { }`

RVA `0xa049fb0` → file `0xa045fb0`

```
  00a049fb0  b9001001  str w1, [x0, #0x10]
  00a049fb4  d65f03c0  ret
```

### `public HonorDataStep[] get_HonorDataStepArray() { }`

RVA `0xa049fb8` → file `0xa045fb8`

```
  00a049fb8  f9400c00  ldr x0, [x0, #0x18]
  00a049fbc  d65f03c0  ret
```

### `private Void set_HonorDataStepArray(HonorDataStep[] value) { }`

RVA `0xa049fc0` → file `0xa045fc0`

```
  00a049fc0  f9000c01  str x1, [x0, #0x18]
  00a049fc4  d65f03c0  ret
```

### `public Void .ctor(HonorData data) { }`

RVA `0xa049124` → file `0xa045124`

```
  00a049124  f81e0ffe  .inst 0xf81e0ffe
  00a049128  a9014ff4  stp x20, x19, [sp, #16]
  00a04912c  aa0103f4  mov x20, x1
  00a049130  aa1f03e1  mov x1, xzr
  00a049134  aa0003f3  mov x19, x0
  00a049138  9744691f  bl 0x71635b4
  00a04913c  b4000114  cbz x20, 0xa04915c
  00a049140  b9401288  ldr w8, [x20, #0x10]
  00a049144  b9001268  str w8, [x19, #0x10]
  00a049148  f9400e88  ldr x8, [x20, #0x18]
  00a04914c  f9000e68  str x8, [x19, #0x18]
  00a049150  a9414ff4  ldp x20, x19, [sp, #16]
```

## KeyframeCamera.TargetType

### `public Void .ctor() { }`

RVA `0x7479298` → file `0x7475298`

```
  007479298  a9bf4ffe  stp x30, x19, [sp, #-16]
  00747929c  aa1f03e1  mov x1, xzr
  0074792a0  aa0003f3  mov x19, x0
  0074792a4  97f3a8c4  bl 0x71635b4
  0074792a8  52800068  movz w8, #0x3
  0074792ac  b9001268  str w8, [x19, #0x10]
  0074792b0  a8c14ffe  ldp x30, x19, [sp, #16]!
  0074792b4  d65f03c0  ret
```

### `public Void .ctor() { }`

RVA `0x74792b8` → file `0x74752b8`

```
  0074792b8  a9bf4ffe  stp x30, x19, [sp, #-16]
  0074792bc  aa1f03e1  mov x1, xzr
  0074792c0  aa0003f3  mov x19, x0
  0074792c4  97f3a8bc  bl 0x71635b4
  0074792c8  52800088  movz w8, #0x4
  0074792cc  b9001268  str w8, [x19, #0x10]
  0074792d0  a8c14ffe  ldp x30, x19, [sp, #16]!
  0074792d4  d65f03c0  ret
```

### `public Void .ctor() { }`

RVA `0x74792d8` → file `0x74752d8`

```
  0074792d8  a9bf4ffe  stp x30, x19, [sp, #-16]
  0074792dc  aa1f03e1  mov x1, xzr
  0074792e0  aa0003f3  mov x19, x0
  0074792e4  97f3a8b4  bl 0x71635b4
  0074792e8  528000a8  movz w8, #0x5
  0074792ec  b9001268  str w8, [x19, #0x10]
  0074792f0  a8c14ffe  ldp x30, x19, [sp, #16]!
  0074792f4  d65f03c0  ret
```

### `public Void .ctor() { }`

RVA `0x74792f8` → file `0x74752f8`

```
  0074792f8  a9bf4ffe  stp x30, x19, [sp, #-16]
  0074792fc  52800028  movz w8, #0x1
  007479300  4f03f600  .inst 0x4f03f600
  007479304  aa1f03e1  mov x1, xzr
  007479308  aa0003f3  mov x19, x0
  00747930c  b9003008  str w8, [x0, #0x30]
  007479310  3c838000  .inst 0x3c838000
  007479314  97f3a8a8  bl 0x71635b4
  007479318  52800788  movz w8, #0x3c
  00747931c  b9001268  str w8, [x19, #0x10]
  007479320  a8c14ffe  ldp x30, x19, [sp, #16]!
  007479324  d65f03c0  ret
```

### `public Void .ctor() { }`

RVA `0x7479328` → file `0x7475328`

```
  007479328  a9bf4ffe  stp x30, x19, [sp, #-16]
  00747932c  52800028  movz w8, #0x1
  007479330  aa1f03e1  mov x1, xzr
  007479334  aa0003f3  mov x19, x0
  007479338  b9004008  str w8, [x0, #0x40]
  00747933c  97f3a89e  bl 0x71635b4
  007479340  528007a8  movz w8, #0x3d
  007479344  b9001268  str w8, [x19, #0x10]
  007479348  a8c14ffe  ldp x30, x19, [sp, #16]!
  00747934c  d65f03c0  ret
```

## LegendRace

### `public Void .ctor(Int32 id, Int32 groupId, Int32 legendBgId, Int32 legendBgSubId, Int32 hasUniqueBgEnv, Int32 `

RVA `0x8dd8cc8` → file `0x8dd4cc8`

```
  008dd8cc8  d10383ff  sub sp, sp, #0xe0
  008dd8ccc  a9087bfd  stp x29, x30, [sp, #128]
  008dd8cd0  a9096ffc  stp x28, x27, [sp, #144]
  008dd8cd4  a90a67fa  stp x26, x25, [sp, #160]
  008dd8cd8  a90b5ff8  stp x24, x23, [sp, #176]
  008dd8cdc  a90c57f6  stp x22, x21, [sp, #192]
  008dd8ce0  a90d4ff4  stp x20, x19, [sp, #208]
  008dd8ce4  f940e3e8  ldr x8, [sp, #0x1c0]
  008dd8ce8  b941abe9  ldr w9, [sp, #0x1a8]
  008dd8cec  3dc06fe0  ldr d0, [sp, #0x1b]
  008dd8cf0  b9412bf5  ldr w21, [sp, #0x128]
  008dd8cf4  f9003fe8  str x8, [sp, #0x78]
```

### `public RaceInstance GetRaceInstance() { }`

RVA `0x8dda594` → file `0x8dd6594`

```
  008dda594  a9be57fe  stp x30, x21, [sp, #-32]
  008dda598  a9014ff4  stp x20, x19, [sp, #16]
  008dda59c  f002d414  adrp x20, 0xe85d000
  008dda5a0  b0012155  adrp x21, 0xb203000
  008dda5a4  39687e88  ldrb w8, [x20, #0xa1f]
  008dda5a8  f947dab5  ldr x21, [x21, #0xfb0]
  008dda5ac  aa0003f3  mov x19, x0
  008dda5b0  370000c8  tbnz x8, #0, 0x8dda5c8
  008dda5b4  b0012140  adrp x0, 0xb203000
  008dda5b8  f947d800  ldr x0, [x0, #0xfb0]
  008dda5bc  96e42d20  bl 0x46e5a3c
  008dda5c0  52800028  movz w8, #0x1
```

### `public Dictionary`2 get_dictionary() { }`

RVA `0x8dd7f84` → file `0x8dd3f84`

```
  008dd7f84  a9bf4ffe  stp x30, x19, [sp, #-16]
  008dd7f88  39406008  ldrb w8, [x0, #0x18]
  008dd7f8c  aa0003f3  mov x19, x0
  008dd7f90  35000068  cbnz w8, 0x8dd7f9c
  008dd7f94  aa1303e0  mov x0, x19
  008dd7f98  94000004  bl 0x8dd7fa8
  008dd7f9c  f9401660  ldr x0, [x19, #0x28]
  008dd7fa0  a8c14ffe  ldp x30, x19, [sp, #16]!
  008dd7fa4  d65f03c0  ret
```

### `public Void .ctor(MasterLegendRaceDatabase db) { }`

RVA `0x8dd8620` → file `0x8dd4620`

```
  008dd8620  a9bc67fe  stp x30, x25, [sp, #-64]
  008dd8624  a9015ff8  stp x24, x23, [sp, #16]
  008dd8628  a90257f6  stp x22, x21, [sp, #32]
  008dd862c  a9034ff4  stp x20, x19, [sp, #48]
  008dd8630  b002d439  adrp x25, 0xe85d000
  008dd8634  d0012678  adrp x24, 0xb2a6000
  008dd8638  d0012675  adrp x21, 0xb2a6000
  008dd863c  d0012677  adrp x23, 0xb2a6000
  008dd8640  d0012676  adrp x22, 0xb2a6000
  008dd8644  39683b28  ldrb w8, [x25, #0xa0e]
  008dd8648  f946f718  ldr x24, [x24, #0xde8]
  008dd864c  f946fab5  ldr x21, [x21, #0xdf0]
```

### `public LegendRace Get(Int32 id) { }`

RVA `0x8dd870c` → file `0x8dd470c`

```
  008dd870c  d100c3ff  sub sp, sp, #0x30
  008dd8710  a90157fe  stp x30, x21, [sp, #16]
  008dd8714  a9024ff4  stp x20, x19, [sp, #32]
  008dd8718  b002d435  adrp x21, 0xe85d000
  008dd871c  39683ea8  ldrb w8, [x21, #0xa0f]
  008dd8720  2a0103f3  mov w19, w1
  008dd8724  aa0003f4  mov x20, x0
  008dd8728  370002a8  tbnz x8, #0, 0x8dd877c
  008dd872c  d0012660  adrp x0, 0xb2a6000
  008dd8730  f946e800  ldr x0, [x0, #0xdd0]
  008dd8734  96e434c2  bl 0x46e5a3c
  008dd8738  d0012660  adrp x0, 0xb2a6000
```

## Live

### `public Void .ctor() { }`

RVA `0xa44425c` → file `0xa44025c`

```
  00a44425c  a9ba7bfd  stp x29, x30, [sp, #-96]
  00a444260  a9016ffc  stp x28, x27, [sp, #16]
  00a444264  a90267fa  stp x26, x25, [sp, #32]
  00a444268  a9035ff8  stp x24, x23, [sp, #48]
  00a44426c  a90457f6  stp x22, x21, [sp, #64]
  00a444270  a9054ff4  stp x20, x19, [sp, #80]
  00a444274  90022156  adrp x22, 0xe86c000
  00a444278  90007715  adrp x21, 0xb324000
  00a44427c  f0007714  adrp x20, 0xb327000
  00a444280  9000771d  adrp x29, 0xb324000
  00a444284  9000771c  adrp x28, 0xb324000
  00a444288  b000771b  adrp x27, 0xb325000
```

### `public Void .ctor() { }`

RVA `0xa4476d8` → file `0xa4436d8`

```
  00a4476d8  aa1f03e1  mov x1, xzr
  00a4476dc  17346fb6  b 0x71635b4
  00a4476e0  aa1f03e1  mov x1, xzr
  00a4476e4  17346fb4  b 0x71635b4
  00a4476e8  aa1f03e1  mov x1, xzr
  00a4476ec  17346fb2  b 0x71635b4
  00a4476f0  aa1f03e1  mov x1, xzr
  00a4476f4  17346fb0  b 0x71635b4
  00a4476f8  aa1f03e1  mov x1, xzr
  00a4476fc  17346fae  b 0x71635b4
  00a447700  f81e0ffe  .inst 0xf81e0ffe
  00a447704  a9014ff4  stp x20, x19, [sp, #16]
```

### `private static Void .cctor() { }`

RVA `0xa447700` → file `0xa443700`

```
  00a447700  f81e0ffe  .inst 0xf81e0ffe
  00a447704  a9014ff4  stp x20, x19, [sp, #16]
  00a447708  b0022134  adrp x20, 0xe86c000
  00a44770c  d00071f3  adrp x19, 0xb285000
  00a447710  397d8288  ldrb w8, [x20, #0xf60]
  00a447714  f946ee73  ldr x19, [x19, #0xdd8]
  00a447718  370000c8  tbnz x8, #0, 0xa447730
  00a44771c  d00071e0  adrp x0, 0xb285000
  00a447720  f946ec00  ldr x0, [x0, #0xdd8]
  00a447724  968a78c6  bl 0x46e5a3c
  00a447728  52800028  movz w8, #0x1
  00a44772c  393d8288  strb w8, [x20, #0xf60]
```

### `public Void .ctor() { }`

RVA `0xa4476e0` → file `0xa4436e0`

```
  00a4476e0  aa1f03e1  mov x1, xzr
  00a4476e4  17346fb4  b 0x71635b4
  00a4476e8  aa1f03e1  mov x1, xzr
  00a4476ec  17346fb2  b 0x71635b4
  00a4476f0  aa1f03e1  mov x1, xzr
  00a4476f4  17346fb0  b 0x71635b4
  00a4476f8  aa1f03e1  mov x1, xzr
  00a4476fc  17346fae  b 0x71635b4
  00a447700  f81e0ffe  .inst 0xf81e0ffe
  00a447704  a9014ff4  stp x20, x19, [sp, #16]
  00a447708  b0022134  adrp x20, 0xe86c000
  00a44770c  d00071f3  adrp x19, 0xb285000
```

### `public Void .ctor() { }`

RVA `0xa4476e8` → file `0xa4436e8`

```
  00a4476e8  aa1f03e1  mov x1, xzr
  00a4476ec  17346fb2  b 0x71635b4
  00a4476f0  aa1f03e1  mov x1, xzr
  00a4476f4  17346fb0  b 0x71635b4
  00a4476f8  aa1f03e1  mov x1, xzr
  00a4476fc  17346fae  b 0x71635b4
  00a447700  f81e0ffe  .inst 0xf81e0ffe
  00a447704  a9014ff4  stp x20, x19, [sp, #16]
  00a447708  b0022134  adrp x20, 0xe86c000
  00a44770c  d00071f3  adrp x19, 0xb285000
  00a447710  397d8288  ldrb w8, [x20, #0xf60]
  00a447714  f946ee73  ldr x19, [x19, #0xdd8]
```

## MissionViewController

### `public Void .ctor() { }`

RVA `0xa449348` → file `0xa445348`

```
  00a449348  aa1f03e1  mov x1, xzr
  00a44934c  1734689a  b 0x71635b4
  00a449350  aa1f03e1  mov x1, xzr
  00a449354  17346898  b 0x71635b4
  00a449358  aa1f03e1  mov x1, xzr
  00a44935c  17346896  b 0x71635b4
  00a449360  aa1f03e1  mov x1, xzr
  00a449364  17346894  b 0x71635b4
  00a449368  aa1f03e1  mov x1, xzr
  00a44936c  17346892  b 0x71635b4
  00a449370  aa1f03e1  mov x1, xzr
  00a449374  17346890  b 0x71635b4
```

### `private static Void .cctor() { }`

RVA `0xa44a8f0` → file `0xa4468f0`

```
  00a44a8f0  a9bd5ffe  stp x30, x23, [sp, #-48]
  00a44a8f4  a90157f6  stp x22, x21, [sp, #16]
  00a44a8f8  a9024ff4  stp x20, x19, [sp, #32]
  00a44a8fc  d0022117  adrp x23, 0xe86c000
  00a44a900  f0006d16  adrp x22, 0xb1ed000
  00a44a904  b00078b3  adrp x19, 0xb35f000
  00a44a908  90007234  adrp x20, 0xb28e000
  00a44a90c  b00078b5  adrp x21, 0xb35f000
  00a44a910  397e16e8  ldrb w8, [x23, #0xf85]
  00a44a914  f94366d6  ldr x22, [x22, #0x6c8]
  00a44a918  f9421e73  ldr x19, [x19, #0x438]
  00a44a91c  f9401694  ldr x20, [x20, #0x28]
```

### `public Void .ctor() { }`

RVA `0xa449350` → file `0xa445350`

```
  00a449350  aa1f03e1  mov x1, xzr
  00a449354  17346898  b 0x71635b4
  00a449358  aa1f03e1  mov x1, xzr
  00a44935c  17346896  b 0x71635b4
  00a449360  aa1f03e1  mov x1, xzr
  00a449364  17346894  b 0x71635b4
  00a449368  aa1f03e1  mov x1, xzr
  00a44936c  17346892  b 0x71635b4
  00a449370  aa1f03e1  mov x1, xzr
  00a449374  17346890  b 0x71635b4
  00a449378  aa1f03e1  mov x1, xzr
  00a44937c  1734688e  b 0x71635b4
```

### `private static Void .cctor() { }`

RVA `0xa44a9c0` → file `0xa4469c0`

```
  00a44a9c0  f81d0ffe  .inst 0xf81d0ffe
  00a44a9c4  a90157f6  stp x22, x21, [sp, #16]
  00a44a9c8  a9024ff4  stp x20, x19, [sp, #32]
  00a44a9cc  d0022115  adrp x21, 0xe86c000
  00a44a9d0  d0007276  adrp x22, 0xb298000
  00a44a9d4  b00078b3  adrp x19, 0xb35f000
  00a44a9d8  b0007234  adrp x20, 0xb28f000
  00a44a9dc  397e1aa8  ldrb w8, [x21, #0xf86]
  00a44a9e0  f9409ed6  ldr x22, [x22, #0x138]
  00a44a9e4  f9422673  ldr x19, [x19, #0x448]
  00a44a9e8  f9446a94  ldr x20, [x20, #0x8d0]
  00a44a9ec  37000188  tbnz x8, #0, 0xa44aa1c
```

### `public Void .ctor() { }`

RVA `0xa449358` → file `0xa445358`

```
  00a449358  aa1f03e1  mov x1, xzr
  00a44935c  17346896  b 0x71635b4
  00a449360  aa1f03e1  mov x1, xzr
  00a449364  17346894  b 0x71635b4
  00a449368  aa1f03e1  mov x1, xzr
  00a44936c  17346892  b 0x71635b4
  00a449370  aa1f03e1  mov x1, xzr
  00a449374  17346890  b 0x71635b4
  00a449378  aa1f03e1  mov x1, xzr
  00a44937c  1734688e  b 0x71635b4
  00a449380  aa1f03e1  mov x1, xzr
  00a449384  1734688c  b 0x71635b4
```

## Motivation

### `public Weather get_Weather() { }`

RVA `0x8bf0608` → file `0x8bec608`

```
  008bf0608  b9400000  ldr w0, [x0]
  008bf060c  d65f03c0  ret
```

### `public GroundCondition get_GroundCondition() { }`

RVA `0x8bf0610` → file `0x8bec610`

```
  008bf0610  b9400400  ldr w0, [x0, #0x4]
  008bf0614  d65f03c0  ret
```

### `public Void .ctor(Weather weather, GroundCondition groundCondition) { }`

RVA `0x8bf0618` → file `0x8bec618`

```
  008bf0618  29000801  stp w1, w2, [x0, #0]
  008bf061c  d65f03c0  ret
```

### `private static Void .cctor() { }`

RVA `0x8bf1a7c` → file `0x8beda7c`

```
  008bf1a7c  f81e0ffe  .inst 0xf81e0ffe
  008bf1a80  a9014ff4  stp x20, x19, [sp, #16]
  008bf1a84  f002e353  adrp x19, 0xe85c000
  008bf1a88  d0013554  adrp x20, 0xb29b000
  008bf1a8c  395ff268  ldrb w8, [x19, #0x7fc]
  008bf1a90  f9463294  ldr x20, [x20, #0xc60]
  008bf1a94  370000c8  tbnz x8, #0, 0x8bf1aac
  008bf1a98  d0013540  adrp x0, 0xb29b000
  008bf1a9c  f9463000  ldr x0, [x0, #0xc60]
  008bf1aa0  96ebcfe7  bl 0x46e5a3c
  008bf1aa4  52800028  movz w8, #0x1
  008bf1aa8  391ff268  strb w8, [x19, #0x7fc]
```

### `public Void .ctor() { }`

RVA `0x8bf1ad8` → file `0x8bedad8`

```
  008bf1ad8  aa1f03e1  mov x1, xzr
  008bf1adc  1795c6b6  b 0x71635b4
  008bf1ae0  f81f0ffe  .inst 0xf81f0ffe
  008bf1ae4  b4000081  cbz x1, 0x8bf1af4
  008bf1ae8  f9405020  ldr x0, [x1, #0xa0]
  008bf1aec  f84107fe  .inst 0xf84107fe
  008bf1af0  d65f03c0  ret
```

## Param

### `public Void .ctor(String[] TexturePathArray, ResourceHash Hash, Transform ParentTransform) { }`

RVA `0xa3b6bd8` → file `0xa3b2bd8`

```
  00a3b6bd8  f9000801  str x1, [x0, #0x10]
  00a3b6bdc  aa1f03e1  mov x1, xzr
  00a3b6be0  b9001802  str w2, [x0, #0x18]
  00a3b6be4  f9001003  str x3, [x0, #0x20]
  00a3b6be8  1736b273  b 0x71635b4
  00a3b6bec  a9be57fe  stp x30, x21, [sp, #-32]
  00a3b6bf0  a9014ff4  stp x20, x19, [sp, #16]
  00a3b6bf4  d00225b5  adrp x21, 0xe86c000
  00a3b6bf8  90007d33  adrp x19, 0xb35a000
  00a3b6bfc  d0007194  adrp x20, 0xb1e8000
  00a3b6c00  39684aa8  ldrb w8, [x21, #0xa12]
  00a3b6c04  f946ce73  ldr x19, [x19, #0xd98]
```

### `protected virtual Type get_EqualityContract() { }`

RVA `0xa3b6bec` → file `0xa3b2bec`

```
  00a3b6bec  a9be57fe  stp x30, x21, [sp, #-32]
  00a3b6bf0  a9014ff4  stp x20, x19, [sp, #16]
  00a3b6bf4  d00225b5  adrp x21, 0xe86c000
  00a3b6bf8  90007d33  adrp x19, 0xb35a000
  00a3b6bfc  d0007194  adrp x20, 0xb1e8000
  00a3b6c00  39684aa8  ldrb w8, [x21, #0xa12]
  00a3b6c04  f946ce73  ldr x19, [x19, #0xd98]
  00a3b6c08  f9406294  ldr x20, [x20, #0xc0]
  00a3b6c0c  37000128  tbnz x8, #0, 0xa3b6c30
  00a3b6c10  90007d20  adrp x0, 0xb35a000
  00a3b6c14  f946cc00  ldr x0, [x0, #0xd98]
  00a3b6c18  968cbb89  bl 0x46e5a3c
```

### `public String[] get_TexturePathArray() { }`

RVA `0xa3b6c58` → file `0xa3b2c58`

```
  00a3b6c58  f9400800  ldr x0, [x0, #0x10]
  00a3b6c5c  d65f03c0  ret
```

### `public Void set_TexturePathArray(String[] value) { }`

RVA `0xa3b6c60` → file `0xa3b2c60`

```
  00a3b6c60  f9000801  str x1, [x0, #0x10]
  00a3b6c64  d65f03c0  ret
```

### `public ResourceHash get_Hash() { }`

RVA `0xa3b6c68` → file `0xa3b2c68`

```
  00a3b6c68  b9401800  ldr w0, [x0, #0x18]
  00a3b6c6c  d65f03c0  ret
```

## SingleModeCommandInfoData

### `public ObscuredInt get_CommandType() { }`

RVA `0x9fc1ae4` → file `0x9fbdae4`

```
  009fc1ae4  b9402009  ldr w9, [x0, #0x20]
  009fc1ae8  3dc00400  ldr h0, [x0, #0x1]
  009fc1aec  b9001109  str w9, [x8, #0x10]
  009fc1af0  3d800100  str b0, [x8, #0x0]
  009fc1af4  d65f03c0  ret
```

### `public ObscuredInt get_CommandId() { }`

RVA `0x9fc1af8` → file `0x9fbdaf8`

```
  009fc1af8  b9403409  ldr w9, [x0, #0x34]
  009fc1afc  3cc24000  .inst 0x3cc24000
  009fc1b00  b9001109  str w9, [x8, #0x10]
  009fc1b04  3d800100  str b0, [x8, #0x0]
  009fc1b08  d65f03c0  ret
```

### `public ObscuredInt get_IsEnable() { }`

RVA `0x9fc1b0c` → file `0x9fbdb0c`

```
  009fc1b0c  b9404809  ldr w9, [x0, #0x48]
  009fc1b10  3cc38000  .inst 0x3cc38000
  009fc1b14  b9001109  str w9, [x8, #0x10]
  009fc1b18  3d800100  str b0, [x8, #0x0]
  009fc1b1c  d65f03c0  ret
```

### `public ObscuredInt[] get_TrainingPartnerArray() { }`

RVA `0x9fc1b20` → file `0x9fbdb20`

```
  009fc1b20  f9402800  ldr x0, [x0, #0x50]
  009fc1b24  d65f03c0  ret
```

### `public ObscuredInt[] get_TipsEventPartnerArray() { }`

RVA `0x9fc1b28` → file `0x9fbdb28`

```
  009fc1b28  f9402c00  ldr x0, [x0, #0x58]
  009fc1b2c  d65f03c0  ret
```

## SingleModeParamsIncDecInfoData

### `public ObscuredInt get_TargetType() { }`

RVA `0x9fc1f7c` → file `0x9fbdf7c`

```
  009fc1f7c  b9402009  ldr w9, [x0, #0x20]
  009fc1f80  3dc00400  ldr h0, [x0, #0x1]
  009fc1f84  b9001109  str w9, [x8, #0x10]
  009fc1f88  3d800100  str b0, [x8, #0x0]
  009fc1f8c  d65f03c0  ret
```

### `public ObscuredInt get_Value() { }`

RVA `0x9fc1f90` → file `0x9fbdf90`

```
  009fc1f90  b9403409  ldr w9, [x0, #0x34]
  009fc1f94  3cc24000  .inst 0x3cc24000
  009fc1f98  b9001109  str w9, [x8, #0x10]
  009fc1f9c  3d800100  str b0, [x8, #0x0]
  009fc1fa0  d65f03c0  ret
```

### `public Void .ctor(SingleModeParamsIncDecInfo paramsIncDecInfo) { }`

RVA `0x9fc1eb8` → file `0x9fbdeb8`

```
  009fc1eb8  d10203ff  sub sp, sp, #0x80
  009fc1ebc  a90657fe  stp x30, x21, [sp, #96]
  009fc1ec0  a9074ff4  stp x20, x19, [sp, #112]
  009fc1ec4  b0024555  adrp x21, 0xe86a000
  009fc1ec8  39449aa8  ldrb w8, [x21, #0x126]
  009fc1ecc  aa0103f4  mov x20, x1
  009fc1ed0  aa0003f3  mov x19, x0
  009fc1ed4  370000c8  tbnz x8, #0, 0x9fc1eec
  009fc1ed8  b0009200  adrp x0, 0xb202000
  009fc1edc  f9430800  ldr x0, [x0, #0x610]
  009fc1ee0  969c8ed7  bl 0x46e5a3c
  009fc1ee4  52800028  movz w8, #0x1
```

### `private static Void .cctor() { }`

RVA `0x9fc1fa4` → file `0x9fbdfa4`

```
  009fc1fa4  f81e0ffe  .inst 0xf81e0ffe
  009fc1fa8  a9014ff4  stp x20, x19, [sp, #16]
  009fc1fac  b0024553  adrp x19, 0xe86a000
  009fc1fb0  d0009c14  adrp x20, 0xb343000
  009fc1fb4  39449e68  ldrb w8, [x19, #0x127]
  009fc1fb8  f9404694  ldr x20, [x20, #0x88]
  009fc1fbc  370000c8  tbnz x8, #0, 0x9fc1fd4
  009fc1fc0  d0009c00  adrp x0, 0xb343000
  009fc1fc4  f9404400  ldr x0, [x0, #0x88]
  009fc1fc8  969c8e9d  bl 0x46e5a3c
  009fc1fcc  52800028  movz w8, #0x1
  009fc1fd0  39049e68  strb w8, [x19, #0x127]
```

### `public Void .ctor() { }`

RVA `0x9fc2000` → file `0x9fbe000`

```
  009fc2000  aa1f03e1  mov x1, xzr
  009fc2004  1746856c  b 0x71635b4
  009fc2008  a9be57fe  stp x30, x21, [sp, #-32]
  009fc200c  a9014ff4  stp x20, x19, [sp, #16]
  009fc2010  90024554  adrp x20, 0xe86a000
  009fc2014  b0009c15  adrp x21, 0xb343000
  009fc2018  3944a288  ldrb w8, [x20, #0x128]
  009fc201c  f94066b5  ldr x21, [x21, #0xc8]
  009fc2020  aa0103f3  mov x19, x1
  009fc2024  370000c8  tbnz x8, #0, 0x9fc203c
  009fc2028  b0009c00  adrp x0, 0xb343000
  009fc202c  f9406400  ldr x0, [x0, #0xc8]
```

## SingleModeUtils

### `public Void .ctor() { }`

RVA `0xa4806ec` → file `0xa47c6ec`

```
  00a4806ec  aa1f03e1  mov x1, xzr
  00a4806f0  17338bb1  b 0x71635b4
  00a4806f4  aa1f03e1  mov x1, xzr
  00a4806f8  17338baf  b 0x71635b4
  00a4806fc  aa1f03e1  mov x1, xzr
  00a480700  17338bad  b 0x71635b4
  00a480704  aa1f03e1  mov x1, xzr
  00a480708  17338bab  b 0x71635b4
  00a48070c  aa1f03e1  mov x1, xzr
  00a480710  17338ba9  b 0x71635b4
  00a480714  aa1f03e1  mov x1, xzr
  00a480718  17338ba7  b 0x71635b4
```

### `private static Void .cctor() { }`

RVA `0xa4826d4` → file `0xa47e6d4`

```
  00a4826d4  f81c0ffe  .inst 0xf81c0ffe
  00a4826d8  a9015ff8  stp x24, x23, [sp, #16]
  00a4826dc  a90257f6  stp x22, x21, [sp, #32]
  00a4826e0  a9034ff4  stp x20, x19, [sp, #48]
  00a4826e4  d0021f54  adrp x20, 0xe86c000
  00a4826e8  d0006f35  adrp x21, 0xb268000
  00a4826ec  d0006f33  adrp x19, 0xb268000
  00a4826f0  397f8288  ldrb w8, [x20, #0xfe0]
  00a4826f4  f94752b5  ldr x21, [x21, #0xea0]
  00a4826f8  f9474e73  ldr x19, [x19, #0xe98]
  00a4826fc  37000308  tbnz x8, #0, 0xa48275c
  00a482700  d0006f20  adrp x0, 0xb268000
```

### `public Void .ctor() { }`

RVA `0xa4806f4` → file `0xa47c6f4`

```
  00a4806f4  aa1f03e1  mov x1, xzr
  00a4806f8  17338baf  b 0x71635b4
  00a4806fc  aa1f03e1  mov x1, xzr
  00a480700  17338bad  b 0x71635b4
  00a480704  aa1f03e1  mov x1, xzr
  00a480708  17338bab  b 0x71635b4
  00a48070c  aa1f03e1  mov x1, xzr
  00a480710  17338ba9  b 0x71635b4
  00a480714  aa1f03e1  mov x1, xzr
  00a480718  17338ba7  b 0x71635b4
  00a48071c  aa1f03e1  mov x1, xzr
  00a480720  17338ba5  b 0x71635b4
```

### `private static Void .cctor() { }`

RVA `0xa482bbc` → file `0xa47ebbc`

```
  00a482bbc  fc1b0fea  .inst 0xfc1b0fea
  00a482bc0  6d0123e9  stp w9, w8, [sp, #8]
  00a482bc4  a9025ffe  stp x30, x23, [sp, #32]
  00a482bc8  a90357f6  stp x22, x21, [sp, #48]
  00a482bcc  a9044ff4  stp x20, x19, [sp, #64]
  00a482bd0  d0021f53  adrp x19, 0xe86c000
  00a482bd4  b00076f5  adrp x21, 0xb35f000
  00a482bd8  b00076f4  adrp x20, 0xb35f000
  00a482bdc  397f8668  ldrb w8, [x19, #0xfe1]
  00a482be0  f94476b5  ldr x21, [x21, #0x8e8]
  00a482be4  f9447a94  ldr x20, [x20, #0x8f0]
  00a482be8  370001e8  tbnz x8, #0, 0xa482c24
```

### `public Void .ctor() { }`

RVA `0xa4806fc` → file `0xa47c6fc`

```
  00a4806fc  aa1f03e1  mov x1, xzr
  00a480700  17338bad  b 0x71635b4
  00a480704  aa1f03e1  mov x1, xzr
  00a480708  17338bab  b 0x71635b4
  00a48070c  aa1f03e1  mov x1, xzr
  00a480710  17338ba9  b 0x71635b4
  00a480714  aa1f03e1  mov x1, xzr
  00a480718  17338ba7  b 0x71635b4
  00a48071c  aa1f03e1  mov x1, xzr
  00a480720  17338ba5  b 0x71635b4
  00a480724  aa1f03e1  mov x1, xzr
  00a480728  17338ba3  b 0x71635b4
```

## SingleModeWinsSaddle

### `public Void .ctor(Int32 id, Int32 priority, Int32 groupId, Int32 relationGroupId, Int32 condition, Int32 winSa`

RVA `0x9ca328c` → file `0x9c9f28c`

```
  009ca328c  d101c3ff  sub sp, sp, #0x70
  009ca3290  a9017bfd  stp x29, x30, [sp, #16]
  009ca3294  a9026ffc  stp x28, x27, [sp, #32]
  009ca3298  a90367fa  stp x26, x25, [sp, #48]
  009ca329c  a9045ff8  stp x24, x23, [sp, #64]
  009ca32a0  a90557f6  stp x22, x21, [sp, #80]
  009ca32a4  a9064ff4  stp x20, x19, [sp, #96]
  009ca32a8  b940a3e8  ldr w8, [sp, #0xa0]
  009ca32ac  b94093fd  ldr w29, [sp, #0x90]
  009ca32b0  b9408bf3  ldr w19, [sp, #0x88]
  009ca32b4  b94083fb  ldr w27, [sp, #0x80]
  009ca32b8  29011fe8  stp w8, w7, [sp, #8]
```

### `public String get_Name() { }`

RVA `0x9ca3594` → file `0x9c9f594`

```
  009ca3594  a9be57fe  stp x30, x21, [sp, #-32]
  009ca3598  a9014ff4  stp x20, x19, [sp, #16]
  009ca359c  90025e35  adrp x21, 0xe867000
  009ca35a0  9000ab14  adrp x20, 0xb203000
  009ca35a4  3970f6a8  ldrb w8, [x21, #0xc3d]
  009ca35a8  f947de94  ldr x20, [x20, #0xfb8]
  009ca35ac  aa0003f3  mov x19, x0
  009ca35b0  370000c8  tbnz x8, #0, 0x9ca35c8
  009ca35b4  9000ab00  adrp x0, 0xb203000
  009ca35b8  f947dc00  ldr x0, [x0, #0xfb8]
  009ca35bc  96a90920  bl 0x46e5a3c
  009ca35c0  52800028  movz w8, #0x1
```

### `public WinSaddleType get_Type() { }`

RVA `0x9ca35f4` → file `0x9c9f5f4`

```
  009ca35f4  f81d0ffe  .inst 0xf81d0ffe
  009ca35f8  a90157f6  stp x22, x21, [sp, #16]
  009ca35fc  a9024ff4  stp x20, x19, [sp, #32]
  009ca3600  90025e36  adrp x22, 0xe867000
  009ca3604  d000b454  adrp x20, 0xb32d000
  009ca3608  b000aa35  adrp x21, 0xb1e8000
  009ca360c  3970fac8  ldrb w8, [x22, #0xc3e]
  009ca3610  f947fe94  ldr x20, [x20, #0xff8]
  009ca3614  f94062b5  ldr x21, [x21, #0xc0]
  009ca3618  aa0003f3  mov x19, x0
  009ca361c  370001e8  tbnz x8, #0, 0x9ca3658
  009ca3620  d000aa40  adrp x0, 0xb1ed000
```

### `public Boolean IsInclude(Int32 raceInstanceId) { }`

RVA `0x9ca36f0` → file `0x9c9f6f0`

```
  009ca36f0  f81e0ffe  .inst 0xf81e0ffe
  009ca36f4  a9014ff4  stp x20, x19, [sp, #16]
  009ca36f8  2a0103f3  mov w19, w1
  009ca36fc  aa0003f4  mov x20, x0
  009ca3700  97ffffbd  bl 0x9ca35f4
  009ca3704  34000060  cbz w0, 0x9ca3710
  009ca3708  2a1f03e0  mov w0, wzr
  009ca370c  14000017  b 0x9ca3768
  009ca3710  b9402a88  ldr w8, [x20, #0x28]
  009ca3714  6b13011f  sub wzr, w8, w19
  009ca3718  54000260  b.eq 0x9ca3764
  009ca371c  b9402e88  ldr w8, [x20, #0x2c]
```

### `public Int32 GetRelationPoint() { }`

RVA `0x9ca3784` → file `0x9c9f784`

```
  009ca3784  f81f0ffe  .inst 0xf81f0ffe
  009ca3788  97ffff9b  bl 0x9ca35f4
  009ca378c  71000c1f  cmp w0, #0x3
  009ca3790  1a9f0000  csel w0, w0, wzr, eq
  009ca3794  f84107fe  .inst 0xf84107fe
  009ca3798  d65f03c0  ret
```

## SkillTips

### `public Void .ctor(SkillTips serverData) { }`

RVA `0x9fb3d6c` → file `0x9fafd6c`

```
  009fb3d6c  d10243ff  sub sp, sp, #0x90
  009fb3d70  a90757fe  stp x30, x21, [sp, #112]
  009fb3d74  a9084ff4  stp x20, x19, [sp, #128]
  009fb3d78  f00245b5  adrp x21, 0xe86a000
  009fb3d7c  39430ea8  ldrb w8, [x21, #0xc3]
  009fb3d80  aa0103f4  mov x20, x1
  009fb3d84  aa0003f3  mov x19, x0
  009fb3d88  370000c8  tbnz x8, #0, 0x9fb3da0
  009fb3d8c  f0009260  adrp x0, 0xb202000
  009fb3d90  f9430800  ldr x0, [x0, #0x610]
  009fb3d94  969cc72a  bl 0x46e5a3c
  009fb3d98  52800028  movz w8, #0x1
```

### `public ObscuredInt get_GroupId() { }`

RVA `0x9fbc3fc` → file `0x9fb83fc`

```
  009fbc3fc  b9402009  ldr w9, [x0, #0x20]
  009fbc400  3dc00400  ldr h0, [x0, #0x1]
  009fbc404  b9001109  str w9, [x8, #0x10]
  009fbc408  3d800100  str b0, [x8, #0x0]
  009fbc40c  d65f03c0  ret
```

### `private Void set_GroupId(ObscuredInt value) { }`

RVA `0x9fbc410` → file `0x9fb8410`

```
  009fbc410  b9401028  ldr w8, [x1, #0x10]
  009fbc414  3dc00020  ldr b0, [x1, #0x0]
  009fbc418  b9002008  str w8, [x0, #0x20]
  009fbc41c  3d800400  str h0, [x0, #0x1]
  009fbc420  d65f03c0  ret
```

### `public ObscuredInt get_Rarity() { }`

RVA `0x9fbc424` → file `0x9fb8424`

```
  009fbc424  b9403409  ldr w9, [x0, #0x34]
  009fbc428  3cc24000  .inst 0x3cc24000
  009fbc42c  b9001109  str w9, [x8, #0x10]
  009fbc430  3d800100  str b0, [x8, #0x0]
  009fbc434  d65f03c0  ret
```

### `private Void set_Rarity(ObscuredInt value) { }`

RVA `0x9fbc438` → file `0x9fb8438`

```
  009fbc438  b9401028  ldr w8, [x1, #0x10]
  009fbc43c  3dc00020  ldr b0, [x1, #0x0]
  009fbc440  b9003408  str w8, [x0, #0x34]
  009fbc444  3c824000  .inst 0x3c824000
  009fbc448  d65f03c0  ret
```

## Status

### `public Boolean get_IsSingleModeChara() { }`

RVA `0xa15b944` → file `0xa157944`

```
  00a15b944  3940a000  ldrb w0, [x0, #0x28]
  00a15b948  d65f03c0  ret
```

### `public Void set_IsSingleModeChara(Boolean value) { }`

RVA `0xa15b94c` → file `0xa15794c`

```
  00a15b94c  12000028  .inst 0x12000028
  00a15b950  3900a008  strb w8, [x0, #0x28]
  00a15b954  d65f03c0  ret
```

### `public Boolean get_ShowEmptyParameter() { }`

RVA `0xa15b958` → file `0xa157958`

```
  00a15b958  3940a400  ldrb w0, [x0, #0x29]
  00a15b95c  d65f03c0  ret
```

### `public Boolean get_IsHideStatusZero() { }`

RVA `0xa15b960` → file `0xa157960`

```
  00a15b960  3940a800  ldrb w0, [x0, #0x2a]
  00a15b964  d65f03c0  ret
```

### `public Void set_IsHideStatusZero(Boolean value) { }`

RVA `0xa15b968` → file `0xa157968`

```
  00a15b968  12000028  .inst 0x12000028
  00a15b96c  3900a808  strb w8, [x0, #0x2a]
  00a15b970  d65f03c0  ret
```

## StoryChoiceButton

### `public Void .ctor() { }`

RVA `0xa48a0bc` → file `0xa4860bc`

```
  00a48a0bc  aa1f03e1  mov x1, xzr
  00a48a0c0  1733653d  b 0x71635b4
  00a48a0c4  aa1f03e1  mov x1, xzr
  00a48a0c8  1733653b  b 0x71635b4
  00a48a0cc  aa1f03e1  mov x1, xzr
  00a48a0d0  17336539  b 0x71635b4
  00a48a0d4  aa1f03e1  mov x1, xzr
  00a48a0d8  17336537  b 0x71635b4
  00a48a0dc  aa1f03e1  mov x1, xzr
  00a48a0e0  17336535  b 0x71635b4
  00a48a0e4  aa1f03e1  mov x1, xzr
  00a48a0e8  17336533  b 0x71635b4
```

### `private static Void .cctor() { }`

RVA `0xa48a16c` → file `0xa48616c`

```
  00a48a16c  f81e0ffe  .inst 0xf81e0ffe
  00a48a170  a9014ff4  stp x20, x19, [sp, #16]
  00a48a174  f0021f14  adrp x20, 0xe86d000
  00a48a178  d00072f3  adrp x19, 0xb2e8000
  00a48a17c  3940a288  ldrb w8, [x20, #0x28]
  00a48a180  f947f673  ldr x19, [x19, #0xfe8]
  00a48a184  370000c8  tbnz x8, #0, 0xa48a19c
  00a48a188  d00072e0  adrp x0, 0xb2e8000
  00a48a18c  f947f400  ldr x0, [x0, #0xfe8]
  00a48a190  96896e2b  bl 0x46e5a3c
  00a48a194  52800028  movz w8, #0x1
  00a48a198  3900a288  strb w8, [x20, #0x28]
```

### `public Void .ctor() { }`

RVA `0xa48a0c4` → file `0xa4860c4`

```
  00a48a0c4  aa1f03e1  mov x1, xzr
  00a48a0c8  1733653b  b 0x71635b4
  00a48a0cc  aa1f03e1  mov x1, xzr
  00a48a0d0  17336539  b 0x71635b4
  00a48a0d4  aa1f03e1  mov x1, xzr
  00a48a0d8  17336537  b 0x71635b4
  00a48a0dc  aa1f03e1  mov x1, xzr
  00a48a0e0  17336535  b 0x71635b4
  00a48a0e4  aa1f03e1  mov x1, xzr
  00a48a0e8  17336533  b 0x71635b4
  00a48a0ec  aa1f03e1  mov x1, xzr
  00a48a0f0  17336531  b 0x71635b4
```

### `public Void .ctor() { }`

RVA `0xa48a0cc` → file `0xa4860cc`

```
  00a48a0cc  aa1f03e1  mov x1, xzr
  00a48a0d0  17336539  b 0x71635b4
  00a48a0d4  aa1f03e1  mov x1, xzr
  00a48a0d8  17336537  b 0x71635b4
  00a48a0dc  aa1f03e1  mov x1, xzr
  00a48a0e0  17336535  b 0x71635b4
  00a48a0e4  aa1f03e1  mov x1, xzr
  00a48a0e8  17336533  b 0x71635b4
  00a48a0ec  aa1f03e1  mov x1, xzr
  00a48a0f0  17336531  b 0x71635b4
  00a48a0f4  aa1f03e1  mov x1, xzr
  00a48a0f8  1733652f  b 0x71635b4
```

### `private static Void .cctor() { }`

RVA `0xa48a270` → file `0xa486270`

```
  00a48a270  f81e0ffe  .inst 0xf81e0ffe
  00a48a274  a9014ff4  stp x20, x19, [sp, #16]
  00a48a278  f0021f13  adrp x19, 0xe86d000
  00a48a27c  f00072f4  adrp x20, 0xb2e9000
  00a48a280  3940a668  ldrb w8, [x19, #0x29]
  00a48a284  f944e294  ldr x20, [x20, #0x9c0]
  00a48a288  370000c8  tbnz x8, #0, 0xa48a2a0
  00a48a28c  f00072e0  adrp x0, 0xb2e9000
  00a48a290  f944e000  ldr x0, [x0, #0x9c0]
  00a48a294  96896dea  bl 0x46e5a3c
  00a48a298  52800028  movz w8, #0x1
  00a48a29c  3900a668  strb w8, [x19, #0x29]
```

## String

### `public Void .ctor(Int32 id, Int32 category, Int32 index, String text) { }`

RVA `0x9e94e00` → file `0x9e90e00`

```
  009e94e00  a9bd5ffe  stp x30, x23, [sp, #-48]
  009e94e04  a90157f6  stp x22, x21, [sp, #16]
  009e94e08  a9024ff4  stp x20, x19, [sp, #32]
  009e94e0c  2a0103f6  mov w22, w1
  009e94e10  aa1f03e1  mov x1, xzr
  009e94e14  aa0403f3  mov x19, x4
  009e94e18  2a0303f4  mov w20, w3
  009e94e1c  2a0203f5  mov w21, w2
  009e94e20  aa0003f7  mov x23, x0
  009e94e24  974b39e4  bl 0x71635b4
  009e94e28  290256f6  stp w22, w21, [x23, #16]
  009e94e2c  b9001af4  str w20, [x23, #0x18]
```

### `public ObscuredString get_text() { }`

RVA `0x9e95584` → file `0x9e91584`

```
  009e95584  f9401000  ldr x0, [x0, #0x20]
  009e95588  d65f03c0  ret
```

### `private Void ParserHook_text(String text) { }`

RVA `0x9e954e0` → file `0x9e914e0`

```
  009e954e0  f81d0ffe  .inst 0xf81d0ffe
  009e954e4  a90157f6  stp x22, x21, [sp, #16]
  009e954e8  a9024ff4  stp x20, x19, [sp, #32]
  009e954ec  90024eb6  adrp x22, 0xe869000
  009e954f0  b0009ad5  adrp x21, 0xb1ee000
  009e954f4  39459ac8  ldrb w8, [x22, #0x166]
  009e954f8  f9422eb5  ldr x21, [x21, #0x458]
  009e954fc  aa0103f4  mov x20, x1
  009e95500  aa0003f3  mov x19, x0
  009e95504  37000128  tbnz x8, #0, 0x9e95528
  009e95508  d0009b60  adrp x0, 0xb203000
  009e9550c  f9479000  ldr x0, [x0, #0xf20]
```

### `public Void .ctor(MasterSystemDatabase db) { }`

RVA `0x9e94b98` → file `0x9e90b98`

```
  009e94b98  f81e0ffe  .inst 0xf81e0ffe
  009e94b9c  a9014ff4  stp x20, x19, [sp, #16]
  009e94ba0  aa1f03e2  mov x2, xzr
  009e94ba4  aa0103f3  mov x19, x1
  009e94ba8  aa0003f4  mov x20, x0
  009e94bac  97c455fe  bl 0x8faa3a4
  009e94bb0  f9000a93  str x19, [x20, #0x10]
  009e94bb4  a9414ff4  ldp x20, x19, [sp, #16]
  009e94bb8  f84207fe  .inst 0xf84207fe
  009e94bbc  d65f03c0  ret
```

### `public UInt64 GetKey(Int32 category, Int32 index) { }`

RVA `0x9e94bc0` → file `0x9e90bc0`

```
  009e94bc0  2a0103e0  mov w0, w1
  009e94bc4  b3607c40  .inst 0xb3607c40
  009e94bc8  d65f03c0  ret
```

## SuccessionCharaInfo

### `public ObscuredInt get_TrainedCharaId() { }`

RVA `0x9fbd50c` → file `0x9fb950c`

```
  009fbd50c  b9402009  ldr w9, [x0, #0x20]
  009fbd510  3dc00400  ldr h0, [x0, #0x1]
  009fbd514  b9001109  str w9, [x8, #0x10]
  009fbd518  3d800100  str b0, [x8, #0x0]
  009fbd51c  d65f03c0  ret
```

### `private Void set_TrainedCharaId(ObscuredInt value) { }`

RVA `0x9fbd520` → file `0x9fb9520`

```
  009fbd520  b9401028  ldr w8, [x1, #0x10]
  009fbd524  3dc00020  ldr b0, [x1, #0x0]
  009fbd528  b9002008  str w8, [x0, #0x20]
  009fbd52c  3d800400  str h0, [x0, #0x1]
  009fbd530  d65f03c0  ret
```

### `public Void ApplyTrainedCharaId(ObscuredInt trainedCharaId) { }`

RVA `0x9fb39a8` → file `0x9faf9a8`

```
  009fb39a8  b9401028  ldr w8, [x1, #0x10]
  009fb39ac  3dc00020  ldr b0, [x1, #0x0]
  009fb39b0  b9002008  str w8, [x0, #0x20]
  009fb39b4  3d800400  str h0, [x0, #0x1]
  009fb39b8  d65f03c0  ret
```

### `public Void ApplyChangedModelDressId(ObscuredInt changedModelDressId) { }`

RVA `0x9fbd534` → file `0x9fb9534`

```
  009fbd534  b9401028  ldr w8, [x1, #0x10]
  009fbd538  3dc00020  ldr b0, [x1, #0x0]
  009fbd53c  b9003408  str w8, [x0, #0x34]
  009fbd540  3c824000  .inst 0x3c824000
  009fbd544  d65f03c0  ret
```

### `public CharaDressIdSet CreateCharaDressIdSet(Boolean isApplyDressChange) { }`

RVA `0x9fbd548` → file `0x9fb9548`

```
  009fbd548  d103c3ff  sub sp, sp, #0xf0
  009fbd54c  f9005bfe  str x30, [sp, #0xb0]
  009fbd550  a90c5ff8  stp x24, x23, [sp, #192]
  009fbd554  a90d57f6  stp x22, x21, [sp, #208]
  009fbd558  a90e4ff4  stp x20, x19, [sp, #224]
  009fbd55c  b0024574  adrp x20, 0xe86a000
  009fbd560  b0009237  adrp x23, 0xb202000
  009fbd564  39439288  ldrb w8, [x20, #0xe4]
  009fbd568  f9430af7  ldr x23, [x23, #0x610]
  009fbd56c  2a0103f6  mov w22, w1
  009fbd570  aa0003f3  mov x19, x0
  009fbd574  37000128  tbnz x8, #0, 0x9fbd598
```

## System.Boolean

### `public override Int32 GetHashCode() { }`

RVA `0x709b69c` → file `0x709769c`

```
  00709b69c  39400008  ldrb w8, [x0]
  00709b6a0  7100011f  cmp w8, #0x0
  00709b6a4  1a9f07e0  csel w0, wzr, wzr, eq
  00709b6a8  d65f03c0  ret
```

### `public override String ToString() { }`

RVA `0x709b6ac` → file `0x70976ac`

```
  00709b6ac  f81d0ffe  .inst 0xf81d0ffe
  00709b6b0  a90157f6  stp x22, x21, [sp, #16]
  00709b6b4  a9024ff4  stp x20, x19, [sp, #32]
  00709b6b8  b003bdb6  adrp x22, 0xe850000
  00709b6bc  d0020bb4  adrp x20, 0xb211000
  00709b6c0  d0020bb5  adrp x21, 0xb211000
  00709b6c4  3974bec8  ldrb w8, [x22, #0xd2f]
  00709b6c8  f9430a94  ldr x20, [x20, #0x610]
  00709b6cc  f9430eb5  ldr x21, [x21, #0x618]
  00709b6d0  aa0003f3  mov x19, x0
  00709b6d4  37000128  tbnz x8, #0, 0x709b6f8
  00709b6d8  d0020ba0  adrp x0, 0xb211000
```

### `public String ToString(IFormatProvider provider) { }`

RVA `0x709b718` → file `0x7097718`

```
  00709b718  a9be57fe  stp x30, x21, [sp, #-32]
  00709b71c  a9014ff4  stp x20, x19, [sp, #16]
  00709b720  b003bdb4  adrp x20, 0xe850000
  00709b724  b0020a75  adrp x21, 0xb1e8000
  00709b728  3974c288  ldrb w8, [x20, #0xd30]
  00709b72c  f9450eb5  ldr x21, [x21, #0xa18]
  00709b730  aa0003f3  mov x19, x0
  00709b734  370000c8  tbnz x8, #0, 0x709b74c
  00709b738  b0020a60  adrp x0, 0xb1e8000
  00709b73c  f9450c00  ldr x0, [x0, #0xa18]
  00709b740  975928bf  bl 0x46e5a3c
  00709b744  52800028  movz w8, #0x1
```

### `public override Boolean Equals(Object obj) { }`

RVA `0x709b76c` → file `0x709776c`

```
  00709b76c  a9be57fe  stp x30, x21, [sp, #-32]
  00709b770  a9014ff4  stp x20, x19, [sp, #16]
  00709b774  b003bdb5  adrp x21, 0xe850000
  00709b778  3974c6a8  ldrb w8, [x21, #0xd31]
  00709b77c  aa0103f3  mov x19, x1
  00709b780  aa0003f4  mov x20, x0
  00709b784  370000c8  tbnz x8, #0, 0x709b79c
  00709b788  b0020a60  adrp x0, 0xb1e8000
  00709b78c  f9450c00  ldr x0, [x0, #0xa18]
  00709b790  975928ab  bl 0x46e5a3c
  00709b794  52800028  movz w8, #0x1
  00709b798  3934c6a8  strb w8, [x21, #0xd31]
```

### `public Boolean Equals(Boolean obj) { }`

RVA `0x709b7e4` → file `0x70977e4`

```
  00709b7e4  39400008  ldrb w8, [x0]
  00709b7e8  12000029  .inst 0x12000029
  00709b7ec  6b09011f  sub wzr, w8, w9
  00709b7f0  1a9f17e0  csel w0, wzr, wzr, ne
  00709b7f4  d65f03c0  ret
```

## System.Enum

### `private static ValuesAndNames GetCachedValuesAndNames(RuntimeType enumType, Boolean getNames) { }`

RVA `0x71539c8` → file `0x714f9c8`

```
  0071539c8  d10103ff  sub sp, sp, #0x40
  0071539cc  a9015ffe  stp x30, x23, [sp, #16]
  0071539d0  a90257f6  stp x22, x21, [sp, #32]
  0071539d4  a9034ff4  stp x20, x19, [sp, #48]
  0071539d8  d003b7f5  adrp x21, 0xe851000
  0071539dc  3951b2a8  ldrb w8, [x21, #0x46c]
  0071539e0  2a0103f4  mov w20, w1
  0071539e4  aa0003f3  mov x19, x0
  0071539e8  370001e8  tbnz x8, #0, 0x7153a24
  0071539ec  f0020600  adrp x0, 0xb216000
  0071539f0  f9445c00  ldr x0, [x0, #0x8b8]
  0071539f4  97564812  bl 0x46e5a3c
```

### `private static String InternalFormattedHexString(Object value) { }`

RVA `0x7153b44` → file `0x714fb44`

```
  007153b44  d10143ff  sub sp, sp, #0x50
  007153b48  a90357fe  stp x30, x21, [sp, #48]
  007153b4c  a9044ff4  stp x20, x19, [sp, #64]
  007153b50  d003b7f5  adrp x21, 0xe851000
  007153b54  900204b4  adrp x20, 0xb1e7000
  007153b58  3951b6a8  ldrb w8, [x21, #0x46d]
  007153b5c  f9429694  ldr x20, [x20, #0x528]
  007153b60  aa0003f3  mov x19, x0
  007153b64  37000608  tbnz x8, #0, 0x7153c24
  007153b68  b00204a0  adrp x0, 0xb1e8000
  007153b6c  f9450c00  ldr x0, [x0, #0xa18]
  007153b70  975647b3  bl 0x46e5a3c
```

### `private static String InternalFormat(RuntimeType eT, Object value) { }`

RVA `0x7153ff0` → file `0x714fff0`

```
  007153ff0  a9bd5ffe  stp x30, x23, [sp, #-48]
  007153ff4  a90157f6  stp x22, x21, [sp, #16]
  007153ff8  a9024ff4  stp x20, x19, [sp, #32]
  007153ffc  d003b7f7  adrp x23, 0xe851000
  007154000  d0020615  adrp x21, 0xb216000
  007154004  900204b6  adrp x22, 0xb1e8000
  007154008  3951bae8  ldrb w8, [x23, #0x46e]
  00715400c  f94472b5  ldr x21, [x21, #0x8e0]
  007154010  f94062d6  ldr x22, [x22, #0xc0]
  007154014  aa0103f3  mov x19, x1
  007154018  aa0003f4  mov x20, x0
  00715401c  37000188  tbnz x8, #0, 0x715404c
```

### `private static String InternalFlagsFormat(RuntimeType eT, Object value) { }`

RVA `0x71541d8` → file `0x71501d8`

```
  0071541d8  f81a0ffe  .inst 0xf81a0ffe
  0071541dc  a9016ffc  stp x28, x27, [sp, #16]
  0071541e0  a90267fa  stp x26, x25, [sp, #32]
  0071541e4  a9035ff8  stp x24, x23, [sp, #48]
  0071541e8  a90457f6  stp x22, x21, [sp, #64]
  0071541ec  a9054ff4  stp x20, x19, [sp, #80]
  0071541f0  b003b7f4  adrp x20, 0xe851000
  0071541f4  b00204d6  adrp x22, 0xb1ed000
  0071541f8  3951be88  ldrb w8, [x20, #0x46f]
  0071541fc  f9422ad6  ldr x22, [x22, #0x450]
  007154200  aa0103f3  mov x19, x1
  007154204  aa0003f5  mov x21, x0
```

### `internal static UInt64 ToUInt64(Object value) { }`

RVA `0x71543dc` → file `0x71503dc`

```
  0071543dc  a9be57fe  stp x30, x21, [sp, #-32]
  0071543e0  a9014ff4  stp x20, x19, [sp, #16]
  0071543e4  b003b7f5  adrp x21, 0xe851000
  0071543e8  f0020494  adrp x20, 0xb1e7000
  0071543ec  3951c2a8  ldrb w8, [x21, #0x470]
  0071543f0  f9429694  ldr x20, [x20, #0x528]
  0071543f4  aa0003f3  mov x19, x0
  0071543f8  37000128  tbnz x8, #0, 0x715441c
  0071543fc  f0020480  adrp x0, 0xb1e7000
  007154400  f9429400  ldr x0, [x0, #0x528]
  007154404  9756458e  bl 0x46e5a3c
  007154408  f0020480  adrp x0, 0xb1e7000
```

## System.Int32

### `public Int32 CompareTo(Object value) { }`

RVA `0x711ee8c` → file `0x711ae8c`

```
  00711ee8c  a9be57fe  stp x30, x21, [sp, #-32]
  00711ee90  a9014ff4  stp x20, x19, [sp, #16]
  00711ee94  f003b995  adrp x21, 0xe851000
  00711ee98  3948a6a8  ldrb w8, [x21, #0x229]
  00711ee9c  aa0103f4  mov x20, x1
  00711eea0  aa0003f3  mov x19, x0
  00711eea4  370000c8  tbnz x8, #0, 0x711eebc
  00711eea8  d0020660  adrp x0, 0xb1ec000
  00711eeac  f947e800  ldr x0, [x0, #0xfd0]
  00711eeb0  97571ae3  bl 0x46e5a3c
  00711eeb4  52800028  movz w8, #0x1
  00711eeb8  3908a6a8  strb w8, [x21, #0x229]
```

### `public Int32 CompareTo(Int32 value) { }`

RVA `0x711ef58` → file `0x711af58`

```
  00711ef58  b9400008  ldr w8, [x0]
  00711ef5c  6b01011f  sub wzr, w8, w1
  00711ef60  5400006a  b.ge 0x711ef6c
  00711ef64  12800000  movn w0, #0x0
  00711ef68  d65f03c0  ret
```

### `public override Boolean Equals(Object obj) { }`

RVA `0x711ef74` → file `0x711af74`

```
  00711ef74  a9be57fe  stp x30, x21, [sp, #-32]
  00711ef78  a9014ff4  stp x20, x19, [sp, #16]
  00711ef7c  f003b995  adrp x21, 0xe851000
  00711ef80  3948aaa8  ldrb w8, [x21, #0x22a]
  00711ef84  aa0103f3  mov x19, x1
  00711ef88  aa0003f4  mov x20, x0
  00711ef8c  370000c8  tbnz x8, #0, 0x711efa4
  00711ef90  d0020660  adrp x0, 0xb1ec000
  00711ef94  f947e800  ldr x0, [x0, #0xfd0]
  00711ef98  97571aa9  bl 0x46e5a3c
  00711ef9c  52800028  movz w8, #0x1
  00711efa0  3908aaa8  strb w8, [x21, #0x22a]
```

### `public Boolean Equals(Int32 obj) { }`

RVA `0x711efec` → file `0x711afec`

```
  00711efec  b9400008  ldr w8, [x0]
  00711eff0  6b01011f  sub wzr, w8, w1
  00711eff4  1a9f17e0  csel w0, wzr, wzr, ne
  00711eff8  d65f03c0  ret
```

### `public override Int32 GetHashCode() { }`

RVA `0x711effc` → file `0x711affc`

```
  00711effc  b9400000  ldr w0, [x0]
  00711f000  d65f03c0  ret
```

## System.Single

### `public static Boolean IsInfinity(Single f) { }`

RVA `0x71341fc` → file `0x71301fc`

```
  0071341fc  1e260008  .inst 0x1e260008
  007134200  12007908  .inst 0x12007908
  007134204  52aff009  movz w9, #0x7f80, lsl #16
  007134208  6b09011f  sub wzr, w8, w9
  00713420c  1a9f17e0  csel w0, wzr, wzr, ne
  007134210  d65f03c0  ret
```

### `public static Boolean IsNaN(Single f) { }`

RVA `0x7134214` → file `0x7130214`

```
  007134214  1e260008  .inst 0x1e260008
  007134218  12007908  .inst 0x12007908
  00713421c  52aff009  movz w9, #0x7f80, lsl #16
  007134220  6b09011f  sub wzr, w8, w9
  007134224  1a9f97e0  csel w0, wzr, wzr, ls
  007134228  d65f03c0  ret
```

### `public static Boolean IsNegativeInfinity(Single f) { }`

RVA `0x713422c` → file `0x713022c`

```
  00713422c  52bff008  movz w8, #0xff80, lsl #16
  007134230  1e270101  .inst 0x1e270101
  007134234  1e212000  .inst 0x1e212000
  007134238  1a9f17e0  csel w0, wzr, wzr, ne
  00713423c  d65f03c0  ret
```

### `public static Boolean IsPositiveInfinity(Single f) { }`

RVA `0x7134240` → file `0x7130240`

```
  007134240  52aff008  movz w8, #0x7f80, lsl #16
  007134244  1e270101  .inst 0x1e270101
  007134248  1e212000  .inst 0x1e212000
  00713424c  1a9f17e0  csel w0, wzr, wzr, ne
  007134250  d65f03c0  ret
```

### `public Int32 CompareTo(Object value) { }`

RVA `0x7134254` → file `0x7130254`

```
  007134254  a9be57fe  stp x30, x21, [sp, #-32]
  007134258  a9014ff4  stp x20, x19, [sp, #16]
  00713425c  b003b8f5  adrp x21, 0xe851000
  007134260  394c5ea8  ldrb w8, [x21, #0x317]
  007134264  aa0103f4  mov x20, x1
  007134268  aa0003f3  mov x19, x0
  00713426c  370000c8  tbnz x8, #0, 0x7134284
  007134270  b00205c0  adrp x0, 0xb1ed000
  007134274  f942f000  ldr x0, [x0, #0x5e0]
  007134278  9756c5f1  bl 0x46e5a3c
  00713427c  52800028  movz w8, #0x1
  007134280  390c5ea8  strb w8, [x21, #0x317]
```

## System.String

### `public Void .ctor(Int32 id, Int32 category, Int32 index, String text) { }`

RVA `0x9e94e00` → file `0x9e90e00`

```
  009e94e00  a9bd5ffe  stp x30, x23, [sp, #-48]
  009e94e04  a90157f6  stp x22, x21, [sp, #16]
  009e94e08  a9024ff4  stp x20, x19, [sp, #32]
  009e94e0c  2a0103f6  mov w22, w1
  009e94e10  aa1f03e1  mov x1, xzr
  009e94e14  aa0403f3  mov x19, x4
  009e94e18  2a0303f4  mov w20, w3
  009e94e1c  2a0203f5  mov w21, w2
  009e94e20  aa0003f7  mov x23, x0
  009e94e24  974b39e4  bl 0x71635b4
  009e94e28  290256f6  stp w22, w21, [x23, #16]
  009e94e2c  b9001af4  str w20, [x23, #0x18]
```

### `public ObscuredString get_text() { }`

RVA `0x9e95584` → file `0x9e91584`

```
  009e95584  f9401000  ldr x0, [x0, #0x20]
  009e95588  d65f03c0  ret
```

### `private Void ParserHook_text(String text) { }`

RVA `0x9e954e0` → file `0x9e914e0`

```
  009e954e0  f81d0ffe  .inst 0xf81d0ffe
  009e954e4  a90157f6  stp x22, x21, [sp, #16]
  009e954e8  a9024ff4  stp x20, x19, [sp, #32]
  009e954ec  90024eb6  adrp x22, 0xe869000
  009e954f0  b0009ad5  adrp x21, 0xb1ee000
  009e954f4  39459ac8  ldrb w8, [x22, #0x166]
  009e954f8  f9422eb5  ldr x21, [x21, #0x458]
  009e954fc  aa0103f4  mov x20, x1
  009e95500  aa0003f3  mov x19, x0
  009e95504  37000128  tbnz x8, #0, 0x9e95528
  009e95508  d0009b60  adrp x0, 0xb203000
  009e9550c  f9479000  ldr x0, [x0, #0xf20]
```

### `public Void .ctor(MasterSystemDatabase db) { }`

RVA `0x9e94b98` → file `0x9e90b98`

```
  009e94b98  f81e0ffe  .inst 0xf81e0ffe
  009e94b9c  a9014ff4  stp x20, x19, [sp, #16]
  009e94ba0  aa1f03e2  mov x2, xzr
  009e94ba4  aa0103f3  mov x19, x1
  009e94ba8  aa0003f4  mov x20, x0
  009e94bac  97c455fe  bl 0x8faa3a4
  009e94bb0  f9000a93  str x19, [x20, #0x10]
  009e94bb4  a9414ff4  ldp x20, x19, [sp, #16]
  009e94bb8  f84207fe  .inst 0xf84207fe
  009e94bbc  d65f03c0  ret
```

### `public UInt64 GetKey(Int32 category, Int32 index) { }`

RVA `0x9e94bc0` → file `0x9e90bc0`

```
  009e94bc0  2a0103e0  mov w0, w1
  009e94bc4  b3607c40  .inst 0xb3607c40
  009e94bc8  d65f03c0  ret
```

## TargetType

### `public Void .ctor() { }`

RVA `0x7479298` → file `0x7475298`

```
  007479298  a9bf4ffe  stp x30, x19, [sp, #-16]
  00747929c  aa1f03e1  mov x1, xzr
  0074792a0  aa0003f3  mov x19, x0
  0074792a4  97f3a8c4  bl 0x71635b4
  0074792a8  52800068  movz w8, #0x3
  0074792ac  b9001268  str w8, [x19, #0x10]
  0074792b0  a8c14ffe  ldp x30, x19, [sp, #16]!
  0074792b4  d65f03c0  ret
```

### `public Void .ctor() { }`

RVA `0x74792b8` → file `0x74752b8`

```
  0074792b8  a9bf4ffe  stp x30, x19, [sp, #-16]
  0074792bc  aa1f03e1  mov x1, xzr
  0074792c0  aa0003f3  mov x19, x0
  0074792c4  97f3a8bc  bl 0x71635b4
  0074792c8  52800088  movz w8, #0x4
  0074792cc  b9001268  str w8, [x19, #0x10]
  0074792d0  a8c14ffe  ldp x30, x19, [sp, #16]!
  0074792d4  d65f03c0  ret
```

### `public Void .ctor() { }`

RVA `0x74792d8` → file `0x74752d8`

```
  0074792d8  a9bf4ffe  stp x30, x19, [sp, #-16]
  0074792dc  aa1f03e1  mov x1, xzr
  0074792e0  aa0003f3  mov x19, x0
  0074792e4  97f3a8b4  bl 0x71635b4
  0074792e8  528000a8  movz w8, #0x5
  0074792ec  b9001268  str w8, [x19, #0x10]
  0074792f0  a8c14ffe  ldp x30, x19, [sp, #16]!
  0074792f4  d65f03c0  ret
```

### `public Void .ctor() { }`

RVA `0x74792f8` → file `0x74752f8`

```
  0074792f8  a9bf4ffe  stp x30, x19, [sp, #-16]
  0074792fc  52800028  movz w8, #0x1
  007479300  4f03f600  .inst 0x4f03f600
  007479304  aa1f03e1  mov x1, xzr
  007479308  aa0003f3  mov x19, x0
  00747930c  b9003008  str w8, [x0, #0x30]
  007479310  3c838000  .inst 0x3c838000
  007479314  97f3a8a8  bl 0x71635b4
  007479318  52800788  movz w8, #0x3c
  00747931c  b9001268  str w8, [x19, #0x10]
  007479320  a8c14ffe  ldp x30, x19, [sp, #16]!
  007479324  d65f03c0  ret
```

### `public Void .ctor() { }`

RVA `0x7479328` → file `0x7475328`

```
  007479328  a9bf4ffe  stp x30, x19, [sp, #-16]
  00747932c  52800028  movz w8, #0x1
  007479330  aa1f03e1  mov x1, xzr
  007479334  aa0003f3  mov x19, x0
  007479338  b9004008  str w8, [x0, #0x40]
  00747933c  97f3a89e  bl 0x71635b4
  007479340  528007a8  movz w8, #0x3d
  007479344  b9001268  str w8, [x19, #0x10]
  007479348  a8c14ffe  ldp x30, x19, [sp, #16]!
  00747934c  d65f03c0  ret
```

## Text

### `public override FormType GetFormType() { }`

RVA `0x85d2950` → file `0x85ce950`

```
  0085d2950  52800180  movz w0, #0xc
  0085d2954  d65f03c0  ret
```

### `public override ObjectParentType GetParentType() { }`

RVA `0x85d2958` → file `0x85ce958`

```
  0085d2958  52800020  movz w0, #0x1
  0085d295c  d65f03c0  ret
```

### `protected override Data CreateDialogData() { }`

RVA `0x85d2960` → file `0x85ce960`

```
  0085d2960  f81f0ffe  .inst 0xf81f0ffe
  0085d2964  aa1f03e1  mov x1, xzr
  0085d2968  94728e0d  bl 0xa27619c
  0085d296c  b4000100  cbz x0, 0x85d298c
  0085d2970  52800048  movz w8, #0x2
  0085d2974  52802029  movz w9, #0x101
  0085d2978  3903701f  strb wzr, [x0, #0xdc]
  0085d297c  b9006808  str w8, [x0, #0x68]
  0085d2980  7901bc09  strh w9, [x0, #0xde]
  0085d2984  f84107fe  .inst 0xf84107fe
  0085d2988  d65f03c0  ret
```

### `public static Void RegisterDownload(DownloadPathRegister register) { }`

RVA `0x85d2990` → file `0x85ce990`

```
  0085d2990  f81d0ffe  .inst 0xf81d0ffe
  0085d2994  a90157f6  stp x22, x21, [sp, #16]
  0085d2998  a9024ff4  stp x20, x19, [sp, #32]
  0085d299c  d0031434  adrp x20, 0xe858000
  0085d29a0  3961aa88  ldrb w8, [x20, #0x86a]
  0085d29a4  aa0003f3  mov x19, x0
  0085d29a8  370001e8  tbnz x8, #0, 0x85d29e4
  0085d29ac  90016180  adrp x0, 0xb202000
  0085d29b0  f946b400  ldr x0, [x0, #0xd68]
  0085d29b4  97044c22  bl 0x46e5a3c
  0085d29b8  b0016180  adrp x0, 0xb203000
  0085d29bc  f9441800  ldr x0, [x0, #0x830]
```

### `public static Void Open(League league, Group group, Text text, String note, Action onClose) { }`

RVA `0x85d2aa8` → file `0x85ceaa8`

```
  0085d2aa8  d10143ff  sub sp, sp, #0x50
  0085d2aac  a90167fe  stp x30, x25, [sp, #16]
  0085d2ab0  a9025ff8  stp x24, x23, [sp, #32]
  0085d2ab4  a90357f6  stp x22, x21, [sp, #48]
  0085d2ab8  a9044ff4  stp x20, x19, [sp, #64]
  0085d2abc  d0031437  adrp x23, 0xe858000
  0085d2ac0  f90007e3  str x3, [sp, #0x8]
  0085d2ac4  900164d8  adrp x24, 0xb26a000
  0085d2ac8  900164d9  adrp x25, 0xb26a000
  0085d2acc  3961aee8  ldrb w8, [x23, #0x86b]
  0085d2ad0  f9425718  ldr x24, [x24, #0x4a8]
  0085d2ad4  f9425b39  ldr x25, [x25, #0x4b0]
```

## TextCommon

### `public Boolean get_IsIgnoreParentColor() { }`

RVA `0xa25c78c` → file `0xa25878c`

```
  00a25c78c  39442000  ldrb w0, [x0, #0x108]
  00a25c790  d65f03c0  ret
```

### `public Void set_IsIgnoreParentColor(Boolean value) { }`

RVA `0xa25c794` → file `0xa258794`

```
  00a25c794  f81f0ffe  .inst 0xf81f0ffe
  00a25c798  39442009  ldrb w9, [x0, #0x108]
  00a25c79c  12000028  .inst 0x12000028
  00a25c7a0  6b08013f  sub wzr, w9, w8
  00a25c7a4  54000061  b.ne 0xa25c7b0
  00a25c7a8  f84107fe  .inst 0xf84107fe
  00a25c7ac  d65f03c0  ret
```

### `public Color get_recieveColor() { }`

RVA `0xa25c7c8` → file `0xa2587c8`

```
  00a25c7c8  bd410c00  ldr d0, [x0, #0x43]
  00a25c7cc  bd411001  ldr b1, [x0, #0x44]
  00a25c7d0  bd411402  ldr h2, [x0, #0x45]
  00a25c7d4  bd411803  ldr s3, [x0, #0x46]
  00a25c7d8  d65f03c0  ret
```

### `public Void set_recieveColor(Color value) { }`

RVA `0xa25c7dc` → file `0xa2587dc`

```
  00a25c7dc  bd010c00  str d0, [x0, #0x43]
  00a25c7e0  bd011001  str b1, [x0, #0x44]
  00a25c7e4  bd011402  str h2, [x0, #0x45]
  00a25c7e8  bd011803  str s3, [x0, #0x46]
  00a25c7ec  d65f03c0  ret
```

### `private Color get__recieveColorOld() { }`

RVA `0xa25c7f0` → file `0xa2587f0`

```
  00a25c7f0  bd411c00  ldr d0, [x0, #0x47]
  00a25c7f4  bd412001  ldr b1, [x0, #0x48]
  00a25c7f8  bd412402  ldr h2, [x0, #0x49]
  00a25c7fc  bd412803  ldr s3, [x0, #0x4a]
  00a25c800  d65f03c0  ret
```

## TrainedCharaData

### `public Int32 get_Id() { }`

RVA `0xa0945b0` → file `0xa0905b0`

```
  00a0945b0  d10183ff  sub sp, sp, #0x60
  00a0945b4  a90457fe  stp x30, x21, [sp, #64]
  00a0945b8  a9054ff4  stp x20, x19, [sp, #80]
  00a0945bc  d0023eb5  adrp x21, 0xe86a000
  00a0945c0  d0008b74  adrp x20, 0xb202000
  00a0945c4  396b9ea8  ldrb w8, [x21, #0xae7]
  00a0945c8  f9430a94  ldr x20, [x20, #0x610]
  00a0945cc  aa0003f3  mov x19, x0
  00a0945d0  370000c8  tbnz x8, #0, 0xa0945e8
  00a0945d4  d0008b60  adrp x0, 0xb202000
  00a0945d8  f9430800  ldr x0, [x0, #0x610]
  00a0945dc  96994518  bl 0x46e5a3c
```

### `public Boolean get_IsSaved() { }`

RVA `0xa096230` → file `0xa092230`

```
  00a096230  a9be57fe  stp x30, x21, [sp, #-32]
  00a096234  a9014ff4  stp x20, x19, [sp, #16]
  00a096238  90023eb5  adrp x21, 0xe86a000
  00a09623c  90008b74  adrp x20, 0xb202000
  00a096240  396ba2a8  ldrb w8, [x21, #0xae8]
  00a096244  f942fe94  ldr x20, [x20, #0x5f8]
  00a096248  aa0003f3  mov x19, x0
  00a09624c  370000c8  tbnz x8, #0, 0xa096264
  00a096250  90008b60  adrp x0, 0xb202000
  00a096254  f942fc00  ldr x0, [x0, #0x5f8]
  00a096258  96993df9  bl 0x46e5a3c
  00a09625c  52800028  movz w8, #0x1
```

### `public Int64 get_ViewerId() { }`

RVA `0xa0970ec` → file `0xa0930ec`

```
  00a0970ec  d10203ff  sub sp, sp, #0x80
  00a0970f0  a90657fe  stp x30, x21, [sp, #96]
  00a0970f4  a9074ff4  stp x20, x19, [sp, #112]
  00a0970f8  f0023e95  adrp x21, 0xe86a000
  00a0970fc  f0008b54  adrp x20, 0xb202000
  00a097100  396ba6a8  ldrb w8, [x21, #0xae9]
  00a097104  f9430e94  ldr x20, [x20, #0x618]
  00a097108  aa0003f3  mov x19, x0
  00a09710c  370000c8  tbnz x8, #0, 0xa097124
  00a097110  f0008b40  adrp x0, 0xb202000
  00a097114  f9430c00  ldr x0, [x0, #0x618]
  00a097118  96993a49  bl 0x46e5a3c
```

### `public ObscuredLong get_OwnerViewerId() { }`

RVA `0xa097170` → file `0xa093170`

```
  00a097170  f9403c09  ldr x9, [x0, #0x78]
  00a097174  3cc68000  .inst 0x3cc68000
  00a097178  3cc58001  .inst 0x3cc58001
  00a09717c  f9001109  str x9, [x8, #0x20]
  00a097180  ad000101  stp x1, x0, [x8, #0]
  00a097184  d65f03c0  ret
```

### `public ObscuredInt get_OwnerTrainedCharaId() { }`

RVA `0xa097188` → file `0xa093188`

```
  00a097188  b9409009  ldr w9, [x0, #0x90]
  00a09718c  3dc02000  ldr b0, [x0, #0x8]
  00a097190  b9001109  str w9, [x8, #0x10]
  00a097194  3d800100  str b0, [x8, #0x0]
  00a097198  d65f03c0  ret
```

## Unity.Burst.CompilerServices.Hint

### `public static Boolean Likely(Boolean condition) { }`

RVA `0xa5660c4` → file `0xa5620c4`

```
  00a5660c4  12000000  .inst 0x12000000
  00a5660c8  d65f03c0  ret
```

### `public static Boolean Unlikely(Boolean condition) { }`

RVA `0xa5660cc` → file `0xa5620cc`

```
  00a5660cc  12000000  .inst 0x12000000
  00a5660d0  d65f03c0  ret
```

### `public static Void Assume(Boolean condition) { }`

RVA `0xa5660d4` → file `0xa5620d4`

```
  00a5660d4  d65f03c0  ret
```

### `public Void .ctor(Int32 warning) { }`

RVA `0xa5660d8` → file `0xa5620d8`

```
  00a5660d8  aa1f03e1  mov x1, xzr
  00a5660dc  172f9148  b 0x714a5fc
  00a5660e0  aa1f03e1  mov x1, xzr
  00a5660e4  172f9146  b 0x714a5fc
  00a5660e8  f81e0ffe  .inst 0xf81e0ffe
  00a5660ec  a9014ff4  stp x20, x19, [sp, #16]
  00a5660f0  f0021834  adrp x20, 0xe86d000
  00a5660f4  900064f3  adrp x19, 0xb202000
  00a5660f8  39677688  ldrb w8, [x20, #0x9dd]
  00a5660fc  f9470673  ldr x19, [x19, #0xe08]
  00a566100  37000128  tbnz x8, #0, 0xa566124
  00a566104  900064e0  adrp x0, 0xb202000
```

### `public Void .ctor() { }`

RVA `0xa5660e0` → file `0xa5620e0`

```
  00a5660e0  aa1f03e1  mov x1, xzr
  00a5660e4  172f9146  b 0x714a5fc
  00a5660e8  f81e0ffe  .inst 0xf81e0ffe
  00a5660ec  a9014ff4  stp x20, x19, [sp, #16]
  00a5660f0  f0021834  adrp x20, 0xe86d000
  00a5660f4  900064f3  adrp x19, 0xb202000
  00a5660f8  39677688  ldrb w8, [x20, #0x9dd]
  00a5660fc  f9470673  ldr x19, [x19, #0xe08]
  00a566100  37000128  tbnz x8, #0, 0xa566124
  00a566104  900064e0  adrp x0, 0xb202000
  00a566108  f9470400  ldr x0, [x0, #0xe08]
  00a56610c  9685fe4c  bl 0x46e5a3c
```

## UnityEngine.Application

### `public static Void Quit(Int32 exitCode) { }`

RVA `0xa8cf454` → file `0xa8cb454`

```
  00a8cf454  f81e0ffe  .inst 0xf81e0ffe
  00a8cf458  a9014ff4  stp x20, x19, [sp, #16]
  00a8cf45c  b001fd14  adrp x20, 0xe870000
  00a8cf460  f9407a81  ldr x1, [x20, #0xf0]
  00a8cf464  2a0003f3  mov w19, w0
  00a8cf468  b50000c1  cbnz x1, 0xa8cf480
  00a8cf46c  f0fbc640  adrp x0, 0x219a000
  00a8cf470  91374400  add x0, x0, #0xdd1
  00a8cf474  96785963  bl 0x46e5a00
  00a8cf478  aa0003e1  mov x1, x0
  00a8cf47c  f9007a80  str x0, [x20, #0xf0]
  00a8cf480  2a1303e0  mov w0, w19
```

### `public static Void Quit() { }`

RVA `0xa8cf490` → file `0xa8cb490`

```
  00a8cf490  f81e0ffe  .inst 0xf81e0ffe
  00a8cf494  a9014ff4  stp x20, x19, [sp, #16]
  00a8cf498  b001fd13  adrp x19, 0xe870000
  00a8cf49c  f0004934  adrp x20, 0xb1f6000
  00a8cf4a0  3943e268  ldrb w8, [x19, #0xf8]
  00a8cf4a4  f947f694  ldr x20, [x20, #0xfe8]
  00a8cf4a8  370000c8  tbnz x8, #0, 0xa8cf4c0
  00a8cf4ac  f0004920  adrp x0, 0xb1f6000
  00a8cf4b0  f947f400  ldr x0, [x0, #0xfe8]
  00a8cf4b4  96785962  bl 0x46e5a3c
  00a8cf4b8  52800028  movz w8, #0x1
  00a8cf4bc  3903e268  strb w8, [x19, #0xf8]
```

### `public static Boolean get_isPlaying() { }`

RVA `0xa8cf500` → file `0xa8cb500`

```
  00a8cf500  a9bf4ffe  stp x30, x19, [sp, #-16]
  00a8cf504  b001fd13  adrp x19, 0xe870000
  00a8cf508  f9408260  ldr x0, [x19, #0x100]
  00a8cf50c  b50000a0  cbnz x0, 0xa8cf520
  00a8cf510  d0fbc800  adrp x0, 0x21d1000
  00a8cf514  91383000  add x0, x0, #0xe0c
  00a8cf518  9678593a  bl 0x46e5a00
  00a8cf51c  f9008260  str x0, [x19, #0x100]
  00a8cf520  a8c14ffe  ldp x30, x19, [sp, #16]!
  00a8cf524  d61f0000  br x0
  00a8cf528  a9bf4ffe  stp x30, x19, [sp, #-16]
  00a8cf52c  b001fd13  adrp x19, 0xe870000
```

### `public static Boolean get_isFocused() { }`

RVA `0xa8cf528` → file `0xa8cb528`

```
  00a8cf528  a9bf4ffe  stp x30, x19, [sp, #-16]
  00a8cf52c  b001fd13  adrp x19, 0xe870000
  00a8cf530  f9408660  ldr x0, [x19, #0x108]
  00a8cf534  b50000a0  cbnz x0, 0xa8cf548
  00a8cf538  d0fbc7e0  adrp x0, 0x21cd000
  00a8cf53c  912af400  add x0, x0, #0xabd
  00a8cf540  96785930  bl 0x46e5a00
  00a8cf544  f9008660  str x0, [x19, #0x108]
  00a8cf548  a8c14ffe  ldp x30, x19, [sp, #16]!
  00a8cf54c  d61f0000  br x0
  00a8cf550  a9bf4ffe  stp x30, x19, [sp, #-16]
  00a8cf554  b001fd13  adrp x19, 0xe870000
```

### `public static Boolean get_runInBackground() { }`

RVA `0xa8cf550` → file `0xa8cb550`

```
  00a8cf550  a9bf4ffe  stp x30, x19, [sp, #-16]
  00a8cf554  b001fd13  adrp x19, 0xe870000
  00a8cf558  f9408a60  ldr x0, [x19, #0x110]
  00a8cf55c  b50000a0  cbnz x0, 0xa8cf570
  00a8cf560  f0fbc760  adrp x0, 0x21be000
  00a8cf564  91095c00  add x0, x0, #0x257
  00a8cf568  96785926  bl 0x46e5a00
  00a8cf56c  f9008a60  str x0, [x19, #0x110]
  00a8cf570  a8c14ffe  ldp x30, x19, [sp, #16]!
  00a8cf574  d61f0000  br x0
  00a8cf578  a9bf4ffe  stp x30, x19, [sp, #-16]
  00a8cf57c  b001fd13  adrp x19, 0xe870000
```

## UnityEngine.Bindings.TargetType

### `public Void .ctor() { }`

RVA `0x7479298` → file `0x7475298`

```
  007479298  a9bf4ffe  stp x30, x19, [sp, #-16]
  00747929c  aa1f03e1  mov x1, xzr
  0074792a0  aa0003f3  mov x19, x0
  0074792a4  97f3a8c4  bl 0x71635b4
  0074792a8  52800068  movz w8, #0x3
  0074792ac  b9001268  str w8, [x19, #0x10]
  0074792b0  a8c14ffe  ldp x30, x19, [sp, #16]!
  0074792b4  d65f03c0  ret
```

### `public Void .ctor() { }`

RVA `0x74792b8` → file `0x74752b8`

```
  0074792b8  a9bf4ffe  stp x30, x19, [sp, #-16]
  0074792bc  aa1f03e1  mov x1, xzr
  0074792c0  aa0003f3  mov x19, x0
  0074792c4  97f3a8bc  bl 0x71635b4
  0074792c8  52800088  movz w8, #0x4
  0074792cc  b9001268  str w8, [x19, #0x10]
  0074792d0  a8c14ffe  ldp x30, x19, [sp, #16]!
  0074792d4  d65f03c0  ret
```

### `public Void .ctor() { }`

RVA `0x74792d8` → file `0x74752d8`

```
  0074792d8  a9bf4ffe  stp x30, x19, [sp, #-16]
  0074792dc  aa1f03e1  mov x1, xzr
  0074792e0  aa0003f3  mov x19, x0
  0074792e4  97f3a8b4  bl 0x71635b4
  0074792e8  528000a8  movz w8, #0x5
  0074792ec  b9001268  str w8, [x19, #0x10]
  0074792f0  a8c14ffe  ldp x30, x19, [sp, #16]!
  0074792f4  d65f03c0  ret
```

### `public Void .ctor() { }`

RVA `0x74792f8` → file `0x74752f8`

```
  0074792f8  a9bf4ffe  stp x30, x19, [sp, #-16]
  0074792fc  52800028  movz w8, #0x1
  007479300  4f03f600  .inst 0x4f03f600
  007479304  aa1f03e1  mov x1, xzr
  007479308  aa0003f3  mov x19, x0
  00747930c  b9003008  str w8, [x0, #0x30]
  007479310  3c838000  .inst 0x3c838000
  007479314  97f3a8a8  bl 0x71635b4
  007479318  52800788  movz w8, #0x3c
  00747931c  b9001268  str w8, [x19, #0x10]
  007479320  a8c14ffe  ldp x30, x19, [sp, #16]!
  007479324  d65f03c0  ret
```

### `public Void .ctor() { }`

RVA `0x7479328` → file `0x7475328`

```
  007479328  a9bf4ffe  stp x30, x19, [sp, #-16]
  00747932c  52800028  movz w8, #0x1
  007479330  aa1f03e1  mov x1, xzr
  007479334  aa0003f3  mov x19, x0
  007479338  b9004008  str w8, [x0, #0x40]
  00747933c  97f3a89e  bl 0x71635b4
  007479340  528007a8  movz w8, #0x3d
  007479344  b9001268  str w8, [x19, #0x10]
  007479348  a8c14ffe  ldp x30, x19, [sp, #16]!
  00747934c  d65f03c0  ret
```

## UnityEngine.Networking.UnityWebRequest

### `private static String GetWebErrorString(UnityWebRequestError err) { }`

RVA `0xab316d0` → file `0xab2d6d0`

```
  00ab316d0  f81e0ffe  .inst 0xf81e0ffe
  00ab316d4  a9014ff4  stp x20, x19, [sp, #16]
  00ab316d8  9001ea34  adrp x20, 0xe875000
  00ab316dc  f9423681  ldr x1, [x20, #0x468]
  00ab316e0  2a0003f3  mov w19, w0
  00ab316e4  b50000c1  cbnz x1, 0xab316fc
  00ab316e8  90fbb3c0  adrp x0, 0x21a9000
  00ab316ec  911cdc00  add x0, x0, #0x737
  00ab316f0  966ed0c4  bl 0x46e5a00
  00ab316f4  aa0003e1  mov x1, x0
  00ab316f8  f9023680  str x0, [x20, #0x468]
  00ab316fc  2a1303e0  mov w0, w19
```

### `internal static String GetHTTPStatusString(Int64 responseCode) { }`

RVA `0xab3170c` → file `0xab2d70c`

```
  00ab3170c  f81e0ffe  .inst 0xf81e0ffe
  00ab31710  a9014ff4  stp x20, x19, [sp, #16]
  00ab31714  9001ea34  adrp x20, 0xe875000
  00ab31718  f9423a81  ldr x1, [x20, #0x470]
  00ab3171c  aa0003f3  mov x19, x0
  00ab31720  b50000c1  cbnz x1, 0xab31738
  00ab31724  90fbb460  adrp x0, 0x21bd000
  00ab31728  910edc00  add x0, x0, #0x3b7
  00ab3172c  966ed0b5  bl 0x46e5a00
  00ab31730  aa0003e1  mov x1, x0
  00ab31734  f9023a80  str x0, [x20, #0x470]
  00ab31738  aa1303e0  mov x0, x19
```

### `public Boolean get_disposeCertificateHandlerOnDispose() { }`

RVA `0xab31748` → file `0xab2d748`

```
  00ab31748  3940e000  ldrb w0, [x0, #0x38]
  00ab3174c  d65f03c0  ret
```

### `public Void set_disposeCertificateHandlerOnDispose(Boolean value) { }`

RVA `0xab31750` → file `0xab2d750`

```
  00ab31750  12000028  .inst 0x12000028
  00ab31754  3900e008  strb w8, [x0, #0x38]
  00ab31758  d65f03c0  ret
```

### `public Boolean get_disposeDownloadHandlerOnDispose() { }`

RVA `0xab3175c` → file `0xab2d75c`

```
  00ab3175c  3940e400  ldrb w0, [x0, #0x39]
  00ab31760  d65f03c0  ret
```

## UnityEngine.QualitySettings

### `internal static Void OnActiveQualityLevelChanged(Int32 previousQualityLevel, Int32 currentQualityLevel) { }`

RVA `0xa8e0884` → file `0xa8dc884`

```
  00a8e0884  f81d0ffe  .inst 0xf81d0ffe
  00a8e0888  a90157f6  stp x22, x21, [sp, #16]
  00a8e088c  a9024ff4  stp x20, x19, [sp, #32]
  00a8e0890  9001fc95  adrp x21, 0xe870000
  00a8e0894  900054d6  adrp x22, 0xb378000
  00a8e0898  39656aa8  ldrb w8, [x21, #0x95a]
  00a8e089c  f9430ad6  ldr x22, [x22, #0x610]
  00a8e08a0  2a0103f3  mov w19, w1
  00a8e08a4  2a0003f4  mov w20, w0
  00a8e08a8  370000c8  tbnz x8, #0, 0xa8e08c0
  00a8e08ac  900054c0  adrp x0, 0xb378000
  00a8e08b0  f9430800  ldr x0, [x0, #0x610]
```

### `public static Int32 get_pixelLightCount() { }`

RVA `0xa8e0904` → file `0xa8dc904`

```
  00a8e0904  a9bf4ffe  stp x30, x19, [sp, #-16]
  00a8e0908  9001fc93  adrp x19, 0xe870000
  00a8e090c  f944b260  ldr x0, [x19, #0x960]
  00a8e0910  b50000a0  cbnz x0, 0xa8e0924
  00a8e0914  f0fbc740  adrp x0, 0x21cb000
  00a8e0918  91375c00  add x0, x0, #0xdd7
  00a8e091c  96781439  bl 0x46e5a00
  00a8e0920  f904b260  str x0, [x19, #0x960]
  00a8e0924  a8c14ffe  ldp x30, x19, [sp, #16]!
  00a8e0928  d61f0000  br x0
  00a8e092c  f81e0ffe  .inst 0xf81e0ffe
  00a8e0930  a9014ff4  stp x20, x19, [sp, #16]
```

### `public static Void set_pixelLightCount(Int32 value) { }`

RVA `0xa8e092c` → file `0xa8dc92c`

```
  00a8e092c  f81e0ffe  .inst 0xf81e0ffe
  00a8e0930  a9014ff4  stp x20, x19, [sp, #16]
  00a8e0934  9001fc94  adrp x20, 0xe870000
  00a8e0938  f944b681  ldr x1, [x20, #0x968]
  00a8e093c  2a0003f3  mov w19, w0
  00a8e0940  b50000c1  cbnz x1, 0xa8e0958
  00a8e0944  d0fbc6e0  adrp x0, 0x21be000
  00a8e0948  9111b000  add x0, x0, #0x46c
  00a8e094c  9678142d  bl 0x46e5a00
  00a8e0950  aa0003e1  mov x1, x0
  00a8e0954  f904b680  str x0, [x20, #0x968]
  00a8e0958  2a1303e0  mov w0, w19
```

### `public static Void set_shadowDistance(Single value) { }`

RVA `0xa8e0968` → file `0xa8dc968`

```
  00a8e0968  fc1e0fe8  .inst 0xfc1e0fe8
  00a8e096c  a9014ffe  stp x30, x19, [sp, #16]
  00a8e0970  9001fc93  adrp x19, 0xe870000
  00a8e0974  f944ba60  ldr x0, [x19, #0x970]
  00a8e0978  4ea01c08  .inst 0x4ea01c08
  00a8e097c  b50000a0  cbnz x0, 0xa8e0990
  00a8e0980  90fbc640  adrp x0, 0x21a8000
  00a8e0984  910e8400  add x0, x0, #0x3a1
  00a8e0988  9678141e  bl 0x46e5a00
  00a8e098c  f904ba60  str x0, [x19, #0x970]
  00a8e0990  a9414ffe  ldp x30, x19, [sp, #16]
  00a8e0994  4ea81d00  .inst 0x4ea81d00
```

### `public static ShadowResolution get_shadowResolution() { }`

RVA `0xa8e09a0` → file `0xa8dc9a0`

```
  00a8e09a0  a9bf4ffe  stp x30, x19, [sp, #-16]
  00a8e09a4  9001fc93  adrp x19, 0xe870000
  00a8e09a8  f944be60  ldr x0, [x19, #0x978]
  00a8e09ac  b50000a0  cbnz x0, 0xa8e09c0
  00a8e09b0  d0fbc620  adrp x0, 0x21a6000
  00a8e09b4  91320000  add x0, x0, #0xc80
  00a8e09b8  96781412  bl 0x46e5a00
  00a8e09bc  f904be60  str x0, [x19, #0x978]
  00a8e09c0  a8c14ffe  ldp x30, x19, [sp, #16]!
  00a8e09c4  d61f0000  br x0
  00a8e09c8  a9bf4ffe  stp x30, x19, [sp, #-16]
  00a8e09cc  9001fc93  adrp x19, 0xe870000
```

## UnityEngine.UI.Selectable

### `public static Selectable[] get_allSelectablesArray() { }`

RVA `0xab1384c` → file `0xab0f84c`

```
  00ab1384c  f81e0ffe  .inst 0xf81e0ffe
  00ab13850  a9014ff4  stp x20, x19, [sp, #16]
  00ab13854  d001eb14  adrp x20, 0xe875000
  00ab13858  900041f3  adrp x19, 0xb34f000
  00ab1385c  394b5688  ldrb w8, [x20, #0x2d5]
  00ab13860  f9440273  ldr x19, [x19, #0x800]
  00ab13864  37000128  tbnz x8, #0, 0xab13888
  00ab13868  b0004380  adrp x0, 0xb384000
  00ab1386c  f9479800  ldr x0, [x0, #0xf30]
  00ab13870  966f4873  bl 0x46e5a3c
  00ab13874  900041e0  adrp x0, 0xb34f000
  00ab13878  f9440000  ldr x0, [x0, #0x800]
```

### `public static Int32 get_allSelectableCount() { }`

RVA `0xab138e8` → file `0xab0f8e8`

```
  00ab138e8  f81e0ffe  .inst 0xf81e0ffe
  00ab138ec  a9014ff4  stp x20, x19, [sp, #16]
  00ab138f0  d001eb14  adrp x20, 0xe875000
  00ab138f4  900041f3  adrp x19, 0xb34f000
  00ab138f8  394b5a88  ldrb w8, [x20, #0x2d6]
  00ab138fc  f9440273  ldr x19, [x19, #0x800]
  00ab13900  370000c8  tbnz x8, #0, 0xab13918
  00ab13904  900041e0  adrp x0, 0xb34f000
  00ab13908  f9440000  ldr x0, [x0, #0x800]
  00ab1390c  966f484c  bl 0x46e5a3c
  00ab13910  52800028  movz w8, #0x1
  00ab13914  390b5a88  strb w8, [x20, #0x2d6]
```

### `public static List`1 get_allSelectables() { }`

RVA `0xab13940` → file `0xab0f940`

```
  00ab13940  f81e0ffe  .inst 0xf81e0ffe
  00ab13944  a9014ff4  stp x20, x19, [sp, #16]
  00ab13948  d001eb14  adrp x20, 0xe875000
  00ab1394c  900041f3  adrp x19, 0xb34f000
  00ab13950  394b5e88  ldrb w8, [x20, #0x2d7]
  00ab13954  f9440273  ldr x19, [x19, #0x800]
  00ab13958  37000188  tbnz x8, #0, 0xab13988
  00ab1395c  b0004380  adrp x0, 0xb384000
  00ab13960  f947b000  ldr x0, [x0, #0xf60]
  00ab13964  966f4836  bl 0x46e5a3c
  00ab13968  b0004380  adrp x0, 0xb384000
  00ab1396c  f947b400  ldr x0, [x0, #0xf68]
```

### `public static Int32 AllSelectablesNoAlloc(Selectable[] selectables) { }`

RVA `0xab139dc` → file `0xab0f9dc`

```
  00ab139dc  a9be57fe  stp x30, x21, [sp, #-32]
  00ab139e0  a9014ff4  stp x20, x19, [sp, #16]
  00ab139e4  d001eb14  adrp x20, 0xe875000
  00ab139e8  394b6288  ldrb w8, [x20, #0x2d8]
  00ab139ec  aa0003f3  mov x19, x0
  00ab139f0  370000c8  tbnz x8, #0, 0xab13a08
  00ab139f4  900041e0  adrp x0, 0xb34f000
  00ab139f8  f9440000  ldr x0, [x0, #0x800]
  00ab139fc  966f4810  bl 0x46e5a3c
  00ab13a00  52800028  movz w8, #0x1
  00ab13a04  390b6288  strb w8, [x20, #0x2d8]
  00ab13a08  b4000473  cbz x19, 0xab13a94
```

### `public Navigation get_navigation() { }`

RVA `0xab13a98` → file `0xab0fa98`

```
  00ab13a98  f9402409  ldr x9, [x0, #0x48]
  00ab13a9c  3cc38000  .inst 0x3cc38000
  00ab13aa0  3cc28001  .inst 0x3cc28001
  00ab13aa4  f9001109  str x9, [x8, #0x20]
  00ab13aa8  ad000101  stp x1, x0, [x8, #0]
  00ab13aac  d65f03c0  ret
```

## UnityEngine.UI.Text

### `public override FormType GetFormType() { }`

RVA `0x85d2950` → file `0x85ce950`

```
  0085d2950  52800180  movz w0, #0xc
  0085d2954  d65f03c0  ret
```

### `public override ObjectParentType GetParentType() { }`

RVA `0x85d2958` → file `0x85ce958`

```
  0085d2958  52800020  movz w0, #0x1
  0085d295c  d65f03c0  ret
```

### `protected override Data CreateDialogData() { }`

RVA `0x85d2960` → file `0x85ce960`

```
  0085d2960  f81f0ffe  .inst 0xf81f0ffe
  0085d2964  aa1f03e1  mov x1, xzr
  0085d2968  94728e0d  bl 0xa27619c
  0085d296c  b4000100  cbz x0, 0x85d298c
  0085d2970  52800048  movz w8, #0x2
  0085d2974  52802029  movz w9, #0x101
  0085d2978  3903701f  strb wzr, [x0, #0xdc]
  0085d297c  b9006808  str w8, [x0, #0x68]
  0085d2980  7901bc09  strh w9, [x0, #0xde]
  0085d2984  f84107fe  .inst 0xf84107fe
  0085d2988  d65f03c0  ret
```

### `public static Void RegisterDownload(DownloadPathRegister register) { }`

RVA `0x85d2990` → file `0x85ce990`

```
  0085d2990  f81d0ffe  .inst 0xf81d0ffe
  0085d2994  a90157f6  stp x22, x21, [sp, #16]
  0085d2998  a9024ff4  stp x20, x19, [sp, #32]
  0085d299c  d0031434  adrp x20, 0xe858000
  0085d29a0  3961aa88  ldrb w8, [x20, #0x86a]
  0085d29a4  aa0003f3  mov x19, x0
  0085d29a8  370001e8  tbnz x8, #0, 0x85d29e4
  0085d29ac  90016180  adrp x0, 0xb202000
  0085d29b0  f946b400  ldr x0, [x0, #0xd68]
  0085d29b4  97044c22  bl 0x46e5a3c
  0085d29b8  b0016180  adrp x0, 0xb203000
  0085d29bc  f9441800  ldr x0, [x0, #0x830]
```

### `public static Void Open(League league, Group group, Text text, String note, Action onClose) { }`

RVA `0x85d2aa8` → file `0x85ceaa8`

```
  0085d2aa8  d10143ff  sub sp, sp, #0x50
  0085d2aac  a90167fe  stp x30, x25, [sp, #16]
  0085d2ab0  a9025ff8  stp x24, x23, [sp, #32]
  0085d2ab4  a90357f6  stp x22, x21, [sp, #48]
  0085d2ab8  a9044ff4  stp x20, x19, [sp, #64]
  0085d2abc  d0031437  adrp x23, 0xe858000
  0085d2ac0  f90007e3  str x3, [sp, #0x8]
  0085d2ac4  900164d8  adrp x24, 0xb26a000
  0085d2ac8  900164d9  adrp x25, 0xb26a000
  0085d2acc  3961aee8  ldrb w8, [x23, #0x86b]
  0085d2ad0  f9425718  ldr x24, [x24, #0x4a8]
  0085d2ad4  f9425b39  ldr x25, [x25, #0x4b0]
```

## UnityEngine.UIElements.UIR.CommandType

### `public static Int32 get_PARAMETER_RADAR_CHART_MAX() { }`

RVA `0x941765c` → file `0x941365c`

```
  00941765c  f81e0ffe  .inst 0xf81e0ffe
  009417660  a9014ff4  stp x20, x19, [sp, #16]
  009417664  f002a254  adrp x20, 0xe862000
  009417668  b000ef73  adrp x19, 0xb204000
  00941766c  39508288  ldrb w8, [x20, #0x420]
  009417670  f940f673  ldr x19, [x19, #0x1e8]
  009417674  370000c8  tbnz x8, #0, 0x941768c
  009417678  b000ef60  adrp x0, 0xb204000
  00941767c  f940f400  ldr x0, [x0, #0x1e8]
  009417680  96cb38ef  bl 0x46e5a3c
  009417684  52800028  movz w8, #0x1
  009417688  39108288  strb w8, [x20, #0x420]
```

### `public static Boolean IsTeamRaceState(PlayingState state) { }`

RVA `0x94176f4` → file `0x94136f4`

```
  0094176f4  51001c08  sub w8, w0, #0x7
  0094176f8  71000d1f  cmp w8, #0x3
  0094176fc  1a9f27e0  csel w0, wzr, wzr, cs
  009417700  d65f03c0  ret
```

### `public static String GetEffectSuffixByGrade(FinalTrainingRank rank) { }`

RVA `0x9417704` → file `0x9413704`

```
  009417704  f81e0ffe  .inst 0xf81e0ffe
  009417708  a9014ff4  stp x20, x19, [sp, #16]
  00941770c  f002a254  adrp x20, 0xe862000
  009417710  39508688  ldrb w8, [x20, #0x421]
  009417714  2a0003f3  mov w19, w0
  009417718  370000c8  tbnz x8, #0, 0x9417730
  00941771c  9000f300  adrp x0, 0xb277000
  009417720  f944f000  ldr x0, [x0, #0x9e0]
  009417724  96cb38c6  bl 0x46e5a3c
  009417728  52800028  movz w8, #0x1
  00941772c  39108688  strb w8, [x20, #0x421]
  009417730  71004e7f  cmp w19, #0x13
```

### `public static Sprite GetParamTypeSprite(ParameterType type) { }`

RVA `0x94179cc` → file `0x94139cc`

```
  0094179cc  a9be57fe  stp x30, x21, [sp, #-32]
  0094179d0  a9014ff4  stp x20, x19, [sp, #16]
  0094179d4  f002a254  adrp x20, 0xe862000
  0094179d8  f000ef55  adrp x21, 0xb202000
  0094179dc  39508a88  ldrb w8, [x20, #0x422]
  0094179e0  f944cab5  ldr x21, [x21, #0x990]
  0094179e4  2a0003f3  mov w19, w0
  0094179e8  37000188  tbnz x8, #0, 0x9417a18
  0094179ec  9000f240  adrp x0, 0xb25f000
  0094179f0  f9441400  ldr x0, [x0, #0x828]
  0094179f4  96cb3812  bl 0x46e5a3c
  0094179f8  f000ef40  adrp x0, 0xb202000
```

### `public static Sprite GetParamTypeWhiteSprite(ParameterType type) { }`

RVA `0x9417aa0` → file `0x9413aa0`

```
  009417aa0  a9be57fe  stp x30, x21, [sp, #-32]
  009417aa4  a9014ff4  stp x20, x19, [sp, #16]
  009417aa8  f002a254  adrp x20, 0xe862000
  009417aac  f000ef55  adrp x21, 0xb202000
  009417ab0  39508e88  ldrb w8, [x20, #0x423]
  009417ab4  f944cab5  ldr x21, [x21, #0x990]
  009417ab8  2a0003f3  mov w19, w0
  009417abc  37000188  tbnz x8, #0, 0x9417aec
  009417ac0  9000f240  adrp x0, 0xb25f000
  009417ac4  f9441400  ldr x0, [x0, #0x828]
  009417ac8  96cb37dd  bl 0x46e5a3c
  009417acc  f000ef40  adrp x0, 0xb202000
```

## Value

### `public Func`1 get_getter() { }`

RVA `0xa71b4f8` → file `0xa7174f8`

```
  00a71b4f8  f9402400  ldr x0, [x0, #0x48]
  00a71b4fc  d65f03c0  ret
```

### `public Void set_getter(Func`1 value) { }`

RVA `0xa71b500` → file `0xa717500`

```
  00a71b500  f9002401  str x1, [x0, #0x48]
  00a71b504  d65f03c0  ret
```

### `public Void .ctor() { }`

RVA `0xa70f9d0` → file `0xa70b9d0`

```
  00a70f9d0  a9be57fe  stp x30, x21, [sp, #-32]
  00a70f9d4  a9014ff4  stp x20, x19, [sp, #16]
  00a70f9d8  f0020af5  adrp x21, 0xe86e000
  00a70f9dc  b00056d4  adrp x20, 0xb1e8000
  00a70f9e0  395592a8  ldrb w8, [x21, #0x564]
  00a70f9e4  f9454e94  ldr x20, [x20, #0xa98]
  00a70f9e8  aa0003f3  mov x19, x0
  00a70f9ec  370000c8  tbnz x8, #0, 0xa70fa04
  00a70f9f0  b00056c0  adrp x0, 0xb1e8000
  00a70f9f4  f9454c00  ldr x0, [x0, #0xa98]
  00a70f9f8  967f5811  bl 0x46e5a3c
  00a70f9fc  52800028  movz w8, #0x1
```

### `public virtual Object GetValue() { }`

RVA `0xa71b508` → file `0xa717508`

```
  00a71b508  f81f0ffe  .inst 0xf81f0ffe
  00a71b50c  f9402408  ldr x8, [x0, #0x48]
  00a71b510  b40000c8  cbz x8, 0xa71b528
  00a71b514  f9400d02  ldr x2, [x8, #0x18]
  00a71b518  f9402100  ldr x0, [x8, #0x40]
  00a71b51c  f9401501  ldr x1, [x8, #0x28]
  00a71b520  f84107fe  .inst 0xf84107fe
  00a71b524  d61f0040  br x2
  00a71b528  967f29d7  bl 0x46e5c84
  00a71b52c  f81d0ffe  .inst 0xf81d0ffe
  00a71b530  a90157f6  stp x22, x21, [sp, #16]
  00a71b534  a9024ff4  stp x20, x19, [sp, #32]
```

### `public virtual String FormatString(Object value) { }`

RVA `0xa71b52c` → file `0xa71752c`

```
  00a71b52c  f81d0ffe  .inst 0xf81d0ffe
  00a71b530  a90157f6  stp x22, x21, [sp, #16]
  00a71b534  a9024ff4  stp x20, x19, [sp, #32]
  00a71b538  f0020a96  adrp x22, 0xe86e000
  00a71b53c  900056b5  adrp x21, 0xb1ef000
  00a71b540  395596c8  ldrb w8, [x22, #0x565]
  00a71b544  f940d6b5  ldr x21, [x21, #0x1a8]
  00a71b548  aa0103f3  mov x19, x1
  00a71b54c  aa0003f4  mov x20, x0
  00a71b550  370000c8  tbnz x8, #0, 0xa71b568
  00a71b554  900056a0  adrp x0, 0xb1ef000
  00a71b558  f940d400  ldr x0, [x0, #0x1a8]
```

## WorkSingleModeCharaData

### `public Int32 get_Id() { }`

RVA `0x9faf85c` → file `0x9fab85c`

```
  009faf85c  d10183ff  sub sp, sp, #0x60
  009faf860  a90457fe  stp x30, x21, [sp, #64]
  009faf864  a9054ff4  stp x20, x19, [sp, #80]
  009faf868  f00245d5  adrp x21, 0xe86a000
  009faf86c  f0009294  adrp x20, 0xb202000
  009faf870  394106a8  ldrb w8, [x21, #0x41]
  009faf874  f9430a94  ldr x20, [x20, #0x610]
  009faf878  aa0003f3  mov x19, x0
  009faf87c  370000c8  tbnz x8, #0, 0x9faf894
  009faf880  f0009280  adrp x0, 0xb202000
  009faf884  f9430800  ldr x0, [x0, #0x610]
  009faf888  969cd86d  bl 0x46e5a3c
```

### `public Void set_Id(Int32 value) { }`

RVA `0x9faf8e0` → file `0x9fab8e0`

```
  009faf8e0  d101c3ff  sub sp, sp, #0x70
  009faf8e4  f90023fe  str x30, [sp, #0x40]
  009faf8e8  a90557f6  stp x22, x21, [sp, #80]
  009faf8ec  a9064ff4  stp x20, x19, [sp, #96]
  009faf8f0  f00245d5  adrp x21, 0xe86a000
  009faf8f4  f0009296  adrp x22, 0xb202000
  009faf8f8  39410aa8  ldrb w8, [x21, #0x42]
  009faf8fc  f9430ad6  ldr x22, [x22, #0x610]
  009faf900  2a0103f4  mov w20, w1
  009faf904  aa0003f3  mov x19, x0
  009faf908  370000c8  tbnz x8, #0, 0x9faf920
  009faf90c  f0009280  adrp x0, 0xb202000
```

### `public Int32 get_CardId() { }`

RVA `0x9faf96c` → file `0x9fab96c`

```
  009faf96c  d10183ff  sub sp, sp, #0x60
  009faf970  a90457fe  stp x30, x21, [sp, #64]
  009faf974  a9054ff4  stp x20, x19, [sp, #80]
  009faf978  f00245d5  adrp x21, 0xe86a000
  009faf97c  f0009294  adrp x20, 0xb202000
  009faf980  39410ea8  ldrb w8, [x21, #0x43]
  009faf984  f9430a94  ldr x20, [x20, #0x610]
  009faf988  aa0003f3  mov x19, x0
  009faf98c  370000c8  tbnz x8, #0, 0x9faf9a4
  009faf990  f0009280  adrp x0, 0xb202000
  009faf994  f9430800  ldr x0, [x0, #0x610]
  009faf998  969cd829  bl 0x46e5a3c
```

### `public Void set_CardId(Int32 value) { }`

RVA `0x9faf9f0` → file `0x9fab9f0`

```
  009faf9f0  d101c3ff  sub sp, sp, #0x70
  009faf9f4  f90023fe  str x30, [sp, #0x40]
  009faf9f8  a90557f6  stp x22, x21, [sp, #80]
  009faf9fc  a9064ff4  stp x20, x19, [sp, #96]
  009fafa00  f00245d5  adrp x21, 0xe86a000
  009fafa04  f0009296  adrp x22, 0xb202000
  009fafa08  394112a8  ldrb w8, [x21, #0x44]
  009fafa0c  f9430ad6  ldr x22, [x22, #0x610]
  009fafa10  2a0103f4  mov w20, w1
  009fafa14  aa0003f3  mov x19, x0
  009fafa18  370000c8  tbnz x8, #0, 0x9fafa30
  009fafa1c  f0009280  adrp x0, 0xb202000
```

### `public Int32 get_CharaId() { }`

RVA `0x9fafa7c` → file `0x9faba7c`

```
  009fafa7c  f81f0ffe  .inst 0xf81f0ffe
  009fafa80  94000006  bl 0x9fafa98
  009fafa84  b4000080  cbz x0, 0x9fafa94
  009fafa88  b9401400  ldr w0, [x0, #0x14]
  009fafa8c  f84107fe  .inst 0xf84107fe
  009fafa90  d65f03c0  ret
```

## WorkSingleModeScenarioRamenDataSet

### `protected virtual Type get_EqualityContract() { }`

RVA `0x9fdce9c` → file `0x9fd8e9c`

```
  009fdce9c  a9be57fe  stp x30, x21, [sp, #-32]
  009fdcea0  a9014ff4  stp x20, x19, [sp, #16]
  009fdcea4  d0024475  adrp x21, 0xe86a000
  009fdcea8  90009b53  adrp x19, 0xb344000
  009fdceac  90009074  adrp x20, 0xb1e8000
  009fdceb0  394a12a8  ldrb w8, [x21, #0x284]
  009fdceb4  f9406273  ldr x19, [x19, #0xc0]
  009fdceb8  f9406294  ldr x20, [x20, #0xc0]
  009fdcebc  37000128  tbnz x8, #0, 0x9fdcee0
  009fdcec0  90009060  adrp x0, 0xb1e8000
  009fdcec4  f9406000  ldr x0, [x0, #0xc0]
  009fdcec8  969c22dd  bl 0x46e5a3c
```

### `public ObscuredSingleModeRamenCommandInfo[] get_CommandInfoArray() { }`

RVA `0x9fdcf08` → file `0x9fd8f08`

```
  009fdcf08  f9400800  ldr x0, [x0, #0x10]
  009fdcf0c  d65f03c0  ret
```

### `public Void set_CommandInfoArray(ObscuredSingleModeRamenCommandInfo[] value) { }`

RVA `0x9fdcf10` → file `0x9fd8f10`

```
  009fdcf10  f9000801  str x1, [x0, #0x10]
  009fdcf14  d65f03c0  ret
```

### `public ObscuredSingleModeRamenEvaluationInfo[] get_EvaluationInfoArray() { }`

RVA `0x9fdcf18` → file `0x9fd8f18`

```
  009fdcf18  f9400c00  ldr x0, [x0, #0x18]
  009fdcf1c  d65f03c0  ret
```

### `public Void set_EvaluationInfoArray(ObscuredSingleModeRamenEvaluationInfo[] value) { }`

RVA `0x9fdcf20` → file `0x9fd8f20`

```
  009fdcf20  f9000c01  str x1, [x0, #0x18]
  009fdcf24  d65f03c0  ret
```

