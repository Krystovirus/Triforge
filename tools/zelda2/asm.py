"""Reads z2disassembly's text (CC0, https://github.com/FiendsOfTheElements/z2disassembly) into memory: what stands at each address."""
import re, os

MODES = {}
def _ops():
    table = """
ADC 69i 65z 75zx 6Da 7Dax 79ay 61ix 71iy|AND 29i 25z 35zx 2Da 3Dax 39ay 21ix 31iy|ASL 0A- 06z 16zx 0Ea 1Eax|BCC 90r|BCS B0r|BEQ F0r
BIT 24z 2Ca|BMI 30r|BNE D0r|BPL 10r|BRK 00-|BVC 50r|BVS 70r|CLC 18-|CLD D8-|CLI 58-|CLV B8-|CMP C9i C5z D5zx CDa DDax D9ay C1ix D1iy
CPX E0i E4z ECa|CPY C0i C4z CCa|DEC C6z D6zx CEa DEax|DEX CA-|DEY 88-|EOR 49i 45z 55zx 4Da 5Dax 59ay 41ix 51iy|INC E6z F6zx EEa FEax
INX E8-|INY C8-|JMP 4Ca 6Cn|JSR 20a|LDA A9i A5z B5zx ADa BDax B9ay A1ix B1iy|LDX A2i A6z B6zy AEa BEay|LDY A0i A4z B4zx ACa BCax
LSR 4A- 46z 56zx 4Ea 5Eax|NOP EA-|ORA 09i 05z 15zx 0Da 1Dax 19ay 01ix 11iy|PHA 48-|PHP 08-|PLA 68-|PLP 28-|ROL 2A- 26z 36zx 2Ea 3Eax
ROR 6A- 66z 76zx 6Ea 7Eax|RTI 40-|RTS 60-|SBC E9i E5z F5zx EDa FDax F9ay E1ix F1iy|SEC 38-|SED F8-|SEI 78-|STA 85z 95zx 8Da 9Dax 99ay 81ix 91iy
STX 86z 96zy 8Ea|STY 84z 94zx 8Ca|TAX AA-|TAY A8-|TSX BA-|TXA 8A-|TXS 9A-|TYA 98-"""
    for part in table.replace("\n", "|").split("|"):
        w = part.split()
        if w:
            MODES[w[0]] = {m[2:]: int(m[:2], 16) for m in w[1:]}
_ops()
DECODE = {code: (op, mode) for op, modes in MODES.items() for mode, code in modes.items()}
SIZE = {"-": 1, "i": 2, "z": 2, "zx": 2, "zy": 2, "ix": 2, "iy": 2, "r": 2, "a": 3, "ax": 3, "ay": 3, "n": 3}

LABEL = re.compile(r"^(@?[A-Za-z_][\w]*|):(?!:)")
EQUATE = re.compile(r"^([A-Za-z_]\w*)\s*=\s*\$([0-9A-Fa-f]+)")

def strip(line):
    out, quoted = "", False
    for c in line:
        if c == '"': quoted = not quoted
        if c == ";" and not quoted: break
        out += c
    return out.rstrip()

