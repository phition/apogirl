# 힉스필드 에셋 21차: 이벤트 컷 겹치기 + 아직 안 받은 요청 모음 (2026-12-08)

> **2026-12-23부터 그림 요청은 [22차](HIGGSFIELD_ASSETS_22.md)에서 본다.** 남은 그림 요청을 모두 옮겼다. 이 문서는 겹치는 법(1부)과 옛 프롬프트 기록, 소리·영상 요청(14·15절)으로 남긴다.

두 가지를 한 문서에 담았다.

- **1부 — 새 요청: 이벤트 컷 겹치기.** 동료 수가 판마다 달라서 그림과 상황이 어긋나는 컷을 고친다. 관계 서사가 중요한 이벤트(소풍·수학여행·개인 장면)는 원화를 그대로 쓰고, 단순 이벤트(발전기 고장·김장 같은 달력·사건)는 **동료를 지운 바탕 그림 위에 그때 있는 동료만 올린다** (사용자 결정 2026-12-08). 이벤트 294개의 분류는 [EVENT_ART_CLASSIFICATION.md](EVENT_ART_CLASSIFICATION.md).
- **2부 — 이전 문서(1~20차)에서 아직 받지 않은 요청 전부.** 프롬프트를 원문 그대로 옮겼다. 앞으로 받을 것은 이 문서 하나만 보면 된다. 옛 문서는 기록으로 남긴다.
- **3부 — 받았지만 게임에서 쓰지 않는 것** 목록(프롬프트 없음).
- **작업 제출은 사용자가 한다.** 나(Claude)는 문서만 쓴다.

## 0. 한눈에 보기

### 0.1 받을 것

| 부 | 묶음 | 절 | 수 | 우선 | 지금 |
|---|---|---|---|---|---|
| 1 | **시험 한 컷** — 추석 바탕 + 박 선생님 더하기 | 0.2 | 2 (아래 수에 포함) | **P0** | 방식이 되는지부터 본다 |
| 1 | 동료를 지운 바탕 — 달력·명절·단순 사건 | 2.1 | 10 | P1 | 원화에 동료가 늘 그려져 있다 |
| 1 | 안 그려진 동료 더하기 — 명절 네 컷 | 3 | 12 | P1 | 하린·선배 등은 있어도 안 보인다 |
| 1 | 동료를 지운 바탕 — 이야기 줄기·치료 줄기 | 2.2 | 29 + 주인공 판 1 | P2 | 같음 |
| 1 | 도서관 컷 손질 | 5 | 1 | P2 | 빈 학교 도서관에 학생 둘이 앉아 있다 |
| 1 | 컷 없는 이벤트의 새 컷 | 6.2 | 5 | P2 3 · P3 2 | 그림 없이 뜬다 (6개는 있는 그림을 빌리면 된다 — 6.1) |
| 1 | 뒷모습 무리 — 사람 수 판 | 2.3 | 9 | P3 | 뒷모습이라 덜 거슬린다 |
| 2 | 20차 질병 그림 | 9 | 2 (+ 보류 1) | 원문대로 | 그림 표·코드가 기다린다 |
| 2 | 19차 출정 준비 화면 그림 | 10 | 5 | 원문대로 | 빌린 그림으로 깔려 있다 |
| 2 | 18차 새 엔딩 그림 | 11 | 27 + 미리 받을 1 + 막별 3 | 원문대로 | 새 엔딩 27종이 배경색만 깔린다 |
| 2 | 17차 하린의 겨울 방문 | 12 | 1 | 원문대로 | 작별 컷을 빌려 쓴다 |
| 2 | 16차 잠든 좀비 소리 다시 받기 | 13 ([16차] 7절) | 1 | 원문대로 | 코 고는 소리처럼 들린다 |
| 2 | 16차 탐험 주인공 그림 (옷 5벌·무기 겹치기) | 13 | 146 | **보류** | "크레딧을 채운 뒤 사용자가 말하면" |
| 2 | 독감 기침 소리 (문서에 없던 것) | 14 | 1 | P2 | 코드가 부르는데 파일이 없다 |
| 2 | 1차 소리·영상 | 15 | 소리 72 · 영상 7 (시작 이미지 3) | **결정 4** | 받은 적 없고, 게임에 틀 자리도 없다 |

- 1부 합계 67장(P1 22 · P2 34 · P3 11), 2부에서 바로 받을 수 있는 것 38개(그림 36 · 소리 2).
- 2부의 근거는 문서 20개의 파일 이름을 `Assets/`·`ArtInbox/`와 대조한 조사다. 18·19·20차와 16차는 **하나도 받지 않은 상태**임을 폴더에서 직접 확인했다.

### 0.2 먼저 할 것 — 한 컷 시험 (P0)

겹치기는 아직 한 번도 해 보지 않은 방식이라, **추석 컷 한 장으로 먼저 시험**하고 나머지를 제출한다 (사용자 결정 2026-12-08: 결정 1의 (가)로 시험).

| 받을 것 | 프롬프트 | 참고 이미지 |
|---|---|---|
| `evt_cal_chuseok_base.png` — 예지·도현을 지운 판 | 2.1의 첫 블록 | `ArtInbox/illustrations/events_정리/사용중/evt_cal_chuseok.png` |
| `evt_cal_chuseok_add_nurse.png` — 박 선생님을 더한 판 | 3절의 첫 블록 | ① 같은 원화 ② `ArtInbox/illustrations/char_nurse_sheet.png` |

- 모델은 `nano_banana_2_1`과 `seedream_v5_pro` 둘 다 한 번씩 뽑아 비교한다(그러면 4장). 파일 이름 끝에 `_nb`·`_sd`를 붙여 `ArtInbox/illustrations/layers21/`에 넣는다.
- 참고 이미지는 게임에 들어간 jpg가 아니라 **원본 png**(2688×1520)를 넣는다 — 겹치기 컷 44장과 도서관 컷 모두 `events_정리/사용중/`에 원본이 있다. 차이도 이 원본과 낸다.
- 받으면 `code_temp/apogirl/tools/h21/cut/layer_cut.py`로 바로 오린다. 내는 것: 맞춘 바탕, 사람 겹(둘레만 자른 png + 자리값), 조합마다 겹쳐 본 그림, 차이 지도, 숫자 보고.

**볼 숫자.** 편집 모델은 지운 자리 말고도 그림 전체를 조금씩 바꾼다(떨림). 도구는 크기·자리(반 화소까지)·색을 원화에 맞춘 뒤 차이를 낸다.

| 숫자 | 뜻 | 가짜 바탕으로 미리 돌려 본 값 (떨림 없음 → 약 → 보통 → 셈) |
|---|---|---|
| 떨림 가운데값 | 안 바뀌어야 할 곳의 색 차이(0~441) | 0 → 1.5 → 2.6 → 4.5 |
| 떨림 상위 1% | 선·무늬가 밀린 정도 | 0.1 → 7 → 16 → 25 |
| 엉뚱하게 바뀐 넓이 | 사람 자리가 아닌데 사람처럼 잡힌 화소 | 0 → 0 → 0 → 21,000 |
| 이음매 | 겹 가장자리 바로 밖의 차이 | 5.1 → 5.8 → 6.5 → 7.5 |

가짜 바탕(원화에서 두 사람 자리를 흐리게 메우고 떨림을 입힌 것)으로는 '보통'까지 사람이 깔끔하게 오려졌고, '셈'(그림 전체를 다시 그린 수준)에서 엉뚱한 곳이 잡히기 시작했다. 진짜 편집 결과가 어느 단계인지는 받아 봐야 안다 — **떨림 가운데값 3 이하·엉뚱한 넓이 0**이면 (가)로 가고, 넘으면 모델을 바꾸거나 (나)·(다)로 간다.

**겹치는 두 사람 (시험에서 같이 본다).** 갈리는 동료 둘이 서로 겹쳐 그려진 컷은, 앞사람이 없는 판에서 **뒷사람의 가려졌던 부분이 원화에 없어** 구멍이 난다. 추석 컷은 예지의 치맛자락과 도현의 무릎이 조금 맞닿는다(약 1,000화소). 도구가 맞닿은 넓이를 재서 알려 주고, 눈에 띄는 컷만 "앞사람 한 명만 지운 판"을 한 장 더 받는다(뒷사람이 온전히 그려진다) — 몇 컷이 해당하는지는 바탕을 받아야 알 수 있다.

**로컬 시험 결과 (2026-12-09 — 힉스필드 대신 이 PC의 ComfyUI로).** 사용자가 고른 FLUX.2 klein 4B(Apache 2.0, 4단계 가속판 — RTX 4070 SUPER 12GB에서 한 번에 20~60초)로 추석 컷을 돌렸다. 힉스필드 판은 받지 않았다.

