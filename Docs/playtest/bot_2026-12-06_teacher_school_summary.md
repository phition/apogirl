# 봇 시뮬레이션 요약 (M7-1)

TEACHER만 · 난이도 STORY · 40판 · 시드 1000~1039 · 교실동 이야기 규칙 on · 7.4초

판 수 40. 엔딩 구분 비율은 판 전체 기준, 생존 = 52주 구조.

## 전략별 개요

| 전략 | 판 | 생존 | 평균 사망 주 | 탐험/주 (낮·밤) | 쓰러짐률 낮·밤 | 수면 부채 평균·최대 | 습격 (막음) | 동료 | 완치 시도·성공 | 생존자 쫓김·강탈·구타 (낮 탐험당) | 낮 침입 (크게 당함) |
|---|---|---|---|---|---|---|---|---|---|---|---|
| TEACHER | 40 | 50 % | 29.55 | 1.58 · 0.11 | 1 % · 5 % | 0.23 · 5 | 77.6 (71.85) | 1.55 | 0 % · 0 % | 4 % · 6 % · 3 % | 5.18 (2.08) |

## 엔딩 분포 (M7-c 목표 대비)

| 묶음 | 목표 | 전체 | TEACHER |
|---|---|---|---|
| 기본 (일반·균형) | 15 %~25 % | 0 % ▼ | 0 % |
| 특화·기록 | 15 %~25 % | 45 % ▲ | 45 % |
| 관계·서사 | 6 %~12 % | 0 % ▼ | 0 % |
| 히든 | 1 %~3 % | 5 % ▲ | 5 % |
| 배드 | 45 %~55 % | 50 % ✓ | 50 % |

## 엔딩별 횟수

| 엔딩 | 구분 | 횟수 | 비율 | TEACHER |
|---|---|---|---|---|
| ENDING_BAD_STARVATION | Bad | 9 | 23 % | 9 |
| ENDING_CARTOGRAPHER | Record | 6 | 15 % | 6 |
| ENDING_BAD_WOUNDS | Bad | 6 | 15 % | 6 |
| ENDING_VET | Record | 4 | 10 % | 4 |
| ENDING_UNSCATHED | Record | 4 | 10 % | 4 |
| ENDING_BAD_EXPEDITION | Bad | 4 | 10 % | 4 |
| ENDING_HIDDEN_STAY | Hidden | 2 | 5 % | 2 |
| ENDING_EDUCATOR | Specialized | 2 | 5 % | 2 |
| ENDING_BAD_INFECTION | Bad | 1 | 3 % | 1 |
| ENDING_GUARD | Specialized | 1 | 3 % | 1 |
| ENDING_SCHOOL_NURSE | Specialized | 1 | 3 % | 1 |

## 구조 장면 (막 Ⅰ) — 구조된 판 20

| 조각 | 횟수 | 비율 |
|---|---|---|
| ENDING_RESCUE_MORNING | 15 | 75 % |
| ENDING_RESCUE_ALONE | 3 | 15 % |
| ENDING_HIDDEN_STAY | 2 | 10 % |

## 회고 축 (막 Ⅱ) — 구조된 판 20

| 조각 | 횟수 | 비율 |
|---|---|---|
| ENDING_NARR_CONFRONT | 10 | 50 % |
| ENDING_NARR_BURDEN | 5 | 25 % |
| ENDING_REFLECT_DEFAULT | 4 | 20 % |
| ENDING_NARR_OVERCOME | 1 | 5 % |

## 사망 원인과 주차

| 원인 | 횟수 | 주차 (최소·중앙·최대) | 전략별 |
|---|---|---|---|
| END_CAUSE_STARVATION | 9 | 24 · 25 · 48 | TEACHER 9 |
| END_CAUSE_HP_ZERO | 6 | 26 · 28 · 36 | TEACHER 6 |
| END_CAUSE_EXPEDITION | 4 | 22 · 31 · 40 | TEACHER 4 |
| END_CAUSE_INFECTION | 1 | 37 · 37 · 37 | TEACHER 1 |

## 선생님·수혈 갈래

