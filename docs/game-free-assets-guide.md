# 🎮 게임 무료 라이선스 에셋 & 자료 가이드 — `LAST LIGHT` · `alley-arena`

> **조사·검증일**: 2027-01-02 (KST)
> **대상 프로젝트**: `LAST LIGHT – 마지막 빛` (2.5D 직교 아이소메트릭 픽셀 액션 RPG) / `alley-arena` (애니메이션·치비풍 6영웅 Unity 아레나)
> **검증 방법**: 모든 URL·라이선스 표기는 이 날짜에 `web_fetch` / `web_search`로 **공식 페이지 원문**을 직접 읽거나, GitHub 공개 저장소는 `gh api repos/...`로 **LICENSE 파일·최근 푸시·보관 여부**를 직접 확인했습니다.
> **표기 규칙**: 확인하지 못한 내용은 `(재확인 필요)`로 표시했습니다. 추측으로 License를 적은 항목은 없습니다.
> **용도 표기**: `LL` = LAST LIGHT · `AA` = alley-arena · `공통` = 둘 다 / 프로토타입

---

## 0. 30초 요약 — 최우선 픽

| 용도 | 바로 쓰는 조합 (전부 CC0 / 상업 안전) |
|---|---|
| **LL 지형·건물** | Screaming Brain Studios 아이소 타일(2:1, Tiled .tsx 포함) + Kenney Tiny Dungeon(16×16) + Ninja Adventure(캐릭터·몬스터·보스·SFX·BGM 통합팩) |
| **LL 몬스터·보스** | Cole Foster `Voxel Dungeon Bosses`(2페이즈 보스 3종 + 히트 프레임 메타데이터) + `Monster Anim Pack`(4방향 8종) + cookomn `Pixel Monster Bestiary`(18종) |
| **LL 임팩트 VFX** | Kestrelwick `Emberfolk Pixel Combat VFX`(슬래시 11종·히트 9종) + Spellspark / PixelSpark / PixelForge 12 VFX + Kenney Particle Pack |
| **LL 폰트** | 갈무리(Galmuri, OFL) · Neo둥근모 Pro(OFL) · 둥근모꼴+ Fixedsys(Public Domain) · 도스고딕(MIT) — UI는 Pretendard(OFL) |
| **AA 3D** | KayKit Adventurers + Character Animations(CC0) · Quaternius(키트별 CC0/QAL) · Kenney 3D(CC0) · Mixamo(무료, 재배포 금지) |
| **임팩트 레퍼런스** | Sakurai 「Stop for Big Moments!」·「Eight Hit Stop Techniques」 + Vlambeer 「The Art of Screenshake」 + GMTK 「Secrets of Game Feel and Juice」 + Gabriel Aguiar VFX 튜토리얼 |
| **코드·툴** | MIT/Unlicense/BSD 저장소: Ink·Yarn Spinner(대화), LitMotion(MIT 트윈), gasgiant/Camera-Shake, sprite-glow, UnityURPToonLitShaderExample, SuperTiled2Unity, Pixelorama |
| **Unity Asset Store 무료** | → **§10** 참조: `Cartoon FX Remaster Free`·`War FX`·`Hit Effects FREE`·`Magic Effects FREE`(VFX) · `KayKit Free Sample Pack`·`POLYGON Starter Pack`(3D) · `Free 2D Isometric Tiles`·`The Japan Collection`(2D) · `DOTween`·`Starter Assets`(툴). ⚠️ Standard EULA = 게임 빌드 포함 OK, **원본 파일 재배포·공개 저장소 업로드 금지** |

**절대 그대로 쓰면 안 되는 함정(§4 참조)**: Sprout Lands 무료판(비상업 전용) · Mystic Woods 무료판(비상업 전용) · Tiny Swords(재배포 금지, CC0 아님) · Mixamo(원본 파일 재배포 금지) · CC-BY-NC 전부 · GPL/AGPL 에셋.

---

## 1. 라이선스 등급 한눈에 — 상업 게임 기준

| 라이선스 | 상업 사용 | 수정 | 크레딧(출처) | 이 가이드 분류 | 메모 |
|---|---|---|---|---|---|
| **CC0 1.0 / Public Domain / Unlicense** | ✅ | ✅ | 불필요 | **1순위** | 가장 안전. 재배포·판매까지 자유 |
| **MIT / BSD-2 / BSD-3 / Zlib / Apache-2.0** | ✅ | ✅ | 라이선스 고지(사실상 크레딧) | **1순위(코드·툴)** | 코드에만 해당. 라이선스 전문 동봉 |
| **SIL OFL 1.1** | ✅ | ✅ | 불필요(권장) | **1순위(폰트)** | 예약 폰트명(Reserved Font Name) 수정 시 주의. 폰트 파일 단독 판매 금지 |
| **CC BY 3.0 / 4.0, OGA-BY** | ✅ | ✅ | **필수** | **2순위** | 작가·제목·원본 URL·라이선스·변경 여부 표기. CC-BY 3.0/4.0은 기술적 보호조치(DRM) 조항 주의 → OGA FAQ 지적 |
| **CC BY-SA 3.0 / 4.0** | ✅ | ✅ | 필수 + 파생물 동일 라이선스 | ⚠️ 주의 | 상업 게임에서는 되도록 회피(LPC 등) |
| **CC BY-NC** | ❌ | — | — | ❌ 금지 | 무료 팩의 "free version"이 NC인 경우 흔함 |
| **GPL 2.0/3.0, AGPL** | △ | ✅ | 소스 공개 압력 | ⚠️ 에셋엔 지양 | **도구(앱)**가 GPL인 것은 산출물에 전염되지 않음(Blender 문서 명시) |
| **자체 라이선스** (QAL, Tiny Swords, Mixamo, PrimeTween, Peritune, OpenTracks 등) | 사이트별 확인 | 사이트별 | 사이트별 | ⚠️ 조건 확인 | 대부분 "게임 포함 OK, 에셋 파일 단독 재배포 금지" |
| **Unity Companion License** | ✅ | ✅ | — | Unity 프로젝트 한정 안전 | Unity 의존 프로젝트에서만 사용 가능(Input System·2D Extras·Toon Shader 등) |

---

## 2. [1순위] CC0 · 퍼블릭 도메인 — 상업 게임에 그대로 사용 가능

### 2-1. 2D 픽셀 · 아이소메트릭 타일 · 건물 · 소품 (`LAST LIGHT`)

| 이름 | URL | 라이선스 | 출처 표기 | 용도 | 비고 |
|---|---|---|---|---|---|
| **Screaming Brain Studios — Isometric Tiles Floor Pack** | https://screamingbrainstudios.itch.io/isotilepack | **CC0 1.0** | 불필요 | LL | 진짜 2D 2:1 아이소 바닥 타일 **1,008개**(256×128 / 128×64), Tiled `.tsx` 타일셋 포함. 제작자 프로필에 "All assets … Public Domain (CC0)" 명시 |
| **Screaming Brain Studios — Iso Wall / Object / Town / Overworld / Roads / Doorways / Pathways / Crates 팩** | https://screamingbrainstudios.itch.io/ (프로필) · https://screamingbrainstudios.itch.io/isowallpack · https://screamingbrainstudios.itch.io/isometric-object-pack · https://screamingbrainstudios.itch.io/iso-town-pack · https://screamingbrainstudios.itch.io/iso-overworld-pack | **CC0 1.0** (프로필 전체 CC0 명시) | 불필요 | LL | Floor Pack과 같은 2:1 규격으로 조합 가능. 총 30,000+ 타일·텍스처(2024-10-30 기준) |
| **Screaming Brain Studios — Blender Isometric Tile Toolkit** | https://screamingbrainstudios.itch.io/isometric-tile-toolkit | **CC0** | 불필요 | 공통 | Blender에서 아이소 타일 직접 렌더할 때 |
| **Kenney — Tiny Dungeon** | https://kenney.nl/assets/tiny-dungeon | **CC0** | 불필요 | LL | 16×16, 130개 에셋(rpg·roguelike·pixel). Kenney 지원 FAQ: "all game assets … CC0, even commercial, attribution not required" |
| **Kenney — Tiny Town / Tiny Farm / Tiny Factory / Tiny City / Roguelike Characters / New Platformer Pack 등 2D 라인** | https://kenney.nl/assets/category:2D | **CC0** | 불필요 | LL(프로토타입) | 전부 CC0. 개별 페이지에 "CC0 License" 표기 |
| **Ninja Adventure Asset Pack** (Pixel-Boy & AAA) | https://pixel-boy.itch.io/ninja-adventure-asset-pack | **CC0 1.0** | 불필요(링크 감사) | LL | 16×16 탑다운 통합팩: 캐릭터 50+, 몬스터 30+, **보스 9종(애니메이션)**, 아이템 100+, 타일셋, **SFX 100+ · BGM 37곡**, UI, VFX 30+, 폰트 2종. "even commercial ones. Attribution is not required" 명시. 2026-12 업데이트 |
| **DreamGryphon — Basic Cubes** | https://dreamgryphon.itch.io/basic-cubes | **CC0 1.0** | 불필요 | LL | 32×32 아이소 타일셋 26종 × 30타일, AAP-64 팔레트 |
| **Kipperfalcon — 2D Pixel Isometric Cave tiles** | https://kipperfalcon.itch.io/pixel-isometric-cave-tiles | **CC0** (AI 학습 사용 금지 문구 별도) | 불필요 | LL | 32/64/128px, 타일 101 + 소품 69. "cannot repackage, redistribute, or resell" 문구 |
| **Kipperfalcon — [FREE] 2d isometric forest** | https://kipperfalcon.itch.io/2d-isometric-forest-pixel-art | **CC0** (동일 조건) | 불필요 | LL | 소품 115개(나무 5·바위 5·풀 등) |
| **PtDesigns — Town Environments: 196 Pixel Art Tiles (CC0)** | https://ptdesigns.itch.io/town-environments-pixel-art-tiles | **CC0 1.0** | 불필요 | LL 참고 | 256×128 모듈러 타운 타일 4팩. 단 **"Packaged with AI tools"(AI 보조) 배지** — §8 AI 체크리스트 참고 |
| itch.io CC0 에셋 검색 | https://itch.io/game-assets/assets-cc0 | CC0 필터 | — | 공통 | itch.io에서 CC0만 골라보는 공식 필터 |

### 2-2. 몬스터 · NPC · 보스 스프라이트 / 애니메이션

| 이름 | URL | 라이선스 | 출처 표기 | 용도 | 비고 |
|---|---|---|---|---|---|
| **Cole Foster — Voxel Dungeon Bosses** | https://colefoster.itch.io/voxel-dungeon-bosses | **CC0 1.0** | 불필요 | LL 보스 | 미노타우르스·리치·엘더 트렌트 **3보스, 2페이즈**(enrage 전환), 25애니·1,290프레임, 144px 셀(32px 타일 기준), 3방향. **선딜 0.5~0.65초 → 타격 60~90ms, 히트 프레임·피벗 데이터(atlas.json)** + 전용 이펙트 7종 포함 → §5 텔레그래프·히트스톱 설계에 바로 사용 가능 |
| **Cole Foster — Monster Anim Pack** | https://colefoster.itch.io/monster-anim-pack | **CC0 1.0** | 불필요 | LL | 8종(슬라임·박쥐·버섯·고블린 궁수·유령·딱정벌레 3종) × 25팔레트, **4방향**, idle/walk/attack/hurt/death, 64×64, 2,600프레임. 공격 예비동작·임팩트 프레임, **피격 흰 플래시 프레임**, 발밑 앵커(32,60) 통일 |
| **cookomn — Pixel Monster Bestiary** | https://cookomn.itch.io/pixel-monster-bestiary | **CC0** | 불필요(감사) | LL | 18종(소형 13종 16×16 + **보스 5종 32×32**: Moss Golem·Slime King·Ember Drake·Crypt Lich·Elder Treant), idle 3~4프레임 + hit flash + death 4프레임, 1px 외곽선, Endesga 32 팔레트 |
| **spritecanvas — Free CC0 Fantasy Monster Sprites** | https://spritecanvas.itch.io/free-cc0-monster-sprites | **CC0 1.0** | 불필요 | LL/프로토 | 슬라임·머쉬룸·고블린·골렘, 5모션(idle/walk/attack/hurt/death). 셀 크기 178~298px의 **고해상** 스프라이트 |
| **fungfungfung — Animated Pixel RPG Monsters & Bosses (Free Lite)** | https://fungfungfung.itch.io/pixel-rpg-monsters-bosses-pack | **CC0 1.0** (Lite 16종) | 불필요 | LL | Lite 무료: 8종×2 idle(16×16). Pro $1.99: 보스 4종(Slime King·Lich Lord·Magma Golem·Shadow Dragon) 포함(별도 로열티프리 라이선스) |
| **OpenGameArt (OGA)** | https://opengameart.org/content/faq | 항목별(CC0/CC-BY/OGA-BY 등) | 항목별 | 공통 | OGA FAQ: "**ALL assets on OpenGameArt can be used commercially**"(비상업 라이선스 미허용). CC0 항목만 고르면 무조건 안전 |

> 💡 2-2의 신규 배포(2026-12) 에셋들은 라이선스는 CC0으로 명시돼 있으나 배포 이력이 짧습니다. 다운로드 후 프레임 누락·일관성 검수 후 사용 권장(검증 메모).

### 2-3. VFX / 이펙트 에셋 (임팩트 핵심 — 전부 CC0)