- **방식**: 두 사람 둘레만 잘라 편집하고, 사람 자리 밖은 원화 화소를 그대로 다시 붙인다(자리 밖은 원화와 똑같다). **한 사람씩 차례로 지운다**(앞사람부터) — k번째 사람의 겹은 그 사람을 지우기 직전 그림의 화소라서, 맞닿은 두 사람이 깔끔하게 갈리고 뒷사람의 가려진 부분도 채워진 채로 겹이 된다. "앞사람만 지운 판"을 따로 받을 필요가 없다. 도구 `code_temp/apogirl/tools/h21/cut/chain_cut.py`(+ `klein_edit.py`, `layer_cut.py`의 `stitch`), 설정 `spec_chain_chuseok.py`.
- **숫자**: 엉뚱하게 바뀐 넓이 0·0, 이음매 7.4·7.7, 다 겹친 그림과 원화의 차이 평균 0.27(0~441). 네 조합(없음·예지·도현·둘 다)을 눈으로 봤고 어색한 데를 찾지 못했다.
- **안 되는 것**: 그림 전체를 줄여 넣으면 지우라고 하지 않은 사람까지 지운다(선생님이 사라지고 단발 여학생은 머리만 남았다). 둘레 가장자리에 사람이 걸쳐 잘려도 그 사람을 지운다. 그래서 컷마다 둘레 상자·사람 상자·지우는 차례를 손으로 잡아야 한다.
- **더하기(박 선생님)**: 기준 시트를 둘째 참고 이미지로 넣으니 옷은 시트대로 그려졌다. 다만 단발 여학생과 선생님 사이가 좁아 아이처럼 작게 그려졌다 — 자리·크기는 더 손봐야 한다(한 번만 돌렸다). 더한 판은 편집한 둘레 전체의 색이 조금 달라져(붉은 기 −, 푸른 기 +) 그대로 쓰면 좌우 톤이 어긋난다 — `add_stitch.py`가 둘레 안의 색을 원화에 맞춘 뒤 더한 사람 자리만 원화 위에 붙인다(그 밖은 원화 화소 그대로).
- 그림은 `Builds/Layers21/`(git 제외). 모델 파일 3개는 `H:\Comfy-Desktop\ComfyUI-Shared\models\`. H:가 exFAT라 파일을 넣은 뒤 폴더 수정 시각을 갱신해야 ComfyUI 목록에 뜬다.

**로컬로 먼저 만든 것 (2026-12-09 — 사용자 요청: 힉스필드에 요청하려던 것 가운데 로컬로 될 만한 것부터).** 같은 방식으로 1부의 지우는 그림을 모두 돌렸다. 받는 곳 `ArtInbox/illustrations/layers21/`에 100개(바탕 38 · 겹 36 + 겹 표 13 · 사람 수 판 9 · 도서관 손질 1 · 추석 포함)를 넣었다. 원화는 건드리지 않았다.

- **된 것 (43컷)**: 2.1 P1 10컷(추석 포함) · 2.2 P2 29컷 가운데 28컷 · 2.3 사람 수 판 4컷(9장) · 5절 도서관 손질. 한 사람 컷은 지운 판만, 두 사람 이상 컷은 겹(`{컷}_L_{동료}.png`)과 겹 표(`{컷}_layers.json` — 겹치는 차례·자리)까지.
- **작은 흠이 남은 것 (5컷, 넣기는 했다)**: `evt_a4_night_before`(가방 옆 눈밭에 세로 이음매) · `evt_cal_new_year` 2명 판(남은 담요 오른쪽 가장자리가 거칠다) · `evt_a4_finale_raid` 1명 판(아래쪽에 어두운 조각) · `evt_a3_reinfection`(침대 밑에 신발이 남았다) · `evt_a4_first_snow`(유리에 눈꽃 낙서가 하나 더 생겼다). 거슬리면 이 컷만 힉스필드로 다시 받는다.
- **안 된 것 (1컷)**: `evt_a3_dj_research` — 예지·도현은 지워지는데 박 선생님은 프롬프트·둘레·씨앗을 바꿔 스무 번 넘게 돌려도 안 지워지고 뒤쪽 윤 선생님을 대신 지운다. 이 컷의 바탕은 힉스필드로 받는다(넣지 않았다).
- **로컬로 하지 않은 것**: 안 그려진 동료 더하기 12장(3절 — 자리·크기가 맞지 않아 보류) · 주인공 판 `evt_a4_blood_solo`(사람을 바꿔 그려야 한다) · 새 컷 5장 · 2부(엔딩·출정 준비·질병 그림, 소리·영상, 탐험 스프라이트) — 이 모델은 새로 그리는 그림에는 쓰지 않았다.
- **배운 것**: ① 그림 전체를 넣어 편집하면 채운 자리의 빛·질감이 자연스럽다 — 모델이 옆 사람까지 지워도 사람 상자 밖의 변화는 버리니(원화 그대로) 괜찮다. 좁은 둘레는 문맥이 모자라 얼룩이 지거나 머리만 남는다. ② "무엇을 하는 사람"이라고 쓰면 그 동작(가리키는 손·숟가락)을 남기려 한다 — "머리·옷·팔·다리·신발까지 모두 지운다"처럼 부위를 늘어놓으면 잘 지운다. ③ 잡힌 넓이 같은 숫자로는 "몸통만 남음"을 못 잡는다 — 씨앗 다섯 개로 뽑아 눈으로 고른다(`cand.py`). ④ 한 번에 안 지워진 조각(다리·팔)은 그 조각만 다시 지우는 덧걸음으로 같은 사람의 겹에 합친다. ⑤ 가방처럼 상자 가장자리에 걸친 물건을 모델이 같이 지우면 잘린다 — 상자 밖으로 번지지 않게 하는 옵션(`limit_tight`)과 상자 다듬기로 고친다.
- **새 컷 한 장 시험 (2026-12-09, 6.2의 N5 「집 얘기」 — 사용자 요청: 통일감 있게 나오는지)**: 새로 그리면 통일감이 없다. 글만 · 기준 시트 2장 · 시트 + 그림체 참고 컷 · 기존 컷만 참고, 네 방식 모두 선이 굵고 납작한 그림체에 배경이 단순하게 나와 기존 컷(붓 느낌의 명암·정밀한 배경)과 한눈에 다르고, 윤 선생님의 접은 바짓단이 지켜지지 않거나 다리가 하나 더 그려지기도 했다. **기존 컷을 고쳐 그리면(`evt_talk_07`의 자세만 바꾸기) 그림체·인물·방은 그대로 맞는다** — 다만 같은 방·같은 구도의 변주만 되고, 옷(검은 스타킹·무릎 덮는 치마)을 프롬프트에 적어 주지 않으면 원화와 달라진다. 결론: 새 컷 5장은 힉스필드로 받는 쪽이 맞다(기존 컷과 방·인물이 같은 컷만 로컬 고쳐 그리기가 후보). 도구 `klein_new.py`(글 + 참고 이미지로 새 그림), 그림 `Builds/Layers21/new_n5_*.jpg`.
- 도구(`code_temp/apogirl/tools/h21/cut/`): `batch21.py`(43컷의 프롬프트·상자, `python batch21.py [컷…|p1|p2|p3|all]`) · `batch21_override.json`(컷별 고친 프롬프트·둘레·씨앗·덧걸음) · `chain_cut.py`(시도 사다리·덧걸음 `merge`) · `cand.py`(씨앗별 후보 모아 보기) · `rev.py`(원화·바탕 나란히) · `install21.py`(받는 폴더에 넣기 + 모아 보기). 모아 본 그림은 `Builds/Layers21/local21_overview_{1,2,3,counts}.jpg`.

### 0.3 결정 필요

1. **겹을 만드는 법**
   - **(가) 바탕 한 장만 받고, 사람 겹은 원화와 바탕의 차이로 내가 오린다 (추천 — 사용자 결정 2026-12-08: 이 안으로 시험한다).** 원화의 화소를 그대로 쓰니 인물이 원화와 똑같고 요청이 가장 적다. 약점: 편집 모델이 그림 전체를 조금씩 바꾸면 겹의 가장자리가 티 날 수 있다 — 0.2의 시험으로 확인한다.
   - (나) 사람마다 "그 사람만 남기고 나머지는 흰 배경" 판을 한 장씩 더 받는다. 겹이 깔끔하지만 장수가 겹 수만큼 늘고(+61), 인물이 다시 그려져 원화와 조금 달라진다.
   - (다) 겹 없이 조합마다 통 그림을 받는다. 가장 안전하지만 두 명이면 3장·세 명이면 7장이라 93장이 되고 빌드 용량이 늘어난다.
   - **(라) 로컬 klein 4B로 직접 만든다 (2026-12-09 시험, 0.2).** 추석 컷이 깔끔하게 나왔다. 크레딧이 들지 않고, 한 사람씩 지울 수 있어 겹이 (가)보다 정확하다. 약점: 컷마다 상자·차례를 손으로 잡아야 한다. **2026-12-09 지우는 그림 44컷 가운데 43컷을 이 안으로 만들었다(0.2 "로컬로 먼저 만든 것") — 작은 흠 5컷, 안 된 것 1컷(`evt_a3_dj_research`).**
2. **안 그려진 동료 더하기(3절)의 범위** — 명절 네 컷만(추천, 12장) / 겹치기 컷 전부 / 하지 않는다(원화에 그려진 사람만 빠진다).
3. **경계에 있는 컷** — 방송을 듣는 무리 3컷(좌석 수·이름 중계·마지막 방송), 첫눈, 막 평가 3컷은 "누구와 있느냐가 장면의 뜻"이라고 보면 원화로 둘 수도 있다. 지금은 겹치기(P2)에 넣었다. 빼려면 2.2에서 그 줄만 건너뛴다.
4. **1차 소리·영상(15절)** — 배경음악 16곡·반복 환경음 16개·영상 7개는 받은 적도 없고 게임에 트는 코드도 없다. (가) 배경음악·환경음만 살리고 영상·예비 소리는 접는다(추천 — 지금 게임의 음악은 CD 8곡뿐이다) / (나) 전부 보류 / (다) 전부 접는다.

### 0.4 넣는 곳

| 것 | 받는 곳 | 형식 |
|---|---|---|
| 1부 바탕·더하기·사람 수 판·손질 | `ArtInbox/illustrations/layers21/` | **png**(jpg는 차이를 낼 때 잡티가 낀다), 16:9, 2k 이상 — 원화 크기(1920×1080)에는 내가 맞춘다 |
| 1부 새 컷 | `ArtInbox/illustrations/events21/` | png, 16:9, 2k 이상 |
| 2부 | 각 절의 원문에 적힌 곳 그대로 | |

파일 이름은 표·제목에 적힌 그대로 쓴다.

# 1부. 새 요청 — 이벤트 컷 겹치기

## 1. 방식

**무엇이 문제였나.** 이벤트 컷은 이벤트마다 한 장으로 고정인데, 동료는 판마다 다르다. 컷 283장을 모두 보니 대부분(이벤트 223개)은 주인공·윤 선생님만 나오거나 사람이 없거나 그 인물의 장면이라 문제가 없고, **합류가 갈리는 동료가 그려졌는데 이벤트는 그 사람에게 묶이지 않은 컷이 48개 이벤트(컷 44장)** 였다. 예: 추석 옥상에 도현·예지가 그려져 있는데 둘 다 없는 판에서도 그 그림이 뜬다.

**어떻게 고치나.**

- 갈리는 동료 = 도현·박 선생님·예지·하린·선배. 주인공과 윤 선생님은 늘 있으니 바탕에 남긴다.
- 컷마다 **동료를 지운 바탕 `{컷}_base`** 를 원화를 고쳐 한 장 받는다(2절).
- 사람 겹은 원화와 바탕의 차이에서 오려 낸다(결정 1 가). 겹은 사람 둘레만 잘라 자리값과 함께 둔다.
- 동료가 **한 명만** 갈리는 컷은 겹이 필요 없다 — 있으면 원화, 없으면 바탕.
- 원화에 안 그려진 동료는 **한 사람씩 더한 판 `{컷}_add_{npc}`** 로 겹을 만든다(3절, 명절 네 컷).
- 뒷모습 무리는 누군지 알 수 없으니 **사람 수 판 `{컷}_n{수}`** 으로 한다(2.3).

**게임 쪽 작업은 그림을 받은 뒤 따로 한다(아직 하지 않았다).** 그림 표(`art_map.json`)의 이벤트 줄에 겹 목록(그림·누구·자리)을 더하고, 대화 배경이 바탕 위에 겹을 쌓게 하고, 같은 컷을 쓰는 다른 화면(생활기록부의 폴라로이드 등)도 겹을 알게 해야 한다. "거점에 있다"의 기준(합류했고 떠나지 않았다 / 외출·격리 중은 빼는가)은 그때 정한다.

**모델·규격.**

- 편집 모델(`nano_banana_2_1` 또는 `seedream_v5_pro`)에 **그 컷의 원화를 참고 이미지로** 넣는다 — 게임의 jpg가 아니라 원본 png(`ArtInbox/illustrations/events_정리/사용중/{컷}.png`). `gpt_image_2_6`은 그림 전체를 새로 그리는 편이라 차이를 내기에 불리할 수 있다 — 시험에서 비교한다.
- 16:9, 2k 이상, png. 프롬프트는 블록을 그대로 붙이면 된다(안전 문구까지 들어 있다).
- 인물은 원화에서의 모습으로 가리켰다(옷이 평소와 다른 컷이 있다). 모델이 엉뚱한 사람을 지우면 "the boy"·"the woman"처럼 더 짧게 줄여 다시 뽑는다.

**결과에서 볼 것.**

- 주인공·윤 선생님의 얼굴과 자세가 원화와 같은가.
- 지운 자리가 자연스럽게 메워졌는가(의자·바닥·창).
- 지운 사람이 쥐고 있던 손전등·그릇의 빛과 자리가 프롬프트대로 남았는가.
- 그림의 다른 곳(창밖·소품)이 바뀌지 않았는가.

## 2. 동료를 지운 바탕 `{컷}_base` (39장 + 주인공 판 1장 + 사람 수 판 9장)

### 2.1 P1 — 달력·명절·단순 사건 (10장)

**`evt_cal_chuseok_base.png`** — 추석 옥상 — 왼쪽 예지·도현 · 바탕 + 겹 2 · 쓰는 이벤트 `CAL_CHUSEOK`
- 참고 이미지: `ArtInbox/illustrations/events_정리/사용중/evt_cal_chuseok.png`
```
Edit the reference image. Completely remove these 2 people, as if they had never been in the picture: (1) the girl with long dark hair tied low sitting at the far left hugging her knees; (2) the laughing boy in the green track jacket holding up a piece of food. Where they sat, show the empty straw mat and the concrete rooftop floor. The low table with the food stays. Keep the girl with the short black bob haircut and the middle-aged man with glasses in the gray cardigan exactly as drawn — same face, pose, clothes and position. Keep the composition, camera angle, lighting, colors, line art, painterly shading and every other detail unchanged. Do not add any new person or object, do not redraw the rest of the image. 16:9. No gore, no blood, no visible wounds, no sexualized poses or revealing clothing, modest school uniforms, no text, no logo, no watermark.
```

**`evt_cal_kimjang_base.png`** — 김장 — 왼쪽 도현·오른쪽 예지 · 바탕 + 겹 2 · 쓰는 이벤트 `CAL_KIMJANG`
- 참고 이미지: `ArtInbox/illustrations/events_정리/사용중/evt_cal_kimjang.png`
```
Edit the reference image. Completely remove these 2 people, as if they had never been in the picture: (1) the boy in the green track jacket and apron at the left; (2) the girl with two low pigtails in an apron, second from the right. Only the bob-haired girl (center) and the man (right) remain around the big red basin. Where the others were, show the kitchen counter, the stool and the tiled floor. The basin and the cabbages stay. Keep the girl with the short black bob haircut and the middle-aged man with glasses in the gray cardigan exactly as drawn — same face, pose, clothes and position. Keep the composition, camera angle, lighting, colors, line art, painterly shading and every other detail unchanged. Do not add any new person or object, do not redraw the rest of the image. 16:9. No gore, no blood, no visible wounds, no sexualized poses or revealing clothing, modest school uniforms, no text, no logo, no watermark.
```

**`evt_cal_dongji_base.png`** — 동지 팥죽 — 뒤쪽 도현·오른쪽 박 선생님 · 바탕 + 겹 2 · 쓰는 이벤트 `CAL_DONGJI`
- 참고 이미지: `ArtInbox/illustrations/events_정리/사용중/evt_cal_dongji.png`
```
Edit the reference image. Completely remove these 2 people, as if they had never been in the picture: (1) the smiling boy standing in the background between the girl and the man; (2) the woman in the white coat sitting at the right, laughing behind her hand. Where they were, show the dark classroom window and an empty chair. The lantern, the pot on the burner and the crutch stay. Keep the girl with the short black bob haircut and the middle-aged man with glasses in the gray cardigan exactly as drawn — same face, pose, clothes and position. Keep the composition, camera angle, lighting, colors, line art, painterly shading and every other detail unchanged. Do not add any new person or object, do not redraw the rest of the image. 16:9. No gore, no blood, no visible wounds, no sexualized poses or revealing clothing, modest school uniforms, no text, no logo, no watermark.
```

**`evt_cal_daeboreum_base.png`** — 대보름 운동장 — 가운데 도현·예지 · 바탕 + 겹 2 · 쓰는 이벤트 `CAL_DAEBOREUM`
- 참고 이미지: `ArtInbox/illustrations/events_정리/사용중/evt_cal_daeboreum.png`
```
Edit the reference image. Completely remove these 2 people, as if they had never been in the picture: (1) the boy in the green padded jacket and scarf standing behind the fire barrel; (2) the girl in the beige puffer jacket standing in the middle. Where they stood, show the snowy schoolyard and the school building. The fire barrel, the sack of nuts and the crutches stay. Keep the girl with the short black bob haircut and the middle-aged man with glasses in the gray cardigan exactly as drawn — same face, pose, clothes and position. Keep the composition, camera angle, lighting, colors, line art, painterly shading and every other detail unchanged. Do not add any new person or object, do not redraw the rest of the image. 16:9. No gore, no blood, no visible wounds, no sexualized poses or revealing clothing, modest school uniforms, no text, no logo, no watermark.
```

**`evt_rnd_a2_generator_base.png`** — 발전기 고장 — 오른쪽 도현·박 선생님 · 바탕 + 겹 2 · 쓰는 이벤트 `RND_A2_GENERATOR`
- 참고 이미지: `ArtInbox/illustrations/events_정리/사용중/evt_rnd_a2_generator.png`
```
Edit the reference image. Completely remove these 2 people, as if they had never been in the picture: (1) the teenage boy in the green track jacket with white stripes (short messy black hair, small bandage on his forehead); (2) the woman in the white coat sitting at the far right. Where they sat, show two empty chairs at the desks. The food trays, the flashlight beam and the dark windows stay. Keep the girl with the short black bob haircut and the middle-aged man with glasses in the gray cardigan exactly as drawn — same face, pose, clothes and position. Keep the composition, camera angle, lighting, colors, line art, painterly shading and every other detail unchanged. Do not add any new person or object, do not redraw the rest of the image. 16:9. No gore, no blood, no visible wounds, no sexualized poses or revealing clothing, modest school uniforms, no text, no logo, no watermark.
```

**`evt_rnd_a3_cold_night_base.png`** — 추운 밤(겨울 연료 이야기도 같은 그림) — 오른쪽 도현·박 선생님 · 바탕 + 겹 2 · 쓰는 이벤트 `RND_A3_COLD_NIGHT`, `TALK_WINTER_FUEL`
- 참고 이미지: `ArtInbox/illustrations/events_정리/사용중/evt_rnd_a3_cold_night.png`
```
Edit the reference image. Completely remove these 2 people, as if they had never been in the picture: (1) the boy in the green track jacket sitting with his knees up; (2) the woman in the khaki vest huddled at the far right. Where they sat, show the blankets and bedding on the floor. The lantern and the bucket stay. Keep the girl with the short black bob haircut and the middle-aged man with glasses in the gray cardigan exactly as drawn — same face, pose, clothes and position. Keep the composition, camera angle, lighting, colors, line art, painterly shading and every other detail unchanged. Do not add any new person or object, do not redraw the rest of the image. 16:9. No gore, no blood, no visible wounds, no sexualized poses or revealing clothing, modest school uniforms, no text, no logo, no watermark.
```

**`evt_cal_final_exam_base.png`** — 기말고사 — 뒤 책상 도현 · 지운 판 한 장 (있으면 원화) · 쓰는 이벤트 `CAL_FINAL_EXAM`
- 참고 이미지: `ArtInbox/illustrations/events_정리/사용중/evt_cal_final_exam.png`
```
Edit the reference image. Completely remove the boy in the green track suit writing at the desk in the back, as if that person had never been in the picture. Show his desk and chair empty, with no exam paper on it. Keep the girl with the short black bob haircut and the middle-aged man with glasses in the gray cardigan exactly as drawn — same face, pose, clothes and position. Keep the composition, camera angle, lighting, colors, line art, painterly shading and every other detail unchanged. Do not add any new person or object, do not redraw the rest of the image. 16:9. No gore, no blood, no visible wounds, no sexualized poses or revealing clothing, modest school uniforms, no text, no logo, no watermark.
```

**`evt_cal_vacation_base.png`** — 방학식 — 왼쪽 도현 · 지운 판 한 장 (있으면 원화) · 쓰는 이벤트 `CAL_VACATION`
- 참고 이미지: `ArtInbox/illustrations/events_정리/사용중/evt_cal_vacation.png`
```
Edit the reference image. Completely remove the boy in the green track jacket leaning back in his chair at the left with his hands behind his head, as if that person had never been in the picture. Show his chair and desk empty, pushed in by the window. Keep the girl with the short black bob haircut and the middle-aged man with glasses in the gray cardigan exactly as drawn — same face, pose, clothes and position. Keep the composition, camera angle, lighting, colors, line art, painterly shading and every other detail unchanged. Do not add any new person or object, do not redraw the rest of the image. 16:9. No gore, no blood, no visible wounds, no sexualized poses or revealing clothing, modest school uniforms, no text, no logo, no watermark.
```

**`evt_cal_summer_festival_base.png`** — 여름 축제(옥상 별) — 오른쪽 도현 · 지운 판 한 장 (있으면 원화) · 쓰는 이벤트 `CAL_SUMMER_FESTIVAL`
- 참고 이미지: `ArtInbox/illustrations/events_정리/사용중/evt_cal_summer_festival.png`
```
Edit the reference image. Completely remove the boy in the green track jacket lying on his back at the right with his hands behind his head, as if that person had never been in the picture. Show the empty straw mat and the rooftop railing where he lay. The lantern and the wooden bat stay. Keep the girl with the short black bob haircut and the middle-aged man with glasses in the gray cardigan exactly as drawn — same face, pose, clothes and position. Keep the composition, camera angle, lighting, colors, line art, painterly shading and every other detail unchanged. Do not add any new person or object, do not redraw the rest of the image. 16:9. No gore, no blood, no visible wounds, no sexualized poses or revealing clothing, modest school uniforms, no text, no logo, no watermark.
```

**`evt_cal_chobok_base.png`** — 초복 — 왼쪽 도현(주인공이 국을 건네는 손을 고쳐야 한다) · 지운 판 한 장 (있으면 원화) · 쓰는 이벤트 `CAL_CHOBOK`
- 참고 이미지: `ArtInbox/illustrations/events_정리/사용중/evt_cal_chobok.png`
```
Edit the reference image. Completely remove the boy in the green track jacket at the left holding out a bowl, as if that person had never been in the picture. The girl now ladles the soup into the bowl in her own other hand, with no arm reaching in from the left. Where he sat, show the straw mat, the fan and the lantern. Keep the girl with the short black bob haircut and the middle-aged man with glasses in the gray cardigan exactly as drawn — same face, pose, clothes and position. Keep the composition, camera angle, lighting, colors, line art, painterly shading and every other detail unchanged. Do not add any new person or object, do not redraw the rest of the image. 16:9. No gore, no blood, no visible wounds, no sexualized poses or revealing clothing, modest school uniforms, no text, no logo, no watermark.
```

### 2.2 P2 — 이야기 줄기의 무리 컷·치료 줄기

**`evt_a1_raid_warning_base.png`** — 1막 습격 경고 — 오른쪽 담요 속 도현 · 지운 판 한 장 (있으면 원화) · 쓰는 이벤트 `A1_RAID_WARNING`
- 참고 이미지: `ArtInbox/illustrations/events_정리/사용중/evt_a1_raid_warning.png`
```
Edit the reference image. Completely remove the boy huddled under the plaid blanket at the right, by the cabinet, as if that person had never been in the picture. The plaid blanket lies folded on the floor by the cabinet. The kneeling girl rests her outstretched hand on the stacked desks instead of reaching toward him. Keep the girl with the short black bob haircut and the middle-aged man with glasses in the gray cardigan exactly as drawn — same face, pose, clothes and position. Keep the composition, camera angle, lighting, colors, line art, painterly shading and every other detail unchanged. Do not add any new person or object, do not redraw the rest of the image. 16:9. No gore, no blood, no visible wounds, no sexualized poses or revealing clothing, modest school uniforms, no text, no logo, no watermark.
```

**`evt_a2_opening_base.png`** — 2막 시작 — 매트 위 도현 · 지운 판 한 장 (있으면 원화) · 쓰는 이벤트 `A2_OPENING`
- 참고 이미지: `ArtInbox/illustrations/events_정리/사용중/evt_a2_opening.png`
```
Edit the reference image. Completely remove the boy in the green track jacket sitting beside the girl, holding a hand fan, as if that person had never been in the picture. The hand fan lies on the blue gym mat where he sat. Keep the girl with the short black bob haircut and the middle-aged man with glasses in the gray cardigan exactly as drawn — same face, pose, clothes and position. Keep the composition, camera angle, lighting, colors, line art, painterly shading and every other detail unchanged. Do not add any new person or object, do not redraw the rest of the image. 16:9. No gore, no blood, no visible wounds, no sexualized poses or revealing clothing, modest school uniforms, no text, no logo, no watermark.
```

**`evt_a2_cafeteria_base.png`** — 급식실 — 오른쪽 앞 도현 · 지운 판 한 장 (있으면 원화) · 쓰는 이벤트 `A2_CAFETERIA`
- 참고 이미지: `ArtInbox/illustrations/events_정리/사용중/evt_a2_cafeteria.png`
```
Edit the reference image. Completely remove the boy in the green track jacket eating at the right front, as if that person had never been in the picture. His chair is empty and pushed in, and his food tray is gone. The girl at the left and the older man across the table stay. Keep the girl with the short black bob haircut and the middle-aged man with glasses in the gray cardigan exactly as drawn — same face, pose, clothes and position. Keep the composition, camera angle, lighting, colors, line art, painterly shading and every other detail unchanged. Do not add any new person or object, do not redraw the rest of the image. 16:9. No gore, no blood, no visible wounds, no sexualized poses or revealing clothing, modest school uniforms, no text, no logo, no watermark.
```

**`evt_a2_plan_next_base.png`** — 다음 계획 — 오른쪽 도현(손전등 빛은 남긴다) · 지운 판 한 장 (있으면 원화) · 쓰는 이벤트 `A2_PLAN_NEXT`
- 참고 이미지: `ArtInbox/illustrations/events_정리/사용중/evt_a2_plan_next.png`
```
Edit the reference image. Completely remove the yawning boy in the green track jacket standing at the right with a flashlight, as if that person had never been in the picture. The flashlight now stands on the table by the tin cup, still lighting the floor plan the same way. Keep the girl with the short black bob haircut and the middle-aged man with glasses in the gray cardigan exactly as drawn — same face, pose, clothes and position. Keep the composition, camera angle, lighting, colors, line art, painterly shading and every other detail unchanged. Do not add any new person or object, do not redraw the rest of the image. 16:9. No gore, no blood, no visible wounds, no sexualized poses or revealing clothing, modest school uniforms, no text, no logo, no watermark.
```

**`evt_a2_storm_base.png`** — 폭풍 — 책상 미는 도현 · 지운 판 한 장 (있으면 원화) · 쓰는 이벤트 `A2_STORM`
- 참고 이미지: `ArtInbox/illustrations/events_정리/사용중/evt_a2_storm.png`
```
Edit the reference image. Completely remove the boy in the green jacket pushing the desk and holding a flashlight, as if that person had never been in the picture. The girl pushes the desk against the broken window alone. The lit flashlight lies on the nearest desk. Keep the girl with the short black bob haircut exactly as drawn — same face, pose, clothes and position. Keep the composition, camera angle, lighting, colors, line art, painterly shading and every other detail unchanged. Do not add any new person or object, do not redraw the rest of the image. 16:9. No gore, no blood, no visible wounds, no sexualized poses or revealing clothing, modest school uniforms, no text, no logo, no watermark.
```

**`evt_a2_finale_base.png`** — 2막 끝 습격 — 앞 박 선생님·창가 도현 · 바탕 + 겹 2 · 쓰는 이벤트 `A2_FINALE`
- 참고 이미지: `ArtInbox/illustrations/events_정리/사용중/evt_a2_finale.png`
```
Edit the reference image. Completely remove these 2 people, as if they had never been in the picture: (1) the woman in the white coat rolling bandages at the table in the left foreground; (2) the boy in the green jacket at the window, seen from behind, aiming a flashlight outside. The rolled bandages and the lantern stay on the table with nobody sitting there. The window view with the broken wall and the distant crowd stays, without the flashlight beam. Keep the girl with the short black bob haircut exactly as drawn — same face, pose, clothes and position. Keep the composition, camera angle, lighting, colors, line art, painterly shading and every other detail unchanged. Do not add any new person or object, do not redraw the rest of the image. 16:9. No gore, no blood, no visible wounds, no sexualized poses or revealing clothing, modest school uniforms, no text, no logo, no watermark.
```

**`evt_a3_rescue_base.png`** — 구조 공지 — 환호하는 도현 · 지운 판 한 장 (있으면 원화) · 쓰는 이벤트 `A3_RESCUE_ANNOUNCE`
- 참고 이미지: `ArtInbox/illustrations/events_정리/사용중/evt_a3_rescue.png`
```
Edit the reference image. Completely remove the cheering boy in the green track jacket behind the radio, as if that person had never been in the picture. Show the chalkboard and desks behind where he stood. The radio stays on the desk. Keep the girl with the short black bob haircut and the middle-aged man with glasses in the gray cardigan exactly as drawn — same face, pose, clothes and position. Keep the composition, camera angle, lighting, colors, line art, painterly shading and every other detail unchanged. Do not add any new person or object, do not redraw the rest of the image. 16:9. No gore, no blood, no visible wounds, no sexualized poses or revealing clothing, modest school uniforms, no text, no logo, no watermark.
```

**`evt_a3_finale_base.png`** — 3막 끝 — 문 미는 도현 · 지운 판 한 장 (있으면 원화) · 쓰는 이벤트 `A3_FINALE`
- 참고 이미지: `ArtInbox/illustrations/events_정리/사용중/evt_a3_finale.png`
```
Edit the reference image. Completely remove the boy with a plaid blanket over his green jacket, pushing against the barricaded door, as if that person had never been in the picture. The girl braces against the barricade alone. The man lying under the blanket with the flashlight stays. Keep the girl with the short black bob haircut and the middle-aged man with glasses in the gray cardigan exactly as drawn — same face, pose, clothes and position. Keep the composition, camera angle, lighting, colors, line art, painterly shading and every other detail unchanged. Do not add any new person or object, do not redraw the rest of the image. 16:9. No gore, no blood, no visible wounds, no sexualized poses or revealing clothing, modest school uniforms, no text, no logo, no watermark.
```

**`evt_a3_mart_radio_base.png`** — 마트 교신 — 뒤쪽 박 선생님·도현 · 바탕 + 겹 2 · 쓰는 이벤트 `A3_MART_RADIO`
- 참고 이미지: `ArtInbox/illustrations/events_정리/사용중/evt_a3_mart_radio.png`
```
Edit the reference image. Completely remove these 2 people, as if they had never been in the picture: (1) the woman in the khaki vest in the background, setting the wooden bar across the door; (2) the boy in the green jacket next to her. The wooden bar is already set across the double doors and the corridor behind is empty. The girl with the walkie-talkie in the foreground stays. Keep the girl with the short black bob haircut exactly as drawn — same face, pose, clothes and position. Keep the composition, camera angle, lighting, colors, line art, painterly shading and every other detail unchanged. Do not add any new person or object, do not redraw the rest of the image. 16:9. No gore, no blood, no visible wounds, no sexualized poses or revealing clothing, modest school uniforms, no text, no logo, no watermark.
```

**`evt_day_intrusion_base.png`** — 낮 침입 — 도현·웅크린 예지 · 바탕 + 겹 2 · 쓰는 이벤트 `DAY_INTRUSION`
- 참고 이미지: `ArtInbox/illustrations/events_정리/사용중/evt_day_intrusion.png`
```
Edit the reference image. Completely remove these 2 people, as if they had never been in the picture: (1) the boy in the green track jacket pushing the barricade; (2) the crouching girl with the long ponytail holding a flashlight. The girl with the backpack and the man hold the barricade of desks by themselves. The lit flashlight lies on the floor where the crouching girl was. The hooded silhouettes behind the frosted glass stay. Keep the girl with the short black bob haircut and the middle-aged man with glasses in the gray cardigan exactly as drawn — same face, pose, clothes and position. Keep the composition, camera angle, lighting, colors, line art, painterly shading and every other detail unchanged. Do not add any new person or object, do not redraw the rest of the image. 16:9. No gore, no blood, no visible wounds, no sexualized poses or revealing clothing, modest school uniforms, no text, no logo, no watermark.
```

**`evt_talk_10_base.png`** — 밤 이야기 10 — 칠판 옆 도현 · 지운 판 한 장 (있으면 원화) · 쓰는 이벤트 `TALK_10`
- 참고 이미지: `ArtInbox/illustrations/events_정리/사용중/evt_talk_10.png`
```
Edit the reference image. Completely remove the boy in the dark green jacket standing at the right of the blackboard, as if that person had never been in the picture. Show the wall and the desk behind where he stood. Keep the girl with the short black bob haircut and the middle-aged man with glasses in the gray cardigan exactly as drawn — same face, pose, clothes and position. Keep the composition, camera angle, lighting, colors, line art, painterly shading and every other detail unchanged. Do not add any new person or object, do not redraw the rest of the image. 16:9. No gore, no blood, no visible wounds, no sexualized poses or revealing clothing, modest school uniforms, no text, no logo, no watermark.
```

**`evt_a4_fuel_base.png`** — 연료 — 왼쪽 도현 · 지운 판 한 장 (있으면 원화) · 쓰는 이벤트 `A4_FUEL`
- 참고 이미지: `ArtInbox/illustrations/events_정리/사용중/evt_a4_fuel.png`
```
Edit the reference image. Completely remove the boy in the green track jacket sitting at the left with kindling in his hands, as if that person had never been in the picture. His chair is empty. The split kindling lies in a small pile on the floor. Keep the girl with the short black bob haircut and the middle-aged man with glasses in the gray cardigan exactly as drawn — same face, pose, clothes and position. Keep the composition, camera angle, lighting, colors, line art, painterly shading and every other detail unchanged. Do not add any new person or object, do not redraw the rest of the image. 16:9. No gore, no blood, no visible wounds, no sexualized poses or revealing clothing, modest school uniforms, no text, no logo, no watermark.
```

**`evt_a3_dj_research_base.png`** — DJ 연구원 이야기 — 책상 둘레 박 선생님·도현·예지 · 바탕 + 겹 3 · 쓰는 이벤트 `A3_DJ_RESEARCH`
- 참고 이미지: `ArtInbox/illustrations/events_정리/사용중/evt_a3_dj_research.png`
```
Edit the reference image. Completely remove these 3 people, as if they had never been in the picture: (1) the woman in the khaki vest leaning on the desk at the left; (2) the boy in the green jacket leaning in from the right; (3) the long-haired girl seen from behind at the far right. Only the bob-haired girl sits at the desk by the small lamp-lit radio, with empty chairs around her. The man wrapped in a blanket in the back left stays. Keep the girl with the short black bob haircut and the middle-aged man with glasses in the gray cardigan exactly as drawn — same face, pose, clothes and position. Keep the composition, camera angle, lighting, colors, line art, painterly shading and every other detail unchanged. Do not add any new person or object, do not redraw the rest of the image. 16:9. No gore, no blood, no visible wounds, no sexualized poses or revealing clothing, modest school uniforms, no text, no logo, no watermark.
```

**`evt_a4_seat_count_base.png`** — 좌석 수 — 도현·예지·박 선생님 · 바탕 + 겹 3 · 쓰는 이벤트 `A4_SEAT_COUNT`
- 참고 이미지: `ArtInbox/illustrations/events_정리/사용중/evt_a4_seat_count.png`
```
Edit the reference image. Completely remove these 3 people, as if they had never been in the picture: (1) the boy at the left with a plaid blanket over his green jacket; (2) the girl in the middle hugging her knees; (3) the woman at the right wrapped in a blanket. Only the bob-haired girl counting on her fingers stays, beside the lantern and the radio on the desk. Where the others sat, show the dark classroom, empty chairs and the frosted windows. Keep the girl with the short black bob haircut exactly as drawn — same face, pose, clothes and position. Keep the composition, camera angle, lighting, colors, line art, painterly shading and every other detail unchanged. Do not add any new person or object, do not redraw the rest of the image. 16:9. No gore, no blood, no visible wounds, no sexualized poses or revealing clothing, modest school uniforms, no text, no logo, no watermark.
```

**`evt_a4_ubc_relay_base.png`** — UBC 이름 중계 — 예지·도현·박 선생님 · 바탕 + 겹 3 · 쓰는 이벤트 `A4_UBC_RELAY`
- 참고 이미지: `ArtInbox/illustrations/events_정리/사용중/evt_a4_ubc_relay.png`
```
Edit the reference image. Completely remove these 3 people, as if they had never been in the picture: (1) the girl with the long ponytail at the left with her hands clasped; (2) the grinning boy in the green jacket; (3) the woman in the white coat at the right. Only the bob-haired girl speaking into the microphone stays, with the radio set, the lantern and the mugs. Where the others were, show the dark room and the blankets. Keep the girl with the short black bob haircut exactly as drawn — same face, pose, clothes and position. Keep the composition, camera angle, lighting, colors, line art, painterly shading and every other detail unchanged. Do not add any new person or object, do not redraw the rest of the image. 16:9. No gore, no blood, no visible wounds, no sexualized poses or revealing clothing, modest school uniforms, no text, no logo, no watermark.
```

**`evt_a4_ubc_last_show_base.png`** — UBC 마지막 방송 — 도현·예지·박 선생님 · 바탕 + 겹 3 · 쓰는 이벤트 `A4_UBC_LAST_SHOW`
- 참고 이미지: `ArtInbox/illustrations/events_정리/사용중/evt_a4_ubc_last_show.png`
```
Edit the reference image. Completely remove these 3 people, as if they had never been in the picture: (1) the boy in the green jacket dancing at the left; (2) the girl with the long ponytail clapping; (3) the woman at the right holding a cup. Only the bob-haired girl wrapped in the plaid blanket stays, laughing beside the radio and the lantern, with two empty chairs next to her. Keep the girl with the short black bob haircut exactly as drawn — same face, pose, clothes and position. Keep the composition, camera angle, lighting, colors, line art, painterly shading and every other detail unchanged. Do not add any new person or object, do not redraw the rest of the image. 16:9. No gore, no blood, no visible wounds, no sexualized poses or revealing clothing, modest school uniforms, no text, no logo, no watermark.
```

**`evt_a4_first_snow_base.png`** — 첫눈 — 창가 도현·예지 · 바탕 + 겹 2 · 쓰는 이벤트 `A4_FIRST_SNOW`
- 참고 이미지: `ArtInbox/illustrations/events_정리/사용중/evt_a4_first_snow.png`
```
Edit the reference image. Completely remove these 2 people, as if they had never been in the picture: (1) the boy in the green jacket leaning his forehead on the window; (2) the girl with the ponytail at the right drawing on the glass. The girl with the backpack stands at the window alone, both hands on the glass. Show the rest of the windows and the desks empty. Keep the girl with the short black bob haircut exactly as drawn — same face, pose, clothes and position. Keep the composition, camera angle, lighting, colors, line art, painterly shading and every other detail unchanged. Do not add any new person or object, do not redraw the rest of the image. 16:9. No gore, no blood, no visible wounds, no sexualized poses or revealing clothing, modest school uniforms, no text, no logo, no watermark.
```

**`evt_a2_review_base.png`** — 2막 평가 — 오른쪽 도현(뒷모습) · 지운 판 한 장 (있으면 원화) · 쓰는 이벤트 `A2_REVIEW`
- 참고 이미지: `ArtInbox/illustrations/events_정리/사용중/evt_a2_review.png`
```
Edit the reference image. Completely remove the boy in the green jacket sitting at the right, seen from behind, as if that person had never been in the picture. Show the mat and the rooftop edge where he sat. Keep the girl with the short black bob haircut and the middle-aged man with glasses in the gray cardigan exactly as drawn — same face, pose, clothes and position. Keep the composition, camera angle, lighting, colors, line art, painterly shading and every other detail unchanged. Do not add any new person or object, do not redraw the rest of the image. 16:9. No gore, no blood, no visible wounds, no sexualized poses or revealing clothing, modest school uniforms, no text, no logo, no watermark.
```

**`evt_a2_review_prosthetic_base.png`** — 2막 평가(의족 판) — 도현·박 선생님·예지 · 바탕 + 겹 3 · 쓰는 이벤트 `A2_REVIEW`
- 참고 이미지: `ArtInbox/illustrations/events_정리/사용중/evt_a2_review_prosthetic.png`
```
Edit the reference image. Completely remove these 3 people, as if they had never been in the picture: (1) the boy in the green jacket sitting cross-legged; (2) the woman in the white coat sitting next to him; (3) the long-haired girl sitting at the far right hugging her knees. Only the man pointing at the stars and the girl in the beige vest on the mat stay. The two lanterns stay. Keep the girl with the short black bob haircut and the middle-aged man with glasses in the gray cardigan exactly as drawn — same face, pose, clothes and position. Keep the composition, camera angle, lighting, colors, line art, painterly shading and every other detail unchanged. Do not add any new person or object, do not redraw the rest of the image. 16:9. No gore, no blood, no visible wounds, no sexualized poses or revealing clothing, modest school uniforms, no text, no logo, no watermark.
```

**`evt_a3_review_base.png`** — 3막 평가 — 자는 도현·박 선생님 · 바탕 + 겹 2 · 쓰는 이벤트 `A3_REVIEW`
- 참고 이미지: `ArtInbox/illustrations/events_정리/사용중/evt_a3_review.png`
```
Edit the reference image. Completely remove these 2 people, as if they had never been in the picture: (1) the boy asleep in the sleeping bag in the back; (2) the woman asleep in the sleeping bag in the front right. Show two rolled-up empty sleeping bags where they slept. Keep the girl with the short black bob haircut and the middle-aged man with glasses in the gray cardigan exactly as drawn — same face, pose, clothes and position. Keep the composition, camera angle, lighting, colors, line art, painterly shading and every other detail unchanged. Do not add any new person or object, do not redraw the rest of the image. 16:9. No gore, no blood, no visible wounds, no sexualized poses or revealing clothing, modest school uniforms, no text, no logo, no watermark.
```

**`evt_a3_flu_base.png`** — 독감 — 간호하는 박 선생님·뒤에 누운 사람(도현으로 본다) · 바탕 + 겹 2 · 쓰는 이벤트 `A3_FLU`
- 참고 이미지: `ArtInbox/illustrations/events_정리/사용중/evt_a3_flu.png`
```
Edit the reference image. Completely remove these 2 people, as if they had never been in the picture: (1) the woman in the white coat leaning over the sick girl with a thermometer; (2) the person asleep on the mat in the background. The sick girl lies alone under the plaid blanket with the damp towel on her forehead and the thermometer in her mouth. In the background show an empty folded mat. The basin, the water bottle and the tissues stay. Keep the girl with the short black bob haircut exactly as drawn — same face, pose, clothes and position. Keep the composition, camera angle, lighting, colors, line art, painterly shading and every other detail unchanged. Do not add any new person or object, do not redraw the rest of the image. 16:9. No gore, no blood, no visible wounds, no sexualized poses or revealing clothing, modest school uniforms, no text, no logo, no watermark.
```

**`evt_talk_08_base.png`** — 밤 이야기 8 — 무릎 꿇은 박 선생님 · 지운 판 한 장 (있으면 원화) · 쓰는 이벤트 `TALK_08`
- 참고 이미지: `ArtInbox/illustrations/events_정리/사용중/evt_talk_08.png`
```
Edit the reference image. Completely remove the woman in the white coat kneeling and touching his forehead, as if that person had never been in the picture. The man sits alone on the mat with the blanket over his shoulders, one hand on his knee, eyes closed. The girl still stands in the doorway. Keep the girl with the short black bob haircut and the middle-aged man with glasses in the gray cardigan exactly as drawn — same face, pose, clothes and position. Keep the composition, camera angle, lighting, colors, line art, painterly shading and every other detail unchanged. Do not add any new person or object, do not redraw the rest of the image. 16:9. No gore, no blood, no visible wounds, no sexualized poses or revealing clothing, modest school uniforms, no text, no logo, no watermark.
```

**`evt_a2_prosthetic_base.png`** — 의족 완성 — 왼쪽 박 선생님 · 지운 판 한 장 (있으면 원화) · 쓰는 이벤트 `A2_PROSTHETIC_DONE`
- 참고 이미지: `ArtInbox/illustrations/events_정리/사용중/evt_a2_prosthetic.png`
```
Edit the reference image. Completely remove the woman in the white coat at the left covering her mouth, as if that person had never been in the picture. Show the sunlit window and desks where she stood. Keep the girl with the short black bob haircut and the middle-aged man with glasses in the gray cardigan exactly as drawn — same face, pose, clothes and position. Keep the composition, camera angle, lighting, colors, line art, painterly shading and every other detail unchanged. Do not add any new person or object, do not redraw the rest of the image. 16:9. No gore, no blood, no visible wounds, no sexualized poses or revealing clothing, modest school uniforms, no text, no logo, no watermark.
```

**`evt_a3_reinfection_base.png`** — 재감염 — 침대 뒤 박 선생님 · 지운 판 한 장 (있으면 원화) · 쓰는 이벤트 `A3_REINFECTION`, `A3_REINFECTION_EARLY`
- 참고 이미지: `ArtInbox/illustrations/events_정리/사용중/evt_a3_reinfection.png`
```
Edit the reference image. Completely remove the woman in the white coat standing behind the bed reading a thermometer, as if that person had never been in the picture. Show the white curtain and the medicine cabinet where she stood. Keep the girl with the short black bob haircut and the middle-aged man with glasses in the gray cardigan exactly as drawn — same face, pose, clothes and position. Keep the composition, camera angle, lighting, colors, line art, painterly shading and every other detail unchanged. Do not add any new person or object, do not redraw the rest of the image. 16:9. No gore, no blood, no visible wounds, no sexualized poses or revealing clothing, modest school uniforms, no text, no logo, no watermark.
```

**`evt_a4_waterworks_map_base.png`** — 정수장 지도 — 왼쪽 박 선생님 · 지운 판 한 장 (있으면 원화) · 쓰는 이벤트 `A4_WATERWORKS_LATE`, `A4_WATERWORKS_UNLOCK`
- 참고 이미지: `ArtInbox/illustrations/events_정리/사용중/evt_a4_waterworks_map.png`
```
Edit the reference image. Completely remove the woman in the khaki vest kneeling at the left and pointing at the map, as if that person had never been in the picture. The map continues on the floor where she knelt. The flashlight and the red route line stay. Keep the girl with the short black bob haircut and the middle-aged man with glasses in the gray cardigan exactly as drawn — same face, pose, clothes and position. Keep the composition, camera angle, lighting, colors, line art, painterly shading and every other detail unchanged. Do not add any new person or object, do not redraw the rest of the image. 16:9. No gore, no blood, no visible wounds, no sexualized poses or revealing clothing, modest school uniforms, no text, no logo, no watermark.
```

**`evt_a4_blood_other_base.png`** — 혈액형 — 가운데 박 선생님 · 지운 판 한 장 (있으면 원화) · 쓰는 이벤트 `A4_BLOOD_MISMATCH`, `A4_BLOOD_UNKNOWN`
- 참고 이미지: `ArtInbox/illustrations/events_정리/사용중/evt_a4_blood_other.png`
```
Edit the reference image. Completely remove the woman in the white coat in the middle holding a flashlight, as if that person had never been in the picture. The lit flashlight now stands on the table, shining on the paper the same way. Keep the girl with the short black bob haircut and the middle-aged man with glasses in the gray cardigan exactly as drawn — same face, pose, clothes and position. Keep the composition, camera angle, lighting, colors, line art, painterly shading and every other detail unchanged. Do not add any new person or object, do not redraw the rest of the image. 16:9. No gore, no blood, no visible wounds, no sexualized poses or revealing clothing, modest school uniforms, no text, no logo, no watermark.
```

**`evt_a4_cure_hint_base.png`** — 치료 단서 — 왼쪽 박 선생님 · 지운 판 한 장 (있으면 원화) · 쓰는 이벤트 `A4_CURE_HINT`
- 참고 이미지: `ArtInbox/illustrations/events_정리/사용중/evt_a4_cure_hint.png`
```
Edit the reference image. Completely remove the woman in the white coat at the left rubbing her eyes, as if that person had never been in the picture. The desk lamp, her glasses and the thick old book stay on the desk; the girl writes alone. Keep the girl with the short black bob haircut and the middle-aged man with glasses in the gray cardigan exactly as drawn — same face, pose, clothes and position. Keep the composition, camera angle, lighting, colors, line art, painterly shading and every other detail unchanged. Do not add any new person or object, do not redraw the rest of the image. 16:9. No gore, no blood, no visible wounds, no sexualized poses or revealing clothing, modest school uniforms, no text, no logo, no watermark.
```

**`evt_a4_cure_attempt_base.png`** — 치료 시도 — 시계 든 박 선생님 · 지운 판 한 장 (있으면 원화) · 쓰는 이벤트 `A4_CURE_ATTEMPT`
- 참고 이미지: `ArtInbox/illustrations/events_정리/사용중/evt_a4_cure_attempt.png`
```
Edit the reference image. Completely remove the woman in the white coat sitting at the desk holding an alarm clock, as if that person had never been in the picture. The alarm clock now stands on the desk next to the open notebook. Keep the girl with the short black bob haircut and the middle-aged man with glasses in the gray cardigan exactly as drawn — same face, pose, clothes and position. Keep the composition, camera angle, lighting, colors, line art, painterly shading and every other detail unchanged. Do not add any new person or object, do not redraw the rest of the image. 16:9. No gore, no blood, no visible wounds, no sexualized poses or revealing clothing, modest school uniforms, no text, no logo, no watermark.
```

**`evt_a4_cured_base.png`** — 완치 — 왼쪽 박 선생님 · 지운 판 한 장 (있으면 원화) · 쓰는 이벤트 `A4_CURED`
- 참고 이미지: `ArtInbox/illustrations/events_정리/사용중/evt_a4_cured.png`
```
Edit the reference image. Completely remove the laughing woman in the white coat sitting at the left, as if that person had never been in the picture. Show the medicine cabinet and the curtain where she sat. Keep the girl with the short black bob haircut and the middle-aged man with glasses in the gray cardigan exactly as drawn — same face, pose, clothes and position. Keep the composition, camera angle, lighting, colors, line art, painterly shading and every other detail unchanged. Do not add any new person or object, do not redraw the rest of the image. 16:9. No gore, no blood, no visible wounds, no sexualized poses or revealing clothing, modest school uniforms, no text, no logo, no watermark.
```

**`evt_a4_blood_solo.png`** — 혈액 맞음 — 박 선생님 혼자 그려진 컷. 박 선생님이 없는 판에는 주인공이 직접 하는 그림
- 참고 이미지: ① `ArtInbox/illustrations/events_정리/사용중/evt_a4_blood.png` ② 주인공 기준 시트 `ArtInbox/illustrations/char_seojin_sheet.png`
```
Edit the reference image (image 1). Replace the woman in the white coat with the girl from the character sheet (image 2): Seojin, a 16-year-old Korean girl with a straight black bob just above the shoulders and straight bangs, a worn dark padded jacket over her navy school uniform. She stands in the same place and carefully checks the IV drip line with both hands, concentrating. Keep the room, the beds, the curtain, the lamp, the IV stand, the lighting, the colors and the line art and painterly shading exactly the same. 16:9. No gore, no blood, no visible wounds, no sexualized poses or revealing clothing, modest school uniforms, no text, no logo, no watermark.
```

### 2.3 P3 — 뒷모습 무리: 사람 수 판

누군지 알 수 없는 뒷모습이라 겹 대신 **사람 수가 다른 판**을 만든다. 원화의 사람 수가 상한이고, 그보다 적으면 맞는 판을 쓴다.

**`evt_cal_new_year`** — 새해 해돋이 — 담요 두른 뒷모습 다섯 (원화 5명) · 쓰는 이벤트 `CAL_NEW_YEAR`
- 참고 이미지: `ArtInbox/illustrations/events_정리/사용중/evt_cal_new_year.png`
- `evt_cal_new_year_n2.png`
```
Edit the reference image. There are 5 of the figures wrapped in blankets sitting with their backs to us on the snowy rooftop, watching the sunrise. Remove 3 of them so that exactly 2 remain, still sitting or standing close together. Fill the freed space with the same ground and background. Keep the composition, lighting, colors and line art and painterly shading unchanged. Do not add anything. 16:9. No gore, no blood, no visible wounds, no sexualized poses or revealing clothing, modest school uniforms, no text, no logo, no watermark.
```
- `evt_cal_new_year_n3.png`
```
Edit the reference image. There are 5 of the figures wrapped in blankets sitting with their backs to us on the snowy rooftop, watching the sunrise. Remove 2 of them so that exactly 3 remain, still sitting or standing close together. Fill the freed space with the same ground and background. Keep the composition, lighting, colors and line art and painterly shading unchanged. Do not add anything. 16:9. No gore, no blood, no visible wounds, no sexualized poses or revealing clothing, modest school uniforms, no text, no logo, no watermark.
```
- `evt_cal_new_year_n4.png`
```
Edit the reference image. There are 5 of the figures wrapped in blankets sitting with their backs to us on the snowy rooftop, watching the sunrise. Remove 1 of them so that exactly 4 remain, still sitting or standing close together. Fill the freed space with the same ground and background. Keep the composition, lighting, colors and line art and painterly shading unchanged. Do not add anything. 16:9. No gore, no blood, no visible wounds, no sexualized poses or revealing clothing, modest school uniforms, no text, no logo, no watermark.
```

**`evt_a4_finale_raid`** — 최종 습격(사거리 파 판도 같은 그림) — 뒷모습 넷 (원화 4명) · 쓰는 이벤트 `A4_FINALE_RAID`, `A4_FINALE_RAID_KANGCHEOL`
- 참고 이미지: `ArtInbox/illustrations/events_정리/사용중/evt_a4_finale_raid.png`
- `evt_a4_finale_raid_n1.png`
```
Edit the reference image. There are 4 of the figures in winter jackets in the foreground, seen from behind, looking down from the rooftop wall. Remove 3 of them so that exactly 1 remain (one alone). Fill the freed space with the same ground and background. Keep the composition, lighting, colors and line art and painterly shading unchanged. Do not add anything. 16:9. No gore, no blood, no visible wounds, no sexualized poses or revealing clothing, modest school uniforms, no text, no logo, no watermark.
```
- `evt_a4_finale_raid_n2.png`
```
Edit the reference image. There are 4 of the figures in winter jackets in the foreground, seen from behind, looking down from the rooftop wall. Remove 2 of them so that exactly 2 remain, still sitting or standing close together. Fill the freed space with the same ground and background. Keep the composition, lighting, colors and line art and painterly shading unchanged. Do not add anything. 16:9. No gore, no blood, no visible wounds, no sexualized poses or revealing clothing, modest school uniforms, no text, no logo, no watermark.
```
- `evt_a4_finale_raid_n3.png`
```
Edit the reference image. There are 4 of the figures in winter jackets in the foreground, seen from behind, looking down from the rooftop wall. Remove 1 of them so that exactly 3 remain, still sitting or standing close together. Fill the freed space with the same ground and background. Keep the composition, lighting, colors and line art and painterly shading unchanged. Do not add anything. 16:9. No gore, no blood, no visible wounds, no sexualized poses or revealing clothing, modest school uniforms, no text, no logo, no watermark.
```

**`evt_a4_night_before`** — 구조 전날 밤 — 멀리 모여 앉은 넷 (원화 4명) · 쓰는 이벤트 `A4_NIGHT_BEFORE`
- 참고 이미지: `ArtInbox/illustrations/events_정리/사용중/evt_a4_night_before.png`
- `evt_a4_night_before_n2.png`
```
Edit the reference image. There are 4 of the small figures huddled together on the mat in the snow next to the lantern. Remove 2 of them so that exactly 2 remain, still sitting or standing close together. Fill the freed space with the same ground and background. Keep the composition, lighting, colors and line art and painterly shading unchanged. Do not add anything. 16:9. No gore, no blood, no visible wounds, no sexualized poses or revealing clothing, modest school uniforms, no text, no logo, no watermark.
```
- `evt_a4_night_before_n3.png`
```
Edit the reference image. There are 4 of the small figures huddled together on the mat in the snow next to the lantern. Remove 1 of them so that exactly 3 remain, still sitting or standing close together. Fill the freed space with the same ground and background. Keep the composition, lighting, colors and line art and painterly shading unchanged. Do not add anything. 16:9. No gore, no blood, no visible wounds, no sexualized poses or revealing clothing, modest school uniforms, no text, no logo, no watermark.
```

**`evt_a4_teacher_bedridden`** — 선생님이 누움 — 뒤쪽 어두운 뒷모습 셋 (원화 3명) · 쓰는 이벤트 `A4_TEACHER_BEDRIDDEN`
- 참고 이미지: `ArtInbox/illustrations/events_정리/사용중/evt_a4_teacher_bedridden.png`
- `evt_a4_teacher_bedridden_n0.png`
```
Edit the reference image. Remove all of the dark figures sitting with their backs to us in the background on the right. Show the dark wall and floor there instead. Keep the two people in the foreground exactly as drawn. Keep the composition, lighting, colors and line art and painterly shading unchanged. Do not add anything. 16:9. No gore, no blood, no visible wounds, no sexualized poses or revealing clothing, modest school uniforms, no text, no logo, no watermark.
```

## 3. 안 그려진 동료 더하기 — 명절 네 컷 (P1, 12장)

원화에 없는 동료(뒤에 합류하는 하린·선배, 그 컷에 안 그려진 박 선생님·예지)가 거점에 있을 때 올릴 겹이다. **한 번에 한 사람만** 더한 판을 받는다 — 원화와의 차이에서 그 사람만 오려 낸다.

- 모델: 참고 이미지를 두 장 받는 편집 모델(`nano_banana_2_1` 또는 `seedream_v5_pro`).
- 참고 이미지 ① 그 컷의 원화 ② 그 인물의 기준 시트(`char_*_sheet.png`).
- 자리는 다른 사람과 겹치지 않는 빈 곳으로 적었다. 결과에서 기존 인물이 가려지면 다시 뽑는다.

**`evt_cal_chuseok`**

- `evt_cal_chuseok_add_nurse.png` — 박 선생님 더하기 (시트 `char_nurse_sheet.png`)
```
Edit the reference image (image 1). Add one more person: Nurse Park, a Korean school nurse in her 40s with a neat short dark bob, a white nurse gown over an olive quilted padded vest, sleeves rolled up, grey trousers (use image 2, the character sheet, for the face, hair and clothes). Place this person kneeling on the straw mat between the bob-haired girl and the man, just behind the low table, pouring tea into a cup. Match the lighting, color palette, scale, perspective and line art and painterly shading of image 1 so the new person looks originally drawn in it. Do not change anything else — every existing person, object and background detail stays exactly the same, and nobody already in the picture is covered. 16:9. No gore, no blood, no visible wounds, no sexualized poses or revealing clothing, modest school uniforms, no text, no logo, no watermark.
```
- `evt_cal_chuseok_add_ringleader.png` — 최하린 더하기 (시트 `char_ringleader_sheet.png`)
```
Edit the reference image (image 1). Add one more person: Harin, a thin 16-year-old Korean girl with shoulder-length brown hair, sharp but tired eyes, an oversized olive-green hooded parka over a navy school uniform, black tights (use image 2, the character sheet, for the face, hair and clothes). Place this person sitting on the low concrete ledge at the far left edge, behind the others, one knee up, looking at the moon. Match the lighting, color palette, scale, perspective and line art and painterly shading of image 1 so the new person looks originally drawn in it. Do not change anything else — every existing person, object and background detail stays exactly the same, and nobody already in the picture is covered. 16:9. No gore, no blood, no visible wounds, no sexualized poses or revealing clothing, modest school uniforms, no text, no logo, no watermark.
```
- `evt_cal_chuseok_add_senior.png` — 선배 더하기 (시트 `char_senior_sheet.png`)
```
Edit the reference image (image 1). Add one more person: the senior, a tall quiet 17-year-old Korean boy with messy dark hair falling over his eyes, a faded dark navy zip-up gym jacket over a white shirt, dark trousers, a thin pale fully healed scar along his left jaw (use image 2, the character sheet, for the face, hair and clothes). Place this person standing in the background at the chain-link fence, to the left of the bob-haired girl, half turned away, hands in his pockets, looking at the moon. Match the lighting, color palette, scale, perspective and line art and painterly shading of image 1 so the new person looks originally drawn in it. Do not change anything else — every existing person, object and background detail stays exactly the same, and nobody already in the picture is covered. 16:9. No gore, no blood, no visible wounds, no sexualized poses or revealing clothing, modest school uniforms, no text, no logo, no watermark.
```
**`evt_cal_kimjang`**

- `evt_cal_kimjang_add_nurse.png` — 박 선생님 더하기 (시트 `char_nurse_sheet.png`)
```
Edit the reference image (image 1). Add one more person: Nurse Park, a Korean school nurse in her 40s with a neat short dark bob, a white nurse gown over an olive quilted padded vest, sleeves rolled up, grey trousers (use image 2, the character sheet, for the face, hair and clothes). Place this person kneeling at the far right edge next to the stacked red containers, packing finished kimchi into one of them. Match the lighting, color palette, scale, perspective and line art and painterly shading of image 1 so the new person looks originally drawn in it. Do not change anything else — every existing person, object and background detail stays exactly the same, and nobody already in the picture is covered. 16:9. No gore, no blood, no visible wounds, no sexualized poses or revealing clothing, modest school uniforms, no text, no logo, no watermark.
```
- `evt_cal_kimjang_add_ringleader.png` — 최하린 더하기 (시트 `char_ringleader_sheet.png`)
```
Edit the reference image (image 1). Add one more person: Harin, a thin 16-year-old Korean girl with shoulder-length brown hair, sharp but tired eyes, an oversized olive-green hooded parka over a navy school uniform, black tights (use image 2, the character sheet, for the face, hair and clothes). Place this person standing at the stove in the left background with her back half turned, tasting from a spoon. Match the lighting, color palette, scale, perspective and line art and painterly shading of image 1 so the new person looks originally drawn in it. Do not change anything else — every existing person, object and background detail stays exactly the same, and nobody already in the picture is covered. 16:9. No gore, no blood, no visible wounds, no sexualized poses or revealing clothing, modest school uniforms, no text, no logo, no watermark.
```
- `evt_cal_kimjang_add_senior.png` — 선배 더하기 (시트 `char_senior_sheet.png`)
```
Edit the reference image (image 1). Add one more person: the senior, a tall quiet 17-year-old Korean boy with messy dark hair falling over his eyes, a faded dark navy zip-up gym jacket over a white shirt, dark trousers, a thin pale fully healed scar along his left jaw (use image 2, the character sheet, for the face, hair and clothes). Place this person in the open doorway at the right background, carrying a crate of cabbages in with both arms. Match the lighting, color palette, scale, perspective and line art and painterly shading of image 1 so the new person looks originally drawn in it. Do not change anything else — every existing person, object and background detail stays exactly the same, and nobody already in the picture is covered. 16:9. No gore, no blood, no visible wounds, no sexualized poses or revealing clothing, modest school uniforms, no text, no logo, no watermark.
```
**`evt_cal_dongji`**

- `evt_cal_dongji_add_bystander.png` — 송예지 더하기 (시트 `char_bystander_sheet.png`)
```
Edit the reference image (image 1). Add one more person: Yeji, a slim 16-year-old Korean girl with long straight black hair tied low, a slightly oversized navy school blazer, white shirt, navy pleated skirt, shy posture (use image 2, the character sheet, for the face, hair and clothes). Place this person standing in the background just left of the smiling boy, holding a small bowl with both hands and blowing on it. Match the lighting, color palette, scale, perspective and line art and painterly shading of image 1 so the new person looks originally drawn in it. Do not change anything else — every existing person, object and background detail stays exactly the same, and nobody already in the picture is covered. 16:9. No gore, no blood, no visible wounds, no sexualized poses or revealing clothing, modest school uniforms, no text, no logo, no watermark.
```
- `evt_cal_dongji_add_ringleader.png` — 최하린 더하기 (시트 `char_ringleader_sheet.png`)
```
Edit the reference image (image 1). Add one more person: Harin, a thin 16-year-old Korean girl with shoulder-length brown hair, sharp but tired eyes, an oversized olive-green hooded parka over a navy school uniform, black tights (use image 2, the character sheet, for the face, hair and clothes). Place this person crouching at the bottom right corner in front of the glowing heater, warming her hands. Match the lighting, color palette, scale, perspective and line art and painterly shading of image 1 so the new person looks originally drawn in it. Do not change anything else — every existing person, object and background detail stays exactly the same, and nobody already in the picture is covered. 16:9. No gore, no blood, no visible wounds, no sexualized poses or revealing clothing, modest school uniforms, no text, no logo, no watermark.
```
- `evt_cal_dongji_add_senior.png` — 선배 더하기 (시트 `char_senior_sheet.png`)
```
Edit the reference image (image 1). Add one more person: the senior, a tall quiet 17-year-old Korean boy with messy dark hair falling over his eyes, a faded dark navy zip-up gym jacket over a white shirt, dark trousers, a thin pale fully healed scar along his left jaw (use image 2, the character sheet, for the face, hair and clothes). Place this person leaning on the window frame in the far right background behind the woman, arms crossed, a faint smile. Match the lighting, color palette, scale, perspective and line art and painterly shading of image 1 so the new person looks originally drawn in it. Do not change anything else — every existing person, object and background detail stays exactly the same, and nobody already in the picture is covered. 16:9. No gore, no blood, no visible wounds, no sexualized poses or revealing clothing, modest school uniforms, no text, no logo, no watermark.
```
**`evt_cal_daeboreum`**

- `evt_cal_daeboreum_add_nurse.png` — 박 선생님 더하기 (시트 `char_nurse_sheet.png`)
```
Edit the reference image (image 1). Add one more person: Nurse Park, a Korean school nurse in her 40s with a neat short dark bob, a white nurse gown over an olive quilted padded vest, sleeves rolled up, grey trousers (use image 2, the character sheet, for the face, hair and clothes). Place this person standing behind the man's chair at the right, one hand on the chair back, looking up at the moon. Match the lighting, color palette, scale, perspective and line art and painterly shading of image 1 so the new person looks originally drawn in it. Do not change anything else — every existing person, object and background detail stays exactly the same, and nobody already in the picture is covered. 16:9. No gore, no blood, no visible wounds, no sexualized poses or revealing clothing, modest school uniforms, no text, no logo, no watermark.
```
- `evt_cal_daeboreum_add_ringleader.png` — 최하린 더하기 (시트 `char_ringleader_sheet.png`)
```
Edit the reference image (image 1). Add one more person: Harin, a thin 16-year-old Korean girl with shoulder-length brown hair, sharp but tired eyes, an oversized olive-green hooded parka over a navy school uniform, black tights (use image 2, the character sheet, for the face, hair and clothes). Place this person squatting in front of the fire barrel at the lower right, feeding a stick into the fire. Match the lighting, color palette, scale, perspective and line art and painterly shading of image 1 so the new person looks originally drawn in it. Do not change anything else — every existing person, object and background detail stays exactly the same, and nobody already in the picture is covered. 16:9. No gore, no blood, no visible wounds, no sexualized poses or revealing clothing, modest school uniforms, no text, no logo, no watermark.
```
- `evt_cal_daeboreum_add_senior.png` — 선배 더하기 (시트 `char_senior_sheet.png`)
```
Edit the reference image (image 1). Add one more person: the senior, a tall quiet 17-year-old Korean boy with messy dark hair falling over his eyes, a faded dark navy zip-up gym jacket over a white shirt, dark trousers, a thin pale fully healed scar along his left jaw (use image 2, the character sheet, for the face, hair and clothes). Place this person standing a few steps back on the snowy field at the right, hands in his pockets, breath visible, looking up at the moon. Match the lighting, color palette, scale, perspective and line art and painterly shading of image 1 so the new person looks originally drawn in it. Do not change anything else — every existing person, object and background detail stays exactly the same, and nobody already in the picture is covered. 16:9. No gore, no blood, no visible wounds, no sexualized poses or revealing clothing, modest school uniforms, no text, no logo, no watermark.
```

## 4. 원화를 그대로 두는 관계 서사 컷 (요청 없음)

사용자 결정대로 원화를 쓴다. 아래는 그려진 동료가 없는 판에서 **어긋남이 남는 줄**이라 적어 둔다. 거슬리면 2절과 같은 틀("Remove … completely")로 지운 판을 한 장 더 받아, 지금 동아리 컷처럼 조건에 따라 갈아 끼울 수 있다.

| 이벤트 | 컷 | 그려진 동료 | 메모 |
|---|---|---|---|
| `EVT_A2_RATION_FIGHT` | `evt_a2_ration_fight` | 도현·예지 | 배급 다툼 — 조건은 "동료 둘 이상"이라 다른 둘일 수 있음 |
| `EVT_A3_RINGLEADER_NIGHT` | `evt_hr_first_night` | 도현·예지·하린 | 하린의 첫 밤 — 도현·예지가 없는 판에 어긋남 |
| `EVT_HR_02_CHORES` | `evt_hr_chores` | 하린·도현·예지 | 하린의 허드렛일 — 도현·예지가 없는 판에 어긋남 |
| `EVT_A4_DH_MOTHER` | `evt_a4_dh_mother` | 도현 + 자는 사람 넷 | 도현의 어머니 방송 — 자는 사람 수가 어긋날 수 있음 |
| `EVT_BOND_SENIOR_3` | `evt_bond_senior_3` | 선배·도현·예지 | 선배 개인 장면 3 — 도현·예지가 없는 판에 어긋남 |
| `EVT_CAT_1` | `evt_cat_feed` | 도현·고양이 | 고양이 첫 장면 — 도현이 없는 판에 어긋남 |
| `EVT_MIND_LAUGH_2` | `evt_mind_laugh_2` | 도현·예지 | 마음(웃음) 2 |
| `EVT_MIND_FACE_2` | `evt_mind_face_2` | 도현 | 마음(얼굴) 2 |
| `EVT_OUTING_SUMMER` | `evt_outing_summer` | 도현·박 선생님 | 여름 소풍 |
| `EVT_OUTING_AUTUMN` | `evt_outing_autumn` | 도현·예지 | 가을 소풍 |
| `EVT_OUTING_WINTER` | `evt_outing_winter` | 도현·박 선생님 | 겨울 소풍 |
| `EVT_TRIP_DEPART` | `evt_trip_depart` | 도현·예지 | 수학여행 출발 |
| `EVT_TRIP_RETURN` | `evt_trip_return` | 도현·예지 | 수학여행 귀환 |

## 5. 원화 손질 (1장)

**`evt_a2_library.png`** (P2) — 도서관 컷 뒤쪽 책상에 학생 둘이 앉아 있다. 아무도 없는 학교라 지운다. 받으면 같은 이름으로 덮어쓴다.
- 참고 이미지: `ArtInbox/illustrations/events_정리/사용중/evt_a2_library.png`
```
Edit the reference image. Remove the two small figures sitting at the desks in the background by the window. Show the empty desks, chairs and the sunlit window there instead. Keep the man with the crutch at the bookshelf and the girl reading in the foreground exactly as they are. Keep the composition, lighting, colors and line art and painterly shading unchanged. Do not add anything. 16:9. No gore, no blood, no visible wounds, no sexualized poses or revealing clothing, modest school uniforms, no text, no logo, no watermark.
```

## 6. 컷 없는 이벤트 (10개)

### 6.1 있는 그림을 빌린다 (요청 없음 — `art_map.json`에 줄만 더하면 된다)

> 2026-12-23에 모두 이었다. `EVT_NIGHT_TEACHER_TALK_01`은 교실로 옮긴 뒤에는 `evt_rnd_teacher_pain`, 창고에 있을 때는 `bg_storage_night`가 뜬다. `EVT_BBS_MODEM`·`EVT_TALK_FAMILY`는 새 컷을 받아 넣었다.

| 이벤트 | 빌릴 그림 | 까닭 |
|---|---|---|
| `EVT_CAL_MOCK_EXAM` | `evt_cal_midterm` | 시험지와 손 — 사람이 없어 그대로 맞는다 |
| `EVT_NIGHT_TEACHER_TALK_01` | `evt_rnd_teacher_pain` | 붕대를 감는 선생님 (또는 `evt_talk_02`) |
| `EVT_CRISIS_FOOD_SPOIL` | `evt_wx_heat_spoil` | 상한 식량 정물 |
| `EVT_BBS_MODEM` | `evt_sys_room_computer` | 컴퓨터실 정물 — 새 컷은 21차 6.2의 N4 |
| `EVT_A4_LAST_LESSON` | `evt_a4_last_lesson` | 같은 이름의 컷이 이미 있다(마지막 선택이 쓰는 그림) |
| `EVT_TALK_FAMILY` | `evt_talk_07` | 우선 `evt_talk_07`을 빌리고, 새 컷은 21차 6.2의 N5 |

### 6.2 새 컷 (5장, `gpt_image_2_6`, 16:9, 앞에 [F-ILLU])

사람이 없거나 손만 나오게 잡아, 동료 수와 어긋날 일이 없게 했다(N3·N5 제외).

| 번호 | 우선 | 파일 | 쓰이는 곳 | 사람 | 프롬프트 |
|---|---|---|---|---|---|
| N1 | P2 | `evt_conscience_wash.png` | 양심의 무게 고해 (두 편이 같이 씀) | 사람 없음(손만) | `Close-up of a teenage girl's two hands being washed over a dented metal basin on a school hallway sink at night, water poured from a plastic bottle, a bar of soap, a single candle on the tiled ledge, her sleeves of a navy cardigan pushed up, the dark window above reflecting the candle. Only the hands and forearms are visible, no face. Quiet, heavy, restrained.` |
| N2 | P2 | `evt_fam_river.png` | 가족 — 강 건너 집 (파출소 옥상에서) | 사람 없음 | `View from a low rooftop of a small Korean police substation in late autumn dusk: a wide river, and on the middle of the long bridge two city buses parked sideways across the lanes as a deliberate barricade, apartment blocks on the far bank with no lights, a rusted rooftop railing in the foreground, cold wind, a few fallen leaves. No people. Distant, silent, longing.` |
| N3 | P2 | `evt_pair_by_hr.png` | 예지와 하린의 밤 (둘 다 합류했을 때만 뜬다) | 예지·하린 (참고: 두 사람 기준 시트) | `Seen through the half-open back door of a dark classroom at night: two teenage girls sit on the floor facing each other across a single candle. Yeji, a slim 16-year-old girl with long straight black hair tied low and a slightly oversized navy school blazer, hugs her knees; Harin, a thin 16-year-old girl with shoulder-length brown hair and an oversized olive-green hooded parka, looks down at her own hands. They are not touching, a careful distance between them. The door frame and the dark hallway fill the edges of the picture. Tense but honest, two people finally talking.` |
| N4 | P3 | `evt_bbs_modem.png` | PC통신 모뎀을 찾은 밤 | 손만 | `A box of old computer parts on a school desk under a lantern at night: a beige dial-up modem with a row of small indicator lights lifted halfway out of the box by an adult man's hand in a gray cardigan sleeve, tangled phone cords, floppy disks, a CRT monitor dark in the background. Only the hand is visible, no face. Curious, a small discovery.` |
| N5 | P3 | `evt_talk_family.png` | 집 얘기 | 주인공·윤 선생님 | `A dim classroom at night lit by one lantern. Seojin, a 16-year-old Korean girl with a straight black bob and straight bangs in a summer school uniform with a beige knit vest, sits on a folded gym mat holding a tin mug, looking down at an unlit cellphone in her other hand; beside her Mr. Yoon, a male teacher in his mid-40s with thin glasses and a grey cardigan, sits with his homemade crutch against the wall, looking at the dark window, not at her, giving her room to speak. Quiet, gentle, unhurried.` |

