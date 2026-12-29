#!/usr/bin/env python3
"""Zelda II's logic, from z2disassembly's text (CC0) to C#.

    translate.py DISASSEMBLY OUT

Each routine becomes a method, each jump a goto or a call; the game's memory stays its own (R: what it keeps at $0000-$07FF).
The tables, the texts, the levels and the pictures are not written here: the game reads them from the player's own cartridge.
"""
import collections, os, re, sys
from asm import DECODE, SIZE, Program

TABLE_JUMPS = (0xD382, 0xD385)        # what follows a JSR to these is a table of addresses, and the jump does not come back here
# Where the text went wrong when its authors gave its labels names, as its own notes say (address: the byte)
MENDED = {(7, 0xC181): 0xF5}
# Numbers a translated cartridge has others of (the Russian one: a taller box for what the people say): read from the cartridge
FROM_CARTRIDGE = {(3, 0xB0D7), (3, 0xB0DC), (3, 0xB0E1), (3, 0xB0E6), (3, 0xB103)}
# What the console runs between the frames is written by hand (Zelda2Code.Start and Frame); it calls these.
STARTS = {(5, 0xA6A0): "ResetMemory", (7, 0xC4CB): "LoadPlace", (5, 0xB9CA): "SaveFile"}

# What is known of the enemies, a table for each kind of place, copied to $6D00 as Link comes in: where in it the addresses of their routines are
ENEMIES = [(1, 0x9400), (2, 0x9400), (3, 0x9400), (4, 0x9400), (4, 0xA900), (5, 0x9400)]
ENEMY_ROUTINES = [(0x00, 11), (0x45, 36), (0x8D, 36), (0x165, 36), (0x1C0, 10)]     # what they throw; as they come; each frame; their picture; the picture of what they throw

BRANCH = {"BEQ": ("Z", True), "BNE": ("Z", False), "BMI": ("N", True), "BPL": ("N", False), "BCS": ("C", True), "BCC": ("C", False), "BVS": ("V", True), "BVC": ("V", False)}
IMPLIED_NZ = {"TAX": ("X", "A"), "TAY": ("Y", "A"), "TXA": ("A", "X"), "TYA": ("A", "Y"), "TSX": ("X", "S"), "INX": ("X", "(byte)(X + 1)"), "DEX": ("X", "(byte)(X - 1)"),
              "INY": ("Y", "(byte)(Y + 1)"), "DEY": ("Y", "(byte)(Y - 1)")}

class Step:
    __slots__ = ("bank", "at", "op", "mode", "arg", "next", "to", "sets", "uses", "live")

