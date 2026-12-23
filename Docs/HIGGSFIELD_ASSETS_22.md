# 힉스필드 에셋 22차: 그림체 맞추기 · 다리와 이름표 고치기 · 초상 · 아직 안 받은 요청 (2026-12-23)

복사해 붙이는 문서가 아니라 **Claude가 힉스필드 커넥터로 바로 제출하는 작업 목록**이다. 프롬프트·모델·참고 그림은 [higgsfield22_jobs.json](higgsfield22_jobs.json)에 작업마다 완성된 글로 들어 있고, 이 문서는 무엇을 왜 어떤 차례로 보내는지 적는다. 둘의 번호(`#` = `Index`)와 이름(`Id`)은 같다.

- 기준 그림체는 [EVENT_ART_STYLES.md](EVENT_ART_STYLES.md)의 **2번 세미리얼 시네마틱**이다 (사용자 결정 2026-12-23).
- 그림 요청은 앞으로 이 문서만 본다. [21차](HIGGSFIELD_ASSETS_21.md)는 겹치는 법 설명과 옛 프롬프트 기록으로 남긴다. 소리·영상 요청은 여전히 21차 14·15절에 있다.
- 같은 날 더한 것 (사용자 결정): 선생님의 다친 다리는 **모두 왼다리**, 다리의 **붕대는 보여도 된다**, 서진 이름표 자국 고치기, 대화창 초상을 세미리얼로. 아래 H·I 묶음과 4.0 기준.
- **시험 11장을 받았다 (2026-12-23, 13.25크레딧, 남은 잔액 1,187.74).** 결과는 1.1절.
- **나노바나나로 14장을 더 시험했다 (2026-12-23, 10.5크레딧, 남은 잔액 1,177.24).** 모델은 `nano_banana_3`로 간다. 결과는 1.2절. 대비 보정을 하기로 했고 남은 지시문도 바꿨다.
- **첫 묶음 12장을 받았다 (2026-12-23, 9크레딧, 남은 잔액 1,168.24).** 10장은 쓸 만하고 새 그림 2장은 다시 뽑는다. 결과는 1.3절.
- **필요한 그림을 모두 받았다 (2026-12-23, 234장 175.25크레딧, 남은 잔액 992.99).** 완성본 246장은 `ArtInbox/illustrations/h22/final/`, 결과는 1.4절. 남은 것은 겹치기 31장과 막별 그림 3장.
- **게임에 넣었다 (2026-12-23).** 1.5절.

## 1. 한눈에 보기

| 묶음 | 내용 | 작업 | 크레딧(어림) | 언제 |
|---|---|---|---|---|
| 0. 시험 | 그림체 3컷·다리 1컷·초상 1장을 모델 두 가지로, 이름표 1컷 | 11 | 13.25 | 맨 먼저 |
| A. 그림체 맞추기 | 펜화·색연필 22컷 + 또렷한 선 웹툰 41컷 (시험 3컷을 더하면 66컷) | 63 | 47.25 | 시험을 보고 나서 |
| H. 다리·이름표 고치기 | 그림체는 맞는 컷에서 다리와 이름표만 (다리 15 · 이름표만 85) | 100 | 75 | 시험을 보고 나서 |
| I. 대화창 초상 | 펜화 32장 + 선배 4 · 유랑자 1을 세미리얼 · 투명 배경으로 | 36 | 27 | 시험을 보고 나서 |
| D. 새 이벤트 컷 | 그림이 없거나 빌려 쓰는 장면 | 6 | 4.5 | A와 함께 |
| E. 출정 준비 화면 | 19차 (밤 그림 2장은 낮 그림을 받은 뒤) | 5 | 3.75 | A와 함께 |
| F. 질병 | 몸살 아이콘·아픈 얼굴 | 2 | 1.25 | A와 함께 |
| G. 엔딩 | 18차 새 엔딩 28장 | 28 | 21 | A와 함께 |
| **지금 보낼 것** | | **251** | **193** | |
| B. 겹치기에서 남은 것 | 바탕 1 · 주인공 판 1 · 동료 더하기 12 · 흠 고치기 3 | 17 | 12.75 | 결정 2 뒤 |
| C. 다시 뽑는 바탕 | A에서 그림이 바뀐 컷의 바탕 | 14 | 10.5 | 결정 2 뒤, A를 받은 뒤 |
| G-나중. 막별 그림 | 화면에 넣을 자리가 아직 없음 | 3 | 2.25 | 자리를 만든 뒤 |
| **모두** | | **285** | **218.5** | |

- 2026-12-23 잔액은 1,200.99크레딧이라 모두 보내도 남는다. 다시 뽑기를 절반쯤 잡아도 넉넉하다.
- 값은 참고 그림 없이 물어본 한 장 값에 장수를 곱한 어림이다: 고치기·새 그림·배경 0.75 · 아이콘 0.5 · `gpt_image_2_6` 1.75. 고치기의 기본 모델은 같은 날에도 `seedream_5_5`(1.5)에서 `nano_banana_3`(0.75)로 바뀌었다. 제출 직전에 다시 물어보고, 시험에서 고른 모델은 그 뒤로 이름을 적어 고정한다.

### 1.1 시험 결과 (2026-12-23)

![시험 비교판](look/h22_pilot.jpg)

| 시험 | `nano_banana_3` (0.75) | `gpt_image_2_6` (1.75) |
|---|---|---|
| 그림체 3컷 | 구도·낮밤·붕대·이름표는 잘 지킴. **외곽선이 원화보다 진해져** 2번 그림체에서 멀어짐 | 선과 채색이 **2번에 가까움**. 대신 낮이 노을이 되고 보랏빛 안개가 낌. `evt_crutch`의 맨무릎과 `evt_talk_04`의 이름표 색 띠가 남음 |
| 다리 바꾸기 `evt_a1_eve` | **실패** — 머리색만 바뀜 | **통과** — 다리와 머리색 모두 |
| 이름표 `evt_bond_nurse_1` | **통과** — 빈 흰 판 | (안 해 봄) |
| 초상 `char_teacher_neutral` | 배경은 비었지만 외곽선이 진함 | 2번에 가까움, 배경도 비어 있음. 조금 어두움 |

- 노을과 보랏빛은 내 지시문 탓으로 보인다. 그림체 설명에 "보랏빛·먼지 낀 빛줄기"를 적었고 참고 그림 `sys_first_science`도 노을이다. 그 말을 빼고 **하늘·빛·색은 원화 그대로**라고 앞쪽에 적는다. 다리와 이름표 지시도 앞으로 옮긴다.
- 고친 자리만 원화에 덮는 방법은 잘 된다. 완성본 두 장은 `ArtInbox/illustrations/h22/patched/`, 도구는 `code_temp/apogirl/tools/h22_patch.py`(자리와 테두리 색을 스스로 맞춘다).
- (이 추천은 1.2절로 바뀌었다) 그림체(A)·다리(H)·초상(I)은 `gpt_image_2_6`, 이름표만 고치는 85장은 `nano_banana_3`. 그러면 지금 보낼 나머지는 어림 294크레딧이다. 보내기 전에 고친 지시문으로 그림체 3컷만 다시 시험한다(5.25크레딧).

### 1.2 2차 시험: 나노바나나로 (2026-12-23)

사용자가 1차에서 `nano_banana_3` 쪽을 골라, 그 모델만으로 지시문을 고쳐 11장을 보내고 다리가 틀린 세 컷을 방법을 바꿔 한 번 더 보냈다. 14장 10.5크레딧, 잔액 1,177.24. 지시문·평은 JSON의 `Tests`(901~911·921~923).

![2차 비교판 — 왼쪽이 원화, 오른쪽이 결과](look/h22_pilot2.jpg)

| 시험 | 결과 |
|---|---|
| 그림체 5컷 | 구도·시간대·하늘빛·얼굴·이름표를 잘 지킨다. **윤곽선과 대비는 지시문으로 거의 안 풀린다.** 웹툰 컷은 선이 원화만큼 또렷하고, 펜화 `evt_crutch`는 2차 지시문에서 연필 선이 오히려 더 남아 1차가 낫다 |
| 다리 5컷 | 2차에서 `evt_a1_eve`·`evt_mind_hurry_3` 통과, 나머지 셋은 3차에서 통과 → **다섯 컷 모두 왼다리** |
| 초상 3장 | 회색 머리·연필 결·잔머리가 없어지고 배경이 투명. `char_teacher_smile`은 같은 얼굴이지만 참고로 준 1차 그림의 주황 테두리 빛이 따라옴 |