끝에 [안전] 문구를 붙인다: `No gore, no blood, no visible wounds, no sexualized poses or revealing clothing, modest school uniforms, no text, no logo, no watermark.`

---

# 2부. 이전 문서에서 넘어온 요청 (아직 받지 않은 것)

## 7. 무엇을 옮겼나

문서 20개(1차, 2~8차, 10~20차, 11_ALL — 9차는 문서가 없다)의 요청을 `Assets/`·`ArtInbox/`와 대조해, **아직 받지 않은 것**만 원문 그대로 옮겼다.
| 문서 | 옮긴 것 | 이 문서 |
|---|---|---|
| 1차 0.3·0.4 | 공통 공식 `[F-ILLU]`·`[F-KOREA]`·`[F-PIXEL]`·`[F-UI]`·`[F-AUDIO]`·`[안전]` | 8.1 |
| 13차 1절 | `[일관성]`·인물 문구·윤 선생님 다리 문구 | 8.2 |
| 8차 0.3 | 계절 문구 | 8.3 |
| 20차 전체 | 몸살 아이콘 (+ 보류한 식중독 컷; 아픈 얼굴은 2026-12-23에 직접 만듦) | 9 |
| 19차 전체 | 출정 준비 화면 그림 5장 | 10 |
| 18차 전체 | 새 엔딩 그림 28장 + 막별 4장 | 11 |
| 17차 4절 | 하린의 겨울 방문 1장 | 12 |
| 16차 전체 | 탐험 주인공 그림 146장(보류)·잠든 좀비 소리 | 13 |
| (없음) | 독감 기침 소리 — 새로 씀 | 14 |
| 1차 5·6·9.10절 | 받은 적 없는 소리·영상 (받지 않은 줄만) | 15 |

