using System.Collections.Generic;
using System.Linq;
using Newtonsoft.Json.Linq;

namespace ApoGirl.Systems.Save
{
    /// <summary>기본 제공 세이브 마이그레이션 체인.</summary>
    public static class SaveMigrations
    {
        public static IEnumerable<ISaveMigration> BuiltIn
        {
            get
            {
                yield return new V1ToV2();
                yield return new V2ToV3();
                yield return new V3ToV4();
                yield return new V4ToV5();
                yield return new V5ToV6();
                yield return new V6ToV7();
                yield return new V7ToV8();
                yield return new V8ToV9();
                yield return new V9ToV10();
                yield return new V10ToV11();
                yield return new V11ToV12();
                yield return new V12ToV13();
                yield return new V13ToV14();
                yield return new V14ToV15();
                yield return new V15ToV16();
                yield return new V16ToV17();
                yield return new V17ToV18();
                yield return new V18ToV19();
                yield return new V19ToV20();
                yield return new V20ToV21();
                yield return new V21ToV22();
            }
        }

        /// <summary>v2: 지난주 계획(LastWeekPlan), 계획 프리셋(PlanPresets) 추가.</summary>
        private sealed class V1ToV2 : ISaveMigration
        {
            public int FromVersion => 1;

            public void Migrate(JObject root)
            {
                if (root["PlanPresets"] == null)
                {
                    root["PlanPresets"] = new JArray();
                }
            }
        }

        /// <summary>v4: 주간 기록(History) 추가 (M5). 정신 붕괴 연속 주 수는 기본값 0.</summary>
        private sealed class V3ToV4 : ISaveMigration
        {
            public int FromVersion => 3;

            public void Migrate(JObject root)
            {
                if (root["History"] == null)
                {
                    root["History"] = new JArray();
                }
            }
        }

        /// <summary>v5: 허기·갈증(0~100, 높을수록 굶음) → 포만·수분(−100~+100, 0 = 보통). 부호를 뒤집어 옮긴다.</summary>
        private sealed class V4ToV5 : ISaveMigration
        {
            public int FromVersion => 4;

            public void Migrate(JObject root)
            {
                if (!(root["Player"]?["Vitals"] is JObject vitals))
                {
                    return;
                }

                if (vitals["Hunger"] != null)
                {
                    vitals["Satiety"] = -(vitals.Value<int?>("Hunger") ?? 0);
                    vitals.Remove("Hunger");
                }

                if (vitals["Thirst"] != null)
                {
                    vitals["Hydration"] = -(vitals.Value<int?>("Thirst") ?? 0);
                    vitals.Remove("Thirst");
                }
            }
        }

        /// <summary>v6: 세력(Factions) 추가 (2~4막 보강). 처음 평판은 게임이 불러올 때 채운다.</summary>
        private sealed class V5ToV6 : ISaveMigration
        {
            public int FromVersion => 5;

            public void Migrate(JObject root)
            {
                if (root["Factions"] == null)
                {
                    root["Factions"] = new JObject();
                }
            }
        }

        /// <summary>v3: NPC 관계(Npcs), 이벤트 기록(Events) 추가 (M3).</summary>
        private sealed class V2ToV3 : ISaveMigration
        {
            public int FromVersion => 2;

            public void Migrate(JObject root)
            {
                if (root["Npcs"] == null)
                {
                    root["Npcs"] = new JObject();
                }

                if (root["Events"] == null)
                {
                    root["Events"] = new JObject();
                }
            }
        }

        /// <summary>v7: 동료·선생님 몸 상태(Body)와 배분 기록(GiftLog) 추가 (기획 D절). 새 필드는 기본값으로 채워진다.</summary>
        private sealed class V6ToV7 : ISaveMigration
        {
            public int FromVersion => 6;

            public void Migrate(JObject root)
            {
            }
        }

        /// <summary>
        /// v8: 역할 재기획 (Docs/ROLE_ROOMS_PROPOSAL.md). 예전 역할 ID를 새 역할로 옮긴다:
        /// 요리·정비 → 살림, 공부 친구 → 공부, 분위기 메이커 → 위로, 이벤트의 예전 이름(lookout → 경비, scout → 정찰, 그 밖의 모르는 이름 → 없음).
        /// 역할을 받은 주(RoleSinceWeek)는 0으로 둔다 (정원이 넘치면 ID 순).
        /// </summary>
        private sealed class V7ToV8 : ISaveMigration
        {
            public int FromVersion => 7;