| 이름 | URL | 라이선스 | 출처 표기 | 용도 | 비고 |
|---|---|---|---|---|---|
| **Kenney — Particle Pack** | https://kenney.nl/assets/particle-pack | **CC0** | 불필요 | 공통 | 80개 512×512 파티클·셰이더용 텍스처(스파크·연기·불·마법) |
| **Kenney — Light Masks** | https://kenney.nl/assets/light-masks | **CC0** | 불필요 | LL | 2D 라이트 마스크(VFX·조명 연출) |
| **Kestrelwick Studios — Emberfolk Pixel Combat VFX** | https://kestrelwick.itch.io/emberfolk-pixel-combat-vfx | **CC0** (원본 파일 재판매 자제 요청) | 불필요(감사) | **LL 최우선** | 40애니·256프레임: **슬래시 11종**(초승달 5색, 48×48 강슬래시, X자, 360° 회전, 찌르기, 3발톱), **히트 스파크 9종**(16×16 4색·스타 임팩트·**크리티컬 버스트**·패링 글린트), 폭발·충격파(ground shockwave)·번개·마법 10종·화염 3종. 32색 팔레트, 16/32/48/64px, 프레임별 JSON·GIF |
| **khurdbeen — Spellspark Free: 12 Pixel Art VFX** | https://khurdbeen.itch.io/spellspark-free | **CC0** | 불필요 | LL | hit spark · hit star · **slash arc** · small explosion · poof · fireball · lightning · sparkle · pickup burst · heal plus · smoke rise · **magic circle**. 4~14프레임 PNG 스트립 + effects.json |
| **HappyToonsStudio — PixelSpark VFX (24 effects, 48 sheets)** | https://happytoonsstudio.itch.io/pixelspark-vfx-cc0 | **CC0 1.0** | 불필요(감사) | LL | sword slash arc · heavy fire cleave · **hit spark burst** · **critical cross slash** · block/parry ring · **dash afterimage gust** · explosion · ice shatter · lightning · magic ring · heal · level-up pillar · stun stars 등 2사이즈 스트립 + Godot `.tres`. "No generative AI was used" |
| **PixelForge Labs (wkased) — 12 Free CC0 Pixel VFX** | https://wkased.itch.io/free-cc0-12-pixel-vfx-pack | **CC0 1.0** | 불필요 | LL | 48×48·16프레임(14fps): Fire Explosion · Sword Slash · Lightning · Arcane Portal · **Hit Impact Sparks** · Frost Shatter · Plasma Nova · Heal Aura · Coin Burst · **Dash Dust** · Level Up Pillar. 코드 절차 생성(ZERO AI), Unity/Phaser/Aseprite JSON Atlas 포함 |
| **fverconvertman-sudo — Emberpop Pixel VFX** | https://fverconvertman-sudo.itch.io/emberpop-pixel-vfx | **CC0** (전체 41종은 $1 / 무료 5종 체험 다운로드) | 불필요 | 참고 | 64×64, 353프레임. 무료 5종: explosion · hit sparks · shockwave · flame loop · portal loop |

**LAST LIGHT 연출 조합 예시(제안)** — 위 CC0 VFX + §6 오픈소스 모듈로만 구성:

| 순간 | 조합 (제안) |
|---|---|
| 약공격 명중 | hit spark(16px) 1회 burst + 피격 스프라이트 흰 플래시 + **히트스톱 2~4프레임** + 카메라 셰이크 약 |
| 강공격·크리티컬 | 48px slash arc + critical burst + shockwave + **히트스톱 5~8프레임** + 셰이크 강 + 0.05초 슬로모 |
| 보스 패턴 예고(텔레그래프) | 바닥 붉은 마법진/부채꼴 경고 + charge-up 루프 VFX |
| 보스 격파 | explosion + Plasma Nova/Level Up Pillar + **화면 플래시 + 보스 스톱(1~1.5초) + 슬로모** (Sakurai 「Stop for Big Moments!」 기법) |
| 회피 저스트(i-frame) | dash afterimage gust + 0.05~0.1초 슬로모 + 잔상 |

### 2-4. 3D 로우폴리/툰 모델 & 애니메이션 (`alley-arena` 및 프로토타입)

| 이름 | URL | 라이선스 | 출처 표기 | 용도 | 비고 |
|---|---|---|---|---|---|
| **KayKit — Character Pack: Adventurers** | https://kaylousberg.itch.io/kaykit-adventurers | **CC0 1.0** | 불필요 | AA | 5캐릭터(리깅·애니 포함) + 무기/액세서리 25+, FBX·GLTF, 1024 아틀라스. "Free for personal and commercial use, no attribution required. (CC0 Licensed)" · "수정하지 않은 원본 통째 재판매/자기 것 주장 금지" 요청 문구 |
| **KayKit — Character Animations** | https://kaylousberg.itch.io/kaykit-character-animations | **CC0 1.0** | 불필요 | AA | **161개 휴머노이드 애니메이션**(Rig_Medium/Rig_Large): 이동·근접·원거리·마법·도구·시뮬레이션. FBX·GLTF, 리타게팅 가능 |
| **KayKit 다른 팩들** | https://kaylousberg.itch.io (프로필) | 팩별 CC0 표기 확인 | 불필요 | AA | 던전·스켈레톤 등 다수 팩 존재 — 각 팩 페이지의 라이선스 문구 확인 후 사용(재확인 필요) |
| **Quaternius — 3D 팩 전체** | https://quaternius.com/ · FAQ https://quaternius.com/faq.html · 라이선스 https://quaternius.com/license | **키트별 CC0 또는 QAL(Quaternius Asset License)** | 불필요 | AA / 프로토타입 | FAQ: "each kit uses either CC0 or the QAL License … without the need for attribution in commercial, educational, and personal projects". **QAL = 상업·수정·배포 OK, 단 에셋 자체를 단품/팩으로 재판매·재배포 금지(수정본 포함)**. 예: Ultimate Monsters(50종 애니) 페이지는 "free to use in personal and commercial projects" / Modular Character Outfits–Fantasy는 CC0 명시. **팩별 표기 확인 필수** |
| **Kenney 3D (Mini Characters, City Kit, Animated Characters, Brick Kit, Road Block Kit 등)** | https://kenney.nl/assets/category:3D | **CC0** | 불필요 | 공통 | 전부 CC0. 치비풍 미니 캐릭터·애니메이션 캐릭터 포함 |
| **Poly Pizza** | https://poly.pizza/explore/cc0 (CC0 필터) | **모델별 CC0 1.0 또는 CC-BY 3.0** | 모델별 | AA 프로토 | 사이트 전체 라이선스가 아님 — 모델 페이지의 `Licence` 필드를 읽어야 함. 같은 작가라도 모델마다 다름(Quaternius 모델 일부가 CC-BY 3.0). **원본 제작처(Quaternius 등)에서 직접 받는 것을 권장**. 약관상 AI 학습용 추출 금지 |
| **Adobe Mixamo** | https://helpx.adobe.com/creative-cloud/faq/mixamo-faq.html | **Adobe 자체 무료 라이선스** | 불필요 | AA(애니·리그) | Adobe ID로 무료, "royalty free for personal, commercial, and non-profit projects" + "Create video games" 명시. ⚠️ **원본 캐릭터·애니메이션 파일의 재배포·판매·에셋팩화 금지**(Adobe 커뮤니티 고정 라이선스 FAQ), AI/ML 학습 이용 금지(재확인 필요). §4 참조 |

### 2-5. 효과음(SFX) & 배경음악(BGM)

| 이름 | URL | 라이선스 | 출처 표기 | 용도 | 비고 |
|---|---|---|---|---|---|
| **Kenney Audio — Impact Sounds / RPG Audio / UI Audio / Interface Sounds / Sci-fi Sounds / Music Jingles / Digital Audio / Voiceover** | https://kenney.nl/assets/category:Audio · https://kenney.nl/assets/impact-sounds · https://kenney.nl/assets/rpg-audio | **CC0** | 불필요 | 공통 | 타격음은 **Impact Sounds**, 판타지 UI·스킬음은 RPG Audio |
| **OpenGameArt — 5 Chiptunes (Action)** (SubspaceAudio / Juhani Junkala) | https://opengameart.org/content/5-chiptunes-action | **CC0** | 불필요 | LL / AA | 5곡 심리스 루프 칩튠 |
| **OpenGameArt — CC0 음악·효과음 전반** | https://opengameart.org/content/faq | 항목별 (CC0/CC-BY/OGA-BY) | 항목별 | 공통 | 상업 불가 라이선스는 OGA에 없음. 항목별 라이선스만 확인 |
| **PeriTune** | https://peritune.com/about/ | **2026-03 이후 곡: 자체 약관 / 2026-02 이전 곡: CC BY 4.0** | 자체 약관: 선택(권장) · CC BY: **필수** | LL(판타지 BGM) | 개인·상업·게임 등 무료, 가공 자유. 금지: Content ID 등록, **음원 파일 단독 재판매·재배포**, 곡 소개용 영상. 유료 게임 동봉 시 파일 추출 불가하도록 암호화 요청 |
| **OpenTracks (구 DOVA-SYNDROME)** | https://opentracks.com/help/articles/license/ | **자체 라이선스** | 원칙 불필요(일부 형태 필수) | 공통 | 영리·비영리·법인·개인 무료 BGM. 금지: 음원만 추출 가능한 상태로 배포, Content ID 등록, AI 학습, 음원 단독 배포. 2026-12-01 개정: 게임 내 약관 기재로 임베딩 허용, 사운드테스트 모드는 본편 사용곡만 허용. 2027-01-01 이후 공개되는 음악·리듬 게임은 곡명·작곡가 표시 필요 |
| **Kevin MacLeod (incompetech)** | https://incompetech.com/music/royalty-free/faq.html | **CC BY 4.0** | **필수** | 공통(2순위) | 크레딧 형식 예: `Title Kevin MacLeod (incompetech.com) Licensed under Creative Commons: By Attribution 4.0` |
| **Freesound** | https://freesound.org/help/faq/ | **파일별** (CC0 / CC-BY / CC-BY-NC / Sampling+) | 파일별 | 공통 | FAQ: "Some sounds you cannot use commercially, and many … you need to credit". **CC0 필터로만 사용 권장** |

> ❌ 이번 조사에서 제외한 것: **SubspaceAudio 「1000 Retro Sound Effects」**는 CC BY 4.0 + 최소 $29.90(무료 아님), **FreePD.com**은 2025년 서비스 종료.

### 2-6. UI · 아이콘

| 이름 | URL | 라이선스 | 출처 표기 | 용도 | 비고 |
|---|---|---|---|---|---|
| **Kenney — UI Pack** | https://kenney.nl/assets/ui-pack | **CC0** | 불필요 | 공통 | 430개 UI(버튼·패널·슬라이더), 2.0 업데이트 2024-06 |
| **Kenney — UI Pack: Pixel Adventure** | https://kenney.nl/assets/ui-pack-pixel-adventure | **CC0** | 불필요 | LL | 픽셀 UI |
| **Kenney — Crosshair Pack / Minimap Pack / Input Prompts 등** | https://kenney.nl/assets/category:2D | **CC0** | 불필요 | 공통 | 미니맵·입력 프롬프트(패드/키보드) |
| **Game-icons.net** | https://game-icons.net/about.html · 소스 https://github.com/game-icons/icons | **CC BY 3.0** | **필수** ("Icons made by {author}. Available on https://game-icons.net") | 공통(2순위) | 수천 개 벡터 아이콘, 사이트 내 색·크기 편집 도구 제공. Monochrome → 색 반전으로 UI 통일 쉬움 |

### 2-7. 무료 한글 게임/픽셀 폰트 (중요)

| 이름 | URL | 라이선스 | 출처 표기 | 용도 | 비고 |
|---|---|---|---|---|---|
| **갈무리 Galmuri** | https://github.com/quiple/galmuri | **SIL OFL 1.1** (gh api 확인) | 불필요(감사) | **LL 픽셀 한글** | NDS 폰트 디자인에서 영감받은 비트맵 폰트. ★491, 최근 푸시 2026-10-29 |
| **Neo둥근모 Pro (NeoDunggeunmo)** | https://github.com/neodgm/neodgm | **SIL OFL 1.1** (LICENSE.txt 원문 확인, Reserved Font Name: "Neo둥근모", "NeoDunggeunmo" 등) | 불필요 | **LL 픽셀 한글** | 수정 배포 시 예약 폰트명은 이름 변경 필요. ★425, 2026-03-18 |
| **둥근모꼴+ Fixedsys (DungGeunMo)** | https://noonnu.cc/font_page/250 | **Public Domain** | 불필요 | LL 픽셀 한글 | ⚠️ **OFL 아님** — "원본과 동일한 퍼블릭 도메인으로 재배포, 수정, 영리 목적 사용" 명시. 원본 둥근모꼴(김중태 IT문화원) + Fixedsys Excelsior, 길형진(orioncactus) 패키징 |
| **도스고딕 DOSGothic** (외 도스명조·도스샘물·도스필기 등) | https://github.com/hurss/fonts · https://noonnu.cc/font_page/239 | **MIT** (README FAQ·눈누 명시) | 권장(재배포 시 저작권·라이선스 포함) | LL / 레트로 UI | "기업 상용 목적(임베딩 포함) 가능", 출처 표기 요청. ★저장소 메타데이터는 Other → README 원문 기준 |
| **Pretendard** | https://github.com/orioncactus/pretendard | **SIL OFL 1.1** (LICENSE 원문 확인, Reserved Font Name 'Pretendard') | 불필요 | AA UI / 메뉴 | ★3,716, 2026-07-23 |
| **D2 Coding** | https://github.com/naver/d2-coding-font | **OFL-1.1** (gh api) | 불필요 | 보조 | ★2,311, 2026-10-26 |
| **눈누 (noonnu.cc)** | https://noonnu.cc | 폰트별 | 폰트별 | 공통 | 상업용 무료 한글 폰트 디렉터리(폰트별 라이선스 요약표 제공) |

### 2-8. 무료 제작 도구 · 파이프라인

