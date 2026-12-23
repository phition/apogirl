using System;
using System.Collections.Generic;
using ApoGirl.Core.Definitions;
using UnityEngine;

namespace ApoGirl.Exploration.Runtime
{
    /// <summary>
    /// 탐험 그림 표 (Resources/Art/exploration_art.json): 지역·방 성격에 따라 어떤 그림을 쓸지 데이터로 정한다.
    /// - 벽(방 안·복도·복도에서 보이는 방 바깥벽), 문·출구, 컨테이너(상자·책상 등), 조우 물건, 장식(바닥·벽에 흩어 놓는 소품).
    /// - 표에 없거나 그 그림이 아직 없으면 예전 규칙(ContainerSprite 등)과 코드 그림으로 돌아간다.
    /// 주인공 장비 차림(옷·무기별 그림 접두어)과 가방을 붙일 자리(프레임마다 등 위치)도 여기서 찾는다.
    /// </summary>
    public static partial class ExplorationArt
    {
        [Serializable]
        private sealed class WallRule
        {
            public string Location = "";
            public string Template = "";
            public string Key = "";

            /// <summary>
            /// 방마다 다른 벽지 색조 (#RRGGBB, 그림에 곱한다 — 흰색 = 그대로). 방 ID로 하나를 고른다: 같은 벽지 그림이라도
            /// 어떤 집은 누렇게 바랬고 어떤 집은 푸르스름하다. 비면 그림 그대로. 방 안쪽 벽(Interior) 줄에서만 읽는다.
            /// </summary>
            public string[] Tints = Array.Empty<string>();
        }

        [Serializable]
        private sealed class DoorRule
        {
            public string Location = "";
            public string Template = "";
            public string Closed = "";
            public string Open = "";
        }

        [Serializable]
        private sealed class ExitRule
        {
            public string Location = "";
            public string Open = "";
            public string Locked = "";
        }

        [Serializable]
        private sealed class ContainerRule
        {
            public string Location = "";
            public string Template = "";
            public string Id = "";
            public string Kind = "";
            public string Key = "";
        }

        [Serializable]
        private sealed class EncounterRule
        {
            public string Id = "";
            public string Key = "";
        }

        [Serializable]
        public sealed class DecorRule
        {
            public string Location = "";

            /// <summary>"" = 복도, "*" = 모든 방, 그 밖에는 방 템플릿 ID에 들어 있는 글자.</summary>
            public string Template = "";
            public string[] Floor = Array.Empty<string>();
            public string[] Wall = Array.Empty<string>();

            /// <summary>유닛당 놓을 확률에 가까운 값 (0.1 = 10유닛에 하나쯤).</summary>
            public float FloorDensity = 0.1f;
            public float WallDensity = 0.08f;

            /// <summary>
            /// 방마다 다른 분위기 (비면 위 목록 하나로): 방 ID로 하나를 골라 그 묶음의 장식만 쓴다 — 같은 지역·같은 템플릿이라도
            /// 어떤 방은 살림집, 어떤 방은 피난 흔적처럼 달라 보인다. 묶음의 목록이 비면 위 목록을, 밀도가 0이면 위 밀도를 쓴다.
            /// </summary>
            public DecorTheme[] Themes = Array.Empty<DecorTheme>();

            /// <summary>그 방(seed)에 쓸 규칙: 분위기 묶음이 있으면 하나를 골라 덮어쓴 사본.</summary>
            public DecorRule For(int seed)
            {
                if (Themes == null || Themes.Length == 0)
                {
                    return this;
                }

                var theme = Themes[(seed & 0x7fffffff) % Themes.Length];
                return new DecorRule
                {
                    Location = Location, Template = Template,
                    Floor = theme.Floor != null && theme.Floor.Length > 0 ? theme.Floor : Floor,
                    Wall = theme.Wall != null && theme.Wall.Length > 0 ? theme.Wall : Wall,
                    FloorDensity = theme.FloorDensity > 0f ? theme.FloorDensity : FloorDensity,
                    WallDensity = theme.WallDensity > 0f ? theme.WallDensity : WallDensity,
                };
            }
        }

        [Serializable]
        public sealed class DecorTheme
        {
            /// <summary>표를 읽는 사람을 위한 이름 (코드는 쓰지 않는다).</summary>
            public string Name = "";
            public string[] Floor = Array.Empty<string>();
            public string[] Wall = Array.Empty<string>();
            public float FloorDensity;
            public float WallDensity;
        }