옮기지 않은 것:

- **2~8차, 10~15차, 17차 2·3절** — 받을 것이 남아 있지 않다(받아서 넣었거나, 기획이 바뀌어 필요 없어졌다).
- **받았지만 쓰지 않는 것** — 프롬프트를 다시 돌릴 일이 없어 3부에 목록만 적었다.
- **기획이 바뀌어 필요 없어진 것** — 방송 송출 컷·소리(2026-12-03 삭제), 유랑자 동아리 컷·열대야 컷(이벤트 정리), 계단·문 열기 동작, 11차 걷기·달리기 새 그림, 1차 탐험 스프라이트·타일·오프닝 6컷·엔딩 영상 22종, 6차 컷별 영상.

절 안의 "0절·1절" 같은 번호는 원래 문서의 것이다. 헷갈리지 않게 제목 앞에 `[18차]`처럼 출처를 붙였다.

## 8. 공통 공식 (옛 문서에서 그대로)

아래 2부의 프롬프트가 부르는 공식을 한곳에 모았다. 1부의 새 컷(6.2)도 `[F-ILLU]`·`[안전]`을 쓴다.

### 8.1 스타일 공식·안전 — 1차 0.3·0.4

모든 이미지가 한 게임처럼 보이도록, 종류별 공식 하나를 **글자 그대로** 붙인다.

**[F-ILLU] 일러스트** — 인물은 비주얼노벨 그림체, 배경은 실사에 가까운 정밀한 한국 도시
```
Korean indie visual novel illustration for the characters, clean line art, soft painterly 2D shading, muted low-saturation palette, melancholic but warm mood. Background: highly detailed semi-photorealistic background art, realistic contemporary Korean architecture and interiors, accurate perspective and scale, real materials and textures (weathered concrete, rusted railings, peeling paint, cracked asphalt, dusty glass), natural cinematic lighting with soft volumetric light, quiet post-apocalyptic city with weeds through cracks, subtle film grain, like a meticulously painted background plate for a feature animation film. The characters stay stylized 2D illustration and are lit to match the background.
```

**[F-KOREA] 한국 건물** — 실외, 또는 창밖으로 거리가 보이는 그림에 [F-ILLU] 뒤에 붙인다
```
Korean details: realistic small provincial Korean city, four-story red-brick villas with piloti parking, numbered high-rise apartment towers in the distance (numbers unreadable), mixed-use commercial buildings with stacked signboards (faded or blank, no readable text), utility poles with tangled overhead wires, green-and-white convenience store awnings, pharmacy green cross signs, blue tin roofs and rooftop water tanks, metal window grilles, gas pipes on walls, yellow curb markings, glass bus shelters, ginkgo and cherry street trees, abandoned compact cars and scooters.
```

- **장소별 디테일**(학교 외관·교실·복도·옥상·급식실·편의점·주택가·지하철역·마트·파출소·정수장 등)은 [ART_PROMPTS.md](ART_PROMPTS.md) 0.1의 표에 있다. 해당 장소 문구를 하나 더 붙이면 건물이 더 한국답게 나온다.
- **캐릭터 기준 시트·표정**은 [F-ILLU]의 첫 문장(인물 부분)만 붙인다. 배경 문장까지 넣으면 인물이 실사로 바뀔 수 있다.
- **허브 오브젝트(9.8)처럼 사물만 있는 그림**은 반대로 `Background:` 문장만 붙인다. 실사풍 배경 위에 겹치므로 같은 질감이어야 한다.
- 간판 글자는 엉터리 한글이 나오기 쉬우므로 항상 바랜 간판·빈 간판으로 둔다.

**[F-PIXEL] 탐험 픽셀 아트**
```
side-view 2D pixel art game sprite, crisp chunky pixels on a 4x-detail grid, limited muted palette of at most 16 colors, 1-pixel dark outline, flat shading with a single highlight tone, no anti-aliasing, no blur, no gradient, orthographic side view
```

**[F-UI] UI 아이콘·프레임**
```
flat game UI asset, muted earthy palette with dark charcoal #1d1f22, brass accent #b9a37a and paper white #e4e1da, simple bold silhouette, thin dark outline, subtle school-supplies texture (paper, chalk, masking tape), readable at 32 pixels, centered, transparent background
```

**[F-AUDIO] 소리 공통 (프롬프트 끝에)**
```
quiet melancholic post-apocalyptic school atmosphere, realistic, not cartoonish
```

**[안전] 안전 규칙 (마스터 프롬프트 13장)**

모든 이미지·영상 프롬프트 끝에 붙인다.
```
No gore, no blood, no visible wounds, no sexualized poses or revealing clothing, modest school uniforms, no text, no logo, no watermark.
```

- 주인공과 학생은 미성년이다. 성적 뉘앙스는 어떤 형태로도 넣지 않는다.
- 좀비는 멀리 있는 실루엣·흐릿한 형체·환경 재해처럼 그린다. 정면 고어는 없다.
- 선생님 다리는 접어 고정한 바지와 목발로만 보인다.
- 자해·자살을 암시하는 장면은 만들지 않는다.

### 8.2 인물 맞추기 `[일관성]`·인물 문구·다리 문구 — 13차 1절

**[일관성]** (12차 0.2와 같다)
```
Character consistency: draw every named character exactly as in the attached character reference sheets: same face, same hairstyle and hair color, same outfit and colors. Do not invent new characters or change clothes. Only the characters named in this prompt appear.
```

**인물 문구.** 장면 칸의 자리 표시를 아래 문구로 바꾼다.

| 자리 표시 | 시트 | 문구 |
|---|---|---|
| `{SEOJIN}` (봄·가을) | `char_seojin_sheet.png` | `Seojin, a 16-year-old Korean girl with a straight black bob just above the shoulders and straight bangs, navy school blazer, white shirt with a navy striped tie, navy plaid pleated knee-length skirt, black opaque tights` |
| `{SEOJIN_SUMMER}` | 같은 시트 | `Seojin, a 16-year-old Korean girl with a straight black bob just above the shoulders and straight bangs, in a summer school uniform: white short-sleeved shirt with a navy striped tie, a beige knit sweater vest, navy plaid pleated knee-length skirt` |
| `{SEOJIN_WINTER}` | 같은 시트 | `Seojin, a 16-year-old Korean girl with a straight black bob just above the shoulders and straight bangs, a worn dark padded jacket over her navy school uniform, navy plaid skirt, black tights` |
| `{DOHYEON}` | `char_dohyeon_sheet.png` | `Dohyeon, a thin 15-year-old Korean boy with short messy straight black hair, a small adhesive bandage on his forehead, an oversized dark green track jacket with white stripes down the sleeves, white T-shirt, faded blue jeans` |
| `{NURSE}` | `char_nurse_sheet.png` | `Nurse Park, a Korean school nurse in her 40s with a neat short dark bob, a white nurse gown over an olive quilted padded vest, sleeves rolled up, grey trousers` |
| `{YEJI}` | `char_bystander_sheet.png` | `Yeji, a slim 16-year-old Korean girl with long straight black hair tied low, a slightly oversized navy school blazer, white shirt, navy pleated skirt, shy posture` |
| `{HARIN}` | `char_ringleader_sheet.png` | `Harin, a thin 16-year-old Korean girl with shoulder-length brown hair, sharp but tired eyes, an oversized olive-green hooded parka over a navy school uniform, black tights` |
| `{SENIOR}` | `char_senior_sheet.png` | `the senior, a tall quiet 17-year-old Korean boy with messy dark hair falling over his eyes, a faded dark navy zip-up gym jacket over a white shirt, dark trousers, a thin pale fully healed scar along his left jaw` |
| `{TEACHER}` | `char_teacher_sheet.png` | `Mr. Yoon, a Korean male teacher in his mid-40s with short black hair, thin glasses and a grey cardigan over a white shirt, dark trousers` + 아래 다리 문구 하나 |

**윤 선생님 다리 문구** (장면 칸에 `+다리①` 같은 표시로 적었다)
- ① 1막, 목발 전·앉은 자세: `sitting on gym mats, his left trouser leg folded and pinned below the knee, the leg not visible`
- ② 1막 후반~2막, 목발: `leaning on a homemade crutch made from a mop handle and tape, his left trouser leg folded and pinned below the knee`
- ③ 2막 후반~3막, 의족: `a simple homemade prosthetic lower leg of plastic pipe and padding visible below the left trouser hem, a cane`
- ④ 3막 후반~4막, 병세: `pale and feverish, wrapped in a blanket, the left trouser leg folded below the knee, a crutch leaning nearby`

### 8.3 계절 문구 — 8차 0.3

계절은 장면에 맞춰 하나를 붙인다.

`[봄]`
```
Season: Korean spring, cherry blossoms and fresh pale green leaves, soft clear light.
```
`[여름]`
```
Season: humid Korean summer, heavy green trees, hazy warm light, cicada season.
```
`[가을]`
```
Season: Korean autumn, yellow ginkgo and red maple leaves, low golden light.
```
`[겨울]`
```
Season: deep Korean winter, snow, bare branches, cold blue light, breath fogging.
```

## 9. 20차 — 질병 그림 (2장 + 보류 1장)

> 출처: [HIGGSFIELD_ASSETS_20.md](HIGGSFIELD_ASSETS_20.md) 전체를 그대로 옮겼다. 절 번호는 원래 문서의 것이고 앞에 `[20차]`를 붙였다. 하나도 받지 않았다. `icon_status_ill_ache`·`stand_face_sick`은 그림 표·코드가 이미 기다린다. 식중독 컷은 띄울 장면이 없어 보류.

질병([PROPOSAL_ILLNESS.md](PROPOSAL_ILLNESS.md) 7·11절 P5)에 쓰는 그림이다. 받을 그림은 **3장**이고, 두 장은 파일만 넣으면 바로 바뀐다(그림 표·코드는 이미 이어 두었다). 작업 제출은 사용자가 한다. 나(Claude)는 문서만 쓴다.

이미 있는 것(이번에 받지 않는다):

- **독감·공통 병 아이콘** `status.ill`·`status.ill_FLU` = 여분 `ArtInbox/ui/icon_status_sick.png`(휴지 상자) → `UI/icon_status_ill.png`
- **식중독 아이콘** `status.ill_FOOD_POISON` = 여분 `ArtInbox/ui/icon_status_food_poison.png`(통조림 위 소용돌이) → `UI/icon_status_ill_food_poison.png`
- **장면 컷**: 감기 `evt_wx_cold_illness`, 3막 독감 `evt_a3_flu`, 더위에 상한 음식 `evt_wx_heat_spoil`

쓰는 법:

- 공통 공식은 [HIGGSFIELD_ASSETS.md](HIGGSFIELD_ASSETS.md) 0.3·0.4를 따른다(`[F-UI]`·`[F-ILLU]`·`[안전]`).
- 마스터 프롬프트 13장: 병은 **조용히** 그린다 — 구토·설사·피·땀범벅·괴로워 몸부림치는 모습은 그리지 않는다. 담요·물컵·찡그린 얼굴 정도. 병에 '감염'이라는 말을 쓰지 않는다(물림과 헷갈린다).

---

### [20차] 0. 한눈에 보기

| 번호 | 파일 | 쓰이는 곳 | 비율 | 지금 | 우선 |
|---|---|---|---|---|---|
| 1 | `icon_status_ill_ache.png` | 몸살 아이콘: 미니 상태판 병 칸·인물 서랍 줄 | 1:1 | 공통 병 아이콘(휴지 상자)을 빌림 | **P1** |
| 2 | `stand_face_sick.png` | 입상 표정: 주인공이 앓는 동안 | 680×1024 (입상 조각) | ✅ 받지 않아도 됨 — 2026-12-23에 지친 얼굴 그림에 홍조를 얹어 직접 만들었다 (기침 동작까지) | — |
| 3 | `evt_ill_food_poison.png` | 식중독 첫 발병 컷 (자리는 아직 없음 — 아래 3절) | 16:9 | 없음 | P3 |

넣는 곳·넣는 법:

| 파일 | 받는 곳 | 게임 자리 | 손질 |
|---|---|---|---|
| 1 | `ArtInbox/ui/` | `Resources/Art/UI/icon_status_ill_ache.png` | 128×128로 줄인다 (다른 상태 아이콘과 같다). 그림 표 `status.ill_ACHE` 줄은 이미 있다 |
| 2 | `ArtInbox/standing/` | `Resources/Art/Standing/stand_face_sick.png` | 기준 입상과 같은 680×1024 캔버스, 투명 배경 (다른 `stand_face_*`처럼 얼굴 둘레만 남기고 오린다). 코드는 이 파일이 있으면 쓴다 (`StandingView.Choose`) |
| 3 | `ArtInbox/illustrations/` | (보류) | — |

---

### [20차] 1. 몸살 아이콘 `icon_status_ill_ache.png`

몸살 = 무리해서(피로 60 이상) 온몸이 쑤시는 병. 독감(휴지 상자)·식중독(통조림)과 한 줄에 나란히 놓이니 **같은 세트처럼** 보여야 한다 — 여분 두 장을 참고 이미지로 넣는다.

```
[F-UI] transparent background, status icon, three-quarter view. A rubber hot water bottle wrapped in a folded school towel, with three short wavy ache lines rising from it in brass color. Same set and style as the reference icons (tissue box, can): paper-white and charcoal body, brass accents, masking tape detail, thin dark outline. 1:1, 512px or larger. No gore, no blood, no visible wounds, no text, no logo, no watermark.
```

- 모델: `gpt_image_2_6`, 참고 이미지 `ArtInbox/ui/icon_status_sick.png`·`icon_status_food_poison.png`.

### [20차] 2. 아픈 얼굴 `stand_face_sick.png`

[HIGGSFIELD_ASSETS_2.md](HIGGSFIELD_ASSETS_2.md) 1.5 표정과 같은 편집이다. 참고 이미지 = `stand_base.png` + `char_seojin_sheet.png`, 모델 `seedream_v5_pro` 또는 `nano_banana_2_1`.

```
Edit the reference image: change only her facial expression. Feverish, unwell expression: slightly flushed cheeks, glassy tired eyes half lowered, eyebrows drawn together a little, lips pressed and a bit pale, as if she has a cold and is trying to hold up. Hair, neck and shoulders stay pixel-identical.
Keep everything else exactly the same as the reference image: same girl, same face, same body proportions, same standing pose, same camera angle, same framing and canvas position, same lighting, same art style, same plain light grey background. Do not move, resize or re-pose the character.
No gore, no blood, no visible wounds, no sexualized poses or revealing clothing, modest school uniforms, no text, no logo, no watermark.
```

- 지친 얼굴(`stand_face_tired`)과 다르게 보여야 한다: 지침은 눈꺼풀이 무겁고 한숨, 아픔은 볼이 붉고 눈이 젖은 듯 흐리다.
- 땀방울·콧물은 그리지 않는다(13장). 마스크는 따로 있는 조각(`stand_mark_mask`)이 감염 증상 때 덮는다 — 얼굴에 넣지 않는다.

### [20차] 3. 식중독 첫 발병 컷 `evt_ill_food_poison.png` (보류)

기획서 11절 P5는 "식중독 첫 발병 컷 하나만 새로"였지만, P4에서 새 대화 이벤트를 만들지 않기로 했으므로(감기·3막 독감·더위 장면만 손질) **이 컷을 띄울 장면이 아직 없다.** 식중독 첫 발병 장면을 만들 때 받는다. 프롬프트는 미리 적어 둔다.

```
[F-ILLU] A quiet night in a school storage room turned shelter: a girl in a school tracksuit lies curled under a grey blanket on gym mats, her back to the viewer, one arm around her stomach. Beside her on the floor: an opened dented food can set far away on a shelf, a plastic cup of water, a folded towel, a small lit lantern. Moonlight through a high window. Calm, lonely, a little uneasy, nothing graphic. 16:9.
No gore, no blood, no visible wounds, no vomit, no sexualized poses or revealing clothing, modest school uniforms, no text, no logo, no watermark.
```

## 10. 19차 — 출정 준비 화면 그림 (5장)

> 출처: [HIGGSFIELD_ASSETS_19.md](HIGGSFIELD_ASSETS_19.md) 전체를 그대로 옮겼다. 절 번호는 원래 문서의 것이고 앞에 `[19차]`를 붙였다. 하나도 받지 않았다. `art_map.json`에 이름이 이미 있어 파일만 넣으면 바뀐다.

출정 준비 화면(`ExpeditionPrepView`)에 그림 자리가 두 곳 생겼다. 지금은 있는 그림을 빌려 깔아 두었고, 이 문서의 그림을 받으면 **파일만 넣으면** 바뀐다(그림 표 `art_map.json`은 고치지 않는다).

- **왼쪽 — 가는 곳 그림** (`Locations` 표): 튜토리얼(창고 → 교실동)은 지금 교실동 그림 `loc_school`을 빌려 쓴다.
- **오른쪽 — 준비하는 자리** (`PrepScenes` 표): 주인공 입상과 장비 칸 뒤에 깔리는 그림. 지금은 거처 배경(`bg_storage`·`bg_classroom`과 밤 그림)을 빌려 쓴다.
- **받을 그림: 5장** — 왼쪽 1장 + 오른쪽 4장(거처 둘 × 낮·밤).
- **작업 제출은 사용자가 한다.** 나(Claude)는 문서만 쓴다.

쓰는 법:

- 공통 공식은 [HIGGSFIELD_ASSETS.md](HIGGSFIELD_ASSETS.md) 0.3·0.4를 따른다(`[F-ILLU]`·`[F-KOREA]`·`[안전]`).
- 모두 `gpt_image_2_6`, 2k 이상. **사람은 그리지 않는다** — 오른쪽 그림 앞에는 지금 차림의 주인공 입상이 서고(장비를 바꾸면 입상이 바뀐다), 왼쪽 그림은 다른 지역 그림(`loc_*`)처럼 빈 풍경이다. 그림 속에 주인공이 있으면 둘이 된다.
- 사람이 없으니 참고 이미지는 장소를 잇는 용도다: 표의 "참고 그림" 칸의 그림을 넣는다.
- 프롬프트 = `[F-ILLU]`의 `Background:` 문장부터(사물·풍경만 있는 그림이라 인물 문장은 뺀다 — HIGGSFIELD_ASSETS 0.3) + (실외·창밖이 보이면 `[F-KOREA]`) + 장면 + `[구도]` + `[안전]`
- 넣는 곳: `ArtInbox/illustrations/prep19/`, 파일 이름은 표의 이름 그대로.

