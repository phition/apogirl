using System;
using System.Linq;
using ApoGirl.Core.Definitions;
using ApoGirl.Core.Rules;
using ApoGirl.Presentation.Art;
using ApoGirl.Presentation.Text;
using ApoGirl.Systems.Session;
using UnityEngine.UIElements;

namespace ApoGirl.Presentation.Screens
{
    /// <summary>
    /// 전력 덧판 (2026-12-02 사용자 요청): 거점 서랍 왼쪽 가장자리, 보관함 탭 바로 아래의 "◀ 전력" 탭을 누르면 왼쪽으로 펼쳐진다.
    /// 발전 상태(용량·쓰는 중·여유)와 전력을 쓰는 기기 — 켜진 것·전력이 모자라 꺼진 것, 기기마다 드는 전력과 하는 일.
    /// 발전기를 복구하기 전에는 탭이 없다. 보관함 덧판과 한 번에 하나만 펼친다 (HubScreen이 잇는다).
    /// 글꼴은 거점 서랍(#drawer-right)의 USS를 따르니 KoreanFont.ApplyDeep을 쓰지 않는다.
    /// </summary>
    internal sealed class PowerAddonView
    {
        private readonly GameSession _session;
        private readonly VisualElement _drawer;
        private readonly VisualElement _addon;
        private readonly VisualElement _sheet;
        private readonly Button _tab;
        private readonly ScrollView _list;
        private string _shownKey;

        public PowerAddonView(VisualElement root, GameSession session)
        {
            _session = session;
            _drawer = root.Q("drawer-right");
            _addon = root.Q("base-power");
            _sheet = root.Q("base-power-sheet");
            _tab = root.Q<Button>("base-power-tab");
            _list = root.Q<ScrollView>("power-list");
            var title = root.Q<Label>("power-title");
            if (title != null)
            {
                title.text = Loc.T("power.title");
            }

            if (_tab != null)
            {
                _tab.clicked += () =>
                {
                    Expanded = !Expanded;
                    Sync();
                    Toggled?.Invoke();
                    Refresh();
                };
            }

            // 보관함 탭 바로 아래에 둔다 (보관함 탭 높이는 글자에 따라 정해진다)
            var storageAddon = root.Q("base-storage");
            var storageTab = root.Q("base-storage-tab");
            if (_addon != null && storageAddon != null && storageTab != null)
            {
                storageTab.RegisterCallback<GeometryChangedEvent>(_ =>
                {
                    var top = storageAddon.resolvedStyle.top + storageTab.layout.height + 10f;
                    if (!float.IsNaN(top) && Math.Abs(_addon.resolvedStyle.top - top) > 0.5f)
                    {
                        _addon.style.top = top;
                    }
                });
            }

            Sync();
        }

        public bool Expanded { get; private set; }

        /// <summary>펼치거나 접었다 (보관함 덧판을 접는 데 쓴다).</summary>
        public Action Toggled { get; set; }

        public void Collapse()
        {
            if (!Expanded)
            {
                return;
            }

            Expanded = false;
            Sync();
        }

        /// <summary>보관함 덧판이 펼쳐진 동안은 탭을 숨긴다 (펼친 보관함 판이 이 자리를 덮는다).</summary>
        public void SetCovered(bool covered)
        {
            _addon?.EnableInClassList("covered", covered);
        }

        private void Sync()
        {
            _sheet?.EnableInClassList("hidden", !Expanded);
            _addon?.EnableInClassList("expanded", Expanded);
            if (_tab != null)
            {
                _tab.text = Loc.T(Expanded ? "power.close" : "power.open");
                _tab.tooltip = Loc.T("power.hint");
            }
        }