| 전략 | 재감염 | 선생님 생존 | 혈액형 확인 | 혈액 팩 필요 → 확보 | 완치 시도 | 완치 | 마지막 선택 |
|---|---|---|---|---|---|---|---|
| TEACHER | 63 % | 100 % | 8 % | 2 → 0 | 0 % | 0 % | TEACHER_LAST_LESSON 8, TEACHER_ISOLATED 5, TEACHER_EXPOSED 4, CHOSE_TO_STAY 2, TEACHER_LEFT_BEHIND 1 |

## 엔딩 조건 충족률 (구조된 판, 판정 전)

조건만 본 비율. 실제 엔딩은 우선순위 → 점수로 하나가 고른다.

| 엔딩 | 조건 충족 | 실제 엔딩 | TEACHER |
|---|---|---|---|
| ENDING_RESCUE_MORNING | 100 % | 0 % | 100 % |
| ENDING_REFLECT_DEFAULT | 100 % | 0 % | 100 % |
| ENDING_GUARD | 100 % | 5 % | 100 % |
| ENDING_SURVIVOR | 100 % | 0 % | 100 % |
| ENDING_WRITER | 90 % | 0 % | 90 % |
| ENDING_FARMER | 90 % | 0 % | 90 % |
| ENDING_NARR_BURDEN | 75 % | 0 % | 75 % |
| ENDING_CARTOGRAPHER | 70 % | 30 % | 70 % |
| ENDING_NARR_CONFRONT | 50 % | 0 % | 50 % |
| ENDING_COUNSELOR | 50 % | 0 % | 50 % |
| ENDING_EDUCATOR | 45 % | 10 % | 45 % |
| ENDING_ATHLETE | 40 % | 0 % | 40 % |
| ENDING_LEADER | 35 % | 0 % | 35 % |
| ENDING_JOURNALIST | 35 % | 0 % | 35 % |
| ENDING_SCHOOL_NURSE | 30 % | 5 % | 30 % |
| ENDING_NARR_OVERCOME | 30 % | 0 % | 30 % |
| ENDING_NEGOTIATOR | 25 % | 0 % | 25 % |
| ENDING_VET | 20 % | 20 % | 20 % |
| ENDING_UNSCATHED | 20 % | 20 % | 20 % |
| ENDING_RESCUE_ALONE | 15 % | 0 % | 15 % |
| ENDING_BALANCED | 15 % | 0 % | 15 % |
| ENDING_MUSICIAN | 10 % | 0 % | 10 % |
| ENDING_HIDDEN_STAY | 10 % | 10 % | 10 % |
| ENDING_NARR_UNHEALED | 5 % | 0 % | 5 % |
| ENDING_SOLDIER | 5 % | 0 % | 5 % |
| ENDING_PARAMEDIC | 5 % | 0 % | 5 % |
| ENDING_RECORD_SHOP | 5 % | 0 % | 5 % |

## 엔딩 조각 도달 (엔딩 P6) — 구조된 판 20

막마다 조건을 채운 판과 실제로 뽑힌 판. 막을 적지 않은 조각은 그 뒤의 나로 센다. 뒤 막의 '앞 막 조건'(EndingAct)은 판정 밖이라 0으로 본다.

### Ⅰ 구조의 날 — 6조각 가운데 3조각이 조건을 채움

| 조각 | 조건 충족 | 뽑힘 |
|---|---|---|
| ENDING_RESCUE_MORNING | 20 (100 %) | 15 (75 %) |
| ENDING_RESCUE_ALONE | 3 (15 %) | 3 (15 %) |
| ENDING_HIDDEN_STAY | 2 (10 %) | 2 (10 %) |

한 번도 조건을 채우지 못함 (3): ENDING_RESCUE_SEAT, ENDING_HIDDEN_CURE, ENDING_RESCUE_CROWD

### Ⅱ 돌아보는 밤 — 6조각 가운데 5조각이 조건을 채움

| 조각 | 조건 충족 | 뽑힘 |
|---|---|---|
| ENDING_REFLECT_DEFAULT | 20 (100 %) | 4 (20 %) |
| ENDING_NARR_BURDEN | 15 (75 %) | 5 (25 %) |
| ENDING_NARR_CONFRONT | 10 (50 %) | 10 (50 %) |
| ENDING_NARR_OVERCOME | 6 (30 %) | 1 (5 %) |
| ENDING_NARR_UNHEALED | 1 (5 %) | 0 (0 %) |

