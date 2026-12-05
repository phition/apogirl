# 켜기만 하고 읽지 않는 깃발 (2026-12-04)

이벤트 분기 지도(`python Tools/EventMap/build_event_map.py` → `Builds/EventMap/event_map.html`, "점검" → "켜기만 하고 안 쓰는 플래그")에서 뽑은 40개.
이벤트 데이터 조건·대본(`flag()`)·코드·후일담과 코멘트 줄(`Lines`)·그림 표를 모두 찾았고, 깃발을 켜는 파일 밖에서는 읽는 곳이 없다(`ASKED_TEACHER_LEG`만 PlayMode 스모크 테스트에 한 번 나온다).

- 쓰는 때: 서사 보강 10번(이벤트 정리, [PROPOSAL_NARRATIVE_FILL.md](PROPOSAL_NARRATIVE_FILL.md)) — 실제 플레이 질문지 결과를 받은 뒤.
- 그릇 원칙: 되살릴 때는 새 대화창 이벤트를 만들지 않고, 기존 장면의 한 줄·후일담 줄·허브 말풍선·결과 카드 한 줄로 받는다.
- 목록은 지도를 다시 만들면 바뀐다. 고친 깃발은 이 표에서 지우거나 "처리" 칸에 적는다.

## A. 뒤에 이어질 것처럼 보이는데 이어지지 않는 깃발 (7)

대사로 보면 나중에 돌아올 것 같은데 돌아오는 장면이 없다. 먼저 볼 묶음.

| 깃발 | 켜는 곳 | 주 | 켜지는 선택 | 처리 |
|---|---|---|---|---|
| `RESCUE_NAMES_SENT` | `EVT_A4_UBC_RELAY` | 46 | 우리 모두의 이름을 하나씩 불러 준다 | |
| `SEAT_LIST_DRAFTED` | `EVT_A4_SEAT_COUNT` | 41 | 여덟 칸을 그리고 명단을 미리 적어 본다 | |
| `UBC_RUNNER_LOST` | `EVT_A3_UBC_SOS` | 33 | 날이 밝기 전에 강변 쪽을 찾아본다 | |
| `UBC_SUPPLY_TALK` | `EVT_A3_UBC_CALL` | 29 | 물자를 주고받는 이야기를 한다 | |
| `OTHER_SURVIVOR_SIGNAL` | `EVT_A3_RESCUE_ANNOUNCE` | 30 | (이벤트를 보면 켜짐) | |
| `RINGLEADER_RUMOR` | `EVT_A2_BYSTANDER_TALK` | 조건부 | (이벤트를 보면 켜짐) | |
| `PHONE_CHARGED` | `EVT_A1_PHONE_BATTERY` | 9 | (이벤트를 보면 켜짐) | |

## B. 선택의 갈래를 기록만 하고 뒤에서 갈리지 않는 깃발 (26)

선택지마다 다른 깃발을 켜지만 나중에 그 차이를 읽는 곳이 없다. 효과(호감·스트레스 등)는 고른 자리에서 이미 들어간다.
후일담이나 뒤 장면의 한 줄로 갈라 주면 살아난다. 무게가 큰 것은 약 나누는 원칙·식량 다툼·사거리 파.