**알아낸 것**
- **다리는 좌우로 말하지 않는다.** 옆에 있는 물건으로 자리를 가리키고(목발 쪽·창턱 쪽·청바지 쪽), 구두가 몇 켤레 남는지 적는다. 그림체와 다리를 한 번에 시키면 다리가 안 바뀐다. 그림체를 먼저 받고 그 그림에서 다리만 다시 시킨다.
- **글자나 이름 등 뒤집혀 어색한 것이 없는 컷은 원화를 좌우로 뒤집어 보낸다** (`evt_a2_nurse_exam`). 가장 확실하다.
- **원화가 이상하면 그 점을 말해 준다.** `evt_nurse_leg` 원화는 선생님 다리가 셋이었다.
- 한 번에 여러 가지를 시켜 일부만 맞으면 맞은 자리끼리 원화에 덮어 합친다(`h22_patch.py`). 완성본: `ArtInbox/illustrations/h22/patched/`의 `evt_nurse_leg`·`evt_mind_hurry_3`·`evt_a1_eve`·`evt_bond_nurse_1`.
- **대비는 받은 뒤 로컬에서 맞출 수 있다** ([비교](look/h22_tone.jpg): 원화 · 나노 · 검정을 띄우고 채도를 낮춘 것). 2번 그림체 원화의 가장 어두운 곳은 밝기 19~49인데 나노 결과는 3~33이다. 값이 들지 않는다. 선 자체가 얇아지지는 않는다.
- 못 고친 것: 먼 도시 창의 불빛이 "모두 꺼짐"이라고 적어도 남는다. `evt_a2_nurse_exam`은 서진 조끼가 베이지에서 남색이 되었다.

- **대비 보정을 하기로 했다 (사용자 결정 2026-12-23).** 도구 `code_temp/apogirl/tools/h22_tone.py`(`python h22_tone.py 받은그림 나갈그림`). 그림마다 어두운 끝과 밝은 끝을 재서 2번 그림체의 밝기로 맞추므로, 이미 부드러운 그림은 거의 안 바뀐다. 그림체(A)·초상(I)·새 그림(D·E·G)에 쓰고, **고친 자리만 원화에 덮는 H에는 쓰지 않는다**(바탕이 이미 2번이다). 시험으로 받은 7장은 `ArtInbox/illustrations/h22/toned/`에 보정해 두었다(JSON `Toned`).
- **남은 작업의 지시문을 시험 결과대로 바꿨다 (2026-12-23).** 모델은 모두 `nano_banana_3`. 펜화는 1차 그림체 설명, 웹툰은 2차 설명에 "빛은 원화 그대로"를 더했고, 다리는 옆 물건으로 자리를 적었다. 새 그림의 "보랏빛·빛줄기"와 초상의 테두리 빛도 뺐다. 바꾼 지시문으로는 아직 한 장도 안 뽑았다.
- **`evt_cal_summer_festival`·`evt_day_intrusion`은 원화를 뒤집기만 해서 끝냈다** (0크레딧, `h22/patched/`, 앞의 것은 조끼에 남은 이름표 자국도 지움). `evt_talk_09`·`ENDING_TOGETHER`·`ending_seat_self`는 뒤집은 원화를 참고로 보낸다.
- 지금 보낼 나머지는 **233개, 어림 174.5크레딧**이다.

### 1.3 첫 묶음 12장 (2026-12-23)

바꾼 지시문으로 종류를 섞어 12장을 보냈다. 9크레딧, 잔액 1,168.24.

![첫 묶음 — 짝마다 왼쪽 원화, 오른쪽 완성본(세 컷은 좌우를 뒤집어 보냄). 넷째 줄 오른쪽 둘은 다시 뽑을 새 그림](look/h22_batch1.jpg)

| 종류 | 결과 |
|---|---|
| 그림체 4 (`evt_a2_library`·`evt_door_opens`·`evt_talk_03`·`evt_talk_09`) | 4장 다 그림체 통과. 도서관 뒤쪽 학생들이 지워지고 이름표·붕대도 맞음. `evt_talk_03`은 짧은 다리가 무릎에 붕대를 두른 것처럼 읽혀 다리만 한 번 더 본다 |
| 다리 3 (`evt_a3_dj_research`·`ENDING_TOGETHER`·`ending_seat_self`) | 3장 다 한 번에 통과. 고친 자리만 덮은 완성본은 `h22/patched/` |
| 초상 3 (서진 놀람·선생님 웃음·도현 기본) | 3장 다 통과. 기본 초상과 같은 얼굴, 주황 테두리 빛 없음, 배경 투명 |
| 새 그림 2 (`evt_hr_winter_visit`·`ENDING_CHEF`) | **2장 다 다시** — 원화 없이 새로 그리면 윤곽선이 굵은 웹툰풍이 된다. `ENDING_CHEF`는 손님 하나가 서진과 닮아 주인공이 둘로 보인다 |

- 새 그림(D·G) 지시문을 고쳤다: "웹툰도 선화도 아닌 채색화"를 맨 앞에, 엔딩에는 "주인공은 한 번만 나온다"를 더함. 아직 이 지시문으로는 안 뽑았다. 그래도 선이 굵으면, 받은 그림을 A처럼 한 번 더 다시 칠한다.
- **다음**: 통과한 종류인 A·H·I의 나머지 **182장(136.5크레딧)**은 보내도 된다. 새 그림·배경·아이콘 41장(D·E·F·G, 30.5크레딧)은 두세 장을 먼저 다시 시험한 뒤 보낸다.

### 1.4 필요한 그림 모두 받음 (2026-12-23)

남은 A·H·I·D·E·F·G와 고치기를 합쳐 234장을 보냈고 실패는 없었다. 175.25크레딧, 잔액 992.99 (22차 전체 208크레딧).

![새로 받은 그림 — 다리 고친 컷, 새 이벤트 컷, 엔딩, 초상](look/h22_batch2.jpg)

**완성본 246장은 `ArtInbox/illustrations/h22/final/` 한 곳에 있다** (이름 = 게임 그림 이름, `higgsfield22_jobs.json`의 `Final`·`Game`).

| 종류 | 장수 | 처리 |
|---|---|---|
| A 그림체 | 66 | 대비 보정. 이미 어두운 소품 두 컷(`evt_rnd_letter`·`evt_rnd_rats`)은 보정하면 뿌예져서 받은 그대로 |
| H 다리·이름표 | 102 | 고친 자리만 원화에 덮음 |
| I 초상 | 37 | 대비 보정, 투명 배경 |
| D 새 이벤트 컷 | 6 | 대비 보정 |
| E 출정 준비 | 5 | 대비 보정 |
| F 질병 | 2 | 받은 그대로. `stand_face_sick`은 전신 그림이라 얼굴 조각을 오려 내야 쓸 수 있다 |
| G 엔딩 | 28 | 대비 보정 |

- 한 번 더 고친 것: `evt_talk_03`(짧은 다리), `evt_a3_review`(두 다리를 담요로 덮음), `evt_talk_family`(붕대 끝의 맨살), `loc_tutorial`(지어낸 학교 이름 간판), `ENDING_CHEF`(칠판의 Menu), `char_teacher_ill`(빠진 담요). `ENDING_RECORD_SHOP`은 모델이 칸 수를 못 바꿔 진열대를 로컬에서 여덟 칸으로 고쳤다.
- **남은 흠**: 새로 그린 그림(D·G)은 지시문을 바꿔도 원화보다 윤곽선이 조금 또렷하다. 한 번 더 칠하게 해 봐도 거의 같아서(547·555번) 그대로 두고 대비만 맞췄다. `evt_fam_river`의 버스 두 대는 다리를 완전히 가로막기보다 비스듬히 서 있다.
- **안 보낸 것**: 겹치기 B·C 31장(게임 쪽 겹 구현 설계 승인 뒤), 막별 그림 3장(화면 자리가 생긴 뒤).

### 1.5 게임에 넣음 (2026-12-23)

![게임 화면 — 출정 준비, 대화, 엔딩](look/h22_ingame.jpg)

- 완성본 246장 중 **244장**을 게임에 넣었다. 뺀 둘은 `stand_face_sick`(이미 있는 입상에 홍조를 얹은 판을 쓴다)과 `ENDING_NARR_ABSURD`(엔딩 데이터가 아직 없다)로, 완성본만 남겨 둔다.
- 투명이 사라져 검은 배경이 붙어 있던 초상 22장도 원본에서 투명 png로 다시 넣었다. 대화창 초상 59장이 모두 896×1200 투명 png다.
- `art_map.json`: 새 컷 6장을 이벤트 7개에 연결했다(고해 두 편이 `evt_conscience_wash`를 같이 쓰고, 하린의 겨울 방문은 빌린 그림에서 바꿈).
- 원본 폴더도 맞췄다: 이벤트 옛 원화는 `events_정리/교체된_옛판/{이름}__22차전.png`, 초상·엔딩 옛 원본은 `h22/replaced/`.
- 넣는 도구 `code_temp/apogirl/tools/h22_install.py`, 화면 찍기 `code_temp/apogirl/tools/h22_shots/`.

## 2. 정할 것

1. **모델과 대비 (정함, 2026-12-23)** — 모델은 `nano_banana_3`, 받은 그림은 대비를 보정해서 쓴다(1.2절). 모델 시험 기록: 기본 모델(`auto`, 지금은 `nano_banana_3`)과 `gpt_image_2_6`로 하나씩 받아 견줘 본 뒤 고른다. 시험 컷은 어려운 것으로 골랐다: `evt_crutch`(펜화), `evt_talk_10`(웹툰·세 사람), `evt_talk_04`(웹툰·밤), `evt_a1_eve`(뒷모습 다리 바꾸기), `char_teacher_neutral`(초상·회색 머리). 이름표는 `evt_bond_nurse_1` 한 장만 본다.
2. **B·C를 언제 할지** — 게임에 겹치기 기능이 아직 없어 받아도 쓸 곳이 없다. 겹치기를 만들기로 한 뒤에 보내는 것을 추천한다. 동료 더하기 12장(추석·김장·동지·대보름)의 범위도 그때 정한다.

