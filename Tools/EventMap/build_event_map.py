"""이벤트 분기 지도 만들기: 1~52주의 이벤트·탐험 조우·행동·코드 규칙·엔딩을 플래그로 이어 한 장의 대화형 HTML로.

사용 (저장소 루트에서):
    python Tools/EventMap/build_event_map.py [출력 경로]
기본 출력은 Builds/EventMap/event_map.html (git 제외). 브라우저로 열면 된다 (인터넷 없이 동작).

읽는 것
- Assets/_Project/Content/**/*.json : 이벤트(조건·시작 효과·선택지·연쇄·판정·비용·기기 조건), 행동 효과, 엔딩(막·또는 조건·변형),
  그 밖의 줄(후일담·코멘트·엔딩 꼬리 Lines)과 아이템 깃발(ReadFlag·LootFlag)은 점검용 '쓰는 곳'으로만
- Assets/_Project/Scripts/Editor/LocationBuilder.cs : 탐험 조우, 방 수색 깃발, 탐험이 켜는 깃발(옥상 등), 지역 CD
- Assets/_Project/Resources/Dialogue/**/*.yarn : 대사 첫 줄들과 선택지 문구 (#choice:ID), 대사 안의 flag("…")
- Assets/_Project/Localization/Source/ko.json : 엔딩 제목, 조우 문구, 행동 이름
- Assets/_Project/Scripts/**/*.cs : 코드가 켜는 플래그(문자열)와 깃발 접두어("CLUB_SCENE_" 등)

연결선
- flag : A가 켜는 플래그를 B의 조건(FlagsAll/FlagsAny, 엔딩의 또는 조건·변형)이 요구한다
- block : A가 켜는 플래그가 B의 조건(FlagsNone)을 막는다 (흐리게)
- then : 연쇄(ThenEventId / 선택지 NextEventId)
- npc : A가 동료 상태를 바꾸고 B가 그 상태를 요구한다
- clue : A가 단서를 주고 B(엔딩)가 단서 수를 본다
- rule : 코드 규칙(동아리·위기 이탈·CD·제작 등)이 이름에 사람·물건을 붙여 켜는 깃발 (예: CLUB_SCENE_{동료})
"""
import glob
import json
import os
import re
import sys

ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), '..', '..'))
PROJECT = os.path.join(ROOT, 'Assets', '_Project')
OUT = sys.argv[1] if len(sys.argv) > 1 else os.path.join(ROOT, 'Builds', 'EventMap', 'event_map.html')
TEMPLATE = os.path.join(os.path.dirname(__file__), 'event_map_template.html')

TOTAL_WEEKS = 52


def load_json(path):
    with open(path, encoding='utf-8-sig') as f:
        return json.load(f)


def read(path):
    with open(path, encoding='utf-8-sig') as f:
        return f.read()


# ── 문자열 표 ──
KO = {}
for _table in load_json(os.path.join(PROJECT, 'Localization', 'Source', 'ko.json')).values():   # 표마다 (UI 등) 키 → 문구
    if isinstance(_table, dict):
        KO.update(_table)


def ko(key, fallback=''):
    return KO.get(key, fallback)


# ── Yarn: 노드별 대사 첫 줄들과 선택지 문구 ──
YARN = {}
YARN_FLAGS = set()
for path in glob.glob(os.path.join(PROJECT, 'Resources', 'Dialogue', '**', '*.yarn'), recursive=True):
    text = read(path)
    YARN_FLAGS.update(re.findall(r'flag\(\s*"([A-Z0-9_]+)"\s*\)', text))
    for block in re.split(r'^===\s*$', text, flags=re.M):
        m = re.search(r'^title:\s*(\S+)', block, flags=re.M)
        if not m:
            continue
        body = block.split('---', 1)[1] if '---' in block else ''
        lines, options = [], {}
        for raw in body.splitlines():
            line = raw.strip()
            if not line or line.startswith('//') or line.startswith('<<'):
                continue
            o = re.match(r'->\s*(.*?)\s*#choice:(\w+)', line)
            if o:
                options.setdefault(o.group(2), o.group(1).strip())
                continue
            if line.startswith('->'):
                continue
            if len(lines) < 6 and raw.startswith(line[:1]) and not raw.startswith((' ', '\t')):
                lines.append(re.sub(r'\s*#\S+', '', line))
        YARN[m.group(1)] = {'lines': lines, 'options': options, 'file': os.path.relpath(path, PROJECT).replace('\\', '/')}

# ── 내용 파일 ──
events, actions, endings = [], [], []
# 그 밖의 줄·아이템에서 깃발을 켜거나 쓰는 곳 (점검용: 노드로 그리지 않는다)
other_produced, other_consumed = {}, {}


def note(table, flag, where):
    table.setdefault(flag, set()).add(where)


def walk_flags(o, where, in_node):
    """이벤트·행동·엔딩 밖의 데이터(Lines·아이템 등)에서 깃발 조건과 켜는 깃발을 모은다."""
    if isinstance(o, dict):
        for key in ('FlagsAll', 'FlagsAny', 'FlagsNone'):
            for f in o.get(key) or []:
                note(other_consumed, f, where)
        if o.get('Kind') in ('Flag', 'FlagCount') and isinstance(o.get('Key'), str):
            for f in o['Key'].split('|'):
                note(other_consumed, f, where)
        for f in o.get('SetFlags') or []:
            note(other_produced, f, where)
        for key, value in o.items():
            if isinstance(value, str) and re.fullmatch(r'[A-Z][A-Z0-9_]{2,}', value):
                if key in ('ReadFlag',):
                    note(other_produced, value, where)
                elif key in ('LootFlag', 'RequiresFlag', 'Flag', 'NotFlag'):
                    note(other_consumed, value, where)
            if key == 'NotFlags':
                for f in value or []:
                    note(other_consumed, f, where)
            walk_flags(value, where, in_node)
    elif isinstance(o, list):
        for value in o:
            walk_flags(value, where, in_node)