            private static readonly Dictionary<string, string> Map = new Dictionary<string, string>
            {
                ["GUARD"] = "GUARD",
                ["SCOUT"] = "SCOUT",
                ["MEDIC"] = "MEDIC",
                ["COOK"] = "HOUSE",
                ["MECHANIC"] = "HOUSE",
                ["TUTOR"] = "STUDY",
                ["MOOD"] = "COMFORT",
                ["lookout"] = "GUARD",
                ["scout"] = "SCOUT",
            };

            public void Migrate(JObject root)
            {
                if (!(root["Npcs"] is JObject npcs))
                {
                    return;
                }

                foreach (var property in npcs.Properties())
                {
                    if (!(property.Value is JObject npc))
                    {
                        continue;
                    }

                    var role = npc.Value<string>("Role") ?? "";
                    npc["Role"] = role.Length == 0 ? "" : Map.TryGetValue(role, out var mapped) ? mapped : "";
                }
            }
        }

        /// <summary>v9: CD 수집 (기획 A). 주운 주차(CdWeeks)·고른 곡(CdTrack) 추가. 새 필드는 기본값으로 채워진다.</summary>
        private sealed class V8ToV9 : ISaveMigration
        {
            public int FromVersion => 8;

            public void Migrate(JObject root)
            {
            }
        }

        /// <summary>v10: 방과후 동아리 (확장 7). 같이 할 사람(ClubPartner)·동료별 활동 횟수(ClubCounts). 새 필드는 기본값으로 채워진다.</summary>
        private sealed class V9ToV10 : ISaveMigration
        {
            public int FromVersion => 9;

            public void Migrate(JObject root)
            {
            }
        }

        /// <summary>v11: 전력 = 유지력. 쌓여 있던 전력은 발전 용량으로 바뀐다 (복구했으면 3, 아니면 0).</summary>
        private sealed class V10ToV11 : ISaveMigration
        {
            public int FromVersion => 10;

            public void Migrate(JObject root)
            {
                if (!(root["Base"] is JObject baseState))
                {
                    return;
                }

                if (!(baseState["Resources"] is JObject resources))
                {
                    resources = new JObject();
                    baseState["Resources"] = resources;
                }

                var restored = baseState["PowerRestored"]?.Value<bool>() ?? false;
                resources["Power"] = restored ? 3 : 0;
            }
        }

        /// <summary>v12: 주간 식단 (FoodDiet·WaterDiet). 새 필드는 기본값(챙겨 먹는다)으로 채워진다.</summary>
        private sealed class V11ToV12 : ISaveMigration
        {
            public int FromVersion => 11;

            public void Migrate(JObject root)
            {
            }
        }

        /// <summary>
        /// v13: 야간 작업(ACT_NIGHT_WORK)을 없앴다 (Docs/CRAFTING_PROPOSAL.md C3).
        /// 이번 주 계획·지난주 계획·계획 프리셋에 남은 칸은 밤 휴식(ACT_REST_NIGHT)으로 바꾼다.
        /// </summary>
        private sealed class V12ToV13 : ISaveMigration
        {
            private const string Removed = "ACT_NIGHT_WORK";
            private const string Replacement = "ACT_REST_NIGHT";

            public int FromVersion => 12;

            public void Migrate(JObject root)
            {
                ReplaceInPlan(root["Plan"] as JObject);
                ReplaceInPlan(root["LastWeekPlan"] as JObject);
                if (root["PlanPresets"] is JArray presets)
                {
                    foreach (var preset in presets.OfType<JObject>())
                    {
                        if (preset["ActionIds"] is JArray ids)
                        {
                            for (var i = 0; i < ids.Count; i++)
                            {
                                if (ids[i].Type == JTokenType.String && ids[i].Value<string>() == Removed) ids[i] = Replacement;
                            }
                        }
                    }
                }
            }

            private static void ReplaceInPlan(JObject plan)
            {
                if (plan?["Slots"] is not JArray slots)
                {
                    return;
                }

                foreach (var slot in slots.OfType<JObject>())
                {
                    if (slot.Value<string>("ActionId") == Removed) slot["ActionId"] = Replacement;
                }
            }
        }

