#!/usr/bin/env python3
"""Turns the recordings in a replay folder into one Markdown page about balance and how the games were played.

    python3 tools/replay/report.py <replay folder> [--version 0.7.5] [--region vale] > report.md

Needs nothing but Python 3.8. The recordings are only read.
"""
import argparse
import collections
import json
import pathlib
import sys


def read(path):
    """The lines of one recording. A game that crashed can end in the middle of a line."""
    lines = []
    with open(path, encoding='utf-8') as file:
        for text in file:
            try:
                lines.append(json.loads(text))
            except json.JSONDecodeError:
                break
    return lines if lines and lines[0].get('e') == 'game' else None


class Game:
    """One playthrough, with everything from the recordings it continues."""

    def __init__(self, name, files):
        self.name = name
        self.head = files[name][0]
        self.lines, self.clock, self.missing = self.gather(name, files)
        self.end = next((l for l in reversed(self.lines) if l['e'] == 'end'), {})
        self.result = self.end.get('result', 'cut off')
        self.seconds = max(l['t'] for l in self.lines)
        totals = [l for l in self.lines if l['e'] == 'totals']
        self.monsters = next((l['monsters'] for l in reversed(totals) if 'monsters' in l), {})
        self.totals = next((l for l in reversed(totals) if 'kingdom' in l), {'hired': 0, 'fallen': 0, 'kingdom': {}})
        self.kingdom = self.totals['kingdom']

    def gather(self, name, files, seen=()):
        head, own = files[name][0], files[name][1:]
        own = [l for l in own if l.get('p', head['player']) == head['player']]
        clock = collections.Counter()
        for line in own:
            if line['e'] == 'end':
                clock.update(line.get('real seconds at', {}))
        before = head.get('continues')
        if not before:
            return own, clock, not head['totals complete']
        if before not in files or before in seen:
            return own, clock, True
        lines, earlier, missing = self.gather(before, files, (*seen, name))
        return [l for l in lines if l['t'] <= head['t'] and l['e'] not in ('end', 'hero')] + own, clock + earlier, missing

    def all(self, what):
        return [l for l in self.lines if l['e'] == what]


def games_in(folder, version, region):
    files = {}
    for path in sorted(pathlib.Path(folder).glob('*.jsonl')):
        lines = read(path)
        if lines:
            files[path.name] = lines
        else:
            print(f'{path.name} is not a recording and was skipped.', file=sys.stderr)
    # a game that was stopped and loaded again counts once, in its last recording
    went_on = {lines[0].get('continues') for lines in files.values()}
    finished = {name for name, lines in files.items() if lines[-1].get('result') in ('won', 'lost')}
    games = [Game(name, files) for name in files if name not in went_on or name in finished]
    return [g for g in games if (not version or g.head['version'] == version) and (not region or g.head['region'] == region)]


def table(heads, rows):
    print('| ' + ' | '.join(heads) + ' |')
    print('|' + '---|' * len(heads))
    for row in rows:
        print('| ' + ' | '.join('-' if v is None else f'{v:,.1f}' if isinstance(v, float) else str(v) for v in row) + ' |')
    print()


def share(part, whole):
    return None if not whole else f'{100 * part / whole:.0f}%'


def per(amount, by):
    return None if not by else amount / by


def mean(values):
    values = [v for v in values if v is not None]
    return per(sum(values), len(values))


def top(counter, n=5, total=None):
    total = total or sum(counter.values())
    return ', '.join(f'{k} {100 * v / total:.0f}%' for k, v in counter.most_common(n)) if total else '-'


def clock(seconds):
    return None if seconds is None else f'{int(seconds) // 60}:{int(seconds) % 60:02}'


def show_games(games):
    print('## Games\n')
    rows = []
    for g in games:
        m = g.seconds / 60
        rows.append([g.name + (' (*)' if g.missing else ''), g.head['version'], g.head['region name'], g.head['mode'], g.result, m, sum(g.clock.values()) / 60 if g.clock else None, g.totals['hired'], g.totals['fallen'],
                     g.end.get('lairs left', '-'), per(sum(g.kingdom.get('GoldIn', {}).values()), m)])
    table(['Recording', 'Version', 'Region', 'Mode', 'Result', 'Game minutes', 'Real minutes', 'Heroes hired', 'Fallen', 'Lairs left', 'Treasury income a minute'], rows)
    if any(g.missing for g in games):
        print('(*) Goes on from a save whose recording is missing, so its early part is not in these numbers.\n')
    ended = [g for g in games if g.result in ('won', 'lost')]
    print(f'{len(ended)} of {len(games)} games were played to the end, and {sum(g.result == "won" for g in ended)} of those were won.\n')


