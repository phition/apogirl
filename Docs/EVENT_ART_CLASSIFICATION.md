# 이벤트 그림 분류 — 원화 그대로 / 겹치기

> 2026-12-08. 이벤트 294개 전부를, 지금 쓰는 컷에 **누가 그려져 있는가**로 나눈 표다. 요청 프롬프트는 [HIGGSFIELD_ASSETS_21.md](HIGGSFIELD_ASSETS_21.md).

## 기준 (사용자 결정 2026-12-08)

- **관계 서사가 중요한 이벤트**(소풍·수학여행·개인 장면·합류·작별)는 지금처럼 배경과 인물이 함께 그려진 **원화**를 쓴다.
- **단순 이벤트**(발전기 고장·김장 같은 달력·사건)에서 합류가 갈리는 동료가 그려진 컷은 **겹치기**로 바꾼다 — 동료를 지운 바탕 그림 위에, 그때 거점에 있는 동료만 올린다.
- 합류가 갈리는 동료 = 도현·박 선생님·예지·하린·선배. 주인공과 윤 선생님은 늘 있으니 바탕에 둔다.

## 한눈에 보기

| 분류 | 뜻 | 이벤트 수 |
|---|---|---|
| 원화 유지 — 그 인물의 장면 | 그려진 동료가 그 장면의 당사자다(합류·개인 장면·동아리·작별·위기 이탈 등). 그 사람이 있어야 뜨니 어긋나지 않는다 | 67 |
| 원화 유지 — 주인공·선생님·바깥 사람만 | 주인공·윤 선생님, 또는 바깥 사람(사거리 파·마트·DJ·유랑자)만 나온다. 어긋날 일이 없다 | 100 |
| 원화 유지 — 사람 없음 | 정물·풍경·손만. 어긋날 일이 없다 | 56 |
| **겹치기** — 한 사람만 갈림 | 갈리는 동료가 한 명 — 동료를 지운 판 한 장이면 된다(있으면 원화, 없으면 지운 판) | 26 |
| **겹치기** — 여럿이 갈림 | 갈리는 동료가 둘 이상 — 지운 바탕 + 사람별 겹 | 17 |
| **겹치기** — 뒷모습 무리 | 누군지 모를 뒷모습 무리 — 사람 수에 맞춘 판 | 5 |
| 원화 유지 — 관계 서사 (어긋남 남음) | 원화를 그대로 쓴다. 그려진 동료가 없는 판에서는 어긋난다(알고 두는 것) | 13 |
| 컷 없음 | 그림 표에 줄이 없다. 빌릴 그림 또는 새 컷 | 10 |
| 합계 | | 294 |

- 겹치기 대상 이벤트는 48개, 컷으로는 44장이다(같은 그림을 두 이벤트가 쓰는 곳이 있다).
- "그려진 사람"은 컷 283장을 직접 보고 적었다. 약한 곳: 어두운 컷의 뒷모습, 옷이 평소와 다른 겨울 컷.
- 경계에 있는 줄(방송을 듣는 무리·첫눈·막 평가)은 겹치기 쪽에 넣었다. 원화로 두고 싶은 줄은 21차 문서 2절 표에서 빼면 된다.

## 겹치기 대상 (분류 D)