| 도구 | URL | 라이선스 | 용도 | 비고 |
|---|---|---|---|---|
| **Tiled (맵 에디터)** | https://github.com/mapeditor/tiled | **GPL (앱)** / libtiled·tmxrasterizer 등 **BSD-2**, qtpropertybrowser BSD-3 (COPYING 확인) | 공통(아이소 타일맵) | ★13,231, 2026-12-20. GPL은 앱에만 적용, 게임에 포함·배포하지 않으면 게임 라이선스에 영향 없음. Tiled로 만든 맵 파일의 라이선스 귀속은 공식 FAQ 재확인 필요 |
| **Pixelorama** | https://github.com/Orama-Interactive/Pixelorama | **MIT** | 공통(픽셀아트·애니) | ★11,660, 2026-12-31 |
| **LibreSprite** | https://github.com/LibreSprite/LibreSprite | **GPL-2.0** | 공통(픽셀아트) | ★9,138, 2026-12-25. Aseprite GPLv2 마지막 커밋 포크 |
| **Aseprite** | https://aseprite.org/faq/ | **유료 $19.99 (최소 후원, EULA)** — 소스 공개되나 재배포 금지 | 공통 | 만든 그래픽은 상업 사용 가능. 무료 대안: Pixelorama·LibreSprite |
| **jsfxr** | https://github.com/chr15m/jsfxr | **Unlicense** | 공통(효과음 생성) | ★598, 2026-05-05 |
| **ChipTone** | https://sfbgames.itch.io/chiptone | 무료 툴 / **생성 사운드 CC0** | 공통(효과음 생성) | "All sounds created using ChipTone are FREE … under the CC0 licence" |
| **Blender** | https://github.com/blender/blender · https://docs.blender.org/manual/en/latest/getting_started/about/license.html | **GPL-3.0 (앱만)** — "GPL only applies to the Blender application and not the artwork you create" | 공통(2.5D 아이소 렌더, 3D) | 산출물(모델·렌더)은 자유 |

---

## 3. [2순위] CC-BY (상업 가능 · 출처 표기 필수)

| 이름 | URL | 라이선스 | 필요한 크레딧 | 용도 |
|---|---|---|---|---|
| Game-icons.net | https://game-icons.net/about.html | CC BY 3.0 | 작가명 + 사이트 URL (예: "Icons made by {author}. Available on https://game-icons.net") | 공통(아이콘) |
| Kevin MacLeod (incompetech) | https://incompetech.com/music/royalty-free/faq.html | CC BY 4.0 | 곡명 + Kevin MacLeod (incompetech.com) + 라이선스 링크 | 공통(BGM) |
| PeriTune 2026-02 이전 곡 | https://peritune.com/about/ | CC BY 4.0 | "PeriTune" 표기(사이트가 크레딧 선택 운영을 허용한다고 안내) | LL(BGM) |
| OpenGameArt CC-BY 항목 | https://opengameart.org/content/faq | CC BY 3.0/4.0 또는 OGA-BY | 제목·작가·라이선스·원본 URL·변경 여부 | 공통 |
| Poly Pizza CC-BY 3.0 모델 | https://poly.pizza | CC BY 3.0 | 모델 페이지가 제공하는 Attribution 문구 그대로 | AA |

**CC-BY 공통 규칙 (OGA FAQ 기준)**: ① 제목·작가·출처·라이선스·변경 여부 표시 ② 변경했다면 명시 ③ 추가 제한 부과 금지. CC-BY 3.0/4.0은 "기술적 보호조치(DRM) 금지" 조항이 있어 DRM 플랫폼과 충돌할 수 있다는 점을 OGA FAQ가 지적 → **크레딧 화면(게임 내 Credits) + `docs/asset-credits.md`에 기록** 권장.

---

## 4. ⚠️ 주의 · 함정 — 상업 출시 전 반드시 확인

| 항목 | 실제 조건 (공식 페이지 확인) | 판단 |
|---|---|---|
| **Sprout Lands — Basic(무료)** (Cup Nooble) | "Free version license: can be used in any **non-commercial** project … can't be used in any commercial project, resold/redistributed". Credit: Cup Nooble 또는 링크 | ❌ **상업 금지** — 프리미엄($3.99+) 구매 시 상업 가능(재판매 금지) |
| **Mystic Woods — Free** (Game Endeavor) | "Free version: You can only use these assets in **non-commercial** projects." 유료 $3.99 버전만 상업 가능. 무료 파일에는 노이즈 필터 | ❌ **상업 금지**(무료판) — 유료 구매 또는 다른 팩 사용 |
| **Tiny Swords — Free Pack** (Pixel Frog) | "personal and commercial projects, modifying … Crediting is not required … **You may not redistribute, resell, or repackage the assets**, even if the files are modified." | ⚠️ CC0 아님(자체 라이선스). 게임 포함 OK, 에셋 파일 재배포 금지. 다운로드 목록에 `TS_old version_CC0 Licensed` 파일이 따로 있으나 페이지 라이선스 문구가 기준 |
| **Quaternius — QAL 키트** | 상업·교육·개인 무료, 크레딧 불필요. **에셋 자체(원본·수정본)를 단품/에셋팩/스톡으로 재판매·재배포 금지**. 완성품에 포함은 허용 | ⚠️ 게임 OK, 에셋 재배포 금지. 제작자 귀속 오표기 금지 |
| **Adobe Mixamo** | 무료·상업 게임 사용 OK·크레딧 불필요. **원본 캐릭터/애니메이션 파일을 제품으로 재배포·에셋팩·템플릿 판매 금지, 무료 배포도 금지**(Adobe 커뮤니티 고정 FAQ). 프로젝트 팀 내 공유는 허용. Fuse 약관: "Redistribution … separate from or outside of the End Use is strictly prohibited". **AI/ML 학습 이용 금지**(Adobe 약관 — 재확인 필요) | ⚠️ 게임에 임베딩만. 빌드에서 원본 FBX가 그대로 노출되지 않게(Resources 폴더 주의) |
| **Poly Pizza** | 모델별 라이선스(CC0 1.0 또는 CC-BY 3.0) 제각각. ToS: 다운로드 시 해당 모델의 CC 라이선스 준수, AI 학습용 추출 금지 | ⚠️ 모델 페이지마다 `Licence` 확인. 원본 제작처에서 직접 받기 권장 |
| **CC BY-SA (예: LPC 스프라이트)** | 상업 OK지만 파생물을 같은 CC BY-SA로 공개해야 함 | ⚠️ 상업 게임에는 회피 |
| **CC BY-NC / NC 표기 팩** | 상업 사용 불가 | ❌ 금지 |
| **GPL / AGPL 에셋·코드** | 게임 전체 소스 공개 압력. OGA FAQ도 GPL 아트의 적용 범위가 불명확하다고 안내 | ⚠️ 에셋엔 사용 지양. **GPL 도구(Blender·Tiled·LibreSprite)는 앱만 GPL → 산출물은 자유** |
| **Unity Companion License** (Unity-Technologies/com.unity.toonshader, 2d-extras, InputSystem 등) | "Licensed under the Unity Companion License for **Unity-dependent projects**" | Unity 프로젝트 안에서만 사용 가능(무료·상업 OK) |
| **Unity Asset Store Standard EULA** (무료 에셋 포함) | 게임에 포함은 가능, 에셋 원본 재배포·판매 금지 — **(공식 EULA 원문 재확인 필요)** | ⚠️ 사용 전 EULA 원문 확인 |
| **PrimeTween (KyryloKuzyk)** | 자체 라이선스: 무료/상업 제품에 **바이너리 형태**로 사용·수정 허용, 파생 프로젝트는 **NPM 패키지 설치 형태만** 허용, 팀·회사 내부 재배포 허용 | ⚠️ 조건 확인 후 사용. MIT 대안: LitMotion |
| **PeriTune** | Content ID 등록 금지, 음원 파일 단독 재판매·재배포 금지, 소개용 영상(풀버전·메들리) 금지, 유료 게임 동봉 시 암호화 요청 | ⚠️ 게임 BGM으로만 |
| **OpenTracks (구 DOVA-SYNDROME)** | 음원만 추출 가능한 상태로 배포 금지, Content ID 금지, AI 학습 금지 | ⚠️ 게임 내 임베딩만 |
| **AI 보조/AI 생성 표기 에셋** | itch.io 페이지 배지로 구분: `No generative AI was used`(Kestrelwick·PixelSpark·PixelForge·Cole Foster 등) vs `AI Assisted`(PtDesigns, 일부 코드 생성 VFX) | ⚠️ §8 체크리스트 참고 |

---

## 5. 💥 임팩트 · 연출 집중 패키지 (최우선 포인트)

### 5-1. 역할별 무료 VFX 에셋 재정리 (전부 §2-3에서 라이선스 확인)

| 연출 요소 | 1순위 픽 (CC0) | URL |
|---|---|---|
| 슬래시 궤적 (초승달·X자·360°) | Emberfolk(11종) · Spellspark(slash arc) · PixelSpark | https://kestrelwick.itch.io/emberfolk-pixel-combat-vfx · https://khurdbeen.itch.io/spellspark-free · https://happytoonsstudio.itch.io/pixelspark-vfx-cc0 |
| 히트 스파크·크리티컬·패링 | Emberfolk(16px 4색·critical burst·parry glint) · PixelSpark · PixelForge | 위 링크 + https://wkased.itch.io/free-cc0-12-pixel-vfx-pack |
| 폭발·충격파 | PixelForge(Plasma Nova) · Emberfolk(ground shockwave·대형 폭발) · PixelSpark | 위 링크 |
| 마법진·버프·회복 | Spellspark(magic circle) · PixelSpark(arcane ring·heal·level-up pillar) · Emberpop(무료 5종엔 없음) | 위 링크 |
| 파티클 텍스처·조명 마스크 | Kenney Particle Pack(80) · Kenney Light Masks | https://kenney.nl/assets/particle-pack · https://kenney.nl/assets/light-masks |
| 스프라이트 글로우/아웃라인(피격 플래시·실루엣) | elringus/sprite-glow (MIT) · NullTale/OutlineFx (MIT) · daniel-ilett/2d-outlines-urp (MIT) | §6-2 참조 |
| 카메라 셰이크·히트스톱·슬로모 | gasgiant/Camera-Shake (MIT) · LitMotion (MIT) · PrimeTween(자체) · Cinemachine Impulse(Unity 패키지) | §6-2 참조 |
| 파티클 셰이더 | CyberAgentGameEntertainment/NovaShader (MIT) | §6-2 참조 |
| 사운드 임팩트 | Kenney Impact Sounds (CC0) | https://kenney.nl/assets/impact-sounds |
| 폰트·UI 타격 연출(데미지 숫자) | 갈무리·Neo둥근모·DungGeunMo(§2-7) + Unscaled Time 기반 팝 애니메이션(LitMotion) | — |

### 5-2. 타격감·연출 핵심 레퍼런스 영상 (실제 검색으로 URL·제목·채널 확인)

> 상세 목록과 채널은 §7-2에 정리. 여기서는 최우선 4편만:
> 1. **Masahiro Sakurai on Creating Games — Stop for Big Moments!** https://www.youtube.com/watch?v=OdVkEOzdCPw (2022-08-24, 4:19) — 히트스톱·보스 스톱·"슬로모는 짧게 줬다가 정상 속도로 돌아와야 더 강조된다"
> 2. **Masahiro Sakurai on Creating Games — Eight Hit Stop Techniques** https://www.youtube.com/watch?v=tycbMSjDDLg (2022-12-09, 5:32) — 8가지 히트스톱 기법
> 3. **Jan Willem Nijman (Vlambeer) — The Art of Screenshake** https://www.youtube.com/watch?v=AJdEqssNZ-U (Dutch Game Garden, 2013-12-16, 44:09) — 30가지 연출 트릭
> 4. **Game Maker's Toolkit — Secrets of Game Feel and Juice** https://www.youtube.com/watch?v=216_5nu4aVQ (2015-02-17, 5:19)

### 5-3. VFX·임팩트 구현용 무료 오픈소스 모듈 (라이선스는 §6-2 표 참조)

| 모듈 | URL | 라이선스 | 용도 |
|---|---|---|---|
| **elringus/sprite-glow** | https://github.com/elringus/sprite-glow | MIT | 스프라이트 글로우·HDR 아웃라인(피격 흰 플래시·실루엣 강조) |
| **CyberAgentGameEntertainment/NovaShader** | https://github.com/CyberAgentGameEntertainment/NovaShader | MIT | URP 파티클 시스템용 멀티 기능 셰이더 |
| **gasgiant/Camera-Shake** | https://github.com/gasgiant/Camera-Shake | MIT | 카메라 셰이크(2024-08 업데이트) |
| **andersonaddo/EZ-Camera-Shake-Unity** | https://github.com/andersonaddo/EZ-Camera-Shake-Unity | MIT | 카메라 셰이크(2020년 이후 아카이브) |
| **annulusgames/LitMotion** | https://github.com/annulusgames/LitMotion | MIT | 제로 할당 트윈(슬로모·팝·줌·펀치 스케일) |
| **KyryloKuzyk/PrimeTween** | https://github.com/KyryloKuzyk/PrimeTween | 자체(조건 확인) | 고성능 트윈 |
| **villager-dusk/hitfeel** | https://github.com/villager-dusk/hitfeel | MIT | 브라우저에서 히트스톱·셰이크·스파크 타이밍 비교 도구(★6, 소규모 신규 → 참고용) |
| **grapefrukt/juicy-breakout** | https://github.com/grapefrukt/juicy-breakout | Zlib | 「Juice it or lose it」 데모 소스(트윈·스케일·파티클·셰이크) |

---

## 6. 🐙 GitHub 무료·오픈소스 게임 개발 자료 & 큐레이션 저장소

> 2027-01-02 `gh api repos/OWNER/REPO`로 **LICENSE(SPDX)·최근 푸시·★·archived**를 직접 조회한 값입니다. `NOASSERTION`은 GitHub가 판별 못 한 경우로 LICENSE 파일 원문을 따로 읽어 확인했습니다.

### 6-1. 에셋 큐레이션 / Awesome 리스트

