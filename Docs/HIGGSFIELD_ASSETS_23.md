# 힉스필드 에셋 23차: 게임에 없는 인물 바로잡기 · 구조 인원에 맞춘 엔딩 겹 (2026-12-23)

엔딩과 이벤트 원화의 인물을 등장인물과 하나하나 견주고, 틀린 컷을 고쳐 받았다. 프롬프트·참고 그림·작업 번호는 [higgsfield23_jobs.json](higgsfield23_jobs.json)에 있다(번호 `#` = `Index`).

- **66장을 모두 받아 검토했다.** 다시 받은 것까지 55.5크레딧, 겹을 오리는 배경 제거 33장에 33크레딧. 잔액 992.24 → 903.74.
- 완성본은 본 체크아웃의 `ArtInbox/illustrations/h23/final/`(한 장짜리·바탕 21장, `layers/` 겹과 `layers.json`, `preview/`).
- **게임에 넣었다 (2026-12-23).** 한 장짜리 15컷과, 인원에 맞춰 사람을 더하고 빼는 화면까지(5절).

## 1. 무엇이 틀렸나

| 컷 | 틀린 점 | 고친 방법 |
|---|---|---|
| `ENDING_HIDDEN_CURE` (좌석 선택 구조 장면도 빌려 씀) | 셋째 사람이 모르는 남학생 | 친구로 |
| `ending_seat_teachers` | 창가 다섯이 모르는 학생 | 도현·예지·서진·친구·하린 |
| `ending_seat_friend` (친구 줄 `line.lf_*`도 빌려 씀) | 서진과 친구의 옷·머리가 다름 | 두 사람을 바로잡고, 친구 줄에는 새 컷 `ENDING_RESCUE_REUNION` |
| `ending_seat_senior` | 고양이가 삼색 | 치즈색, 한쪽 귀 끝 잘림 |
| `ENDING_HIDDEN_TRUTH`·`EDUCATOR`·`LEADER`·`LONE` | 어른이 된 서진의 머리가 다른 사람 | 검은 단발로 |
| `ending_seat_second_heli` (`ENDING_RESCUE_CROWD`가 빌려 씀) | 모두 모르는 학생 | 겹 `ending_rescue_roof` |
| `ending_seat_empty_seat` (다리 문장이 빌려 씀) | 모르는 학생 넷 | 겹 `ending_heli_cabin` |
| `ENDING_TOGETHER` | 모르는 여자, 늘 같은 인원 | 겹 `ending_together` |
| `evt_dh_helper` | 뒷모습이 서진이 아님 | 서진으로 |
| `evt_a4_dh_mother` | 자는 사람들이 모르는 학생 | 도현 혼자 |
| `evt_a3_ubc_sos` | 민규가 선배처럼 보임 | 다른 얼굴·옷으로 |
| `evt_a4_teacher_bedridden` | 뒤에 모르는 실루엣 셋 | 지움 |
| `evt_cal_new_year`·`evt_a4_night_before`·`evt_a4_finale_raid`(강철 장면도 씀) | 모르는 사람이 섞이고 인원이 고정 | 같은 이름의 겹 |

18차에서 안 받았던 `ENDING_RESCUE_ALONE`(혼자 선 옥상)과 `ENDING_REFLECT_DEFAULT`(기본 회고)도 함께 받았다. 이것으로 막별 그림 3장이 모두 채워진다(`ENDING_RESCUE_CROWD`는 겹).

합류 여부가 갈리는 다른 이벤트 컷 44장은 그려진 사람이 모두 등장인물이라 여기서 고치지 않았다. 합류하지 않은 동료가 보이는 문제는 [21차](HIGGSFIELD_ASSETS_21.md) 겹치기 목록에 있다. `ending_seat_self`의 맨다리와 양말은 사소해 그대로 뒀다.

![지금과 고친 것](look/h23_fixed.jpg)

## 2. 구조 인원에 맞춘 겹

바탕 한 장 위에 서진과 그때 있는 사람만 얹는다. 없는 사람의 자리는 비우지 않고 다음 사람이 앞자리부터 채운다.

| 장면 | 쓰는 곳 | 얹을 수 있는 사람 | 자리 |
|---|---|---|---|
| `ending_rescue_roof` | 구조의 날 (`ENDING_RESCUE_CROWD`·`ENDING_RESCUE_MORNING`) | 선생님·박 선생님·도현·예지·하린·선배·준 | 7 |
| `ending_heli_cabin` | 다리 문장 `line.bridge_left`·`line.bridge_all` | 위 일곱 + 친구 (서진은 바탕에) | 7 |
| `ending_together` | 「함께」 엔딩 | 친구·선생님·박 선생님·도현·예지·하린·선배 | 7 |
| `evt_cal_new_year` | 새해 | 선생님·박 선생님·도현·예지·하린·선배 | 6 |
| `evt_a4_night_before` | 구조 전날 밤 | 〃 | 6 |
| `evt_a4_finale_raid` | 마지막 습격 | 〃 | 6 |

![동료 1명 · 3명 · 모두](look/h23_layers.jpg)