한 번도 조건을 채우지 못함 (1): ENDING_HIDDEN_TRUTH

### Ⅲ 그 뒤의 나 — 36조각 가운데 19조각이 조건을 채움

| 조각 | 조건 충족 | 뽑힘 |
|---|---|---|
| ENDING_GUARD | 20 (100 %) | 1 (5 %) |
| ENDING_SURVIVOR | 20 (100 %) | 0 (0 %) |
| ENDING_WRITER | 18 (90 %) | 0 (0 %) |
| ENDING_FARMER | 18 (90 %) | 0 (0 %) |
| ENDING_CARTOGRAPHER | 14 (70 %) | 6 (30 %) |
| ENDING_COUNSELOR | 10 (50 %) | 0 (0 %) |
| ENDING_EDUCATOR | 9 (45 %) | 2 (10 %) |
| ENDING_ATHLETE | 8 (40 %) | 0 (0 %) |
| ENDING_LEADER | 7 (35 %) | 0 (0 %) |
| ENDING_JOURNALIST | 7 (35 %) | 0 (0 %) |
| ENDING_SCHOOL_NURSE | 6 (30 %) | 1 (5 %) |
| ENDING_NEGOTIATOR | 5 (25 %) | 0 (0 %) |
| ENDING_VET | 4 (20 %) | 4 (20 %) |
| ENDING_UNSCATHED | 4 (20 %) | 4 (20 %) |
| ENDING_BALANCED | 3 (15 %) | 0 (0 %) |
| ENDING_MUSICIAN | 2 (10 %) | 0 (0 %) |
| ENDING_PARAMEDIC | 1 (5 %) | 0 (0 %) |
| ENDING_RECORD_SHOP | 1 (5 %) | 0 (0 %) |
| ENDING_SOLDIER | 1 (5 %) | 0 (0 %) |

한 번도 조건을 채우지 못함 (17): ENDING_DOCTOR, ENDING_ENGINEER, ENDING_CHEF, ENDING_WATER_SCIENTIST, ENDING_REHAB, ENDING_RADIO_HOST, ENDING_ARCHITECT, ENDING_SCHOLAR, ENDING_NIGHT_SCOUT, ENDING_KEEPER, ENDING_SEEKER, ENDING_NETWORK, ENDING_SHADOW, ENDING_MERCHANT, ENDING_RATIONER, ENDING_TOGETHER, ENDING_LONE

## 1년의 기록 (엔딩 P3·P6)

끝났을 때의 값 평균. 전체 판에는 일찍 끝난 판이 섞여 있다. 구조된 판은 52주를 채운 값(최소·중앙·최대)이다.

| 기록 | 구조된 판 평균 (최소·중앙·최대) | 전체 판 평균 | TEACHER |
|---|---|---|---|
| Downs | 1.05 (0·1·6) | 1.08 | 1.08 |
| Raids | 107.25 (57·112·139) | 77.6 | 77.6 |
| RaidsRepelled | 99.5 (49·106·133) | 71.85 | 71.85 |
| Intrusions | 8.3 (5·8·15) | 5.18 | 5.18 |
| IntrusionsLost | 3.2 (0·3·7) | 2.08 | 2.08 |
| HostileEvictions | 3.75 (1·4·8) | 2.8 | 2.8 |
| HostileRobberies | 4.95 (2·5·7) | 3.75 | 3.75 |
| HostileBeatings | 3.05 (0·2·7) | 1.98 | 1.98 |
| ZombiesFelled | 87.4 (18·87·179) | 69.48 | 69.48 |
| HeavyFelledRuns | 1.1 (0·1·4) | 0.73 | 0.73 |
| OwnedRoomRuns | 10.3 (7·11·16) | 7.1 | 7.1 |
| CdCount | 5.85 (4·6·8) | 4.93 | 4.93 |
| ConscienceRaised | 13 (9·14·22) | 9 | 9 |
| HighStressWeeks | 0.55 (0·0·6) | 0.8 | 0.8 |
| QuietRuns | 43.65 (33·45·53) | 33.53 | 33.53 |
| InjuryCount | 3.3 (1·3·7) | 2.33 | 2.33 |
| HungryWeeks | 1.4 (0·0·9) | 1.4 | 1.4 |
| TradeCount | 1.9 (0·2·6) | 2.03 | 2.03 |
| BbsSessions | 0 (0·0·0) | 0 | 0 |
| DeepVisited | 4.6 (3·5·5) | 3.6 | 3.6 |