        /// <summary>
        /// 바깥 길(진입로·탈출로)의 전경 한 겹: 투명 배경이 있는 마을·도시 그림을 가로로 이어 붙인다 (왼쪽 아래 기준, 픽셀 아트 PPU 그대로).
        /// Parallax: 0 = 길과 함께 움직임(가까움), 1 = 카메라에 붙어 안 움직임(아주 멂). Order가 클수록 앞.
        /// </summary>
        [Serializable]
        public sealed class OutdoorLayer
        {
            public string Key = "";
            public float Y;
            public float Parallax;
            public string Tint = "#FFFFFF";
            public int Order = -8;
        }

        /// <summary>바깥 길 전경: Route "ENTRY"(진입로)·"ESCAPE"(탈출로), Location이 비면 모든 지역, 쉼표로 여럿 (위에서부터 맞는 첫 줄).</summary>
        [Serializable]
        public sealed class OutdoorRule
        {
            public string Location = "";
            public string Route = "";
            public string Sky = "#8FA0B0";
            public OutdoorLayer[] Layers = Array.Empty<OutdoorLayer>();

            /// <summary>길가 낮은 담벼락 그림 (보도 포함, 전경 겹들 앞). 비면 담벼락 없이.</summary>
            public string Wall = "";
            public float WallY = 0.15f;
            public string WallTint = "#FFFFFF";
        }

        [Serializable]
        private sealed class ArtMap
        {
            public OutdoorRule[] Outdoor = Array.Empty<OutdoorRule>();
            public WallRule[] Interior = Array.Empty<WallRule>();
            public WallRule[] Corridor = Array.Empty<WallRule>();
            public WallRule[] RoomOutside = Array.Empty<WallRule>();
            public DoorRule[] Doors = Array.Empty<DoorRule>();
            public ExitRule[] Exits = Array.Empty<ExitRule>();
            public ContainerRule[] Containers = Array.Empty<ContainerRule>();
            public EncounterRule[] Encounters = Array.Empty<EncounterRule>();
            public DecorRule[] Decor = Array.Empty<DecorRule>();
            public CombatRule Combat = new CombatRule();

            /// <summary>적대 생존자 겉모습 (그림 접두어 {이름}_idle_·walk_·run_·hit_·pushed_·stun_, 처음 자리에서 쉬는 그림이 있으면 sit_(앉아 담배) 또는 phone_(서서 폰)). 사람마다 판 시드로 하나를 고른다.</summary>
            public string[] SurvivorLooks = Array.Empty<string>();

            /// <summary>지역마다 다른 생존자 겉모습 (정수장 = 군인). 위에서부터 Location(지역 ID에 든 글자)이 맞는 첫 줄을 쓰고, 없으면 SurvivorLooks.</summary>
            public SurvivorPlaceRule[] SurvivorPlaces = Array.Empty<SurvivorPlaceRule>();

            /// <summary>앉아 쉬던 생존자가 일어나는 알아챔 정도 (0~1).</summary>
            public float SurvivorStandAwareness = 0.15f;

            /// <summary>
            /// 좀비 겉모습 섞기: 종류(Kind)는 그대로 두고 그림만 다른 접두어(zombie_{Look}_)를 쓴다 — 소리·기절 별 자리·능력치는 종류를 따른다.
            /// 위에서부터 종류·지역이 맞고 그림이 있는 줄의 확률(Chance)을 차례로 쌓아, 좀비마다 판 시드로 굴린 값이 드는 줄의 겉모습.
            /// </summary>
            public ZombieLookRule[] ZombieLooks = Array.Empty<ZombieLookRule>();

            /// <summary>가방 종류마다 메는 방식. 줄이 없는 종류는 배낭처럼 등 뒤 겹에 붙인다.</summary>
            public BagRule[] Bags = Array.Empty<BagRule>();
        }

        /// <summary>가방 메는 방식 한 줄 (그림 bag_{Kind}): 장바구니는 가까운 쪽 어깨에 걸어 몸 앞에 그린다.</summary>
        [Serializable]
        public sealed class BagRule
        {
            public string Kind = "";