class Translator:
    def __init__(self, folder):
        self.p = Program(folder)
        for (b, a), v in MENDED.items(): self.p.data[b][a & 0x3FFF] = v
        self.steps, self.entries, self.odd = {}, {}, []
        self.find()

    def byte(self, bank, at):
        return self.p.data[bank][at & 0x3FFF]

    def home(self, bank, at):
        """the bank an address stands in, seen from that one; None: whichever is in"""
        return 7 if at >= 0xC000 else bank if bank != 7 else None

    def places(self, bank, at):
        if at < 0x8000: return []
        h = self.home(bank, at)
        if h is not None: return [h]
        return [b for b in range(7) if self.p.kind[b][at & 0x3FFF] == "c" and (b, at) in self.p.names] or [b for b in range(7) if self.p.kind[b][at & 0x3FFF] == "b" and self.sound(b, at)]

    def enter(self, bank, at, why):
        for b in self.places(bank, at):
            if (b, at) not in self.entries:
                self.entries[b, at] = why
                self.todo.append((b, at))

    # -- what is code

    def find(self):
        self.todo = []
        word = lambda a: self.byte(7, a) | self.byte(7, a + 1) << 8
        self.enter(7, word(0xFFFA), "the frame")
        for at in STARTS: self.enter(at[0], at[1], "the start")
        for b in range(8):
            kind = self.p.kind[b]
            for i in range(0x4000):
                if kind[i] == "w":
                    to = self.p.data[b][i] | self.p.data[b][i + 1] << 8
                    for t in self.places(b, to):
                        if self.p.kind[t][to & 0x3FFF] == "c": self.enter(t, to, "a table")
        for b, base in ENEMIES:
            for first, count in ENEMY_ROUTINES:
                for i in range(count):
                    at = base + first + 2 * i
                    to = self.byte(b, at) | self.byte(b, at + 1) << 8
                    for t in self.places(b, to):
                        if self.sound(t, to): self.enter(t, to, "an enemy")
        while self.todo:
            self.walk(*self.todo.pop())
        # the tables after their jumps, until the code that begins behind them
        while True:
            before = len(self.steps)
            for s in list(self.steps.values()):
                if s.op == "JSR" and s.arg in TABLE_JUMPS:
                    # (the text took some of them for code: they are read from the bytes, up to the first routine behind the table)
                    at, end = s.at + 3, 0x10000
                    while at < end and at < s.at + 3 + 2 * 64:
                        to = self.byte(s.bank, at) | self.byte(s.bank, at + 1) << 8
                        if to < 0x8000: break
                        if self.home(s.bank, to) == s.bank:
                            if to > at: end = min(end, to)
                            if self.sound(s.bank, to): self.enter(s.bank, to, "a table")
                            elif end == 0x10000: break
                        else:
                            for t in self.places(s.bank, to):
                                if self.sound(t, to): self.enter(t, to, "a table")
                        at += 2
            while self.todo: self.walk(*self.todo.pop())
            if len(self.steps) == before: break

    def walk(self, bank, at):
        line = [(bank, at)]
        while line:
            bank, at = line.pop()
            if (bank, at) in self.steps: continue
            code = self.byte(bank, at)
            if code not in DECODE:
                self.odd.append(f"bank {bank} {at:04X}: {code} is no instruction")
                continue
            s = Step(); s.bank, s.at = bank, at
            s.op, s.mode = DECODE[code]
            size = SIZE[s.mode]
            s.arg = None if size == 1 else self.byte(bank, at + 1) if size == 2 else self.byte(bank, at + 1) | self.byte(bank, at + 2) << 8
            s.next, s.to = at + size, None
            self.steps[bank, at] = s
            if s.op in BRANCH:
                s.to = s.next + (s.arg - 256 if s.arg > 127 else s.arg)
                line += [(bank, s.next)] + ([(bank, s.to)] if self.home(bank, s.to) == bank else [])
            elif s.op == "JMP":
                s.next = None
                if s.mode == "a":
                    s.to = s.arg
                    if self.home(bank, s.to) == bank: line.append((bank, s.to))
                    else: self.enter(bank, s.to, "a jump")
            elif s.op == "JSR":
                self.enter(bank, s.arg, "a call")
                if s.arg in TABLE_JUMPS: s.next = None
                else: line.append((bank, s.next))
            elif s.op in ("RTS", "RTI", "BRK"): s.next = None
            else: line.append((bank, s.next))

    def sound(self, bank, at):
        """it reads as a program does, for its first steps"""
        for _ in range(12):
            if (bank, at) in self.steps: return True
            code = self.byte(bank, at)
            if code not in DECODE or code == 0: return False
            op, mode = DECODE[code]
            if op in ("RTS", "RTI", "JMP") or op == "JSR" and (self.byte(bank, at + 1) | self.byte(bank, at + 2) << 8) in TABLE_JUMPS: return True
            at += SIZE[mode]
        return True

    # -- which routine it is in

    def after(self, s):
        return [(s.bank, t) for t in (s.next, s.to) if t is not None and self.home(s.bank, t) == s.bank]

    def share(self):
        """Every step in one routine: a step two routines come to begins its own."""
        while True:
            owner, more = {}, set()
            for e in self.entries:
                if e not in self.steps: continue
                line = [e]
                while line:
                    k = line.pop()
                    if k in owner:
                        if owner[k] != e and k not in self.entries: more.add(k)
                        continue
                    if k not in self.steps: continue
                    owner[k] = e
                    line += [n for n in self.after(self.steps[k]) if n not in self.entries]
            if not more: break
            for k in more: self.entries[k] = "shared"
        self.owner = owner
        self.body = collections.defaultdict(list)
        for k, e in owner.items(): self.body[e].append(k)
        # routines that go round through each other are one method
        out = {e: {n for k in ks for n in self.after(self.steps[k]) if n in self.entries} for e, ks in self.body.items()}
        self.group = self.rounds(out)

    @staticmethod
    def rounds(out):
        sys.setrecursionlimit(100000)
        index, low, on, stack, groups = {}, {}, set(), [], {}
        def visit(v):
            index[v] = low[v] = len(index); stack.append(v); on.add(v)
            for w in out.get(v, ()):
                if w not in out: continue
                if w not in index: visit(w); low[v] = min(low[v], low[w])
                elif w in on: low[v] = min(low[v], index[w])
            if low[v] == index[v]:
                g = []
                while True:
                    w = stack.pop(); on.discard(w); g.append(w)
                    if w == v: break
                g.sort()
                for w in g: groups[w] = tuple(g)
        for v in out:
            if v not in index: visit(v)
        return groups

    # -- names

    def name(self, e):
        if not hasattr(self, "named"): self.named, self.used = {}, set()
        if e in STARTS: return STARTS[e]
        if self.p.data[7][0x3FFA] | self.p.data[7][0x3FFB] << 8 == e[1] and e[0] == 7: return "TheFrame"
        if e not in self.named:
            said = self.p.names.get(e, "")
            said = re.sub(r"^bank\d_?", "", said)
            said = "" if re.fullmatch(r"(sub_)?L?_?[0-9A-F]{4}|unknown\d*|code\d*", said) else "".join(w[:1].upper() + w[1:] for w in re.split(r"_+", said) if w)[:48]
            if said and not said[0].isalpha(): said = "At" + said
            n = f"{said}_{e[0]}{e[1]:04X}" if said else f"At_{e[0]}{e[1]:04X}"
            self.named[e] = n
        return self.named[e]

    # -- C#

    IO = lambda self, a: 0x2000 <= a < 0x6000

    def read(self, s):
        a, m = s.arg, s.mode
        if (s.bank, s.at) in FROM_CARTRIDGE:
            return f"Read(0x{s.at + 1:04X})" if m == "i" else f"Read((Read(0x{s.at + 1:04X}) | Read(0x{s.at + 2:04X}) << 8) + {m[1].upper()})"
        if m == "i": return f"0x{a:02X}"
        if m == "z": return f"R[0x{a:02X}]"
        if m in ("zx", "zy"): return f"R[(byte)(0x{a:02X} + {m[1].upper()})]"
        if m == "a": return f"R[0x{a:03X}]" if a < 0x800 else f"Read(0x{a:04X})"
        if m in ("ax", "ay"):
            i = m[1].upper()
            return f"R[0x{a:03X} + {i}]" if a < 0x700 else f"Read(0x{a:04X} + {i})"
        if m == "ix": return f"Read(Word((byte)(0x{a:02X} + X)))"
        if m == "iy": return f"Read(Word(0x{a:02X}) + Y)"
        raise ValueError(m)

    def write(self, s, v):
        t = self.read(s)
        return f"{t} = {v};" if t.startswith("R[") else f"Write({t[5:-1]}, {v});"

    @staticmethod
    def plain(s):
        """its value can be read again without harm"""
        if (s.bank, s.at) in FROM_CARTRIDGE: return False
        return s.mode in ("i", "z", "zx", "zy") or s.mode in ("a", "ax", "ay") and s.arg < 0x700

    def effects(self, s):
        """(flags set, flags used)"""
        o = s.op
        if o in ("LDA", "LDX", "LDY", "AND", "ORA", "EOR", "INC", "DEC", "PLA") or o in IMPLIED_NZ: return "NZ", ""
        if o in ("ADC", "SBC"): return "NZCV", "C"
        if o in ("CMP", "CPX", "CPY", "ASL", "LSR"): return "NZC", ""
        if o in ("ROL", "ROR"): return "NZC", "C"
        if o == "BIT": return "NZV", ""
        if o in ("CLC", "SEC"): return "C", ""
        if o == "CLV": return "V", ""
        if o == "PLP": return "NZCV", ""
        if o in ("PHP", "JSR", "RTS", "RTI", "JMP", "BRK"): return "", "NZCV" if o != "JMP" or s.mode == "n" else ""
        if o in BRANCH: return "", BRANCH[o][0]
        return "", ""

    def test(self, k, inside, joins):
        """A branch's own words, when what it asks for was made just before it."""
        s = self.steps[k]
        flag, yes = BRANCH[s.op]
        at = k
        while True:
            if at in joins: return None
            before = [p for p in self.back.get(at, ()) if p in inside]
            if len(before) != 1: return None
            at = before[0]; q = self.steps[at]
            if q.op in BRANCH:
                if q.next != s.at and at[1] > s.at: return None
                continue
            break
        if q.op in ("CMP", "CPX", "CPY") and self.plain(q):
            r = {"CMP": "A", "CPX": "X", "CPY": "Y"}[q.op]
            v = self.read(q)
            if flag == "Z": return f"{r} {'==' if yes else '!='} {v}"
            if flag == "C": return f"{r} {'>=' if yes else '<'} {v}"
            return None
        reg = {"LDA": "A", "AND": "A", "ORA": "A", "EOR": "A", "ADC": "A", "SBC": "A", "PLA": "A", "LDX": "X", "LDY": "Y"}.get(q.op) or (IMPLIED_NZ[q.op][0] if q.op in IMPLIED_NZ else "A" if q.op in ("ASL", "LSR", "ROL", "ROR") and q.mode == "-" else None)
        if q.op in ("INC", "DEC", "ASL", "LSR", "ROL", "ROR") and q.mode != "-" and self.plain(q): reg = self.read(q)
        if reg and flag == "Z": return f"{reg} {'==' if yes else '!='} 0"
        if reg and flag == "N": return f"{reg} {'>=' if yes else '<'} 0x80"
        return None

    def method(self, group):
        entries = set(group)
        inside = {k for e in group for k in self.body[e]}
        order = sorted(inside)
        self.back = collections.defaultdict(set)
        for k in order:
            for n in self.after(self.steps[k]):
                if n in inside: self.back[n].add(k)
        joins = set(entries)
        tests = {k: self.test(k, inside, joins) for k in order if self.steps[k].op in BRANCH}
        # which flags are still asked for after each step
        need = {k: set() for k in order}
        changed = True
        while changed:
            changed = False
            for k in reversed(order):
                s = self.steps[k]
                out = set()
                for t in (s.next, s.to):
                    if t is None: continue
                    n = (s.bank, t)
                    if n in inside and self.home(s.bank, t) == s.bank: out |= need[n]
                    else: out |= set("NZCV")
                if s.next is None and s.to is None: out = set("NZCV")
                s.live = out
                sets, uses = self.effects(s)
                if s.op in BRANCH and tests[k]: uses = ""
                now = (out - set(sets)) | set(uses)
                if now != need[k]: need[k] = now; changed = True
        # where a goto lands
        landed, lines = set(), []
        def goto(s, t, tail):
            """words that go to t; tail: the last of the step"""
            n = (s.bank, t)
            if self.home(s.bank, t) != s.bank:
                h = self.home(s.bank, t)
                return f"{{ Go(0x{t:04X}); return; }}" if h is None else f"{{ {self.name((h, t))}(); return; }}"
            if n not in self.steps: return f"{{ Lost(0x{t:04X}); return; }}"   # (the jump before it is always made)
            if n in inside:
                landed.add(n)
                return f"goto L{t:04X};"
            return f"{{ {self.name(n)}(); return; }}"
        out = []
        for i, k in enumerate(order):
            s = self.steps[k]
            words = self.words(s, tests.get(k), goto)
            follow = order[i + 1] if i + 1 < len(order) else None
            if s.next is not None and (s.bank, s.next) != follow:
                g = goto(s, s.next, True)
                words.append(g[2:-2] if g[0] == "{" else g)
            out.append((k, words))
        text = []
        many = len(group) > 1
        head = self.name(group[0]) if not many else f"Round_{group[0][0]}{group[0][1]:04X}"
        if many:
            for n, e in enumerate(group): text.append(f"    private void {self.name(e)}() => {head}({n});")
        text += [f"    private void {head}({'int at' if many else ''})", "    {"]
        if many:
            text.append("        switch (at)"); text.append("        {")
            for n, e in enumerate(group): landed.add(e); text.append(f"            case {n}: goto L{e[1]:04X};")
            text += ["        }", "        return;"]
        elif group[0] != order[0]:
            landed.add(group[0]); text.append(f"        goto L{group[0][1]:04X};")
        for k, words in out:
            if k in landed: text.append(f"    L{k[1]:04X}:")
            for w in words: text.append("        " + w)
            if k in landed and not words: text[-1] += ";"
        text += ["    }", ""]
        return text

    def words(self, s, test, goto):
        o, live = s.op, s.live
        n, z, c, v = ("N" in live), ("Z" in live), ("C" in live), ("V" in live)
        def nz(x): return ["_n = _z = " + x + ";"] if n and z else ["_n = " + x + ";"] if n else ["_z = " + x + ";"] if z else []
        if o in ("LDA", "LDX", "LDY"): r = o[2]; return [f"{r} = {self.read(s)};"] + nz(r)
        if o in ("STA", "STX", "STY"): return [self.write(s, o[2])]
        if o in ("AND", "ORA", "EOR"): return [f"A {dict(AND='&', ORA='|', EOR='^')[o]}= {self.read(s)};"] + nz("A")
        if o in IMPLIED_NZ:
            r, x = IMPLIED_NZ[o]
            return [{"INX": "X++;", "DEX": "X--;", "INY": "Y++;", "DEY": "Y--;"}.get(o, f"{r} = {x};")] + nz(r)
        if o in ("INC", "DEC"):
            t = self.read(s)
            if t.startswith("R["): return [f"{t}{'++' if o == 'INC' else '--'};"] + nz(t)
            return [f"T = (byte)({t} {'+' if o == 'INC' else '-'} 1);", self.write(s, "T")] + nz("T")
        if o == "ADC": return [f"{'Add' if c or v else 'AddOnly'}({self.read(s)});"] + nz("A")
        if o == "SBC": return [f"{'Sub' if c or v else 'SubOnly'}({self.read(s)});"] + nz("A")
        if o in ("CMP", "CPX", "CPY"):
            r = {"CMP": "A", "CPX": "X", "CPY": "Y"}[o]; t = self.read(s)
            if (c and (n or z)) and not self.plain(s): return [f"T = {t};", f"C = {r} >= T;"] + nz(f"(byte)({r} - T)")
            return ([f"C = {r} >= {t};"] if c else []) + nz(f"(byte)({r} - {t})")
        if o == "BIT":
            t = "Screen.AfterCounters()" if s.arg == 0x2002 else self.read(s)   # (the game waits so for the line under its counters)
            if self.plain(s): return ([f"_n = {t};"] if n else []) + ([f"_z = (byte)({t} & A);"] if z else []) + ([f"V = ({t} & 0x40) != 0;"] if v else [])
            return [f"T = {t};"] + (["_n = T;"] if n else []) + (["_z = (byte)(T & A);"] if z else []) + (["V = (T & 0x40) != 0;"] if v else [])
        if o in ("ASL", "LSR", "ROL", "ROR"):
            t = "A" if s.mode == "-" else self.read(s)
            direct = t == "A" or t.startswith("R[")
            w, x = ([], t) if direct else ([f"T = {t};"], "T")
            out = {"ASL": f"(byte)({x} << 1)", "LSR": f"(byte)({x} >> 1)", "ROL": f"(byte)({x} << 1 | (C ? 1 : 0))", "ROR": f"(byte)({x} >> 1 | (C ? 0x80 : 0))"}[o]
            carry = f"({x} & {'0x80' if o in ('ASL', 'ROL') else '1'}) != 0"
            if c and o in ("ROL", "ROR"): w += [f"_c = {carry};", f"{x} = {out};", "C = _c;"]
            else: w += ([f"C = {carry};"] if c else []) + [f"{x} = {out};"]
            if not direct: w.append(self.write(s, "T"))
            return w + nz(x)
        if o == "CLC": return ["C = false;"] if c else []
        if o == "SEC": return ["C = true;"] if c else []
        if o == "CLV": return ["V = false;"] if v else []
        if o == "PHA": return ["Push(A);"]
        if o == "PLA": return ["A = Pull();"] + nz("A")
        if o == "PHP": return ["Push(Flags);"]
        if o == "PLP": return ["Flags = Pull();"]
        if o == "TXS": return ["S = X;"]
        if o in ("NOP", "SEI", "CLI", "CLD"): return []
        if o in BRANCH:
            flag, yes = BRANCH[o]
            words = test or {"Z": f"_z {'==' if yes else '!='} 0", "N": f"_n {'>=' if yes else '<'} 0x80", "C": "C" if yes else "!C", "V": "V" if yes else "!V"}[flag]
            return [f"if ({words}) {goto(s, s.to, False)}"]
        if o == "JMP":
            if s.mode == "n": return [f"Go(Word(0x{s.arg:02X}));", "return;"]
            g = goto(s, s.to, True)
            return [g[2:-2].replace("; return;", ";"), "return;"] if g[0] == "{" else [g]
        if o == "JSR":
            back = s.at + 2
            h = self.home(s.bank, s.arg)
            call = f"Go(0x{s.arg:04X});" if h is None else f"{self.name((h, s.arg))}();"
            if s.arg in TABLE_JUMPS: return [f"From(0x{back:04X});", call, "return;"]
            return [f"From(0x{back:04X}); {call} if (_to != 0x{back:04X}) return;"]
        if o == "RTS": return ["Back();", "return;"]
        if o == "RTI": return ["BackFromFrame();", "return;"]
        return [f'Lost(0x{s.at:04X});', "return;"]

    def write_all(self, out):
        self.share()
        os.makedirs(out, exist_ok=True)
        count = 0
        done = set()
        for b in range(8):
            text = ["// Made by tools/zelda2/translate.py from z2disassembly (CC0, https://github.com/FiendsOfTheElements/z2disassembly).", "namespace Triforge.Zelda2;", "",
                    "public sealed partial class Zelda2Code", "{"]
            for e in sorted(k for k in self.body if k[0] == b):
                g = self.group[e]
                if g in done: continue
                done.add(g); text += self.method(g)
            text += [f"    private bool GoIn{b}(int at)", "    {", "        switch (at)", "        {"]
            for e in sorted(k for k in self.body if k[0] == b): text.append(f"            case 0x{e[1]:04X}: {self.name(e)}(); return true;")
            text += ["        }", "        return false;", "    }", "}", ""]
            # one address stands in several banks: their routines' names say which
            open(os.path.join(out, f"Zelda2Code.Bank{b}.cs"), "w", newline="\n").write("\n".join(text)); count += len(text)
        return count

if __name__ == "__main__":
    t = Translator(sys.argv[1])
    n = t.write_all(sys.argv[2])
    code = [sum(1 for k in t.steps if k[0] == b) for b in range(8)]
    print(f"{len(t.steps)} steps, {len(t.body)} routines, {n} lines; by bank {code}")
    for b in range(8):
        left = [i for i in range(0x4000) if t.p.kind[b][i] == "c" and (b, i + (0xC000 if b == 7 else 0x8000)) not in t.steps]
        print("bank", b, "said to be code and never come to:", len(left))
    print("\n".join(sorted(set(t.odd))))