def show_play(games):
    print('## How they were played\n')
    rows = []
    for g in games:
        built = [f"{l['key']} {clock(l['t'])}" for l in g.all('order') if l['do'] == 'Build' and 'refused' not in l]
        keep = [l['t'] for l in g.all('upgraded') if l['building'] == 'Crown Keep']
        faith = next((l['key'] for l in g.all('order') if l['do'] == 'ChooseFaith'), None)
        rows.append([g.name, ', '.join(built[:8]), clock(keep[0]) if keep else None, clock(keep[1]) if len(keep) > 1 else None, faith])
    table(['Recording', 'First buildings', 'Keep tier 2', 'Keep tier 3', 'Faith'], rows)

    done, refused, spent = collections.Counter(), collections.Counter(), collections.Counter()
    for g in games:
        for l in g.all('order'):
            if 'refused' in l:
                refused[f"{l['do']}: {l['refused']}"] += 1
            else:
                done[l['do']] += 1
        spent.update(g.kingdom.get('GoldOut', {}))
    minutes = sum(g.seconds for g in games) / 60
    table(['Order', 'Times', 'Per 10 minutes', 'Gold spent', 'Share of spending'], [[k, n, 10 * per(n, minutes), f'{spent[k]:,.0f}', share(spent[k], sum(spent.values()))] for k, n in done.most_common()])
    if refused:
        print('Orders the game refused: ' + ', '.join(f'{k} ({n})' for k, n in refused.most_common(10)) + '\n')
    speeds, looked, powers = collections.Counter(), collections.Counter(), collections.Counter()
    for g in games:
        speeds.update(g.clock)
        looked.update(g.end.get('looked at', {}))
        powers.update(l['key'] for l in g.all('order') if l['do'] == 'CastPower' and 'refused' not in l)
    print(f'- Real time at each speed: {top(speeds)}')
    print(f'- Clicked on most: {top(looked, 8)}')
    print(f'- God powers cast: {", ".join(f"{k} {n}" for k, n in powers.most_common()) or "none"}\n')


def show_money(games):
    print('## The town\'s gold\n')
    coffers, lost, people, buildings = (collections.Counter() for _ in range(4))
    for g in games:
        coffers.update(g.kingdom.get('Coffers', {}))
        lost.update(g.kingdom.get('GoldLost', {}))
        people.update(g.kingdom.get('TownsfolkLost', {}))
        buildings.update((l['building'], l['by']) for l in g.all('building lost'))
    table(['Where it came from', 'Gold', 'Share'], [[k, f'{v:,.0f}', share(v, sum(coffers.values()))] for k, v in coffers.most_common(12)])
    print(f'- Lost before it reached the Keep: {", ".join(f"{k} {v:,.0f}" for k, v in lost.most_common()) or "nothing"}')
    print(f'- Townsfolk killed: {", ".join(f"{k} {v}" for k, v in people.most_common()) or "none"}')
    print(f'- Buildings lost: {", ".join(f"{b} to {by} {n}" for (b, by), n in buildings.most_common(10)) or "none"}\n')


def add_up(into, more):
    for key, value in more.items():
        if isinstance(value, dict):
            into.setdefault(key, collections.Counter()).update(value)
        elif not isinstance(value, str):
            into[key] = into.get(key, 0) + value