            /// <summary>몸 앞 겹에 그린다 (어깨에 건 가방).</summary>
            public bool Front;

            /// <summary>몸통 기울기를 따르는 정도 (1 = 배낭처럼 그대로, 0 = 늘 곧게 매달림).</summary>
            public float Tilt = 1f;

            /// <summary>가방 바닥이 발밑에서 이 높이(유닛) 아래로 내려가지 않는다.</summary>
            public float Floor;

            /// <summary>짧은 끈 그림({가방 키}_short)을 쓰는 낮은 자세의 동작 이름.</summary>
            public string[] ShortPoses = Array.Empty<string>();
        }

        /// <summary>좀비 겉모습 한 줄. Location은 지역 ID에 든 글자(쉼표로 여럿, 비면 어디서나).</summary>
        [Serializable]
        public sealed class ZombieLookRule
        {
            public string Kind = "";
            public string Location = "";
            public string Look = "";
            public float Chance = 0.5f;
        }

        /// <summary>
        /// 그 종류의 좀비가 이 지역에서 쓸 겉모습 (exploration_art.json ZombieLooks). roll은 0~1 — 좀비마다 판 시드로 굴린 값.
        /// 맞는 줄이 없거나 굴린 값이 어느 줄에도 들지 않으면 종류 이름 그대로.
        /// </summary>
        public static string ZombieLook(string kind, string locationId, double roll)
        {
            var sum = 0.0;
            foreach (var rule in Map.ZombieLooks ?? Array.Empty<ZombieLookRule>())
            {
                if (rule == null || rule.Kind != kind || string.IsNullOrEmpty(rule.Look) || !HasPixel("zombie_" + rule.Look + "_walk_0"))
                {
                    continue;
                }

                if (!string.IsNullOrEmpty(rule.Location) && !Array.Exists(rule.Location.Split(','), part => Has(locationId, part.Trim())))
                {
                    continue;
                }

                sum += Mathf.Clamp01(rule.Chance);
                if (roll < sum)
                {
                    return rule.Look;
                }
            }

            return kind;
        }

        /// <summary>앉아 쉬던 생존자가 일어나는 알아챔 정도 (exploration_art.json SurvivorStandAwareness).</summary>
        public static float SurvivorStandAwareness => Map.SurvivorStandAwareness;

        /// <summary>지역마다 다른 적대 생존자 겉모습 한 줄 (exploration_art.json SurvivorPlaces).</summary>
        [Serializable]
        public sealed class SurvivorPlaceRule
        {
            public string Location = "";
            public string[] Looks = Array.Empty<string>();
        }

        /// <summary>
        /// 그 지역 적대 생존자의 겉모습 후보. 지역 줄(SurvivorPlaces)이 있으면 그 줄, 없으면 SurvivorLooks.
        /// 그림이 없는 것은 빼고, 다 빠지면 "survivor".
        /// </summary>
        public static IReadOnlyList<string> SurvivorLooks(string locationId)
        {
            foreach (var rule in Map.SurvivorPlaces ?? Array.Empty<SurvivorPlaceRule>())
            {
                if (rule == null || string.IsNullOrEmpty(rule.Location) || locationId == null || !locationId.Contains(rule.Location))
                {
                    continue;
                }

                var here = WithArt(rule.Looks);
                if (here.Count > 0)
                {
                    return here;
                }
            }

            var looks = WithArt(Map.SurvivorLooks);
            if (looks.Count == 0)
            {
                looks.Add("survivor");
            }

            return looks;
        }

        private static List<string> WithArt(string[] looks)
        {
            var found = new List<string>();
            foreach (var look in looks ?? Array.Empty<string>())
            {
                if (!string.IsNullOrEmpty(look) && HasPixel(look + "_walk_0"))
                {
                    found.Add(look);
                }
            }

            return found;
        }

        [Serializable]
        public sealed class ImpactEntry
        {
            /// <summary>무기 그림 토큰 (bat·pipe·baton·mop …).</summary>
            public string Weapon = "";

            /// <summary>공격 동작 진행도(0~1) 중 맞는 순간. 16프레임 휘두르기면 8번째 프레임 = 0.5.</summary>
            public float At = 0.5f;

            /// <summary>이 무기의 타격 이펙트 그림 접두어 (fx_hit_heavy_ …). 비면 DefaultFx.</summary>
            public string Fx = "";