| 저장소 | URL | 라이선스 | ★ | 최근 푸시 | 비고 |
|---|---|---|---|---|---|
| **ellisonleao/magictools** | https://github.com/ellisonleao/magictools | **MIT** | 18,177 | 2026-12-11 | 게임 개발 리소스 대백과(그래픽·오디오·툴·코드) |
| **RyanNielson/awesome-unity** | https://github.com/RyanNielson/awesome-unity | **CC0-1.0** | 7,078 | 2025-01-22 | Unity 에셋·리소스 큐레이션 |
| **baba-s/awesome-unity-open-source-on-github** | https://github.com/baba-s/awesome-unity-open-source-on-github | **Unlicense** | 4,492 | 2026-02-02 | Unity 오픈소스 800+ 분류 |
| **insthync/awesome-unity3d** | https://github.com/insthync/awesome-unity3d | **Unlicense** | 2,755 | 2026-12-31 | 분야별 오픈소스 Unity3D 저장소 |
| **StefanoCecere/awesome-opensource-unity** | https://github.com/StefanoCecere/awesome-opensource-unity | **CC0-1.0** | 2,346 | 2026-02-18 | 오픈소스 Unity 패키지 목록 |
| **agmmnn/awesome-blender** | https://github.com/agmmnn/awesome-blender | **CC0-1.0** | 8,276 | 2027-01-01 | Blender 애드온·3D 에셋·튜토리얼(AI/MCP 항목 포함) |
| **dawdle-deer/awesome-learn-gamedev** | https://github.com/dawdle-deer/awesome-learn-gamedev | **CC0-1.0** | 3,673 | 2026-12-19 | 게임 개발 학습 자료 |
| **stevinz/awesome-game-engine-dev** | https://github.com/stevinz/awesome-game-engine-dev | **CC0-1.0** | 1,486 | 2026-12-02 | 엔진 개발 리소스 |
| **Calinou/awesome-gamedev** | https://github.com/Calinou/awesome-gamedev | **CC-BY-SA-4.0** | 3,306 | 2026-08-25 | 무료 소프트웨어·프리 컬처 자료. ⚠️ 목록 자체는 SA — 링크를 참고만 하고 복제하지 말 것 |

### 6-2. Unity 무료 오픈소스 모듈 (`alley-arena` · `LAST LIGHT` Unity)

**대화 · 스토리 (NPC AI 대화 + 분기 서사)**

| 저장소 | URL | 라이선스 | ★ | 최근 푸시 | 비고 |
|---|---|---|---|---|---|
| **inkle/ink** | https://github.com/inkle/ink | **MIT** | 5,211 | 2026-11-16 | 잉크 내러티브 스크립트 + Unity 통합. NPC 대화 분기에 적합 |
| **YarnSpinnerTool/YarnSpinner** | https://github.com/YarnSpinnerTool/YarnSpinner | **MIT** | 2,916 | 2026-12-23 | Yarn Spinner 대화 시스템 |
| **snozbot/fungus** | https://github.com/snozbot/fungus | **MIT** | 1,966 | 2025-01-16 | 인터랙티브 픽션·대화 툴 |
| **mert-dev-acc/NodeBasedDialogueSystem** | https://github.com/mert-dev-acc/NodeBasedDialogueSystem | **MIT** | 899 | 2023-04-28 | 노드 기반 대화 |
| **ashblue/fluid-dialogue** | https://github.com/ashblue/fluid-dialogue | **MIT** | 218 | 2026-03-27 | ScriptableObject 기반 대화 그래프 |
| **shapedbyrainstudios/ink-dialogue-system** | https://github.com/shapedbyrainstudios/ink-dialogue-system | **MIT** | 102 | 2023-11-12 | Ink + Unity 대화 구현 예제 |

**트윈 · 애니메이션**

| 저장소 | URL | 라이선스 | ★ | 최근 푸시 | 비고 |
|---|---|---|---|---|---|
| **annulusgames/LitMotion** | https://github.com/annulusgames/LitMotion | **MIT** | 2,391 | 2026-12-12 | 제로 할당 초고속 트윈(UI·팝·슬로모 연출) |
| **KyryloKuzyk/PrimeTween** | https://github.com/KyryloKuzyk/PrimeTween | **자체 라이선스**(허용 범위 원문 확인) | 2,049 | 2026-11-18 | 고성능 트윈. 상업 게임 바이너리 사용 OK |
| **jeffreylanters/unity-tweens** | https://github.com/jeffreylanters/unity-tweens | **MIT** | 693 | 2025-09-15 | 경량 트윈 엔진 |
| **annulusgames/TweenPlayables** | https://github.com/annulusgames/TweenPlayables | **MIT** | 571 | 2024-03-28 | Timeline 트윈 |

**카메라**

| 저장소 | URL | 라이선스 | ★ | 최근 푸시 | 비고 |
|---|---|---|---|---|---|
| **gasgiant/Camera-Shake** | https://github.com/gasgiant/Camera-Shake | **MIT** | 242 | 2024-08-02 | 카메라 셰이크 |
| **andersonaddo/EZ-Camera-Shake-Unity** | https://github.com/andersonaddo/EZ-Camera-Shake-Unity | **MIT** | 421 | 2020-05-23 | 아카이브됨(참고용) |
| **Unity Cinemachine** | https://github.com/Unity-Technologies/com.unity.cinemachine | 저장소 라이선스 필드 없음 — Unity 패키지(약관 재확인 필요) | 729 | 2026-12-17 | Unity 공식 카메라 패키지(임펄스 셰이크). Code Monkey 2D 강좌에서 사용 |

**셰이더 · 툰 · VFX · 아웃라인**

| 저장소 | URL | 라이선스 | ★ | 최근 푸시 | 비고 |
|---|---|---|---|---|---|
| **ColinLeung-NiloCat/UnityURPToonLitShaderExample** | https://github.com/ColinLeung-NiloCat/UnityURPToonLitShaderExample | **MIT** | 7,929 | 2026-07-02 | URP 툰 라이트 셰이더 학습용 예제(AA 치비 툰) |
| **lilxyzw/lilToon** | https://github.com/lilxyzw/lilToon | **MIT** | 1,670 | 2026-10-20 | 기능 많은 툰 셰이더 |
| **CyberAgentGameEntertainment/NovaShader** | https://github.com/CyberAgentGameEntertainment/NovaShader | **MIT** | 1,689 | 2026-10-07 | URP 파티클용 셰이더 |
| **elringus/sprite-glow** | https://github.com/elringus/sprite-glow | **MIT** | 2,421 | 2025-10-15 | 스프라이트 글로우·HDR 아웃라인 |
| **ChiliMilk/URP_Toon** | https://github.com/ChiliMilk/URP_Toon | **MIT** | 1,356 | 2024-02-16 | URP 툰 셰이더 |
| **you-ri/LiliumToonGraph** | https://github.com/you-ri/LiliumToonGraph | **MIT** | 607 | 2026-11-23 | ShaderGraph URP 툰 |
| **Unity-Technologies/com.unity.toonshader** | https://github.com/Unity-Technologies/com.unity.toonshader | **Unity Companion License** | 1,652 | 2026-12-25 | Unity 공식 Toon Shader |
| **NullTale/OutlineFx** | https://github.com/NullTale/OutlineFx | **MIT** | 99 | 2026-10-22 | URP 2D/3D 외곽선 |
| **daniel-ilett/2d-outlines-urp** | https://github.com/daniel-ilett/2d-outlines-urp | **MIT** | 88 | 2020-05-15 | 2D 스프라이트 외곽선(Shader Graph) |
| **keijiro/Smrvfx** | https://github.com/keijiro/Smrvfx | **Unlicense** | 1,150 | 2022-10-12 | VFX Graph 스킨드 메시 샘플 |

**2D · 아이소 · 타일맵 · 유틸리티**

| 저장소 | URL | 라이선스 | ★ | 최근 푸시 | 비고 |
|---|---|---|---|---|---|
| **Seanba/SuperTiled2Unity** | https://github.com/Seanba/SuperTiled2Unity | **MIT** | 790 | 2026-05-25 | Tiled `.tmx` → Unity 임포터(LL 아이소 맵에 유용) |
| **bababuyyy/unity-isometric-pixel-pipeline** | https://github.com/bababuyyy/unity-isometric-pixel-pipeline | **MIT** | 364 | 2026-05-16 | Unity 6 URP 픽셀 아이소 렌더 파이프라인(툰 셰이딩·GPU 잔디·아웃라인 등). 신규(2026) — 테스트 후 도입 |
| **BlackMATov/unity-iso-tools** | https://github.com/BlackMATov/unity-iso-tools | **MIT** | 124 | 2024-01-11 | 2.5D 아이소 게임 보조 툴 |
| **Unity-Technologies/2d-extras** | https://github.com/Unity-Technologies/2d-extras | **Unity Companion License** | 1,632 | 2026-01-16 | 2D Tilemap Extras(규칙 타일 등) |
| **Unity-Technologies/InputSystem** | https://github.com/Unity-Technologies/InputSystem | **Unity Companion License** | 1,529 | 2026-12-04 | 새 Input System |
| **h8man/NavMeshPlus** | https://github.com/h8man/NavMeshPlus | **MIT** | 2,377 | 2026-11-01 | 2D NavMesh 경로 탐색 |
| **Unity-UI-Extensions/com.unity.uiextensions** | https://github.com/Unity-UI-Extensions/com.unity.uiextensions | **BSD-3-Clause** (LICENSE.md 확인) | 1,759 | 2026-12-02 | Unity UI 확장 컨트롤 |
| **Cysharp/UniTask** | https://github.com/Cysharp/UniTask | **MIT** | 11,350 | 2026-12-22 | 할당 없는 async/await |

### 6-3. 2D/2.5D 픽셀·아이소 툴 & 폰트 GitHub 저장소

| 저장소 | URL | 라이선스 | ★ | 최근 푸시 | 비고 |
|---|---|---|---|---|---|
| **mapeditor/tiled** | https://github.com/mapeditor/tiled | **GPL(앱) / BSD-2(libtiled)** | 13,231 | 2026-12-20 | 타일맵 에디터(아이소 지원) |
| **Orama-Interactive/Pixelorama** | https://github.com/Orama-Interactive/Pixelorama | **MIT** | 11,660 | 2026-12-31 | 픽셀아트·애니메이션 에디터 |
| **LibreSprite/LibreSprite** | https://github.com/LibreSprite/LibreSprite | **GPL-2.0** | 9,138 | 2026-12-25 | 픽셀아트 에디터 |
| **aseprite/aseprite** | https://github.com/aseprite/aseprite | 라이선스 필드 없음 (**유료 EULA**) | 41,960 | 2026-12-30 | 유료($19.99) — 소스는 열람 가능, 재배포 금지 |
| **chr15m/jsfxr** | https://github.com/chr15m/jsfxr | **Unlicense** | 598 | 2026-05-05 | 웹 효과음 생성기 |
| **quiple/galmuri** | https://github.com/quiple/galmuri | **OFL-1.1** | 491 | 2026-10-29 | 갈무리 픽셀 폰트 |
| **neodgm/neodgm** | https://github.com/neodgm/neodgm | **SIL OFL 1.1** (LICENSE.txt) | 425 | 2026-03-18 | Neo둥근모 Pro |
| **orioncactus/pretendard** | https://github.com/orioncactus/pretendard | **SIL OFL 1.1** (LICENSE) | 3,716 | 2026-07-23 | Pretendard |
| **naver/d2-coding-font** | https://github.com/naver/d2-coding-font | **OFL-1.1** | 2,311 | 2026-10-26 | D2 Coding |
| **hurss/fonts** | https://github.com/hurss/fonts | **MIT** (README FAQ·눈누 기준, 저장소 필드 Other) | 218 | — | 도스고딕·도스명조·도스샘물 등 |

### 6-4. 웹/HTML5 액션 RPG·아레나 오픈소스 참고작 & 엔진 (가벼운 참고 코드)

**엔진·프레임워크**

| 저장소 | URL | 라이선스 | ★ | 최근 푸시 | 비고 |
|---|---|---|---|---|---|
| **phaserjs/phaser** | https://github.com/phaserjs/phaser | **MIT** | 41,256 | 2026-12-31 | HTML5 2D 게임 프레임워크(가장 널리 쓰임) |
| **KilledByAPixel/LittleJS** | https://github.com/KilledByAPixel/LittleJS | **MIT** | 4,486 | 2026-12-31 | 초경량 2D/3D HTML5 엔진, 의존성 없음 |
| **kaplayjs/kaplay** | https://github.com/kaplayjs/kaplay | **MIT** | 1,865 | 2026-12-30 | Kaboom 후속(게임 라이브러리). replit/kaboom은 MIT·아카이브 |
| **pixijs/pixijs** | https://github.com/pixijs/pixijs | **MIT** | 49,417 | 2026-12-23 | 2D 렌더링 엔진 |
| **excaliburjs/Excalibur** | https://github.com/excaliburjs/Excalibur | **BSD-2-Clause** | 2,405 | 2027-01-01 | TypeScript 2D 게임 엔진 |
| **melonjs/melonJS** | https://github.com/melonjs/melonJS | **MIT** | 6,591 | 2027-01-01 | HTML5 2D/3D 엔진 |
| **godotengine/godot** | https://github.com/godotengine/godot | **MIT** | 123,389 | 2026-12-27 | 오픈소스 엔진 |
| **godotengine/godot-demo-projects** | https://github.com/godotengine/godot-demo-projects | **MIT** | 10,072 | 2026-12-11 | 공식 데모 프로젝트 모음 |
| **4ian/GDevelop** | https://github.com/4ian/GDevelop | **MIT** (코어·엔진·IDE·익스텐션; 이름·로고는 별도) | 30,863 | 2027-01-01 | 노코드 2D/3D 엔진 |

**참고작 (코드 구조만 참고 — 라이선스 확인 필수)**

| 저장소 | URL | 라이선스 | ★ | 최근 푸시 | 비고 |
|---|---|---|---|---|---|
| **mozilla/BrowserQuest** | https://github.com/mozilla/BrowserQuest | **MPL-2.0 (코드)** | 9,365 | 2023-07-14 | 2011년 HTML5 멀티플레이 액션 RPG 실험(아카이브). 에셋 라이선스는 별도 확인 |
| **tlmader/theodoric** | https://github.com/tlmader/theodoric | **라이선스 없음** | 86 | 2023-10-16 | Phaser 2D 탑다운 액션 RPG. ⚠️ 라이선스 파일 없음 — **복사 금지, 구조 참고만** |
| **Brackeys/Boss-Battle** | https://github.com/Brackeys/Boss-Battle | **라이선스 없음** | 66 | 2020-01-24 | 보스 FSM 튜토리얼 프로젝트 파일. ⚠️ 라이선스 미명시 — 학습 참고용 |
| **grapefrukt/juicy-breakout** | https://github.com/grapefrukt/juicy-breakout | **Zlib** | 698 | 2017-03-24 | Juice it or lose it 데모(연출 효과 소스) |

### 6-5. GitHub에서 라이선스 안전하게 고르는 팁