| 묶음 | 깃발 | 켜는 곳 (주) | 갈래 | 처리 |
|---|---|---|---|---|
| 약 나누는 원칙 | `MED_RULE_SICK` · `MED_RULE_WORKER` · `MED_RULE_NURSE` | `EVT_NURSE_04_RATION` (19) | 가장 아픈 사람부터 / 밖에 나가는 사람부터 / 박 선생님이 판단 | |
| 식량 다툼 | `RATION_SELF` · `RATION_WORK` | `EVT_A2_RATION_FIGHT` (18) | 내 몫을 줄여 나눈다 / 일하는 사람이 먼저 | |
| 사거리 파 | `SAGEORI_REFUSED` | `EVT_A2_SAGEORI_TOLL` (21) | 통행료를 거절한다 | |
| | `SAGEORI_BROKE` | `EVT_A3_SAGEORI_RAISE` (31) | 더는 못 낸다, 약속은 끝 | |
| | `JUN_CHASED` | `EVT_A3_SAGEORI_KID` (33) | 아이를 쫓아낸다 | |
| | `SAGEORI_GIFT` | `EVT_A4_SAGEORI_TRUCE_END` (46) | 겨울 식량을 나눠 준다 | |
| 방관자 | `BYSTANDER_HELPED` · `BYSTANDER_LEFT` | 조우 `ENC_BYSTANDER` (`LocationBuilder.cs`) | 물과 먹을 것만 두고 나온다 / 말없이 돌아선다 | |
| | `BY_LETTER_READ` | `EVT_BY_03_LETTER` (18) | 편지를 그 자리에서 읽는다 | |
| 선배 | `SV_NOTEBOOK` | `EVT_SV_02_SCAR` (28) | 공책과 연필을 건넨다 | |
| | `SV_ASKED` | `EVT_SV_03_RECOGNIZED` (40) | 그 남자에게 선배에 대해 묻는다 | |
| 생존자 A (M3 예시) | `SURVIVOR_A_IGNORED` · `SURVIVOR_A_LEFT_WITH_FOOD` | `EVT_NPC_SURVIVOR_A_01` (14) | 못 본 척 / 먹을 것만 나눠 준다 | |
| 모의고사 (M3 예시) | `MOCK_EXAM_SOLVED` · `MOCK_EXAM_TORN` | `EVT_CAL_MOCK_EXAM` | 시간 재고 푼다 / 찢어 버린다 | |
| 선생님 대화 | `ASKED_TEACHER_LEG` (M3 예시) | `EVT_NIGHT_TEACHER_TALK_01` | "다리… 괜찮으세요?" | |
| | `FAMILY_TOLD_MOM` | `EVT_TALK_FAMILY` (19~) | 엄마 얘기를 한다 (아빠 쪽 `FAMILY_TOLD_DAD`는 쓰임) | |
| 고양이 | `CAT_PASSED` | `EVT_CAT_2` (11~) | 오늘은 그냥 둔다 | |
| 도현 | `DH_PLAN` | `EVT_DH_01_KNOCK` (4) | 내일 가 보자고 한다 | |
| 편지 | `KEPT_LETTER` | `EVT_RND_LETTER` | 가방에 넣어 온다 | |
| 생활기록부 | `RECORDS_GIVEN` | `EVT_A2_STAFFROOM` · `EVT_A2_STAFFROOM_RECORDS` (20) | 선생님께 파일을 드린다 | |
| 양심 | `CONFESS_SILENT_TWICE` | `EVT_CONSCIENCE_CONFESS_LATER` | 두 번째도 말하지 않는다 | |
| 수학여행 | `TRIP_HILL` · `TRIP_ROUGH` | `EVT_TRIP_DEPART` | 뒷산 전망대로 간다 (판정 실패면 `TRIP_ROUGH`도) | |

## C. 진행 표시라 안 쓰여도 되는 깃발 (7)

이벤트를 봤다는 표시. 다음 장면은 주차나 선택지 `NextEventId`로 이미 이어진다. 두어도 지워도 영향 없음.

| 깃발 | 켜는 곳 | 비고 |
|---|---|---|
| `ACT2_FINALE` · `ACT3_FINALE` | `EVT_A2_FINALE` (26) · `EVT_A3_FINALE` (39) | 막 끝 표시 |
| `BOND_WANDERER_1` · `BOND_WANDERER_2` | `EVT_BOND_WANDERER_1·2` | 사다리는 선택지 `NextEventId`로 이어짐 |
| `LAST_LESSONS_PLANNED` | `EVT_TALK_11` | 선생님 대화 표시 |
| `UI_BASIC` | `EVT_A1_OPENING` (1) | 예전 UI 해금 표시로 보임 |

## 참고

- `ASKED_TEACHER_LEG`·`MOCK_EXAM_*`는 M3 예시 이벤트(`Content/Events/m3_samples.json`)에서, `SURVIVOR_A_*`는 선배 만남 장면(2026-12-05에 `Content/Story/npc_senior.json`으로 옮김)에서 켜진다. 이 이벤트들이 지금 게임에 그대로 남아야 하는지부터 본다.
- 깃발을 되살리면 지도를 다시 만들어 이 목록에서 빠지는지 확인한다.