            /// <summary>
            /// 공격 프레임을 돌리는 차례 (비면 0..n 고르게). 들어 올리기를 줄이고 머리 위에서 잠깐 멈췄다가
            /// 내려치기를 길게 보여 주려고 쓴다. At은 이 차례 안의 진행도다.
            /// </summary>
            public int[] Frames = Array.Empty<int>();

            /// <summary>
            /// 무기를 손에 겹쳐 그릴 때 쓰는 공격 몸 그림 토큰 (swing = 두 손 돌려 치기, strike = 한 손, thrust = 찌르기 → player_{옷}_swing_attack_n).
            /// 무기마다 꼭 적는다 — 비면 무기도 공격하는 몸도 나오지 않는다 (점검 PlayMode WeaponOverlayTests).
            /// </summary>
            public string Body = "";

            /// <summary>긴 자루(대걸레)면 true: 팔을 따라 흔들지 않고, 바닥에 닿지 않는 각도(손 자리 표의 Pole)로 든다.</summary>
            public bool Pole;
        }

        /// <summary>
        /// 타격 연출: 공격은 그림에서 무기가 닿는 순간에 판정하고, 그때 맞은 자리에 타격 이펙트를 띄운다.
        /// 이펙트 그림 fx_hit_0..n(파일 수로 셈)이 있으면 그것을 한 번 돌리고, 없으면 코드 그림(흰 십자 번쩍임).
        /// </summary>
        [Serializable]
        public sealed class CombatRule
        {
            public ImpactEntry[] ImpactAt = Array.Empty<ImpactEntry>();
            public float DefaultImpactAt = 0.5f;
            public string DefaultFx = "fx_hit_";
            public float FxFramesPerSecond = 24f;
            public float FxHeight = 1.1f;
            public float FxScale = 1f;

            /// <summary>기절한 좀비·생존자 머리 위에서 도는 별 그림 접두어 (fx_dizzy_0..n, 파일 수로 셈). 그림이 없으면 예전 노란 게이지.</summary>
            public string DizzyFx = "fx_dizzy_";
            public float DizzyFramesPerSecond = 12.5f;

            /// <summary>
            /// 별 그림 밑변의 높이 (발 기준, 유닛)와 머리 쪽으로 옮길 가로 거리 (오른쪽을 볼 때, 유닛).
            /// 기절 동작은 고개를 앞으로 숙여 머리가 몸 가운데에서 비켜나 있고 종류마다 머리 높이도 달라, DizzyOffsets에 그 종류가 있으면 그것.
            /// </summary>
            public float DizzyHeight = 1.3f;
            public float DizzyX;
            public DizzyOffsetEntry[] DizzyOffsets = Array.Empty<DizzyOffsetEntry>();
        }

        /// <summary>종류(zombie_{Kind}_ · survivor)별 기절 별 자리.</summary>
        [Serializable]
        public sealed class DizzyOffsetEntry
        {
            public string Kind = "";
            public float Height;
            public float X;
        }

        /// <summary>그 종류의 기절 별 자리: 밑변 높이(발 기준)와 머리 쪽 가로 거리 (오른쪽을 볼 때, 유닛).</summary>
        public static Vector2 DizzyOffset(string kind)
        {
            var combat = Combat;
            foreach (var entry in combat.DizzyOffsets)
            {
                if (entry != null && entry.Kind == kind)
                {
                    return new Vector2(entry.X, entry.Height);
                }
            }

            return new Vector2(combat.DizzyX, combat.DizzyHeight);
        }

        /// <summary>타격 연출 설정 (exploration_art.json의 Combat).</summary>
        public static CombatRule Combat => Map.Combat ?? new CombatRule();

        /// <summary>그 무기의 맞는 순간 (공격 동작 진행도 0~1).</summary>
        public static float ImpactAt(string weaponToken)
        {
            var combat = Combat;
            foreach (var entry in combat.ImpactAt)
            {
                if (entry.Weapon == weaponToken)
                {
                    return Mathf.Clamp01(entry.At);
                }
            }

            return Mathf.Clamp01(combat.DefaultImpactAt);
        }