`layers.json`: 장면마다 `Order`(앉는 차례)·`Slots`(자리의 가로 X, 발치 옮김, 크기, 앞뒤 차례)·`Layers`(겹마다 놓인 자리와 발치 기준점). `Shift`가 켜진 장면은 X가 원래 자리에서 옮길 거리이고, `Bottom`은 밑동을 맞출 높이다. 기준 크기는 1920×1080. 새해와 전날 밤에는 사람보다 앞에 놓일 컵과 보온병 `front`가 있어 늘 맨 위에 얹는다.

## 3. 겹을 만든 방법

도구는 저장소 밖 `code_temp/apogirl/tools/h23/`에 있다.

1. 같은 바탕에 한 사람씩 더한 판을 받는다(`_add_`).
2. `layers.py cut`: 바탕과의 차이로 누구인지와 그림자를 가른다.
3. 배경 제거(생성 작업 번호를 그대로 넣음)로 깨끗한 외곽을 얻고, `matte.py`가 둘을 합친다. 컵에 가려 파인 담요 밑단은 천을 이어 메운다.
4. `front.py`: 앞 소품. `layers.py mix`: 인원별 조합. `final.py`: 완성본. `board.py`: 비교판.

헬기 안 겹은 뒤에 늘 같은 의자가 있어 2번 겹을 그대로 쓴다(배경 제거를 하면 안전벨트가 빈다). 실제 화면 크기에서는 깨끗하지만, 두 배쯤 확대하면 담요 가장자리에 약간의 톱니와 천을 이은 자국이 보인다. 카메라가 가까이 가는 장면(1.14배까지)에서 한 번 더 확인한다.

## 4. 직접 손본 것과 다시 받은 것

- `ending_seat_teachers`: 옥상의 두 선생님은 원래 그림을 덮음(새 그림에서 다리가 달라짐).
- `evt_a4_teacher_bedridden`: 다리 위에 원래 담요를 덮음.
- `ENDING_RESCUE_ALONE`: 운동장에 그려진 작은 사람을 지움.
- 다시 받은 14건의 이유는 작업 목록의 `Failed`에 있다: 안전 필터 오인 6, 컵·보온병이 사람을 가림 3, 사람이 나옴·행렬까지 지워짐·서진이 너무 큼·맨발·의족이 오른쪽 각 1.

## 5. 게임에 넣은 방법 (2026-12-23)

- **한 장짜리 15컷**: 같은 이름 jpg(1920×1080)를 덮고 새 컷 3장(`ENDING_RESCUE_ALONE`·`ENDING_REFLECT_DEFAULT`·`ENDING_RESCUE_REUNION`)을 더했다. `ending_cinema.json`의 빌린 줄을 지우고 친구 줄(`line.lf_*`)은 `ENDING_RESCUE_REUNION`으로 바꿨다.
- **겹 6장면**
  - 그림: `Resources/Art/Story/Crew/{장면}.jpg`(바탕) + `Crew/{장면}/{사람}.png`(겹, 크기는 4의 배수). 그림 자리에 `Crew/{장면}`을 적으면 된다 — `art_map.json`의 이벤트 줄, `ending_cinema.json`의 `RescueScene`·`Pieces`·`Images`.
  - 자리표: `Resources/Art/crew_scenes.json` — 장면마다 누구를 기준으로 하는지(`Cast`), 자리(`Slots`, 앞자리부터 찬다), 사람(`People`, 자리를 고르는 차례), 늘 있는 겹(`Fixed` — 서진·앞 소품), 선생님이 빠지는 깃발(`TeacherAbsentFlags`).
  - 누가 서는가 (`Core/Rules/SceneCastRules`):

| `Cast` | 사람 | 장면 |
|---|---|---|
| `Base` | 선생님 + 합류한 동료 (떠남·외출·격리는 뺀다) | 새해 `new_year` · 전날 밤 `night_before` · 마지막 습격 `finale_raid` |
| `Gathered` | 구조의 날 옥상에 모인 사람 — 정원 때문에 남는 사람도 배웅하러 나와 있다 | 옥상 구조 `rescue_roof` |
| `Boarding` | 헬기에 탄 사람 | 헬기 안 `heli_cabin` · 함께 `together` |

  - 합치기: `Presentation/Art/CrewArt` + 셰이더 `Resources/Art/crew_composite.shader`가 바탕과 겹을 한 장으로 합쳐 보통 그림처럼 넘긴다. 그래서 카메라 움직임·겹쳐 넘기기·색조가 그대로 걸린다. 겹의 그림자가 옅어지지 않게 감마 값으로 섞는다. 장면마다 마지막 한 장만 들고 있는다.
  - 합칠 수 없으면 바탕 그림 한 장이 뜬다. 갤러리의 `ENDING_TOGETHER.jpg`는 모두 모인 판을 합쳐 둔 것이다.
- 옛 그림 5장(`ending_seat_second_heli`·`ending_seat_empty_seat`·`evt_cal_new_year`·`evt_a4_night_before`·`evt_a4_finale_raid`)은 `Assets/_Project/Art/StoryUnused/`로 옮겼다.
- 넣는 도구 `code_temp/apogirl/tools/h23/install.py`, 테스트 EditMode `SceneCastTests`·PlayMode `CrewArtTests`. 게임 화면: [look/h23_ingame.jpg](look/h23_ingame.jpg).
- **새 인원 장면을 더하려면**: 바탕과 겹을 `Crew/`에 넣고 `crew_scenes.json`에 한 묶음을 더한 뒤 그림 자리에 `Crew/{장면}`을 적는다. 코드는 고치지 않는다.