for path in sorted(glob.glob(os.path.join(PROJECT, 'Content', '**', '*.json'), recursive=True)):
    data = load_json(path)
    if not isinstance(data, dict):
        continue
    rel = os.path.relpath(path, PROJECT).replace('\\', '/')
    for ev in data.get('Events', []):
        ev['_file'] = rel
        events.append(ev)
    for act in data.get('Actions', []):
        act['_file'] = rel
        actions.append(act)
    for end in data.get('Endings', []):
        end['_file'] = rel
        endings.append(end)
    for key, value in data.items():
        if key not in ('Events', 'Actions', 'Endings'):
            walk_flags(value, f'{rel} · {key}', False)
for path in glob.glob(os.path.join(PROJECT, 'Resources', 'Art', '*.json')):
    rel = os.path.relpath(path, PROJECT).replace('\\', '/')
    try:
        walk_flags(load_json(path), rel, False)
    except ValueError:
        pass


def flags_set(effect):
    return list((effect or {}).get('SetFlags', []))


def flags_cleared(effect):
    return list((effect or {}).get('ClearFlags', []))


def npc_changes(effect):
    out = []
    for n in (effect or {}).get('Npcs', []) or []:
        if n.get('SetStatus'):
            out.append(f"{n['NpcId']}={n['SetStatus']}")
    return out


def clues(effect):
    return list((effect or {}).get('AddClues', []))


def signed(v):
    return f'{v:+g}' if isinstance(v, (int, float)) and not isinstance(v, bool) else str(v)


# 효과 칸 → 짧은 이름 (깃발·단서·동료 상태는 따로 보여 준다)
EFFECT_NAMES = {
    'Conscience': '양심', 'Threat': '기척', 'Defense': '보강', 'RaidStrength': '습격 세기', 'TeacherInfection': '선생님 감염',
    'TeacherReinfect': '선생님 재감염', 'IntrusionResponse': '침입 대응', 'TreatIllness': '병 고침', 'StartIllness': '병 시작',
    'StartIllnessSevere': '심한 병', 'IllnessCompanions': '동료 병', 'TreatIllnessAll': '모두 병 고침', 'IsolateIll': '앓는 사람 격리',
    'IllnessDaysShorten': '앓는 날 줄임',
}
NPC_FIELDS = {'Affinity': '호감', 'Stress': '스트레스', 'Satiety': '포만', 'Hydration': '수분'}


def effect_summary(effect):
    """선택지·시작 효과에서 깃발 밖의 변화를 짧은 줄로 (호감 +3, 식량 −1 …)."""
    out = []
    for key, value in (effect or {}).items():
        if value in (None, [], 0, '', False) or key in ('SetFlags', 'ClearFlags', 'AddClues', 'NextEventId'):
            continue
        if isinstance(value, list):
            for item in value:
                if not isinstance(item, dict):
                    continue
                if key == 'Npcs':
                    parts = [f"{NPC_FIELDS.get(k, k)} {signed(v)}" for k, v in item.items() if k not in ('NpcId', 'SetStatus') and v not in (None, 0, '')]
                    if parts:
                        out.append(f"{item.get('NpcId')}: {', '.join(parts)}")
                    continue
                label = next((v for k, v in item.items() if isinstance(v, str) and k not in ('LogKey',)), key)
                amount = next((v for k, v in item.items() if isinstance(v, (int, float)) and not isinstance(v, bool)), None)
                out.append(f"{label} {signed(amount)}" if amount is not None else str(label))
        elif isinstance(value, bool):
            out.append(EFFECT_NAMES.get(key, key))
        else:
            out.append(f"{EFFECT_NAMES.get(key, key)} {signed(value)}")
    return out


def check_summary(ch):
    """선택지의 판정 (기본 확률·능력치·숙련·희망)."""
    if not ch:
        return ''
    parts = [f"기본 {round((ch.get('BaseRate') or 0) * 100)}%"]
    for w in ch.get('StatWeights') or []:
        parts.append(f"{w.get('Stat')} ×{w.get('Weight')}")
    if ch.get('UsesProficiency'):
        parts.append(f"숙련 {ch.get('Proficiency', '')}")
    if ch.get('UsesHope'):
        parts.append('희망')
    return '판정: ' + ', '.join(parts)


def cond_summary(c):
    """조건을 사람이 읽는 짧은 줄들로."""
    if not c:
        return []
    out = []
    if c.get('WeekMin') or c.get('WeekMax'):
        out.append(f"주 {c.get('WeekMin') or 1}~{c.get('WeekMax') or TOTAL_WEEKS}")
    if c.get('Days'):
        out.append('요일 ' + ','.join(map(str, c['Days'])))
    if c.get('Phase'):
        out.append({'Day': '낮', 'Night': '밤'}.get(c['Phase'], c['Phase']))
    if c.get('Seasons'):
        out.append('계절 ' + ','.join(c['Seasons']))
    if c.get('Month'):
        out.append(f"{c['Month']}월 {c.get('DayOfMonth') or ''}일".replace(' 일', ''))
    if c.get('ActionCategories'):
        out.append('행동 분류 ' + ','.join(c['ActionCategories']))
    if c.get('ActionIds'):
        out.append('행동 ' + ','.join(c['ActionIds']))
    if c.get('FlagsAll'):
        out.append('필요: ' + ', '.join(c['FlagsAll']))
    if c.get('FlagsAny'):
        out.append('하나라도: ' + ', '.join(c['FlagsAny']))
    if c.get('FlagsNone'):
        out.append('없어야: ' + ', '.join(c['FlagsNone']))
    if c.get('CluesAll'):
        out.append('단서: ' + ', '.join(c['CluesAll']))
    for n in c.get('NpcStatuses', []) or []:
        out.append(f"동료 {n.get('NpcId')} = {n.get('Status')}")
    for ch in c.get('Checks') or []:
        out.append(f"{ch.get('Kind')} {ch.get('Key', '')} {ch.get('Op', '')} {ch.get('Value', '')}".strip())
    if c.get('AnyChecks'):
        out.append('또는: ' + ' / '.join(f"{ch.get('Kind')} {ch.get('Key', '')} {ch.get('Op', '')} {ch.get('Value', '')}".strip()
                                         for ch in c['AnyChecks']))
    if c.get('IsBirthday'):
        out.append('생일')
    return out