        /// <summary>그 무기의 공격 프레임 차례 (없으면 빈 배열 = 고르게).</summary>
        public static int[] AttackFrames(string weaponToken)
        {
            foreach (var entry in Combat.ImpactAt)
            {
                if (entry.Weapon == weaponToken && entry.Frames != null)
                {
                    return entry.Frames;
                }
            }

            return Array.Empty<int>();
        }

        // ── 무기 겹치기: 맨손 몸 그림 위에 무기와 쥔 주먹을 한 겹씩 더 그린다 (가방처럼) ──

        /// <summary>
        /// 그 차림을 무기 겹치기로 그리면 공격하는 몸 접두어(player_{옷}_swing_), 아니면 null (무기가 안 보인다).
        /// 표(Combat.ImpactAt[].Body)에 적힌 무기이고, 그 옷의 공격 몸·맨손 그림과 무기 그림이 다 있을 때만.
        /// </summary>
        public static string OverlayAttackPrefix(string armor, string weapon)
        {
            var entry = Array.Find(Combat.ImpactAt, found => found.Weapon == weapon);
            if (entry == null || string.IsNullOrEmpty(entry.Body) || !HasPixel($"weapon_{weapon}_0"))
            {
                return null;
            }

            var prefix = $"player_{armor}_{entry.Body}_";
            return HasPixel(prefix + "attack_0") && HasPixel($"player_{armor}_none_idle_0") ? prefix : null;
        }

        /// <summary>쥔 주먹 그림 키: 그 옷의 것(fist_{옷} — 반소매·장갑)이 있으면 그것, 없으면 fist_skin.</summary>
        public static string FistKey(string armor) => HasPixel("fist_" + armor) ? "fist_" + armor : "fist_skin";

        /// <summary>
        /// 무기를 쥔 손 자리: 그 프레임에서 주먹 가운데(발 기준, 오른쪽을 볼 때의 유닛)와 무기 방향 그림 번호(0 = 앞, 15도씩 위로, 24~ = 공격 프레임 전용).
        /// 표(player_hands.json, 화소 단위)에 없으면 false — 무기를 숨긴다 (수색·숨기·잠듦).
        /// </summary>
        public static bool TryGetHand(string spriteKey, string weapon, out HandPose pose)
        {
            if (_hands == null)
            {
                _hands = new Dictionary<string, HandEntry>();
                var asset = Resources.Load<TextAsset>("Art/ExplorationPixel/player_hands");
                var file = asset != null ? JsonUtility.FromJson<HandFile>(asset.text) : null;
                if (file != null)
                {
                    foreach (var entry in file.Frames)
                    {
                        _hands[entry.Key] = entry;
                    }
                }
            }

            if (spriteKey != null && _hands.TryGetValue(spriteKey, out var found))
            {
                pose = new HandPose
                {
                    Position = new Vector2(found.X, found.Y) / PixelsPerUnit,
                    Direction = IsPole(weapon) ? found.Pole : found.Angle,
                    TwoHanded = found.Two,
                    BackHand = new Vector2(found.X2, found.Y2) / PixelsPerUnit,
                };
                return true;
            }

            pose = default;
            return false;
        }

        private static bool IsPole(string weapon) => Array.Exists(Combat.ImpactAt, found => found.Weapon == weapon && found.Pole);

        /// <summary>무기를 쥔 손 자리 (유닛, 오른쪽을 볼 때).</summary>
        public struct HandPose
        {
            public Vector2 Position;

            /// <summary>무기 방향 그림 번호 (weapon_{무기}_{번호}): 0~23 = 15도씩, 24~ = 돌려 치기 프레임마다 짧아 보이는 모습.</summary>
            public int Direction;

            /// <summary>두 손으로 쥔 프레임이면 뒤쪽 손의 주먹도 BackHand에 그린다.</summary>
            public bool TwoHanded;

            public Vector2 BackHand;
        }

        [Serializable]
        private sealed class HandEntry
        {
            public string Key = "";
            public int X;
            public int Y;
            public int Angle;
            public int Pole;
            public bool Two;
            public int X2;
            public int Y2;
        }

        [Serializable]
        private sealed class HandFile
        {
            public HandEntry[] Frames = Array.Empty<HandEntry>();
        }

        private static Dictionary<string, HandEntry> _hands;