| 이벤트 | 컷 | 그려진 사람 | 분류 | 요청 |
|---|---|---|---|---|
| `EVT_A1_RAID_WARNING` | `evt_a1_raid_warning` | 주인공·윤 선생님·도현 | D1 | P2 · 지울 사람 도현 |
| `EVT_A2_OPENING` | `evt_a2_opening` | 주인공·윤 선생님·도현 | D1 | P2 · 지울 사람 도현 |
| `EVT_A2_CAFETERIA` | `evt_a2_cafeteria` | 주인공·윤 선생님·도현 | D1 | P2 · 지울 사람 도현 |
| `EVT_A2_PLAN_NEXT` | `evt_a2_plan_next` | 주인공·윤 선생님·도현 | D1 | P2 · 지울 사람 도현 |
| `EVT_A2_STORM` | `evt_a2_storm` | 주인공·도현 | D1 | P2 · 지울 사람 도현 |
| `EVT_A2_FINALE` | `evt_a2_finale` | 주인공·도현·박 선생님 | D2 | P2 · 지울 사람 박 선생님·도현 |
| `EVT_A2_REVIEW` | `evt_a2_review` | 주인공·윤 선생님·도현 | D1 | P2 · 지울 사람 도현 · 갈래 `evt_a2_review_prosthetic`도 |
| `EVT_CAL_FINAL_EXAM` | `evt_cal_final_exam` | 주인공·윤 선생님·도현 | D1 | P1 · 지울 사람 도현 |
| `EVT_CAL_VACATION` | `evt_cal_vacation` | 주인공·윤 선생님·도현 | D1 | P1 · 지울 사람 도현 |
| `EVT_CAL_SUMMER_FESTIVAL` | `evt_cal_summer_festival` | 주인공·윤 선생님·도현 | D1 | P1 · 지울 사람 도현 |
| `EVT_TALK_08` | `evt_talk_08` | 주인공·윤 선생님·박 선생님 | D1 | P2 · 지울 사람 박 선생님 |
| `EVT_RND_A2_GENERATOR` | `evt_rnd_a2_generator` | 주인공·윤 선생님·도현·박 선생님 | D2 | P1 · 지울 사람 도현·박 선생님 |
| `EVT_A2_PROSTHETIC_DONE` | `evt_a2_prosthetic` | 주인공·윤 선생님·박 선생님 | D1 | P2 · 지울 사람 박 선생님 |
| `EVT_CAL_CHOBOK` | `evt_cal_chobok` | 주인공·윤 선생님·도현 | D1 | P1 · 지울 사람 도현 |
| `EVT_A3_RESCUE_ANNOUNCE` | `evt_a3_rescue` | 주인공·윤 선생님·도현 | D1 | P2 · 지울 사람 도현 |
| `EVT_A3_FLU` | `evt_a3_flu` | 주인공·박 선생님·뒤에 누운 사람 하나 | D2 | P2 · 지울 사람 박 선생님·도현 |
| `EVT_A3_REINFECTION_EARLY` | `evt_a3_reinfection` | 주인공·윤 선생님·박 선생님 | D1 | P2 · 지울 사람 박 선생님 |
| `EVT_A3_REINFECTION` | `evt_a3_reinfection` | 주인공·윤 선생님·박 선생님 | D1 | P2 · 지울 사람 박 선생님 |
| `EVT_A3_DJ_RESEARCH` | `evt_a3_dj_research` | 주인공·윤 선생님·박 선생님·도현·예지 | D2 | P2 · 지울 사람 박 선생님·도현·송예지 |
| `EVT_A3_FINALE` | `evt_a3_finale` | 주인공·윤 선생님·도현 | D1 | P2 · 지울 사람 도현 |
| `EVT_A3_REVIEW` | `evt_a3_review` | 주인공·윤 선생님·도현·박 선생님 | D2 | P2 · 지울 사람 도현·박 선생님 |
| `EVT_CAL_CHUSEOK` | `evt_cal_chuseok` | 주인공·윤 선생님·도현·예지 | D2 | P1 · 지울 사람 송예지·도현 |
| `EVT_TALK_10` | `evt_talk_10` | 주인공·윤 선생님·도현 | D1 | P2 · 지울 사람 도현 |
| `EVT_TALK_WINTER_FUEL` | `evt_rnd_a3_cold_night` | 주인공·윤 선생님·도현·박 선생님 | D2 | P1 · 지울 사람 도현·박 선생님 |
| `EVT_RND_A3_COLD_NIGHT` | `evt_rnd_a3_cold_night` | 주인공·윤 선생님·도현·박 선생님 | D2 | P1 · 지울 사람 도현·박 선생님 |
| `EVT_DAY_INTRUSION` | `evt_day_intrusion` | 주인공·윤 선생님·도현·예지·침입자 실루엣 | D2 | P2 · 지울 사람 도현·송예지 |
| `EVT_A3_MART_RADIO` | `evt_a3_mart_radio` | 주인공·박 선생님·도현 | D2 | P2 · 지울 사람 박 선생님·도현 |
| `EVT_CAL_KIMJANG` | `evt_cal_kimjang` | 주인공·윤 선생님·도현·예지 | D2 | P1 · 지울 사람 도현·송예지 |
| `EVT_A4_SEAT_COUNT` | `evt_a4_seat_count` | 주인공·도현·예지·박 선생님 | D2 | P2 · 지울 사람 도현·송예지·박 선생님 |
| `EVT_A4_WATERWORKS_UNLOCK` | `evt_a4_waterworks_map` | 주인공·윤 선생님·박 선생님 | D1 | P2 · 지울 사람 박 선생님 |
| `EVT_A4_WATERWORKS_LATE` | `evt_a4_waterworks_map` | 주인공·윤 선생님·박 선생님 | D1 | P2 · 지울 사람 박 선생님 |
| `EVT_A4_BLOOD_MATCH` | `evt_a4_blood` | 박 선생님 | D1 | P2 · 박 선생님 혼자 — 없는 판은 주인공 판 `evt_a4_blood_solo` |
| `EVT_A4_BLOOD_MISMATCH` | `evt_a4_blood_other` | 주인공·윤 선생님·박 선생님 | D1 | P2 · 지울 사람 박 선생님 |
| `EVT_A4_BLOOD_UNKNOWN` | `evt_a4_blood_other` | 주인공·윤 선생님·박 선생님 | D1 | P2 · 지울 사람 박 선생님 |
| `EVT_A4_CURE_HINT` | `evt_a4_cure_hint` | 주인공·윤 선생님·박 선생님 | D1 | P2 · 지울 사람 박 선생님 |
| `EVT_A4_CURE_ATTEMPT` | `evt_a4_cure_attempt` | 주인공·윤 선생님·박 선생님 | D1 | P2 · 지울 사람 박 선생님 |
| `EVT_A4_TEACHER_BEDRIDDEN` | `evt_a4_teacher_bedridden` | 주인공·윤 선생님·뒷모습 셋 | D3 | P3 · 사람 수 판 |
| `EVT_A4_FUEL` | `evt_a4_fuel` | 주인공·윤 선생님·도현 | D1 | P2 · 지울 사람 도현 |
| `EVT_A4_FINALE_RAID` | `evt_a4_finale_raid` | 뒷모습 넷 | D3 | P3 · 사람 수 판 |
| `EVT_A4_CURED` | `evt_a4_cured` | 주인공·윤 선생님·박 선생님 | D1 | P2 · 지울 사람 박 선생님 |
| `EVT_A4_NIGHT_BEFORE` | `evt_a4_night_before` | 뒷모습 넷 | D3 | P3 · 사람 수 판 |
| `EVT_CAL_NEW_YEAR` | `evt_cal_new_year` | 담요 두른 뒷모습 다섯 | D3 | P3 · 사람 수 판 |
| `EVT_A4_FINALE_RAID_KANGCHEOL` | `evt_a4_finale_raid` | 뒷모습 넷 | D3 | P3 · 사람 수 판 |
| `EVT_A4_UBC_RELAY` | `evt_a4_ubc_relay` | 주인공·도현·예지·박 선생님 | D2 | P2 · 지울 사람 송예지·도현·박 선생님 |
| `EVT_A4_UBC_LAST_SHOW` | `evt_a4_ubc_last_show` | 주인공·도현·예지·박 선생님 | D2 | P2 · 지울 사람 도현·송예지·박 선생님 |
| `EVT_A4_FIRST_SNOW` | `evt_a4_first_snow` | 주인공·도현·예지 | D2 | P2 · 지울 사람 도현·송예지 |
| `EVT_CAL_DONGJI` | `evt_cal_dongji` | 주인공·윤 선생님·도현·박 선생님 | D2 | P1 · 지울 사람 도현·박 선생님 |
| `EVT_CAL_DAEBOREUM` | `evt_cal_daeboreum` | 주인공·윤 선생님·도현·예지 | D2 | P1 · 지울 사람 도현·송예지 |

## 원화 유지 — 어긋남이 남는 컷 (분류 E)

| 이벤트 | 컷 | 그려진 사람 | 메모 |
|---|---|---|---|
| `EVT_A2_RATION_FIGHT` | `evt_a2_ration_fight` | 주인공·윤 선생님·도현·예지 | 배급 다툼 — 조건은 "동료 둘 이상"이라 다른 둘일 수 있음 — 그려진 동료: 도현·예지 |
| `EVT_A3_RINGLEADER_NIGHT` | `evt_hr_first_night` | 주인공·윤 선생님·도현·예지·하린 | 하린의 첫 밤 — 도현·예지가 없는 판에 어긋남 — 그려진 동료: 도현·예지·하린 |
| `EVT_HR_02_CHORES` | `evt_hr_chores` | 하린·도현·예지 | 하린의 허드렛일 — 도현·예지가 없는 판에 어긋남 — 그려진 동료: 하린·도현·예지 |
| `EVT_A4_DH_MOTHER` | `evt_a4_dh_mother` | 도현·자는 사람 넷 | 도현의 어머니 방송 — 자는 사람 수가 어긋날 수 있음 — 그려진 동료: 도현 + 자는 사람 넷 |
| `EVT_BOND_SENIOR_3` | `evt_bond_senior_3` | 주인공·선배·도현·예지 | 선배 개인 장면 3 — 도현·예지가 없는 판에 어긋남 — 그려진 동료: 선배·도현·예지 |
| `EVT_CAT_1` | `evt_cat_feed` | 주인공·도현·고양이 | 고양이 첫 장면 — 도현이 없는 판에 어긋남 — 그려진 동료: 도현·고양이 |
| `EVT_MIND_LAUGH_2` | `evt_mind_laugh_2` | 주인공·도현·예지·윤 선생님(뒷모습) | 마음(웃음) 2 — 그려진 동료: 도현·예지 |
| `EVT_MIND_FACE_2` | `evt_mind_face_2` | 주인공·도현 | 마음(얼굴) 2 — 그려진 동료: 도현 |
| `EVT_OUTING_SUMMER` | `evt_outing_summer` | 주인공·윤 선생님·도현·박 선생님 | 여름 소풍 — 그려진 동료: 도현·박 선생님 |
| `EVT_OUTING_AUTUMN` | `evt_outing_autumn` | 주인공·윤 선생님·도현·예지 | 가을 소풍 — 그려진 동료: 도현·예지 |
| `EVT_OUTING_WINTER` | `evt_outing_winter` | 주인공·윤 선생님·도현·박 선생님 | 겨울 소풍 — 그려진 동료: 도현·박 선생님 |
| `EVT_TRIP_DEPART` | `evt_trip_depart` | 주인공·윤 선생님·도현·예지 | 수학여행 출발 — 그려진 동료: 도현·예지 |
| `EVT_TRIP_RETURN` | `evt_trip_return` | 주인공·윤 선생님·도현·예지 | 수학여행 귀환 — 그려진 동료: 도현·예지 |