def check_flags(c):
    """조건의 Checks 안에서 깃발을 보는 것 (Kind Flag · FlagCount — Key는 |로 여럿)."""
    out = []
    for ch in (c or {}).get('Checks') or []:
        if ch.get('Kind') in ('Flag', 'FlagCount') and ch.get('Key'):
            out += ch['Key'].split('|')
    return out


# ── 학사력: 날짜·계절 조건을 주로 (CalendarRules.DateOf, BalanceConfig.StartMonth/StartDayOfMonth) ──
_balance = read(os.path.join(PROJECT, 'Scripts', 'Core', 'Definitions', 'BalanceConfig.cs'))
START_MONTH = int(re.search(r'StartMonth\s*=\s*(\d+)', _balance).group(1))
START_DAY = int(re.search(r'StartDayOfMonth\s*=\s*(\d+)', _balance).group(1))
DAYS_IN_MONTH = [31, 28, 31, 30, 31, 30, 31, 31, 30, 31, 30, 31]
SEASON_START = {'Spring': 1, 'Summer': 14, 'Autumn': 27, 'Winter': 40}


def date_of(week, day):
    month, date = START_MONTH, START_DAY + (week - 1) * 7 + (day - 1)
    while date > DAYS_IN_MONTH[month - 1]:
        date -= DAYS_IN_MONTH[month - 1]
        month = month % 12 + 1
    return month, date


def calendar_week(c):
    """조건이 처음 맞을 수 있는 주 (주 범위·날짜·계절 중 가장 늦은 것)."""
    w = c.get('WeekMin') or 1
    if c.get('Month'):
        for week in range(1, TOTAL_WEEKS + 1):
            hit = any(date_of(week, d)[0] == c['Month'] and (not c.get('DayOfMonth') or date_of(week, d)[1] == c['DayOfMonth']) for d in range(1, 8))
            if hit:
                w = max(w, week)
                break
    if c.get('Seasons'):
        w = max(w, min(SEASON_START.get(x, 1) for x in c['Seasons']))
    return w


# ── 줄(레인): 본편 → 사람 → 세력 → 마음 → 생활 → 무작위 → 규칙·행동 → 엔딩 세 막 ──
LANES = [
    ('A1', '1막 본편'), ('A2', '2막 본편'), ('A3', '3막 본편'), ('A4', '4막 본편'),
    ('TEACHER', '윤 선생님·밤 대화'), ('DH', '도현'), ('NURSE', '박 선생님'), ('BY', '송예지'), ('HR', '최하린'),
    ('SENIOR', '선배'), ('WANDER', '유랑자'), ('CAT', "고양이 '급식'"),
    ('SAGEORI', '사거리 파'), ('MART', '더불어 마트'), ('UBC', 'UBC'),
    ('MIND', '마음·가족'), ('CONSCIENCE', '양심의 무게'), ('CLUB', '동아리'),
    ('CAL', '학사 일정'), ('OUTING', '소풍·수학여행'), ('LIFE', '거점 생활·제작'),
    ('RND', '무작위·날씨·병'), ('RULE', '코드 규칙'), ('ACT', '행동'),
    ('END_RESCUE', 'Ⅰ 구조의 날'), ('END_REFLECTION', 'Ⅱ 돌아보는 밤'), ('END_FUTURE', 'Ⅲ 그 뒤의 나'), ('END_WHOLE', '배드·통짜 엔딩'),
]
LANE_KEYS = [k for k, _ in LANES]

# 사람 이름이 이벤트 ID에 들어간 꼴 → 그 사람의 줄 (개인 장면·동아리 장면·위기 이탈도 그 사람 줄에)
PERSON_LANE = [('DOHYEON', 'DH'), ('NURSE', 'NURSE'), ('BYSTANDER', 'BY'), ('RINGLEADER', 'HR'), ('SENIOR', 'SENIOR'),
               ('SURVIVOR', 'SENIOR'), ('WANDERER', 'WANDER'), ('TEACHER', 'TEACHER')]


def lane_of_event(eid):
    s = eid.replace('EVT_', '')
    if s.startswith(('BOND_', 'CLUB_BOND_', 'CRISIS_LEAVE_')):
        for key, lane in PERSON_LANE:
            if key in s:
                return lane
    for key, lane in [('SAGEORI', 'SAGEORI'), ('KANGCHEOL', 'SAGEORI'), ('MART', 'MART'), ('UBC', 'UBC'), ('DJ', 'UBC'), ('MINGYU', 'UBC'),
                      ('WANDERER', 'WANDER'), ('RINGLEADER', 'HR'), ('BYSTANDER', 'BY'), ('NURSE', 'NURSE'), ('_CAT', 'CAT')]:
        if key in s and not s.startswith(('CAL_', 'TALK_', 'SYS_', 'CRAFT_')):
            return lane
    for prefix, lane in [('DH_', 'DH'), ('NURSE_', 'NURSE'), ('BY_', 'BY'), ('HR_', 'HR'), ('PAIR_', 'HR'), ('SV_', 'SENIOR'),
                         ('NPC_SURVIVOR', 'SENIOR'), ('CAT_', 'CAT'), ('CAL_', 'CAL'), ('TALK_', 'TEACHER'), ('NIGHT_TEACHER', 'TEACHER'),
                         ('TEACHER', 'TEACHER'), ('MIND_', 'MIND'), ('FAM_', 'MIND'), ('FAVORITE', 'MIND'), ('ECHO', 'MIND'),
                         ('CONSCIENCE', 'CONSCIENCE'), ('CLUB_', 'CLUB'), ('OUTING_', 'OUTING'), ('TRIP_', 'OUTING'),
                         ('CRAFT_', 'LIFE'), ('ROOM_', 'LIFE'), ('BBS_', 'LIFE'), ('CD_', 'LIFE'), ('SYS_', 'LIFE'),
                         ('RND_', 'RND'), ('WX_', 'RND'), ('CRISIS_', 'RND'), ('NG_', 'A1'), ('A1_', 'A1'), ('A2_', 'A2'),
                         ('A3_', 'A3'), ('A4_', 'A4'), ('DAY_INTRUSION', 'RND')]:
        if s.startswith(prefix):
            return lane
    return 'RND'