---

### [19차] 0. 한눈에 보기

| 번호 | 파일 | 쓰이는 곳 | 비율 | 지금 빌려 쓰는 그림 | 우선 |
|---|---|---|---|---|---|
| 1.1 | `loc_tutorial.png` | 왼쪽: 1주차 7일 낮 탈출(체육관 창고 → 본관, 화면 제목 "체육관 → 본관 창고") | 4:3 | `Locations/loc_school` | **P1** |
| 2.1 | `prep_storage.png` | 오른쪽: 창고 거처, 낮 출정 | 3:4 (세로) | `Backgrounds/bg_storage` | **P1** |
| 2.2 | `prep_storage_night.png` | 오른쪽: 창고 거처, 밤 출정 | 3:4 | `Backgrounds/bg_storage_night` | P2 |
| 2.3 | `prep_classroom.png` | 오른쪽: 교실 거처(`CLASSROOM_MOVED_IN`), 낮 출정 | 3:4 | `Backgrounds/bg_classroom` | **P1** |
| 2.4 | `prep_classroom_night.png` | 오른쪽: 교실 거처, 밤 출정 | 3:4 | `Backgrounds/bg_classroom_night` | P2 |

밤 그림(P2)이 없으면 낮 그림을 어둡게 물들여 쓴다. 낮 그림(P1)도 없으면 지금처럼 거처 배경을 쓴다.

#### [19차] 0.1 화면에서 보이는 자리 (구도를 잡을 때)

출정 준비 화면은 1920×1080이고 가운데 나무 띠로 둘로 나뉜다.

- **왼쪽 1080×1080 (정사각형에 가깝다)**: 그림을 꽉 채우고(넘치는 쪽을 자른다) 아래 70%는 위에서 아래로 어두워진다. 그 어두운 곳에 목적지 이름·예보 글이 놓인다. → **볼거리는 위쪽 절반, 가운데 정사각형 안에.** 아래쪽은 바닥·풀밭처럼 비어 있어도 된다.
- **오른쪽 840×1080 (세로로 길다)**: 그림을 꽉 채우고 전체를 조금 어둡게 덮는다. 왼쪽 380은 주인공 입상(전신)이 서고, 오른쪽 460은 위에 장비 칸 다섯 줄·맨 아래 출발 단추가 놓인다. 그림이 잘 보이는 곳은 **입상 머리 위·어깨 옆과, 장비 칸과 출발 단추 사이(오른쪽 가운데~아래)** 다. → **챙겨 둔 물건은 오른쪽 아래 1/3에, 빛(창·문·랜턴)은 위쪽에, 왼쪽 절반은 빈 바닥과 벽으로.**

---

### [19차] 1. 이 문서에서 쓰는 문구

**[구도-왼쪽]** — 1.1에 붙인다.
```
Composition: 4:3 landscape. All important elements sit in the upper half and inside the central square of the frame; the bottom third is plain ground (dirt, weeds, shadow) because text will be placed over it. Eye-level view, wide lens, no people, no animals.
```

**[구도-오른쪽]** — 2.1~2.4에 붙인다.
```
Composition: 3:4 portrait, eye-level view from inside the room. The left half of the frame is mostly empty floor and a plain wall (a character sprite will be overlaid there). The gathered gear is laid out in the lower right third. The light source (window, door or lamp) is in the upper part of the frame. No people, no hands, no animals. Slightly dim, calm, a quiet moment before leaving.
```

**[챙긴 것]** — 2.1~2.4의 물건. 게임 안의 장비와 맞춘다(무기는 학교에서 구할 수 있는 둔기뿐, 총기·날붙이 없음).
```
an open worn canvas school backpack with its flap folded back, a wooden baseball bat leaning beside it, a small flashlight, two plastic water bottles, a rolled clean bandage, a folded hand-drawn paper map (unreadable), a pair of worn sneakers placed neatly side by side
```

---

### [19차] 2. 왼쪽: 가는 곳 그림 1장

| 번호 | 파일 | 참고 그림 | 그리는 장면 | 장면 (영어, `[F-ILLU]` Background 문장 + `[F-KOREA]` 뒤에) |
|---|---|---|---|---|
| 1.1 | `loc_tutorial.png` | `loc_school.jpg`(교실동 생김새), `bg_storage.jpg`(창고 문) | 봄, 한낮. 열린 체육관 창고 철문 안쪽에서 내다본 운동장과 그 건너 본관(교실동). 7일 만에 처음 보는 바깥 | `View from just inside the open grey steel door of a school gym's sports equipment storage room, looking out. The dark door frame and a strip of the storage room's shadowed floor form a thin frame at the left and bottom edges. Outside in bright spring noon light: an empty dirt schoolyard with weeds and a fallen rusty soccer goal, and across it the four-story red-brick classroom building of a Korean public high school with a tiled roof, a few broken windows, an open concrete stairwell at its left end and a canopied main entrance; cherry trees in bloom along the wall, petals drifting. The building is the same one as in the attached reference. Nobody in sight, very quiet, a little too bright after days in the dark.` + `[구도-왼쪽]` |

---

### [19차] 3. 오른쪽: 준비하는 자리 4장

| 번호 | 파일 | 참고 그림 | 그리는 장면 | 장면 (영어, `[F-ILLU]` Background 문장 뒤에) |
|---|---|---|---|---|
| 2.1 | `prep_storage.png` | `bg_storage.jpg` | 창고 거처, 낮. 철문 옆 바닥에 챙겨 둔 것들 | `Interior of the same cramped school sports storage room turned shelter as in the attached reference: peeling pale-green and cream walls, rusty steel shelves with plastic boxes and duffel bags, ball baskets, stacked gym mats, a worn plank floor. In the upper right, a grey steel door stands slightly ajar with a thin vertical line of daylight; dusty light also falls from one small high barred window. On a flattened cardboard sheet on the floor near the door lies the gathered gear:` + `[챙긴 것]` + `. A chalk tally of days on the wall.` + `[구도-오른쪽]` |
| 2.2 | `prep_storage_night.png` | `bg_storage_night.jpg`, 받은 2.1 | 같은 자리, 밤. 캠핑 랜턴 하나 | `The same storage room shelter and the same laid-out gear as in the attached reference, at night: the steel door is shut, the high window is dark blue, and a single small camping lantern on a low box in the upper middle of the frame gives a warm pool of light over the gear; everything else falls into deep blue shadow. A wind-up alarm clock next to the lantern.` + `[챙긴 것]` + `[구도-오른쪽]` |
| 2.3 | `prep_classroom.png` | `bg_classroom.jpg` | 교실 거처, 낮. 붙여 놓은 책상 위에 챙겨 둔 것들, 칠판의 분필 약도 | `Interior of the same Korean high school classroom turned living space as in the attached reference: light wood desks with steel legs, a green chalkboard with a hand-drawn chalk map of the neighborhood (lines and circles only, unreadable), pale yellow curtains, warm daylight from tall windows in the upper left. In the lower right, two student desks pushed together hold the gathered gear:` + `[챙긴 것]` + `. The sneakers are on the floor under the desk. A sliding wooden classroom door barricaded with stacked chairs is visible at the right edge.` + `[구도-오른쪽]` |
| 2.4 | `prep_classroom_night.png` | `bg_classroom_night.jpg`, 받은 2.3 | 같은 자리, 밤. 커튼을 치고 랜턴 하나 | `The same classroom living space and the same gear on the two pushed-together desks as in the attached reference, at night: heavy curtains drawn over the windows, one small camping lantern on the desks lighting the gear with a warm glow, the chalk map on the board barely visible, long soft shadows across the floor.` + `[챙긴 것]` + `[구도-오른쪽]` |

- 2.2·2.4는 **받은 낮 그림(2.1·2.3)을 참고 이미지로 넣어** 같은 자리의 밤으로 만든다. 물건 자리가 낮·밤에 같아야 낮 출정·밤 출정을 오갈 때 어색하지 않다.
- 계절은 넣지 않았다(창이 작거나 커튼을 쳐서 계절이 거의 안 보인다). 한 해 내내 같은 그림을 쓴다.

---

### [19차] 4. 받은 뒤 내가 하는 일

1. `ArtInbox/illustrations/prep19/`의 그림을 jpg로 바꾼다. **가로·세로 모두 4의 배수** — `loc_tutorial` 1600×1200, `prep_*` 1080×1440 (4의 배수가 아니면 압축 없이 들어가 빌드가 커진다).
2. 넣는 곳 — 파일 이름이 표와 같으면 `art_map.json`을 고치지 않아도 바뀐다(표에 이미 이 이름이 먼저, 빌린 그림이 `Fallback`으로 적혀 있다).
   - `Resources/Art/Story/Locations/loc_tutorial.jpg`
   - `Resources/Art/Story/Prep/prep_storage.jpg`, `prep_storage_night.jpg`, `prep_classroom.jpg`, `prep_classroom_night.jpg`
3. 출정 준비 화면을 1920×1080으로 찍어 본다: 장비 칸 글이 잘 읽히는지, 챙겨 둔 물건이 장비 칸과 출발 단추 사이로 보이는지. 가로로 넘치는 그림이면 표의 `FocusX`(0 = 그림 왼쪽 끝, 1 = 오른쪽 끝)로 보여 줄 자리를 옮긴다(빌린 그림은 `FallbackFocusX`). 어둠 막 짙기는 `ExpeditionPrepView`의 `VeilLeft`·`VeilRight`.
4. 원하면 다른 지역의 밤 그림·다른 거처 그림도 같은 표에 줄만 더하면 된다.

### [19차] 5. 체크리스트

- [ ] P1 3장: 1.1 `loc_tutorial`, 2.1 `prep_storage`, 2.3 `prep_classroom`
- [ ] P2 2장: 2.2 `prep_storage_night`, 2.4 `prep_classroom_night`

## 11. 18차 — 새 엔딩 그림 (28장 + 막별 4장)

> 출처: [HIGGSFIELD_ASSETS_18.md](HIGGSFIELD_ASSETS_18.md) 전체를 그대로 옮겼다. 절 번호는 원래 문서의 것이고 앞에 `[18차]`를 붙였다. 하나도 받지 않았다. 직업 14·기록 12·내면 `ENDING_NARR_BURDEN`은 엔딩 데이터가 있어 받으면 바로 깔린다. `ENDING_NARR_ABSURD`는 엔딩 데이터가 아직 없고(미리 받아 두는 그림), 5절 막별 그림은 화면 자리가 생길 때 받는다.

엔딩 확장([PROPOSAL_ENDINGS_EXPANSION.md](PROPOSAL_ENDINGS_EXPANSION.md) P1~P3)으로 엔딩이 22종에서 54종이 되었다. 새 엔딩 27종은 그림이 없어서 지금은 배경색만 깔린다. 이 문서는 그 그림을 받기 위한 프롬프트다(기획서 11절 P5, 결정 E7-A).

- **받을 그림: 28장** — 새 미래 엔딩 26종 + 회고 축 「무게를 든 채로」 + 아직 넣지 않은 「매일 물을 긷는 사람」(엔딩은 스트레스 균형 뒤에 넣는다 — 그림은 미리 받아 둔다).
- **더 받으면 좋은 그림: 4장** (5절) — 세 막 엔딩의 새 구조 장면 3종과 기본 회고 축. 지금 게임은 엔딩 그림을 한 장만 깔아서(대표 엔딩 = 막 Ⅲ) 이 넉 장은 **막마다 다른 배경을 넣은 뒤에야** 쓰인다.
- **작업 제출은 사용자가 한다.** 나(Claude)는 문서만 쓴다.

쓰는 법:

- 공통 공식은 [HIGGSFIELD_ASSETS.md](HIGGSFIELD_ASSETS.md) 0.3·0.4를 따른다(`[F-ILLU]`·`[F-KOREA]`·`[안전]`).
- 구도 원칙은 [ART_PROMPTS.md](ART_PROMPTS.md) 6장과 같다: **얼굴을 크게 그리지 않는다**(뒷모습, 먼 거리, 손, 사물). 엔딩 그림은 글 뒤에 깔리고, 10년 뒤의 어른이 된 주인공이라 얼굴이 크면 다른 사람처럼 보인다.
- 모두 `gpt_image_2_6`, 16:9, 2k 이상이다.
- 프롬프트 = `[F-ILLU]` + (실외나 창밖이 보이면 `[F-KOREA]`) + `[어른]` + 장면 + `[재건]` + `[안전]`
- **참고 이미지**: `char_seojin_sheet.png`를 늘 넣는다(머리 모양과 얼굴형을 잇기 위해). 다른 인물이 나오는 컷은 표의 "참고 시트" 칸에 적은 시트를 더 넣는다.
- 넣는 곳: `ArtInbox/illustrations/endings18/`, 파일 이름은 표의 이름 그대로(`ENDING_*.png`).
- 잇는 곳: 받으면 16:9 · 너비 1920 jpg로 바꿔 `Resources/Art/Story/Endings/{엔딩 ID}.jpg`에 넣는다. 파일 이름이 엔딩 ID와 같으면 데이터를 고치지 않아도 그 엔딩에 깔린다(`EndingResult.ArtKey`). 갤러리 썸네일도 같은 그림을 쓴다.

---

### [18차] 0. 한눈에 보기

#### [18차] 0.1 받을 그림 28장

| 번호 | 파일 | 제목 | 그 뒤의 길 | 묶음 | 우선 |
|---|---|---|---|---|---|
| 2.1 | `ENDING_PARAMEDIC` | 가장 먼저 닿는 손 | 응급구조사 | 직업 | **P1** |
| 2.2 | `ENDING_SCHOOL_NURSE` | 보건실을 지키는 사람 | 보건 교사 | 직업 | **P1** |
| 2.3 | `ENDING_CHEF` | 한 그릇의 온기 | 요리사 | 직업 | **P1** |
| 2.4 | `ENDING_FARMER` | 씨앗을 심는 사람 | 농업 기술자 | 직업 | **P1** |
| 2.5 | `ENDING_WATER_SCIENTIST` | 맑은 물을 만드는 사람 | 수질 연구원 | 직업 | **P1** |
| 2.6 | `ENDING_MUSICIAN` | 그 겨울의 노래 | 음악가 | 직업 | **P1** |
| 2.7 | `ENDING_COUNSELOR` | 문을 두드려 주는 사람 | 상담사 | 직업 | **P1** |
| 2.8 | `ENDING_NEGOTIATOR` | 사거리의 협상가 | 중재관 | 직업 | P2 |
| 2.9 | `ENDING_ATHLETE` | 다시 달리는 트랙 | 육상 선수 | 직업 | **P1** |
| 2.10 | `ENDING_JOURNALIST` | 기록하는 눈 | 기자 | 직업 | P2 |
| 2.11 | `ENDING_RADIO_HOST` | 새벽의 목소리 | 라디오 진행자 | 직업 | P2 |
| 2.12 | `ENDING_ARCHITECT` | 다시 짓는 사람 | 건축가 | 직업 | P2 |
| 2.13 | `ENDING_SCHOLAR` | 다시 펼친 교과서 | 연구자 | 직업 | P3 |
| 2.14 | `ENDING_NETWORK` | 끊긴 선을 잇는 사람 | 통신 기술자 | 직업 | P3 |
| 3.1 | `ENDING_REHAB` | 선생님의 걸음 | 재활 치료사 | 기록 | **P1** |
| 3.2 | `ENDING_RECORD_SHOP` | 여덟 장의 CD | 음반 가게 주인 | 기록 | P2 |
| 3.3 | `ENDING_VET` | 급식이의 주치의 | 수의사 | 기록 | **P1** |
| 3.4 | `ENDING_SOLDIER` | 맨 앞에 선 사람 | 재건 방위대 | 기록 | P2 |
| 3.5 | `ENDING_NIGHT_SCOUT` | 밤을 걷는 사람 | 야간 수색대 | 기록 | P2 |
| 3.6 | `ENDING_KEEPER` | 학교를 기억하는 사람 | 학교 관리인 | 기록 | **P1** |
| 3.7 | `ENDING_SEEKER` | 이름을 불러 준 사람 | 사람 찾기 센터 | 기록 | P2 |
| 3.8 | `ENDING_SHADOW` | 발소리 없는 사람 | 정찰 요원 | 기록 | P2 |
| 3.9 | `ENDING_UNSCATHED` | 한 번도 쓰러지지 않은 사람 | 안전 교관 | 기록 | P2 |
| 3.10 | `ENDING_CARTOGRAPHER` | 새벽동 지도 | 지도 제작자 | 기록 | P3 |
| 3.11 | `ENDING_MERCHANT` | 더불어 장터 | 장터 상인 | 기록 | P3 |
| 3.12 | `ENDING_RATIONER` | 마지막 통조림 | 구호 식량 배분관 | 기록 | P3 |
| 4.1 | `ENDING_NARR_BURDEN` | 무게를 든 채로 | (회고 축) | 내면 | P2 |
| 4.2 | `ENDING_NARR_ABSURD` | 매일 물을 긷는 사람 | (회고 축, 엔딩은 아직 없음) | 내면 | P3 |

우선순위는 "그 엔딩이 얼마나 자주 나올 것 같은가"로 잡았다. **P1** = 한 가지를 꾸준히 하면 닿는 엔딩(11장), P2 = 플레이 방식을 바꿔야 닿는 엔딩(11장), P3 = 드물거나 아직 조건을 다듬는 엔딩(6장). 봇 분포가 나오면(P6) 다시 본다.

#### [18차] 0.2 그림을 고른 원칙

- **후일담 3컷 가운데 마지막 컷**(10년 후)을 그린다. 엔딩 그림은 제목 화면부터 끝까지 깔려 있어서, 가장 오래 남는 장면이 맞다.
- **게임 안의 물건 하나**를 꼭 넣는다(대걸레 자루 목발, 옥상 흙, 방송반 CD, 창고 문고리 …). 그 물건이 "이 사람이 그 학교에서 왔다"는 것을 말해 준다(기획서 1절 원칙 3).
- **변형이 있는 엔딩은 어느 변형에도 맞는 장면**으로 잡았다. 예: 재활 치료사는 선생님이 화면에 없다(남은 판과 완치한 판 모두 맞는다). 수질 연구원은 CD가 없다. 라디오 진행자는 CD가 책상 구석에 있어도 되고 없어도 된다.
- **판마다 달라지는 사람은 넣지 않는다.** 동료는 합류하지 않았을 수 있다. 조건이 그 사람을 보장하는 컷에만 넣는다(보건 교사의 박 선생님, 수의사의 고양이, 장터 상인의 정 반장).

---

### [18차] 1. 이 문서에서 쓰는 문구

**[어른]** — 주인공이 나오는 모든 컷에 붙인다.
```
The woman is the grown-up version (mid-20s) of the girl in the attached reference sheet: the same straight black bob just above the shoulders with straight bangs and the same face shape, adult proportions, wearing the work clothes described here instead of a school uniform. She is shown from behind, in profile from a distance, or by her hands only; her face is never large or frontal.
```

**[재건]** — 장면 뒤에 붙인다. 5~10년 뒤의 세상이 어떤 곳인지 맞춘다.
```
Setting: a small Korean city about ten years after a disaster, slowly rebuilt by hand: patched buildings, repainted walls, vegetable planters and rain barrels on rooftops, handmade wooden signs with no readable text, bicycles and handcarts instead of cars, laundry lines, young trees. Calm, lived-in, modest and hopeful, not futuristic, not ruined. Soft natural light.
```

**인물 문구** (나오는 컷에서만)

| 자리 표시 | 시트 | 문구 |
|---|---|---|
| `{NURSE_OLD}` | `char_nurse_sheet.png` | `Nurse Park, the same Korean school nurse as the reference sheet about ten years older, now in her 50s with a neat short bob streaked with grey, a white nurse gown, sleeves rolled up` |
| `{BANJANG_OLD}` | `char_banjang_sheet.png` | `Foreman Jung, the man in the attached reference sheet about ten years older: the same build, face and clothes as the sheet, hair turned grey` |
| `{CAT_OLD}` | `ArtInbox/sprites12/ref/cat_illust_avatar.png` (12차의 고양이 생김새 기준) | `an old orange tabby cat (cheese-colored with darker stripes, cream chest and paws, one ear slightly notched), its muzzle and whiskers gone white with age, healthy and well fed, fast asleep` |

**고칠 것 하나를 찾았다**: 좌석 선택 엔딩 문장(`ending.ENDING_HIDDEN_CURE.seat_senior.cut2`)은 급식이를 "삼색 고양이"라고 쓰는데, 그림(8차·12차·13차)은 모두 **치즈색** 고양이다. 이 문서는 그림 쪽(치즈색)을 따른다. → **고쳤다 (2026-11-28, 사용자 결정)**: 그 엔딩 문장과 고양이가 나오는 대본 네 곳(`Act2Side.yarn`·`Cat.yarn`)을 모두 "치즈색"으로 맞췄다.

**안전 (13장) — 이 문서에서 특히 지킬 것**
- 주인공은 어른으로 나오지만 몸을 드러내거나 꾸민 차림은 넣지 않는다. 모두 일하는 옷이다.
- 윤 선생님의 다리는 그리지 않는다(재활 치료사 컷). 대걸레 자루 목발만 사물로 나온다.
- 방위대·야간 수색대·정찰 요원 컷에는 무기를 든 모습, 싸우는 모습, 좀비를 넣지 않는다. 실존 군·경찰의 제복·계급장·휘장도 넣지 않는다(`plain work clothes, no insignia`).
- 구호 식량 배분관 컷에는 마른 몸이나 굶주린 얼굴을 그리지 않는다. 고르게 나눈 몫만 보인다.
- 내면 엔딩 두 컷은 손과 사물로만 그린다. 자해·자살을 떠올리게 하는 구도(높은 곳 가장자리, 약병, 끈 등)는 쓰지 않는다.
- 고양이는 늙었지만 건강하다.
- 글씨는 모두 읽을 수 없게 둔다(`no readable text`).

---

### [18차] 2. 직업 엔딩 14장

| 번호 | 파일 · 배경색 | 참고 시트 | 그리는 장면 | 장면 (영어, `[어른]` 뒤에) |
|---|---|---|---|---|
| 2.1 | `ENDING_PARAMEDIC.png` · `#2E2426` | 서진 | 10년 후, 구급차가 가장 먼저 닿는 골목 | `Early morning in a narrow rebuilt alley. A hand-repaired ambulance van (plain white, a simple green cross, no text) is parked with its back doors open. A young paramedic seen from behind in a plain navy work jacket with a green-cross armband kneels on the pavement, calmly wrapping a clean bandage around an elderly man's forearm; the old man sits on a doorstep, relieved. A folded stretcher leans on the van. Neighbors watch quietly from doorways.` |
| 2.2 | `ENDING_SCHOOL_NURSE.png` · `#243032` | 서진, 박 선생님 | 다시 문을 연 새벽고 보건실, 약장 맨 위의 장부 | `A reopened school nurse office in soft morning light: two neat beds with white curtains, a medicine cabinet. On the top shelf of the cabinet stands one worn, water-stained ledger among new boxes. A young school nurse in a white gown, seen from behind, reaches up toward that ledger; an old stethoscope hangs around her neck. In the doorway {NURSE_OLD} stands watching with a small proud smile, half in shadow. A potted plant on the windowsill, children's voices implied by small indoor shoes lined up at the door.` |
| 2.3 | `ENDING_CHEF.png` · `#33291F` | 서진 | 간판 없는 식당, 값 대신 글이 적힌 메뉴판 | `Evening at a tiny restaurant with no signboard on a rebuilt street, warm light spilling from the open sliding door. Inside, a young cook seen from behind in an apron and a headscarf ladles steaming soup from a big dented aluminum pot into bowls. On the wall a small chalk menu board with a few handwritten lines (unreadable) and no prices. Three mismatched tables; an old man and a child eating, a school bag on a chair. An opened tin can used as a chopstick holder on the counter.` |
| 2.4 | `ENDING_FARMER.png` · `#243022` | 서진 | 봄, 새 밭에 학교 옥상 흙을 한 줌 섞는다 | `A spring morning on a community farm at the edge of the rebuilt city: long tidy rows of lettuce seedlings, a row of small greenhouses made of pipes and plastic sheeting. A young woman in work trousers, rubber boots and a straw hat, seen in profile from a distance, kneels at the head of a new row and sprinkles a handful of dark soil from a small cloth pouch onto the bed. A paper seed envelope is tucked in her back pocket. Far in the background, the flat roof of a four-story school with rooftop planters.` |
| 2.5 | `ENDING_WATER_SCIENTIST.png` · `#1F2C36` | 서진 | 10년 후, 수도꼭지에서 다시 마실 수 있는 물 | `A public water tap in a small rebuilt square at noon. A child on tiptoe drinks clear water running from a brass tap, water sparkling in the sun, people waiting with kettles and bottles. At the edge of the frame a young woman in a plain lab coat over work clothes, seen from behind, holds a glass sample jar of clear water up to the light. On a low wall beside her sits a homemade filter made from a cut plastic bottle layered with sand and charcoal, kept like a keepsake. In the distance, the tanks and pipes of a small water plant.` |
| 2.6 | `ENDING_MUSICIAN.png` · `#2E2434` | 서진 | 공연이 끝난 무대, "같이 버틴 사람들 거예요" | `A small outdoor stage built from school desks and planks in a rebuilt plaza at dusk, strings of small warm bulbs overhead. The concert has just ended: a young musician seen from behind stands at the front of the stage with an acoustic guitar slung on her back, bowing slightly toward a modest crowd of all ages who are standing and clapping. An old portable cassette recorder sits on a stool beside the microphone stand. Winter coats, visible breath, a few people wiping their eyes.` |
| 2.7 | `ENDING_COUNSELOR.png` · `#2A2C34` | 서진 | 상담실, 창문을 열고 같이 하늘을 본다 | `A small counseling room in a rebuilt school: two low armchairs, a rug, a box of tissues, a paper note taped to the half-open door (unreadable). A young counselor seen from behind has just opened the window wide; beside her a small child, also seen from behind and saying nothing, stands on tiptoe holding the windowsill. Both look out at a wide sky with slow clouds above school rooftops. No one is talking. A cup of barley tea steams on the table.` |
| 2.8 | `ENDING_NEGOTIATOR.png` · `#30281E` | 서진 | 재건 의회, 세 자리 한가운데의 자리 | `Inside a repaired community hall used as a council room: three groups of plain wooden chairs arranged facing each other in a triangle, and one empty chair exactly in the middle with a folded worn jacket over its back and a notebook on the seat. A young woman seen from behind stands beside that chair with one hand resting on it, facing the room as people file in and take seats; the three groups are told apart only by small things (dark raincoats, mart work vests, headphones around necks). Sunlight through tall windows, dust in the air. Calm, not tense.` |
| 2.9 | `ENDING_ATHLETE.png` · `#33261E` | 서진 | 출발선에 서서 숨을 고른다 | `A rebuilt school dirt track on a bright autumn morning, lanes freshly drawn with white lime powder, a hand-painted finish banner (no text) in the distance. A young runner seen from behind in a plain tracksuit top and running shorts over leggings crouches at the starting line with her fingertips on the ground, shoulders loose, breathing out slowly. Worn running shoes with mismatched laces. Children sit along the track edge watching; a teacher holds up a small flag.` |
| 2.10 | `ENDING_JOURNALIST.png` · `#26282C` | 서진 | 조각을 들고 사람들을 찾아다닌 책상 | `A cramped newsroom desk at night under a single lamp: a manual typewriter with a sheet in it, an open school notebook thick with clippings, and a cork board on the wall where photos and notes are joined by thread, with one gap in the middle where a single pin holds nothing. A young reporter seen from behind, sleeves rolled up, a press armband with no text, pins one more note beside the gap. Through the window, the lights of the rebuilt city.` |
| 2.11 | `ENDING_RADIO_HOST.png` · `#22283A` | 서진 | 새벽 방송, 마이크 앞 | `A small radio studio just before dawn: a desk with an old microphone, a mixing board with warm glowing dials, headphones, a mug, and a short stack of handwritten letters (unreadable). A young host seen from behind leans toward the microphone with one hand raised to cue a song. A red ON-AIR lamp glows without text. One worn CD case lies at the corner of the desk. Through the studio window the sky is turning pale blue over rooftops with a rebuilt antenna tower.` |
| 2.12 | `ENDING_ARCHITECT.png` · `#2C2A26` | 서진 | 준공식 날, 창고 문고리를 직접 돌려 본다 | `The opening day of a small newly built school: fresh pale walls, wide windows, a ribbon tied on the gate in the background, children and parents gathered far behind. In the foreground a young architect seen from behind, a rolled blueprint under her arm and a hard hat hooked on her belt, stands at a storeroom door and turns its handle with her own hand; the door swings open easily, sunlight falling inside. Every classroom along the corridor visibly has two doors.` |
| 2.13 | `ENDING_SCHOLAR.png` · `#28263A` | 서진 | 연구실 벽의 채점한 모의고사 한 장 | `A quiet university study room late in the afternoon: shelves of repaired books, a desk with open notebooks and a desk lamp. Pinned on the wall above the desk is one yellowed mock exam answer sheet marked with red pen and a short handwritten note in the margin (unreadable). A young researcher seen from behind sits at the desk writing, a pencil behind her ear. A school backpack, worn at the corners, hangs from the chair.` |
| 2.14 | `ENDING_NETWORK.png` · `#1E2A30` | 서진 | 다시 세운 기지국, 처음 열린 게시판 | `Dusk on a hill above the rebuilt city. A newly raised communication tower with a single blinking light. At its base a young technician seen from behind, a tool belt and a coil of cable over her shoulder, kneels at an open metal cabinet where an old beige computer monitor glows with pale blue text (unreadable) and a modem with a row of small green lights. Below the hill, windows of the city are lighting up one by one.` |