## 끝났을 때 수치 평균 (구조된 판)

| 수치 | 전체 (최소·중앙·최대) | TEACHER |
|---|---|---|
| Stat.Stamina | 93.75 (51·101·117) | 93.75 |
| Stat.Strength | 82 (48·81·134) | 82 |
| Stat.Agility | 86.85 (49·92·116) | 86.85 |
| Stat.Intellect | 206.1 (164·205·284) | 206.1 |
| Stat.Craft | 101.7 (65·105·123) | 101.7 |
| Stat.Willpower | 109.15 (77·106·167) | 109.15 |
| Stat.Empathy | 223.05 (198·220·256) | 223.05 |
| Stat.Leadership | 117.55 (81·120·144) | 117.55 |
| Prof.Medicine | 1.6 (1·2·3) | 1.6 |
| Prof.Survival | 3.3 (3·3·4) | 3.3 |
| Prof.Engineering | 0.15 (0·0·1) | 0.15 |
| Prof.SelfDefense | 1.65 (1·2·3) | 1.65 |
| Prof.Cooking | 0.25 (0·0·1) | 0.25 |
| Prof.Humanities | 3.5 (2·3·5) | 3.5 |
| Prof.Mind | 3.05 (3·3·4) | 3.05 |
| Prof.Science | 0.05 (0·0·1) | 0.05 |
| Prof.Music | 2.15 (1·2·4) | 2.15 |
| Hidden.TraumaRecovery | 19.4 (5·22·36) | 19.4 |
| Hidden.SelfAwareness | 51 (41·53·60) | 51 |
| Hidden.Humanity | 68.95 (57·69·79) | 68.95 |
| Hidden.Hope | 88.45 (73·89·100) | 88.45 |
| Hidden.Isolation | 34.65 (25·35·49) | 34.65 |
| StatMin | 79.55 (48·78·113) | 79.55 |
| StatSpread | 150.95 (101·144·212) | 150.95 |
| Companions | 1.25 (0·1·2) | 1.25 |
| DiaryCount | 52 (52·52·52) | 52 |
| TeacherAffinity | 100 (100·100·100) | 100 |
| Clues.CURE_ | 5.05 (3·5·8) | 5.05 |
| Clues.TRUTH_ | 2.9 (1·3·4) | 2.9 |
| Tag.TAG_TEACHING | 4.15 (1·2·33) | 4.15 |

## 갈래 플래그 도달률 (전체 판)

| 플래그 | 전체 | TEACHER |
|---|---|---|
| RINGLEADER_MET | 50 % | 50 % |
| BULLY_FORGAVE | 20 % | 20 % |
| BULLY_SEPARATED | 8 % | 8 % |
| BULLY_RESCUED | 23 % | 23 % |
| RESEARCH_DATA | 13 % | 13 % |
| CURE_ROUTE | 13 % | 13 % |
| CARE_ROUTE | 33 % | 33 % |
| DISTANCE_ROUTE | 18 % | 18 % |
| CURE_HINTED | 8 % | 8 % |
| TEACHER_BLOOD_KNOWN | 8 % | 8 % |
| NEED_BLOOD_PACK | 5 % | 5 % |
| BLOOD_PACK | 0 % | 0 % |
| CURE_ATTEMPTED | 0 % | 0 % |
| TEACHER_CURED | 0 % | 0 % |
| FINAL_CHOICE | 50 % | 50 % |
| NIGHT_RUNS | 100 % | 100 % |
| POWER_RESTORED | 0 % | 0 % |

## 지역별 탐험 (전 전략 합계)