## 3. 보내는 차례 (Claude가 하는 일)

1. 도구를 불러오고 잔액과 힉스필드 기본 설정(폴더)을 확인한다.
2. **참고 그림 올리기**: 묶음에 필요한 것만 `media_upload`(한 번에 20장까지) → 파일마다 PUT → `media_confirm`. 올린 번호는 JSON의 `Uploads`에 `경로: media_id`로 적어 다시 올리지 않는다. 모두 쓰면 240장이다. 올리는 파일 이름은 `ref_001.png`처럼 뜻 없는 이름으로 바꾼다. 게임 이름·사람 이름은 보내지 않는다.
3. **제출**: `generate_image_batch`에 12개씩. JSON 칸은 이렇게 옮긴다. 프롬프트가 길어서 제출 값을 JSON 파일로 만들어 올리고(`media_upload` → `media_confirm` 종류 `file`), 힉스필드 작업 공간에 내려받은 뒤 `requests`를 `{"ref": "sandbox:파일#/requests"}`로 준다. 참고 그림을 올리는 PUT은 `curl`로 한다(파이썬 `urllib`은 403으로 막힌다).

   | JSON | 제출 값 |
   |---|---|
   | `Model` · `UseCase` · `Aspect` · `Resolution` | `model` · `use_case` · `aspect_ratio` · `resolution` |
   | `Background` · `Quality` (있을 때만) | `background` · `quality` |
   | `Refs` | `medias` — 적힌 차례 그대로, 역할은 모두 `image_references`. `job:이름`은 그 작업의 `JobId`, `mirror:경로`는 그 원화를 좌우로 뒤집어 올린 그림 (결과를 덮을 때도 뒤집은 원화 위에) |
   | `Prompt` | `prompt` |

   `output_format`은 모두 `png`. `use_case`는 모델을 이름으로 적을 때도 같이 보낸다(시험에서 확인). `After`가 있는 작업은 그 작업을 받고 확인한 뒤에 보낸다.
4. 받은 작업 번호를 바로 `JobId`에 적고 `Status`를 `sent`로 바꾼다. **시간이 넘거나 몇 개만 실패해도 묶음을 통째로 다시 보내지 않는다** — 적어 둔 번호부터 조회한다.
5. `jobs_wait`로 기다렸다가 결과를 `Out` 자리(본 저장소 `ArtInbox/` 아래)에 내려받고 `Status`를 `got`으로 바꾼다. A·I·D·E·G는 `h22_tone.py`로 보정한 것을 `h22/toned/`에 두고 `Toned`에 적는다(원본도 남긴다).
6. 원화와 나란히 놓은 비교판을 만들어 5절 목록으로 확인한다. 통과하면 `ok`, 아니면 까닭을 `Note`에 적고 그 컷만 다시 보낸다.

`Status`: `todo` → `sent` → `got` → `ok`(게임에 넣으면 `in`). 못 쓰는 결과는 `fail`. 받은 그림의 평은 `Review`에 적는다.

## 4. 작업

### 4.0 함께 지키는 기준

**선생님 다리 (사용자 결정 2026-12-23)**

- 다친 다리는 언제나 **선생님 본인의 왼다리**다. 무릎 바로 아래에서 끝난다.
- 화면에서는 앞모습이면 **오른쪽**, 뒷모습이면 **왼쪽** 다리다. 옆으로 앉아 화면 왼쪽을 보면 가까운 다리, 화면 오른쪽을 보면 먼 다리다. 모델이 좌우를 자주 헷갈려서 프롬프트에는 늘 화면 기준 쪽을 함께 적었다.
- 끝은 **흰 붕대**로 감거나 접은 바짓단으로 덮는다. 의족을 한 뒤에는 의족이 보인다. 맨살 끝·상처·피는 그리지 않는다. 마스터 프롬프트 13장도 원래 붕대·목발은 허용한다.

**서진 이름표**

- 글자 없는 **빈 흰 판 하나**다. 초상·겨울 컷·입상과 같다. 위쪽 색 띠, 격자, 한자처럼 보이는 자국은 없다.

**점검 결과** (이벤트·엔딩·입상 그림을 눈으로 확인)

- 오른다리로 그려진 그림은 10장이다: `evt_a2_nurse_exam`, `evt_talk_09`, `evt_rnd_a2_generator`, `evt_a1_eve`, `evt_mind_hurry_3`, `evt_cal_summer_festival`, `evt_day_intrusion`, `evt_a4_teacher_bedridden`, `ENDING_TOGETHER`, `ending_seat_self`. 앞의 셋은 A에서 그림체와 함께 고치고 나머지는 H에서 고친다. 입상 4장은 모두 맞다.
- 이름표에 색 띠나 격자 자국이 남은 2번 그림체 컷은 89장이다. 크게 보면 `日本`처럼 읽히는 것도 있다. 1·3번 컷은 A에서 함께 고친다.

### 4.1 시험 (11개)

| # | 작업 | 참고 그림 | 고칠 점 | 순서 |
|---|---|---|---|---|
| 1 | `evt_crutch` | `evt_crutch`, `evt_sys_first_science` | 바짓단 아래 드러난 무릎을 덮음 | P0 |
| 2 | `evt_talk_10` | `evt_talk_10`, `evt_sys_first_science` | 책상 아래 한쪽만 보여 헷갈리는 다리를 둘 다 보이게 | P0 |
| 3 | `evt_talk_04` | `evt_talk_04`, `evt_bond_teacher_1` | 드러난 다리 끝을 붕대나 접은 바짓단으로 | P0 |
| 67 | `evt_crutch__gpt` | `evt_crutch`, `evt_sys_first_science` | 모델 비교용 | P0 |
| 68 | `evt_talk_10__gpt` | `evt_talk_10`, `evt_sys_first_science` | 모델 비교용 | P0 |
| 69 | `evt_talk_04__gpt` | `evt_talk_04`, `evt_bond_teacher_1` | 모델 비교용 | P0 |
| 70 | `evt_a1_eve__fix` | `evt_a1_eve` | **뒷모습인데 오른다리가 접혀 있음 → 왼다리로** · 회색 머리 | P0 |
| 71 | `evt_bond_nurse_1__fix` | `evt_bond_nurse_1` | 이름표 | P0 |
| 168 | `evt_a1_eve__fix__gpt` | `evt_a1_eve` | 모델 비교용 | P0 |
| 179 | `char_teacher_neutral` | `char_teacher_neutral`, `evt_sys_first_science` | 펜화 → 세미리얼 · 회색 머리를 짙은 갈색으로 | P0 |
| 180 | `char_teacher_neutral__gpt` | `char_teacher_neutral`, `evt_sys_first_science` | 모델 비교용 | P0 |

### 4.2 A. 그림체 맞추기

첫째 참고는 고칠 원화, 둘째는 그림체만 따라 할 2번 그림이다. 구도·자세·표정·소품·계절·시간은 원화 그대로 두고 칠하는 방식만 바꾼다. 아래 표에는 둘째 참고만 적었다.

인물 시트는 넣지 않는다. 시트는 선이 또렷하고 납작해서 21차 시험 때 그림체를 끌고 갔다. 대신 사람마다 생김새를 글로 적었다.

모든 컷에 같이 들어가는 고칠 점:

- **윤 선생님 머리**: 펜화 컷의 회색 머리와 깊은 주름을 40대 중반의 짙은 갈색 머리로.
- **선생님 다리**: 4.0 기준대로. 맨살이 드러난 컷과 오른다리로 그려진 컷은 표에 적었다. 의족을 한 컷 셋은 의족을 둔다.
- **서진**: 콧등의 살색 반창고, 빈 흰 이름표, 검은 불투명 스타킹으로 통일.
- 전기가 끊긴 도시라 먼 창문과 가로등 불은 끈다(밤 컷).

**펜화·색연필에서 (22컷, 시험 1컷 빼고)**