ENDING_LANE = {'Rescue': 'END_RESCUE', 'Reflection': 'END_REFLECTION', 'Future': 'END_FUTURE', 'Whole': 'END_WHOLE'}
KIND_NAMES = {'Story': '이야기', 'Night': '밤', 'Calendar': '학사 일정', 'Random': '무작위', 'Crisis': '위기'}

nodes = {}


def add_node(nid, **kw):
    node = {'id': nid, 'kind': 'event', 'lane': 'RND', 'week': 0, 'weekMax': 0, 'produces': [], 'blocks': [], 'requires': [],
            'any': [], 'none': [], 'npcSet': [], 'npcNeed': [], 'clueSet': [], 'clueNeed': [], 'then': [], 'cond': [], 'choices': [],
            'lines': [], 'onShow': [], 'prefixes': [], 'variants': [], 'meta': {}}
    node.update(kw)
    nodes[nid] = node
    return node


# 이벤트
for ev in events:
    c = ev.get('Condition') or {}
    node = add_node(ev['Id'], kind='event', lane=lane_of_event(ev['Id']), week=calendar_week(c), weekMax=c.get('WeekMax') or 0,
                    requires=list(c.get('FlagsAll', [])) + check_flags(c), any=list(c.get('FlagsAny', [])), none=list(c.get('FlagsNone', [])),
                    npcNeed=[f"{n['NpcId']}={n['Status']}" for n in c.get('NpcStatuses', []) or []], clueNeed=list(c.get('CluesAll', [])),
                    cond=cond_summary(c))
    node['meta'] = {'파일': ev['_file'], '종류': KIND_NAMES.get(ev.get('Kind', ''), ev.get('Kind', '')), '우선순위': ev.get('Priority', 0),
                    '한 번만': ev.get('Once', True), 'Yarn 노드': ev.get('DialogueNode') or ev['Id']}
    if ev.get('CooldownWeeks'):
        node['meta']['다시 뜨기까지'] = f"{ev['CooldownWeeks']}주"
    if ev.get('Weight'):
        node['meta']['무게'] = ev['Weight']
    if ev.get('ReviewAct'):
        node['meta']['막 평가'] = f"{ev['ReviewAct']}막 ({ev.get('ReviewFromWeek', '')}주부터)"
    on_show = ev.get('OnShow') or {}
    node['onShow'] = flags_set(on_show) + ['동료 ' + x for x in npc_changes(on_show)] + ['단서 ' + x for x in clues(on_show)] + effect_summary(on_show)
    node['produces'] += flags_set(on_show)
    node['npcSet'] += npc_changes(on_show)
    node['clueSet'] += clues(on_show)
    if ev.get('ThenEventId'):
        node['then'].append(ev['ThenEventId'])
    yarn = YARN.get(ev.get('DialogueNode') or ev['Id'], {})
    node['lines'] = yarn.get('lines', [])
    if yarn.get('file'):
        node['meta']['대본'] = yarn['file']
    for ch in ev.get('Choices', []) or []:
        eff, fail = ch.get('Effect') or {}, ch.get('OnFailure') or {}
        sets = flags_set(eff) + [f for f in flags_set(fail) if f not in flags_set(eff)]
        node['produces'] += sets
        node['blocks'] += flags_cleared(eff)
        node['npcSet'] += npc_changes(eff)
        node['clueSet'] += clues(eff)
        nxt = ch.get('NextEventId') or eff.get('NextEventId')
        if nxt:
            node['then'].append(nxt)
        notes = []
        if ch.get('RequiresAppliance'):
            notes.append(f"기기 {ch['RequiresAppliance']}가 켜져 있어야")
        if ch.get('ShownWhenApplianceOff'):
            notes.append('기기가 꺼져 있을 때만 보임')
        if ch.get('Costs'):
            notes.append('비용: ' + ', '.join(f"{x.get('Resource')} {x.get('Amount')}" for x in ch['Costs']))
        if ch.get('HasCheck') and ch.get('Check'):
            notes.append(check_summary(ch['Check']))
        node['choices'].append({'id': ch['Id'], 'text': yarn.get('options', {}).get(ch['Id'], '') or ko(ch.get('TextKey', ''), ''),
                                'flags': flags_set(eff), 'npc': npc_changes(eff), 'cond': cond_summary(ch.get('Condition')) + notes,
                                'fx': effect_summary(eff), 'fail': effect_summary(fail) + [f'켬 {f}' for f in flags_set(fail)] if ch.get('HasCheck') else [],
                                'next': nxt or ''})
        # 선택지 조건의 플래그도 '쓰는' 플래그 (그 선택지를 열어 준다)
        node['any'] += [f for f in (ch.get('Condition') or {}).get('FlagsAll', []) if f not in node['requires']]