def show_classes(games):
    whole, split = {}, {}
    for g in games:
        for name, tally in g.kingdom.get('Classes', {}).items():
            add_up(whole.setdefault(tally['Class'], {}), tally)
            if name != tally['Class']:
                add_up(split.setdefault(f"{name} ({tally['Class']})", {}), tally)
    order = sorted(whole, key=lambda c: -whole[c].get('Seconds', 0))
    of = lambda c, key: whole[c].get(key, 0)
    total = lambda t, key: sum(t.get(key, {}).values())

    def fighting(t, name):
        hours = t.get('Seconds', 0) / 3600
        return [name, hours, per(t.get('Fallen', 0), hours), per(total(t, 'Kills'), hours), per(total(t, 'DamageTo'), hours * 60), per(total(t, 'DamageFrom'), hours * 60), per(t.get('Healing', 0), hours * 60), per(total(t, 'Xp'), hours * 60), per(total(t, 'Gold'), hours * 60)]

    print('## Classes\n')
    print('Rates are for the time heroes of the class were alive. Few hero-hours mean shaky numbers.\n')
    heads = ['Hero-hours', 'Deaths an hour', 'Kills an hour', 'Damage a minute', 'Damage taken a minute', 'Healing a minute', 'Experience a minute', 'Gold a minute']
    table(['Class', 'Hired', 'Fallen'] + heads, [[c, of(c, 'Hired'), of(c, 'Fallen')] + fighting(whole[c], c)[1:] for c in order])
    if split:
        print('Subclasses, from level 10 on:\n')
        table(['Subclass'] + heads, [fighting(split[s], s) for s in sorted(split, key=lambda s: -split[s].get('Seconds', 0))])

    print('### Leveling\n')
    print('Average minutes from being hired to reaching a level, and how many heroes got there. Only heroes who got there count, so high levels look faster than they are.\n')
    levels = [3, 5, 8, 10, 15, 20]
    rows = []
    for c in order:
        row = [c]
        for level in map(str, levels):
            n = whole[c].get('Reached', {}).get(level, 0)
            row.append(f"{whole[c]['SecondsToReach'][level] / n / 60:.1f} ({n})" if n else None)
        rows.append(row)
    table(['Class'] + [f'Level {n}' for n in levels], rows)

    print('### Gold and time\n')
    table(['Class', 'Average purse', 'Time with 100+ gold', 'Why it is not spent', 'Gold from', 'Time spent'],
          [[c, per(of(c, 'PurseSeconds'), of(c, 'Seconds')), share(total(whole[c], 'Hoarding'), of(c, 'Seconds')), top(whole[c].get('Hoarding', collections.Counter()), 2), top(whole[c].get('Gold', collections.Counter()), 4),
            top(whole[c].get('Doing', collections.Counter()), 5)] for c in order])

    bought, paid = collections.Counter(), collections.Counter()
    for t in whole.values():
        bought.update(t.get('Bought', {}))
        paid.update(t.get('SpentOn', {}))
    when = collections.defaultdict(list)
    for g in games:
        for l in g.all('bought'):
            when[l['item']].append((l['t'], l['level']))
    print('### What heroes buy\n')
    table(['Item', 'Bought', 'Gold', 'Share of spending', 'Average minute', 'Average level'],
          [[i, bought[i], f'{v:,.0f}', share(v, sum(paid.values())), per(mean([t for t, _ in when[i]]) or 0, 60) if when[i] else None, mean([n for _, n in when[i]])] for i, v in paid.most_common()])


def show_monsters(games):
    all_of = {}
    for g in games:
        for name, tally in g.monsters.items():
            add_up(all_of.setdefault(name, {}), tally)
    fell = [l for g in games for l in g.all('fell')]
    print('## Hero deaths\n')
    by = collections.defaultdict(list)
    for l in fell:
        by[l['by']].append(l)
    table(['Killed by', 'Deaths', 'Share', 'Average hero level', 'Average killer level', 'Monsters near', 'Other heroes near', 'Classes'],
          [[k, len(d), share(len(d), len(fell)), mean([l['level'] for l in d]), mean([l['by level'] for l in d]), mean([l['monsters near'] for l in d]), mean([l['heroes near'] for l in d]), top(collections.Counter(l['class'] for l in d), 3)]
           for k, d in sorted(by.items(), key=lambda i: -len(i[1]))[:20]])
    print(f'- What they were doing: {top(collections.Counter(l.get("doing", "Nothing") for l in fell))}')
    print(f'- Gold that died with them: {sum(l["purse"] for l in fell):,.0f}\n')
    print('## Monsters\n')
    get = lambda n, key: all_of[n].get(key, 0)
    table(['Monster', 'Appeared', 'Killed', 'Heroes killed', 'Heroes killed per 100 lost', 'Damage to heroes', 'Damage to the town', 'Killed by'],
          [[n, get(n, 'Hatched') + get(n, 'Evolved'), get(n, 'Killed'), get(n, 'HeroesKilled'), per(100 * get(n, 'HeroesKilled'), get(n, 'Killed')), f"{get(n, 'DamageToHeroes'):,.0f}", f"{get(n, 'DamageToTown'):,.0f}",
            top(all_of[n].get('KilledBy', collections.Counter()), 3)] for n in sorted(all_of, key=lambda n: (-get(n, 'HeroesKilled'), -get(n, 'DamageToHeroes')))])


def main():
    options = argparse.ArgumentParser(description=__doc__, formatter_class=argparse.RawDescriptionHelpFormatter)
    options.add_argument('folder')
    options.add_argument('--version', help='only games recorded with this version')
    options.add_argument('--region', help='only games in this region (vale, frost, ember or gloom)')
    options = options.parse_args()
    if hasattr(sys.stdout, 'reconfigure'):
        sys.stdout.reconfigure(encoding='utf-8')
    games = games_in(options.folder, options.version, options.region)
    if not games:
        sys.exit('There are no recordings to report on.')
    print('# Hollowmere: recorded games\n')
    versions = sorted({g.head['version'] for g in games})
    if len(versions) > 1:
        print(f'**These games were played with different versions ({", ".join(versions)}), so balance changes between them are mixed together.** Use `--version` to look at one.\n')
    if len(games) < 5:
        print(f'Only {len(games)} game{"s" if len(games) > 1 else ""}: read this as what happened, not as what usually happens.\n')
    for show in (show_games, show_play, show_money, show_classes, show_monsters):
        show(games)


main()