| # | 작업 | 참고 그림 | 고칠 점 | 순서 |
|---|---|---|---|---|
| 4 | `evt_a2_cafeteria` | `evt_bond_teacher_1` | — | P1 |
| 5 | `evt_a2_library` | `evt_sys_first_science` | 뒤쪽 책상의 학생들을 지움(아무도 없는 학교) | P1 |
| 6 | `evt_a2_locked_house` | `evt_a2_residential` | 문 앞 물건을 대본대로(통조림 없음, 빈 생수병과 쪽지), 102호 문은 녹색 | P1 |
| 7 | `evt_a2_records` | `evt_bond_teacher_1` | — | P1 |
| 8 | `evt_a2_storm` | `evt_bond_teacher_1` | 방 안 전체에 내리는 비를 깨진 창에서만 들이치게 | P1 |
| 9 | `evt_a2_trace` | `evt_a2_residential` | — | P1 |
| 10 | `evt_a3_face` | `evt_hr_chores` | — | P1 |
| 11 | `evt_a3_radio` | `evt_bond_teacher_1` | — | P1 |
| 12 | `evt_a3_reinfection` | `evt_bond_teacher_1` | 붕대 감은 다리는 그대로 두되 무릎 아래에서 끝나게, 서진 맨다리는 검은 스타킹으로 | P1 |
| 13 | `evt_a3_rescue` | `evt_sys_first_science` | — | P1 |
| 14 | `evt_a4_graduation` | `evt_a4_opening` | — | P1 |
| 15 | `evt_a4_last_lesson` | `evt_a4_opening` | 멀쩡한 발에 감긴 붕대를 지우고 다친 왼쪽은 담요 아래로 | P1 |
| 16 | `evt_a4_night_before` | `evt_a4_opening` | — | P1 |
| 17 | `evt_a4_waterworks` | `evt_a4_opening` | 전기가 끊긴 정수장의 켜진 가로등을 끔 | P1 |
| 18 | `evt_act1_raid` | `evt_bond_teacher_1` | 드러난 다리 끝을 붕대나 접은 바짓단으로 | P1 |
| 19 | `evt_dohyeon` | `evt_bond_teacher_1` | — | P1 |
| 20 | `evt_door_opens` | `evt_sys_first_science` | 대본대로 바지 자락을 무릎 아래에서 붕대로 묶음 | P1 |
| 21 | `evt_first_lesson` | `evt_bond_teacher_1` | — | P1 |
| 22 | `evt_messages` | `evt_bond_teacher_1` | — | P1 |
| 23 | `evt_ng_storage` | `evt_club_sing_nurse` | — | P1 |
| 24 | `evt_night_school` | `evt_bond_teacher_1` | — | P1 |
| 25 | `evt_power` | `evt_sys_first_science` | — | P1 |

**또렷한 선 웹툰에서 (41컷, 시험 2컷 빼고)**

| # | 작업 | 참고 그림 | 고칠 점 | 순서 |
|---|---|---|---|---|
| 26 | `evt_a1_classroom` | `evt_sys_first_science` | 드러난 다리 끝을 붕대나 접은 바짓단으로 | P2 |
| 27 | `evt_a1_pharmacy_unlock` | `evt_sys_first_science` | — | P2 |
| 28 | `evt_a1_review` | `evt_sys_first_science` | 드러난 다리 끝을 붕대나 접은 바짓단으로 | P2 |
| 29 | `evt_a1_secret_found` | `evt_sys_first_science` | 드러난 다리 끝을 붕대나 접은 바짓단으로 | P2 |
| 30 | `evt_a1_storage_d2` | `evt_bond_teacher_1` | — | P2 |
| 31 | `evt_a1_storage_d6` | `evt_a4_opening` | — | P2 |
| 32 | `evt_a2_locked_knock` | `evt_sys_first_science` | 102호 문은 녹색 | P2 |
| 33 | `evt_a2_nurse_exam` | `evt_bond_teacher_1` | **오른다리로 그려짐 → 왼다리로**, 붕대를 새로 감는 장면은 대본대로 | P2 |
| 34 | `evt_a2_review` | `evt_bond_dohyeon_1` | 드러난 다리 끝을 붕대나 접은 바짓단으로 | P2 |
| 35 | `evt_a2_review_prosthetic` | `evt_bond_teacher_1` | — | P2 |
| 36 | `evt_a2_staffroom` | `evt_sys_first_science` | — | P2 |
| 37 | `evt_a3_police_board` | `evt_bond_teacher_1` | 드러난 다리 끝을 붕대나 접은 바짓단으로 | P2 |
| 38 | `evt_a3_review` | `evt_a4_opening` | 드러난 다리 끝을 붕대나 접은 바짓단으로 | P2 |
| 39 | `evt_a4_blood_other` | `evt_a4_seat_choice` | — | P2 |
| 40 | `evt_a4_sageori_ultimatum` | `evt_a4_opening` | 담벼락의 엉터리 한글을 읽을 수 없는 붉은 붓자국으로 | P2 |
| 41 | `evt_craft_frame_pack` | `evt_sys_first_science` | 어느 다리인지 헷갈리는 것을 왼다리로 또렷하게 | P2 |
| 42 | `evt_craft_purifier` | `evt_sys_first_science` | 서진 입가의 알 수 없는 물건을 지움 | P2 |
| 43 | `evt_craft_scarecrow` | `evt_bond_dohyeon_1` | — | P2 |
| 44 | `evt_craft_workbench` | `evt_sys_first_science` | 의족처럼 그려진 발목을 보통 다리로(1막) | P2 |
| 45 | `evt_farewell_dohyeon` | `evt_a4_seat_choice` | — | P2 |
| 46 | `evt_farewell_harin` | `evt_hr_chores` | — | P2 |
| 47 | `evt_farewell_nurse` | `evt_a4_seat_choice` | — | P2 |
| 48 | `evt_farewell_yeji` | `evt_a4_seat_choice` | 켜진 복도 등을 끔 | P2 |
| 49 | `evt_sys_classroom_night` | `evt_bond_teacher_1` | 드러난 다리 끝을 붕대나 접은 바짓단으로 | P2 |
| 50 | `evt_sys_storage_night` | `evt_bond_teacher_1` | 드러난 다리 끝을 붕대나 접은 바짓단으로 | P2 |
| 51 | `evt_talk_02` | `evt_bond_teacher_1` | 드러난 다리 끝을 붕대나 접은 바짓단으로 | P2 |
| 52 | `evt_talk_03` | `evt_bond_teacher_1` | 두 다리가 다 없는 것처럼 보이는 것을 왼쪽만 접은 바짓단으로 | P2 |
| 53 | `evt_talk_06` | `evt_sys_first_science` | 드러난 다리 끝을 붕대나 접은 바짓단으로 | P2 |
| 54 | `evt_talk_07` | `evt_bond_teacher_1` | 무릎과 신발이 어긋난 다리를 바로잡음(왼쪽은 붕대나 접은 바짓단, 오른쪽은 온전한 다리) | P2 |
| 55 | `evt_talk_08` | `evt_bond_teacher_1` | — | P2 |
| 56 | `evt_talk_09` | `evt_bond_teacher_1` | **의족이 오른다리에 있음 → 왼다리로** | P2 |
| 57 | `evt_talk_11` | `evt_bond_teacher_1` | — | P2 |
| 58 | `evt_rnd_a2_generator` | `evt_bond_teacher_1` | **오른다리로 그려짐 → 왼다리로**, 맨살 끝을 덮음 | P2 |
| 59 | `evt_rnd_a2_mosquito` | `evt_bond_teacher_1` | — | P2 |
| 60 | `evt_rnd_a3_cold_night` | `evt_bond_teacher_1` | 무릎에서 떨어져 보이는 붕대를 다리에 이어 줌 | P2 |
| 61 | `evt_rnd_a4_greeting` | `evt_a4_opening` | — | P2 |
| 62 | `evt_rnd_letter` | `evt_club_sing_nurse` | 편지에 적힌 연도 날짜를 지움 | P2 |
| 63 | `evt_rnd_rats` | `evt_club_sing_nurse` | — | P2 |
| 64 | `evt_rnd_teacher_pain` | `evt_bond_teacher_1` | 바닥에 가득한 자는 사람들을 지움(1막은 둘뿐), 드러난 다리 끝을 붕대나 접은 바짓단으로 | P2 |
| 65 | `evt_rnd_water_smell` | `evt_sys_first_science` | 물통 옆구리에서 나오는 물을 위쪽 주둥이에서, 조금 탁하게 | P2 |
| 66 | `evt_club_study_bystander` | `evt_club_sing_nurse` | 예지 맨다리는 검은 스타킹으로, 동아리 묶음(2-b) 색조로 | P2 |

이 가운데 겹치기 바탕을 이미 만들어 둔 컷 13개(`a2_cafeteria`, `a2_review`, `a2_review_prosthetic`, `a2_storm`, `a3_reinfection`, `a3_rescue`, `a3_review`, `a4_blood_other`, `a4_night_before`, `rnd_a2_generator`, `rnd_a3_cold_night`, `talk_08`, `talk_10`)와 `a2_library`는 그림이 바뀌면 `ArtInbox/illustrations/layers21/`의 옛 바탕·겹과 맞지 않는다. 겹치기를 할 때 C를 보내고 겹도 다시 딴다. `a2_library`는 이번에 뒤쪽 학생을 지우므로 바탕이 따로 필요 없다.

### 4.3 H. 다리·이름표 고치기 (100장, 시험 2컷 빼고)

그림체는 이미 2번이라 원화 한 장만 참고로 보내고, 적은 부분만 바꾸라고 한다.

받은 그림을 통째로 쓰지 않는다. **고친 자리(가슴·다리·머리)만 오려 원화 위에 덮는다.** 다시 그리면서 얼굴이나 배경이 조금씩 달라지는 것을 막기 위해서다. 겹치기 바탕(`layers21/`)이 있는 컷은 같은 조각을 바탕에도 덮는다.

이미 고치는 김에 회색 머리가 뚜렷한 5컷은 머리색도 같이 고친다.

**다리 (15장)** — 굵은 글씨가 오른다리로 그려진 것

