# 힉스필드 에셋 23차: 게임에 없는 인물 바로잡기 · 구조 인원에 맞춘 엔딩 겹 (2026-12-23)

엔딩과 이벤트 원화의 인물을 등장인물과 하나하나 견주고, 틀린 컷을 고쳐 받았다. 프롬프트·참고 그림·작업 번호는 [higgsfield23_jobs.json](higgsfield23_jobs.json)에 있다(번호 `#` = `Index`).

- **66장을 모두 받아 검토했다.** 다시 받은 것까지 55.5크레딧, 겹을 오리는 배경 제거 33장에 33크레딧. 잔액 992.24 → 903.74.
- 완성본은 본 체크아웃의 `ArtInbox/illustrations/h23/final/`(한 장짜리·바탕 21장, `layers/` 겹과 `layers.json`, `preview/`).
- **아직 게임에 넣지 않았다.** 사람을 더하고 빼는 화면 쪽 코드도 없다(5절 설계, 승인 뒤).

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

## 5. 게임에 넣을 때

- **한 장짜리는 바로 바꿀 수 있다.** 같은 이름 jpg를 덮고, `ending_cinema.json`에서 `ENDING_RESCUE_ALONE`·`ENDING_REFLECT_DEFAULT`의 빌린 줄을 지우고, `line.lf_`를 `ENDING_RESCUE_REUNION`으로 바꾼다.
- **겹은 코드가 있어야 한다 (제안, 승인 전).**
  - 데이터: `layers.json`을 `Resources/Art/`에 두고, `ending_cinema.json`·`art_map.json`의 그림 자리에 장면 이름을 적을 수 있게 한다.
  - 누구를 얹을지: 엔딩은 `BoardingRules.Boarding`(헬기에 탄 사람), 이벤트는 합류해 있는 동료. 떠났거나 외출 중이면 뺀다.
  - 그리기: 바탕 위에 겹을 자리표대로 놓는 화면 요소 하나를 `EndingView`와 `DialogueView`가 같이 쓴다. 카메라 움직임과 겹쳐 넘기기는 묶음 전체에 건다.
  - 겹 표가 없거나 그림이 빠지면 지금처럼 한 장을 띄운다.