        /// <summary>
        /// v14: 제작 (Docs/CRAFTING_PROPOSAL.md 4.4절). 진행 중인 제작 Crafting(빈 값)과 교문 허수아비 Base.Scarecrow(0)를 넣는다.
        /// 계획 칸의 CraftLocked는 없으면 false라 따로 넣지 않는다.
        /// </summary>
        private sealed class V13ToV14 : ISaveMigration
        {
            public int FromVersion => 13;

            public void Migrate(JObject root)
            {
                if (root["Crafting"] == null)
                {
                    root["Crafting"] = new JObject();
                }

                if (root["Base"] is JObject baseState && baseState["Scarecrow"] == null)
                {
                    baseState["Scarecrow"] = 0;
                }
            }
        }

        /// <summary>
        /// v15: 끈 주머니 가방을 장바구니로 합침 (사용자 결정 2026-11-25). 레시피 ACT_CRAFT_BAG_SLING → ACT_CRAFT_BAG_TOTE,
        /// 아이템 ITEM_BAG_SLING → ITEM_BAG_TOTE, 깃발 CRAFTED_ACT_CRAFT_BAG_SLING → CRAFTED_ACT_CRAFT_BAG_TOTE.
        /// 계획·창고·장비·진행 중 제작·깃발 어디에 있든 문자열 값과 키 이름을 모두 바꾼다.
        /// </summary>
        /// <summary>
        /// v16: 식량 줄 (사용자 결정 2026-11-26). 살림 동료가 거둔 식량의 소수점 몫 Base.GardenCarry와
        /// 이번 주 거두지 못한 밭 식량 Base.GardenUnpicked(둘 다 0)를 넣는다.
        /// </summary>
        /// <summary>
        /// v18: 병 (Docs/PROPOSAL_ILLNESS.md). 주인공 Player.Illness(앓지 않음), 거점 Base.LastSpoiled·LastNoHeat(0·false),
        /// 1년의 기록 IllCount·IllDays·MedicineOnIllness(0). 옛 세이브는 아무도 앓지 않은 채로 시작한다.
        /// </summary>
        private sealed class V17ToV18 : ISaveMigration
        {
            public int FromVersion => 17;

            public void Migrate(JObject root)
            {
                if (root["Player"] is JObject player && player["Illness"] == null)
                {
                    player["Illness"] = new JObject();
                }

                if (root["Base"] is JObject baseState)
                {
                    if (baseState["LastSpoiled"] == null) baseState["LastSpoiled"] = 0;
                    if (baseState["LastNoHeat"] == null) baseState["LastNoHeat"] = false;
                }
            }
        }

        private sealed class V16ToV17 : ISaveMigration
        {
            public int FromVersion => 16;

            public void Migrate(JObject root)
            {
                // v17: 1년의 기록 묶음 (엔딩 판정용). 옛 세이브는 모두 0에서 시작한다
                if (root["Records"] == null)
                {
                    root["Records"] = new JObject();
                }
            }
        }

        /// <summary>
        /// v20 (질병 P3): 동료·선생님의 병 BodyState.Illness, 격리 NpcState.Isolated, 약 아끼기 SaveMedicine. 모두 기본값(앓지 않음·꺼짐)이라 옮길 것이 없다.
        /// </summary>
        private sealed class V19ToV20 : ISaveMigration
        {
            public int FromVersion => 19;

            public void Migrate(JObject root)
            {
            }
        }

        /// <summary>
        /// v21 (질병 P4): 병 상태에 민간요법 기록 IllnessState.Remedies·WarmWeek. 모두 기본값(쓴 것 없음)이라 옮길 것이 없다.
        /// </summary>
        private sealed class V20ToV21 : ISaveMigration
        {
            public int FromVersion => 20;

            public void Migrate(JObject root)
            {
            }
        }

        /// <summary>
        /// v22 (겨울 난방, 사용자 결정 2026-12-06): 고른 난방 Heating(쌀쌀하게), 거점의 이번 주 난방 Base.Heated·HeatedWeek(안 땜).
        /// 모두 기본값이라 옮길 것이 없다 — 옛 판이 겨울 주 한가운데였다면 다음 주 첫 칸부터 난방을 땐다.
        /// </summary>
        private sealed class V21ToV22 : ISaveMigration
        {
            public int FromVersion => 21;