| # | 작업 | 참고 그림 | 고칠 점 | 순서 |
|---|---|---|---|---|
| 72 | `evt_mind_hurry_3__fix` | `evt_mind_hurry_3` | **뒷모습인데 의족이 오른다리에 → 왼다리로** | P1 |
| 73 | `evt_cal_summer_festival__fix` | `evt_cal_summer_festival` | **세운 왼다리에 신발, 앞쪽 오른다리가 접혀 있음 → 왼다리로** | P1 |
| 74 | `evt_day_intrusion__fix` | `evt_day_intrusion` | **지팡이 쪽 오른다리에 의족 → 왼다리로** | P1 |
| 75 | `evt_a4_teacher_bedridden__fix` | `evt_a4_teacher_bedridden` | **누워 있어 붕대 감은 쪽이 오른다리 → 왼다리로** (두 다리를 담요로 덮음) | P1 |
| 76 | `evt_a1_power_plan__fix` | `evt_a1_power_plan` | 다리: 맨살 끝에 붕대 · 이름표 | P1 |
| 77 | `evt_a2_plan_next__fix` | `evt_a2_plan_next` | 다리: 맨살 끝에 붕대 | P1 |
| 78 | `evt_cal_vacation__fix` | `evt_cal_vacation` | 다리: 맨살 끝에 붕대 | P1 |
| 79 | `evt_mind_hurry_1__fix` | `evt_mind_hurry_1` | 다리: 맨살 끝에 붕대 | P1 |
| 80 | `evt_bond_teacher_1__fix` | `evt_bond_teacher_1` | 다리: 맨살 끝에 붕대 | P1 |
| 81 | `evt_nurse_leg__fix` | `evt_nurse_leg` | 다리: 맨살 끝에 붕대 · 이름표 · 회색 머리 | P1 |
| 82 | `evt_a3_dj_research__fix` | `evt_a3_dj_research` | 다리: 맨 정강이와 발이 보임 → 무릎 아래 붕대 · 이름표 | P1 |
| 169 | `ENDING_TOGETHER__fix` | `ENDING_TOGETHER` | **뒷모습인데 오른다리가 접혀 있음 → 왼다리로** · 바닥에 따로 놓인 신발을 지움 | P1 |
| 170 | `ending_seat_self__fix` | `ending_seat_self` | **오른쪽 바지가 걷히고 맨 종아리가 보임 → 왼다리 의족으로** | P1 |
| 171 | `ENDING_HIDDEN_STAY__fix` | `ENDING_HIDDEN_STAY` | 걷은 바지 아래 맨 종아리 → 의족 | P1 |
| 172 | `ending_seat_teachers__fix` | `ending_seat_teachers` | 걷은 바지 아래 맨 종아리 → 의족 | P1 |

**이름표만 (85장)**

| # | 작업 | 참고 그림 | 고칠 점 | 순서 |
|---|---|---|---|---|
| 83 | `evt_a1_crutch_plan__fix` | `evt_a1_crutch_plan` | 이름표 | P2 |
| 84 | `evt_a1_raid_warning__fix` | `evt_a1_raid_warning` | 이름표 | P2 |
| 85 | `evt_a1_tutorial_done__fix` | `evt_a1_tutorial_done` | 이름표 | P2 |
| 86 | `evt_a2_prosthetic__fix` | `evt_a2_prosthetic` | 이름표 | P2 |
| 87 | `evt_a2_subway_tape__fix` | `evt_a2_subway_tape` | 이름표 | P2 |
| 88 | `evt_a3_armory__fix` | `evt_a3_armory` | 이름표 | P2 |
| 89 | `evt_a3_diagnosis__fix` | `evt_a3_diagnosis` | 이름표 | P2 |
| 90 | `evt_a3_mart_news__fix` | `evt_a3_mart_news` | 이름표 | P2 |
| 91 | `evt_a3_mart_radio__fix` | `evt_a3_mart_radio` | 이름표 | P2 |
| 92 | `evt_a3_sageori_raise__fix` | `evt_a3_sageori_raise` | 이름표 | P2 |
| 93 | `evt_a3_teacher_confess__fix` | `evt_a3_teacher_confess` | 이름표 | P2 |
| 94 | `evt_a4_cure_attempt__fix` | `evt_a4_cure_attempt` | 이름표 | P2 |
| 95 | `evt_a4_cured__fix` | `evt_a4_cured` | 이름표 | P2 |
| 96 | `evt_a4_rescue_route__fix` | `evt_a4_rescue_route` | 이름표 | P2 |
| 97 | `evt_a4_truth_link__fix` | `evt_a4_truth_link` | 이름표 | P2 |
| 98 | `evt_bond_bystander_1__fix` | `evt_bond_bystander_1` | 이름표 | P2 |
| 99 | `evt_bond_bystander_2__fix` | `evt_bond_bystander_2` | 이름표 | P2 |
| 100 | `evt_bond_dohyeon_2__fix` | `evt_bond_dohyeon_2` | 이름표 | P2 |
| 101 | `evt_bond_nurse_2__fix` | `evt_bond_nurse_2` | 이름표 | P2 |
| 102 | `evt_bond_nurse_3__fix` | `evt_bond_nurse_3` | 이름표 | P2 |
| 103 | `evt_bond_ringleader_1__fix` | `evt_bond_ringleader_1` | 이름표 | P2 |
| 104 | `evt_bond_ringleader_2__fix` | `evt_bond_ringleader_2` | 이름표 | P2 |
| 105 | `evt_bond_ringleader_3__fix` | `evt_bond_ringleader_3` | 이름표 | P2 |
| 106 | `evt_bond_senior_1__fix` | `evt_bond_senior_1` | 이름표 | P2 |
| 107 | `evt_bond_senior_3__fix` | `evt_bond_senior_3` | 이름표 | P2 |
| 108 | `evt_bond_teacher_2__fix` | `evt_bond_teacher_2` | 이름표 | P2 |
| 109 | `evt_bond_wanderer_2__fix` | `evt_bond_wanderer_2` | 이름표 | P2 |
| 110 | `evt_bond_wanderer_3__fix` | `evt_bond_wanderer_3` | 이름표 | P2 |
| 111 | `evt_by_choice__fix` | `evt_by_choice` | 이름표 | P2 |
| 112 | `evt_by_confess__fix` | `evt_by_confess` | 이름표 | P2 |
| 113 | `evt_by_letter__fix` | `evt_by_letter` | 이름표 | P2 |
| 114 | `evt_cal_final_exam__fix` | `evt_cal_final_exam` | 이름표 | P2 |
| 115 | `evt_cal_rainy_season__fix` | `evt_cal_rainy_season` | 이름표 | P2 |
| 116 | `evt_cal_second_term__fix` | `evt_cal_second_term` | 이름표 | P2 |
| 117 | `evt_cal_sports_day__fix` | `evt_cal_sports_day` | 이름표 | P2 |
| 118 | `evt_cal_suneung__fix` | `evt_cal_suneung` | 이름표 | P2 |
| 119 | `evt_cat_arrive__fix` | `evt_cat_arrive` | 이름표 | P2 |
| 120 | `evt_cat_feed__fix` | `evt_cat_feed` | 이름표 | P2 |
| 121 | `evt_cat_lap__fix` | `evt_cat_lap` | 이름표 | P2 |
| 122 | `evt_cat_settle__fix` | `evt_cat_settle` | 이름표 · 회색 머리 | P2 |
| 123 | `evt_cd_shelf_full__fix` | `evt_cd_shelf_full` | 이름표 | P2 |
| 124 | `evt_crisis_leave_dohyeon__fix` | `evt_crisis_leave_dohyeon` | 이름표 | P2 |
| 125 | `evt_crisis_leave_nurse__fix` | `evt_crisis_leave_nurse` | 이름표 | P2 |
| 126 | `evt_crisis_leave_ringleader__fix` | `evt_crisis_leave_ringleader` | 이름표 | P2 |
| 127 | `evt_dh_door__fix` | `evt_dh_door` | 이름표 · 회색 머리 | P2 |
| 128 | `evt_dh_fever__fix` | `evt_dh_fever` | 이름표 | P2 |
| 129 | `evt_dh_home_visit__fix` | `evt_dh_home_visit` | 이름표 | P2 |
| 130 | `evt_dh_shelter__fix` | `evt_dh_shelter` | 이름표 | P2 |
| 131 | `evt_favorite_found__fix` | `evt_favorite_found` | 이름표 | P2 |
| 132 | `evt_hr_first_night__fix` | `evt_hr_first_night` | 이름표 | P2 |
| 133 | `evt_hr_secret__fix` | `evt_hr_secret` | 이름표 | P2 |
| 134 | `evt_hr_storage__fix` | `evt_hr_storage` | 이름표 | P2 |
| 135 | `evt_mind_face_2__fix` | `evt_mind_face_2` | 이름표 | P2 |
| 136 | `evt_mind_hurry_2__fix` | `evt_mind_hurry_2` | 이름표 | P2 |
| 137 | `evt_mind_laugh_1__fix` | `evt_mind_laugh_1` | 이름표 | P2 |
| 138 | `evt_nurse_lesson__fix` | `evt_nurse_lesson` | 이름표 | P2 |
| 139 | `evt_nurse_ration__fix` | `evt_nurse_ration` | 이름표 · 회색 머리 | P2 |
| 140 | `evt_nurse_that_day__fix` | `evt_nurse_that_day` | 이름표 | P2 |
| 141 | `evt_outing_winter__fix` | `evt_outing_winter` | 이름표 | P2 |
| 142 | `evt_sv_join__fix` | `evt_sv_join` | 이름표 | P2 |
| 143 | `evt_talk_12__fix` | `evt_talk_12` | 이름표 | P2 |
| 144 | `evt_talk_13__fix` | `evt_talk_13` | 이름표 | P2 |
| 145 | `evt_wanderer_debt__fix` | `evt_wanderer_debt` | 이름표 | P2 |
| 146 | `evt_wanderer_last__fix` | `evt_wanderer_last` | 이름표 | P2 |
| 147 | `evt_club_boardgame_bystander__fix` | `evt_club_boardgame_bystander` | 이름표 | P2 |
| 148 | `evt_club_boardgame_dohyeon__fix` | `evt_club_boardgame_dohyeon` | 이름표 | P2 |
| 149 | `evt_club_boardgame_nurse__fix` | `evt_club_boardgame_nurse` | 이름표 | P2 |
| 150 | `evt_club_boardgame_ringleader__fix` | `evt_club_boardgame_ringleader` | 이름표 | P2 |
| 151 | `evt_club_boardgame_senior__fix` | `evt_club_boardgame_senior` | 이름표 | P2 |
| 152 | `evt_club_boardgame_solo__fix` | `evt_club_boardgame_solo` | 이름표 | P2 |
| 153 | `evt_club_bond_bystander__fix` | `evt_club_bond_bystander` | 이름표 | P2 |
| 154 | `evt_club_bond_nurse__fix` | `evt_club_bond_nurse` | 이름표 | P2 |
| 155 | `evt_club_bond_senior__fix` | `evt_club_bond_senior` | 이름표 | P2 |
| 156 | `evt_club_sing_bystander__fix` | `evt_club_sing_bystander` | 이름표 | P2 |
| 157 | `evt_club_sing_dohyeon__fix` | `evt_club_sing_dohyeon` | 이름표 | P2 |
| 158 | `evt_club_sing_ringleader__fix` | `evt_club_sing_ringleader` | 이름표 | P2 |
| 159 | `evt_club_sing_senior__fix` | `evt_club_sing_senior` | 이름표 | P2 |
| 160 | `evt_club_sing_solo__fix` | `evt_club_sing_solo` | 이름표 | P2 |
| 161 | `evt_club_sports_dohyeon__fix` | `evt_club_sports_dohyeon` | 이름표 | P2 |
| 162 | `evt_club_sports_nurse__fix` | `evt_club_sports_nurse` | 이름표 | P2 |
| 163 | `evt_club_study_dohyeon__fix` | `evt_club_study_dohyeon` | 이름표 | P2 |
| 164 | `evt_club_study_nurse__fix` | `evt_club_study_nurse` | 이름표 | P2 |
| 165 | `evt_club_study_ringleader__fix` | `evt_club_study_ringleader` | 이름표 | P2 |
| 166 | `evt_club_study_senior__fix` | `evt_club_study_senior` | 이름표 | P2 |
| 167 | `evt_club_study_solo__fix` | `evt_club_study_solo` | 이름표 | P2 |