## 컷 없는 이벤트 (분류 F)

| 이벤트 | 첫 줄 | 제안 |
|---|---|---|
| `EVT_CAL_MOCK_EXAM` | 창고 선반에서 비닐도 안 뜯은 시험지 묶음이 나왔다. | 빌림 `evt_cal_midterm` — 시험지와 손 — 사람이 없어 그대로 맞는다 |
| `EVT_NIGHT_TEACHER_TALK_01` | 불 꺼진 교실. 윤 선생님이 벽에 등을 기댄 채 붕대를 다시 감고 있다. | 빌림 `evt_rnd_teacher_pain` — 붕대를 감는 선생님 (또는 `evt_talk_02`) |
| `EVT_CRISIS_FOOD_SPOIL` | 식량 상자에서 시큼한 냄새가 올라왔다. | 빌림 `evt_wx_heat_spoil` — 상한 식량 정물 |
| `EVT_BBS_MODEM` | 저녁을 먹고 나서, 선생님이 컴퓨터실에서 가져온 부품 상자를 뒤적이다가  | 빌림 `evt_sys_room_computer` — 컴퓨터실 정물 — 새 컷은 21차 6.2의 N4 |
| `EVT_CONSCIENCE_CONFESS` | 손을 씻고 또 씻었다. 물이 아깝다는 생각은 한참 뒤에야 났다. | 새 컷 `evt_conscience_wash` — 21차 6.2의 N1 |
| `EVT_CONSCIENCE_CONFESS_LATER` | 그날 꺼내지 않은 말은 어디로도 가지 않았다. 그 위에 오늘 것이 하나  | 새 컷 `evt_conscience_wash` — 21차 6.2의 N1 (같은 그림) |
| `EVT_TALK_FAMILY` | 윤 선생님: 친구 얘기는 들었는데. 집 얘기는 한 번도 안 하네. | 빌림 → 새 컷 `evt_talk_07` — 우선 `evt_talk_07`을 빌리고, 새 컷은 21차 6.2의 N5 |
| `EVT_FAM_RIVER` | 파출소 옥상에서 강이 보였다. 다리 한가운데에 버스 두 대가 가로로 서  | 새 컷 `evt_fam_river` — 21차 6.2의 N2 |
| `EVT_PAIR_BY_HR` | 밤에 물을 뜨러 나갔다가, 교실 뒷문 앞에서 멈췄다. 안에 촛불이 하나  | 새 컷 `evt_pair_by_hr` — 21차 6.2의 N3 — 관계 서사라 원화 |
| `EVT_A4_LAST_LESSON` | 칠판을 지웠다. 새 분필을 꺼냈다. 학생은 하나였다. | 빌림 `evt_a4_last_lesson` — 같은 이름의 컷이 이미 있다(마지막 선택이 쓰는 그림) |

## 전체 표 (파일 차례)