---

### [18차] 3. 기록 엔딩 12장

| 번호 | 파일 · 배경색 | 참고 시트 | 그리는 장면 | 장면 (영어, `[어른]` 뒤에) |
|---|---|---|---|---|
| 3.1 | `ENDING_REHAB.png` · `#2C2A22` | 서진 | 누군가 처음으로 혼자 서는 날 | `A bright rehabilitation room with wooden parallel bars and a mirror. An elderly patient seen from behind stands between the bars for the first time, both hands gripping them, knees a little unsteady. A young therapist seen in profile from behind stands half a step back with her open hands held near but not touching, ready to catch. In the corner of the room, kept like a keepsake, leans an old homemade crutch made from a mop handle wrapped with tape. Morning light, a quiet proud moment.` |
| 3.2 | `ENDING_RECORD_SHOP.png` · `#2A2238` | 서진 | 골목의 작은 음반 가게, 매일 트는 한 장 | `A tiny record shop in a rebuilt alley at night, its window glowing violet and amber; a hand-painted sign with no readable text. Inside, wooden crates of CDs and records, and behind the counter a wall shelf holding eight CD cases in a row, seven slots now empty with small paper tags, one CD case still in place. A young shop owner seen from behind places a disc into an old portable CD player on the counter. A customer browses. Rain-wet pavement reflecting the light.` |
| 3.3 | `ENDING_VET.png` · `#302C24` | 서진, 고양이 | 대기실 창가 자리의 늙은 고양이 | `The waiting room of a small animal clinic in the afternoon: wooden benches, a pet carrier, a child holding a puppy wrapped in a towel. On the sunny windowsill, on a folded blanket that is clearly its own place, lies {CAT_OLD}. A young veterinarian in a plain white coat, seen from behind, passes by and lightly rests two fingers on the cat's head without waking it. A stethoscope in her coat pocket.` |
| 3.4 | `ENDING_SOLDIER.png` · `#2E2422` | 서진 | 분대원들에게 돌아오는 길부터 가르친다 | `Dawn at the edge of an overgrown, long-abandoned neighborhood. A young squad leader seen from behind in plain olive work clothes and a hand-sewn cloth armband (no insignia, no rank marks) crouches with a stick, drawing a route in the dirt; a simple arrow curves out and back to where they stand. Four young volunteers of mixed ages crouch around her watching, carrying backpacks, rope and a first-aid bag. Nobody holds a weapon. An old worn wooden bat wrapped in tape is strapped, unused, to the side of her backpack. Calm, careful mood.` |
| 3.5 | `ENDING_NIGHT_SCOUT.png` · `#1C2030` | 서진 | 새벽에 돌아와 "전원 귀환" | `The grey-blue hour just before sunrise at a checkpoint gate of the rebuilt city. A young night searcher seen from behind, a headlamp pushed up on her forehead and switched off, a rope coil on her pack, walks in through the gate holding a walkie-talkie to her mouth. Behind her, three teammates and two rescued civilians wrapped in blankets follow in a tired line. A gatekeeper raises a lantern. The darkness of the unlit district lies behind them; the first pale light ahead.` |
| 3.6 | `ENDING_KEEPER.png` · `#2A2C28` | 서진 | 졸업식 날, 활짝 열어 둔 체육관 창고 문 | `Graduation day at the reopened school, seen from inside the gym: rows of folding chairs, paper garlands, students in uniform gathering far in the background. In the foreground the gym storeroom door stands wide open, propped with a wooden wedge, sunlight pouring through it onto stacked mats and ball baskets. A young caretaker seen from behind in a work apron hangs a heavy ring of keys on a hook beside the open door.` |
| 3.7 | `ENDING_SEEKER.png` · `#2A2830` | 서진 | 이름이 이어질 때마다 걸리는 종이학 | `A reunion office in a repaired public building: long walls covered with rows of handwritten name slips (unreadable), and hanging from strings across the ceiling, hundreds of small paper cranes in faded colors. A young woman seen from behind stands on a low stool hanging one more crane. Across the room, out of focus, two people who have just found each other embrace. The very first crane, folded from lined school notebook paper, hangs nearest the window.` |
| 3.8 | `ENDING_SHADOW.png` · `#1E2226` | 서진 | 문을 열기 전에 먼저 귀를 댄다 | `A dim stairwell landing in an abandoned apartment block, dust in a thin shaft of daylight. A young scout seen in profile from behind, in soft dark plain clothes and cloth-wrapped shoes, stands perfectly still with her ear and one flat palm against a closed apartment door, listening, her other hand raised to signal "wait" to two teammates who stand motionless on the stairs below. Nothing threatening is visible. Quiet, patient, careful.` |
| 3.9 | `ENDING_UNSCATHED.png` · `#26302C` | 서진 | 첫 수업 칠판의 세 줄 | `A classroom used for a safety course: adults and teenagers sit at school desks with notebooks. At the blackboard a young instructor seen from behind, chalk in hand, has just written three short lines one under another (handwriting unreadable, clearly three brief lines). A whistle and a coiled rope hang from her belt. On the teacher's desk a well-worn pair of walking shoes sits like a teaching prop. Afternoon light through the windows.` |
| 3.10 | `ENDING_CARTOGRAPHER.png` · `#2C2A20` | 서진 | 다시 그린 도시 지도와 일기장 뒤쪽의 첫 지도 | `A mapmaker's drafting table by a window: a large, carefully inked new map of a small city spread out, with rulers, a compass and ink bottles. Beside it lies an old school diary opened to its back pages, crammed with a hand-drawn pencil map of alleys, stairs and blocked doors with small symbols. A young woman's hands (only hands and forearms visible) add a tiny line of small writing to the corner of the new map (unreadable). A walking compass and a worn pencil stub next to the diary.` |
| 3.11 | `ENDING_MERCHANT.png` · `#302820` | 서진, 정 반장 | 값 대신 팻말이 걸린 장터 | `A lively open-air market in the parking lot of a repaired mart on a clear morning: stalls of vegetables, canned goods, batteries, candles and medicine boxes under patchwork awnings, a hanging wooden sign with a short handwritten phrase (unreadable) and no prices anywhere. A young market keeper seen from behind, in an apron with a ledger under her arm, hands a paper bundle to an old woman. Behind the next stall {BANJANG_OLD} weighs rice on a balance scale, laughing. Handcarts, bicycles, children running.` |
| 3.12 | `ENDING_RATIONER.png` · `#2A2622` | 서진 | 줄 맨 끝의 아이에게도 같은 크기의 몫 | `A relief distribution point in a repaired warehouse: a long, orderly queue, shelves of sacks and cans behind a wooden counter. On the counter stands a neat row of identical paper parcels, all exactly the same size. A young woman seen from behind, a ring of keys at her belt, bends down to hand the last parcel to a small child at the very end of the line, the parcel the same size as all the others. Everyone looks healthy and patient. Soft daylight from high windows.` |

---

### [18차] 4. 내면 엔딩 2장

막 Ⅱ(돌아보는 밤)의 회고 축이다. 지금 게임은 대표 엔딩(막 Ⅲ) 그림 한 장만 깔아서, 이 두 장은 **막마다 다른 배경을 넣은 뒤에** 화면에 나온다. 그때까지는 갤러리 썸네일로만 쓰인다. 사람 얼굴 없이 손과 사물로 그린다.

| 번호 | 파일 · 배경색 | 참고 시트 | 그리는 장면 | 장면 (영어, `[어른]` 없이) |
|---|---|---|---|---|
| 4.1 | `ENDING_NARR_BURDEN.png` · `#262430` | (없음) | 주전자와 컵 두 개, 손바닥 위의 돌 | `Night in a school staff room lit by one small desk lamp. On the desk: a dented kettle and two cups, one pushed toward the viewer. In the foreground a teenage girl's open hands rest on the desk (only hands and the cuffs of a navy school blazer visible), and in one palm lies a single smooth grey river stone, held, not thrown away. Across the desk, out of focus, the folded hands of an adult in a grey cardigan. Warm lamp light, deep blue shadows, a quiet and unhurried mood.` |
| 4.2 | `ENDING_NARR_ABSURD.png` · `#24262E` | (없음) | 새벽 옥상, 빗물통과 양동이 | `Just before sunrise on a school rooftop after rain: a row of blue rain barrels and a tarp funnel, puddles reflecting a pale sky. A teenage girl seen from behind and from a distance, in a padded jacket over a school uniform, carries a full bucket in both hands across the middle of the rooftop, well away from the edges, toward a homemade filter stand. Her breath fogs. Nothing dramatic happens: it is simply the same chore as every morning. Cold blue air with one thin line of warm light on the horizon.` |

- 4.2의 배경색 `#24262E`는 제안값이다. 엔딩 데이터가 생길 때 맞춘다.
- 4.2는 옥상이지만 **가장자리에서 떨어진 한가운데**를 걷는 구도로만 받는다(1절 안전).

---

### [18차] 5. 더 받으면 좋은 그림 4장 (막별 그림)

세 막 엔딩에서 새로 생긴 구조 장면과 기본 회고 축이다. **지금은 받지 않아도 된다** — 막마다 다른 배경을 넣는 작업(기획서 12.2절 "P0에서 하지 않은 것")을 할 때 함께 받는다. 그 전에는 화면에 나올 자리가 없다(갤러리 칸에는 배경색이 깔린다).

| 번호 | 파일 · 배경색 | 참고 시트 | 그리는 장면 | 장면 (영어) |
|---|---|---|---|---|
| 5.1 | `ENDING_RESCUE_CROWD.png` · `#2A3030` | 서진 | 자리가 모자랄 만큼 사람이 모인 옥상 | `Sunrise on the school rooftop beside a faded painted SOS. A rescue helicopter hovers low, its side door open. A teenage girl with a straight black bob in a school uniform, seen from behind, stands at the front of a small crowd of survivors of different ages, all seen from behind with bags and blankets, while a rescue worker counts heads with a clipboard and looks surprised at how many there are. Wind from the rotors lifts hair and coats.` |
| 5.2 | `ENDING_RESCUE_ALONE.png` · `#1E2428` | 서진 | 혼자 선 옥상 | `Sunrise on the school rooftop beside a faded painted SOS. A rescue helicopter hovers low with its door open. One teenage girl with a straight black bob in a school uniform, seen from behind, stands alone in the wide empty rooftop holding the straps of her backpack, her long shadow stretching behind her. In the schoolyard far below, a small figure leaning on a crutch raises one hand. Very quiet, wide composition, a lot of empty space.` |
| 5.3 | `ENDING_RESCUE_MORNING.png` · `#20283A` | — | (새로 받지 않는다) | 기존 `ENDING_SURVIVOR.jpg`(옥상에서 두 팔을 흔드는 뒷모습)를 그대로 쓴다. 파일을 복사해 이 이름으로 넣는다. |
| 5.4 | `ENDING_REFLECT_DEFAULT.png` · `#20283A` | (없음) | 남은 질문: 캠프의 밤, 덮지 못한 일기장 | `Night in a relief camp tent lit by a hanging lantern: a folding cot with a grey blanket, a school backpack at its foot. On the blanket lies an open diary with a pencil across a half-written page (unreadable); a teenage girl's hand rests beside it, not writing. Through the open tent flap, rows of other lit tents and a clear starry sky. Still, wakeful, neither sad nor happy.` |

- `ENDING_RESCUE_SEAT`(비워 둔 자리)는 남은 사람마다 이미 그림이 있다(`ending_seat_*.jpg`, 5차). 새로 받지 않는다.

---

### [18차] 6. 받은 뒤 내가 하는 일

1. `ArtInbox/illustrations/endings18/`의 그림을 16:9 · 너비 1920 jpg로 바꿔 `Resources/Art/Story/Endings/`에 넣는다(9차 엔딩 그림과 같은 처리).
2. 갤러리와 엔딩 화면에서 그림이 깔리는지 확인한다. 글이 잘 읽히는지(밝은 그림 위의 흰 글씨)도 본다.
3. 배경색을 그림의 주된 색에 맞춰 손본다(`endings.json`의 `Color`).
4. 5절 그림은 막별 배경 작업을 할 때 연결한다.

### [18차] 7. 체크리스트

- [ ] P1 11장: 2.1~2.7, 2.9, 3.1, 3.3, 3.6
- [ ] P2 11장: 2.8, 2.10~2.12, 3.2, 3.4, 3.5, 3.7~3.9, 4.1
- [ ] P3 6장: 2.13, 2.14, 3.10~3.12, 4.2
- [ ] (나중) 막별 그림 3장: 5.1, 5.2, 5.4

## 12. 17차 — 하린의 겨울 방문 (1장)

> 출처: [HIGGSFIELD_ASSETS_17.md](HIGGSFIELD_ASSETS_17.md) 4절. 17차의 다른 23장은 모두 받아 넣었다. 프롬프트 = `[F-ILLU]` + `[일관성]`(8.2) + `[겨울]`(8.3) + 장면 + `[안전]`. `{HARIN}`·`{SEOJIN_WINTER}`는 8.2의 문구로 바꾼다.

`EVT_HR_WINTER_VISIT`(마트에서 하린을 마주하고 데려오지 않은 판, 첫눈 뒤 42~47주 낮)은 지금 `evt_farewell_harin`을 빌려 쓴다. 새 그림을 받으면 `evt_hr_winter_visit.png`로 `ArtInbox/illustrations/redo17/`에 넣고, `art_map.json`의 `EVT_HR_WINTER_VISIT` 줄을 `Events/evt_hr_winter_visit`로 바꾼다.

| 번호 | 파일 · 이벤트 | 계절 | 참고 시트 | 장면 (영어) |
|---|---|---|---|---|
| 4.1 | `evt_hr_winter_visit.png` · `EVT_HR_WINTER_VISIT` 하린의 겨울 방문 | `[겨울]` | 하린, 서진 | `A grey, silent winter morning after a snowfall, the school's front gate closed with a chain, iron bars between the two girls. Outside the gate {HARIN} crouches in the snow, her olive hooded parka and hood dusted with snow, one glove missing, her bare hand tucked into her sleeve, chapped lips, looking up without asking for anything. A single line of footprints leads from the empty snowy road to the gate and none lead away. Inside the gate {SEOJIN_WINTER} stands still with a ring of keys in her hand, not yet deciding, her breath fogging. The school building behind her with snow on the windowsills. Only these two characters appear.` |

## 13. 16차 — 탐험 주인공 그림 146장 · 잠든 좀비 소리 1개

> 출처: [HIGGSFIELD_ASSETS_16.md](HIGGSFIELD_ASSETS_16.md) 전체를 그대로 옮겼다(앞에 `[16차]`). 하나도 받지 않았다. **그림 프롬프트 본문은 문서가 아니라 `ArtInbox/sprites16/prompts/{묶음}.txt`(147개)에 있다** — 표의 묶음 이름으로 찾는다. 그림은 PROGRESS에 "크레딧을 채운 뒤 사용자가 말하면"으로 적힌 보류 건이고, 소리(7절)는 바로 받을 수 있다.

> 이 문서는 `python Tools/make_higgsfield_doc16.py`로 만든다. 고칠 때는 스크립트를 고치고 다시 돌린다.

PixelLab에 보내려고 아껴 둔 탐험 그림을 **힉스필드로 받는** 문서다. 크레딧 문제로 미룬 두 가지를 옮겼다.

- [PIXELLAB_24F_PLAN.md](PIXELLAB_24F_PLAN.md) 9장: 주인공 나머지 5벌(동복·겨울·보호대·패딩·진압복)을 **무기 겹치기 방식**(결정 C5 ②)으로 다시 받기.
- [PIXELLAB_CRAFTING_REQUEST.md](PIXELLAB_CRAFTING_REQUEST.md) 4절: 몽둥이 3종(결정 E3 ② — 무기 겹치기 때 무기 그림만).
- **소리 1개 다시 받기** (사용자 요청 2026-11-25): 잠든 좀비 소리가 코 고는 것처럼 들려, 낮게 그르렁거리는 소리로 — 7절.
- 작업 제출은 사용자가 한다. 나(Claude)는 문서·입력 시트·프롬프트 파일만 만들었다.

### [16차] 0. 방식 — 하복 그림의 옷만 바꾼다

11차(힉스필드로 24장을 새로 그림)는 걷기·달리기 다리 박자가 고르지 않아 되돌렸다. 그래서 이번에는 **새로 그리게 하지 않는다.**

- **입력 그림 = 하복 그림.** 하복은 PixelLab으로 다시 받아 자세·박자·밝기가 가장 좋다(2배, 192 × 156). 그 프레임을 시트로 이어 붙여 입력으로 준다.
- **바꾸는 것은 하나만.** 옷만 바꾸거나(B·C), 무기만 지운다(A). 자세·다리 박자·크기·바닥 줄은 하복 그대로라 옷 6벌이 똑같이 움직인다(24F 계획 C4의 목표).
- **무기는 따로 한 장씩 받는다.** 몸은 빈손으로 쥔 자세만 받고, 무기 그림을 손 자리에 겹친다(C5 ②). 그래서 몽둥이 3종은 무기 그림 3장으로 옷 6벌 모두에 붙는다.
- 걷기·달리기·웅크려 걷기는 하복도 16장(수색 12장)이라 그 장수 그대로 받는다. 게임은 장수에 맞춰 돈다.

| 단계 | 무엇 | 장수 | 언제 |
|---|---|---|---|
| **A** 시범 | 무기 그림 7장 + 하복 쥔 자세·무기 지운 공격 14시트 | 21 | 먼저. 받으면 내가 겹치기 코드를 만들어 지금 하복 그림과 나란히 비교한다 |
| **B** 옷 5벌 — 겹치기와 무관 | 맨손 10동작 + 대걸레 찌르기 | 55 | 아무 때나 (A와 같이 해도 된다) |
| **C** 옷 5벌 — 겹치기용 | 쥔 자세 6동작 × 2 + 무기 지운 공격 2 | 70 | **A 시범이 괜찮다고 정한 뒤** (C의 입력은 A의 결과다) |
| 합계 | | **146** | |
| 소리 | 잠든 좀비 그르렁 (7절) | 1 | 아무 때나 |

### [16차] 1. 규격

| 항목 | 값 |
|---|---|
| 모델 | `gpt_image_2_6` (11차와 같음). 자세가 바뀌어 나오면 Nano Banana Pro로 다시 |
| 넣는 그림 | ① `input/{입력}_input.png` (입력 시트) ② (옷 바꾸기만) `ref/outfit_{옷}.png` |
| 비율 | 표의 비율 (24장 6 × 4 = 16:9, 16장 4 × 4 = 5:4, 12장 4 × 3 = 3:2) — 입력 시트와 같은 칸 배치로 |
| 배경 | 투명. 안 되면 마젠타 `#ff00ff` 단색 |
| 가방 | 그리지 않는다 (게임이 따로 얹는다) |
| 저장 | `ArtInbox/sprites16/{묶음}_sheet.png`, 무기는 `ArtInbox/sprites16/weapons/weapon_{토큰}.png` |

- 파일은 스크립트가 만들어 두었다 (`ArtInbox/sprites16/`, git 밖): 입력 시트 `input/`, 참고 `ref/`, 프롬프트 `prompts/{묶음}.txt`(그대로 붙여 넣는다).
- C 단계 입력은 A에서 받은 시트다: `ArtInbox/sprites16/player_summer_grip1_walk_sheet.png` 같은 파일을 입력 ①로 넣는다.
- 옷 참고 그림 `ref/outfit_*`은 지금 게임 그림(11차, 1배)이라 어둡다. 프롬프트가 "모양·색만 따르고 밝기·선명함은 입력처럼"이라고 적었다.

**잘 안 될 때**
- 칸 수가 틀리거나 자세가 바뀌면: 같은 프롬프트로 한 번 더, 그래도 안 되면 모델을 Nano Banana Pro로.
- 몇 칸만 어긋나면(두 사람 겹침·무기가 남음·칸 밖으로 밀림) 그 칸 번호만 알려 줘도 된다. 내가 이웃 칸이나 하복 칸으로 메운다.
- 무기 지우기(A)에서 손이 펴지면 다시 받는다. 겹친 무기가 손에 쥐어 보여야 한다.

### [16차] 2. A. 시범 (하복)

#### [16차] 2.1 무기 그림 (모든 옷 공통)

입력 ① = `ref/weapon_src_{토큰}.png`(하복이 그 무기를 든 대기 그림 2배, 몽둥이는 방망이 그림). 비율 16:9. 크기는 내가 하복 그림의 무기 길이에 맞춰 줄인다.

| # | 토큰 | 무기 | 입력 ① | 프롬프트 |
|---|---|---|---|---|
| W1 | `bat` | 야구방망이 | `ref/weapon_src_bat.png` | `prompts/weapon_bat.txt` |
| W2 | `pipe` | 쇠파이프 | `ref/weapon_src_pipe.png` | `prompts/weapon_pipe.txt` |
| W3 | `baton` | 경찰봉 | `ref/weapon_src_baton.png` | `prompts/weapon_baton.txt` |
| W4 | `mop` | 대걸레 | `ref/weapon_src_mop.png` | `prompts/weapon_mop.txt` |
| W5 | `club` | 나무 몽둥이 | `ref/weapon_src_club.png` | `prompts/weapon_club.txt` |
| W6 | `club_taped` | 테이프 감은 몽둥이 | `ref/weapon_src_club_taped.png` | `prompts/weapon_club_taped.txt` |
| W7 | `club_rebar` | 철근 덧댄 몽둥이 | `ref/weapon_src_club_rebar.png` | `prompts/weapon_club_rebar.txt` |

- 무기는 수평으로 눕히고 손잡이가 왼쪽, 치는 끝이 오른쪽이다. 손잡이 자리(쥐는 점)는 내가 잰다.
- 몽둥이 3종의 공격은 모두 휘두르기다(철근 몽둥이도 파이프 내려치기가 아니라 휘두르기, E3 ②).

#### [16차] 2.2 쥔 자세·무기 지운 공격