| 지역 | 시간 | 횟수 | 쓰러짐률 | 물림률 | 평균 식량 | 평균 물 | 평균 약 | 평균 자재 |
|---|---|---|---|---|---|---|---|---|
| LOC_MART | 낮 | 358 | 3 % | 0 % | 11.79 | 9.22 | 1.19 | 1.61 |
| LOC_MART | 밤 | 1 | 0 % | 0 % | 7 | 21 | 1 | 3 |
| LOC_PHARMACY | 낮 | 286 | 2 % | 1 % | 0 | 5.84 | 2.42 | 0 |
| LOC_POLICE | 낮 | 3 | 0 % | 0 % | 2.33 | 0 | 1.67 | 2.33 |
| LOC_POLICE | 밤 | 60 | 8 % | 7 % | 0 | 3.88 | 1.62 | 4.38 |
| LOC_RESIDENTIAL | 낮 | 433 | 1 % | 0 % | 8.92 | 9.71 | 0.47 | 1.64 |
| LOC_SCHOOL_INTERIOR | 낮 | 425 | 1 % | 0 % | 9.88 | 7.53 | 0.45 | 1.67 |
| LOC_STORE | 낮 | 560 | 1 % | 1 % | 6.44 | 9.01 | 0 | 0 |
| LOC_STORE | 밤 | 84 | 2 % | 1 % | 7.92 | 17.08 | 2.75 | 1.4 |
| LOC_SUBWAY | 낮 | 441 | 2 % | 1 % | 7.61 | 3.46 | 0 | 2.48 |
| LOC_TUTORIAL | 낮 | 40 | 0 % | 0 % | 18.1 | 18.4 | 0 | 2.03 |
| LOC_WATERWORKS | 낮 | 3 | 0 % | 0 % | 2.33 | 10.67 | 0 | 0.67 |
| LOC_WATERWORKS | 밤 | 32 | 3 % | 3 % | 0 | 20.47 | 2.84 | 3.03 |

## 동료 탐험 (역할 재기획 P5)

| 전략 | 외출 / 동료·주 | 물자 / 외출 | 물자 / 주 | 기호품 | 가벼운 상처 · 부상 (외출당) | 동시 부상 평균 · 최대 | 적성 역할 비율 |
|---|---|---|---|---|---|---|---|
| TEACHER | 0.33 | 6.4 | 1.87 | 10 % | 22 % · 12 % | 0.15 · 2 | 78 % |

## CD 수집 (기획 A)

| 전략 | 평균 CD | 1장 이상 | 8장 모두 |
|---|---|---|---|
| TEACHER | 4.93 | 100 % | 3 % |

## 동아리 (확장 7)

| 전략 | 평균 동아리 횟수 | 개인 장면 평균 | 개인 장면 1편 이상 |
|---|---|---|---|
| TEACHER | 18.08 | 0.9 | 90 % |

## 고양이 (확장 2)

| 전략 | 고양이와 끝남 | 동료 없이 끝난 판 중 고양이 |
|---|---|---|
| TEACHER | 30 % | 0 % |

## 제작 (제작 P7)

| 전략 | 완성 / 판 | 정수 설비 주 | 끓임 정수대↑ 주 | 자동 정수기 주 | 교문 허수아비 주 |
|---|---|---|---|---|---|
| TEACHER | 4.15 | 91 % | 35 % | 0 % | 0 % |

| 레시피 | TEACHER |
|---|---|
| ACT_CRAFT_BOIL_STATION | 55 % (24주) · 0.55회 |
| ACT_CRAFT_GREENHOUSE | 68 % (10주) · 0.68회 |
| ACT_CRAFT_SAND_FILTER | 100 % (4주) · 1회 |
| ACT_CRAFT_WORKBENCH | 100 % (3주) · 1회 |
| ACT_SURV_GARDEN | 93 % (6주) · 0.93회 |

칸: 완성한 판 비율 (처음 완성한 주의 중앙값) · 판당 완성 횟수.

## 질병 (질병 P5)

| 전략 | 약 쓰기 | 주인공 발병 | 앓은 날 | 심한 날 | 부상과 겹친 날 | 조짐 피함 | 동료 발병 | 동료 앓은 날 | 병에 쓴 약 (동료에게) |
|---|---|---|---|---|---|---|---|---|---|
| TEACHER | Always | 2.65 | 4.43 | 0.38 | 0.15 | 0.53 | 3.58 | 14.03 | 7.73 (3.93) |