# 행동: 플래그를 켜는 것, 이벤트 조건(ActionIds)이 가리키는 것, 탐험(지역) 행동
referenced_actions = {a for ev in events for a in (ev.get('Condition') or {}).get('ActionIds', [])}
action_by_id = {a['Id']: a for a in actions}
for act in actions:
    eff = {}
    for key in ('Effect', 'OnSuccess', 'OnGreatSuccess'):
        for f in (act.get(key) or {}).get('SetFlags', []):
            if f not in eff.setdefault('SetFlags', []):
                eff['SetFlags'].append(f)
    craft = act.get('Craft') or {}
    for f in flags_set(craft) + ([craft['SetFlag']] if craft.get('SetFlag') else []):
        if f not in eff.setdefault('SetFlags', []):
            eff['SetFlags'].append(f)
    sets = flags_set(eff)
    if not sets and act['Id'] not in referenced_actions and not act.get('LocationId'):
        continue
    u = act.get('Unlock') or {}
    add_node(act['Id'], kind='action', lane='ACT', week=u.get('WeekMin') or 0, requires=list(u.get('FlagsAll', [])),
             any=list(u.get('FlagsAny', [])), none=list(u.get('FlagsNone', [])), produces=sets, cond=cond_summary(u),
             lines=[ko(f"{act['Id']}.name", ko(f"action.{act['Id']}.name", act['Id']))],
             meta={'파일': act['_file'], '분류': act.get('Category', ''), '지역': act.get('LocationId', '')})

# 탐험 조우 (LocationBuilder.cs)
builder = read(os.path.join(PROJECT, 'Scripts', 'Editor', 'LocationBuilder.cs'))


def brace_block(text, start):
    depth, i = 0, text.index('{', start)
    for j in range(i, len(text)):
        if text[j] == '{':
            depth += 1
        elif text[j] == '}':
            depth -= 1
            if depth == 0:
                return text[i:j + 1]
    return text[i:]


def str_list(block, name):
    m = re.search(name + r'\s*=\s*\{([^}]*)\}', block)
    return re.findall(r'"([^"]+)"', m.group(1)) if m else []


LOC_OF_FUNC = dict((f, loc) for loc, f in re.findall(r'Save\("(LOC_[A-Z_]+)",\s*(?:\w+\()*(\w+)\(\)', builder))
FUNC_STARTS = sorted((m.start(), m.group(1)) for m in re.finditer(r'(?:private|public)\s+static\s+LocationDef\s+(\w+)\s*\(', builder))


def location_at(pos):
    func = None
    for start, name in FUNC_STARTS:
        if start <= pos:
            func = name
    return LOC_OF_FUNC.get(func, '')


ENC_LANE = {'DOHYEON': 'DH', 'NURSE': 'NURSE', 'BYSTANDER': 'BY', 'RINGLEADER': 'HR', 'MART_GROUP': 'MART', 'SENIOR': 'SENIOR',
            'SURVIVOR': 'SENIOR', 'WANDERER': 'WANDER'}
for m in re.finditer(r'new EncounterDef\b', builder):
    block = brace_block(builder, m.end())
    head = block.split('Choices', 1)[0]
    id_match = re.search(r'\bId\s*=\s*"([^"]+)"', head)
    if not id_match:
        continue   # ID를 코드로 만드는 조우 (지역 CD 줍기 WithCd — 아래 '줍기' 노드)
    eid = id_match.group(1)
    nid = 'ENC_' + eid
    if nid in nodes:
        continue
    choices, produces, enc_clues = [], [], []
    for cm in re.finditer(r'new EncounterChoiceDef\b', block):
        cb = brace_block(block, cm.end())
        cid = re.search(r'Id\s*=\s*"([^"]+)"', cb).group(1)
        text_key = re.search(r'TextKey\s*=\s*"([^"]+)"', cb)
        sets = str_list(cb, 'SetFlags') + [f'ENC_{eid}_{cid}']
        produces += sets
        enc_clues += str_list(cb, 'AddClues')
        choices.append({'id': cid, 'text': ko(text_key.group(1)) if text_key else '', 'flags': sets, 'npc': [], 'cond': [], 'fx': [], 'fail': [], 'next': ''})
    prompt = re.search(r'PromptKey\s*=\s*"([^"]+)"', head)
    scene = re.search(r'SceneEventId\s*=\s*"([^"]+)"', head)
    lane = next((v for k, v in ENC_LANE.items() if k in eid), 'LIFE')
    node = add_node(nid, kind='encounter', lane=lane, requires=str_list(head, 'FlagsAll'), none=str_list(head, 'FlagsNone'),
                    produces=produces, clueSet=enc_clues, choices=choices, lines=[ko(prompt.group(1))] if prompt else [],
                    cond=cond_summary({'FlagsAll': str_list(head, 'FlagsAll'), 'FlagsNone': str_list(head, 'FlagsNone')}))
    node['location'] = location_at(m.start())
    node['meta'] = {'지역': node['location'], '정의': 'Scripts/Editor/LocationBuilder.cs', '그 자리 대화': re.search(r'DialogueNode\s*=\s*"([^"]+)"', head).group(1)
                    if 'DialogueNode' in head else '-', '후속 컷': scene.group(1) if scene else '-',
                    '현장에서 이어 치름': 'PlayEventInField = true' in head}

# 지역 CD (WithCd: 그 지역 방 안의 CD를 주우면 CD_0n)
for loc, cd, room in re.findall(r'Save\("(LOC_[A-Z_]+)",\s*WithCd\([^"]*"(CD_\d+)",\s*\d+,\s*"([A-Z0-9_]+)"', builder):
    node = add_node('PICK_' + cd, kind='search', lane='LIFE', produces=[cd], lines=[f'{loc}의 {room}에서 CD를 주우면 켜진다'],
                    meta={'지역': loc, '방': room, '정의': 'Scripts/Editor/LocationBuilder.cs (WithCd)'})
    node['location'] = loc

# 프롤로그 (질문 답이 켜는 플래그: 혈액형 모름 등)
prologue_flags, prologue_choices = [], []


def walk_prologue(o, path=''):
    if isinstance(o, dict):
        sets = flags_set(o.get('Effect')) + flags_set(o)
        if sets and o.get('Id'):
            prologue_flags.extend(sets)
            prologue_choices.append({'id': o['Id'], 'text': (path + ' ' + str(o.get('ProfileValue', ''))).strip(), 'flags': sets,
                                     'npc': [], 'cond': [], 'fx': [], 'fail': [], 'next': ''})
        for k, v in o.items():
            walk_prologue(v, o.get('ProfileField', path) if k != 'Effect' else path)
    elif isinstance(o, list):
        for v in o:
            walk_prologue(v, path)