- 검색 필터: `license:mit`, `license:cc0-1.0`, `license:apache-2.0`, `license:unlicense`, `license:bsd-3-clause` (GitHub 코드 검색 문법)
- 확인 명령: `gh api repos/OWNER/REPO --jq '{license: .license.spdx_id, stars: .stargazers_count, pushed: .pushed_at, archived: .archived}'`
- `NOASSERTION`/`none`이면 LICENSE 파일 원문 확인 (예: PrimeTween 자체 라이선스, 2d-extras = Unity Companion License, neodgm = OFL 1.1, tiled = GPL+BSD)
- 최근 푸시가 2년 이상 전이면 아카이브 여부와 이슈 상태 확인 후 도입

---

## 7. 📺 추천 유튜브 채널 & 핵심 튜토리얼 (`LAST LIGHT` / `alley-arena` 맞춤)

> 이 절의 모든 영상은 `web_search` 결과에서 **제목·채널·URL·게시일·길이**가 확인된 것만 수록했습니다. 확인할 수 없는 채널·영상은 넣지 않았습니다.

### 7-1. Unity 2.5D / 아이소메트릭(Isometric) 월드·타일·Depth Sorting·카메라

| 영상 / 채널 | URL | 게시·길이 | 핵심 내용 |
|---|---|---|---|
| **C0 — Unity Isometric Tilemap Tutorial: E02 Multiple Layers & Camera Controller** | https://www.youtube.com/watch?v=pR6CU-J__kQ | 2020-08-23 · 13:41 | Isometric Z as Y 레이어(바닥·건물 분리), Z값 brush로 높이 표현, **Sprite Sort Point = Pivot(발밑 정렬)**, 카메라 팬·줌 |
| **AdamCYounis — Pixel Art Class – Isometric Tile Basics!** | https://www.youtube.com/watch?v=OqwQBWEzcxU | 2021-03-27 · 25:55 | 아이소 타일 제작·타일셋·고저차(엘리베이션)·하프 스텝 기초 |
| **Unity 공식 블로그 — Isometric 2D environments with Tilemap** | https://unity.com/blog/engine-platform/isometric-2d-environments-with-tilemap | 2019-03-18 | Transparency Sort Axis `(0,1,0)`, Z as Y에서 Z 정렬값 `-0.26` 공식, 레이어 정렬 |
| **Unity 매뉴얼 — Create an isometric tilemap** | https://docs.unity3d.com/Manual/tilemaps/work-with-tilemaps/isometric-tilemaps/create-isometric-tilemap.html | 최신 | PPU = 타일 폭, 커스텀 피벗, Custom Axis Sort, Isometric vs Isometric Z as Y |
| **Code Monkey — COMPLETE Camera System in Unity! (Move, Rotate, Zoom, Edge Scrolling, 3D and 2D)** | https://unitycodemonkey.com/video.php?v=pJQndtJ2rk0 | 2022-08-09 | 탑다운 액션용 카메라 이동·회전·줌 3방식(전략·타이쿤·탑다운 액션용) |
| **Chris' Tutorials — 2D Top Down Pixel Art RPG Game Dev in Unity 2022 ~ Crash Course for Beginners** | https://www.youtube.com/watch?v=7iYWpzL9GkM | 2022-01-14 · 1:29:52 | 픽셀 임포트(Point 필터·압축 None), **Pixel Perfect Camera**, 타일맵, 검 공격·피해 처리, Cinemachine(무료 Mystic Woods 사용 — 상업 시 유료 라이선스 주의) |

### 7-2. 타격감(Game Feel / Juice) — 히트스톱·카메라 셰이크·피격 플래시·예고선

| 영상 / 채널 | URL | 게시·길이 | 핵심 내용 |
|---|---|---|---|
| **Masahiro Sakurai on Creating Games — Stop for Big Moments! [Design Specifics]** | https://www.youtube.com/watch?v=OdVkEOzdCPw | 2022-08-24 · 4:19 | 히트스톱 개념, **"boss stop"**(보스 격파 순간 정지 + 화면 플래시), 슬로모는 짧게 주고 원래 속도로 복귀해야 더 강조됨 |
| **Masahiro Sakurai on Creating Games — Eight Hit Stop Techniques [Design Specifics]** | https://www.youtube.com/watch?v=tycbMSjDDLg | 2022-12-09 · 5:32 | ① 맞는 쪽을 더 크게 흔들기 ② 판정(히트박스)은 흔들지 않기 ③ 지상=수평·공중=전방향 진동 ④ 진폭은 서서히 수렴 ⑤ 공격력에 계수 곱해 히트스톱 크기 제어 ⑥ 피격 포즈로 ~4프레임 보간 ⑦ 공격자는 극미세 이동(검 끝이 스르륵) ⑧ 카메라 거리에 따라 진폭 변화 |
| **Jan Willem Nijman – Vlambeer – "The art of screenshake" at INDIGO Classes 2013** (Dutch Game Garden) | https://www.youtube.com/watch?v=AJdEqssNZ-U | 2013-12-16 · 44:09 | 30가지 트릭: 큰 총알, 머즐 플래시, **임팩트 이펙트**, 피격 시 흰 플래시+포즈 변화, 넉백, 스크린 셰이크, **20ms 슬립(히트스톱)**, 총 반동, 탄피 잔존 등 |
| **Game Maker's Toolkit — Secrets of Game Feel and Juice** | https://www.youtube.com/watch?v=216_5nu4aVQ | 2015-02-17 · 5:19 | 셰이크·히트스톱·흰 플래시·넉백·사운드·카메라 프레이밍·"크게 만들기" 등 정리 |
| **grapefrukt — Juice it or lose it (Martin Jonasson & Petri Purho)** | https://www.youtube.com/watch?v=Fy0aCDmgnxg | 2012-05-24 · 15:38 | 트위닝/이징, 스쿼시·스트레치, 파티클, **스크린 셰이크**, 사운드, 캐릭터 눈·표정까지 — 소스: https://github.com/grapefrukt/juicy-breakout (Zlib) |
| **Gabriel Aguiar Prod. — Unity VFX Graph – Hits and Impact Effects Tutorial** | https://www.youtube.com/watch?v=jSIan1cEYTI | 2020-12-01 · 11:58 | 임팩트 구성: 플래시 + 십자 플레어 + 스파크 + **데칼(바닥 흔적)**. "만족스러운 타격감" 목적 명시 |
| **Gabriel Aguiar Prod. — Unity VFX Graph – Impact Effect Tutorial** | https://www.gabrielaguiarprod.com/tutorials (2026-07 목록 확인) | 2026-07 | 트라이앵글 임팩트 + 빔 임팩트 + **쇼크웨이브** + Material Maker 텍스처 |
| **Sirhaian — Unity VFX Tutorials – 04 – Basics (Hit)** | https://www.youtube.com/watch?v=0YlBinFC9So | 2016-09-01 · 22:59 | 히트 이펙트 기초(글로우·쇼크웨이브·스파크). ⚠️ 구버전 Unity 5.4 + 유료 플러그인 사용 |

### 7-3. 픽셀 아트 입문 / 명암·외곽선 통일 (주인공 수준으로 톤 맞추기)

| 영상 / 채널 | URL | 게시·길이 | 핵심 내용 |
|---|---|---|---|
| **AdamCYounis — Pixel Art Class – Lighting & Shading Basics** | https://www.youtube.com/watch?v=u7v4uEDwW9o | 2020-06-30 · 8:55 | 빛 방향 고정(탑라이팅), 제한 팔레트 명암 분배(정규분포), 스페큘러·림 라이트 — LL의 "어두운 외곽선 + 3단 명암" 통일과 직결 |
| **AdamCYounis — An Aseprite Crash Course In 30 Minutes** | https://www.youtube.com/watch?v=59Y6OTzNrhk | 2021-02-07 · 31:46 | 아웃라인 교체(25:50), Shading 모드로 팔레트 한 단계씩 밀어 칠하기 |
| **AdamCYounis — Pixel Art Class 플레이리스트 (60편)** | https://www.youtube.com/playlist?list=PLLdxW--S_0h4dlWUpl-TzBp-ulqK3NiM_ | — | 애니메이션·팔레트·캐릭터 등 |
| **AdamCYounis 채널** | https://www.youtube.com/channel/UC08QfQDLAd9D7aYPFgBUIng | 303K 구독 | — |
| **Brandon James Greer — Getting Started with Pixel Art! 플레이리스트 (15편)** | https://www.youtube.com/playlist?list=PLxfQIomHccxvoTON6hXhfZyAUdFXd-z1P | — | Hue Shifting, **Modular Isometric Pixel Art**, How to "Proofread" Your Pixel Art, Health Bar Design 등 |
| **Brandon James Greer 채널** | https://www.youtube.com/@bjgpixel | 339K 구독 | — |

**톤 통일 요약(제안)**: 광원 방향 1개 고정 → 제한 팔레트에서 3단 명암(밝음·몸통·어두움) → 주인공과 동일한 어두운 갈색/네이비 외곽선 → 적·NPC·임시 에셋에 같은 색조(채도 낮춤) 적용. `docs/last-light-design.md`의 개선 방향과 동일한 원리(AdamCYounis 명암 강의 기반).

### 7-4. 보스 패턴 · FSM/행동트리 설계 & NPC 대화

| 영상 / 채널 | URL | 게시·길이 | 핵심 내용 |
|---|---|---|---|
| **Brackeys — How to make a BOSS in Unity!** | https://www.youtube.com/watch?v=AD4JIXQDw0s | 2020-01-26 | Animator를 FSM으로 쓰는 보스 AI: Intro→Run→Attack, **2페이즈(IsEnraged)**, 애니메이션 이벤트로 데미지 프레임 맞추기(선딜·타격 타이밍) |
| **LlamAcademy — How to Make a State Machine for Enemy AI (AI Series Part 11)** | https://www.youtube.com/watch?v=3hXkdARwREo | 2021-04-20 | NavMesh 기반 순찰·추적·공격 상태 머신 |
| **Blackthornprod — HOW TO MAKE A BOSS BATTLE WITH UNITY & C# – TUTORIAL** | https://www.youtube.com/watch?v=cXefXSD2SM0 | 2018-08-23 | 보스 다단계 패턴 구현 |
| **jluevanos — Simple Boss AI with Finite State Machines in Unity** | https://www.youtube.com/watch?v=ORdBhALduJo | 2022-11-21 | 유니티 FSM 보스전 |
| **Code Laboratory — Learn Unity 2D: Vampire Survivors-Like (Full Game Tutorial)** | https://www.youtube.com/watch?v=SSHdoGSLsOA | 2025-01-09 · 5:10:20 | 아레나형 구조 참고: 웨이브 스포너, 보스, **데미지 숫자 팝업**, 경험치·레벨업, 무기 레벨, 스프라이트 정렬 (`alley-arena`·LL 전투 루프 참고) |
| NPC 대화 시스템 | §6-2의 Ink·Yarn Spinner·Fungus 문서 참조 | — | 이번 조사에서 한국어/영어 대화 시스템 영상은 개별 검증된 것만 수록(추가 시 URL 확인 필요) |

### 7-5. Unity VFX · 셰이더 · 무료 툴

| 영상 / 채널 | URL | 게시·길이 | 핵심 내용 |
|---|---|---|---|
| **Gabriel Aguiar Prod. 채널** | https://www.youtube.com/@GabrielAguiarProd (152K) · https://www.gabrielaguiarprod.com/tutorials | — | VFX Graph·Shader Graph 튜토리얼 다수: Muzzle Flash, Portal(https://www.youtube.com/watch?v=z5uJA4Ay-Po, 2026-07-22 · 18:51), Chain Lightning, Claw Attack, Character Trail, Fullscreen Shader, Level Up Effect 등 |
| **Sirhaian — Unity VFX Tutorials – 04 – Basics (Hit)** | https://www.youtube.com/watch?v=0YlBinFC9So | 2016-09-01 · 22:59 | 파티클 시스템으로 히트 이펙트 만들기(구버전) |

### 7-6. 한국어 채널

| 영상 / 채널 | URL | 게시·길이 | 핵심 내용 |
|---|---|---|---|
| **골드메탈 — 📚 유니티 기초 강좌 플레이리스트 (88편)** | https://www.youtube.com/playlist?list=PLO-mt5Iu5TeYI4dbYwWP8JqZMC9iuUIW2 | 212만 회 | 2D 플랫포머, **탑다운 2D RPG(도트 타일맵·쯔꾸르식 액션·대화 UI·대화 시스템·퀘스트·세이브, B20~B26)**, 탑다운 슈팅 등 |
| **골드메탈 — 2D 플랫포머 – 프로젝트 준비하기 [유니티 기초 강좌 B13]** | https://www.youtube.com/watch?v=v_Y5FH_tCpc | 2019-08-08 · 25:54 | 픽셀아트 임포트(필터 Point, 압축 None), 스프라이트·렌더 순서·물리 기초 + 에셋 다운로드 |

### 7-7. 입문 · 종합

| 영상 / 채널 | URL | 게시·길이 | 비고 |
|---|---|---|---|
| **Brackeys — How to make a 2D Game in Unity** | https://www.youtube.com/watch?v=on9nwbZngyw | 2018-07-08 · 14:27 | Unity 2D 워크플로 개요. 채널: https://www.youtube.com/channel/UCYbK_tjZ2OrIZFBvU6CCMiA |
| **Code Monkey — Learn Unity 2D Beginner FREE COMPLETE Course (Unity Tutorial 2026)** | https://www.youtube.com/watch?v=nGKd4yTP3M8 | 2025-08-11 · 5:31:04 | URP 2D 전체 강좌: 물리·SpriteShape·Cinemachine·정렬 순서·UI·사운드·폴리싱. 채널: https://www.youtube.com/@CodeMonkeyUnity/videos |
| **Brackeys — How to make a Video Game – Getting Started (Unity)** | https://www.youtube.com/watch?v=j48LtUkZRjU | 2017-01-22 · 3:21 | 엔진 선택·입문 가이드 |

---

## 8. ✅ AI 생성 에셋 · 폰트 · 재배포 라이선스 체크리스트