        /// <summary>그 무기의 타격 이펙트 그림 접두어 (그림이 없으면 기본 fx_hit_).</summary>
        public static string HitFxPrefix(string weaponToken)
        {
            var combat = Combat;
            var fallback = string.IsNullOrEmpty(combat.DefaultFx) ? "fx_hit_" : combat.DefaultFx;
            foreach (var entry in combat.ImpactAt)
            {
                if (entry.Weapon == weaponToken && !string.IsNullOrEmpty(entry.Fx) && HasPixel(entry.Fx + "0"))
                {
                    return entry.Fx;
                }
            }

            return fallback;
        }

        [Serializable]
        private sealed class AnchorEntry
        {
            public string Key = "";
            public float X;
            public float Y;
            public float Angle;

            /// <summary>그 프레임에서 발이 그림 바닥보다 떠 있는 높이 (유닛). 이만큼 내려 그려 발을 바닥에 붙인다.</summary>
            public float Lift;
        }

        [Serializable]
        private sealed class AnchorFile
        {
            public AnchorEntry[] Frames = Array.Empty<AnchorEntry>();
        }

        private static ArtMap _artMap;
        private static Dictionary<string, AnchorEntry> _anchors;

        private static ArtMap Map
        {
            get
            {
                if (_artMap == null)
                {
                    var asset = Resources.Load<TextAsset>("Art/exploration_art");
                    _artMap = asset != null ? JsonUtility.FromJson<ArtMap>(asset.text) ?? new ArtMap() : new ArtMap();
                }

                return _artMap;
            }
        }

        private static bool Has(string text, string part) => string.IsNullOrEmpty(part) || (!string.IsNullOrEmpty(text) && text.Contains(part));

        private static string MappedWall(WallRule[] rules, string locationId, string templateId)
        {
            foreach (var rule in rules)
            {
                if (Has(locationId, rule.Location) && Has(templateId, rule.Template) && Get(rule.Key) != null)
                {
                    return rule.Key;
                }
            }

            return null;
        }

        /// <summary>그 방(seed)의 벽지 색조: 표의 Interior 줄 Tints 중 하나, 없으면 흰색(그대로).</summary>
        public static Color InteriorTint(string templateId, string locationId, int seed)
        {
            foreach (var rule in Map.Interior)
            {
                if (Has(locationId, rule.Location) && Has(templateId, rule.Template) && Get(rule.Key) != null)
                {
                    if (rule.Tints == null || rule.Tints.Length == 0)
                    {
                        return Color.white;
                    }

                    var hex = rule.Tints[(seed & 0x7fffffff) % rule.Tints.Length];
                    return ColorUtility.TryParseHtmlString(hex, out var color) ? color : Color.white;
                }
            }

            return Color.white;
        }

        /// <summary>방 안쪽 벽: 표(방 템플릿·지역) → 예전 규칙.</summary>
        public static string InteriorWall(string templateId, string locationId)
        {
            return MappedWall(Map.Interior, locationId, templateId) ?? InteriorWall(templateId);
        }

        /// <summary>복도에서 보이는 방 바깥벽.</summary>
        public static string RoomOutsideWall(string locationId, string templateId)
        {
            return MappedWall(Map.RoomOutside, locationId, templateId) ?? "wall_room_outside";
        }

        /// <summary>문 그림 (지역·방 성격별). 없으면 door_closed / door_open.</summary>
        public static string Door(string locationId, string templateId, bool open)
        {
            foreach (var rule in Map.Doors)
            {
                if (Has(locationId, rule.Location) && Has(templateId, rule.Template))
                {
                    var key = open ? rule.Open : rule.Closed;
                    if (Get(key) != null)
                    {
                        return key;
                    }
                }
            }

            return open ? "door_open" : "door_closed";
        }

        /// <summary>출구 그림 (지역별). 없으면 prop_exit / prop_exit_locked.</summary>
        public static string Exit(string locationId, bool locked)
        {
            foreach (var rule in Map.Exits)
            {
                if (Has(locationId, rule.Location))
                {
                    var key = locked ? rule.Locked : rule.Open;
                    if (Get(key) != null)
                    {
                        return key;
                    }
                }
            }

            return locked ? "prop_exit_locked" : "prop_exit";
        }

