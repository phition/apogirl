# 힉스필드 에셋 20차: 질병 그림 3장 (2026-12-03)

> **2026-12-08: 이 문서에서 아직 받지 않은 요청은 [HIGGSFIELD_ASSETS_21.md](HIGGSFIELD_ASSETS_21.md) 2부로 옮겼다. 받을 때는 21차 문서를 본다.**

질병([PROPOSAL_ILLNESS.md](PROPOSAL_ILLNESS.md) 7·11절 P5)에 쓰는 그림이다. 받을 그림은 **3장**이고, 두 장은 파일만 넣으면 바로 바뀐다(그림 표·코드는 이미 이어 두었다). 작업 제출은 사용자가 한다. 나(Claude)는 문서만 쓴다.

이미 있는 것(이번에 받지 않는다):

- **독감·공통 병 아이콘** `status.ill`·`status.ill_FLU` = 여분 `ArtInbox/ui/icon_status_sick.png`(휴지 상자) → `UI/icon_status_ill.png`
- **식중독 아이콘** `status.ill_FOOD_POISON` = 여분 `ArtInbox/ui/icon_status_food_poison.png`(통조림 위 소용돌이) → `UI/icon_status_ill_food_poison.png`
- **장면 컷**: 감기 `evt_wx_cold_illness`, 3막 독감 `evt_a3_flu`, 더위에 상한 음식 `evt_wx_heat_spoil`

쓰는 법:

- 공통 공식은 [HIGGSFIELD_ASSETS.md](HIGGSFIELD_ASSETS.md) 0.3·0.4를 따른다(`[F-UI]`·`[F-ILLU]`·`[안전]`).
- 마스터 프롬프트 13장: 병은 **조용히** 그린다 — 구토·설사·피·땀범벅·괴로워 몸부림치는 모습은 그리지 않는다. 담요·물컵·찡그린 얼굴 정도. 병에 '감염'이라는 말을 쓰지 않는다(물림과 헷갈린다).

---

## 0. 한눈에 보기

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

## 1. 몸살 아이콘 `icon_status_ill_ache.png`

몸살 = 무리해서(피로 60 이상) 온몸이 쑤시는 병. 독감(휴지 상자)·식중독(통조림)과 한 줄에 나란히 놓이니 **같은 세트처럼** 보여야 한다 — 여분 두 장을 참고 이미지로 넣는다.

```
[F-UI] transparent background, status icon, three-quarter view. A rubber hot water bottle wrapped in a folded school towel, with three short wavy ache lines rising from it in brass color. Same set and style as the reference icons (tissue box, can): paper-white and charcoal body, brass accents, masking tape detail, thin dark outline. 1:1, 512px or larger. No gore, no blood, no visible wounds, no text, no logo, no watermark.
```

- 모델: `gpt_image_2_6`, 참고 이미지 `ArtInbox/ui/icon_status_sick.png`·`icon_status_food_poison.png`.

## 2. 아픈 얼굴 `stand_face_sick.png`

[HIGGSFIELD_ASSETS_2.md](HIGGSFIELD_ASSETS_2.md) 1.5 표정과 같은 편집이다. 참고 이미지 = `stand_base.png` + `char_seojin_sheet.png`, 모델 `seedream_v5_pro` 또는 `nano_banana_2_1`.

```
Edit the reference image: change only her facial expression. Feverish, unwell expression: slightly flushed cheeks, glassy tired eyes half lowered, eyebrows drawn together a little, lips pressed and a bit pale, as if she has a cold and is trying to hold up. Hair, neck and shoulders stay pixel-identical.
Keep everything else exactly the same as the reference image: same girl, same face, same body proportions, same standing pose, same camera angle, same framing and canvas position, same lighting, same art style, same plain light grey background. Do not move, resize or re-pose the character.
No gore, no blood, no visible wounds, no sexualized poses or revealing clothing, modest school uniforms, no text, no logo, no watermark.
```

- 지친 얼굴(`stand_face_tired`)과 다르게 보여야 한다: 지침은 눈꺼풀이 무겁고 한숨, 아픔은 볼이 붉고 눈이 젖은 듯 흐리다.
- 땀방울·콧물은 그리지 않는다(13장). 마스크는 따로 있는 조각(`stand_mark_mask`)이 감염 증상 때 덮는다 — 얼굴에 넣지 않는다.

## 3. 식중독 첫 발병 컷 `evt_ill_food_poison.png` (보류)

기획서 11절 P5는 "식중독 첫 발병 컷 하나만 새로"였지만, P4에서 새 대화 이벤트를 만들지 않기로 했으므로(감기·3막 독감·더위 장면만 손질) **이 컷을 띄울 장면이 아직 없다.** 식중독 첫 발병 장면을 만들 때 받는다. 프롬프트는 미리 적어 둔다.

```
[F-ILLU] A quiet night in a school storage room turned shelter: a girl in a school tracksuit lies curled under a grey blanket on gym mats, her back to the viewer, one arm around her stomach. Beside her on the floor: an opened dented food can set far away on a shelf, a plastic cup of water, a folded towel, a small lit lantern. Moonlight through a high window. Calm, lonely, a little uneasy, nothing graphic. 16:9.
No gore, no blood, no visible wounds, no vomit, no sexualized poses or revealing clothing, modest school uniforms, no text, no logo, no watermark.
```