| 이벤트 | 종류 | 컷 | 그려진 사람 | 분류 | 메모 |
|---|---|---|---|---|---|
| `EVT_WX_HEAT_SPOIL` | Crisis | `evt_wx_heat_spoil` | 사람 없음 | C |  |
| `EVT_WX_COLD_ILLNESS` | Story | `evt_wx_cold_illness` | 주인공 | B |  |
| `EVT_WX_RAIN_LEAK` | Crisis | `evt_wx_rain_leak` | 사람 없음 | C |  |
| `EVT_A1_TRAPPED` | Story | `evt_ng_storage` | 손만 | C |  |
| `EVT_A1_STORAGE_D1` | Story | `evt_ng_storage` | 손만 | C |  |
| `EVT_A1_STORAGE_D2` | Story | `evt_a1_storage_d2` | 주인공 | B |  |
| `EVT_A1_STORAGE_D3` | Story | `evt_ng_storage` | 손만 | C |  |
| `EVT_A1_STORAGE_D4` | Story | `evt_ng_storage` | 손만 | C |  |
| `EVT_A1_STORAGE_D5` | Story | `evt_ng_storage` | 손만 | C |  |
| `EVT_A1_STORAGE_D6` | Story | `evt_a1_storage_d6` | 주인공 | B |  |
| `EVT_A1_OPENING` | Story | `evt_door_opens` | 주인공·윤 선생님 | B |  |
| `EVT_A1_TUTORIAL_DONE` | Story | `evt_a1_tutorial_done` | 주인공·윤 선생님 | B |  |
| `EVT_A1_FIRST_LESSON` | Story | `evt_first_lesson` | 주인공·윤 선생님 | B |  |
| `EVT_A1_CLASSROOM` | Story | `evt_a1_classroom` | 주인공·윤 선생님 | B |  |
| `EVT_A1_CRUTCH_PLAN` | Night | `evt_a1_crutch_plan` | 주인공·윤 선생님 | B |  |
| `EVT_A1_CRUTCH_DONE` | Story | `evt_crutch` | 주인공·윤 선생님 | B |  |
| `EVT_A1_NIGHT_UNLOCK` | Night | `evt_night_school` | 주인공 | B |  |
| `EVT_A1_STORE_UNLOCK` | Story | `evt_a1_store_gate` | 주인공 | B |  |
| `EVT_A1_INFIRMARY` | Story | `evt_a1_infirmary` | 사람 없음 | C |  |
| `EVT_A1_ROOFTOP` | Story | `bg_rooftop` | 사람 없음 | C |  |
| `EVT_A1_ROOFTOP_EARLY` | Story | `bg_rooftop` | 사람 없음 | C |  |
| `EVT_A1_POWER_PLAN` | Story | `evt_a1_power_plan` | 주인공·윤 선생님 | B |  |
| `EVT_A1_POWER_ON` | Story | `evt_power` | 주인공·윤 선생님 | B |  |
| `EVT_A1_PHONE` | Night | `evt_messages` | 주인공 | B |  |
| `EVT_A1_SECRET_HINT` | Night | `evt_a1_keys` | 손만 | C |  |
| `EVT_A1_SECRET_FOUND` | Story | `evt_a1_secret_found` | 주인공·윤 선생님 | B |  |
| `EVT_A1_PHARMACY_UNLOCK` | Story | `evt_a1_pharmacy_unlock` | 주인공 | B |  |
| `EVT_DH_01_KNOCK` | Night | `evt_dh_knock` | 사람 없음 | C |  |
| `EVT_DH_02_ARRIVAL` | Story | `evt_dohyeon` | 주인공·도현 | A |  |
| `EVT_DH_02_DOOR` | Night | `evt_dh_door` | 주인공·윤 선생님·도현 | A |  |
| `EVT_DH_03_NIGHTMARE` | Night | `evt_dh_nightmare` | 주인공·도현 | A |  |
| `EVT_DH_04_HELPER` | Story | `evt_dh_helper` | 주인공·도현 | A |  |
| `EVT_A1_RAID_WARNING` | Night | `evt_a1_raid_warning` | 주인공·윤 선생님·도현 | D1 | P2 · 지울 사람 도현 |
| `EVT_A1_TEACHER_FIRST_DAY` | Night | `evt_a1_teacher_first_day` | 사람 없음 | C |  |
| `EVT_A1_ATTENDANCE` | Story | `evt_a1_attendance` | 사람 없음 | C |  |
| `EVT_A1_FAR_ROTOR` | Night | `evt_a1_far_rotor` | 주인공·윤 선생님 | B |  |
| `EVT_A1_PHONE_BATTERY` | Story | `evt_messages` | 주인공 | B |  |
| `EVT_A1_EVE` | Night | `evt_a1_eve` | 주인공·윤 선생님 | B |  |
| `EVT_A1_FINALE` | Story | `evt_act1_raid` | 주인공·윤 선생님 | B |  |
| `EVT_A1_REVIEW` | Story | `evt_a1_review` | 주인공·윤 선생님 | B |  |
| `EVT_CAL_MOCK_EXAM` | Calendar | — | — | F | 빌림 `evt_cal_midterm` — 시험지와 손 — 사람이 없어 그대로 맞는다 |
| `EVT_CAL_MIDTERM` | Calendar | `evt_cal_midterm` | 손만 | C |  |
| `EVT_CAL_TEACHERS_DAY` | Calendar | `evt_cal_teachers_day` | 사람 없음 | C |  |
| `EVT_CAL_SPORTS_DAY` | Calendar | `evt_cal_sports_day` | 주인공·윤 선생님 | B |  |
| `EVT_CAL_BIRTHDAY` | Calendar | `evt_cal_birthday` | 사람 없음 | C |  |
| `EVT_NIGHT_TEACHER_TALK_01` | Night | — | — | F | 빌림 `evt_rnd_teacher_pain` — 붕대를 감는 선생님 (또는 `evt_talk_02`) |
| `EVT_TALK_02` | Night | `evt_talk_02` | 주인공·윤 선생님 | B |  |
| `EVT_TALK_03` | Night | `evt_talk_03` | 주인공·윤 선생님 | B |  |
| `EVT_TALK_04` | Night | `evt_talk_04` | 주인공·윤 선생님 | B |  |
| `EVT_TALK_05` | Night | `evt_talk_rooftop_stars` | 주인공·윤 선생님 | B |  |
| `EVT_RND_RAIN_LEAK` | Random | `evt_rnd_rain_leak` | 사람 없음 | C |  |
| `EVT_RND_NIGHTMARE` | Crisis | `evt_rnd_nightmare` | 사람 없음 | C |  |
| `EVT_CRISIS_FOOD_SPOIL` | Crisis | — | — | F | 빌림 `evt_wx_heat_spoil` — 상한 식량 정물 |
| `EVT_RND_RATS` | Crisis | `evt_rnd_rats` | 사람 없음 | C |  |
| `EVT_RND_WATER_SMELL` | Crisis | `evt_rnd_water_smell` | 주인공 | B |  |
| `EVT_RND_QUIET_MORNING` | Random | `evt_rnd_quiet_morning` | 사람 없음 | C |  |
| `EVT_RND_TEACHER_PAIN` | Random | `evt_rnd_teacher_pain` | 윤 선생님 | B |  |
| `EVT_RND_LETTER` | Random | `evt_rnd_letter` | 주인공 | B |  |
| `EVT_A2_OPENING` | Story | `evt_a2_opening` | 주인공·윤 선생님·도현 | D1 | P2 · 지울 사람 도현 |
| `EVT_A2_CAFETERIA` | Story | `evt_a2_cafeteria` | 주인공·윤 선생님·도현 | D1 | P2 · 지울 사람 도현 |
| `EVT_A2_LIBRARY` | Story | `evt_a2_library` | 주인공·윤 선생님·뒤에 앉은 학생 둘 | B | 뒤쪽 책상에 학생 둘이 그려져 있다 — 21차 5절 손질 요청 |
| `EVT_A2_PLAN_NEXT` | Night | `evt_a2_plan_next` | 주인공·윤 선생님·도현 | D1 | P2 · 지울 사람 도현 |
| `EVT_A2_GYM` | Story | `bg_gym` | 사람 없음 | C |  |
| `EVT_A2_SCIENCE` | Story | `bg_science` | 사람 없음 | C |  |
| `EVT_A2_STAFFROOM` | Story | `evt_a2_staffroom` | 주인공 | B |  |
| `EVT_A2_TEACHER_KNOWS` | Night | `evt_a2_records` | 윤 선생님 | B |  |
| `EVT_A2_TEACHER_FINDS` | Night | `evt_a2_records` | 윤 선생님 | B |  |
| `EVT_A2_RESIDENTIAL_UNLOCK` | Story | `evt_a2_residential` | 사람 없음 | C |  |
| `EVT_A2_LOCKED_HOUSE` | Story | `evt_a2_locked_house` | 사람 없음 | C |  |
| `EVT_A2_LOCKED_KNOCK` | Story | `evt_a2_locked_knock` | 주인공 | B |  |
| `EVT_A2_NURSE_JOIN` | Story | `evt_a2_nurse_join` | 박 선생님 | A |  |
| `EVT_A2_NURSE_PAPER` | Story | `evt_nurse_lesson` | 주인공·박 선생님 | A |  |
| `EVT_A2_NURSE_EXAM` | Night | `evt_a2_nurse_exam` | 주인공·윤 선생님·박 선생님 | A |  |
| `EVT_A2_NURSE_LESSON` | Story | `evt_nurse_lesson` | 주인공·박 선생님 | A |  |
| `EVT_A2_FRIEND_TRACE` | Story | `evt_a2_trace` | 사람 없음 | C |  |
| `EVT_A2_SUBWAY_UNLOCK` | Night | `evt_a2_subway_gate` | 주인공 | B |  |
| `EVT_A2_BROADCAST` | Story | `evt_a2_subway_tape` | 주인공·윤 선생님 | B |  |
| `EVT_A2_BYSTANDER` | Story | `evt_a2_bystander` | 예지 | A |  |
| `EVT_A2_BYSTANDER_TALK` | Night | `evt_by_confess` | 주인공·예지 | A |  |
| `EVT_DH_05_HOME` | Night | `evt_dh_home` | 주인공·도현 | A |  |
| `EVT_DH_06_HOME_VISIT` | Story | `evt_dh_home_visit` | 주인공·도현 | A |  |
| `EVT_A2_RADIO_STATIC` | Night | `bg_broadcast` | 사람 없음 | C |  |
| `EVT_A2_STORM` | Story | `evt_a2_storm` | 주인공·도현 | D1 | P2 · 지울 사람 도현 |
| `EVT_A2_FINALE` | Story | `evt_a2_finale` | 주인공·도현·박 선생님 | D2 | P2 · 지울 사람 박 선생님·도현 |
| `EVT_A2_REVIEW` | Story | `evt_a2_review` | 주인공·윤 선생님·도현 | D1 | P2 · 지울 사람 도현 · 갈래 `evt_a2_review_prosthetic`도 |
| `EVT_CAL_FINAL_EXAM` | Calendar | `evt_cal_final_exam` | 주인공·윤 선생님·도현 | D1 | P1 · 지울 사람 도현 |
| `EVT_CAL_VACATION` | Calendar | `evt_cal_vacation` | 주인공·윤 선생님·도현 | D1 | P1 · 지울 사람 도현 |
| `EVT_CAL_SUMMER_FESTIVAL` | Calendar | `evt_cal_summer_festival` | 주인공·윤 선생님·도현 | D1 | P1 · 지울 사람 도현 |
| `EVT_CAL_SECOND_TERM` | Calendar | `evt_cal_second_term` | 주인공·윤 선생님 | B |  |
| `EVT_TALK_06` | Night | `evt_talk_06` | 주인공·윤 선생님 | B |  |
| `EVT_TALK_07` | Night | `evt_talk_07` | 주인공·윤 선생님 | B |  |
| `EVT_TALK_08` | Night | `evt_talk_08` | 주인공·윤 선생님·박 선생님 | D1 | P2 · 지울 사람 박 선생님 |
| `EVT_RND_A2_MOSQUITO` | Random | `evt_rnd_a2_mosquito` | 주인공 | B |  |
| `EVT_RND_A2_GENERATOR` | Crisis | `evt_rnd_a2_generator` | 주인공·윤 선생님·도현·박 선생님 | D2 | P1 · 지울 사람 도현·박 선생님 |
| `EVT_RND_A2_CAT` | Random | `evt_cat_arrive` | 주인공·고양이 | A |  |
| `EVT_RND_A2_LOOTERS` | Crisis | `evt_rnd_a2_looters` | 사람 없음 | C |  |
| `EVT_A2_SAGEORI_MARK` | Story | `evt_a2_sageori_mark` | 사람 없음 | C |  |
| `EVT_A2_SAGEORI_TOLL` | Story | `evt_a2_sageori_toll` | 주인공·사거리 파 셋 | B |  |
| `EVT_A2_UBC_LEAFLET` | Story | `evt_a2_ubc_leaflet` | 사람 없음 | C |  |
| `EVT_NURSE_03_THAT_DAY` | Night | `evt_nurse_that_day` | 주인공·박 선생님 | A |  |
| `EVT_NURSE_04_RATION` | Story | `evt_nurse_ration` | 주인공·윤 선생님·박 선생님 | A |  |
| `EVT_NURSE_05_LEG` | Night | `evt_nurse_leg` | 주인공·윤 선생님·박 선생님 | A |  |
| `EVT_A2_PROSTHETIC_DONE` | Story | `evt_a2_prosthetic` | 주인공·윤 선생님·박 선생님 | D1 | P2 · 지울 사람 박 선생님 |
| `EVT_BY_03_LETTER` | Night | `evt_by_letter` | 주인공·예지 | A |  |
| `EVT_BY_04_MAP` | Story | `evt_by_map` | 주인공·예지 | A |  |
| `EVT_DH_NURSE_FEVER` | Night | `evt_dh_fever` | 주인공·도현·박 선생님 | A |  |
| `EVT_A2_RATION_FIGHT` | Story | `evt_a2_ration_fight` | 주인공·윤 선생님·도현·예지 | E | 배급 다툼 — 조건은 "동료 둘 이상"이라 다른 둘일 수 있음 — 그려진 동료: 도현·예지 |
| `EVT_CAL_RAINY_SEASON` | Calendar | `evt_cal_rainy_season` | 주인공 | B |  |
| `EVT_CAL_CHOBOK` | Calendar | `evt_cal_chobok` | 주인공·윤 선생님·도현 | D1 | P1 · 지울 사람 도현 |
| `EVT_CAL_LIBERATION` | Calendar | `evt_cal_liberation` | 손만 | C |  |
| `EVT_A3_OPENING` | Night | `evt_a3_radio` | 주인공 | B |  |
| `EVT_A3_MART_UNLOCK` | Night | `evt_a3_mart_news` | 주인공·윤 선생님 | B |  |
| `EVT_A3_POLICE_UNLOCK` | Story | `evt_a3_police_outside` | 사람 없음 | C |  |
| `EVT_A3_RESCUE_ANNOUNCE` | Night | `evt_a3_rescue` | 주인공·윤 선생님·도현 | D1 | P2 · 지울 사람 도현 |
| `EVT_A3_MART_GROUP` | Story | `evt_a3_mart_group` | 반장과 마트 사람들 | B |  |
| `EVT_A3_RINGLEADER` | Story | `evt_a3_face` | 주인공·하린 | A |  |
| `EVT_A3_RINGLEADER_NIGHT` | Night | `evt_hr_first_night` | 주인공·윤 선생님·도현·예지·하린 | E | 하린의 첫 밤 — 도현·예지가 없는 판에 어긋남 — 그려진 동료: 도현·예지·하린 |
| `EVT_A3_POLICE` | Story | `evt_a3_police_board` | 주인공·윤 선생님 | B |  |
| `EVT_A3_ARMORY` | Story | `evt_a3_armory` | 주인공 | B |  |
| `EVT_A3_WANDERER_1` | Story | `evt_a3_wanderer` | 유랑자 | B |  |
| `EVT_A3_WANDERER_2` | Story | `evt_wanderer_debt` | 주인공·유랑자 | B |  |
| `EVT_A3_FLU` | Story | `evt_a3_flu` | 주인공·박 선생님·뒤에 누운 사람 하나 | D2 | P2 · 지울 사람 박 선생님·도현 |
| `EVT_A3_REINFECTION_EARLY` | Night | `evt_a3_reinfection` | 주인공·윤 선생님·박 선생님 | D1 | P2 · 지울 사람 박 선생님 |
| `EVT_A3_REINFECTION` | Night | `evt_a3_reinfection` | 주인공·윤 선생님·박 선생님 | D1 | P2 · 지울 사람 박 선생님 |
| `EVT_A3_TEACHER_CONFESS` | Night | `evt_a3_teacher_confess` | 주인공·윤 선생님 | B |  |
| `EVT_A3_NURSE_DIAGNOSIS` | Story | `evt_a3_diagnosis` | 주인공·박 선생님 | A |  |
| `EVT_A3_DJ_RESEARCH` | Night | `evt_a3_dj_research` | 주인공·윤 선생님·박 선생님·도현·예지 | D2 | P2 · 지울 사람 박 선생님·도현·송예지 |
| `EVT_A3_DJ_SHOW` | Night | `evt_a3_dj_show` | DJ | B |  |
| `EVT_A3_FINALE` | Story | `evt_a3_finale` | 주인공·윤 선생님·도현 | D1 | P2 · 지울 사람 도현 |
| `EVT_A3_REVIEW` | Story | `evt_a3_review` | 주인공·윤 선생님·도현·박 선생님 | D2 | P2 · 지울 사람 도현·박 선생님 |
| `EVT_DH_07_SHELTER` | Night | `evt_dh_shelter` | 주인공·도현 | A |  |
| `EVT_BY_02_CHOICE` | Night | `evt_by_choice` | 주인공·예지 | A |  |
| `EVT_CAL_CHUSEOK` | Calendar | `evt_cal_chuseok` | 주인공·윤 선생님·도현·예지 | D2 | P1 · 지울 사람 송예지·도현 |
| `EVT_CAL_SCHOOL_FESTIVAL` | Calendar | `evt_cal_school_festival` | 사람 없음 | C |  |
| `EVT_CAL_SUNEUNG` | Calendar | `evt_cal_suneung` | 주인공 | B |  |
| `EVT_TALK_09` | Night | `evt_talk_09` | 주인공·윤 선생님 | B |  |
| `EVT_TALK_10` | Night | `evt_talk_10` | 주인공·윤 선생님·도현 | D1 | P2 · 지울 사람 도현 |
| `EVT_TALK_WINTER_FUEL` | Night | `evt_rnd_a3_cold_night` | 주인공·윤 선생님·도현·박 선생님 | D2 | P1 · 지울 사람 도현·박 선생님 |
| `EVT_TALK_11` | Night | `evt_talk_11` | 손만 | C |  |
| `EVT_RND_A3_LEAVES` | Random | `evt_rnd_a3_leaves` | 사람 없음 | C |  |
| `EVT_RND_A3_COLD_NIGHT` | Random | `evt_rnd_a3_cold_night` | 주인공·윤 선생님·도현·박 선생님 | D2 | P1 · 지울 사람 도현·박 선생님 |
| `EVT_RND_A3_TRACKS` | Crisis | `evt_rnd_a3_tracks` | 사람 없음 | C |  |
| `EVT_DAY_INTRUSION` | Story | `evt_day_intrusion` | 주인공·윤 선생님·도현·예지·침입자 실루엣 | D2 | P2 · 지울 사람 도현·송예지 |
| `EVT_A3_UBC_CALL` | Night | `evt_a3_radio` | 주인공 | B |  |
| `EVT_A3_UBC_SOS` | Night | `evt_a3_ubc_sos` | 소년 | B |  |
| `EVT_A3_MART_RADIO` | Night | `evt_a3_mart_radio` | 주인공·박 선생님·도현 | D2 | P2 · 지울 사람 박 선생님·도현 |
| `EVT_A3_MART_SPLIT` | Story | `evt_a3_mart_split` | 마트 사람들 | B |  |
| `EVT_A3_SAGEORI_RAISE` | Story | `evt_a3_sageori_raise` | 주인공·사거리 파 셋 | B |  |
| `EVT_A3_SAGEORI_WARNING` | Story | `evt_a3_sageori_note` | 사람 없음 | C |  |
| `EVT_A3_SAGEORI_KID` | Night | `evt_a3_sageori_kid` | 아이 | B |  |
| `EVT_HR_02_CHORES` | Story | `evt_hr_chores` | 하린·도현·예지 | E | 하린의 허드렛일 — 도현·예지가 없는 판에 어긋남 — 그려진 동료: 하린·도현·예지 |
| `EVT_HR_03_STORAGE` | Night | `evt_hr_storage` | 주인공·하린 | A |  |
| `EVT_HR_04_SECRET` | Story | `evt_hr_secret` | 주인공·하린 | A |  |
| `EVT_A3_WANDERER_3` | Story | `evt_wanderer_last` | 주인공·유랑자 | B |  |
| `EVT_CAL_HANGEUL` | Calendar | `evt_cal_hangeul` | 주인공·윤 선생님 | B |  |
| `EVT_CAL_KIMJANG` | Calendar | `evt_cal_kimjang` | 주인공·윤 선생님·도현·예지 | D2 | P1 · 지울 사람 도현·송예지 |
| `EVT_RND_A3_PERSIMMON` | Random | `evt_rnd_a3_persimmon` | 사람 없음 | C |  |
| `EVT_NG_STORAGE_7DAYS` | Story | `evt_ng_storage` | 손만 | C |  |
| `EVT_A4_OPENING` | Night | `evt_a4_opening` | 주인공·윤 선생님 | B |  |
| `EVT_A4_SEAT_COUNT` | Night | `evt_a4_seat_count` | 주인공·도현·예지·박 선생님 | D2 | P2 · 지울 사람 도현·송예지·박 선생님 |
| `EVT_A4_WATERWORKS_UNLOCK` | Night | `evt_a4_waterworks_map` | 주인공·윤 선생님·박 선생님 | D1 | P2 · 지울 사람 박 선생님 |
| `EVT_A4_WATERWORKS_LATE` | Night | `evt_a4_waterworks_map` | 주인공·윤 선생님·박 선생님 | D1 | P2 · 지울 사람 박 선생님 |
| `EVT_A4_RESEARCH` | Story | `evt_a4_waterworks` | 사람 없음 | C |  |
| `EVT_A4_RESEARCH_MEMO` | Story | `evt_a4_research_memo` | 주인공·윤 선생님 | B |  |
| `EVT_A4_BLOOD_MATCH` | Night | `evt_a4_blood` | 박 선생님 | D1 | P2 · 박 선생님 혼자 — 없는 판은 주인공 판 `evt_a4_blood_solo` |
| `EVT_A4_BLOOD_MISMATCH` | Night | `evt_a4_blood_other` | 주인공·윤 선생님·박 선생님 | D1 | P2 · 지울 사람 박 선생님 |
| `EVT_A4_BLOOD_UNKNOWN` | Night | `evt_a4_blood_other` | 주인공·윤 선생님·박 선생님 | D1 | P2 · 지울 사람 박 선생님 |
| `EVT_A4_CURE_HINT` | Night | `evt_a4_cure_hint` | 주인공·윤 선생님·박 선생님 | D1 | P2 · 지울 사람 박 선생님 |
| `EVT_A4_CURE_ATTEMPT` | Night | `evt_a4_cure_attempt` | 주인공·윤 선생님·박 선생님 | D1 | P2 · 지울 사람 박 선생님 |
| `EVT_A4_TEACHER_BEDRIDDEN` | Night | `evt_a4_teacher_bedridden` | 주인공·윤 선생님·뒷모습 셋 | D3 | P3 · 사람 수 판 |
| `EVT_A4_NOTICE` | Story | `evt_a4_notice` | 주인공·윤 선생님 | B |  |
| `EVT_A4_TRUTH_LINK` | Night | `evt_a4_truth_link` | 주인공 | B |  |
| `EVT_A4_FUEL` | Story | `evt_a4_fuel` | 주인공·윤 선생님·도현 | D1 | P2 · 지울 사람 도현 |
| `EVT_A4_FINALE_RAID` | Story | `evt_a4_finale_raid` | 뒷모습 넷 | D3 | P3 · 사람 수 판 |
| `EVT_A4_RESCUE_ROUTE` | Night | `evt_a4_rescue_route` | 주인공 | B |  |
| `EVT_A4_FINAL_CHOICE` | Night | `evt_a4_last_lesson` | 주인공·윤 선생님 | B |  |
| `EVT_A4_CURED` | Night | `evt_a4_cured` | 주인공·윤 선생님·박 선생님 | D1 | P2 · 지울 사람 박 선생님 |
| `EVT_A4_SEAT_CHOICE` | Night | `evt_a4_seat_choice` | 주인공·윤 선생님·박 선생님·도현 | A |  |
| `EVT_A4_NIGHT_BEFORE` | Night | `evt_a4_night_before` | 뒷모습 넷 | D3 | P3 · 사람 수 판 |
| `EVT_CAL_CHRISTMAS` | Calendar | `evt_cal_christmas` | 사람 없음 | C |  |
| `EVT_CAL_NEW_YEAR` | Calendar | `evt_cal_new_year` | 담요 두른 뒷모습 다섯 | D3 | P3 · 사람 수 판 |
| `EVT_CAL_GRADUATION` | Calendar | `evt_a4_graduation` | 주인공·윤 선생님 | B |  |
| `EVT_TALK_12` | Night | `evt_talk_12` | 주인공·윤 선생님 | B |  |
| `EVT_TALK_13` | Night | `evt_talk_13` | 주인공·윤 선생님 | B |  |
| `EVT_RND_A4_SNOW` | Random | `evt_rnd_a4_snow` | 사람 없음 | C |  |
| `EVT_RND_A4_PIPE` | Crisis | `evt_rnd_a4_pipe` | 사람 없음 | C |  |
| `EVT_RND_A4_GREETING` | Random | `evt_rnd_a4_greeting` | 주인공 | B |  |
| `EVT_A4_SAGEORI_TRUCE_END` | Story | `evt_a4_sageori_gate` | 강철 | B |  |
| `EVT_A4_SAGEORI_ULTIMATUM` | Story | `evt_a4_sageori_ultimatum` | 주인공·강철과 무리 | B |  |
| `EVT_A4_FINALE_RAID_ALLY` | Story | `evt_a4_raid_ally` | 무리 뒷모습 | B |  |
| `EVT_A4_FINALE_RAID_KANGCHEOL` | Story | `evt_a4_finale_raid` | 뒷모습 넷 | D3 | P3 · 사람 수 판 |
| `EVT_A4_SAGEORI_AFTER` | Story | `evt_a4_sageori_after` | 준 | B |  |
| `EVT_A4_MART_LEAVES` | Story | `evt_a4_mart_leaves` | 반장·마트 사람들 | B |  |
| `EVT_A4_MINGYU_VISIT` | Story | `evt_a4_mingyu_visit` | 민규 | B |  |
| `EVT_A4_UBC_RELAY` | Night | `evt_a4_ubc_relay` | 주인공·도현·예지·박 선생님 | D2 | P2 · 지울 사람 송예지·도현·박 선생님 |
| `EVT_A4_DH_MOTHER` | Night | `evt_a4_dh_mother` | 도현·자는 사람 넷 | E | 도현의 어머니 방송 — 자는 사람 수가 어긋날 수 있음 — 그려진 동료: 도현 + 자는 사람 넷 |
| `EVT_A4_UBC_LAST_SHOW` | Night | `evt_a4_ubc_last_show` | 주인공·도현·예지·박 선생님 | D2 | P2 · 지울 사람 도현·송예지·박 선생님 |
| `EVT_DH_08_FAREWELL` | Night | `evt_farewell_dohyeon` | 주인공·도현 | A |  |
| `EVT_NURSE_06_FAREWELL` | Night | `evt_farewell_nurse` | 주인공·박 선생님 | A |  |
| `EVT_BY_05_FAREWELL` | Night | `evt_farewell_yeji` | 주인공·예지 | A |  |
| `EVT_HR_05_FAREWELL` | Night | `evt_farewell_harin` | 주인공·하린 | A |  |
| `EVT_HR_WINTER_VISIT` | Story | `evt_farewell_harin` | 주인공·하린 | A |  |
| `EVT_A4_FIRST_SNOW` | Story | `evt_a4_first_snow` | 주인공·도현·예지 | D2 | P2 · 지울 사람 도현·송예지 |
| `EVT_CAL_DONGJI` | Calendar | `evt_cal_dongji` | 주인공·윤 선생님·도현·박 선생님 | D2 | P1 · 지울 사람 도현·박 선생님 |
| `EVT_CAL_SEOLLAL` | Calendar | `evt_cal_seollal` | 사람 없음 | C |  |
| `EVT_CAL_DAEBOREUM` | Calendar | `evt_cal_daeboreum` | 주인공·윤 선생님·도현·예지 | D2 | P1 · 지울 사람 도현·송예지 |
| `EVT_BBS_MODEM` | Night | — | — | F | 빌림 `evt_sys_room_computer` — 컴퓨터실 정물 — 새 컷은 21차 6.2의 N4 |
| `EVT_BOND_NURSE_1` | Night | `evt_bond_nurse_1` | 주인공·박 선생님 | A |  |
| `EVT_BOND_NURSE_2` | Night | `evt_bond_nurse_2` | 주인공·박 선생님 | A |  |
| `EVT_BOND_NURSE_3` | Night | `evt_bond_nurse_3` | 주인공·박 선생님 | A |  |
| `EVT_BOND_DOHYEON_1` | Night | `evt_bond_dohyeon_1` | 주인공·도현 | A |  |
| `EVT_BOND_DOHYEON_2` | Night | `evt_bond_dohyeon_2` | 주인공·도현 | A |  |
| `EVT_BOND_DOHYEON_3` | Night | `evt_bond_dohyeon_3` | 주인공·도현 | A |  |
| `EVT_BOND_BYSTANDER_1` | Night | `evt_bond_bystander_1` | 주인공·예지 | A |  |
| `EVT_BOND_BYSTANDER_2` | Night | `evt_bond_bystander_2` | 주인공·예지 | A |  |
| `EVT_BOND_BYSTANDER_3` | Night | `evt_bond_bystander_3` | 주인공·예지 | A |  |
| `EVT_BOND_RINGLEADER_1` | Night | `evt_bond_ringleader_1` | 주인공·하린 | A |  |
| `EVT_BOND_RINGLEADER_2` | Night | `evt_bond_ringleader_2` | 주인공·하린 | A |  |
| `EVT_BOND_RINGLEADER_3` | Night | `evt_bond_ringleader_3` | 주인공·하린 | A |  |
| `EVT_BOND_SENIOR_1` | Night | `evt_bond_senior_1` | 주인공·선배 | A |  |
| `EVT_BOND_SENIOR_2` | Night | `evt_bond_senior_2` | 주인공·선배 | A |  |
| `EVT_BOND_SENIOR_3` | Night | `evt_bond_senior_3` | 주인공·선배·도현·예지 | E | 선배 개인 장면 3 — 도현·예지가 없는 판에 어긋남 — 그려진 동료: 선배·도현·예지 |
| `EVT_BOND_WANDERER_1` | Story | `evt_bond_wanderer_1` | 주인공·유랑자 | B |  |
| `EVT_BOND_WANDERER_2` | Story | `evt_bond_wanderer_2` | 주인공·유랑자 | B |  |
| `EVT_BOND_WANDERER_3` | Story | `evt_bond_wanderer_3` | 주인공·유랑자 | B |  |
| `EVT_BOND_TEACHER_1` | Night | `evt_bond_teacher_1` | 주인공·윤 선생님 | B |  |
| `EVT_BOND_TEACHER_2` | Night | `evt_bond_teacher_2` | 주인공·윤 선생님 | B |  |
| `EVT_CAT_1` | Night | `evt_cat_feed` | 주인공·도현·고양이 | E | 고양이 첫 장면 — 도현이 없는 판에 어긋남 — 그려진 동료: 도현·고양이 |
| `EVT_CAT_2` | Night | `evt_cat_settle` | 주인공·윤 선생님·고양이 | A |  |
| `EVT_CAT_3` | Night | `evt_cat_lap` | 주인공·고양이 | A |  |
| `EVT_CD_SHELF_FULL` | Night | `evt_cd_shelf_full` | 주인공 | B |  |
| `EVT_CLUB_BOARDGAME` | Night | `evt_club_boardgame_solo` | 주인공 | A | 상대별 그림 5장이 이미 있다 |
| `EVT_CLUB_SINGING` | Night | `evt_club_sing_solo` | 주인공 | A | 상대별 그림 5장이 이미 있다 |
| `EVT_CLUB_SPORTS` | Night | `evt_club_sports_solo` | 주인공 | A | 상대별 그림 5장이 이미 있다 |
| `EVT_CLUB_STUDY` | Night | `evt_club_study_solo` | 주인공 | A | 상대별 그림 5장이 이미 있다 |
| `EVT_CLUB_BOND_NURSE` | Night | `evt_club_bond_nurse` | 주인공·박 선생님 | A |  |
| `EVT_CLUB_BOND_DOHYEON` | Night | `evt_club_bond_dohyeon` | 주인공·도현 | A |  |
| `EVT_CLUB_BOND_RINGLEADER` | Night | `evt_club_bond_ringleader` | 주인공·하린 | A |  |
| `EVT_CLUB_BOND_BYSTANDER` | Night | `evt_club_bond_bystander` | 주인공·예지 | A |  |
| `EVT_CLUB_BOND_SENIOR` | Night | `evt_club_bond_senior` | 주인공·선배 | A |  |
| `EVT_CONSCIENCE_CONFESS` | Night | — | — | F | 새 컷 `evt_conscience_wash` — 21차 6.2의 N1 |
| `EVT_CONSCIENCE_CONFESS_LATER` | Night | — | — | F | 새 컷 `evt_conscience_wash` — 21차 6.2의 N1 (같은 그림) |
| `EVT_CRAFT_WORKBENCH` | Story | `evt_craft_workbench` | 주인공·윤 선생님 | B |  |
| `EVT_CRAFT_SCARECROW` | Story | `evt_craft_scarecrow` | 주인공·윤 선생님 | B |  |
| `EVT_CRAFT_PURIFIER` | Story | `evt_craft_purifier` | 주인공·윤 선생님 | B |  |
| `EVT_CRAFT_FRAME_PACK` | Story | `evt_craft_frame_pack` | 주인공·윤 선생님 | B |  |
| `EVT_CRISIS_LEAVE_NURSE` | Story | `evt_crisis_leave_nurse` | 주인공·박 선생님 | A |  |
| `EVT_CRISIS_LEAVE_DOHYEON` | Story | `evt_crisis_leave_dohyeon` | 주인공·도현 | A |  |
| `EVT_CRISIS_LEAVE_BYSTANDER` | Story | `evt_crisis_leave_bystander` | 예지 | A |  |
| `EVT_CRISIS_LEAVE_RINGLEADER` | Story | `evt_crisis_leave_ringleader` | 주인공·하린 | A |  |
| `EVT_CRISIS_LEAVE_SENIOR` | Story | `evt_crisis_leave_senior` | 선배 | A |  |
| `EVT_FAVORITE_FOUND` | Night | `evt_favorite_found` | 주인공 | B |  |
| `EVT_TALK_FAMILY` | Night | — | — | F | 빌림 → 새 컷 `evt_talk_07` — 우선 `evt_talk_07`을 빌리고, 새 컷은 21차 6.2의 N5 |
| `EVT_FAM_RIVER` | Night | — | — | F | 새 컷 `evt_fam_river` — 21차 6.2의 N2 |
| `EVT_MIND_LAUGH_1` | Night | `evt_mind_laugh_1` | 주인공·윤 선생님 | B |  |
| `EVT_MIND_LAUGH_2` | Night | `evt_mind_laugh_2` | 주인공·도현·예지·윤 선생님(뒷모습) | E | 마음(웃음) 2 — 그려진 동료: 도현·예지 |
| `EVT_MIND_LAUGH_3` | Night | `evt_mind_rooftop_dusk` | 주인공 | B |  |
| `EVT_MIND_HURRY_1` | Night | `evt_mind_hurry_1` | 윤 선생님·주인공(멀리) | B |  |
| `EVT_MIND_HURRY_2` | Story | `evt_mind_hurry_2` | 주인공 | B |  |
| `EVT_MIND_HURRY_3` | Night | `evt_mind_hurry_3` | 주인공·윤 선생님 | B |  |
| `EVT_MIND_FACE_1` | Night | `evt_mind_face_1` | 주인공·윤 선생님 | B |  |
| `EVT_MIND_FACE_2` | Night | `evt_mind_face_2` | 주인공·도현 | E | 마음(얼굴) 2 — 그려진 동료: 도현 |
| `EVT_MIND_FACE_3` | Night | `evt_mind_rooftop_dusk` | 주인공 | B |  |
| `EVT_MIND_TELL_3` | Night | `evt_mind_rooftop_dusk` | 주인공 | B |  |
| `EVT_NPC_SURVIVOR_A_01` | Story | `evt_sv_meet` | 선배 | A |  |
| `EVT_NPC_SURVIVOR_A_02` | Story | `evt_sv_join` | 주인공·윤 선생님·선배 | A |  |
| `EVT_SV_01_ERRAND` | Night | `evt_sv_errand` | 선배 | A |  |
| `EVT_SV_02_SCAR` | Night | `evt_sv_scar` | 선배 | A |  |
| `EVT_SV_03_RECOGNIZED` | Story | `evt_sv_recognized` | 주인공·선배·망토 쓴 사람 | A |  |
| `EVT_SV_04_FAREWELL` | Night | `evt_sv_attendance` | 주인공·선배 | A |  |
| `EVT_OUTING_SPRING` | Story | `evt_outing_spring` | 주인공·윤 선생님 | B |  |
| `EVT_OUTING_SUMMER` | Story | `evt_outing_summer` | 주인공·윤 선생님·도현·박 선생님 | E | 여름 소풍 — 그려진 동료: 도현·박 선생님 |
| `EVT_OUTING_AUTUMN` | Story | `evt_outing_autumn` | 주인공·윤 선생님·도현·예지 | E | 가을 소풍 — 그려진 동료: 도현·예지 |
| `EVT_OUTING_WINTER` | Story | `evt_outing_winter` | 주인공·윤 선생님·도현·박 선생님 | E | 겨울 소풍 — 그려진 동료: 도현·박 선생님 |
| `EVT_TRIP_DEPART` | Story | `evt_trip_depart` | 주인공·윤 선생님·도현·예지 | E | 수학여행 출발 — 그려진 동료: 도현·예지 |
| `EVT_TRIP_NIGHT` | Night | `evt_trip_night` | 사람 없음 | C |  |
| `EVT_TRIP_RETURN` | Story | `evt_trip_return` | 주인공·윤 선생님·도현·예지 | E | 수학여행 귀환 — 그려진 동료: 도현·예지 |
| `EVT_PAIR_BY_HR` | Night | — | — | F | 새 컷 `evt_pair_by_hr` — 21차 6.2의 N3 — 관계 서사라 원화 |
| `EVT_ROOM_SCIENCE_OPEN` | Story | `bg_science` | 사람 없음 | C |  |
| `EVT_ROOM_STAFFROOM_OPEN` | Story | `bg_staffroom` | 사람 없음 | C |  |
| `EVT_A2_SCIENCE_NOTE` | Story | `bg_science` | 사람 없음 | C |  |
| `EVT_A2_STAFFROOM_RECORDS` | Story | `evt_a2_staffroom` | 주인공 | B |  |
| `EVT_SYS_FIRST_INJURY` | Story | `evt_sys_first_injury` | 손만 | C |  |
| `EVT_SYS_RAW_WATER` | Story | `evt_sys_raw_water` | 사람 없음 | C |  |
| `EVT_SYS_FIRST_DISH` | Story | `evt_sys_first_dish` | 사람 없음 | C |  |
| `EVT_SYS_FIRST_SCIENCE` | Story | `evt_sys_first_science` | 주인공·윤 선생님 | B |  |
| `EVT_SYS_FIRST_MUSIC` | Story | `evt_sys_first_music` | 손만 | C |  |
| `EVT_SYS_CLASSROOM_NIGHT` | Night | `evt_sys_classroom_night` | 주인공·윤 선생님 | B |  |
| `EVT_SYS_STORAGE_NIGHT` | Night | `evt_sys_storage_night` | 주인공·윤 선생님 | B |  |
| `EVT_SYS_ROOM_HOMEEC` | Story | `evt_sys_room_homeec` | 사람 없음 | C |  |
| `EVT_SYS_ROOM_COMPUTER` | Story | `evt_sys_room_computer` | 사람 없음 | C |  |
| `EVT_SYS_ROOM_MUSIC` | Story | `evt_sys_room_music` | 사람 없음 | C |  |
| `EVT_SYS_ROOM_BROADCAST` | Story | `bg_broadcast` | 사람 없음 | C |  |
| `EVT_A4_LAST_LESSON` | Night | — | — | F | 빌림 `evt_a4_last_lesson` — 같은 이름의 컷이 이미 있다(마지막 선택이 쓰는 그림) |

분류 글자: A 그 인물의 장면 · B 주인공·선생님·바깥 사람 · C 사람 없음 · D1 겹치기(한 사람) · D2 겹치기(여럿) · D3 겹치기(뒷모습 무리) · E 관계 서사(원화) · F 컷 없음
