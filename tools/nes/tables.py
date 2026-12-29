#!/usr/bin/env python3
"""What the launcher tells the versions of the two NES games by (src/Triforge.RomData/NesTables.bin).

    tables.py ZELDA1.nes Z2DISASSEMBLY OUT

The program of a cartridge is cut in pieces; for each: where it is, its length, its kind and a 64-bit hash. Nothing of the cartridge itself is in
the file. Kinds: 'd' a table the game reads, 'p' a table of addresses, 't' the texts, which are any translation's own, 'c' the rest (code, what is
not read): it only shows how far things have moved.
"""
import os, struct, sys
sys.path.insert(0, os.path.join(os.path.dirname(os.path.abspath(__file__)), "..", "zelda2"))
from asm import Program
from translate import FROM_CARTRIDGE

BANK, PIECE, CODE_PIECE = 0x4000, 64, 24

# What Triforge.Zelda1 reads of its cartridge: the extractor's places, the music's program and its samples, the title and the story.
ZELDA1 = [
    (0x00D60, 0x012A0), (0x1C800, 0x00B01),                                                          # music, samples
    (0x0807F, 0x00EE0), (0x090EE, 0x001AC), (0x094AD, 0x000C5), (0x09969, 0x00204),                  # letters and things, title and story
    (0x0AC22, 0x00500), (0x0C11B, 0x01760), (0x0D89B, 0x01340),                                      # the end's words, pictures
    (0x04DB4, 0x01120), (0x1A3FE, 0x00700),                                                          # the title's pictures and maps
    (0x10CB2, 0x0000E), (0x10CE5, 1), (0x10CF5, 1), (0x1301B, 0x0001F), (0x1464E, 0x0012D),
    (0x15418, 0x00FDE), (0x16704, 0x0001C), (0x16976, 0x0007E), (0x1788A, 7), (0x1789A, 1),
    (0x1816F, 0x00290), (0x18400, 0x00278), (0x18680, 0x00CCF), (0x1937C, 0x009D0), (0x1A260, 0x25),
    (0x1EF66, 0x0000B), (0x1F20D, 6), (0x1FAEF, 0x000DF), (0x1FEE8, 0x0000C),
]
ZELDA1_TEXTS = [(0x04000, 0x00DB4)]


def hash_of(piece):
    h = 0
    for b in piece: h = (h * 0x100000001B3 + b + 1) & 0xFFFFFFFFFFFFFFFF
    return h


def zelda1(file):
    prg = open(file, "rb").read()[16:16 + 8 * BANK]
    kinds = bytearray(b"c" * len(prg))
    for places, kind in ((ZELDA1, b"d"), (ZELDA1_TEXTS, b"t")):
        for at, size in places: kinds[at:at + size] = kind * size
    return prg, kinds.decode()


def zelda2(folder):
    p = Program(folder)
    prg = bytes(b or 0 for bank in range(8) for b in p.data[bank])
    kinds = [{"b": "d", "w": "p", "W": "p", " ": " "}.get(k, "c") for bank in range(8) for k in p.kind[bank]]
    for bank, at in FROM_CARTRIDGE: kinds[bank * BANK | (at + 1) & 0x3FFF] = "d"
    return prg, "".join(kinds)


def pieces(prg, kinds):
    at = 0
    while at < len(prg):
        kind, end = kinds[at], at + 1
        most = min((at // BANK + 1) * BANK, at + (CODE_PIECE if kind == "c" else PIECE))
        while end < most and kinds[end] == kind: end += 1
        if kind != " ": yield at, end - at, kind, hash_of(prg[at:end])
        at = end


if __name__ == "__main__":
    with open(sys.argv[3], "wb") as out:
        for prg, kinds in (zelda1(sys.argv[1]), zelda2(sys.argv[2])):
            made = list(pieces(prg, kinds))
            out.write(struct.pack("<I", len(made)))
            for at, size, kind, h in made: out.write(struct.pack("<IBBQ", at, size, ord(kind), h))
            print(len(made), "pieces,", sum(m[1] for m in made if m[2] in "dp"), "bytes read")