1. **라이선스 원문 먼저 확인** — 다운로드 전에 페이지의 라이선스 문구와 LICENSE 파일을 읽고, 확인일·원문을 `docs/asset-credits/`에 저장(라이선스는 변경될 수 있음).
2. **등급 구분**: CC0/PD = 제약 없음 · CC-BY = 크레딧 필수 · CC-BY-SA/NC = 상업 게임 회피 · GPL/AGPL = 에셋 사용 지양.
3. **"무료 버전"이 비상업 전용인 경우가 많음** — Sprout Lands·Mystic Woods처럼 free는 NC, paid만 상업 허용. 다운로드 페이지의 라이선스 섹션을 반드시 읽기.
4. **"게임 포함 OK, 에셋 파일 단독 재배포 금지"** (Mixamo · Tiny Swords · Quaternius QAL · PrimeTween · Peritune · OpenTracks · OGA 항목 등) — 빌드에서 원본 PNG/FBX/MP3가 그대로 추출되지 않도록 패키징(Resources 폴더·스트리밍 에셋 노출 주의).
5. **GPL/AGPL은 도구와 에셋을 구분** — Blender·Tiled·LibreSprite는 앱만 GPL이라 산출물(모델·맵·스프라이트)은 자유(Blender 문서 명시). GPL/AGPL *에셋*이나 코드 라이브러리는 게임 전체 라이선스에 영향을 주므로 사용 지양.
6. **Unity Companion License**(Input System·2D Extras·Toon Shader 등) — Unity 의존 프로젝트에서만 사용. **Unity Asset Store EULA**는 무료 에셋에도 적용 — **공식 EULA 원문 재확인 필요**.
7. **AI 생성/보조 에셋 구분**:
   - `No generative AI was used` 배지: Kestrelwick·PixelSpark·PixelForge·Cole Foster·Ninja Adventure·Tiny Swords 등.
   - `AI Assisted`: PtDesigns Town Environments(이미지 AI 보조), 일부 코드 생성 VFX(Emberpop·Spellspark·PixelSpark 등은 "AI가 쓴 파이썬 코드로 절차 생성, 이미지 생성 AI 미사용"이라고 명시).
   - **AI 생성물은 저작권 보호가 불확실** → 스팀 등 플랫폼 출시 시 AI 콘텐츠 고지 정책 확인 **(공식 페이지 재확인 필요)**. AI 이미지 생성 모델로 만든 스프라이트는 상업 출시 리스크를 별도 검토.
   - Mixamo·Freesound 등은 AI 학습 이용 금지/제한 조항 — AI로 재생성·학습하지 않기.
8. **폰트**: OFL은 게임 임베딩·상업 사용 가능, 예약 폰트명(Reserved Font Name)을 유지한 수정 배포는 이름 변경 필요, 폰트 파일 자체 유료 판매 금지. MIT/PD 폰트는 저작권 고지·출처 표기 조건 확인. 게임 빌드에 폰트 원본 파일이 그대로 노출되지 않게.
9. **크레딧 기록 양식(OGA FAQ 권장)**: `"에셋명" by 작가명 licensed 라이선스: 원본 URL` — 게임 내 Credits 화면 + `docs/asset-credits.md` + 스토어 페이지에 동일하게 기재.
10. **크레딧이 필요 없는 CC0도 출처를 메모** — 나중에 라이선스 분쟁·교체 시 추적용. `docs/asset-credits.md`에 파일별 출처·다운로드일·라이선스 스크린샷을 남기기.

---

## 9. 📌 부록 — 이번 조사에서 확인된 "계획서와 다른 점" & 재확인 필요 목록

**계획서 예시와 실제가 달랐던 것**
- **둥근모꼴(DungGeunMo)**은 SIL OFL이 아니라 **Public Domain**(둥근모꼴+ Fixedsys, noonnu 250 명시). OFL 1.1인 픽셀 한글 폰트는 **Galmuri·Neo둥근모 Pro**.
- **Mystic Woods·Sprout Lands 무료 버전은 비상업 전용** — CC0 팩 예시로 쓰면 위험. 상업용은 각 $3.99 유료 버전.
- **Tiny Swords는 CC0가 아니라 자체 라이선스**(상업 OK·크레딧 불필요·재배포/재판매 금지). 구버전 파일에만 `CC0 Licensed` 문구.
- **Quaternius는 전체 CC0가 아니라 "키트별 CC0 또는 QAL"** — 팩 페이지마다 확인.
- **FreePD.com은 2025년 폐쇄**, SubspaceAudio 「1000 Retro Sound Effects」는 CC BY 4.0 + 유료($29.90).
- **Poly Pizza는 사이트 전체 CC0가 아님** — 모델별 CC0/CC-BY 3.0.

**공식 페이지 재확인 필요(이번에 원문을 끝까지 확인 못 한 항목)**
- Adobe Mixamo Additional Terms(AI/ML 학습 금지 조항) 원문 — 커뮤니티 FAQ·3자 정리 기반
- ~~Unity Asset Store Standard EULA 원문~~ → **2027-01-02 §10 조사에서 원문 확인 완료** (`unity.com/legal/as-terms`, 2024-12-04 개정판 + `assetstore.unity.com/browse/eula-faq`)
- ~~Unity Cinemachine 라이선스(저장소 license 필드 없음)~~ → **확인 완료**: 패키지 `LICENSE.md`·문서에 **Unity Companion License** 명시(§10-5)
- Tiled로 만든 맵 파일의 라이선스 귀속(Tiled 공식 FAQ)
- 스팀 등 플랫폼의 AI 생성 콘텐츠 고지 의무
- hurss/fonts 저장소 메타데이터 라이선스(Other) vs README의 MIT — README FAQ가 공식 안내
- KayKit의 다른 팩(Adventurers·Animations 외) 라이선스 — 각 팩 페이지 확인 필요

---

## 10. 🛒 Unity Asset Store 무료 추천 팩 (`LAST LIGHT` / `alley-arena`용)

> **확인일**: 2027-01-02 (KST). 아래 모든 팩의 **가격(`FREE`)·평점·퍼블리셔·라이선스 표기(`Standard Unity Asset Store EULA` 또는 `Non standard EULA`)·렌더 파이프라인 호환**은 이 날짜에 `assetstore.unity.com` 개별 패키지 페이지 원문에서 확인했습니다. 페이지에 없던 항목은 `(재확인 필요)`로 적었습니다.
> **표기**: 평점은 `별점 (평가 수)` — 별점이 안 잡힌 항목은 `(평가 수)`만. `URP`/`Built-in`/`HDRP`는 각 페이지의 *Render pipeline compatibility* 표 기준.
> **용도**: `LL` = LAST LIGHT(2.5D 아이소 픽셀 액션 RPG) · `AA` = alley-arena(3D 아레나) · `공통`

### 10-0. 먼저 읽기 — Unity Asset Store EULA 핵심 (2027-01-02 원문 확인)

- **원문**: https://unity.com/legal/as-terms (Last updated: **December 4, 2024**, Appendix 1 = Standard Unity Asset Store EULA) · FAQ: https://assetstore.unity.com/browse/eula-faq
- ✅ **상업 게임 빌드에 포함 OK** — EULA 2.2.1: 에셋을 *Licensed Product*의 내장 구성요소로 통합(에셋이 제품의 상당 부분을 차지하지 않을 것), 제품과 함께 배포, 수익화(인앱 결제 포함) 허용. FAQ 원문: "Can I use assets commercially? Yes. As long as the asset is embedded and integrated into your game (or other digital product)…"
- ❌ **원본 파일 단독 재배포 금지** — EULA 2.2.1.1(d): 이 EULA가 명시 허용한 범위 밖의 복제·배포·재판매·재라이선스 금지. FAQ: "Only to the extent that assets are embedded or incorporated into a game or digital product" — **사용자가 에셋을 따로 추출·다운로드할 수 있게 설계된 제품은 '통합'으로 보지 않음**. → 원본 PNG/FBX/WAV/`.unitypackage`를 그대로 공유·판매·공개 저장소에 올리기 금지.
- ⚠️ **AI 학습 금지 (2024-12-04 신설)** — EULA 2.2.1.1(g): 제공자/Unity의 명시 동의 없이 에셋을 AI·ML 학습 데이터셋이나 입력으로 쓰기(수집·추출·스크래핑 포함) 금지.
- 🔑 **`License type: Extension Asset`** — 1인 1시트 라이선스. 한 사용자가 **최대 2대 PC**까지만 설치·사용(§2.3.2 · FAQ "If the license type is 'Extension,' … buy and assign a seat for each person in your project where this asset is installed"). 혼자 쓰는 정민님은 그대로 OK, **협업자가 각자 설치하면 그 사람도 자기 시트 필요**. (`Single Entity`/`Multi Entity`와는 다른 구분)
- ⚠️ **`Non-standard EULA` 표시** = Unity Companion License 등 별도 조건(예: Starter Assets·Cinemachine·VFX Graph — "Unity 의존 프로젝트에서만 사용 가능"). **Asset Store 페이지의 License agreement 줄을 꼭 읽기.** Restricted Asset 표시가 있으면 Restricted Asset Terms가 우선 — 이 문서 §10에 적은 팩들은 확인일 기준 Restricted 표시 없음.
- **크레딧(출처 표기)**: Standard EULA에는 CC-BY 같은 의무 표기 없음. 단 일부 퍼블리셔가 **페이지 설명에서** 자발적 출처 표기를 요청(예: Goldmetal·GWriterStudio) → §8-9 양식으로 `docs/asset-credits.md`에 남기기.

### 10-1. 💥 VFX · 파티클 · 타격 이펙트 (최우선 — 임팩트·연출)

| 이름 | URL | 퍼블리셔 | 가격 · 평점 | 라이선스(유형) | 파이프라인 호환 | 용도 · 한 줄 포인트 |
|---|---|---|---|---|---|---|
| **Cartoon FX Remaster Free** | https://assetstore.unity.com/packages/vfx/particles/cartoon-fx-remaster-free-109565 | Jean Moreno | FREE · 4.9 (467) | Standard EULA / Extension Asset | Built-in·URP (HDRP ✗; 2022.x·2023.x·Unity 6 최신 URP 추가 호환 명시) | **LL·AA 1순위.** 12.8 MB, R 1.5.1(2025-12-18). 카툰풍 파티클 프리팹(상용 4팩에서 발췌). 2D·3D, 모바일·데스크톱. 카메라 셰이크·애니 라이트·UV 디스토션 셰이더·HDR 블룸 |
| **War FX** | https://assetstore.unity.com/packages/vfx/particles/war-fx-5669 | Jean Moreno | FREE · 4.7 (345) | Standard EULA / Extension Asset | Built-in·URP (6000.2.9f1 기준; HDRP 미표기) | 8.0 MB, v1.8.1(2026-07-01). 폭발(지면·대형·공중·지뢰·핵)·화염·머즐플래시·**총탄 임팩트(콘크리트/금속/나무/모래/흙)**·연기 40+종(변형 포함 80+). **2D·3D 지원 명시.** CFX Spawn System(풀링) 포함 → 히트 폭발·충격 연출 |
| **Particle Pack \| Starter Assets** | https://assetstore.unity.com/packages/vfx/particles/particle-pack-starter-assets-127325 | Unity Technologies | FREE · (358) | 페이지 표기 **Standard EULA / Extension Asset**, 설명문에는 "Unity Companion License" | 2022.3·6000.x: URP / 2021.3: Built-in | 160.2 MB, v4.0(2026-12-31). Unity 공식 예제: 불·폭발·얼음·디졸브. ⚠️ 임포트 시 프로젝트 세팅 덮어쓰기 프롬프트 → **빈 프로젝트에서 먼저 임포트** 후 필요한 것만 복사 |
| **Magic Effects FREE** | https://assetstore.unity.com/packages/vfx/particles/spells/magic-effects-free-247933 | Hovl Studio | FREE · 5.0 (62) | Standard EULA / Extension Asset | Built-in·URP·HDRP (2022.3.12 / 2021.3.15; SRP는 표준 업그레이드 툴로 변환) | 36.4 MB, v1.6(2025-06-04). 매직서클 4·오라 7·**히트 7**·포탈 4·AoE 11·폭발 3·스파크 18·**슬래시 6**·실드 3·연기 9·환경 4. 보스 스킬·피격에 최적 |
| **Free Quick Effects Vol. 1** | https://assetstore.unity.com/packages/vfx/particles/free-quick-effects-vol-1-304424 | Gabriel Aguiar Prod | FREE · 4.8 (25) | Standard EULA / Extension Asset | Built-in·URP·HDRP (2022.3.43) | 19.9 MB, v1.0(2024-12-06). **30종**: 폭발 3·화염·화염방사 2·번개 2·머즐플래시 2·포탈 2·투사체 2·메테오 2·쇼크웨이브·스파크·연기·치유 2·실드·임플로전·하이퍼드라이브·루트드랍 2·비 2·토네이도. 원/플레어/불꽃 텍스처 포함 → 재활용 소스 |
| **Hit Effects FREE** | https://assetstore.unity.com/packages/vfx/particles/hit-effects-free-284613 | Matthew Guz | FREE · 4.6 (7) | Standard EULA / Extension Asset | Built-in·URP (HDRP ✗; 2022.3.10) | 12.4 MB, v1.2.0(2025-05-28). **타격 순간용 프리팹 10종**(기본 4 + 불·얼음·번개·마법·그림자·하트 6). 원소별로 데미지 타입을 UI 없이 구분. ⚠️ 포스트프로세싱(블룸) 켜야 제 모습(readme) |
| **Slash Effects FREE** | https://assetstore.unity.com/packages/vfx/particles/spells/slash-effects-free-295209 | Matthew Guz | FREE · (평가 없음, 즐겨찾기 336) | Standard EULA / Extension Asset | Built-in·URP (HDRP ✗; 2022.3.10) | 12.9 MB, v1.0.1(2024-09-18). 슬래시 5종(단타·이연격·화염 슬래시). 위 Hit Effects와 같은 제작자 → 톤 통일 |
| **Free Slash VFX** | https://assetstore.unity.com/packages/vfx/shaders/free-slash-vfx-309498 | MaykerStudio | FREE · 4.7 (6) | Standard EULA / Extension Asset | **URP** (2021.3.45 / 6000.0.34; HDRP는 "셰이더 그래프 타깃 수정 필요", BIRP 변환은 디스토션 주의) | 13.1 MB, v1.0(2025-05-05). 커스텀 셰이더 슬래시(글로우·색·속도 조절, 히트와이즈 디스토션), 해크앤슬래시·액션 RPG용 드래그앤드롭 프리팹 |
| **Free Fire VFX - URP** | https://assetstore.unity.com/packages/vfx/particles/fire-explosions/free-fire-vfx-266226 | Vefects | FREE · 4.8 (38) | Standard EULA (라이선스 유형 줄은 재확인 필요) | **URP 전용** (2021.3.26+) | 8.9 MB, v1.0.2026.1(2026-09-13). 불 15종(대/중/소 × 심플/스모크, 바닥 불 2종) + **루핑 불 SFX** 포함. Built-in판 266227, HDRP판 239742 별도 |
| **Hyper Casual FX** | https://assetstore.unity.com/packages/vfx/particles/hyper-casual-fx-200333 | Lana Studio | FREE · 5.0 (37) | Standard EULA / Extension Asset | Built-in·URP·HDRP (2019.4.28) | 963 KB, v1.1.0(2022-01-20). 모바일 최적화(256–128 px, 모바일 셰이더): 영역 5·컨페티 2·먼지·플래시 8·샤인 3·스파클·물 2. 저사양·모바일 타격/획득 연출 |