prologue_path = os.path.join(PROJECT, 'Content', 'Story', 'prologue.json')
if os.path.exists(prologue_path):
    walk_prologue(load_json(prologue_path))
if prologue_flags:
    add_node('PROLOGUE', kind='action', lane='A1', week=1, produces=sorted(set(prologue_flags)), choices=prologue_choices,
             lines=['프롤로그: 주인공 정보 질문의 답이 켜는 플래그'], meta={'파일': 'Content/Story/prologue.json'})

# 방 수색 (그 방 상자를 처음 뒤지면 켜지는 플래그)
search_flags = set(re.findall(r'SearchFlag\s*=\s*"([^"]+)"', builder))
search_flags.update(re.findall(r'\{\s*"ROOM_[A-Z_]+"\s*,\s*"(SEARCHED_[A-Z_0-9]+)"\s*\}', builder))
for flag in sorted(search_flags):
    add_node('SEARCH_' + flag, kind='search', lane='LIFE', produces=[flag], lines=['탐험에서 그 방 상자를 처음 뒤지면 켜진다'],
             meta={'정의': 'Scripts/Editor/LocationBuilder.cs (문 SearchFlag)'})
# 탐험이 켜는 그 밖의 깃발 (옥상에 오르면 REACHED_ROOFTOP 등)
for field, flag in sorted(set(re.findall(r'\b(\w+Flag)\s*=\s*"([A-Z][A-Z0-9_]+)"', builder))):
    if field == 'SearchFlag' or flag in search_flags:
        continue
    add_node('EXPLORE_' + flag, kind='search', lane='LIFE', produces=[flag], lines=[f'탐험에서 켜진다 ({field})'],
             meta={'정의': f'Scripts/Editor/LocationBuilder.cs ({field})'})

# ── 코드 규칙: 코드가 이름을 붙여 켜는 깃발 (예: "CLUB_SCENE_" + 동료). 접두어는 C# 문자열에서 찾고, 이름·출처는 여기 표로 ──
code_strings, code_prefixes = set(), set()
for path in glob.glob(os.path.join(PROJECT, 'Scripts', '**', '*.cs'), recursive=True):
    if os.sep + 'Tests' + os.sep in path or os.sep + 'Editor' + os.sep in path:
        continue
    text = read(path)
    code_strings.update(re.findall(r'"([A-Z][A-Z0-9_]{2,})"', text))
    code_prefixes.update(p for p in re.findall(r'"([A-Z][A-Z0-9_]*_)"', text) if len(p) >= 4)
# 깃발이 아닌 접두어 (아이템·행동·방·지역 ID 조합)
code_prefixes -= {'ITEM_', 'ITEM_WEAPON_', 'ITEM_BAG_', 'ITEM_ARMOR_', 'ACT_TREAT_', 'ACT_EXP_DAY_', 'ACT_EXP_NIGHT_', 'ACT_BROADCAST_',
                  'ACT_CLUB_', 'LOC_', 'ROOM_', 'ROOM_DEEP_', 'TRAIT_', 'ENC_', 'PH_'}

RULES = [
    # (노드 ID, 이름, 켜는 접두어, 코드, 행동 접두어(이 행동을 하면 규칙이 돈다), 설명)
    ('RULE_CLUB', '동아리 활동', ['CLUB_WITH_', 'CLUB_SCENE_'], 'Core/Rules/ClubRules.cs', 'ACT_CLUB_',
     '같이 한 사람 CLUB_WITH_{동료}, 좋아하는 활동을 3번 하면 CLUB_SCENE_{동료} → 개인 장면'),
    ('RULE_CRISIS', '위기 이탈 예고', ['LEAVE_WARN_', 'LEAVE_CRISIS_'], 'Core/Rules/CrisisRules.cs', '',
     '주 결산에 호감 10 미만 동료 한 명 LEAVE_WARN_{동료}, 위기 주였으면 LEAVE_CRISIS_{동료}'),
    ('RULE_SPECIAL', '동료 특기', [], 'Core/Rules/SpecialRules.cs', '', 'SPECIAL_{동료} + 합류 + 호감 60이면 특기가 켜진다 (깃발을 쓰는 쪽)'),
    ('RULE_HOPE', '희망이 붙잡음', ['HOPE_HELD_'], 'Core/Rules/PrologueRules.cs (EchoRules)', '', '위기 이탈을 희망으로 막으면 HOPE_HELD_{동료}'),
    ('RULE_CD', 'CD 수집', ['CD_'], 'Core/Rules/CdRules.cs', '', '지역 CD를 주우면 CD_0n (위 "수색" 노드가 지역별 출처)'),
    ('RULE_CRAFT', '제작 완료', ['CRAFTED_'], 'Core/Rules/CraftRules.cs', 'ACT_CRAFT_', '제작이 끝나면 CRAFTED_{행동}'),
    ('RULE_ILLNESS', '병 처음 걸림', ['ILL_HAD_'], 'Core/Rules/IllnessRules.cs', '', '병에 처음 걸리면 ILL_HAD_{병} (독감·몸살 처음 = ILL_FIRST_COLD)'),
    ('RULE_EXIT', '탈출로 열어 둠', ['EXIT_OPEN_'], 'Core/Rules/ExitRules.cs', '', '쇠지렛대로 탈출로를 열면 EXIT_OPEN_{지역}'),
    ('RULE_PAIR', '동료끼리 장면', ['PAIR_'], 'Core', '', '동료 둘 사이 장면 깃발 PAIR_…'),
    ('RULE_CURE', '치료 시험', ['CURE_TEST_'], 'Core', '', '선생님 치료 시험 CURE_TEST_…'),
    ('RULE_RESTOCK', '상자 다시 참', ['RESTOCKED_'], 'Core', '', '매달 상자가 다시 차면 RESTOCKED_…'),
    ('RULE_PAPER', '논문 읽기', [], 'Core/Rules/PaperRules.cs', '', '귀환해 논문을 읽으면 그 논문의 ReadFlag (예: PAPER_NURSE_READ)'),
]
paper_flags = sorted(f for f, where in other_produced.items() if any('papers.json' in w for w in where))
for rid, name, prefixes, src, act_prefix, desc in RULES:
    produces = list(paper_flags) if rid == 'RULE_PAPER' else []
    node = add_node(rid, kind='rule', lane='RULE', produces=produces, prefixes=prefixes, lines=[desc],
                    meta={'이름': name, '코드': 'Scripts/' + src if '/' in src else src})
    node['actPrefix'] = act_prefix