class Program:
    """data[bank][address - base] : the byte; kind : 'c' an instruction's first, '.' its others, 'b' data, 'w' the first of a .word, 'W' its second."""
    def __init__(self, folder):
        self.folder, self.data, self.kind, self.labels, self.names, self.notes = folder, {}, {}, {}, {}, {}
        self.wrong = []
        shared = {}
        for f in ("inc/nes.asm", "inc/mmc1.asm", "src/variables.asm"):
            for line in open(os.path.join(folder, f), encoding="latin-1"):
                if m := EQUATE.match(line): shared[m[1]] = int(m[2], 16)
        banks = {b: self._lines(b, dict(shared)) for b in range(8)}
        for b in banks: self._place(b, banks[b])
        for b in banks: self._emit(b, banks[b])

    def _lines(self, bank, equates):
        rows = []
        for n, line in enumerate(open(os.path.join(self.folder, f"src/prg{bank}.asm"), encoding="latin-1"), 1):
            note = line.split(";", 1)[1].strip() if ";" in line else ""
            text = strip(line)
            if m := EQUATE.match(text):
                equates[m[1]] = int(m[2], 16)
                continue
            if m := re.match(r"^\s*(\w+)\s*:?=\s*\*\s*\+\s*\$([0-9A-Fa-f]+)", text):
                rows.append((n, "ahead", m[1], int(m[2], 16)))
                continue
            while m := LABEL.match(text.lstrip()):
                rows.append((n, "label", m[1], None))
                text = text.lstrip()[m.end():]
            text = text.strip()
            if not text or text.lower().startswith((".import", ".export", ".include", ".setcpu", ".global")):
                continue
            if text.startswith(".segment"):
                rows.append((n, "segment", text.split('"')[1], None))
                continue
            head, _, rest = text.partition(" ")
            head, _, tab = head.partition("\t")
            rows.append((n, head.upper(), (tab + rest).strip(), note))
        self.equates = getattr(self, "equates", {})
        self.equates[bank] = equates
        return rows

    def _place(self, bank, rows):
        at, scope, labels, anonymous = 0xC000 if bank == 7 else 0x8000, "", {}, []
        self.sized = getattr(self, "sized", {})
        out = []
        for n, op, arg, note in rows:
            if op == "segment":
                if arg == "VECTORS": at = 0xFFFA
                continue
            if op == "ahead":
                labels[arg] = at + note
                continue
            if op == "label":
                if arg == "": anonymous.append(at)
                elif arg[0] == "@": labels[scope + arg] = at
                else:
                    labels[arg] = at; scope = arg
                    self.names.setdefault((bank, at), arg)
                continue
            if op in (".BYT", ".BYTE"): size = sum(len(v) - 2 if v[0] == '"' else 1 for v in self._split(arg)); mode = None
            elif op in (".WORD", ".ADDR"): size = 2 * len(self._split(arg)); mode = None
            elif op == ".BANK": continue
            elif op in MODES: mode = self._mode(bank, op, arg); size = SIZE[mode]
            else: raise SystemExit(f"prg{bank}.asm:{n}: {op} {arg}")
            out.append((n, op, arg, note, at, mode, scope, len(anonymous)))
            at += size
        self.labels[bank] = labels
        self.sized[bank] = (out, anonymous)

    @staticmethod
    def _split(arg):
        return [v.strip() for v in re.findall(r'"[^"]*"|[^,]+', arg) if v.strip()]

    def _mode(self, bank, op, arg):
        have = MODES[op]
        if arg in ("", "A", "a"): return "-"
        if "r" in have: return "r"
        if arg[0] == "#": return "i"
        low = arg.lower().replace(" ", "")
        if low[0] == "(":
            return "ix" if low.endswith(",x)") else "iy" if low.endswith("),y") else "n"
        index = low[-1] if low[-2:] in (",x", ",y") else ""
        body = arg.rsplit(",", 1)[0].strip() if index else arg
        wide = body.lower().startswith("a:")
        value = self._constant(bank, body)
        if not wide and value is not None and value < 0x100 and "z" + index in have: return "z" + index
        return "a" + index

    def _constant(self, bank, body):
        total = 0
        for sign, term in re.findall(r"([+-]?)\s*([^+\-\s]+)", body):
            if term.startswith("$"): v = int(term[1:], 16)
            elif term.isdigit(): v = int(term)
            elif term in self.equates[bank]: v = self.equates[bank][term]
            else: return None
            total += -v if sign == "-" else v
        return total

    def _value(self, bank, text, scope, anonymous, count, line):
        text = text.strip()
        if text.lower().startswith("a:"): text = text[2:]
        if m := re.fullmatch(r":(\++|-+)", text):
            return anonymous[count + len(m[1]) - 1] if m[1][0] == "+" else anonymous[count - len(m[1])]
        if text[0] in "<>":
            v = self._value(bank, text[1:], scope, anonymous, count, line)
            return v & 255 if text[0] == "<" else v >> 8
        total = 0
        for sign, term in re.findall(r"([+-]?)\s*([^+\-\s]+)", text):
            if term.startswith("$"): v = int(term[1:], 16)
            elif term.startswith("%"): v = int(term[1:], 2)
            elif term.isdigit(): v = int(term)
            elif term.startswith("@"): v = self.labels[bank][scope + term]
            elif term in self.labels[bank]: v = self.labels[bank][term]
            elif term in self.equates[bank]: v = self.equates[bank][term]
            else:
                found = {l[term] for l in self.labels.values() if term in l}
                if not found: raise SystemExit(f"prg{bank}.asm:{line}: {term} is nowhere")
                v = found.pop()
            total += -v if sign == "-" else v
        return total

    def _emit(self, bank, _):
        base = 0xC000 if bank == 7 else 0x8000
        data, kind = [None] * 0x4000, [" "] * 0x4000
        rows, anonymous = self.sized[bank]
        for n, op, arg, note, at, mode, scope, count in rows:
            value = lambda t: self._value(bank, t, scope, anonymous, count, n)
            if mode is None:
                out, marks = [], ""
                for v in self._split(arg):
                    if v[0] == '"': out += v[1:-1].encode(); marks += "b" * (len(v) - 2)
                    elif op.startswith(".B"): out.append(value(v) & 255); marks += "b"
                    else: w = value(v); out += [w & 255, w >> 8]; marks += "wW"
            else:
                out, marks = [MODES[op][mode]], "c" + "." * (SIZE[mode] - 1)
                body = re.sub(r"\s*,\s*[xyXY]\s*\)?$", "", arg).strip("() ") if mode not in ("i", "-") else arg[1:]
                if mode == "r":
                    away = value(arg) - at - 2
                    if not -128 <= away < 128: raise SystemExit(f"prg{bank}.asm:{n}: too far")
                    out.append(away & 255)
                elif mode in ("a", "ax", "ay", "n"): w = value(body); out += [w & 255, w >> 8]
                elif mode != "-": out.append(value(body) & 255)
            if at - base + len(out) > 0x4000: raise SystemExit(f"prg{bank}.asm:{n}: past the bank's end")
            data[at - base:at - base + len(out)] = out
            kind[at - base:at - base + len(out)] = list(marks)
            if m := re.match(r"0x[0-9a-fA-F]+ \$([0-9A-F]{4})((?: [0-9A-F]{2})+)", note or ""):
                said = [int(b, 16) for b in m[2].split()]
                if int(m[1], 16) != at or said != out[:len(said)]:
                    self.wrong.append((bank, n, at, m[0], bytes(out).hex(" ")))
        self.data[bank], self.kind[bank] = data, "".join(kind)