### 10-2. 🌳 3D 환경 · 툰·판타지 소품 (`alley-arena` / 3D 프로토타입)

| 이름 | URL | 퍼블리셔 | 가격 · 평점 | 라이선스(유형) | 파이프라인 호환 | 용도 · 한 줄 포인트 |
|---|---|---|---|---|---|---|
| **KayKit - Free Sample Pack (for Unity)** | https://assetstore.unity.com/packages/3d/environments/kaykit-free-sample-pack-for-unity-290681 | Kay Lousberg | FREE · (12) | Standard EULA / Extension Asset | Built-in·URP (HDRP ✗; 2022.3.22) | 25.7 MB, v1.2.0(2025-12-10). 마네킹 2종(리깅·Mecanim Humanoid) + **애니메이션 161개**(전투·이동·회피·시뮬레이션·도구) + 환경/소품 12 + 프리팹 14·데모씬. 유료 KayKit 캐릭터와 리그/클립 이름 호환 → 프로토타입 뼈대용 |
| **POLYGON - Starter Pack - Art by Synty** | https://assetstore.unity.com/packages/3d/environments/polygon-starter-pack-art-by-synty-156819 | Synty Studios | FREE · (53) | Standard EULA / Extension Asset | URP·Built-in (HDRP ✗; 2022.3.56) | 109.4 MB, v1.2.1(2026-08-18). 로우폴리 캐릭터(애니 없음)·소품·환경·데모씬. POLYGON 시리즈와 톤 일치 |
| **Low-Poly Simple Nature Pack** | https://assetstore.unity.com/packages/3d/environments/landscapes/low-poly-simple-nature-pack-162153 | JustCreate | FREE · (130) | Standard EULA / Extension Asset | Built-in·URP·HDRP (2020.3+) — 파이프라인별 `.unitypackage` 제공 | 1.9 MB, v1.24(2023-05-06). 로우폴리 자연 프리팹 24, 텍스처 1장(1024). 가장 가볍고 빠른 배경 소품 |
| **Low Poly Environment - Nature Free - LOWPOLY MEDIEVAL FANTASY SERIES** | https://assetstore.unity.com/packages/3d/environments/low-poly-environment-nature-free-lowpoly-medieval-fantasy-series-187052 | Polytope Studio | FREE · 4.9 (114) | Standard EULA / Extension Asset | Built-in·URP (URP 12/14/16/17, HDRP ✗; 2022.3.62) | 51.6 MB, v1.1.2(2026-05-14). 판타지 나무 139종(+베기/그루터기/통나무)·식물·바위·광석·다리·지형 텍스처. 10,960 즐겨찾기 |
| **Ultimate Nature – Starter** | https://assetstore.unity.com/packages/3d/environments/landscapes/ultimate-nature-starter-176906 | Innerverse Interactive | FREE · (33) | Standard EULA / Extension Asset | **URP 전용, Unity 6+** (6000.5.3; Built-in·HDRP ✗) | 163.9 MB, v1.3.0(2026-08-06). 스타일라이즈드 모듈러 자연 27종(LOD·콜라이더·색 커스터마이즈). 최신이지만 URP·Unity 6 전용인 점 주의 |
| **Fantasy Skybox FREE** | https://assetstore.unity.com/packages/2d/textures-materials/sky/fantasy-skybox-free-18353 | Render Knight | FREE · (756) | Standard EULA / Extension Asset | Built-in·URP·HDRP (2021.3.0+) | 129.9 MB, v1.6.5(2024-10-13). 큐브맵 18 + 파노라마 32(낮/밤/달/비/눈/일출/일몰). 아레나 배경 하늘 |
| **SimplePoly City - Low Poly Assets** | https://assetstore.unity.com/packages/3d/environments/simplepoly-city-low-poly-assets-58899 | VenCreations | FREE · (66) | Standard EULA / Extension Asset | SRP 표기 없음(2017년 패키지, Built-in 기준 — URP 변환 필요 여부 재확인 필요) | 3.4 MB, v1.2.3(2017-04-06). 도시 건물 20+·차량 42·도로 타일·가로등/표지판/벤치·나무 — `alley-arena` 도시 배경 프로토타입용 |
| **Nature Starter Kit 2** | https://assetstore.unity.com/packages/3d/environments/nature-starter-kit-2-52977 | Shapes | FREE · (1420) | (라이선스 줄 재확인 필요 — Standard EULA로 보임) | (SRP 표기 재확인 필요) | 67.5 MB, v1.0(2016-01-14). 나무 4·관목 6·지면/풀 텍스처·간단 스카이박스. 34,767 즐겨찾기 — 최다 다운로드 무료 자연팩 |

### 10-3. 🕯️ 2D · 아이소메트릭 · 픽셀 (`LAST LIGHT`용)

| 이름 | URL | 퍼블리셔 | 가격 · 평점 | 라이선스(유형) | 파이프라인 호환 | 용도 · 한 줄 포인트 |
|---|---|---|---|---|---|---|
| **Pixel Art Top Down - Basic** | https://assetstore.unity.com/packages/2d/environments/pixel-art-top-down-basic-187605 | Cainos | FREE · 4.9 (80) | Standard EULA / Extension Asset | 2D (페이지에 파이프라인 표 없음; itch 설명에 Standard/URP/HDRP 지원 명시) | 1.4 MB, v1.2.3(2026-08-30). 32×32 탑다운: 소품 48·풀 15·나무 3·풀/돌/벽 타일셋·분리 그림자·간단 캐릭터 컨트롤러·데모씬. 10,045 즐겨찾기 |
| **Free 2D Isometric Tiles** | https://assetstore.unity.com/packages/2d/environments/free-2d-isometric-tiles-411504 | BG Studio | FREE · (평가 없음, 즐겨찾기 5) | Standard EULA / Extension Asset | Built-in·URP·HDRP (2022.3.62) | 4.1 MB, v1.0(2026-10-23). **아이소 타일 52**(여름/겨울 지형·벽돌·계단)·16프레임 애니 물·나무 10·고사목·그루터기·다리·크리스탈·해골·가시·석상 2·데모씬 4. 애니 타일은 `2D Tilemap Extras` 필요 |
| **The Japan Collection: Japanese City (Free Version)** | https://assetstore.unity.com/packages/2d/environments/the-japan-collection-japanese-city-free-version-278915 | GuttyKreum (itch 표기) | FREE · (평가 없음, 즐겨찾기 793) | Standard EULA / Extension Asset | 2D (스프라이트) | 252 KB, v1.0(2024-03-20). **32×32 아이소 일본 상점가 379타일** — 점포·모듈 도로/보도·자판기·전봇대·까마귀 등. 실제 일본 혼마치 아사이치 거리 기반. **일본 골목/상점가 테마에 바로 쓰기 좋음** |
| **2D Isometric Pixel Terrain Free - Mythryl Studio** | https://assetstore.unity.com/packages/2d/environments/2d-isometric-pixel-terrain-free-mythryl-studio-416612 | Mythryl Studio | FREE · (평가 없음, 즐겨찾기 10) | Standard EULA / Extension Asset | Built-in·URP (HDRP ✗; 6000.4.4) | 626 KB, v1.0(2026-10-13). 32/64 px 아이소 픽셀 지형 **무료판(여름 한정)**: 나무 2·덤불·꽃·바위·풀/흙·절벽·애니 물. **Unity 6000.4+·2D Tilemap Extras 필요.** 유료 풀팩(4계절) $15 |
| **32x32 Isometric Tileset Pack** | https://assetstore.unity.com/packages/2d/environments/32x32-isometric-tileset-pack-317119 | KyleD | FREE · (평가 없음, 즐겨찾기 209) | Standard EULA / Extension Asset | Built-in·URP (HDRP ✗; 2022.3.20) | 78 KB, v1.0(2025-05-14). 32×32 풀·흙·바위 아이소 타일 + 스프라이트시트·개별 타일·샘플 씬·타일 팔레트 |
| **Free Platform Game Assets** | https://assetstore.unity.com/packages/2d/environments/free-platform-game-assets-85838 | Bayat | FREE · (518) | Standard EULA / Extension Asset | 2D (2021년 패키지) | 26.0 MB, v1.9.4(2022-03-10). 2D/2.5D 아이소 플랫폼 키트: **GUI 버튼·패널·아이콘 36+**, 캐릭터 런 애니·적/함정·코인·계절 지형·상자/물 애니·소스(AI/EPS). 25,415 즐겨찾기 |
| **Pixel Adventure 1** | https://assetstore.unity.com/packages/2d/characters/pixel-adventure-1-155360 | Pixel Frog | FREE · 4.8 (274) | Standard EULA / Extension Asset (itch에는 CC0 표기) | 2D (PNG) | 353.7 KB, v1.0(2019-10-17). 캐릭터 4·함정 15·타일셋 12조합·소형 요소. 14,378 즐겨찾기 |
| **Hero Knight - Pixel Art** | https://assetstore.unity.com/packages/2d/characters/hero-knight-pixel-art-165188 | Sven Thole | FREE · 4.9 (77) | Standard EULA / Extension Asset | 2D | 110.3 KB, v1.2(2021-08-01). 기사 100프레임: Idle·Run·Attack 1~3·Block·Jump·Fall·Roll·Ledge Grab·Wall Slide·Hurt·Death(+Block Effect·Slide Dust) + 컬러 스왑 셰이더·데모씬·환경 타일셋 |
| **Simple 2D Platformer Assets Pack** | https://assetstore.unity.com/packages/2d/characters/simple-2d-platformer-assets-pack-188518 | Goldmetal (골드메탈) | FREE · 4.7 (42) | Standard EULA / Extension Asset | 2D | 78 KB, v1.0(2021-02-10). 플랫폼 타일·플레이어/적·오브젝트 스프라이트시트. ⚠️ 페이지 설명: "Goldmetal 출처 표기 시 자유롭게 사용(상업 가능)" → 크레딧 기재 권장 |
| **Knight Sprite Sheet (Free)** | https://assetstore.unity.com/packages/2d/characters/knight-sprite-sheet-free-93897 | Kin Ng | FREE · 4.9 (125) | Standard EULA / Extension Asset | 2D | 2.1 MB, v1.0(2017-09-06). 기사 13 애니·이펙트 2·아이템·분리 파츠, PNG/EPS/AI |
| **Dragon Crashers \| 2D Sample Project** | https://assetstore.unity.com/packages/templates/packs/dragon-crashers-2d-sample-project-190721 | Unity Technologies | FREE · (21) | 페이지 표기 Standard EULA / Extension Asset, 설명문 "Unity Companion License" | **URP 2D Renderer** (2020.2.7~6000.3; Built-in·HDRP ✗) | 143.4 MB, v1.7.0(2026-09-11). Unity 공식 2D 사이드스크롤 idle RPG 수직 슬라이스: 스켈레탈 애니·2D IK·스프라이트 스왑·2D 라이팅·Sprite Shape·Tilemap·Shader Graph·파티클·Timeline + 재사용 가능한 캐릭터/환경/이펙트 아트 |
| **Lost Crypt \| 2D Sample Project** | https://assetstore.unity.com/packages/essentials/tutorial-projects/lost-crypt-2d-sample-project-158673 | Unity Technologies | FREE · (65) | 페이지 표기 Standard EULA / Extension Asset, 설명문 "Unity Companion License" | **URP 2D** (2019.4~6000.3; Built-in·HDRP ✗) | 131.6 MB, v1.7(2026-09-30). 2D 사이드스크롤 샘플: 2D 애니/IK·Sprite Shape·Tilemap Rule Tile·동적 2D 라이팅·세컨더리 텍스처·2D Shader Graph·포스트프로세싱·파티클 |

### 10-4. 🎨 UI · 아이콘 · 폰트 · 오디오(SFX·BGM)