        public void Refresh()
        {
            var state = _session.State;
            if (_addon == null || state == null)
            {
                return;
            }

            // 발전기를 복구하기 전에는 탭이 없다 (거점 상황판의 전력 칸과 같은 조건)
            var power = BaseForecast.Power(state, _session.Definitions.Balance);
            var shown = power.Restored || power.Capacity > 0;
            _addon.EnableInClassList("hidden", !shown);
            if (!shown && Expanded)
            {
                Expanded = false;
                Sync();
            }

            if (_list == null || !Expanded || (_drawer != null && _drawer.ClassListContains("closed")))
            {
                return;
            }

            var key = power.Restored + "|" + power.Broken + "|" + power.Capacity + "|" + power.Free + "|"
                      + string.Join(",", power.Appliances.Select(a => a.Id + (a.On ? "+" : "-")));
            if (key == _shownKey)
            {
                return;
            }

            _shownKey = key;
            _list.Clear();

            // ── 발전기 ──
            AddHead(Loc.T("power.head.generator"));
            var used = power.Appliances.Where(a => a.On).Sum(a => a.Power);
            var summary = new Label(Loc.F("power.summary", power.Capacity, used, power.Free));
            summary.AddToClassList("storage-chip");
            summary.EnableInClassList("zero", power.Broken);
            StoryArt.SetIcon(summary, StoryArt.Icon("res.Power"), 20f);
            var chips = new VisualElement();
            chips.AddToClassList("storage-chips");
            chips.Add(summary);
            _list.Add(chips);
            if (power.Broken)
            {
                AddNote(Loc.T("power.broken"), "warn");
            }

            // ── 기기: 켜진 것 → 꺼진 것 (표 순서 = 켜지는 차례) ──
            var balance = _session.Definitions.Balance;
            var defs = balance.Appliances ?? new ApplianceDef[0];
            if (power.Appliances.Count == 0)
            {
                AddHead(Loc.T("power.head.on"));
                AddNote(Loc.T("power.none"), "");
                return;
            }

            foreach (var on in new[] { true, false })
            {
                var rows = power.Appliances.Where(a => a.On == on).ToList();
                if (rows.Count == 0)
                {
                    continue;
                }

                AddHead(Loc.T(on ? "power.head.on" : power.Broken ? "power.head.stopped" : "power.head.off"));
                foreach (var appliance in rows)
                {
                    var row = new VisualElement();
                    row.AddToClassList("storage-row");
                    row.AddToClassList("power-row");
                    row.EnableInClassList("off", !on);
                    var name = new Label(Loc.T("appliance." + appliance.Id));
                    name.AddToClassList("storage-name");
                    row.Add(name);
                    var cost = new Label(Loc.F("power.cost", appliance.Power));
                    cost.AddToClassList("storage-note");
                    cost.EnableInClassList("equipped", on);
                    row.Add(cost);
                    _list.Add(row);

                    var effect = Effect(defs.FirstOrDefault(d => d.Id == appliance.Id), balance);
                    if (!string.IsNullOrEmpty(effect))
                    {
                        AddNote(effect, "power-effect");
                    }
                }
            }

            if (power.Appliances.Any(a => !a.On) && !power.Broken)
            {
                AddNote(Loc.T("power.order"), "");
            }
        }

        /// <summary>기기가 하는 일: 냉장고는 부패 문턱, 설비 기기는 제작 칸과 같은 효과 문구 (craft.effect.{깃발}), 없으면 power.effect.{ID}.</summary>
        private static string Effect(ApplianceDef def, BalanceConfig balance)
        {
            if (def == null)
            {
                return null;
            }

            if (def.FoodSpoilageBonus > 0)
            {
                return Loc.F("power.effect.spoil", def.FoodSpoilageBonus);
            }

            return (string.IsNullOrEmpty(def.Flag) ? null : CraftUi.FlagEffect(def.Flag, balance))
                   ?? Loc.Lookup(Loc.UiTable, "power.effect." + def.Id);
        }

        private void AddHead(string text)
        {
            var head = new Label(text);
            head.AddToClassList("storage-head");
            _list.Add(head);
        }

        private void AddNote(string text, string extraClass)
        {
            var note = new Label(text);
            note.AddToClassList("storage-note");
            if (!string.IsNullOrEmpty(extraClass))
            {
                note.AddToClassList(extraClass);
            }

            _list.Add(note);
        }
    }
}