### 4.4 I. 대화창 초상 (37장, 시험 1장 포함)

지금 대화창 초상 59장은 그림체가 둘로 갈린다.

| 지금 | 장수 | 이번에 할 일 |
|---|---|---|
| 펜화·색연필 (서진 6 · 윤 선생님 7 · 박 선생님 4 · 도현 5 · 예지 4 · 하린 4 · 정 반장 2) | 32 | 세미리얼로 다시 받는다 |
| 부드러운 채색, 회색·밝은 배경이 붙어 있음 (선배 4 · 유랑자 1) | 5 | 배경을 비우고 선배는 크기를 맞춰 다시 받는다. `char_senior_nod` 가슴의 이름표 자국도 지운다 |
| 부드러운 채색, 검은 배경에 뿌연 테두리 (백 1 · DJ 4 · 친구 4 · 강철 4 · 준 3 · 민규 3 · 오 씨 2 · 구조대 1) | 22 | **다시 받지 않는다.** 원본 png는 배경이 깨끗하게 비어 있는데 jpg로 바꿀 때 투명이 사라진 것이다. 원본에서 투명 png로 다시 줄이면 된다(6절) |

- 사람마다 `neutral`을 먼저 받는다. 나머지 표정은 받은 `neutral`을 둘째 참고로 넣어 얼굴·옷·빛을 똑같이 맞춘다.
- `neutral`의 둘째 참고는 그 사람이 2번 그림체로 나온 원화다.
- 투명 배경이 안 나오면 받은 그림에서 배경을 로컬로 딴다.

| # | 작업 | 참고 그림 | 고칠 점 | 순서 |
|---|---|---|---|---|
| 173 | `char_seojin_neutral` | `char_seojin_neutral`, `evt_a2_finale` | 펜화 → 세미리얼 | P1 |
| 174 | `char_seojin_determined` | `char_seojin_determined`, 받은 `char_seojin_neutral` | 펜화 → 세미리얼 | P1 |
| 175 | `char_seojin_sad` | `char_seojin_sad`, 받은 `char_seojin_neutral` | 펜화 → 세미리얼 | P1 |
| 176 | `char_seojin_smile` | `char_seojin_smile`, 받은 `char_seojin_neutral` | 펜화 → 세미리얼 | P1 |
| 177 | `char_seojin_surprised` | `char_seojin_surprised`, 받은 `char_seojin_neutral` | 펜화 → 세미리얼 | P1 |
| 178 | `char_seojin_worried` | `char_seojin_worried`, 받은 `char_seojin_neutral` | 펜화 → 세미리얼 | P1 |
| 181 | `char_teacher_ill` | `char_teacher_ill`, 받은 `char_teacher_neutral` | 펜화 → 세미리얼 · 회색 머리를 짙은 갈색으로 | P1 |
| 182 | `char_teacher_laugh` | `char_teacher_laugh`, 받은 `char_teacher_neutral` | 펜화 → 세미리얼 · 회색 머리를 짙은 갈색으로 | P1 |
| 183 | `char_teacher_sad` | `char_teacher_sad`, 받은 `char_teacher_neutral` | 펜화 → 세미리얼 · 회색 머리를 짙은 갈색으로 | P1 |
| 184 | `char_teacher_smile` | `char_teacher_smile`, 받은 `char_teacher_neutral` | 펜화 → 세미리얼 · 회색 머리를 짙은 갈색으로 | P1 |
| 185 | `char_teacher_stern` | `char_teacher_stern`, 받은 `char_teacher_neutral` | 펜화 → 세미리얼 · 회색 머리를 짙은 갈색으로 | P1 |
| 186 | `char_teacher_worried` | `char_teacher_worried`, 받은 `char_teacher_neutral` | 펜화 → 세미리얼 · 회색 머리를 짙은 갈색으로 | P1 |
| 187 | `char_nurse_neutral` | `char_nurse_neutral`, `evt_nurse_that_day` | 펜화 → 세미리얼 | P1 |
| 188 | `char_nurse_smile` | `char_nurse_smile`, 받은 `char_nurse_neutral` | 펜화 → 세미리얼 | P1 |
| 189 | `char_nurse_stern` | `char_nurse_stern`, 받은 `char_nurse_neutral` | 펜화 → 세미리얼 | P1 |
| 190 | `char_nurse_worried` | `char_nurse_worried`, 받은 `char_nurse_neutral` | 펜화 → 세미리얼 | P1 |
| 191 | `char_dohyeon_neutral` | `char_dohyeon_neutral`, `evt_bond_dohyeon_1` | 펜화 → 세미리얼 | P1 |
| 192 | `char_dohyeon_angry` | `char_dohyeon_angry`, 받은 `char_dohyeon_neutral` | 펜화 → 세미리얼 | P1 |
| 193 | `char_dohyeon_determined` | `char_dohyeon_determined`, 받은 `char_dohyeon_neutral` | 펜화 → 세미리얼 | P1 |
| 194 | `char_dohyeon_scared` | `char_dohyeon_scared`, 받은 `char_dohyeon_neutral` | 펜화 → 세미리얼 | P1 |
| 195 | `char_dohyeon_smile` | `char_dohyeon_smile`, 받은 `char_dohyeon_neutral` | 펜화 → 세미리얼 | P1 |
| 196 | `char_bystander_neutral` | `char_bystander_neutral`, `evt_by_map` | 펜화 → 세미리얼 | P1 |
| 197 | `char_bystander_cry` | `char_bystander_cry`, 받은 `char_bystander_neutral` | 펜화 → 세미리얼 | P1 |
| 198 | `char_bystander_guilty` | `char_bystander_guilty`, 받은 `char_bystander_neutral` | 펜화 → 세미리얼 | P1 |
| 199 | `char_bystander_small_smile` | `char_bystander_small_smile`, 받은 `char_bystander_neutral` | 펜화 → 세미리얼 | P1 |
| 200 | `char_ringleader_neutral` | `char_ringleader_neutral`, `evt_hr_chores` | 펜화 → 세미리얼 | P1 |
| 201 | `char_ringleader_ashamed` | `char_ringleader_ashamed`, 받은 `char_ringleader_neutral` | 펜화 → 세미리얼 | P1 |
| 202 | `char_ringleader_crying` | `char_ringleader_crying`, 받은 `char_ringleader_neutral` | 펜화 → 세미리얼 | P1 |
| 203 | `char_ringleader_defensive` | `char_ringleader_defensive`, 받은 `char_ringleader_neutral` | 펜화 → 세미리얼 | P1 |
| 204 | `char_banjang_neutral` | `char_banjang_neutral`, `evt_a3_mart_group` | 펜화 → 세미리얼 | P1 |
| 205 | `char_banjang_smile` | `char_banjang_smile`, 받은 `char_banjang_neutral` | 펜화 → 세미리얼 | P1 |
| 206 | `char_senior_neutral` | `char_senior_neutral`, `evt_sv_meet` | 배경 비움 · 인물 크기 통일 | P1 |
| 207 | `char_senior_away` | `char_senior_away`, 받은 `char_senior_neutral` | 배경 비움 · 인물 크기 통일 | P1 |
| 208 | `char_senior_nod` | `char_senior_nod`, 받은 `char_senior_neutral` | 배경 비움 · 인물 크기 통일 · 가슴에 남은 이름표 자국 지움 | P1 |
| 209 | `char_senior_smile` | `char_senior_smile`, 받은 `char_senior_neutral` | 배경 비움 · 인물 크기 통일 | P1 |
| 210 | `char_wanderer_neutral` | `char_wanderer_neutral`, `evt_wanderer_last` | 배경 비움 | P1 |