| # | 묶음 | 무엇 | 입력 ① | 장수 | 비율 |
|---|---|---|---|---|---|
| A1 | `player_summer_grip1_idle` | 하복 한 손 쥠 (방망이·파이프·경찰봉·몽둥이) 대기 | `input/player_summer_bat_idle_input.png` | 24 | 16:9 |
| A2 | `player_summer_grip1_walk` | 하복 한 손 쥠 (방망이·파이프·경찰봉·몽둥이) 걷기 | `input/player_summer_bat_walk_input.png` | 16 | 5:4 |
| A3 | `player_summer_grip1_run` | 하복 한 손 쥠 (방망이·파이프·경찰봉·몽둥이) 달리기 | `input/player_summer_bat_run_input.png` | 16 | 5:4 |
| A4 | `player_summer_grip1_crouch` | 하복 한 손 쥠 (방망이·파이프·경찰봉·몽둥이) 웅크려 걷기 | `input/player_summer_bat_crouch_input.png` | 16 | 5:4 |
| A5 | `player_summer_grip1_hurt` | 하복 한 손 쥠 (방망이·파이프·경찰봉·몽둥이) 다침 | `input/player_summer_bat_hurt_input.png` | 24 | 16:9 |
| A6 | `player_summer_grip1_exhausted` | 하복 한 손 쥠 (방망이·파이프·경찰봉·몽둥이) 지침 | `input/player_summer_bat_exhausted_input.png` | 24 | 16:9 |
| A7 | `player_summer_grip2_idle` | 하복 긴 막대 쥠 (대걸레) 대기 | `input/player_summer_mop_idle_input.png` | 24 | 16:9 |
| A8 | `player_summer_grip2_walk` | 하복 긴 막대 쥠 (대걸레) 걷기 | `input/player_summer_mop_walk_input.png` | 16 | 5:4 |
| A9 | `player_summer_grip2_run` | 하복 긴 막대 쥠 (대걸레) 달리기 | `input/player_summer_mop_run_input.png` | 16 | 5:4 |
| A10 | `player_summer_grip2_crouch` | 하복 긴 막대 쥠 (대걸레) 웅크려 걷기 | `input/player_summer_mop_crouch_input.png` | 16 | 5:4 |
| A11 | `player_summer_grip2_hurt` | 하복 긴 막대 쥠 (대걸레) 다침 | `input/player_summer_mop_hurt_input.png` | 24 | 16:9 |
| A12 | `player_summer_grip2_exhausted` | 하복 긴 막대 쥠 (대걸레) 지침 | `input/player_summer_mop_exhausted_input.png` | 24 | 16:9 |
| A13 | `player_summer_swing_attack` | 하복 휘두르기 (방망이·경찰봉·몽둥이 3종) — 무기 지움 | `input/player_summer_bat_attack_input.png` | 24 | 16:9 |
| A14 | `player_summer_smash_attack` | 하복 내려치기 (쇠파이프) — 무기 지움 | `input/player_summer_pipe_attack_input.png` | 24 | 16:9 |

받은 뒤 내가 하는 것: 무기 그림에서 손잡이 자리를 재고, 하복 무기 그림(지금 게임 그림)에서 프레임마다 손 위치·무기 각도·앞뒤를 자동으로 재어 겹치기 표를 만든다. 쥔 자세 + 무기 그림을 지금 하복 그림과 탐험 화면에서 나란히 보여 드린다. 괜찮으면 C 단계로 간다.

### [16차] 3. 옷 5벌

입력 ① = 하복 시트(B) 또는 A에서 받은 시트(C), 입력 ② = `ref/outfit_{옷}.png`. 옷 문구는 프롬프트 파일에 채워 두었다.

| 옷 | 문구 |
|---|---|
| `winter` 겨울 교복 | `the winter uniform: a long brown duffle coat over the navy uniform, dark tights and dark sneakers` |
| `padding` 패딩 점퍼 | `a puffy olive-green padded jacket over her uniform, dark trousers and sneakers` |
| `guard` 보호대·조끼 | `a red and black sports protective vest with elbow and knee guards over a dark tracksuit` |
| `riot` 진압복 | `an oversized black riot-police style padded suit, dark gloves, no helmet, her own black hair visible` |
| `uniform` 기본 교복(예비) | `a navy school blazer, knee-length navy pleated skirt, dark tights and sneakers` |

#### [16차] 3.1 겨울 교복 `winter` (25시트)

| # | 단계 | 묶음 | 무엇 | 입력 ① | 장수 | 비율 |
|---|---|---|---|---|---|---|
| 1 | B | `player_winter_none_idle` | 겨울 교복 맨손 대기 | `input/player_summer_none_idle_input.png` | 24 | 16:9 |
| 2 | B | `player_winter_none_walk` | 겨울 교복 맨손 걷기 | `input/player_summer_none_walk_input.png` | 16 | 5:4 |
| 3 | B | `player_winter_none_run` | 겨울 교복 맨손 달리기 | `input/player_summer_none_run_input.png` | 16 | 5:4 |
| 4 | B | `player_winter_none_crouch` | 겨울 교복 맨손 웅크려 걷기 | `input/player_summer_none_crouch_input.png` | 16 | 5:4 |
| 5 | B | `player_winter_none_hurt` | 겨울 교복 맨손 다침 | `input/player_summer_none_hurt_input.png` | 24 | 16:9 |
| 6 | B | `player_winter_none_exhausted` | 겨울 교복 맨손 지침 | `input/player_summer_none_exhausted_input.png` | 24 | 16:9 |
| 7 | B | `player_winter_none_shove` | 겨울 교복 맨손 밀치기 | `input/player_summer_none_shove_input.png` | 24 | 16:9 |
| 8 | B | `player_winter_none_search` | 겨울 교복 맨손 수색 | `input/player_summer_none_search_input.png` | 12 | 16:9 |
| 9 | B | `player_winter_none_hide` | 겨울 교복 맨손 숨기 | `input/player_summer_none_hide_input.png` | 24 | 16:9 |
| 10 | B | `player_winter_none_doze` | 겨울 교복 맨손 잠듦 | `input/player_summer_none_doze_input.png` | 24 | 16:9 |
| 11 | C | `player_winter_grip1_idle` | 겨울 교복 한 손 쥠 (방망이·파이프·경찰봉·몽둥이) 대기 | A의 `player_summer_grip1_idle_sheet.png` | 24 | 16:9 |
| 12 | C | `player_winter_grip1_walk` | 겨울 교복 한 손 쥠 (방망이·파이프·경찰봉·몽둥이) 걷기 | A의 `player_summer_grip1_walk_sheet.png` | 16 | 5:4 |
| 13 | C | `player_winter_grip1_run` | 겨울 교복 한 손 쥠 (방망이·파이프·경찰봉·몽둥이) 달리기 | A의 `player_summer_grip1_run_sheet.png` | 16 | 5:4 |
| 14 | C | `player_winter_grip1_crouch` | 겨울 교복 한 손 쥠 (방망이·파이프·경찰봉·몽둥이) 웅크려 걷기 | A의 `player_summer_grip1_crouch_sheet.png` | 16 | 5:4 |
| 15 | C | `player_winter_grip1_hurt` | 겨울 교복 한 손 쥠 (방망이·파이프·경찰봉·몽둥이) 다침 | A의 `player_summer_grip1_hurt_sheet.png` | 24 | 16:9 |
| 16 | C | `player_winter_grip1_exhausted` | 겨울 교복 한 손 쥠 (방망이·파이프·경찰봉·몽둥이) 지침 | A의 `player_summer_grip1_exhausted_sheet.png` | 24 | 16:9 |
| 17 | C | `player_winter_grip2_idle` | 겨울 교복 긴 막대 쥠 (대걸레) 대기 | A의 `player_summer_grip2_idle_sheet.png` | 24 | 16:9 |
| 18 | C | `player_winter_grip2_walk` | 겨울 교복 긴 막대 쥠 (대걸레) 걷기 | A의 `player_summer_grip2_walk_sheet.png` | 16 | 5:4 |
| 19 | C | `player_winter_grip2_run` | 겨울 교복 긴 막대 쥠 (대걸레) 달리기 | A의 `player_summer_grip2_run_sheet.png` | 16 | 5:4 |
| 20 | C | `player_winter_grip2_crouch` | 겨울 교복 긴 막대 쥠 (대걸레) 웅크려 걷기 | A의 `player_summer_grip2_crouch_sheet.png` | 16 | 5:4 |
| 21 | C | `player_winter_grip2_hurt` | 겨울 교복 긴 막대 쥠 (대걸레) 다침 | A의 `player_summer_grip2_hurt_sheet.png` | 24 | 16:9 |
| 22 | C | `player_winter_grip2_exhausted` | 겨울 교복 긴 막대 쥠 (대걸레) 지침 | A의 `player_summer_grip2_exhausted_sheet.png` | 24 | 16:9 |
| 23 | C | `player_winter_swing_attack` | 겨울 교복 휘두르기 (방망이·경찰봉·몽둥이 3종) — 무기 없이 | A의 `player_summer_swing_attack_sheet.png` | 24 | 16:9 |
| 24 | C | `player_winter_smash_attack` | 겨울 교복 내려치기 (쇠파이프) — 무기 없이 | A의 `player_summer_smash_attack_sheet.png` | 24 | 16:9 |
| 25 | B | `player_winter_mop_attack` | 겨울 교복 찌르기 (대걸레, 무기째) | `input/player_summer_mop_attack_input.png` | 24 | 16:9 |

#### [16차] 3.2 패딩 점퍼 `padding` (25시트)

| # | 단계 | 묶음 | 무엇 | 입력 ① | 장수 | 비율 |
|---|---|---|---|---|---|---|
| 1 | B | `player_padding_none_idle` | 패딩 점퍼 맨손 대기 | `input/player_summer_none_idle_input.png` | 24 | 16:9 |
| 2 | B | `player_padding_none_walk` | 패딩 점퍼 맨손 걷기 | `input/player_summer_none_walk_input.png` | 16 | 5:4 |
| 3 | B | `player_padding_none_run` | 패딩 점퍼 맨손 달리기 | `input/player_summer_none_run_input.png` | 16 | 5:4 |
| 4 | B | `player_padding_none_crouch` | 패딩 점퍼 맨손 웅크려 걷기 | `input/player_summer_none_crouch_input.png` | 16 | 5:4 |
| 5 | B | `player_padding_none_hurt` | 패딩 점퍼 맨손 다침 | `input/player_summer_none_hurt_input.png` | 24 | 16:9 |
| 6 | B | `player_padding_none_exhausted` | 패딩 점퍼 맨손 지침 | `input/player_summer_none_exhausted_input.png` | 24 | 16:9 |
| 7 | B | `player_padding_none_shove` | 패딩 점퍼 맨손 밀치기 | `input/player_summer_none_shove_input.png` | 24 | 16:9 |
| 8 | B | `player_padding_none_search` | 패딩 점퍼 맨손 수색 | `input/player_summer_none_search_input.png` | 12 | 16:9 |
| 9 | B | `player_padding_none_hide` | 패딩 점퍼 맨손 숨기 | `input/player_summer_none_hide_input.png` | 24 | 16:9 |
| 10 | B | `player_padding_none_doze` | 패딩 점퍼 맨손 잠듦 | `input/player_summer_none_doze_input.png` | 24 | 16:9 |
| 11 | C | `player_padding_grip1_idle` | 패딩 점퍼 한 손 쥠 (방망이·파이프·경찰봉·몽둥이) 대기 | A의 `player_summer_grip1_idle_sheet.png` | 24 | 16:9 |
| 12 | C | `player_padding_grip1_walk` | 패딩 점퍼 한 손 쥠 (방망이·파이프·경찰봉·몽둥이) 걷기 | A의 `player_summer_grip1_walk_sheet.png` | 16 | 5:4 |
| 13 | C | `player_padding_grip1_run` | 패딩 점퍼 한 손 쥠 (방망이·파이프·경찰봉·몽둥이) 달리기 | A의 `player_summer_grip1_run_sheet.png` | 16 | 5:4 |
| 14 | C | `player_padding_grip1_crouch` | 패딩 점퍼 한 손 쥠 (방망이·파이프·경찰봉·몽둥이) 웅크려 걷기 | A의 `player_summer_grip1_crouch_sheet.png` | 16 | 5:4 |
| 15 | C | `player_padding_grip1_hurt` | 패딩 점퍼 한 손 쥠 (방망이·파이프·경찰봉·몽둥이) 다침 | A의 `player_summer_grip1_hurt_sheet.png` | 24 | 16:9 |
| 16 | C | `player_padding_grip1_exhausted` | 패딩 점퍼 한 손 쥠 (방망이·파이프·경찰봉·몽둥이) 지침 | A의 `player_summer_grip1_exhausted_sheet.png` | 24 | 16:9 |
| 17 | C | `player_padding_grip2_idle` | 패딩 점퍼 긴 막대 쥠 (대걸레) 대기 | A의 `player_summer_grip2_idle_sheet.png` | 24 | 16:9 |
| 18 | C | `player_padding_grip2_walk` | 패딩 점퍼 긴 막대 쥠 (대걸레) 걷기 | A의 `player_summer_grip2_walk_sheet.png` | 16 | 5:4 |
| 19 | C | `player_padding_grip2_run` | 패딩 점퍼 긴 막대 쥠 (대걸레) 달리기 | A의 `player_summer_grip2_run_sheet.png` | 16 | 5:4 |
| 20 | C | `player_padding_grip2_crouch` | 패딩 점퍼 긴 막대 쥠 (대걸레) 웅크려 걷기 | A의 `player_summer_grip2_crouch_sheet.png` | 16 | 5:4 |
| 21 | C | `player_padding_grip2_hurt` | 패딩 점퍼 긴 막대 쥠 (대걸레) 다침 | A의 `player_summer_grip2_hurt_sheet.png` | 24 | 16:9 |
| 22 | C | `player_padding_grip2_exhausted` | 패딩 점퍼 긴 막대 쥠 (대걸레) 지침 | A의 `player_summer_grip2_exhausted_sheet.png` | 24 | 16:9 |
| 23 | C | `player_padding_swing_attack` | 패딩 점퍼 휘두르기 (방망이·경찰봉·몽둥이 3종) — 무기 없이 | A의 `player_summer_swing_attack_sheet.png` | 24 | 16:9 |
| 24 | C | `player_padding_smash_attack` | 패딩 점퍼 내려치기 (쇠파이프) — 무기 없이 | A의 `player_summer_smash_attack_sheet.png` | 24 | 16:9 |
| 25 | B | `player_padding_mop_attack` | 패딩 점퍼 찌르기 (대걸레, 무기째) | `input/player_summer_mop_attack_input.png` | 24 | 16:9 |

#### [16차] 3.3 보호대·조끼 `guard` (25시트)

| # | 단계 | 묶음 | 무엇 | 입력 ① | 장수 | 비율 |
|---|---|---|---|---|---|---|
| 1 | B | `player_guard_none_idle` | 보호대·조끼 맨손 대기 | `input/player_summer_none_idle_input.png` | 24 | 16:9 |
| 2 | B | `player_guard_none_walk` | 보호대·조끼 맨손 걷기 | `input/player_summer_none_walk_input.png` | 16 | 5:4 |
| 3 | B | `player_guard_none_run` | 보호대·조끼 맨손 달리기 | `input/player_summer_none_run_input.png` | 16 | 5:4 |
| 4 | B | `player_guard_none_crouch` | 보호대·조끼 맨손 웅크려 걷기 | `input/player_summer_none_crouch_input.png` | 16 | 5:4 |
| 5 | B | `player_guard_none_hurt` | 보호대·조끼 맨손 다침 | `input/player_summer_none_hurt_input.png` | 24 | 16:9 |
| 6 | B | `player_guard_none_exhausted` | 보호대·조끼 맨손 지침 | `input/player_summer_none_exhausted_input.png` | 24 | 16:9 |
| 7 | B | `player_guard_none_shove` | 보호대·조끼 맨손 밀치기 | `input/player_summer_none_shove_input.png` | 24 | 16:9 |
| 8 | B | `player_guard_none_search` | 보호대·조끼 맨손 수색 | `input/player_summer_none_search_input.png` | 12 | 16:9 |
| 9 | B | `player_guard_none_hide` | 보호대·조끼 맨손 숨기 | `input/player_summer_none_hide_input.png` | 24 | 16:9 |
| 10 | B | `player_guard_none_doze` | 보호대·조끼 맨손 잠듦 | `input/player_summer_none_doze_input.png` | 24 | 16:9 |
| 11 | C | `player_guard_grip1_idle` | 보호대·조끼 한 손 쥠 (방망이·파이프·경찰봉·몽둥이) 대기 | A의 `player_summer_grip1_idle_sheet.png` | 24 | 16:9 |
| 12 | C | `player_guard_grip1_walk` | 보호대·조끼 한 손 쥠 (방망이·파이프·경찰봉·몽둥이) 걷기 | A의 `player_summer_grip1_walk_sheet.png` | 16 | 5:4 |
| 13 | C | `player_guard_grip1_run` | 보호대·조끼 한 손 쥠 (방망이·파이프·경찰봉·몽둥이) 달리기 | A의 `player_summer_grip1_run_sheet.png` | 16 | 5:4 |
| 14 | C | `player_guard_grip1_crouch` | 보호대·조끼 한 손 쥠 (방망이·파이프·경찰봉·몽둥이) 웅크려 걷기 | A의 `player_summer_grip1_crouch_sheet.png` | 16 | 5:4 |
| 15 | C | `player_guard_grip1_hurt` | 보호대·조끼 한 손 쥠 (방망이·파이프·경찰봉·몽둥이) 다침 | A의 `player_summer_grip1_hurt_sheet.png` | 24 | 16:9 |
| 16 | C | `player_guard_grip1_exhausted` | 보호대·조끼 한 손 쥠 (방망이·파이프·경찰봉·몽둥이) 지침 | A의 `player_summer_grip1_exhausted_sheet.png` | 24 | 16:9 |
| 17 | C | `player_guard_grip2_idle` | 보호대·조끼 긴 막대 쥠 (대걸레) 대기 | A의 `player_summer_grip2_idle_sheet.png` | 24 | 16:9 |
| 18 | C | `player_guard_grip2_walk` | 보호대·조끼 긴 막대 쥠 (대걸레) 걷기 | A의 `player_summer_grip2_walk_sheet.png` | 16 | 5:4 |
| 19 | C | `player_guard_grip2_run` | 보호대·조끼 긴 막대 쥠 (대걸레) 달리기 | A의 `player_summer_grip2_run_sheet.png` | 16 | 5:4 |
| 20 | C | `player_guard_grip2_crouch` | 보호대·조끼 긴 막대 쥠 (대걸레) 웅크려 걷기 | A의 `player_summer_grip2_crouch_sheet.png` | 16 | 5:4 |
| 21 | C | `player_guard_grip2_hurt` | 보호대·조끼 긴 막대 쥠 (대걸레) 다침 | A의 `player_summer_grip2_hurt_sheet.png` | 24 | 16:9 |
| 22 | C | `player_guard_grip2_exhausted` | 보호대·조끼 긴 막대 쥠 (대걸레) 지침 | A의 `player_summer_grip2_exhausted_sheet.png` | 24 | 16:9 |
| 23 | C | `player_guard_swing_attack` | 보호대·조끼 휘두르기 (방망이·경찰봉·몽둥이 3종) — 무기 없이 | A의 `player_summer_swing_attack_sheet.png` | 24 | 16:9 |
| 24 | C | `player_guard_smash_attack` | 보호대·조끼 내려치기 (쇠파이프) — 무기 없이 | A의 `player_summer_smash_attack_sheet.png` | 24 | 16:9 |
| 25 | B | `player_guard_mop_attack` | 보호대·조끼 찌르기 (대걸레, 무기째) | `input/player_summer_mop_attack_input.png` | 24 | 16:9 |

#### [16차] 3.4 진압복 `riot` (25시트)

| # | 단계 | 묶음 | 무엇 | 입력 ① | 장수 | 비율 |
|---|---|---|---|---|---|---|
| 1 | B | `player_riot_none_idle` | 진압복 맨손 대기 | `input/player_summer_none_idle_input.png` | 24 | 16:9 |
| 2 | B | `player_riot_none_walk` | 진압복 맨손 걷기 | `input/player_summer_none_walk_input.png` | 16 | 5:4 |
| 3 | B | `player_riot_none_run` | 진압복 맨손 달리기 | `input/player_summer_none_run_input.png` | 16 | 5:4 |
| 4 | B | `player_riot_none_crouch` | 진압복 맨손 웅크려 걷기 | `input/player_summer_none_crouch_input.png` | 16 | 5:4 |
| 5 | B | `player_riot_none_hurt` | 진압복 맨손 다침 | `input/player_summer_none_hurt_input.png` | 24 | 16:9 |
| 6 | B | `player_riot_none_exhausted` | 진압복 맨손 지침 | `input/player_summer_none_exhausted_input.png` | 24 | 16:9 |
| 7 | B | `player_riot_none_shove` | 진압복 맨손 밀치기 | `input/player_summer_none_shove_input.png` | 24 | 16:9 |
| 8 | B | `player_riot_none_search` | 진압복 맨손 수색 | `input/player_summer_none_search_input.png` | 12 | 16:9 |
| 9 | B | `player_riot_none_hide` | 진압복 맨손 숨기 | `input/player_summer_none_hide_input.png` | 24 | 16:9 |
| 10 | B | `player_riot_none_doze` | 진압복 맨손 잠듦 | `input/player_summer_none_doze_input.png` | 24 | 16:9 |
| 11 | C | `player_riot_grip1_idle` | 진압복 한 손 쥠 (방망이·파이프·경찰봉·몽둥이) 대기 | A의 `player_summer_grip1_idle_sheet.png` | 24 | 16:9 |
| 12 | C | `player_riot_grip1_walk` | 진압복 한 손 쥠 (방망이·파이프·경찰봉·몽둥이) 걷기 | A의 `player_summer_grip1_walk_sheet.png` | 16 | 5:4 |
| 13 | C | `player_riot_grip1_run` | 진압복 한 손 쥠 (방망이·파이프·경찰봉·몽둥이) 달리기 | A의 `player_summer_grip1_run_sheet.png` | 16 | 5:4 |
| 14 | C | `player_riot_grip1_crouch` | 진압복 한 손 쥠 (방망이·파이프·경찰봉·몽둥이) 웅크려 걷기 | A의 `player_summer_grip1_crouch_sheet.png` | 16 | 5:4 |
| 15 | C | `player_riot_grip1_hurt` | 진압복 한 손 쥠 (방망이·파이프·경찰봉·몽둥이) 다침 | A의 `player_summer_grip1_hurt_sheet.png` | 24 | 16:9 |
| 16 | C | `player_riot_grip1_exhausted` | 진압복 한 손 쥠 (방망이·파이프·경찰봉·몽둥이) 지침 | A의 `player_summer_grip1_exhausted_sheet.png` | 24 | 16:9 |
| 17 | C | `player_riot_grip2_idle` | 진압복 긴 막대 쥠 (대걸레) 대기 | A의 `player_summer_grip2_idle_sheet.png` | 24 | 16:9 |
| 18 | C | `player_riot_grip2_walk` | 진압복 긴 막대 쥠 (대걸레) 걷기 | A의 `player_summer_grip2_walk_sheet.png` | 16 | 5:4 |
| 19 | C | `player_riot_grip2_run` | 진압복 긴 막대 쥠 (대걸레) 달리기 | A의 `player_summer_grip2_run_sheet.png` | 16 | 5:4 |
| 20 | C | `player_riot_grip2_crouch` | 진압복 긴 막대 쥠 (대걸레) 웅크려 걷기 | A의 `player_summer_grip2_crouch_sheet.png` | 16 | 5:4 |
| 21 | C | `player_riot_grip2_hurt` | 진압복 긴 막대 쥠 (대걸레) 다침 | A의 `player_summer_grip2_hurt_sheet.png` | 24 | 16:9 |
| 22 | C | `player_riot_grip2_exhausted` | 진압복 긴 막대 쥠 (대걸레) 지침 | A의 `player_summer_grip2_exhausted_sheet.png` | 24 | 16:9 |
| 23 | C | `player_riot_swing_attack` | 진압복 휘두르기 (방망이·경찰봉·몽둥이 3종) — 무기 없이 | A의 `player_summer_swing_attack_sheet.png` | 24 | 16:9 |
| 24 | C | `player_riot_smash_attack` | 진압복 내려치기 (쇠파이프) — 무기 없이 | A의 `player_summer_smash_attack_sheet.png` | 24 | 16:9 |
| 25 | B | `player_riot_mop_attack` | 진압복 찌르기 (대걸레, 무기째) | `input/player_summer_mop_attack_input.png` | 24 | 16:9 |

#### [16차] 3.5 기본 교복(예비) `uniform` (25시트)