            public void Migrate(JObject root)
            {
            }
        }

        /// <summary>
        /// v19: 방송 송출 카드(ACT_BROADCAST_*)를 없앴다 (사용자 결정 2026-12-03). 이번 주 계획·지난주 계획·계획 프리셋에 남은 칸은
        /// 밤 휴식(ACT_REST_NIGHT)으로 바꾸고, 방송 깃발(BROADCAST_ON_AIR·BROADCAST_REPLY)을 지운다. 지난 실행 횟수는 기록으로 남겨 둔다.
        /// </summary>
        private sealed class V18ToV19 : ISaveMigration
        {
            private const string RemovedPrefix = "ACT_BROADCAST_";
            private const string Replacement = "ACT_REST_NIGHT";
            private static readonly string[] RemovedFlags = { "BROADCAST_ON_AIR", "BROADCAST_REPLY" };

            public int FromVersion => 18;

            public void Migrate(JObject root)
            {
                ReplaceInPlan(root["Plan"] as JObject);
                ReplaceInPlan(root["LastWeekPlan"] as JObject);
                if (root["PlanPresets"] is JArray presets)
                {
                    foreach (var preset in presets.OfType<JObject>())
                    {
                        if (preset["ActionIds"] is JArray ids)
                        {
                            for (var i = 0; i < ids.Count; i++)
                            {
                                if (Removed(ids[i])) ids[i] = Replacement;
                            }
                        }
                    }
                }

                if (root["Flags"] is JArray flags)
                {
                    foreach (var flag in flags.Where(f => f.Type == JTokenType.String && RemovedFlags.Contains(f.Value<string>())).ToList())
                    {
                        flag.Remove();
                    }
                }
            }

            private static bool Removed(JToken token) =>
                token != null && token.Type == JTokenType.String && token.Value<string>().StartsWith(RemovedPrefix, System.StringComparison.Ordinal);

            private static void ReplaceInPlan(JObject plan)
            {
                if (plan?["Slots"] is not JArray slots)
                {
                    return;
                }

                foreach (var slot in slots.OfType<JObject>())
                {
                    if (Removed(slot["ActionId"])) slot["ActionId"] = Replacement;
                }
            }
        }

        private sealed class V15ToV16 : ISaveMigration
        {
            public int FromVersion => 15;

            public void Migrate(JObject root)
            {
                if (root["Base"] is JObject baseState)
                {
                    if (baseState["GardenCarry"] == null) baseState["GardenCarry"] = 0f;
                    if (baseState["GardenUnpicked"] == null) baseState["GardenUnpicked"] = 0f;
                }
            }
        }

        private sealed class V14ToV15 : ISaveMigration
        {
            private static readonly (string From, string To)[] Renames =
            {
                ("CRAFTED_ACT_CRAFT_BAG_SLING", "CRAFTED_ACT_CRAFT_BAG_TOTE"),
                ("ACT_CRAFT_BAG_SLING", "ACT_CRAFT_BAG_TOTE"),
                ("ITEM_BAG_SLING", "ITEM_BAG_TOTE"),
            };

            public int FromVersion => 14;

            public void Migrate(JObject root)
            {
                Walk(root);
            }

            private static string Rename(string value)
            {
                foreach (var (from, to) in Renames)
                {
                    if (value == from) return to;
                }

                return value;
            }

            private static void Walk(JToken token)
            {
                switch (token)
                {
                    case JObject obj:
                        foreach (var property in obj.Properties().ToList())
                        {
                            Walk(property.Value);
                            var name = Rename(property.Name);
                            if (name != property.Name && obj[name] == null)
                            {
                                property.Replace(new JProperty(name, property.Value));
                            }
                        }

                        break;
                    case JArray array:
                        for (var i = 0; i < array.Count; i++)
                        {
                            if (array[i].Type == JTokenType.String)
                            {
                                array[i] = Rename(array[i].Value<string>());
                            }
                            else
                            {
                                Walk(array[i]);
                            }
                        }

                        break;
                    case JValue value when value.Type == JTokenType.String:
                        var renamed = Rename(value.Value<string>());
                        if (renamed != value.Value<string>()) value.Value = renamed;
                        break;
                }
            }
        }
    }
}