### 4.5 D. 새 이벤트 컷 (6장)

그림체 참고 한 장에 2번 그림체 설명을 글로 붙였다. 21차의 새 컷 5장과 17차에서 남은 하린의 겨울 방문이다.

| # | 작업 | 참고 그림 | 쓰는 곳 | 순서 |
|---|---|---|---|---|
| 242 | `evt_conscience_wash` | `evt_club_sing_nurse` | 양심의 무게 고해 두 편 | P1 |
| 243 | `evt_fam_river` | `evt_bond_dohyeon_1` | 가족 — 강 건너 집 | P1 |
| 244 | `evt_pair_by_hr` | `evt_bond_teacher_1`, 예지 시트, 하린 시트 | 예지와 하린의 밤 | P1 |
| 245 | `evt_bbs_modem` | `evt_bond_teacher_1` | PC통신 모뎀을 찾은 밤 | P2 |
| 246 | `evt_talk_family` | `evt_bond_teacher_1` | 집 얘기 | P2 |
| 247 | `evt_hr_winter_visit` | `evt_a4_seat_choice`, 하린 시트, 서진 시트 | 하린의 겨울 방문(지금은 evt_farewell_harin을 빌림) | P1 |

### 4.6 E. 출정 준비 화면 (5장)

| # | 작업 | 참고 그림 | 화면 자리 | 순서 |
|---|---|---|---|---|
| 248 | `loc_tutorial` | `loc_school`, `bg_storage` | 왼쪽: 7일 낮 탈출 | P1 |
| 249 | `prep_storage` | `bg_storage` | 오른쪽: 창고, 낮 | P1 |
| 250 | `prep_classroom` | `bg_classroom` | 오른쪽: 교실, 낮 | P1 |
| 251 | `prep_storage_night` | 받은 `prep_storage`, `bg_storage_night` | 오른쪽: 창고, 밤 | P2 |
| 252 | `prep_classroom_night` | 받은 `prep_classroom`, `bg_classroom_night` | 오른쪽: 교실, 밤 | P2 |

### 4.7 F. 질병 (2장)

| # | 작업 | 참고 그림 | 쓰는 곳 | 순서 |
|---|---|---|---|---|
| 253 | `icon_status_ill_ache` | `icon_status_sick`, `icon_status_food_poison` | 몸살 아이콘 | P1 |
| 254 | `stand_face_sick` | `stand_base`, 서진 시트 | 입상 아픈 얼굴 | P1 |

식중독 첫 발병 컷은 띄울 장면이 없어 계속 보류한다.

### 4.8 G. 엔딩 (31장)

앞의 28장은 18차 새 엔딩이다. 주인공은 20대 중반이고 얼굴을 크게 그리지 않는다. 마지막 3장은 막마다 배경을 바꾸는 화면을 만든 뒤에 보낸다. `ENDING_NARR_ABSURD`는 엔딩 데이터가 아직 없다.

| # | 작업 | 참고 그림 | 엔딩 | 순서 |
|---|---|---|---|---|
| 255 | `ENDING_PARAMEDIC` | `evt_outing_spring`, 서진 시트 | 가장 먼저 닿는 손 | P1 |
| 256 | `ENDING_SCHOOL_NURSE` | `evt_outing_spring`, 서진 시트, 박 선생님 시트 | 보건실을 지키는 사람 | P1 |
| 257 | `ENDING_CHEF` | `evt_bond_teacher_1`, 서진 시트 | 한 그릇의 온기 | P1 |
| 258 | `ENDING_FARMER` | `evt_outing_spring`, 서진 시트 | 씨앗을 심는 사람 | P1 |
| 259 | `ENDING_WATER_SCIENTIST` | `evt_outing_spring`, 서진 시트 | 맑은 물을 만드는 사람 | P1 |
| 260 | `ENDING_MUSICIAN` | `evt_bond_teacher_1`, 서진 시트 | 그 겨울의 노래 | P1 |
| 261 | `ENDING_COUNSELOR` | `evt_outing_spring`, 서진 시트 | 문을 두드려 주는 사람 | P1 |
| 262 | `ENDING_NEGOTIATOR` | `evt_outing_spring`, 서진 시트 | 사거리의 협상가 | P2 |
| 263 | `ENDING_ATHLETE` | `evt_outing_spring`, 서진 시트 | 다시 달리는 트랙 | P1 |
| 264 | `ENDING_JOURNALIST` | `evt_bond_teacher_1`, 서진 시트 | 기록하는 눈 | P2 |
| 265 | `ENDING_RADIO_HOST` | `evt_bond_teacher_1`, 서진 시트 | 새벽의 목소리 | P2 |
| 266 | `ENDING_ARCHITECT` | `evt_outing_spring`, 서진 시트 | 다시 짓는 사람 | P2 |
| 267 | `ENDING_SCHOLAR` | `evt_outing_spring`, 서진 시트 | 다시 펼친 교과서 | P3 |
| 268 | `ENDING_NETWORK` | `evt_bond_teacher_1`, 서진 시트 | 끊긴 선을 잇는 사람 | P3 |
| 269 | `ENDING_REHAB` | `evt_outing_spring`, 서진 시트 | 선생님의 걸음 | P1 |
| 270 | `ENDING_RECORD_SHOP` | `evt_bond_teacher_1`, 서진 시트 | 여덟 장의 CD | P2 |
| 271 | `ENDING_VET` | `evt_outing_spring`, 서진 시트, 고양이 | 급식이의 주치의 | P1 |
| 272 | `ENDING_SOLDIER` | `evt_outing_spring`, 서진 시트 | 맨 앞에 선 사람 | P2 |
| 273 | `ENDING_NIGHT_SCOUT` | `evt_bond_teacher_1`, 서진 시트 | 밤을 걷는 사람 | P2 |
| 274 | `ENDING_KEEPER` | `evt_outing_spring`, 서진 시트 | 학교를 기억하는 사람 | P1 |
| 275 | `ENDING_SEEKER` | `evt_outing_spring`, 서진 시트 | 이름을 불러 준 사람 | P2 |
| 276 | `ENDING_SHADOW` | `evt_outing_spring`, 서진 시트 | 발소리 없는 사람 | P2 |
| 277 | `ENDING_UNSCATHED` | `evt_outing_spring`, 서진 시트 | 한 번도 쓰러지지 않은 사람 | P2 |
| 278 | `ENDING_CARTOGRAPHER` | `evt_outing_spring`, 서진 시트 | 새벽동 지도 | P3 |
| 279 | `ENDING_MERCHANT` | `evt_outing_spring`, 서진 시트, 반장 시트 | 더불어 장터 | P3 |
| 280 | `ENDING_RATIONER` | `evt_outing_spring`, 서진 시트 | 마지막 통조림 | P3 |
| 281 | `ENDING_NARR_BURDEN` | `evt_bond_teacher_1` | 무게를 든 채로 | P2 |
| 282 | `ENDING_NARR_ABSURD` | `evt_outing_spring`, 서진 시트 | 매일 물을 긷는 사람 | P3 |
| 283 | `ENDING_RESCUE_CROWD` | `evt_outing_spring`, 서진 시트 | 막별 그림 | P3 |
| 284 | `ENDING_RESCUE_ALONE` | `evt_outing_spring`, 서진 시트 | 막별 그림 | P3 |
| 285 | `ENDING_REFLECT_DEFAULT` | `evt_bond_teacher_1` | 막별 그림 | P3 |

### 4.9 B. 겹치기에서 남은 것 (17장, 결정 2 뒤)