        /// <summary>컨테이너 그림: 표(지역·방·ID 앞글자·종류)에 맞는 첫 줄. 없으면 null (예전 규칙을 쓴다).</summary>
        public static string Container(string locationId, string templateId, ContainerDef container)
        {
            var kind = container.Kind.ToString();
            foreach (var rule in Map.Containers)
            {
                if (Has(locationId, rule.Location) && Has(templateId, rule.Template)
                    && (string.IsNullOrEmpty(rule.Id) || container.Id.StartsWith(rule.Id, StringComparison.Ordinal))
                    && (string.IsNullOrEmpty(rule.Kind) || rule.Kind == kind)
                    && (!string.IsNullOrEmpty(rule.Template) || !string.IsNullOrEmpty(rule.Id) || string.IsNullOrEmpty(container.SpriteKey))
                    && Get(rule.Key) != null)
                {
                    return rule.Key;
                }
            }

            return null;
        }

        /// <summary>조우 물건 그림 (조우 ID). 없으면 null.</summary>
        public static string Encounter(string encounterId)
        {
            foreach (var rule in Map.Encounters)
            {
                if (rule.Id == encounterId && Get(rule.Key) != null)
                {
                    return rule.Key;
                }
            }

            return null;
        }

        /// <summary>바깥 길 전경 규칙: 진입로(entry) 또는 탈출로. 맞는 첫 줄, 없으면 null (예전 벽·코드 건물 윤곽).</summary>
        public static OutdoorRule Outdoor(string locationId, bool entry)
        {
            var route = entry ? "ENTRY" : "ESCAPE";
            foreach (var rule in Map.Outdoor)
            {
                // Location은 쉼표로 여러 지역을 적을 수 있다 ("RESIDENTIAL,PHARMACY")
                var place = string.IsNullOrEmpty(rule.Location) || Array.Exists(rule.Location.Split(','), part => Has(locationId, part.Trim()));
                if (place && (string.IsNullOrEmpty(rule.Route) || rule.Route == route))
                {
                    return rule;
                }
            }

            return null;
        }

        /// <summary>장식 규칙: templateId가 null이면 복도. 맞는 첫 줄.</summary>
        public static DecorRule Decor(string locationId, string templateId)
        {
            foreach (var rule in Map.Decor)
            {
                if (!Has(locationId, rule.Location))
                {
                    continue;
                }

                if (templateId == null ? string.IsNullOrEmpty(rule.Template) : rule.Template == "*" || (!string.IsNullOrEmpty(rule.Template) && templateId.Contains(rule.Template)))
                {
                    return rule;
                }
            }

            return null;
        }

        // ── 주인공 장비 차림 ──

        /// <summary>아이템 ID에서 그림 이름 조각을 뽑는다 (ITEM_WEAPON_BAT → bat). 비면 fallback.</summary>
        public static string ItemToken(string itemId, string itemPrefix, string fallback)
        {
            // 그림을 빌려 쓰는 아이템(제작 C10)은 standing_map.json ItemLooks 표가 먼저다
            return ApoGirl.Presentation.Screens.StandingConfig.LookToken(itemId, itemPrefix, fallback);
        }

        /// <summary>
        /// 주인공 몸 그림 접두어: player_{옷}_none_ (예: player_padding_none_). 무기는 따로 겹친다.
        /// 그 옷 그림이 없으면 교복 → 코드 그림(player_) 순서로 물러난다.
        /// </summary>
        public static string PlayerPrefix(string armor)
        {
            foreach (var prefix in new[] { $"player_{armor}_none_", "player_uniform_none_" })
            {
                if (HasPixel(prefix + "idle_0") || HasPixel(prefix + "idle"))
                {
                    return prefix;
                }
            }

            return "player_";
        }

        /// <summary>가방 색 (그림 bag_{종류}_{색}).</summary>
        public static readonly string[] BagColors = { "brown", "blue", "pink", "red", "yellow", "green" };

        /// <summary>가방 그림 키: 판의 시드로 색을 하나 고른다 (그 색 그림이 없으면 기본 그림 bag_{종류}).</summary>
        public static string BagKey(string kind, int seed)
        {
            var colored = $"bag_{kind}_{BagColors[(seed & 0x7fffffff) % BagColors.Length]}";
            return Get(colored) != null ? colored : "bag_" + kind;
        }