# 표에 없는 코드 접두어는 '그 밖의 코드 규칙' 하나로
listed = {p for _, _, ps, _, _, _ in RULES for p in ps}
rest = sorted(p for p in code_prefixes if p not in listed and p not in ('SPECIAL_', 'SEARCHED_', 'SCOUT_', 'TRUTH_', 'CURE_', 'BONUS_'))
if rest:
    add_node('RULE_OTHER', kind='rule', lane='RULE', prefixes=rest, lines=['그 밖에 코드가 이름을 붙여 켜는 깃발'],
             meta={'이름': '그 밖의 코드 규칙', '접두어': ', '.join(rest)})

# 엔딩 (52주, 막별 줄)
for end in endings:
    c = end.get('Condition') or {}
    alts = end.get('AltConditions') or []
    clue_need = [ch['Key'] + '*' for ch in c.get('Checks', []) if ch.get('Kind') == 'ClueCount']
    cond = cond_summary(c) + ([f"종료 원인 {', '.join(end['EndCauses'])}"] if end.get('EndCauses') else [])
    alt_flags = []
    for i, alt in enumerate(alts):
        cond.append(f"또는 ({i + 1}): " + ' · '.join(cond_summary(alt)))
        alt_flags += list(alt.get('FlagsAll', [])) + check_flags(alt)
    variants = []
    for v in end.get('Variants') or []:
        vc = v.get('Condition') or {}
        variants.append({'id': v.get('Id', ''), 'cond': cond_summary(vc), 'flags': list(vc.get('FlagsAll', [])) + check_flags(vc)})
    act = end.get('Act') or 'Whole'
    add_node(end['Id'], kind='ending', lane=ENDING_LANE.get(act, 'END_WHOLE'), week=TOTAL_WEEKS,
             requires=list(c.get('FlagsAll', [])) + check_flags(c), any=list(c.get('FlagsAny', [])) + alt_flags,
             none=list(c.get('FlagsNone', [])), clueNeed=clue_need, cond=cond, variants=variants,
             lines=[t for t in (ko(k) for k in (end.get('CutKeys') or [])[:3]) if t],
             meta={'제목': ko(f"ending.{end['Id']}.title", end['Id']), '막': {'Rescue': 'Ⅰ 구조의 날', 'Reflection': 'Ⅱ 돌아보는 밤',
                   'Future': 'Ⅲ 그 뒤의 나'}.get(act, '통짜(배드)'), '분류': end.get('Category', ''), '우선순위': end.get('Priority', 0),
                   '점수': end.get('Score', 0), '파일': end['_file']})

# ── 연결선 ──
producers, npc_producers, clue_producers = {}, {}, {}
for n in nodes.values():
    for f in set(n['produces']):
        producers.setdefault(f, []).append(n['id'])
    for s in set(n['npcSet']):
        npc_producers.setdefault(s, []).append(n['id'])
    for cl in set(n['clueSet']):
        clue_producers.setdefault(cl, []).append(n['id'])
prefix_producers = [(p, n['id']) for n in nodes.values() for p in n['prefixes']]


def rule_sources(flag):
    """이 깃발을 이름 붙여 켜는 코드 규칙 (가장 긴 접두어)."""
    hits = [(len(p), rid) for p, rid in prefix_producers if flag.startswith(p)]
    if not hits:
        return []
    best = max(h[0] for h in hits)
    return [rid for length, rid in hits if length == best]


edges = []
seen = set()


def edge(a, b, kind, label):
    if a == b or a not in nodes or b not in nodes:
        return
    key = (a, b, kind, label)
    if key not in seen:
        seen.add(key)
        edges.append({'from': a, 'to': b, 'kind': kind, 'label': label})


consumed = set()
for n in nodes.values():
    for f in set(n['requires'] + n['any'] + [f for v in n['variants'] for f in v['flags']]):
        consumed.add(f)
        if f in producers:
            for p in producers[f]:
                edge(p, n['id'], 'flag', f)
        else:
            for r in rule_sources(f):
                edge(r, n['id'], 'rule', f)
    for f in set(n['none']):
        consumed.add(f)
        for p in producers.get(f, []):
            edge(p, n['id'], 'block', f)
    for s in set(n['npcNeed']):
        for p in npc_producers.get(s, []):
            edge(p, n['id'], 'npc', s)
    for need in n['clueNeed']:
        prefix = need.rstrip('*')
        for cl, ps in clue_producers.items():
            if (need.endswith('*') and cl.startswith(prefix)) or cl == need:
                for p in ps:
                    edge(p, n['id'], 'clue', cl)
    for t in n['then']:
        edge(n['id'], t, 'then', '연쇄')
    if n['kind'] == 'event':
        ev_cond = next((ev.get('Condition') or {} for ev in events if ev['Id'] == n['id']), {})
        for aid in ev_cond.get('ActionIds', []):
            edge(aid, n['id'], 'act', '그 행동을 할 때')
    if n['kind'] == 'encounter' and n.get('location'):
        for a in actions:
            if a.get('LocationId') == n['location']:
                edge(a['Id'], n['id'], 'act', '그 지역 탐험')
    if n['kind'] == 'rule' and n.get('actPrefix'):
        for aid in [a for a in nodes if a.startswith(n['actPrefix']) and nodes[a]['kind'] == 'action']:
            edge(aid, n['id'], 'act', '그 행동을 하면')