| 전략 | ACHE | FLU | FOOD_POISON |
|---|---|---|---|
| TEACHER | 1.3회 · 1.63일 (심해짐 0) / 동료 1회 · 2.08일 | 0.43회 · 1.15일 (심해짐 0.13) / 동료 1.33회 · 8.13일 | 0.93회 · 1.65일 (심해짐 0.13) / 동료 1.25회 · 3.83일 |

칸: 주인공 걸린 횟수 · 앓은 날 (심해진 횟수) / 동료·선생님 걸린 횟수 · 앓은 날(사람 × 날), 모두 판 평균.

## 스트레스 (주 중)

주 평균 — 주 끝 / 주 중 최고 / 칸 평균 / 오른 합 / 내린 합 (살아 있는 판).

| 전략 | 1~13주 | 14~26주 | 27~39주 | 40~52주 | 100 닿은 주 |
|---|---|---|---|---|---|
| TEACHER | 3.56 / 24.51 / 10.26 / 41.98 / 40.89 | 24.03 / 46.61 / 31.69 / 47.67 / 45.59 | 9.59 / 35.09 / 18.35 / 50.09 / 50.18 | 19.72 / 43.38 / 27.75 / 57.27 / 56.9 | 4 % |

칸 종류별 한 칸 평균 변화 (칸 수):

| 전략 | Craft | Daily | Education | Survival | 강제 휴식 | 탐험 낮 | 탐험 밤 | 휴식 낮 | 휴식 밤 |
|---|---|---|---|---|---|---|---|---|---|
| TEACHER | +5.35 (877) | -3.92 (5392) | +4.02 (4853) | +3.53 (2276) | -8.77 (2917) | +12.08 (2597) | +16.23 (177) | -2.6 (1198) | -6.02 (2440) |

## 이벤트 빈도 (서사 보강 9번)

막별 주 평균 — 이벤트 수 (하위 10%·상위 10%·최대) / 이벤트가 뜬 칸 (14칸 중) / 칸 밖(주 시작·정산) — 살아 있는 판의 주.

| 전략 | 1~13주 | 14~26주 | 27~39주 | 40~52주 | 이벤트 3칸↑ 연속인 주 | 이벤트 5개↑ 주 |
|---|---|---|---|---|---|---|
| TEACHER | 5.68 (3·9·11) / 5.53 / 0 | 5.32 (3·8·11) / 5.29 / 0 | 5.72 (3·8·12) / 5.59 / 0 | 5.56 (3·8·11) / 5.53 / 0 | 40 % | 67 % |

붐비는 주 (전 전략, 주 평균 이벤트 수 상위 10):