| 이름 | URL | 퍼블리셔 | 가격 · 평점 | 라이선스(유형) | 파이프라인 호환 | 용도 · 한 줄 포인트 |
|---|---|---|---|---|---|---|
| **Fantasy Wooden GUI : Free** | https://assetstore.unity.com/packages/2d/gui/fantasy-wooden-gui-free-103811 | Black Hammer | FREE · 4.9 (80) | Standard EULA / Extension Asset | uGUI 스프라이트 (파이프라인 무관) | 14.9 MB, v2.1(2019-02-18). 판타지 나무 UI: 텍스트/빈 버튼(눌림 상태), 창 프레임, 타이틀. PNG+PSD. 5,501 즐겨찾기. 사용 폰트는 배달의민족 연성(상업 무료) |
| **Bloodlines - Dark UI** | https://assetstore.unity.com/packages/2d/gui/bloodlines-dark-ui-328721 | Alebardium | FREE · 5.0 (9) | Standard EULA / Extension Asset | Built-in·URP·HDRP (파이프라인 무관 uGUI; 2022.3.62+) | 3.7 MB, v1.0.1(2026-06-21). 다크 판타지/고딕 UI: 버튼 6·슬라이더 13·토글 6·입력필드 4·아이콘 세트·게이지·프레임, 레드/그레이 2테마, 9-slice 프리팹 33+, 호버/클릭 SFX 2. 동봉 폰트 2종은 OFL 1.1(Third-Party Notices 포함) |
| **2D Casual UI HD** | https://assetstore.unity.com/packages/2d/gui/icons/2d-casual-ui-hd-82080 | MiMU STUDIO | FREE · 4.8 (55) | Standard EULA / Extension Asset | 2D | 2.3 MB, v1.0(2017-02-23). 캐주얼 UI: 아이콘 28·화폐·버튼 여러 스타일·팝업 배경 + 원본 PSD(2928×1754, 레이어 분리) |
| **Modern RPG - Free icons pack** | https://assetstore.unity.com/packages/2d/gui/icons/modern-rpg-free-icons-pack-264706 | JenniferBertaggia | FREE · 5.0 (11) | Standard EULA / Extension Asset | UI 아이콘 (파이프라인 무관) | 5.9 MB, v1.0(2023-11-08). 1024×1024 아틀라스 4장·**200+ 아이콘**(밝은/어두운 변형), 컷·이름 정리 완료 |
| **GUI Parts** | https://assetstore.unity.com/packages/2d/gui/icons/gui-parts-159068 | PONETI | FREE · 5.0 (28) | Standard EULA / Extension Asset | 2D | 6.7 MB, v1.0(2019-12-18). 판타지 UI 기본 키트: 손그림 아이콘 6(256×256, 투명 버전 포함) + GUI 요소 33 |
| **Free Pixel Font - Thaleah** | https://assetstore.unity.com/packages/2d/fonts/free-pixel-font-thaleah-140059 | Tiny Worlds | FREE · 4.9 (127) | 페이지 Standard EULA / Extension Asset (itch에는 CC-BY 4.0 — 크레딧 "Rick Hoppmann") | TTF | 68 KB, v1.1(2019-04-05). 픽셀아트용 굵은 TTF, 상업 사용 가능. **한글 미지원(영문·숫자)** → 한글은 §2-7 폰트(갈무리·Neo둥근모) 사용 |
| **FREE Casual Game SFX Pack** | https://assetstore.unity.com/packages/audio/sound-fx/free-casual-game-sfx-pack-54116 | Dustyroom | FREE · 4.7 (339) | Standard EULA / Extension Asset (설명문에 "Everything… CC0" 표기) | 오디오 | 8.6 MB, v1.1(2024-09-01). 50 SFX: 보너스 블립·폭발·타일 제거 클릭·타이머·UX/UI. 24-bit 44.1 kHz WAV. 7,293 즐겨찾기 |
| **RPG Essentials Sound Effects - FREE!** | https://assetstore.unity.com/packages/audio/sound-fx/rpg-essentials-sound-effects-free-227708 | leohpaz | FREE · 5.0 (8) | Standard EULA / Extension Asset | 오디오 | 16.1 MB, v1.0(2022-08-16). 레트로 RPG **48종**: UI(확인/취소/장착/구매…), 마법(불/얼음/번개/힐/버프…), 이동(풀/돌/나무/물 발소리·점프·착지), 전투(**Attack·Hit·Slash·Impact·Block·Enemy Death**…). **LL 타격음 1순위** |
| **Free Sound Effects Pack Starter - All categories** | https://assetstore.unity.com/packages/audio/sound-fx/free-sound-effects-pack-starter-all-categories-155776 | Olivier Girardot | FREE · 4.9 (53) | Standard EULA / Extension Asset | 오디오 | 284.3 MB, v1.0(2019-10-23). 51 WAV(48 kHz 24-bit): 총소리·폭발·야외 환경음·중세·판타지·몬스터·유령·재난 등. 용량 큼 |
| **SoundBits \| Free Sound FX Collection** | https://assetstore.unity.com/packages/audio/sound-fx/soundbits-free-sound-fx-collection-31837 | SoundBits (Sound Effects) | FREE · 4.7 (94) | Standard EULA / Extension Asset | 오디오 | 598.9 MB, v1.8(2025-02-24). **285사운드(총 60분)**, 44.1 kHz/16-bit. 페이지 설명 "상업·비상업 모두 사용 가능". 대용량 |
| **8Bit Music - 062022** | https://assetstore.unity.com/packages/audio/music/8bit-music-062022-225623 | GWriterStudio | FREE · 5.0 (34) | Standard EULA / Extension Asset (설명: 상업/비상업 OK, 크레딧 권장, 재판매 금지) | 음악 | 192.7 MB, v1.0(2022-07-11). 8비트/레트로/일렉트로닉 **10곡(21:55)**, 전곡 심리스 루프, WAV 44.1 kHz/16-bit. LL 보스·스테이지 BGM 후보 |

### 10-5. 🛠️ Unity 공식 · 무료 필수 도구 / 패키지 (라이선스 구분 주의)

| 이름 | URL | 퍼블리셔 | 가격 · 평점 | 라이선스(유형) | 파이프라인 호환 | 용도 · 한 줄 포인트 |
|---|---|---|---|---|---|---|
| **DOTween (HOTween v2)** | https://assetstore.unity.com/packages/tools/animation/dotween-hotween-v2-27676 | Demigiant | FREE · 4.8 (1359) | Standard EULA / Extension Asset | Built-in·URP·HDRP (2022.3 / 6000.6) | 240.8 KB, v1.3.055(2026-12-29). C# 트윈 엔진 무료판. 설치 후 **DOTween Utility Panel → Setup** 실행 필요. Unity 2022.3+ 요구(구버전은 2020.3). Pro는 $15 별도 |
| **First Person + Third Person \| Character Controllers** (구 Starter Assets) | https://assetstore.unity.com/packages/3d/characters/first-person-third-person-character-controllers-196526 | Unity Technologies | FREE · (324) | **Non standard EULA — 설명문 "Unity Companion License"** | 2022.3·6000.x: URP / 2020.3: Built-in·URP·HDRP | 76.6 MB, v2.0.2(2026-10-27). 1인칭/3인칭 캡슐·Armature 컨트롤러, Robot Kyle, 휴머노이드 리그·애니, Playground 씬, 모바일 UI Toolkit 조이스틱. **Input System·Cinemachine 자동 설치 + 에디터 재시작** 필요. 구 1·3인칭 별도 패키지는 이 통합 패키지로 대체 |
| **Cinemachine** (Package Manager: `com.unity.cinemachine`) | https://docs.unity3d.com/Packages/com.unity.cinemachine@6.6/manual/InstallationAndUpgrade.html | Unity Technologies | 무료 패키지 | **Unity Companion License** (패키지 LICENSE.md) | Unity 2022.3 LTS+ (Unity 6.6+는 코어 패키지로 에디터 포함) | 카메라 추적·구도·블렌드·컷. Asset Store의 옛 버전은 레거시 → Package Manager 버전 사용 |
| **2D Tilemap Extras** (Package Manager: `com.unity.2d.tilemap.extras`) | https://docs.unity.com/en-us/engine/7000.0/manual/packages-list/packages-all/pack-safe/com-unity-2d-tilemap-extras | Unity Technologies | 무료 패키지 | Unity Companion License 계열 Unity 공식 패키지 | 2D | Rule Tile(사각·아이소·헥스), Animated Tile, Auto Tile, Rule Override Tile, GameObject/Group/Line/Random Brush. **아이소 타일 자동 연결에 필수**. GitHub 2d-extras 저장소는 읽기 전용 |
| **Input System** (Package Manager: `com.unity.inputsystem`) | https://github.com/Unity-Technologies/InputSystem/blob/develop/LICENSE.md | Unity Technologies | 무료 패키지 | **Unity Companion License** | — | 키보드·게임패드·터치 통합 입력. Starter Assets가 요구 |
| **Visual Effect Graph** (Package Manager: `com.unity.visualeffectgraph`) | https://docs.unity3d.com/Packages/com.unity.visualeffectgraph@17.7/manual/System-Requirements.html | Unity Technologies | 무료 코어 패키지 | **Unity Companion License** (패키지 LICENSE) | **URP·HDRP 전용** (Built-in ✗) | 컴퓨트 셰이더·SSBO 필요, OpenGL ES 미지원, URP는 감마 색공간 미지원. 대량 GPU 파티클 연출. HDRP 설치 시 자동 포함 |
| **Joystick Pack** | https://assetstore.unity.com/packages/tools/input-management/joystick-pack-107631 | Fenerax Studios | FREE · (806) | Standard EULA / Extension Asset | uGUI (파이프라인 무관) | 487 KB, v2.1(2019-03-25). 가상 조이스틱 여러 종 드래그앤드롭 + 배경 18·핸들 6 스프라이트. 모바일 빌드 시 |

### 10-6. 🚨 실전 주의 — `alley-arena`(비공개) vs `Unity-arena-game`(공개)

- Unity Asset Store 에셋은 **Standard EULA 2.2.1.1(d)** 에 따라 원본 파일을 그대로 배포할 수 없습니다. **공개 GitHub 저장소(`Unity-arena-game`)에 `Assets/` 경로로 커밋되면 EULA 위반 소지** — 누구나 clone해서 에셋 원본을 꺼낼 수 있기 때문(FAQ: "사용자가 에셋을 추출·다운로드할 수 있게 설계된 제품은 통합으로 보지 않음").
- **원칙: Asset Store 팩은 비공개 저장소(`alley-arena`)에만 커밋하거나, 공개 저장소에서는 반드시 `.gitignore`로 제외.**
- 실전 `.gitignore` 예시 (실제 임포트 폴더명에 맞게 수정):

```gitignore
# ── Unity Asset Store 에셋 원본 — 공개 저장소 업로드 금지 (EULA 2.2.1.1(d))
# 비공개 저장소 alley-arena 에서만 추적. 공개 저장소 Unity-arena-game 에서는 아래 경로 제외.
Assets/AssetStore/
Assets/StarterAssets/
Assets/CartoonFXRemaster/
Assets/WarFX/
Assets/Hovl/                    # Magic Effects FREE
Assets/GabrielAguiarProd/
Assets/MatthewGuz/
Assets/KayKit/
Assets/Synty/
Assets/JustCreate/
Assets/PolytopeStudio/
Assets/Innerverse/
Assets/RenderKnight/
Assets/Cinemachine/             # 구 Asset Store 버전만(요즘은 Package Manager)
Assets/Demigiant/               # DOTween
Assets/Plugins/Demigiant/
Assets/FeneraxStudios/          # Joystick Pack
Assets/2D/                      # 2D 팩 임포트 폴더 (필요 시)
*.unitypackage
```

- 이미 공개 저장소에 커밋했다면: 파일 삭제 커밋만으로는 **히스토리에 그대로 남음** → `git filter-repo` 등으로 히스토리에서 제거하거나 저장소를 비공개로 전환(정민님 판단).
- **팁**: 에셋은 `Assets/ThirdParty/` 같은 한 폴더에 몰아 넣고, `docs/asset-credits.md`에 `에셋명 / 퍼블리셔 / Asset Store ID·URL / 라이선스(Standard EULA·Extension Asset·Non-standard) / 다운로드일 / 사용 파일`을 한 줄씩 기록.
- 빌드 실행 파일에 포함된 결과물(텍스처·사운드)은 OK. 단 `Resources/`·스트리밍 에셋으로 원본 PNG/FBX/WAV가 그대로 추출 가능하게 노출되지 않게 패키징 확인.
- `Extension Asset`은 **1인 1시트** — 협업자가 각자 설치하면 각자 Asset Store에서 받아야 함(본인 계정으로 받은 에셋을 동료에게 복사해 주지 않기).
- `Particle Pack \| Starter Assets`·`Dragon Crashers`·`Lost Crypt`·Starter Assets는 페이지 라이선스 줄(Standard/Non-standard)과 설명문(Unity Companion License)이 섞여 있음 → **어느 쪽이든 "Unity 프로젝트 안에서만 사용, 원본 재배포 금지"** 원칙으로 다루면 안전.

### 10-7. ⚡ 추천 조합 (프로젝트별 30초 픽)

**`alley-arena` (3D 아레나 · 치비 6영웅)**
- 타격 연출: `Cartoon FX Remaster Free` + `Hit Effects FREE` + `Free Slash VFX`(URP) + `Magic Effects FREE` + `Free Quick Effects Vol. 1`
- 캐릭터·배경: `KayKit Free Sample Pack`(애니 161) + `POLYGON Starter Pack` + `Fantasy Skybox FREE` + `Low-Poly Simple Nature Pack`
- 컨트롤러·카메라·트윈: `First Person + Third Person Character Controllers`(Starter Assets) + `Cinemachine`(PM) + `DOTween`
- UI: `Bloodlines - Dark UI` 또는 `Fantasy Wooden GUI : Free` + `Modern RPG - Free icons pack`
- 사운드: `FREE Casual Game SFX Pack` + `RPG Essentials Sound Effects - FREE!`

**`LAST LIGHT` (2.5D 아이소 픽셀 액션 RPG)**
- 전투 VFX(3D 파티클을 2D에): `Cartoon FX Remaster Free`(2D·3D 명시) · `War FX`(2D·3D 명시) · `Hit Effects FREE` · `Slash Effects FREE` · `Magic Effects FREE`
- 지형: `Free 2D Isometric Tiles` + `The Japan Collection: Japanese City (Free)` + `2D Isometric Pixel Terrain Free` (+ `2D Tilemap Extras`의 Rule Tile)
- 캐릭터·소품: `Hero Knight - Pixel Art` + `Pixel Art Top Down - Basic` + `Pixel Adventure 1`
- UI: `GUI Parts` + `Bloodlines - Dark UI` + `Free Pixel Font - Thaleah`(영문·숫자) / 한글은 §2-7
- 사운드·BGM: `RPG Essentials Sound Effects - FREE!` + `8Bit Music - 062022`
- 구조 학습용 샘플: `Dragon Crashers` · `Lost Crypt` (Unity Companion License)

---

*문서 끝 — 2027-01-02 조사·검증. 이 문서의 모든 링크와 라이선스 표기는 위 날짜에 공식 페이지·GitHub API로 직접 확인한 내용입니다.*