# 지역 CD 줍기 ← 그 지역 탐험 행동
for n in list(nodes.values()):
    if n['id'].startswith('PICK_') and n.get('location'):
        for a in actions:
            if a.get('LocationId') == n['location']:
                edge(a['Id'], n['id'], 'act', '그 지역 탐험')

# 조우 → 같은 자리 후속 컷 이벤트(그 자리 대화)
for n in nodes.values():
    if n['kind'] == 'encounter' and n['meta'].get('후속 컷', '-') != '-':
        edge(n['id'], n['meta']['후속 컷'], 'scene', '그 자리 대화 컷')

# ── 주 배치: 조건의 최소 주와, 필요한 플래그를 처음 켤 수 있는 주 중 늦은 쪽 (연쇄·그 자리 컷은 앞 노드와 같은 주 이후) ──
LANE_FLOOR = {}
for lane in ('A2', 'A3', 'A4'):
    weeks = [n['week'] for n in nodes.values() if n['lane'] == lane and n['kind'] == 'event' and n['week'] > 1]
    if weeks:
        LANE_FLOOR[lane] = min(weeks)
chain_in, act_in, rule_in = {}, {}, {}
for e in edges:
    if e['kind'] in ('then', 'scene'):
        chain_in.setdefault(e['to'], []).append(e['from'])
    if e['kind'] == 'act':
        act_in.setdefault(e['to'], []).append(e['from'])
    if e['kind'] == 'rule':
        rule_in.setdefault(e['to'], []).append(e['from'])
x = {nid: max(1, n['week'] or 1) for nid, n in nodes.items()}
for _ in range(80):
    changed = False
    for nid, n in nodes.items():
        if n['kind'] == 'ending':
            continue
        w = max(1, n['week'] or 1)
        for f in n['requires'] + n['npcNeed']:
            ps = producers.get(f) or npc_producers.get(f) or []
            ps = [p for p in ps if p != nid]
            if ps:
                w = max(w, min(x[p] for p in ps))
        if n['any']:
            ps = [p for f in n['any'] for p in producers.get(f, []) if p != nid]
            if ps and not n['requires']:
                w = max(w, min(x[p] for p in ps))
        for src in chain_in.get(nid, []):
            w = max(w, x[src])
        if act_in.get(nid):
            w = max(w, min(x[a] for a in act_in[nid]))
        w = max(w, LANE_FLOOR.get(n['lane'], 1))
        w = min(TOTAL_WEEKS, w)
        if w != x[nid]:
            x[nid] = w
            changed = True
    if not changed:
        break
for nid, n in nodes.items():
    n['x'] = x[nid]

# ── 점검: 아무도 켜지 않는 필요 플래그, 아무도 쓰지 않는 플래그 ──
orphans = []
for n in nodes.values():
    # FORCED_ONLY·SYSTEM_ONLY: 코드가 직접 띄우는 이벤트·행동에 일부러 거는 표시
    missing = [f for f in n['requires'] if f not in producers and f not in code_strings and f not in other_produced
               and not rule_sources(f) and f not in ('FORCED_ONLY', 'SYSTEM_ONLY')]
    if missing:
        orphans.append({'id': n['id'], 'flags': missing})


def code_reads(f):
    return f in code_strings or any(f.startswith(p) for p in code_prefixes | {'SPECIAL_', 'SCOUT_', 'TRUTH_'})


loose = [f for f in producers if f not in consumed and not f.startswith('ENC_')]
unused = sorted(f for f in loose if not code_reads(f) and f not in YARN_FLAGS and f not in other_consumed)
dialogue_only = sorted(f for f in loose if f in YARN_FLAGS)
lines_only = sorted(f for f in loose if f not in YARN_FLAGS and f in other_consumed)
lines_where = {f: sorted(other_consumed[f])[:3] for f in lines_only}
code_flags = sorted({f for n in nodes.values() for f in n['requires'] + n['any'] if f not in producers and f in code_strings})
rule_flags = sorted({f for n in nodes.values() for f in n['requires'] + n['any'] if f not in producers and rule_sources(f)})

data = {
    'lanes': [{'key': k, 'name': name} for k, name in LANES],
    'nodes': list(nodes.values()),
    'edges': edges,
    'checks': {'orphans': orphans, 'unused': unused, 'codeFlags': code_flags, 'ruleFlags': rule_flags, 'dialogueOnly': dialogue_only,
               'linesOnly': [{'flag': f, 'where': lines_where[f]} for f in lines_only]},
    'stats': {'events': sum(1 for n in nodes.values() if n['kind'] == 'event'), 'encounters': sum(1 for n in nodes.values() if n['kind'] == 'encounter'),
              'actions': sum(1 for n in nodes.values() if n['kind'] == 'action'), 'rules': sum(1 for n in nodes.values() if n['kind'] == 'rule'),
              'endings': sum(1 for n in nodes.values() if n['kind'] == 'ending'), 'edges': len(edges)},
}

template = open(TEMPLATE, encoding='utf-8').read()
html = template.replace('/*__DATA__*/null', json.dumps(data, ensure_ascii=False))
os.makedirs(os.path.dirname(OUT), exist_ok=True)
with open(OUT, 'w', encoding='utf-8') as f:
    f.write(html)
print(f"{OUT}\n노드 {len(nodes)} (이벤트 {data['stats']['events']}, 조우 {data['stats']['encounters']}, 행동 {data['stats']['actions']}, "
      f"규칙 {data['stats']['rules']}, 엔딩 {data['stats']['endings']}), 연결 {len(edges)}, 출처 없는 조건 {len(orphans)}, "
      f"안 쓰는 플래그 {len(unused)}, 줄에서만 쓰는 플래그 {len(lines_only)}")