| 주 | 평균 | 상위 10% | 이벤트 칸 | 가장 긴 연속 (평균) | 그 주에 가장 많이 뜬 이벤트 |
|---|---|---|---|---|---|
| 2 | 9.88 | 11 | 9.88 | 7.1 | EVT_A1_CRUTCH_PLAN 100 %, EVT_SYS_RAW_WATER 100 %, EVT_A1_FIRST_LESSON 100 %, EVT_CAL_MOCK_EXAM 100 % |
| 3 | 8.85 | 10 | 8.85 | 4.05 | EVT_A1_NIGHT_UNLOCK 100 %, EVT_TALK_03 100 %, EVT_CRAFT_WORKBENCH 88 %, EVT_A1_INFIRMARY 68 % |
| 40 | 8.1 | 11 | 8.1 | 3.95 | EVT_A4_OPENING 53 %, EVT_A4_WATERWORKS_UNLOCK 53 %, EVT_TALK_12 53 %, EVT_BOND_TEACHER_2 53 % |
| 1 | 8 | 8 | 7 | 2 | EVT_A1_TRAPPED 100 %, EVT_A1_STORAGE_D1 100 %, EVT_A1_STORAGE_D2 100 %, EVT_A1_STORAGE_D3 100 % |
| 17 | 7.55 | 9 | 7.43 | 3.63 | EVT_A2_SUBWAY_UNLOCK 100 %, EVT_A2_PLAN_NEXT 100 %, EVT_A2_FRIEND_TRACE 80 %, EVT_A2_CAFETERIA 55 % |
| 18 | 7.3 | 8 | 7.3 | 3.03 | EVT_A2_GYM 100 %, EVT_CAL_CHOBOK 98 %, EVT_TALK_07 88 %, EVT_A2_UBC_LEAFLET 65 % |
| 41 | 7.29 | 9 | 7.29 | 3.33 | EVT_A4_FIRST_SNOW 53 %, EVT_A4_SEAT_COUNT 53 %, EVT_CAL_DONGJI 53 %, EVT_CAL_CHRISTMAS 53 % |
| 9 | 7.23 | 9 | 6.25 | 2.73 | EVT_CAT_1 100 %, EVT_CAL_TEACHERS_DAY 100 %, EVT_A1_PHONE_BATTERY 98 %, EVT_A1_PHONE 98 % |
| 32 | 7.2 | 9 | 6.6 | 2.92 | EVT_A3_WANDERER_2 63 %, EVT_CAL_SCHOOL_FESTIVAL 63 %, EVT_TALK_10 60 %, EVT_BOND_WANDERER_2 38 % |
| 30 | 7.07 | 8 | 7.07 | 3.59 | EVT_A3_RESCUE_ANNOUNCE 73 %, EVT_CAL_CHUSEOK 73 %, EVT_CAL_HANGEUL 68 %, EVT_A3_SAGEORI_WARNING 38 % |

종류별 판당 평균 (본 횟수, 같은 이벤트를 여러 번 보면 그만큼):

| 전략 | 합계 | Calendar | Crisis | Night | Random | Story |
|---|---|---|---|---|---|---|
| TEACHER | 227 | 15.23 | 40.4 | 67.08 | 35.03 | 69.28 |

자주 뜨는 이벤트 (전 전략, 판당 평균 횟수 상위 20):

| 이벤트 | 종류 | 판당 평균 | 한 번이라도 본 판 |
|---|---|---|---|
| EVT_RND_WATER_SMELL | Crisis | 9.2 | 100 % |
| EVT_RND_RATS | Crisis | 8.63 | 100 % |
| EVT_RND_RAIN_LEAK | Random | 7.48 | 100 % |
| EVT_CLUB_SPORTS | Night | 7.23 | 53 % |
| EVT_RND_TEACHER_PAIN | Random | 7.15 | 100 % |
| EVT_RND_QUIET_MORNING | Random | 7.13 | 100 % |
| EVT_CRISIS_FOOD_SPOIL | Crisis | 6.75 | 100 % |
| EVT_WX_RAIN_LEAK | Crisis | 5.6 | 100 % |
| EVT_DAY_INTRUSION | Story | 5.18 | 78 % |
| EVT_CLUB_SINGING | Night | 4.43 | 18 % |
| EVT_RND_A2_LOOTERS | Crisis | 4.33 | 100 % |
| EVT_CLUB_STUDY | Night | 4.23 | 20 % |
| EVT_RND_A2_MOSQUITO | Random | 2.45 | 98 % |
| EVT_RND_A3_TRACKS | Crisis | 2.28 | 68 % |
| EVT_RND_A3_PERSIMMON | Random | 1.98 | 78 % |
| EVT_RND_A3_COLD_NIGHT | Random | 1.93 | 60 % |
| EVT_RND_A4_GREETING | Random | 1.88 | 65 % |
| EVT_RND_NIGHTMARE | Crisis | 1.68 | 70 % |
| EVT_RND_A3_LEAVES | Random | 1.68 | 73 % |
| EVT_RND_A4_SNOW | Random | 1.68 | 53 % |

## 막 끝 자원 평균 (식량 / 물 / 약, 살아 있는 판)

| 전략 | 13주 | 26주 | 39주 | 52주 |
|---|---|---|---|---|
| TEACHER | 8.28 / 56.9 / 15.03 | 26.65 / 49.1 / 26.74 | 45.18 / 59.86 / 23.18 | 38.75 / 58.35 / 8.8 |