| # | 단계 | 묶음 | 무엇 | 입력 ① | 장수 | 비율 |
|---|---|---|---|---|---|---|
| 1 | B | `player_uniform_none_idle` | 기본 교복(예비) 맨손 대기 | `input/player_summer_none_idle_input.png` | 24 | 16:9 |
| 2 | B | `player_uniform_none_walk` | 기본 교복(예비) 맨손 걷기 | `input/player_summer_none_walk_input.png` | 16 | 5:4 |
| 3 | B | `player_uniform_none_run` | 기본 교복(예비) 맨손 달리기 | `input/player_summer_none_run_input.png` | 16 | 5:4 |
| 4 | B | `player_uniform_none_crouch` | 기본 교복(예비) 맨손 웅크려 걷기 | `input/player_summer_none_crouch_input.png` | 16 | 5:4 |
| 5 | B | `player_uniform_none_hurt` | 기본 교복(예비) 맨손 다침 | `input/player_summer_none_hurt_input.png` | 24 | 16:9 |
| 6 | B | `player_uniform_none_exhausted` | 기본 교복(예비) 맨손 지침 | `input/player_summer_none_exhausted_input.png` | 24 | 16:9 |
| 7 | B | `player_uniform_none_shove` | 기본 교복(예비) 맨손 밀치기 | `input/player_summer_none_shove_input.png` | 24 | 16:9 |
| 8 | B | `player_uniform_none_search` | 기본 교복(예비) 맨손 수색 | `input/player_summer_none_search_input.png` | 12 | 16:9 |
| 9 | B | `player_uniform_none_hide` | 기본 교복(예비) 맨손 숨기 | `input/player_summer_none_hide_input.png` | 24 | 16:9 |
| 10 | B | `player_uniform_none_doze` | 기본 교복(예비) 맨손 잠듦 | `input/player_summer_none_doze_input.png` | 24 | 16:9 |
| 11 | C | `player_uniform_grip1_idle` | 기본 교복(예비) 한 손 쥠 (방망이·파이프·경찰봉·몽둥이) 대기 | A의 `player_summer_grip1_idle_sheet.png` | 24 | 16:9 |
| 12 | C | `player_uniform_grip1_walk` | 기본 교복(예비) 한 손 쥠 (방망이·파이프·경찰봉·몽둥이) 걷기 | A의 `player_summer_grip1_walk_sheet.png` | 16 | 5:4 |
| 13 | C | `player_uniform_grip1_run` | 기본 교복(예비) 한 손 쥠 (방망이·파이프·경찰봉·몽둥이) 달리기 | A의 `player_summer_grip1_run_sheet.png` | 16 | 5:4 |
| 14 | C | `player_uniform_grip1_crouch` | 기본 교복(예비) 한 손 쥠 (방망이·파이프·경찰봉·몽둥이) 웅크려 걷기 | A의 `player_summer_grip1_crouch_sheet.png` | 16 | 5:4 |
| 15 | C | `player_uniform_grip1_hurt` | 기본 교복(예비) 한 손 쥠 (방망이·파이프·경찰봉·몽둥이) 다침 | A의 `player_summer_grip1_hurt_sheet.png` | 24 | 16:9 |
| 16 | C | `player_uniform_grip1_exhausted` | 기본 교복(예비) 한 손 쥠 (방망이·파이프·경찰봉·몽둥이) 지침 | A의 `player_summer_grip1_exhausted_sheet.png` | 24 | 16:9 |
| 17 | C | `player_uniform_grip2_idle` | 기본 교복(예비) 긴 막대 쥠 (대걸레) 대기 | A의 `player_summer_grip2_idle_sheet.png` | 24 | 16:9 |
| 18 | C | `player_uniform_grip2_walk` | 기본 교복(예비) 긴 막대 쥠 (대걸레) 걷기 | A의 `player_summer_grip2_walk_sheet.png` | 16 | 5:4 |
| 19 | C | `player_uniform_grip2_run` | 기본 교복(예비) 긴 막대 쥠 (대걸레) 달리기 | A의 `player_summer_grip2_run_sheet.png` | 16 | 5:4 |
| 20 | C | `player_uniform_grip2_crouch` | 기본 교복(예비) 긴 막대 쥠 (대걸레) 웅크려 걷기 | A의 `player_summer_grip2_crouch_sheet.png` | 16 | 5:4 |
| 21 | C | `player_uniform_grip2_hurt` | 기본 교복(예비) 긴 막대 쥠 (대걸레) 다침 | A의 `player_summer_grip2_hurt_sheet.png` | 24 | 16:9 |
| 22 | C | `player_uniform_grip2_exhausted` | 기본 교복(예비) 긴 막대 쥠 (대걸레) 지침 | A의 `player_summer_grip2_exhausted_sheet.png` | 24 | 16:9 |
| 23 | C | `player_uniform_swing_attack` | 기본 교복(예비) 휘두르기 (방망이·경찰봉·몽둥이 3종) — 무기 없이 | A의 `player_summer_swing_attack_sheet.png` | 24 | 16:9 |
| 24 | C | `player_uniform_smash_attack` | 기본 교복(예비) 내려치기 (쇠파이프) — 무기 없이 | A의 `player_summer_smash_attack_sheet.png` | 24 | 16:9 |
| 25 | B | `player_uniform_mop_attack` | 기본 교복(예비) 찌르기 (대걸레, 무기째) | `input/player_summer_mop_attack_input.png` | 24 | 16:9 |

### [16차] 4. 받는 차례

1. **A 시범** — 무기 7장 → 하복 쥔 자세 12시트 → 무기 지운 공격 2시트. 다 받으면 알려 준다. 나는 겹치기 코드와 비교판을 만든다.
2. **B** — 옷마다 맨손 10동작 + 대걸레 찌르기. A와 상관없으니 먼저 해도 된다. 차례는 겨울 → 패딩 → 보호대 → 진압복 → 동복.
3. **C** — A 시범을 "괜찮다"고 정한 뒤, 옷마다 쥔 자세 12시트 + 무기 지운 공격 2시트.

### [16차] 5. 받은 뒤 (내가 할 일)

- 넣기 도구는 PixelLab 하복과 같은 규칙으로 만든다: 시트를 칸으로 나눠 192 × 156(PPU 72, `sprite_meta.json` 그림별 `Ppu`)으로 맞추고, 발을 하복 바닥 줄에, 잔 점·떨어진 덩어리를 지운다. 하복과 같은 칸 배치라 칸마다 하복 프레임과 겹쳐 자리를 맞춘다.
- 무기 겹치기: 무기 층을 가방처럼(`player_anchors.json` 프레임마다 손 X·Y·각도·앞뒤) 둔다. 몸 그림 이름은 `player_{옷}_grip1_*`·`grip2_*`·`swing_attack`·`smash_attack`, 무기는 `weapon_{토큰}`.
- 옛 그림은 `code_temp/apogirl/backup_pl24/`로 옮기고, 보호구 색 덧칠(`armor_recolor.py install`)을 다시 돌린다(잡지·매트·철판은 보호대·패딩 그림에서 만든다).
- 하복도 몽둥이를 쓰려면 겹치기가 필요하다. 하복은 A의 쥔 자세로 몽둥이만 겹치고, 지금 있는 방망이·파이프·경찰봉·대걸레 그림은 그대로 둔다.

### [16차] 6. 안전 (마스터 프롬프트 13장)

- 모든 프롬프트 끝에 붙였다: 피·상처 없음, 노출·선정적 자세 없음, 글자·상표 없음.
- 진압복은 경찰 표식·글자 없이 검은 패딩 옷으로만. 헬멧 없이 얼굴이 보이게.

### [16차] 7. 소리: 잠든 좀비 다시 받기

지금 잠든 좀비 소리는 코 고는 소리처럼 들린다(1차 문구가 `many slow overlapping breaths`, 숨소리였다). **낮게 목 안에서 그르렁거리는 소리**로 바꾼다. 조용하지만 무섭게 — 가까이 가면 들리고, 깨우지 않게 살금살금 지나가야 한다는 느낌이 나야 한다.

| 파일 | 어디서 | 규격 | 프롬프트 |
|---|---|---|---|
| `sfx_z_dormant_crowd.wav` | 잠든 좀비 (가까이 있을 때 도는 환경음) | 6초, 이음매 없이 반복, 모노 | `prompts/sfx_z_dormant_crowd.txt` |

- 모델: Seed Audio 1.0 (`seed_audio`, 힉스필드 기본 소리 모델). 후보를 2~3개 받아 들어 보고 고른다.
- 게임에서는 잠든 좀비가 주인공 14칸 안에 있을 때 환경음으로 반복된다(`ExpeditionDirector.UpdateSounds`, 반복 이름 `crowd`). 코드는 그대로다.
- 저장: `ArtInbox/sound16/sfx_z_dormant_crowd.wav` (mp3·ogg로 와도 된다). 내가 이음매를 맞추고(끝과 처음을 겹쳐 이어 붙임) 크기를 지금 소리와 같게 맞춰 `Resources/Audio/Sfx/sfx_z_dormant_crowd.wav`를 바꾼다. 옛 소리는 `code_temp/apogirl/backup_sound16/`로 옮긴다.
- 마음에 안 들면 짧은 판으로 다시 받는다.

**`sfx_z_dormant_crowd`**

```
Sound effect for a 2D zombie survival game: several infected people asleep on their feet in a dark school corridor, heard from a few meters away. A low, slow, guttural growl in the throat, deep and rumbling like a large animal breathing in its sleep: long wet rattling exhales, a faint gravelly purr under each breath, the growls overlapping and rising and falling unevenly. Not snoring: no nasal snore, no whistling through the nose, no snorting, no human sleep sounds, no comedy, no words, no screams, no music. Very quiet and tense, close to silence between breaths, dark low frequencies, slight room reverb. About 6 seconds, mono, seamlessly loopable: the end must flow back into the start with no click and no gap.
```

짧은 판:

```
Low, quiet zombie growling while asleep: deep guttural throat rumble, slow menacing breaths with a rattling growl on each exhale, several sleepers overlapping, dark corridor reverb, never snoring, no nasal sounds, no voices, no music, 6 seconds, seamless loop.
```

## 14. 새로 더하는 소리 1개 — 독감 기침 (P2)

탐험 중 독감 기침(`ExpeditionDirector`가 `Sfx/sfx_cough`를 부른다)은 코드가 기다리는데 프롬프트가 든 문서가 없었다. `seed_audio`, 받는 곳 `ArtInbox/sfx/` → `Resources/Audio/Sfx/sfx_cough.wav`.

| 우선 | 파일 | 길이 | 프롬프트 |
|---|---|---|---|
| P2 | `sfx_cough.wav` | 1.2s | `a teenage girl coughing twice into her sleeve, muffled and dry, trying to stay quiet, close, not gross, no music, no voice` + [F-AUDIO] |

## 15. 1차 — 받은 적 없는 소리·영상 (게임에 틀 자리가 아직 없다)

> 출처: [HIGGSFIELD_ASSETS.md](HIGGSFIELD_ASSETS.md) 5·6·9.10절에서 **아직 받지 않은 줄만** 그대로 옮겼다. 배경음악·반복 환경음·영상은 트는 코드가 없다(게임 음악은 CD 8곡, 영상은 프롤로그 하나). 넣을지부터 정해야 하는 묶음이라 0절 결정 4에 적었다.

모두 `seed_audio` 기본(음악만 `sonilo_music`). 프롬프트 끝에 [F-AUDIO]를 붙인다. 효과음은 소리 하나만 담고 `no music, no voice`를 붙인다.

### 15.1 탐험 효과음 (1차 5.1)

| 우선 | 파일 | 길이 | 프롬프트 |
|---|---|---|---|
| P2 | `sfx_step_concrete.wav`, `sfx_step_metal.wav` | 0.5s | 같은 문장에서 `concrete stairs` / `metal grating` 로 바꿈 |
| P2 | `sfx_backpack_full.wav` | 0.6s | `backpack zipper straining, soft thud, no music` |
| P2 | `sfx_peek.wav` | 1s | `door cracked open a few centimeters, faint draft, no music` |
| P2 | `sfx_listen.wav` | 2s | `ear pressed against a door, muffled room tone, no music` |
| P2 | `sfx_encounter.wav` | 1.5s | `soft piano single note with a hush, discovery cue` |

### 15.2 허브·UI 효과음 (1차 5.3)

`ui_week_start`는 받았지만 거의 무음이라 다시 받을 것이다.

| 우선 | 파일 | 길이 | 프롬프트 |
|---|---|---|---|
| P1 | `ui_week_start.wav` | 1s | `school bell short chime, gentle, distant` |
| P2 | `ui_great_success.wav` | 1.2s | `bright three-note piano and soft bell, great success` |
| P2 | `ui_diary_write.wav` | 1.5s | `pencil writing quickly on paper` |
| P2 | `ui_raid_repelled.wav` | 2s | `barricade holding, heavy thuds stop, exhale of relief` |
| P2 | `ui_raid_breached.wav` | 2s | `barricade collapsing, desks crashing, no screams` |
| P2 | `ui_radio_tune.wav` | 2s | `old radio dial tuning through static` |
| P2 | `ui_radio_static.wav` | 6s, 반복 | `soft radio static hiss, loopable` |
| P2 | `ui_dj_jingle.wav` | 4s | `short warm lo-fi radio station jingle, acoustic guitar and soft hum, no lyrics` |
| P2 | `ui_rescue_heli.wav` | 8s | `rescue helicopter approaching from far to overhead, rotor thumping` |
| P2 | `ui_ending_unlock.wav` | 2s | `gentle music box arpeggio, unlock` |
| P2 | `ui_cough.wav` | 1.5s | `adult man coughing softly under a blanket, not gross` (선생님 병세) |

### [1차] 5.4 환경음 반복 (P2, 30초, 반복용)

| 파일 | 프롬프트 |
|---|---|
| `amb_hub_spring.wav` / `_summer.wav` / `_autumn.wav` / `_winter.wav` | `inside an empty school classroom, distant birds and wind` / `cicadas outside, ceiling fan creak` / `dry leaves in wind, crows far away` / `cold wind against windows, faint creak of radiator`, `loopable, no music` |
| `amb_night_hub.wav` | `school at night, crickets, faint distant moaning very far, candle flicker, loopable` |
| `amb_rain.wav` / `amb_storm.wav` | `steady rain on windows, loopable` / `typhoon wind and rain hammering windows, loopable` |
| `amb_exp_school.wav` | `empty school corridor room tone, distant dripping, loopable` |
| `amb_exp_store.wav` | `abandoned convenience store, broken fridge hum, loopable` |
| `amb_exp_pharmacy.wav` | `quiet clinic waiting room, many sleeping breaths far away, loopable` |
| `amb_exp_residential.wav` | `quiet residential alley, wind chimes, distant dog, loopable` |
| `amb_exp_subway.wav` | `underground subway station, deep low hum, distant echoes, loopable` |
| `amb_exp_mart.wav` | `large empty supermarket, flickering lights buzz, loopable` |
| `amb_exp_police.wav` | `small empty police box, radio noise faint, loopable` |
| `amb_exp_waterworks.wav` | `water treatment plant at night, rushing water and machinery, loopable` |
| `amb_exp_night.wav` | `generic night interior, very dark and still, occasional distant thud, loopable` |

### [1차] 5.5 배경음악 (`sonilo_music`, 연주곡, 가사 없음)

| 우선 | 파일 | 길이 | 프롬프트 |
|---|---|---|---|
| P1 | `bgm_title.wav` | 90s | `instrumental, slow melancholic piano and soft strings, hopeful at the end, quiet post-apocalyptic school, 70 bpm, no vocals` |
| P1 | `bgm_hub_spring.wav` | 120s, 반복 | `instrumental gentle piano with light acoustic guitar, calm daily routine, tender, 80 bpm, loopable, no vocals` |
| P2 | `bgm_hub_summer.wav` / `_autumn.wav` / `_winter.wav` | 120s | 위와 같은 구조에서 `warm, humid, lazy` / `wistful, cello added` / `sparse, music box and soft pad, cold` |
| P1 | `bgm_exp_day.wav` | 120s, 반복 | `instrumental minimal tense ambient, low pulses, sparse piano, stealth, 60 bpm, loopable, no vocals` |
| P1 | `bgm_exp_night.wav` | 120s, 반복 | `instrumental dark ambient drone, deep strings, distant percussion, dread, loopable, no vocals` |
| P1 | `bgm_chase.wav` | 60s, 반복 | `instrumental urgent percussion and staccato strings, chase, 130 bpm, loopable, no vocals` |
| P2 | `bgm_raid.wav` | 90s | `instrumental heavy drums and low brass, siege at night, determined, no vocals` |
| P2 | `bgm_teacher_theme.wav` | 120s | `instrumental warm piano solo, gentle and kind, a teacher's theme, slightly sad, no vocals` |
| P2 | `bgm_friend_theme.wav` | 90s | `instrumental bright acoustic guitar and glockenspiel, nostalgic memories of a best friend, no vocals` |
| P2 | `bgm_review.wav` | 60s | `instrumental reflective piano and strings, looking back on a season, no vocals` |
| P2 | `bgm_ending_hope.wav` | 150s | `instrumental uplifting orchestral piano, sunrise, new beginning, emotional climax, no vocals` |
| P2 | `bgm_ending_bitter.wav` | 150s | `instrumental bittersweet piano and cello, farewell, gentle, no vocals` |
| P2 | `bgm_ending_bad.wav` | 90s | `instrumental very quiet sparse piano, silence between notes, grief but tender, no vocals` |
| P3 | `bgm_ng_storage.wav` | 60s | `almost silent dark ambience, muffled sounds through a door, rain, a faintly hummed melody far away, no lyrics` |

### 15.3 라디오 목소리 (1차 5.6, `text2speech_v2`) — 받은 넷과 같은 목소리로

| 파일 | 화자 | 대사 |
|---|---|---|
| `vo_rescue_route.wav` | 구조대 | "오는 길에 인근 주택가에서 생존자 한 명을 먼저 태웁니다." |
| `vo_subway_broadcast.wav` | 지하철 안내 방송 | "승객 여러분께 알려 드립니다. 정수장 방향 열차는 운행하지 않습니다." |

### 15.4 영상 (1차 6.1·6.2)

- 가능하면 **해당 일러스트를 시작 이미지로** 넣는다(`mode: omni_reference`, `start_image`). 그림체가 유지된다.
- 길이는 5~12초, 1080p, 16:9. 대사 없는 장면이 기본이고, `generate_audio`는 끈다(소리는 5장 에셋으로 따로 깐다).
- 프롬프트 끝에 [F-ILLU]와 0.4 안전 문구를 붙인다. 움직임은 **천천히·조용히**가 기본이다.

| 파일 | 시작 이미지 | 길이 | 프롬프트 |
|---|---|---|---|
| `vid_title_loop.mp4` | `title_key.png` | 10s, 처음 = 끝 | `subtle loop: laundry gently swaying, birds crossing the sky, slow sunrise glow, the girl's hair moving in the wind, camera static` |

| 우선 | 파일 | 시작 이미지 | 길이 | 프롬프트 |
|---|---|---|---|---|
| P2 | `vid_season_summer.mp4` | `bg_classroom_summer.png` | 6s | `time-lapse feel: sunlight moves across the classroom, cicada season, curtains flutter` |
| P2 | `vid_season_autumn.mp4` | `bg_classroom_autumn.png` | 6s | `ginkgo leaves drifting past the window, golden light shifts` |
| P2 | `vid_season_winter.mp4` | `bg_classroom_winter.png` | 6s | `first snow falls outside the frosted window, breath visible` |
| P2 | `vid_raid.mp4` | `evt_act1_raid.png` | 8s | `shadows press against frosted glass, the barricade shakes, people hold it, flashlight beams, no gore` |
| P2 | `vid_reinfection.mp4` | `evt_a3_reinfection.png` | 6s | `the teacher coughs under a blanket, the nurse lowers the thermometer, the girl's hand tightens, candle flickers` |
| P2 | `vid_last_lesson.mp4` | `evt_a4_last_lesson.png` | 8s | `chalk moving on the board in the girl's hand, the teacher's lips moving softly, candlelight` |

### 15.5 예비 소리 22개 (1차 9.10)

| 파일 | 길이 | 프롬프트 |
|---|---|---|
| `sfx_pickaxe.wav` | 1s | `pickaxe striking concrete, small debris` |
| `sfx_axe_chop.wav` | 1s | `hatchet chopping firewood` |
| `sfx_bolt_cut.wav` | 1s | `bolt cutter snapping a padlock chain` |
| `sfx_can_open.wav` | 1s | `pull-tab food can opening` |
| `sfx_eat.wav` | 1.5s | `quiet eating with chopsticks from a metal bowl` |
| `sfx_drink.wav` | 1s | `drinking water from a plastic bottle` |
| `sfx_stove_light.wav` | 1.5s | `match strike then a small fire catching` |
| `amb_stove_crackle.wav` | 20s, 반복 | `wood stove crackling softly, loopable` |
| `amb_filter_drip.wav` | 10s, 반복 | `slow water drips into a glass jar, loopable` |
| `amb_tarp_rain.wav` | 20s, 반복 | `rain falling on a plastic tarp, loopable` |
| `amb_bike_generator.wav` | 10s, 반복 | `bicycle pedaling with a small generator whirring, loopable` |
| `sfx_bottle_break.wav` | 1.5s | `glass bottle thrown and shattering on concrete in the distance` |
| `sfx_alarm_clock.wav` | 3s | `old twin-bell alarm clock ringing in an empty room` |
| `sfx_firecracker.wav` | 3s | `string of firecrackers popping in the distance` |
| `sfx_cans_alarm.wav` | 1.5s | `string of tin cans rattling in a dark hallway` |
| `sfx_walkie.wav` | 1s | `walkie-talkie squelch beep` |
| `sfx_radio_crank.wav` | 2s | `hand-crank radio being wound` |
| `sfx_extinguisher.wav` | 2s | `fire extinguisher spraying a burst of powder` |
| `sfx_slingshot.wav` | 0.6s | `slingshot rubber snap and a marble whizz` |
| `sfx_sew.wav` | 2s | `needle and thread pulling through thick fabric` |
| `sfx_watering.wav` | 2s | `watering can pouring onto soil` |
| `sfx_bag_swap.wav` | 1s | `heavy backpack set down, straps rustling` |

---

# 3부. 받았지만 게임에서 쓰지 않는 것 (프롬프트 없음)

## 16. 목록

다시 받을 것이 아니라 **이미 있는 여분**이다. 새 아이콘·그림이 필요할 때 여기부터 찾는다. 이름을 json·cs·uss·uxml 본문과 대조해 "부르는 곳이 없다"로 판정했다(에디터에서 에셋에 직접 건 그림은 보지 않았다).

| 것 | 어디에 | 출처 | 왜 안 쓰나 |
|---|---|---|---|
| 이벤트 컷 `evt_cat_warn`, `evt_deep_door`, `evt_deep_oneway`, `evt_season_flood`, `evt_season_snow_block`, `evt_lost_found` | `Assets/_Project/Art/StoryUnused/Events/` | 8차 2.3·2.5·3.3, 2차 4.6 | 띄울 이벤트가 없다 |
| 엔딩 컷 `ending_seat_empty_seat`, `ending_seat_second_heli` | `Resources/Art/Story/Endings/` | 5차 1.3 | 엔딩 화면이 그림 한 장만 쓴다 — 막별 배경을 넣으면 쓸 수 있다 |
| 화면 배경 `bg_notice`, `bg_settings`, `bg_credits` | `Resources/Art/` | 2차 6.5 | M8 화면(설정·주제 안내·크레딧)을 아직 안 만들었다 — 만들면 바로 쓴다 |
| 교문 사계절 `bg_gate_{spring,summer,autumn,winter}` | `Resources/Art/` | 2차 7절 | 외출 화면이 없다 |
| 입상 든 것 `stand_item_*` 8장 | `ArtInbox/standing/` | 2차 1.7 (8차 3.4) | 입상이 전신 한 장이라 조각을 안 얹는다 |
| 고개 돌리기 `stand_turn_*` 10장, 영상 `motion_*_{walk,wave}` 10개 | `ArtInbox/standing/`·`standing_motion/` | 3차 1.3·2.1·2.2 | 쓰는 코드가 없다 |
| 윤 선생님 입상 `stand_teacher_{crutch,seated,prosthetic,ill}` | `Resources/Art/Standing/` | 2차 2절 | 선생님 입상을 세우는 화면이 없다 |
| 종이·도장 `ui_paper_{record,timetable,ledger,note_pink,envelope,tab_1~5}`, `ui_stamp_fail`, `ui_mark_{check,arrow,hatch}` | `Resources/Art/UI/` | 2차 6.1·6.2 | 부르는 곳이 없다 |
| 행동 아이콘 10장 `icon_act_{cooking,purify_water,barricade,alarm,reinforce,rain_barrel,treat_wound,night_work,night_study,radio}` | `Resources/Art/UI/` | 2차 6.3 | 그 행동이 없어졌거나 다른 그림을 쓴다 |
| `icon_teacher_stage_0~4`, `icon_fac_*` 10장, `icon_loc_*` 9장, `avatar_friend` | `Resources/Art/UI/` | 1차 4.1·4.5 | 붙일 자리를 정하지 않았다 |
| UI 프레임 17장 `ui_card_frame`, `ui_button*`, `ui_tab`, `ui_planner_paper`, `ui_diary_page`, `ui_chalkboard`, `ui_slot_*`, `ui_backpack_grid`, `ui_dialog_box`, `ui_nameplate`, `ui_gallery_locked`, `ui_cursor*`, `ui_loading` | `ArtInbox/ui/` | 1차 4.6 | UI를 종이 그림·fablable 0.1로 다시 입혀 쓸 일이 없어 보인다(버린다는 기록은 없다) |
| 예비 아이템 아이콘 약 167장 | `ArtInbox/ui/` 약 133 · `Resources/Art/UI/` 34 | 1차 9.1~9.7 | 그 아이템이 게임에 없다 — 생기면 `item_`+ID 이름으로 바로 붙는다 |
| 예비 설비 12벌 `icon_craft_*`·`hub_obj_*`, 상태 아이콘 10장 `icon_status_{wet,cold,hot,well_fed,rested,inspired,lonely,arm_hurt,leg_hurt,morale}` | `ArtInbox/ui/` 등 | 1차 9.8·9.9 | 그 설비·상태가 없다 |
| 소리 `ui_hover`, `ui_typing`, `sfx_z_wanderer_idle`·`_chase`, `sfx_z_listener_idle`, `sfx_z_watcher_idle`, `sfx_craft_hammer`·`_saw`·`_drill`, `sfx_dig_shovel` | `Resources/Audio/Sfx/` | 1차 5.2·5.3·9.10 | 코드가 부르지 않는다 |

확인하지 못한 것: 5차 `ENDING_HIDDEN_STAY`가 고친 안으로 들어왔는지(받는 곳에 2026-11-22 파일과 `old_` 사본이 있다 — 그림은 보지 않았다), 6차 `bgm_prologue_commute`가 필요한지(받은 영상에 소리가 들어 있다 — 듣지 못했다).

## 17. 받은 뒤 내가 하는 일

1부:

1. 받은 판을 원화 크기에 맞추고, 원화와 겹쳐 **바뀌면 안 되는 곳**(주인공·윤 선생님·배경)이 달라졌는지 본다. 달라진 컷은 다시 뽑을 목록으로 알린다.
2. 원화와 바탕의 차이로 사람별 겹을 오리고(더한 판은 더한 판과 원화의 차이), 둘레만 잘라 자리값과 함께 둔다. 조합별로 겹쳐 본 그림을 만들어 보여 준다.
3. 게임 쪽(그림 표의 겹 목록·대화 배경·같은 컷을 쓰는 화면)은 **설계를 먼저 보이고 승인받은 뒤** 한다.
4. 도서관 컷·새 컷 5장·빌릴 그림 6줄(6.1)은 `art_map.json`에 줄만 더하면 된다.

2부: 각 절의 원문 "받은 뒤 내가 하는 일"대로.

## 18. 체크리스트

- [ ] P0 시험: `evt_cal_chuseok_base`, `evt_cal_chuseok_add_nurse` → 겹 오리기 결과 확인 → 결정 1
- [ ] 결정 2(더하기 범위)·3(경계 컷)·4(1차 소리·영상)
- [ ] 1부 P1: 바탕 10(로컬로 만듦 2026-12-09) + 더하기 12(아직)
- [ ] 1부 P2: 바탕 29(로컬로 28 — `evt_a3_dj_research`만 남음) + 주인공 판 1(아직) + 도서관 손질 1(로컬로 만듦) + 새 컷 3(아직)
- [ ] 1부 P3: 사람 수 판 9(로컬로 만듦) + 새 컷 2(아직)
- [ ] 2부: 20차 2 · 19차 5 · 18차 27(+1, 막별 3) · 17차 1 · 잠든 좀비 소리 · 독감 기침 소리
- [ ] 2부 보류: 16차 탐험 주인공 그림 146장 (사용자가 말하면)