| # | 작업 | 참고 그림 | 내용 | 순서 |
|---|---|---|---|---|
| 211 | `evt_a3_dj_research_base` | 받은 `evt_a3_dj_research__fix` | 동료 셋을 지운 바탕(로컬로 실패한 한 장) | P2 |
| 212 | `evt_a4_blood_solo` | `evt_a4_blood`, 서진 시트 | 박 선생님이 없는 판에 쓸 주인공 판 | P2 |
| 213 | `evt_cal_chuseok_add_nurse` | `evt_cal_chuseok`, 박 선생님 시트 | 박 선생님 더하기 | P2 |
| 214 | `evt_cal_chuseok_add_ringleader` | `evt_cal_chuseok`, 하린 시트 | 최하린 더하기 | P2 |
| 215 | `evt_cal_chuseok_add_senior` | `evt_cal_chuseok`, 선배 시트 | 선배 더하기 | P2 |
| 216 | `evt_cal_kimjang_add_nurse` | `evt_cal_kimjang`, 박 선생님 시트 | 박 선생님 더하기 | P2 |
| 217 | `evt_cal_kimjang_add_ringleader` | `evt_cal_kimjang`, 하린 시트 | 최하린 더하기 | P2 |
| 218 | `evt_cal_kimjang_add_senior` | `evt_cal_kimjang`, 선배 시트 | 선배 더하기 | P2 |
| 219 | `evt_cal_dongji_add_bystander` | `evt_cal_dongji`, 예지 시트 | 송예지 더하기 | P2 |
| 220 | `evt_cal_dongji_add_ringleader` | `evt_cal_dongji`, 하린 시트 | 최하린 더하기 | P2 |
| 221 | `evt_cal_dongji_add_senior` | `evt_cal_dongji`, 선배 시트 | 선배 더하기 | P2 |
| 222 | `evt_cal_daeboreum_add_nurse` | `evt_cal_daeboreum`, 박 선생님 시트 | 박 선생님 더하기 | P2 |
| 223 | `evt_cal_daeboreum_add_ringleader` | `evt_cal_daeboreum`, 하린 시트 | 최하린 더하기 | P2 |
| 224 | `evt_cal_daeboreum_add_senior` | `evt_cal_daeboreum`, 선배 시트 | 선배 더하기 | P2 |
| 225 | `evt_cal_new_year_n2` | `evt_cal_new_year` | 로컬 판의 흠: 담요 오른쪽 가장자리가 거칢 | P3 |
| 226 | `evt_a4_finale_raid_n1` | `evt_a4_finale_raid` | 로컬 판의 흠: 아래쪽에 어두운 조각 | P3 |
| 227 | `evt_a4_first_snow_base` | `evt_a4_first_snow` | 로컬 판의 흠: 유리에 눈꽃 낙서가 하나 더 생김 | P3 |

### 4.10 C. 다시 뽑는 바탕 (14장, 결정 2 뒤)

그림체를 바꾼 그림이 `ok`가 된 뒤 그 작업을 참고로 보낸다. 바탕을 받으면 겹은 로컬 도구로 다시 딴다(21차 1부).

| # | 작업 | 참고 그림 | 내용 | 순서 |
|---|---|---|---|---|
| 228 | `evt_a2_cafeteria_base` | 받은 `evt_a2_cafeteria` | 고친 그림에서 동료를 지운 판 | P3 |
| 229 | `evt_a2_review_base` | 받은 `evt_a2_review` | 고친 그림에서 동료를 지운 판 | P3 |
| 230 | `evt_a2_review_prosthetic_base` | 받은 `evt_a2_review_prosthetic` | 고친 그림에서 동료를 지운 판 | P3 |
| 231 | `evt_a2_storm_base` | 받은 `evt_a2_storm` | 고친 그림에서 동료를 지운 판 | P3 |
| 232 | `evt_a3_reinfection_base` | 받은 `evt_a3_reinfection` | 고친 그림에서 동료를 지운 판 | P3 |
| 233 | `evt_a3_rescue_base` | 받은 `evt_a3_rescue` | 고친 그림에서 동료를 지운 판 | P3 |
| 234 | `evt_a3_review_base` | 받은 `evt_a3_review` | 고친 그림에서 동료를 지운 판 | P3 |
| 235 | `evt_a4_blood_other_base` | 받은 `evt_a4_blood_other` | 고친 그림에서 동료를 지운 판 | P3 |
| 236 | `evt_rnd_a2_generator_base` | 받은 `evt_rnd_a2_generator` | 고친 그림에서 동료를 지운 판 | P3 |
| 237 | `evt_rnd_a3_cold_night_base` | 받은 `evt_rnd_a3_cold_night` | 고친 그림에서 동료를 지운 판 | P3 |
| 238 | `evt_talk_08_base` | 받은 `evt_talk_08` | 고친 그림에서 동료를 지운 판 | P3 |
| 239 | `evt_talk_10_base` | 받은 `evt_talk_10` | 고친 그림에서 동료를 지운 판 | P3 |
| 240 | `evt_a4_night_before_n2` | 받은 `evt_a4_night_before` | 고친 그림에서 사람 수를 줄인 판 | P3 |
| 241 | `evt_a4_night_before_n3` | 받은 `evt_a4_night_before` | 고친 그림에서 사람 수를 줄인 판 | P3 |

## 5. 받은 그림 확인

- [ ] 사람 수와 자리가 원화와 같다. 없던 사람·손·물건이 생기지 않았다.
- [ ] 굵은 검은 선·색연필 결·계단식 그림자가 남지 않았다. 2번 그림 옆에 놓아도 튀지 않는다.
- [ ] 얼굴이 인물 시트와 같은 사람으로 보인다(머리 모양·안경·반창고).
- [ ] 선생님의 다친 다리가 **본인의 왼쪽**이다(앞모습이면 화면 오른쪽, 뒷모습이면 화면 왼쪽). 끝은 붕대·접은 바짓단·의족 가운데 하나이고 맨살이 없다. 오른다리와 신발은 온전하다.
- [ ] 서진 이름표가 빈 흰 판 하나다. 색 띠·격자·글자가 없다.
- [ ] 초상은 배경이 비어 있고 테두리가 뿌옇지 않다. 같은 사람의 표정끼리 얼굴·옷·크기가 같다.
- [ ] 계절과 옷이 맞다(하복·패딩), 치마 길이와 스타킹이 원화보다 짧거나 얇아지지 않았다.
- [ ] 글자처럼 보이는 자국이 없다(옥상 SOS와 `evt_talk_10`의 칠판 수식만 예외).
- [ ] 피·상처·선정적인 자세가 없다(마스터 프롬프트 13장).

## 6. 게임에 넣기

> 2026-12-23에 A·H·I·D·E·F·G를 모두 넣었다(1.5절). 아래는 겹치기와 막별 그림을 받은 뒤에 쓸 기준으로 남긴다.

- **A**: `ArtInbox/illustrations/events_정리/사용중/`의 옛 그림을 `교체된_옛판/`으로 옮기고 같은 이름으로 새 그림을 넣은 뒤, 본 저장소에서 `python Tools/apply_event_art.py --check`로 살펴보고 `python Tools/apply_event_art.py`를 돌린다. 이름이 같아 `art_map.json`은 고치지 않는다. EVENT_ART_STYLES.md의 분류표를 고친다.
- **H**: 고친 자리만 원화에 덮은 그림을 A와 같은 길로 넣는다. 엔딩 4장은 `ArtInbox/illustrations/`의 원본을 바꾸고 1920×1080 jpg로 줄여 `Story/Endings/`에 넣는다.
- **I**: 896×1200 투명 png로 줄여 `Resources/Art/Portraits/`에 같은 이름으로 넣는다. jpg였던 선배·유랑자는 옛 jpg를 지운다(이름이 겹친다).
- **받지 않고 고치는 초상 22장**: `ArtInbox/illustrations/char_*.png`를 투명 그대로 896×1200 png로 줄여 넣고 옛 jpg를 지운다. 백은 `char_baek_face`, 구조대는 `char_rescue_face`가 원본이다.
- **D**: 같은 폴더에 넣고 `art_map.json`에 줄을 더한다. 하린의 겨울 방문은 있는 줄의 그림 이름만 바꾼다.
- **E**: 너비를 맞춘 jpg(가는 곳 1600×1200, 준비하는 자리 1080×1440)로 줄여 파일만 넣는다.
- **F**: 아이콘은 128×128, 아픈 얼굴은 `stand_base`와 같은 자리로 맞춰 얼굴 둘레만 오려 680×1024 투명 png로.
- **G**: 1920×1080 jpg로 줄여 `Story/Endings/{엔딩 ID}.jpg`로 넣는다.
- 게임 폴더에 넣는 큰 그림은 가로세로를 4의 배수로 맞춘다.

## 7. 이 문서에 넣지 않은 것

- **16차 탐험 주인공 도트 146장**: 보류. 2026-12-22에 무기를 겹쳐 그리는 방식으로 바꾸면서 옛 무기 그림을 지웠으니, 다시 필요한지부터 정해야 한다.
- **소리·영상**(잠든 좀비 소리, 기침 소리 등): 21차 14·15절.
- **막별 그림 `ENDING_RESCUE_MORNING`**: 새로 만들지 않고 있는 그림을 복사한다.
- **엔딩 그림의 그림체**: 옛 엔딩에도 펜화·색연필이 섞여 있다. 이번에는 다리가 틀린 4장만 고친다.
- **서진의 맨다리·무릎양말**: 2번 컷 몇 장(`evt_a1_eve`, `evt_sv_join` 등)은 검은 스타킹이 아니다. 이번 고치기에는 넣지 않았다.
- **실사풍 무인 배경 16장**: 2번과 크게 부딪치지 않아 이번에는 그대로 둔다.