        /// <summary>그 종류의 메는 방식 (exploration_art.json Bags). 줄이 없으면 null = 등에 멘다.</summary>
        public static BagRule BagStyle(string kind)
        {
            return Array.Find(Map.Bags ?? Array.Empty<BagRule>(), rule => rule != null && rule.Kind == kind);
        }

        /// <summary>주인공 프레임에 맞는 가방 그림: 낮은 자세(ShortPoses)면 짧은 끈 그림, 그 그림이 없으면 원래 그림.</summary>
        public static Sprite BagSprite(string bagKey, BagRule rule, string playerFrameKey)
        {
            var end = playerFrameKey?.LastIndexOf('_') ?? -1;
            var start = end > 0 ? playerFrameKey.LastIndexOf('_', end - 1) : -1;
            if (rule != null && start >= 0)
            {
                foreach (var pose in rule.ShortPoses)
                {
                    if (pose.Length == end - start - 1 && string.CompareOrdinal(playerFrameKey, start + 1, pose, 0, pose.Length) == 0)
                    {
                        return Get(bagKey + "_short") ?? Get(bagKey);
                    }
                }
            }

            return Get(bagKey);
        }

        /// <summary>
        /// 가방을 붙일 자리: 그 프레임에서 등 위치(발 기준, 오른쪽을 볼 때의 유닛)와 몸통 기울기(도).
        /// 표(Resources/Art/ExplorationPixel/player_anchors.json)에 없으면 false.
        /// </summary>
        public static bool TryGetBackAnchor(string spriteKey, out Vector2 position, out float angle)
        {
            LoadAnchors();
            if (spriteKey != null && _anchors.TryGetValue(spriteKey, out var found))
            {
                position = new Vector2(found.X, found.Y);
                angle = found.Angle;
                return true;
            }

            position = default;
            angle = 0f;
            return false;
        }

        /// <summary>주인공 프레임의 발 높이 (유닛, 표에 없으면 0): 공격·대걸레 그림처럼 발이 그림 바닥보다 뜬 프레임을 바닥에 붙일 때 쓴다.</summary>
        public static float FootLift(string spriteKey)
        {
            LoadAnchors();
            return spriteKey != null && _anchors.TryGetValue(spriteKey, out var found) ? found.Lift : 0f;
        }

        private static void LoadAnchors()
        {
            if (_anchors == null)
            {
                _anchors = new Dictionary<string, AnchorEntry>();
                var asset = Resources.Load<TextAsset>("Art/ExplorationPixel/player_anchors");
                var file = asset != null ? JsonUtility.FromJson<AnchorFile>(asset.text) : null;
                if (file != null)
                {
                    foreach (var entry in file.Frames)
                    {
                        _anchors[entry.Key] = entry;
                    }
                }
            }
        }

        /// <summary>프레임이 여러 장 있으면(key_0, key_1 …) 그 그림을 돌려 가며 보여 주는 부품을 붙인다 (숨 쉬는 조우 인물 등).</summary>
        public static void Animate(GameObject view, string key, float framesPerSecond)
        {
            if (view == null)
            {
                return;
            }

            var count = FrameCount(key + "_", 0);
            var renderer = view.GetComponent<SpriteRenderer>();
            if (renderer == null || !HasPixel(key + "_0") || count < 2)
            {
                return;
            }

            var frames = new Sprite[count];
            for (var i = 0; i < count; i++)
            {
                frames[i] = Get(key + "_" + i);
            }

            var flipbook = view.AddComponent<SpriteFlipbook>();
            flipbook.Frames = frames;
            flipbook.FramesPerSecond = framesPerSecond;
            flipbook.Offset = (view.name.GetHashCode() & 0xff) / 255f * count;
        }
    }

    /// <summary>스프라이트 프레임을 일정한 빠르기로 돌려 보여 준다.</summary>
    public sealed class SpriteFlipbook : MonoBehaviour
    {
        public Sprite[] Frames = Array.Empty<Sprite>();
        public float FramesPerSecond = 6f;
        public float Offset;

        private SpriteRenderer _renderer;

        private void Awake()
        {
            _renderer = GetComponent<SpriteRenderer>();
        }

        private void Update()
        {
            if (_renderer == null || Frames.Length == 0)
            {
                return;
            }

            _renderer.sprite = Frames[(int)(Time.time * FramesPerSecond + Offset) % Frames.Length];
        }
    }
}
