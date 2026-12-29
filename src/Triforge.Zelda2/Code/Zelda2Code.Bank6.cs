// Made by tools/zelda2/translate.py from z2disassembly (CC0, https://github.com/FiendsOfTheElements/z2disassembly).
namespace Triforge.Zelda2;

public sealed partial class Zelda2Code
{
    private void Bank6Code0_68000()
    {
        A = 0xFF;
        Write(0x4017, A);
        A = 0x0F;
        _n = _z = A;
        Write(0x4015, A);
        From(0x800C); At_6821B(); if (_to != 0x800C) return;
        From(0x800F); At_6826A(); if (_to != 0x800F) return;
        A = 0x00;
        _n = _z = A;
        R[0xEB] = A;
        R[0xEA] = A;
        Back();
        return;
    }

    private void Bank6Code1_6810F()
    {
        Write(0x4000, X);
        Write(0x4001, Y);
        Back();
        return;
    }

    private void At_68116()
    {
        Write(0x4004, X);
        Write(0x4005, Y);
        Back();
        return;
    }

    private void At_68120()
    {
        X = 0x00;
        _n = _z = X;
        At_68122(); return;
    }

    private void At_68122()
    {
        Y = A;
        A = Read(0x8090 + Y);
        _n = _z = A;
        if (A == 0) { At_68143(); return; }
        Write(0x4002 + X, A);
        C = X >= 0x00;
        _n = _z = (byte)(X - 0x00);
        if (X != 0x00) { At_68134(); return; }
        At_6812F(); return;
    }

    private void At_6812F()
    {
        R[0x7F4] = A;
        if (_z != 0) { At_6813B(); return; }
        At_68134(); return;
    }

    private void At_68134()
    {
        C = X >= 0x04;
        _n = _z = (byte)(X - 0x04);
        if (X != 0x04) { At_6813B(); return; }
        R[0x7F3] = A;
        At_6813B(); return;
    }

    private void At_6813B()
    {
        A = Read(0x808F + Y);
        A |= 0x08;
        _n = _z = A;
        At_68140(); return;
    }

    private void At_68140()
    {
        Write(0x4003 + X, A);
        At_68143(); return;
    }

    private void At_68143()
    {
        Back();
        return;
    }

    private void At_68147()
    {
        X = 0x04;
        _n = _z = X;
        At_68149(); return;
    }

    private void At_68149()
    {
        if (_z != 0) { At_68122(); return; }
        At_6814B(); return;
    }

    private void At_6814B()
    {
        X = 0x08;
        _n = _z = X;
        if (X != 0) { At_68122(); return; }
        At_6814F(); return;
    }

    private void At_6814F()
    {
        A &= 0x0F;
        C = false;
        Add(R[0x7F5]);
        Y = A;
        A = Read(0x8084 + Y);
        _n = _z = A;
        Back();
        return;
    }

    private void At_6815A()
    {
        A = R[0xE6];
        _n = _z = A;
        if (A != 0) { At_68160(); return; }
        At_6815E(); return;
    }

    private void At_6815E()
    {
        A = R[0xED];
        _n = _z = A;
        At_68160(); return;
    }

    private void At_68160()
    {
        X = 0x00;
        Y = R[0x7F4];
        _n = _z = Y;
        if (Y != 0) { At_68172(); return; }
        At_68167(); return;
    }

    private void At_68167()
    {
        A = R[0xE6];
        _n = _z = A;
        if (A != 0) { At_6816D(); return; }
        At_6816B(); return;
    }

    private void At_6816B()
    {
        A = R[0xEC];
        _n = _z = A;
        At_6816D(); return;
    }

    private void At_6816D()
    {
        X = 0x04;
        Y = R[0x7F3];
        _n = _z = Y;
        At_68172(); return;
    }

    private void At_68172()
    {
        R[0x7F2] = Y;
        A = (byte)(A >> 1);
        A = (byte)(A >> 1);
        C = (A & 1) != 0;
        A = (byte)(A >> 1);
        if (C) goto L8182;
        A = 0xFE;
        C = false;
        Add(R[0x7F2]);
        _n = _z = A;
        if (A != 0) goto L8188;
    L8182:
        A = 0x02;
        C = false;
        Add(R[0x7F2]);
        _n = _z = A;
    L8188:
        Write(0x4002 + X, A);
        Back();
        return;
    }

    private void At_6818C()
    {
        R[0xE9] = Y;
        R[0xE6] = A;
        A = 0x00;
        _n = _z = A;
        R[0x7FB] = A;
        R[0x7FA] = A;
        R[0x7F9] = A;
        Back();
        return;
    }

    private void At_681A3()
    {
        Y = 0x7F;
        _n = _z = Y;
        From(0x81A7); Bank6Code1_6810F(); if (_to != 0x81A7) return;
        From(0x81AA); At_68116(); if (_to != 0x81AA) return;
        A = 0x56;
        _n = _z = A;
        if (A != 0) { At_681BF(); return; }
        At_681AF(); return;
    }

    private void At_681AF()
    {
        A = R[0xE6];
        _n = _z = A;
        At_681B1(); return;
    }

    private void At_681B1()
    {
        C = A >= 0x08;
        if (A != 0x08) goto L81B9;
        A = 0x5E;
        _n = _z = A;
        if (A != 0) { At_681BF(); return; }
    L81B9:
        C = A >= 0x04;
        _n = _z = (byte)(A - 0x04);
        if (A != 0x04) { At_681C6(); return; }
        A = 0x64;
        _n = _z = A;
        At_681BF(); return;
    }

    private void At_681BF()
    {
        From(0x81C1); At_68120(); if (_to != 0x81C1) return;
        A = Y;
        _n = _z = A;
        From(0x81C5); At_68147(); if (_to != 0x81C5) return;
        At_681C6(); return;
    }

    private void At_681C6()
    {
        At_681FE();
        return;
    }

    private void At_681FE()
    {
        From(0x8200); At_6815A(); if (_to != 0x8200) return;
        From(0x8203); At_68167(); if (_to != 0x8203) return;
        At_68204(); return;
    }

    private void At_68204()
    {
        R[0xE6]--;
        _n = _z = R[0xE6];
        if (R[0xE6] != 0) goto L8214;
        A = 0x00;
        R[0xE9] = A;
        A = 0x10;
        _n = _z = A;
        Write(0x4000, A);
        Write(0x4004, A);
    L8214:
        Back();
        return;
    }

    private void At_6821B()
    {
        goto L821B;
    L819C:
        A = 0x0C;
        _n = _z = A;
        From(0x81A0); At_6818C(); if (_to != 0x81A0) return;
        X = 0x88;
        _n = _z = X;
        At_681A3(); return;
    L81C9:
        A = 0x06;
        _n = _z = A;
        From(0x81CD); At_6818C(); if (_to != 0x81CD) return;
        X = 0x9F;
        Y = 0x7F;
        A = 0x71;
        _n = _z = A;
        if (A != 0) goto L81E1;
    L81D6:
        A = 0x06;
        _n = _z = A;
        From(0x81DA); At_6818C(); if (_to != 0x81DA) return;
        X = 0x9F;
        Y = 0x7F;
        A = 0xA9;
        _n = _z = A;
    L81E1:
        From(0x81E3); Bank6Code1_6810F(); if (_to != 0x81E3) return;
        From(0x81E6); At_68116(); if (_to != 0x81E6) return;
        Write(0x4002, A);
        R[0x7F4] = A;
        C = true;
        Sub(0x02);
        Write(0x4006, A);
        R[0x7F3] = A;
        A = 0x08;
        _n = _z = A;
        Write(0x4003, A);
        Write(0x4007, A);
        At_681FE(); return;
    L8215:
        goto L819C;
    L8218:
        At_681AF();
        return;
    L821B:
        Y = R[0xEB];
        A = R[0xE9];
        C = (R[0xEB] & 1) != 0;
        R[0xEB] = (byte)(R[0xEB] >> 1);
        if (C) goto L8215;
        C = (A & 1) != 0;
        A = (byte)(A >> 1);
        _n = _z = A;
        if (C) goto L8218;
        C = (R[0xEB] & 1) != 0;
        R[0xEB] = (byte)(R[0xEB] >> 1);
        if (C) goto L81C9;
        C = (A & 1) != 0;
        A = (byte)(A >> 1);
        _n = _z = A;
        if (C) { At_681FE(); return; }
        C = (R[0xEB] & 1) != 0;
        R[0xEB] = (byte)(R[0xEB] >> 1);
        if (C) goto L81D6;
        C = (A & 1) != 0;
        A = (byte)(A >> 1);
        _n = _z = A;
        if (C) { At_681FE(); return; }
        C = (R[0xEB] & 1) != 0;
        R[0xEB] = (byte)(R[0xEB] >> 1);
        if (C) goto L823C;
        C = (A & 1) != 0;
        A = (byte)(A >> 1);
        _n = _z = A;
        if (C) goto L8249;
        Back();
        return;
    L823C:
        A = 0x1F;
        _n = _z = A;
        From(0x8240); At_6818C(); if (_to != 0x8240) return;
        A = 0x8A;
        Write(0x4001, A);
        Write(0x4005, A);
    L8249:
        A = R[0xE6];
        A = (byte)(A >> 1);
        Y = A;
        A = Read(0x8074 + Y);
        Write(0x4000, A);
        Write(0x4004, A);
        Write(0x4002, A);
        C = true;
        Sub(0x04);
        Write(0x4006, A);
        A = 0x08;
        _n = _z = A;
        Write(0x4003, A);
        Write(0x4007, A);
        At_68204();
        return;
    }

    private void At_6826A()
    {
        A = R[0xEA];
        A &= 0x01;
        if (A != 0) goto L8277;
        A = R[0xEA];
        _n = _z = A;
        if (A == 0) goto L8282;
        At_682CF();
        return;
    L8277:
        X = 0x20;
        _n = _z = X;
        R[0x7EA] = X;
        R[0x7E9] = X;
        At_682CF();
        return;
    L8282:
        A = R[0xE8];
        _n = _z = A;
        if (A == 0) { At_682AC(); return; }
        At_68347();
        return;
    }

    private void At_68293()
    {
        X = 0x00;
        R[0x7FB] = X;
        R[0x7FA] = X;
        R[0x7F9] = X;
        Write(0x4008, X);
        X = 0x10;
        _n = _z = X;
        Write(0x400C, X);
        Write(0x4000, X);
        Write(0x4004, X);
        At_682AC(); return;
    }

    private void At_682AC()
    {
        Back();
        return;
    }

    private void At_682CF() => Round_682CF(0);
    private void At_682EF() => Round_682CF(1);
    private void At_68344() => Round_682CF(2);
    private void At_68347() => Round_682CF(3);
    private void At_68368() => Round_682CF(4);
    private void At_6837A() => Round_682CF(5);
    private void At_6837C() => Round_682CF(6);
    private void At_6837F() => Round_682CF(7);
    private void Round_682CF(int at)
    {
        switch (at)
        {
            case 0: goto L82CF;
            case 1: goto L82EF;
            case 2: goto L8344;
            case 3: goto L8347;
            case 4: goto L8368;
            case 5: goto L837A;
            case 6: goto L837C;
            case 7: goto L837F;
        }
        return;
    L8289:
        A = R[0xE8];
        A &= 0x1F;
        if (A != 0) goto L82AD;
        X = 0x00;
        _n = _z = X;
        R[0xE8] = X;
        At_68293(); return;
    L82AD:
        C = A >= 0x01;
        if (A != 0x01) goto L82B5;
        A = 0x02;
        _n = _z = A;
        if (A != 0) goto L82CF;
    L82B5:
        C = A >= 0x02;
        if (A != 0x02) goto L82BD;
        A = 0x04;
        _n = _z = A;
        if (A != 0) goto L82CF;
    L82BD:
        C = A >= 0x04;
        if (A != 0x04) goto L82C5;
        A = 0x08;
        _n = _z = A;
        if (A != 0) goto L82CF;
    L82C5:
        C = A >= 0x08;
        if (A != 0x08) goto L82CD;
        A = 0x10;
        _n = _z = A;
        if (A != 0) goto L82CF;
    L82CD:
        A = 0x02;
        _n = _z = A;
    L82CF:
        R[0xE8] = A;
        From(0x82D3); At_68293(); if (_to != 0x82D3) return;
        X = A;
        A &= 0x01;
        if (A == 0) goto L82DD;
        Y = 0x01;
        if (Y != 0) goto L82DF;
    L82DD:
        Y = 0x00;
    L82DF:
        R[0x7EE] = Y;
        Y = 0x00;
        R[0x7F7] = Y;
        A = X;
    L82E8:
        Y++;
        C = (A & 1) != 0;
        A = (byte)(A >> 1);
        if (!C) goto L82E8;
        R[0x7F8] = Y;
    L82EF:
        Y = R[0x7F8];
        A = Read(0x84D9 + Y);
        C = false;
        Add(R[0x7F7]);
        R[0x7F7]++;
        Y = A;
        A = Read(0x84DA + Y);
        Y = A;
        if (Y == 0) goto L8289;
        A = Read(0x84DA + Y);
        R[0x7F5] = A;
        A = Read(0x84DB + Y);
        R[0xE0] = A;
        A = Read(0x84DC + Y);
        R[0xE1] = A;
        A = Read(0x84DD + Y);
        R[0xE4] = A;
        A = Read(0x84DE + Y);
        R[0xE3] = A;
        A = Read(0x84DF + Y);
        R[0xE5] = A;
        R[0x7F6] = A;
        A = Read(0x84E0 + Y);
        R[0x7F1] = A;
        A = Read(0x84E1 + Y);
        R[0x7F0] = A;
        A = 0x00;
        R[0xE2] = A;
        R[0x7FA] = A;
        A = 0x01;
        _z = A;
        R[0xEC] = A;
        R[0xED] = A;
        R[0xEE] = A;
        R[0xEF] = A;
        if (_z != 0) goto L8347;
    L8344:
        goto L82EF;
    L8347:
        A = R[0x7EE];
        if (A == 0) goto L837F;
        A = R[0xE9];
        if (A != 0) goto L837F;
        R[0x7ED]++;
        A = R[0x7ED];
        C = A >= 0x08;
        if (A != 0x08) goto L837F;
        A = R[0x7EC];
        _n = _z = A;
        From(0x835F); At_68120(); if (_to != 0x835F) return;
        if (_z == 0) goto L837F;
        A = R[0xE8];
        A &= 0x01;
        if (A == 0) goto L837A;
    L8368:
        A = R[0x7EA];
        C = A >= 0x5F;
        if (A >= 0x5F) goto L837A;
        R[0x7E9]++;
        R[0x7E9]++;
        A = R[0x7E9];
        if (A != 0) goto L837C;
    L837A:
        A = 0x5F;
    L837C:
        R[0x7FA] = A;
    L837F:
        R[0xEC]--;
        _n = _z = R[0xEC];
        if (R[0xEC] != 0) { At_683CF(); return; }
        A = 0x00;
        _n = _z = A;
        R[0x7ED] = A;
        if (_z == 0) goto L8390;
    L838A:
        From(0x838C); At_6814F(); if (_to != 0x838C) return;
        R[0x7FF] = A;
    L8390:
        Y = R[0xE2];
        R[0xE2]++;
        A = Read(Word(0xE0) + Y);
        _n = _z = A;
        if (A == 0) goto L8344;
        if (A >= 0x80) goto L838A;
        C = A >= 0x02;
        _n = _z = (byte)(A - 0x02);
        if (A == 0x02) { At_683A1(); return; }
        C = false;
        Add(0x04);
        _n = _z = A;
        At_683A1(); return;
    }

    private void At_683A1()
    {
        R[0x7EC] = A;
        Y = R[0xE9];
        _n = _z = Y;
        if (Y != 0) goto L83CA;
        From(0x83AA); At_68147(); if (_to != 0x83AA) return;
        if (_z == 0) goto L83CA;
        A = R[0xE8];
        A &= 0x01;
        if (A == 0) goto L83C5;
        A = R[0x7EA];
        C = A >= 0x5F;
        if (A >= 0x5F) goto L83C5;
        R[0x7EA]++;
        R[0x7EA]++;
        A = R[0x7EA];
        if (A != 0) goto L83C7;
    L83C5:
        A = 0x5F;
    L83C7:
        R[0x7FB] = A;
    L83CA:
        A = R[0x7FF];
        _n = _z = A;
        R[0xEC] = A;
        At_683CF(); return;
    }

    private void At_683CF()
    {
        A = R[0xE9];
        if (A != 0) goto L840A;
        A = R[0xE8];
        A &= 0x01;
        _n = _z = A;
        if (A != 0) goto L83DC;
        From(0x83DB); At_6816B(); if (_to != 0x83DB) return;
    L83DC:
        A = R[0x7FB];
        if (A == 0) goto L83E6;
        A = (byte)(A >> 1);
        A = (byte)(A >> 1);
        R[0x7FB]--;
    L83E6:
        C = false;
        Add(R[0x7F1]);
        Y = A;
        A = Read(0x8017 + Y);
        X = A;
        Y = 0x7F;
        _n = _z = Y;
        From(0x83F3); At_68116(); if (_to != 0x83F3) return;
        A = R[0x7EE];
        if (A == 0) goto L840A;
        A = R[0xE9];
        if (A != 0) goto L840A;
        A = R[0x7FA];
        if (A == 0) goto L8407;
        A = (byte)(A >> 1);
        A = (byte)(A >> 1);
        R[0x7FA]--;
    L8407:
        goto L844D;
    L840A:
        A = R[0xE3];
        if (A == 0) goto L845B;
        R[0xED]--;
        _n = _z = R[0xED];
        if (R[0xED] != 0) goto L843C;
        if (R[0xED] == 0) goto L841A;
    L8414:
        From(0x8416); At_6814F(); if (_to != 0x8416) return;
        R[0x7FE] = A;
    L841A:
        Y = R[0xE3];
        R[0xE3]++;
        A = Read(Word(0xE0) + Y);
        _n = _z = A;
        if (A >= 0x80) goto L8414;
        C = A >= 0x02;
        if (A == 0x02) goto L8429;
        C = false;
        Add(0x04);
    L8429:
        Y = R[0xE9];
        _n = _z = Y;
        if (Y != 0) goto L8437;
        From(0x842F); At_68120(); if (_to != 0x842F) return;
        if (_z == 0) goto L8437;
        A = 0x5F;
        R[0x7F9] = A;
    L8437:
        A = R[0x7FE];
        R[0xED] = A;
    L843C:
        A = R[0xE9];
        _n = _z = A;
        if (A != 0) goto L845B;
        From(0x8442); At_6815E(); if (_to != 0x8442) return;
        A = R[0x7F9];
        if (A == 0) goto L844D;
        A = (byte)(A >> 1);
        A = (byte)(A >> 1);
        R[0x7F9]--;
    L844D:
        C = false;
        Add(R[0x7F0]);
        Y = A;
        A = Read(0x8017 + Y);
        X = A;
        Y = 0x7F;
        _n = _z = Y;
        From(0x845A); Bank6Code1_6810F(); if (_to != 0x845A) return;
    L845B:
        Y = R[0xE4];
        if (Y == 0) goto L8496;
        R[0xEE]--;
        _n = _z = R[0xEE];
        if (R[0xEE] == 0) goto L846B;
        if (R[0xEE] != 0) goto L8490;
    L8465:
        From(0x8467); At_6814F(); if (_to != 0x8467) return;
        R[0x7FD] = A;
    L846B:
        Y = R[0xE4];
        R[0xE4]++;
        A = Read(Word(0xE0) + Y);
        _n = _z = A;
        if (A >= 0x80) goto L8465;
        C = A >= 0x02;
        _n = _z = (byte)(A - 0x02);
        if (A == 0x02) goto L847A;
        C = false;
        Add(0x04);
        _n = _z = A;
    L847A:
        From(0x847C); At_6814B(); if (_to != 0x847C) return;
        if (_z != 0) goto L8486;
        A = 0x00;
        _z = A;
        Write(0x4008, A);
        if (_z == 0) goto L848B;
    L8486:
        A = 0x81;
        Write(0x4008, A);
    L848B:
        A = R[0x7FD];
        R[0xEE] = A;
    L8490:
        A = R[0xEE];
        C = A >= 0x04;
        if (A != 0x04) goto L849B;
    L8496:
        A = 0x00;
        Write(0x4008, A);
    L849B:
        A = R[0xE5];
        _n = _z = A;
        if (A == 0) goto L84D9;
        R[0xEF]--;
        _n = _z = R[0xEF];
        if (R[0xEF] == 0) goto L84AB;
        if (R[0xEF] != 0) goto L84D9;
    L84A5:
        From(0x84A7); At_6814F(); if (_to != 0x84A7) return;
        R[0x7FC] = A;
    L84AB:
        Y = R[0xE5];
        R[0xE5]++;
        A = Read(Word(0xE0) + Y);
        _n = _z = A;
        if (A >= 0x80) goto L84A5;
        if (A != 0) goto L84BC;
        A = R[0x7F6];
        _z = A;
        R[0xE5] = A;
        if (_z != 0) goto L84AB;
    L84BC:
        Y = R[0x7EB];
        if (Y != 0) goto L84D4;
        Y = A;
        A = Read(0x805D + Y);
        Write(0x400C, A);
        A = Read(0x805E + Y);
        Write(0x400E, A);
        A = Read(0x805F + Y);
        Write(0x400F, A);
    L84D4:
        A = R[0x7FC];
        _n = _z = A;
        R[0xEF] = A;
    L84D9:
        Back();
        return;
    }

    private void Bank6Code2_69000()
    {
        A = R[0xEA];
        if (A == 0) goto L900B;
        A = 0x00;
        _n = _z = A;
        Write(0x4015, A);
        if (_z == 0) goto L9030;
    L900B:
        A = 0xFF;
        _n = _z = A;
        Write(0x4017, A);
        From(0x9012); Bank6Code3_6920B(); if (_to != 0x9012) return;
        From(0x9015); At_6990B(); if (_to != 0x9015) return;
        From(0x9018); At_692F4(); if (_to != 0x9018) return;
        From(0x901B); At_69408(); if (_to != 0x901B) return;
        From(0x901E); At_695A7(); if (_to != 0x901E) return;
        From(0x9021); At_69B18(); if (_to != 0x9021) return;
        A = 0x00;
        _n = _z = A;
        R[0xEF] = A;
        R[0xEE] = A;
        R[0xED] = A;
        R[0xEC] = A;
        R[0xEB] = A;
        R[0xE9] = A;
    L9030:
        Back();
        return;
    }

    private void At_69031()
    {
        Write(0x4000, X);
        Write(0x4001, Y);
        Back();
        return;
    }

    private void At_69038()
    {
        Write(0x4004, X);
        Write(0x4005, Y);
        Back();
        return;
    }

    private void At_6903F()
    {
        From(0x9041); At_69031(); if (_to != 0x9041) return;
        At_69042(); return;
    }

    private void At_69042()
    {
        X = 0x00;
        _n = _z = X;
        At_69044(); return;
    }

    private void At_69044()
    {
        Y = A;
        A = Read(0x9190 + Y);
        _n = _z = A;
        if (A == 0) goto L9063;
        Write(0x4002 + X, A);
        C = X >= 0x00;
        _z = (byte)(X - 0x00);
        if (X != 0x00) goto L9055;
        R[0xE6] = A;
        if (_z != 0) goto L905B;
    L9055:
        C = X >= 0x04;
        if (X != 0x04) goto L905B;
        R[0xE7] = A;
    L905B:
        A = Read(0x918F + Y);
        A |= 0x08;
        _n = _z = A;
        Write(0x4003 + X, A);
    L9063:
        Back();
        return;
    }

    private void At_69064()
    {
        From(0x9066); At_69038(); if (_to != 0x9066) return;
        At_69067(); return;
    }

    private void At_69067()
    {
        X = 0x04;
        _n = _z = X;
        if (X != 0) { At_69044(); return; }
        At_6906B(); return;
    }

    private void At_6906B()
    {
        X = 0x08;
        _n = _z = X;
        if (X != 0) { At_69044(); return; }
        At_6906F(); return;
    }

    private void At_6906F()
    {
        X = A;
        _c = (A & 1) != 0;
        A = (byte)(A >> 1 | (C ? 0x80 : 0));
        C = _c;
        A = X;
        _c = (A & 0x80) != 0;
        A = (byte)(A << 1 | (C ? 1 : 0));
        C = _c;
        _c = (A & 0x80) != 0;
        A = (byte)(A << 1 | (C ? 1 : 0));
        C = _c;
        A = (byte)(A << 1 | (C ? 1 : 0));
        A &= 0x07;
        C = false;
        Add(R[0xE5]);
        Y = A;
        A = Read(0x914D + Y);
        _n = _z = A;
        Back();
        return;
    }

    private void At_6907F()
    {
        A = R[0x7F3];
        _n = _z = A;
        if (A != 0) { At_6908C(); return; }
        A = R[0x7F9];
        _n = _z = A;
        if (A != 0) { At_6908C(); return; }
        At_69089(); return;
    }

    private void At_69089()
    {
        A = R[0x7E6];
        _n = _z = A;
        At_6908C(); return;
    }

    private void At_6908C()
    {
        X = 0x00;
        Y = R[0xE6];
        _n = _z = Y;
        if (Y != 0) { At_6909E(); return; }
        A = R[0x7F7];
        _n = _z = A;
        if (A != 0) { At_6909A(); return; }
        At_69097(); return;
    }

    private void At_69097()
    {
        A = R[0x7E7];
        _n = _z = A;
        At_6909A(); return;
    }

    private void At_6909A()
    {
        X = 0x04;
        Y = R[0xE7];
        _n = _z = Y;
        At_6909E(); return;
    }

    private void At_6909E()
    {
        R[0xE8] = Y;
        A = (byte)(A >> 1);
        A = (byte)(A >> 1);
        C = (A & 1) != 0;
        A = (byte)(A >> 1);
        if (C) goto L90AC;
        A = 0xFE;
        C = false;
        Add(R[0xE8]);
        _n = _z = A;
        if (A != 0) goto L90B1;
    L90AC:
        A = 0x02;
        C = false;
        Add(R[0xE8]);
        _n = _z = A;
    L90B1:
        Write(0x4002 + X, A);
        Back();
        return;
    }

    private void At_690B5()
    {
        A = 0x00;
        _n = _z = A;
        R[0x7FF] = A;
        R[0x7FD] = A;
        R[0x7E1] = A;
        R[0x7E0] = A;
        R[0x7DF] = A;
        From(0x90C8); At_69B3B(); if (_to != 0x90C8) return;
        Back();
        return;
    }

    private void At_690CB()
    {
        C = (A & 1) != 0;
        A = (byte)(A >> 1);
        _n = _z = A;
        At_690CC(); return;
    }

    private void At_690CC()
    {
        C = (A & 1) != 0;
        A = (byte)(A >> 1);
        _n = _z = A;
        At_690CD(); return;
    }

    private void At_690CD()
    {
        A = (byte)(A >> 1);
        A = (byte)(A >> 1);
        A = (byte)(A >> 1);
        _z = A;
        R[0x7DE] = A;
        if (_z != 0) goto L90D8;
        R[0x7DE]++;
    L90D8:
        A = R[0x7DC];
        if (A == 0) goto L90E3;
        A = Y;
        C = false;
        Add(R[0x7DE]);
        _n = _z = A;
        Back();
        return;
    L90E3:
        A = Y;
        C = true;
        Sub(R[0x7DE]);
        _n = _z = A;
        Back();
        return;
    }

    private void Bank6Code3_6920B()
    {
        Y = R[0xE9];
        A = R[0x7FA];
        C = (R[0xE9] & 1) != 0;
        R[0xE9] = (byte)(R[0xE9] >> 1);
        if (C) goto L9221;
        C = (R[0xE9] & 1) != 0;
        R[0xE9] = (byte)(R[0xE9] >> 1);
        if (C) goto L9230;
        C = (A & 1) != 0;
        A = (byte)(A >> 1);
        if (C) goto L9264;
        C = (A & 1) != 0;
        A = (byte)(A >> 1);
        if (C) goto L9264;
        goto L9290;
    L9221:
        X = 0xC0;
        A = 0x04;
        _z = A;
        R[0x7FA] = Y;
        R[0x7EE] = X;
        R[0x7ED] = A;
        if (_z != 0) goto L924B;
    L9230:
        R[0x7FA] = Y;
        X = 0xC0;
        R[0x7EE] = X;
        X = 0x03;
        R[0x7DA] = X;
        A = 0x08;
        if (A != 0) goto L9243;
    L9241:
        A = 0x05;
    L9243:
        R[0x7ED] = A;
        A = 0x18;
        R[0x7EC] = A;
    L924B:
        A = Y;
        C = (A & 0x80) != 0;
        A = (byte)(A << 1);
        Y = A;
        A = Read(0x917B + Y);
        Write(0x4012, A);
        A = Read(0x917C + Y);
        Write(0x4013, A);
        A = 0x0F;
        Write(0x4010, A);
        A = 0x0F;
        Write(0x4015, A);
    L9264:
        R[0x7EE]--;
        _z = R[0x7EE];
        if (_z == 0) goto L928B;
        A = R[0x7FA];
        C = A >= 0x01;
        if (A == 0x01) goto L927F;
        R[0x7EC]--;
        _z = R[0x7EC];
        if (_z != 0) goto L927F;
        R[0x7DA]++;
        Y = R[0x7DA];
        C = Y >= 0x08;
        if (Y < 0x08) goto L9241;
    L927F:
        A = R[0x7ED];
        if (A == 0) goto L9290;
        R[0x7ED]--;
        _z = R[0x7ED];
        if (_z == 0) goto L9290;
        if (_z != 0) goto L9296;
    L928B:
        A = 0x00;
        R[0x7FA] = A;
    L9290:
        A = 0x0F;
        _n = _z = A;
        Write(0x4015, A);
        Back();
        return;
    L9296:
        A = 0x1F;
        _n = _z = A;
        Write(0x4015, A);
        Back();
        return;
    }

    private void At_692F4()
    {
        goto L92F4;
    L929C:
        X = 0x00;
        R[0xEC] = X;
        R[0x7FC] = X;
        R[0x7E1] = X;
        R[0x7FA] = X;
        R[0x7E0] = X;
        R[0x7DF] = X;
        X = 0x10;
        Write(0x4000, X);
        Write(0x400C, X);
        X = 0x0F;
        _z = X;
        Write(0x4015, X);
        if (_z != 0) goto L92FD;
    L92BE:
        A = 0x18;
        R[0x7F9] = A;
        R[0x7FF] = Y;
        X = 0x95;
        Y = 0xE3;
        A = 0x52;
        _n = _z = A;
        From(0x92CE); At_6903F(); if (_to != 0x92CE) return;
    L92CF:
        A = R[0x7F9];
        C = A >= 0x0C;
        if (A != 0x0C) goto L92DB;
        A = 0x4E;
        _n = _z = A;
        From(0x92DA); At_69042(); if (_to != 0x92DA) return;
    L92DB:
        goto L939E;
    L92DE:
        R[0x7FF] = Y;
        A = 0x02;
        R[0x7F9] = A;
    L92E6:
        X = 0x9C;
        Y = 0x82;
        _n = _z = Y;
        From(0x92EC); At_69031(); if (_to != 0x92EC) return;
        X = 0x90;
        A = 0x08;
        goto L9398;
    L92F4:
        Y = R[0xEF];
        A = R[0x7FF];
        C = (R[0xEF] & 1) != 0;
        R[0xEF] = (byte)(R[0xEF] >> 1);
        if (C) goto L929C;
    L92FD:
        X = R[0x7DF];
        if (X == 0) goto L9308;
        X = 0x00;
        _n = _z = X;
        R[0x7FF] = X;
        Back();
        return;
    L9308:
        A = (byte)(A >> 1);
        C = (A & 1) != 0;
        A = (byte)(A >> 1);
        if (C) goto L92CF;
        C = (R[0xEF] & 1) != 0;
        R[0xEF] = (byte)(R[0xEF] >> 1);
        if (C) goto L92BE;
        C = (R[0xEF] & 1) != 0;
        R[0xEF] = (byte)(R[0xEF] >> 1);
        if (C) goto L9334;
        C = (A & 1) != 0;
        A = (byte)(A >> 1);
        if (C) goto L934C;
        C = (R[0xEF] & 1) != 0;
        R[0xEF] = (byte)(R[0xEF] >> 1);
        if (C) goto L9334;
        C = (A & 1) != 0;
        A = (byte)(A >> 1);
        if (C) goto L934C;
        C = (A & 1) != 0;
        A = (byte)(A >> 1);
        if (C) goto L92E6;
        C = (R[0xEF] & 1) != 0;
        R[0xEF] = (byte)(R[0xEF] >> 1);
        if (C) goto L92DE;
        C = (A & 1) != 0;
        A = (byte)(A >> 1);
        if (C) goto L9389;
        C = (R[0xEF] & 1) != 0;
        R[0xEF] = (byte)(R[0xEF] >> 1);
        if (C) goto L937A;
        C = (A & 1) != 0;
        A = (byte)(A >> 1);
        if (C) goto L939E;
        C = (R[0xEF] & 1) != 0;
        R[0xEF] = (byte)(R[0xEF] >> 1);
        _n = _z = R[0xEF];
        if (C) goto L93AE;
        Back();
        return;
    L9334:
        R[0x7FF] = Y;
        A = R[0x7FF];
        A &= 0x08;
        if (A != 0) goto L9342;
        A = 0x14;
        if (A != 0) goto L9344;
    L9342:
        A = 0x3B;
    L9344:
        R[0x7F9] = A;
        A = 0x8A;
        Write(0x4001, A);
    L934C:
        A = R[0x7F9];
        A = (byte)(A >> 1);
        C = (A & 1) != 0;
        A = (byte)(A >> 1);
        Y = A;
        A = R[0x7FF];
        A &= 0x08;
        if (A != 0) goto L9364;
        A = Read(0x90F8 + Y);
        Write(0x4000, A);
        A = Read(0x90FE + Y);
        _n = _z = A;
        if (A != 0) goto L9374;
    L9364:
        A = Read(0x9104 + Y);
        Write(0x4000, A);
        A = Y;
        C = (A & 1) != 0;
        A = (byte)(A >> 1);
        if (!C) goto L9372;
        A = 0x54;
        _n = _z = A;
        if (A != 0) goto L9374;
    L9372:
        A = 0x62;
        _n = _z = A;
    L9374:
        From(0x9376); At_69042(); if (_to != 0x9376) return;
        goto L939E;
    L937A:
        A = 0x0C;
        R[0x7F9] = A;
        R[0x7FF] = Y;
        X = 0x1A;
        Y = 0x7F;
        _n = _z = Y;
        From(0x9388); At_69031(); if (_to != 0x9388) return;
    L9389:
        A = R[0x7F9];
        C = A >= 0x06;
        if (A < 0x06) goto L9394;
        X = 0xFF;
        if (X != 0) goto L9396;
    L9394:
        X = 0x00;
    L9396:
        A = 0x0D;
    L9398:
        Write(0x4002, X);
        Write(0x4003, A);
    L939E:
        R[0x7F9]--;
        _n = _z = R[0x7F9];
        if (_z != 0) goto L93AD;
        A = 0x00;
        R[0x7FF] = A;
        A = 0x90;
        _n = _z = A;
        Write(0x4000, A);
    L93AD:
        Back();
        return;
    L93AE:
        R[0x7FF] = Y;
        A = 0x30;
        R[0x7F9] = A;
        X = 0x96;
        Y = 0x7F;
        _n = _z = Y;
        From(0x93BC); At_69031(); if (_to != 0x93BC) return;
        X = 0x60;
        A = 0x70;
        _n = _z = A;
        if (A != 0) goto L9398;
        At_693C3(); return;
    }

    private void At_693C3()
    {
        R[0x7FE] = Y;
        A = 0x00;
        R[0x7FF] = A;
        R[0x7FD] = A;
        R[0x7E1] = A;
        R[0x7E0] = A;
        R[0x7DF] = A;
        R[0x7FB] = A;
        A = 0x10;
        Write(0x400C, A);
        A = 0x00;
        _n = _z = A;
        Write(0x4008, A);
        Back();
        return;
    }

    private void At_69408()
    {
        goto L9408;
    L93E5:
        R[0x7FE] = Y;
        From(0x93EA); At_690B5(); if (_to != 0x93EA) return;
        A = 0x79;
        R[0x7F7] = A;
        X = 0x9F;
        Y = 0xC5;
        A = 0x58;
        _n = _z = A;
        From(0x93F8); At_69064(); if (_to != 0x93F8) return;
    L93F9:
        A = R[0x7F7];
        C = A >= 0x01;
        if (A != 0x01) goto L9405;
        A = 0x22;
        _n = _z = A;
        From(0x9404); At_69067(); if (_to != 0x9404) return;
    L9405:
        goto L9512;
    L9408:
        Y = R[0xEE];
        A = R[0x7FE];
        C = (R[0xEE] & 1) != 0;
        R[0xEE] = (byte)(R[0xEE] >> 1);
        _n = _z = R[0xEE];
        if (C) goto L93E5;
        C = (A & 1) != 0;
        A = (byte)(A >> 1);
        if (C) goto L93F9;
        C = (R[0xEE] & 1) != 0;
        R[0xEE] = (byte)(R[0xEE] >> 1);
        _n = _z = R[0xEE];
        if (C) goto L942B;
        C = (A & 1) != 0;
        A = (byte)(A >> 1);
        if (C) goto L9447;
        C = (R[0xEE] & 1) != 0;
        R[0xEE] = (byte)(R[0xEE] >> 1);
        _n = _z = R[0xEE];
        if (C) goto L9425;
        C = (A & 1) != 0;
        A = (byte)(A >> 1);
        if (C) goto L9428;
        goto L9515;
    L9425:
        goto L9490;
    L9428:
        goto L94AE;
    L942B:
        From(0x942D); At_693C3(); if (_to != 0x942D) return;
        A = 0x50;
        X = 0x8F;
        R[0x7F7] = A;
        R[0x7F6] = X;
        X = 0x5E;
        Y = 0x81;
        _n = _z = Y;
        From(0x943E); At_69031(); if (_to != 0x943E) return;
        From(0x9441); At_69038(); if (_to != 0x9441) return;
        A = 0x00;
        R[0x7DC] = A;
    L9447:
        A = R[0x7F7];
        C = A >= 0x28;
        if (A != 0x28) goto L9453;
        A = 0x01;
        R[0x7DC] = A;
    L9453:
        A = R[0x7F6];
        Y = A;
        _n = _z = Y;
        From(0x9459); At_690CC(); if (_to != 0x9459) return;
        R[0x7F6] = A;
        _c = (A & 0x80) != 0;
        A = (byte)(A << 1 | (C ? 1 : 0));
        C = _c;
        _c = (A & 0x80) != 0;
        A = (byte)(A << 1 | (C ? 1 : 0));
        C = _c;
        Write(0x4002, A);
        Write(0x4006, A);
        A = (byte)(A << 1 | (C ? 1 : 0));
        A &= 0x03;
        A |= 0x08;
        Write(0x4003, A);
        Write(0x4007, A);
        A = R[0x7F7];
        C = A >= 0x0F;
        if (A >= 0x0F) goto L948D;
        A |= 0x90;
        Write(0x4000, A);
        Write(0x4004, A);
        A = R[0x7F7];
        C = A >= 0x01;
        _n = _z = (byte)(A - 0x01);
        if (A != 0x01) goto L948D;
        From(0x9488); At_69B43(); if (_to != 0x9488) return;
        A = 0x04;
        R[0xEB] = A;
    L948D:
        goto L953C;
    L9490:
        From(0x9492); At_693C3(); if (_to != 0x9492) return;
        A = 0x10;
        Write(0x4000, A);
        A = 0x24;
        X = 0xA0;
        R[0x7F7] = A;
        R[0x7F6] = X;
        X = 0x9E;
        Y = 0x82;
        _n = _z = Y;
        From(0x94A8); At_69038(); if (_to != 0x94A8) return;
        A = 0x00;
        R[0x7DC] = A;
    L94AE:
        A = R[0x7F7];
        C = A >= 0x10;
        if (A != 0x10) goto L94BA;
        A = 0x00;
        R[0x7DC] = A;
    L94BA:
        A = R[0x7F6];
        Y = A;
        _n = _z = Y;
        From(0x94C0); At_690CD(); if (_to != 0x94C0) return;
        R[0x7F6] = A;
        _c = (A & 0x80) != 0;
        A = (byte)(A << 1 | (C ? 1 : 0));
        C = _c;
        _c = (A & 0x80) != 0;
        A = (byte)(A << 1 | (C ? 1 : 0));
        C = _c;
        Write(0x4006, A);
        A = (byte)(A << 1 | (C ? 1 : 0));
        A &= 0x03;
        A |= 0x08;
        Write(0x4007, A);
        A = R[0x7F7];
        C = A >= 0x0F;
        if (A >= 0x0F) goto L94DD;
        A |= 0x10;
        Write(0x4004, A);
    L94DD:
        R[0x7F7]--;
        _n = _z = R[0x7F7];
        if (_z != 0) goto L94EC;
        A = 0x00;
        R[0x7FE] = A;
        A = 0x10;
        _n = _z = A;
        Write(0x4004, A);
    L94EC:
        Back();
        return;
    L94ED:
        R[0x7FE] = Y;
        A = 0x0C;
        R[0x7F7] = A;
        X = 0x9F;
        Y = 0x7F;
        A = 0x22;
        _n = _z = A;
        From(0x94FD); At_69064(); if (_to != 0x94FD) return;
    L94FE:
        A = R[0x7F7];
        C = A >= 0x08;
        if (A != 0x08) goto L9509;
        A = 0x28;
        _n = _z = A;
        if (A != 0) goto L950F;
    L9509:
        C = A >= 0x04;
        if (A != 0x04) goto L9512;
        A = 0x32;
        _n = _z = A;
    L950F:
        From(0x9511); At_69067(); if (_to != 0x9511) return;
    L9512:
        goto L953C;
    L9515:
        C = (R[0xEE] & 1) != 0;
        R[0xEE] = (byte)(R[0xEE] >> 1);
        if (C) goto L94ED;
        C = (A & 1) != 0;
        A = (byte)(A >> 1);
        if (C) goto L94FE;
        C = (R[0xEE] & 1) != 0;
        R[0xEE] = (byte)(R[0xEE] >> 1);
        if (C) goto L952B;
        C = (A & 1) != 0;
        A = (byte)(A >> 1);
        if (C) goto L953C;
        C = (R[0xEE] & 1) != 0;
        R[0xEE] = (byte)(R[0xEE] >> 1);
        if (C) goto L954C;
        C = (A & 1) != 0;
        A = (byte)(A >> 1);
        _n = _z = A;
        if (C) goto L953C;
        Back();
        return;
    L952B:
        R[0x7FE] = Y;
        A = 0x10;
        R[0x7F7] = A;
        X = 0x82;
        Y = 0xCF;
        A = 0x3C;
        _n = _z = A;
        From(0x953B); At_69064(); if (_to != 0x953B) return;
    L953C:
        R[0x7F7]--;
        _n = _z = R[0x7F7];
        if (_z != 0) goto L954B;
        A = 0x00;
        R[0x7FE] = A;
        A = 0x90;
        _n = _z = A;
        Write(0x4004, A);
    L954B:
        Back();
        return;
    L954C:
        A = 0x03;
        R[0x7FE] = Y;
        R[0x7F7] = A;
        R[0x7F6]++;
        A = R[0x7F6];
        C = (A & 1) != 0;
        A = (byte)(A >> 1);
        if (C) goto L9561;
        A = 0x04;
        if (A != 0) goto L9563;
    L9561:
        A = 0x10;
    L9563:
        X = 0x1C;
        Y = 0x83;
        _n = _z = Y;
        From(0x9569); At_69064(); if (_to != 0x9569) return;
        if (_z != 0) goto L953C;
        At_6956C(); return;
    }

    private void At_6956C()
    {
        A = 0x06;
        X = 0x18;
        R[0x7FD] = Y;
        R[0x7F5] = A;
        Write(0x4008, X);
        A = 0x0A;
        _n = _z = A;
        From(0x957D); At_6906B(); if (_to != 0x957D) return;
        X = 0x0C;
        A = 0x1A;
        Y = 0x08;
        _n = _z = Y;
        From(0x9586); At_6959D(); if (_to != 0x9586) return;
        At_69587(); return;
    }

    private void At_69587()
    {
        R[0x7F5]--;
        _n = _z = R[0x7F5];
        if (_z != 0) goto L9596;
        A = 0x00;
        R[0x7FD] = A;
        A = 0x10;
        _n = _z = A;
        Write(0x400C, A);
    L9596:
        Back();
        return;
    }

    private void At_6959D()
    {
        Write(0x400F, Y);
        Write(0x400E, X);
        Write(0x400C, A);
        Back();
        return;
    }

    private void At_695A7()
    {
        goto L95A7;
    L9597:
        A = 0x1D;
        X = 0x0F;
        Y = 0x28;
        _n = _z = Y;
        At_6959D(); return;
    L95A7:
        A = R[0x7E0];
        if (A == 0) goto L95B2;
        A = 0x00;
        _n = _z = A;
        R[0x7FD] = A;
        Back();
        return;
    L95B2:
        Y = R[0xED];
        A = R[0x7FD];
        R[0xED] = (byte)(R[0xED] >> 1);
        A = (byte)(A >> 1);
        C = (R[0xED] & 1) != 0;
        R[0xED] = (byte)(R[0xED] >> 1);
        _n = _z = R[0xED];
        if (C) { At_6956C(); return; }
        C = (A & 1) != 0;
        A = (byte)(A >> 1);
        _n = _z = A;
        if (C) { At_69587(); return; }
        C = (R[0xED] & 1) != 0;
        R[0xED] = (byte)(R[0xED] >> 1);
        if (C) goto L95E6;
        C = (A & 1) != 0;
        A = (byte)(A >> 1);
        if (C) goto L95EE;
        R[0xED] = (byte)(R[0xED] >> 1);
        A = (byte)(A >> 1);
        C = (R[0xED] & 1) != 0;
        R[0xED] = (byte)(R[0xED] >> 1);
        if (C) goto L95E6;
        C = (A & 1) != 0;
        A = (byte)(A >> 1);
        if (C) goto L95EE;
        C = (R[0xED] & 1) != 0;
        R[0xED] = (byte)(R[0xED] >> 1);
        if (C) goto L9604;
        C = (A & 1) != 0;
        A = (byte)(A >> 1);
        if (C) goto L960C;
        C = (R[0xED] & 1) != 0;
        R[0xED] = (byte)(R[0xED] >> 1);
        if (C) goto L9597;
        A = (byte)(A >> 1);
        C = (A & 1) != 0;
        A = (byte)(A >> 1);
        if (C) goto L960C;
        C = (R[0xED] & 1) != 0;
        R[0xED] = (byte)(R[0xED] >> 1);
        _n = _z = R[0xED];
        if (C) goto L9604;
        Back();
        return;
    L95E6:
        A = 0x10;
        R[0x7F5] = A;
        R[0x7FD] = Y;
    L95EE:
        A = R[0x7F5];
        A = (byte)(A >> 1);
        Y = A;
        A = R[0x7FD];
        A &= 0x10;
        if (A != 0) goto L95FF;
        A = Read(0x912C + Y);
        if (A != 0) goto L9612;
    L95FF:
        A = Read(0x9123 + Y);
        if (A != 0) goto L9612;
    L9604:
        R[0x7FD] = Y;
        A = 0x0F;
        R[0x7F5] = A;
    L960C:
        Y = R[0x7F5];
        A = Read(0x90E8 + Y);
    L9612:
        X = A;
        A = R[0x7FD];
        A &= 0x20;
        if (A == 0) goto L9622;
        A = X;
        A &= 0x0F;
        C = true;
        Sub(0x02);
        if (A != 0) goto L9625;
    L9622:
        A = X;
        A &= 0x0F;
    L9625:
        Write(0x400E, A);
        A = X;
        A = (byte)(A >> 1);
        A = (byte)(A >> 1);
        A = (byte)(A >> 1);
        C = (A & 1) != 0;
        A = (byte)(A >> 1);
        A |= 0x10;
        Write(0x400C, A);
        A = 0x08;
        _n = _z = A;
        Write(0x400F, A);
        At_69587();
        return;
    }

    private void Bank6Code4_69794()
    {
        R[0x7FC] = Y;
        R[0x7E1] = Y;
        R[0x7F3] = A;
        R[0x7F2] = X;
        A = 0xC0;
        R[0x7DD] = A;
        A = R[0x7DF];
        if (A == 0) goto L97AF;
        A = 0x10;
        Write(0x4000, A);
    L97AF:
        A = 0x01;
        R[0x7E0] = A;
        A = 0x00;
        _n = _z = A;
        R[0x7DF] = A;
        Back();
        return;
    }

    private void At_697BA()
    {
        R[0x7FC] = Y;
        R[0x7E1] = Y;
        R[0x7F3] = A;
        R[0x7F2] = X;
        A = 0xC0;
        R[0x7DD] = A;
        A = R[0x7E0];
        if (A == 0) goto L97D5;
        A = 0x10;
        Write(0x400C, A);
    L97D5:
        A = 0x01;
        R[0x7DF] = A;
        A = 0x00;
        _n = _z = A;
        R[0x7E0] = A;
        Back();
        return;
    }

    private void At_697EC()
    {
        A = R[0x7F3];
        Y = R[0x7F2];
        T = Read(0x963A + Y);
        C = A >= T;
        _n = _z = (byte)(A - T);
        if (_z != 0) { At_69805(); return; }
        A = Read(0x963F + Y);
        _n = _z = A;
        From(0x97FC); At_69042(); if (_to != 0x97FC) return;
        A = R[0x7F2];
        _n = _z = A;
        if (A == 0) { At_69805(); return; }
        R[0x7F2]--;
        _n = _z = R[0x7F2];
        At_69805(); return;
    }

    private void At_69805()
    {
        A = R[0x7F3];
        A = (byte)(A >> 1);
        C = (A & 1) != 0;
        A = (byte)(A >> 1);
        Y = A;
        A = Read(0x9670 + Y);
        _n = _z = A;
        Write(0x4000, A);
        From(0x9813); At_6907F(); if (_to != 0x9813) return;
        At_698E9();
        return;
    }

    private void At_69828()
    {
        Y = R[0x7F3];
        A = Read(0x969F + Y);
        _n = _z = A;
        Write(0x400C, A);
        At_698E9();
        return;
    }

    private void At_69847()
    {
        R[0x7EF] = A;
        A = 0x00;
        R[0x7FF] = A;
        R[0x7FE] = A;
        R[0x7FD] = A;
        R[0x7FA] = A;
        A = 0x0F;
        _n = _z = A;
        Write(0x4015, A);
        From(0x985F); At_69B3B(); if (_to != 0x985F) return;
        At_69860(); return;
    }

    private void At_69860()
    {
        Y = R[0x7F1];
        A = R[0x7F0];
        if (A == 0) goto L986D;
        A = Read(0x9726 + Y);
        if (A != 0) goto L9870;
    L986D:
        A = Read(0x9736 + Y);
    L9870:
        Write(0x4000, A);
        A = R[0x7F3];
        Y = R[0x7F2];
        T = Read(0x96DD + Y);
        C = A >= T;
        _z = (byte)(A - T);
        if (_z != 0) goto L98BD;
        Y++;
        A = Y;
        A = (byte)(A >> 1);
        Y = A;
        A = Read(0x970D + Y);
        R[0x7F1] = A;
        A = R[0x7F2];
        C = (A & 1) != 0;
        A = (byte)(A >> 1);
        if (C) goto L9894;
        A = 0xCA;
        X = 0x00;
        if (X == 0) goto L9898;
    L9894:
        A = 0xCA;
        X = 0x01;
    L9898:
        R[0x7F0] = X;
        Write(0x4001, A);
        A = R[0x7F2];
        if (A == 0) goto L98A6;
        R[0x7F2]--;
    L98A6:
        Y = R[0x7EF];
        A = Read(0x96D5 + Y);
        Write(0x4002, A);
        A = Read(0x96D9 + Y);
        Write(0x4003, A);
        Y--;
        if (Y != 0) goto L98BA;
        Y = 0x04;
    L98BA:
        R[0x7EF] = Y;
    L98BD:
        A = R[0x7F1];
        _n = _z = A;
        if (A == 0) goto L98C5;
        R[0x7F1]--;
        _n = _z = R[0x7F1];
    L98C5:
        At_698E9();
        return;
    }

    private void At_698E9()
    {
        R[0x7F3]--;
        _n = _z = R[0x7F3];
        if (_z != 0) goto L990A;
        A = R[0x7DF];
        if (A == 0) goto L98FA;
        A = 0x10;
        _z = A;
        Write(0x4000, A);
        if (_z != 0) goto L98FF;
    L98FA:
        A = 0x10;
        Write(0x400C, A);
    L98FF:
        A = 0x00;
        _n = _z = A;
        R[0x7E1] = A;
        R[0x7DF] = A;
        R[0x7E0] = A;
    L990A:
        Back();
        return;
    }

    private void At_6990B()
    {
        goto L990B;
    L97E0:
        A = 0x7F;
        X = 0x04;
        _n = _z = X;
        From(0x97E6); At_697BA(); if (_to != 0x97E6) return;
        A = 0x7F;
        _n = _z = A;
        Write(0x4001, A);
        At_697EC(); return;
    L9817:
        A = 0x06;
        X = 0x00;
        _n = _z = X;
        From(0x981D); Bank6Code4_69794(); if (_to != 0x981D) return;
        A = 0x05;
        Write(0x400E, A);
        A = 0x08;
        _n = _z = A;
        Write(0x400F, A);
        At_69828(); return;
    L990B:
        A = R[0x7DD];
        _z = A;
        if (A != 0) goto L9915;
        R[0x7FC] = A;
        if (_z == 0) goto L9918;
    L9915:
        R[0x7DD]--;
    L9918:
        Y = R[0xEC];
        A = R[0x7E1];
        C = Y >= 0xC0;
        if (Y == 0xC0) goto L997E;
        C = Y >= 0x60;
        _n = _z = (byte)(Y - 0x60);
        if (Y == 0x60) goto L9981;
        At_69925(); return;
    L997E:
        goto L97E0;
    L9981:
        goto L9817;
    }

    private void At_69925()
    {
        goto L9925;
    L9834:
        A = 0xC0;
        X = 0x30;
        _n = _z = X;
        From(0x983A); At_697BA(); if (_to != 0x983A) return;
        A = 0x0F;
        R[0x7F1] = A;
        A = 0x00;
        R[0x7F0] = A;
        A = 0x04;
        _n = _z = A;
        At_69847(); return;
    L98C8:
        A = 0x1F;
        X = 0x00;
        _n = _z = X;
        From(0x98CE); At_697BA(); if (_to != 0x98CE) return;
        A = 0x8A;
        Write(0x4001, A);
    L98D4:
        A = R[0x7F3];
        C = (A & 1) != 0;
        A = (byte)(A >> 1);
        Y = A;
        A = Read(0x96A6 + Y);
        Write(0x4000, A);
        A = R[0x7F3];
        Y = A;
        A = Read(0x96B6 + Y);
        _n = _z = A;
        From(0x98E8); At_69042(); if (_to != 0x98E8) return;
        At_698E9(); return;
    L9925:
        C = (R[0xEC] & 1) != 0;
        R[0xEC] = (byte)(R[0xEC] >> 1);
        if (C) goto L9966;
        C = (R[0xEC] & 1) != 0;
        R[0xEC] = (byte)(R[0xEC] >> 1);
        if (C) goto L9969;
        C = (R[0xEC] & 1) != 0;
        R[0xEC] = (byte)(R[0xEC] >> 1);
        if (C) goto L996C;
        C = (R[0xEC] & 1) != 0;
        R[0xEC] = (byte)(R[0xEC] >> 1);
        if (C) goto L996F;
        C = (R[0xEC] & 1) != 0;
        R[0xEC] = (byte)(R[0xEC] >> 1);
        if (C) goto L9972;
        C = (R[0xEC] & 1) != 0;
        R[0xEC] = (byte)(R[0xEC] >> 1);
        if (C) goto L9975;
        C = (R[0xEC] & 1) != 0;
        R[0xEC] = (byte)(R[0xEC] >> 1);
        if (C) goto L9978;
        C = (R[0xEC] & 1) != 0;
        R[0xEC] = (byte)(R[0xEC] >> 1);
        if (C) goto L997B;
        C = A >= 0xC0;
        _n = _z = (byte)(A - 0xC0);
        if (A == 0xC0) goto L999C;
        C = A >= 0x60;
        _n = _z = (byte)(A - 0x60);
        if (A == 0x60) goto L999F;
        C = (A & 1) != 0;
        A = (byte)(A >> 1);
        _n = _z = A;
        if (C) goto L9984;
        C = (A & 1) != 0;
        A = (byte)(A >> 1);
        if (C) goto L9987;
        C = (A & 1) != 0;
        A = (byte)(A >> 1);
        if (C) goto L998A;
        C = (A & 1) != 0;
        A = (byte)(A >> 1);
        if (C) goto L998D;
        C = (A & 1) != 0;
        A = (byte)(A >> 1);
        if (C) goto L9990;
        C = (A & 1) != 0;
        A = (byte)(A >> 1);
        if (C) goto L9993;
        C = (A & 1) != 0;
        A = (byte)(A >> 1);
        if (C) goto L9996;
        C = (A & 1) != 0;
        A = (byte)(A >> 1);
        _n = _z = A;
        if (C) goto L9999;
        Back();
        return;
    L9966:
        goto L9834;
    L9969:
        goto L98C8;
    L996C:
        goto L99A2;
    L996F:
        goto L9A20;
    L9972:
        goto L9A48;
    L9975:
        goto L9A70;
    L9978:
        goto L9A98;
    L997B:
        goto L9AD1;
    L9984:
        At_69860();
        return;
    L9987:
        goto L98D4;
    L998A:
        goto L99B8;
    L998D:
        goto L9A2C;
    L9990:
        goto L9A54;
    L9993:
        goto L9A7C;
    L9996:
        goto L9AAB;
    L9999:
        goto L9ADD;
    L999C:
        At_697EC();
        return;
    L999F:
        At_69828();
        return;
    L99A2:
        A = 0x60;
        X = 0x0C;
        _n = _z = X;
        From(0x99A8); At_697BA(); if (_to != 0x99A8) return;
        A = 0x0F;
        R[0x7F1] = A;
        A = 0x00;
        R[0x7F0] = A;
        A = 0x04;
        R[0x7EF] = A;
    L99B8:
        Y = R[0x7F1];
        A = R[0x7F0];
        if (A == 0) goto L99C5;
        A = Read(0x976C + Y);
        if (A != 0) goto L99C8;
    L99C5:
        A = Read(0x975C + Y);
    L99C8:
        Write(0x4000, A);
        A = R[0x7F3];
        Y = R[0x7F2];
        T = Read(0x9749 + Y);
        C = A >= T;
        _n = _z = (byte)(A - T);
        if (_z != 0) { At_69A15(); return; }
        Y++;
        A = Y;
        A = (byte)(A >> 1);
        Y = A;
        A = Read(0x9755 + Y);
        R[0x7F1] = A;
        A = R[0x7F2];
        C = (A & 1) != 0;
        A = (byte)(A >> 1);
        _n = _z = A;
        if (C) { At_699EC(); return; }
        At_699E6(); return;
    L9A20:
        A = 0x7F;
        X = 0x06;
        _n = _z = X;
        From(0x9A26); At_697BA(); if (_to != 0x9A26) return;
        A = 0x7F;
        Write(0x4001, A);
    L9A2C:
        A = R[0x7F3];
        Y = R[0x7F2];
        T = Read(0x9644 + Y);
        C = A >= T;
        _n = _z = (byte)(A - T);
        if (_z != 0) goto L9A45;
        A = Read(0x964B + Y);
        _n = _z = A;
        From(0x9A3C); At_69042(); if (_to != 0x9A3C) return;
        A = R[0x7F2];
        _n = _z = A;
        if (A == 0) goto L9A45;
        R[0x7F2]--;
        _n = _z = R[0x7F2];
    L9A45:
        At_69805();
        return;
    L9A48:
        A = 0x7F;
        X = 0x05;
        _n = _z = X;
        From(0x9A4E); At_697BA(); if (_to != 0x9A4E) return;
        A = 0x7F;
        Write(0x4001, A);
    L9A54:
        A = R[0x7F3];
        Y = R[0x7F2];
        T = Read(0x9652 + Y);
        C = A >= T;
        _n = _z = (byte)(A - T);
        if (_z != 0) goto L9A6D;
        A = Read(0x9658 + Y);
        _n = _z = A;
        From(0x9A64); At_69042(); if (_to != 0x9A64) return;
        A = R[0x7F2];
        _n = _z = A;
        if (A == 0) goto L9A6D;
        R[0x7F2]--;
        _n = _z = R[0x7F2];
    L9A6D:
        At_69805();
        return;
    L9A70:
        A = 0x9F;
        X = 0x08;
        _n = _z = X;
        From(0x9A76); At_697BA(); if (_to != 0x9A76) return;
        A = 0x7F;
        Write(0x4001, A);
    L9A7C:
        A = R[0x7F3];
        Y = R[0x7F2];
        T = Read(0x965E + Y);
        C = A >= T;
        _n = _z = (byte)(A - T);
        if (_z != 0) goto L9A95;
        A = Read(0x9667 + Y);
        _n = _z = A;
        From(0x9A8C); At_69042(); if (_to != 0x9A8C) return;
        A = R[0x7F2];
        _n = _z = A;
        if (A == 0) goto L9A95;
        R[0x7F2]--;
        _n = _z = R[0x7F2];
    L9A95:
        At_69805();
        return;
    L9A98:
        A = 0x60;
        X = 0x8F;
        _n = _z = X;
        From(0x9A9E); At_697BA(); if (_to != 0x9A9E) return;
        A = 0x00;
        R[0x7DC] = A;
        X = 0x5D;
        Y = 0x81;
        _n = _z = Y;
        From(0x9AAA); At_69031(); if (_to != 0x9AAA) return;
    L9AAB:
        A = R[0x7F2];
        Y = A;
        _n = _z = Y;
        From(0x9AB1); At_690CB(); if (_to != 0x9AB1) return;
        R[0x7F2] = A;
        _c = (A & 0x80) != 0;
        A = (byte)(A << 1 | (C ? 1 : 0));
        C = _c;
        _c = (A & 0x80) != 0;
        A = (byte)(A << 1 | (C ? 1 : 0));
        C = _c;
        Write(0x4002, A);
        A = (byte)(A << 1 | (C ? 1 : 0));
        A &= 0x03;
        A |= 0x08;
        Write(0x4003, A);
        A = R[0x7F3];
        C = A >= 0x0D;
        _n = _z = (byte)(A - 0x0D);
        if (A >= 0x0D) goto L9ACE;
        A |= 0x90;
        _n = _z = A;
        Write(0x4000, A);
    L9ACE:
        At_698E9();
        return;
    L9AD1:
        A = 0x6B;
        X = 0x1B;
        _n = _z = X;
        From(0x9AD7); Bank6Code4_69794(); if (_to != 0x9AD7) return;
        A = 0x05;
        R[0x7F1] = A;
    L9ADD:
        A = R[0x7F3];
        Y = R[0x7F1];
        _z = (byte)(A - Read(0x978E + Y));
        if (_z != 0) goto L9AF5;
        A = R[0x7F1];
        if (A == 0) goto L9AF0;
        R[0x7F1]--;
    L9AF0:
        A = 0x1B;
        R[0x7F2] = A;
    L9AF5:
        A = R[0x7F2];
        A = (byte)(A >> 1);
        Y = A;
        A = Read(0x9780 + Y);
        X = A;
        A &= 0x0F;
        Write(0x400E, A);
        A = X;
        A = (byte)(A >> 1);
        A = (byte)(A >> 1);
        A = (byte)(A >> 1);
        C = (A & 1) != 0;
        A = (byte)(A >> 1);
        A |= 0x10;
        Write(0x400C, A);
        A = 0x08;
        Write(0x400F, A);
        R[0x7F2]--;
        _n = _z = R[0x7F2];
        At_698E9();
        return;
    }

    private void At_699E6()
    {
        A = 0xCA;
        X = 0x00;
        _n = _z = X;
        if (X == 0) { At_699F0(); return; }
        At_699EC(); return;
    }

    private void At_699EC()
    {
        A = 0xBB;
        X = 0x01;
        _n = _z = X;
        At_699F0(); return;
    }

    private void At_699F0()
    {
        R[0x7F0] = X;
        Write(0x4001, A);
        A = R[0x7F2];
        if (A == 0) goto L99FE;
        R[0x7F2]--;
    L99FE:
        Y = R[0x7EF];
        A = Read(0x9745 + Y);
        _n = _z = A;
        At_69A04(); return;
    }

    private void At_69A04()
    {
        Write(0x4002, A);
        A = Read(0x977B + Y);
        Write(0x4003, A);
        Y--;
        _n = _z = Y;
        if (Y != 0) goto L9A12;
        Y = 0x04;
        _n = _z = Y;
    L9A12:
        R[0x7EF] = Y;
        At_69A15(); return;
    }

    private void At_69A15()
    {
        A = R[0x7F1];
        _n = _z = A;
        if (A == 0) goto L9A1D;
        R[0x7F1]--;
        _n = _z = R[0x7F1];
    L9A1D:
        At_698E9();
        return;
    }

    private void At_69B18()
    {
        A = R[0xEB];
        if (A != 0) goto L9B61;
        A = R[0x7FB];
        _n = _z = A;
        if (A == 0) { At_69B4E(); return; }
        goto L9C87;
    L9B24:
        A = R[0x707];
        C = A >= 0x05;
        if (A != 0x05) goto L9B34;
        A = R[0x7FB];
        A &= 0x5F;
        _n = _z = A;
        if (A != 0) goto L9B4F;
        if (A == 0) { At_69B3B(); return; }
    L9B34:
        A = R[0x7FB];
        A &= 0x1F;
        _n = _z = A;
        if (A != 0) goto L9B4F;
        At_69B3B(); return;
    L9B4F:
        A &= 0x01;
        if (A == 0) goto L9B57;
        A = 0x02;
        if (A != 0) goto L9B61;
    L9B57:
        A = R[0x7FB];
        A &= 0x4E;
        if (A != 0) goto L9B61;
        A = R[0x7DB];
    L9B61:
        X = A;
        A &= 0x10;
        if (A == 0) goto L9B70;
        A = R[0x7FB];
        A &= 0x0F;
        if (A == 0) goto L9B70;
        R[0x7DB] = A;
    L9B70:
        A = X;
        _n = _z = A;
        if (A == 0) { At_69B3B(); return; }
        R[0x7FB] = A;
        Y = 0x00;
        R[0xE3] = Y;
    L9B7A:
        Y++;
        C = (A & 1) != 0;
        A = (byte)(A >> 1);
        if (!C) goto L9B7A;
        R[0xE2] = Y;
    L9B80:
        A = R[0x707];
        if (A != 0) goto L9BBC;
        Y = R[0xE2];
        A = Read(0x9FFF + Y);
        C = false;
        Add(R[0xE3]);
        R[0xE3]++;
        Y = A;
        A = Read(0xA000 + Y);
        Y = A;
        if (Y == 0) goto L9B24;
        A = Read(0xA000 + Y);
        R[0xE5] = A;
        A = Read(0xA001 + Y);
        R[0xE0] = A;
        A = Read(0xA002 + Y);
        R[0xE1] = A;
        A = Read(0xA003 + Y);
        R[0x7E9] = A;
        A = Read(0xA004 + Y);
        R[0x7EA] = A;
        A = Read(0xA005 + Y);
        R[0x7E8] = A;
        R[0xE4] = A;
        goto L9C74;
    L9BBC:;
        if (A == 0x01) goto L9BC4;
        if (A != 0x02) goto L9BFB;
    L9BC4:
        Y = R[0xE2];
        A = Read(0xA3C9 + Y);
        C = false;
        Add(R[0xE3]);
        R[0xE3]++;
        Y = A;
        A = Read(0xA3CA + Y);
        Y = A;
        if (Y == 0) goto L9C3A;
        A = Read(0xA3CA + Y);
        R[0xE5] = A;
        A = Read(0xA3CB + Y);
        R[0xE0] = A;
        A = Read(0xA3CC + Y);
        R[0xE1] = A;
        A = Read(0xA3CD + Y);
        R[0x7E9] = A;
        A = Read(0xA3CE + Y);
        R[0x7EA] = A;
        A = Read(0xA3CF + Y);
        R[0x7E8] = A;
        R[0xE4] = A;
        goto L9C74;
    L9BFB:;
        if (A == 0x03) goto L9C03;
        if (A != 0x04) goto L9C40;
    L9C03:
        Y = R[0xE2];
        A = Read(0xA62E + Y);
        C = false;
        Add(R[0xE3]);
        R[0xE3]++;
        Y = A;
        A = Read(0xA62F + Y);
        Y = A;
        if (Y == 0) goto L9C3A;
        A = Read(0xA62F + Y);
        R[0xE5] = A;
        A = Read(0xA630 + Y);
        R[0xE0] = A;
        A = Read(0xA631 + Y);
        R[0xE1] = A;
        A = Read(0xA632 + Y);
        R[0x7E9] = A;
        A = Read(0xA633 + Y);
        R[0x7EA] = A;
        A = Read(0xA634 + Y);
        R[0x7E8] = A;
        R[0xE4] = A;
        goto L9C74;
    L9C3A:
        goto L9B24;
    L9C3D:
        goto L9B80;
    L9C40:
        Y = R[0xE2];
        A = Read(0xA935 + Y);
        C = false;
        Add(R[0xE3]);
        R[0xE3]++;
        Y = A;
        A = Read(0xA936 + Y);
        Y = A;
        if (Y == 0) goto L9C3A;
        A = Read(0xA936 + Y);
        R[0xE5] = A;
        A = Read(0xA937 + Y);
        R[0xE0] = A;
        A = Read(0xA938 + Y);
        R[0xE1] = A;
        A = Read(0xA939 + Y);
        R[0x7E9] = A;
        A = Read(0xA93A + Y);
        R[0x7EA] = A;
        A = Read(0xA93B + Y);
        R[0x7E8] = A;
        R[0xE4] = A;
    L9C74:
        A = 0x00;
        R[0x7EB] = A;
        A = 0x01;
        R[0x7E7] = A;
        R[0x7E6] = A;
        R[0x7E5] = A;
        R[0x7E4] = A;
    L9C87:
        A = R[0x7FE];
        if (A == 0) goto L9C91;
        A = 0x00;
        R[0x7E3] = A;
    L9C91:
        R[0x7E7]--;
        _z = R[0x7E7];
        if (_z != 0) goto L9CC3;
        Y = R[0x7EB];
        R[0x7EB]++;
        A = Read(Word(0xE0) + Y);
        _n = _z = A;
        if (A == 0) goto L9C3D;
        From(0x9CA2); At_6906F(); if (_to != 0x9CA2) return;
        R[0x7E7] = A;
        A = R[0x7FE];
        if (A != 0) goto L9CDE;
        A = X;
        A &= 0x3E;
        _n = _z = A;
        From(0x9CB0); At_69067(); if (_to != 0x9CB0) return;
        if (_z == 0) goto L9CC3;
        A = R[0x7FB];
        A &= 0x04;
        if (A == 0) goto L9CBE;
        A = 0x18;
        if (A != 0) goto L9CC0;
    L9CBE:
        A = 0x2F;
    L9CC0:
        R[0x7E3] = A;
    L9CC3:
        A = R[0x7FE];
        _n = _z = A;
        if (A != 0) goto L9CDE;
        From(0x9CCA); At_69097(); if (_to != 0x9CCA) return;
        A = R[0x7E3];
        if (A == 0) goto L9CD4;
        C = (A & 1) != 0;
        A = (byte)(A >> 1);
        R[0x7E3]--;
    L9CD4:
        Y = A;
        A = Read(0x9135 + Y);
        X = A;
        Y = 0x7F;
        _n = _z = Y;
        From(0x9CDD); At_69038(); if (_to != 0x9CDD) return;
    L9CDE:
        A = R[0x7FF];
        A |= R[0x7DF];
        if (A == 0) goto L9CEB;
        A = 0x00;
        R[0x7E2] = A;
    L9CEB:
        R[0x7E6]--;
        _z = R[0x7E6];
        if (_z != 0) goto L9D1E;
        Y = R[0x7EA];
        R[0x7EA]++;
        A = Read(Word(0xE0) + Y);
        _n = _z = A;
        From(0x9CFA); At_6906F(); if (_to != 0x9CFA) return;
        R[0x7E6] = A;
        A = R[0x7FF];
        A |= R[0x7DF];
        if (A != 0) goto L9D3C;
        A = X;
        A &= 0x3E;
        _n = _z = A;
        From(0x9D0B); At_69042(); if (_to != 0x9D0B) return;
        if (_z == 0) goto L9D1E;
        A = R[0x7FB];
        A &= 0x04;
        if (A == 0) goto L9D19;
        A = 0x18;
        if (A != 0) goto L9D1B;
    L9D19:
        A = 0x2F;
    L9D1B:
        R[0x7E2] = A;
    L9D1E:
        A = R[0x7FF];
        A |= R[0x7DF];
        _n = _z = A;
        if (A != 0) goto L9D3C;
        From(0x9D28); At_69089(); if (_to != 0x9D28) return;
        A = R[0x7E2];
        if (A == 0) goto L9D32;
        C = (A & 1) != 0;
        A = (byte)(A >> 1);
        R[0x7E2]--;
    L9D32:
        Y = A;
        A = Read(0x9135 + Y);
        X = A;
        Y = 0x7F;
        _n = _z = Y;
        From(0x9D3B); At_69031(); if (_to != 0x9D3B) return;
    L9D3C:
        R[0x7E5]--;
        _n = _z = R[0x7E5];
        if (_z != 0) { At_69D6C(); return; }
        Y = R[0x7E9];
        R[0x7E9]++;
        A = Read(Word(0xE0) + Y);
        _n = _z = A;
        From(0x9D4B); At_6906F(); if (_to != 0x9D4B) return;
        R[0x7E5] = A;
        A = R[0x7FD];
        A &= 0x0A;
        _n = _z = A;
        At_69D54(); return;
    }

    private void At_69B3B()
    {
        A = 0x00;
        _n = _z = A;
        R[0x7FB] = A;
        Write(0x4008, A);
        At_69B43(); return;
    }

    private void At_69B43()
    {
        A = 0x10;
        _n = _z = A;
        Write(0x4000, A);
        Write(0x4004, A);
        Write(0x400C, A);
        At_69B4E(); return;
    }

    private void At_69B4E()
    {
        Back();
        return;
    }

    private void At_69D54()
    {
        if (_z != 0) { At_69D6C(); return; }
        A = R[0x7FB];
        A &= 0x10;
        if (A != 0) goto L9D61;
        Y = 0x1F;
        if (Y != 0) goto L9D63;
    L9D61:
        Y = 0x60;
    L9D63:
        Write(0x4008, Y);
        A = X;
        A &= 0x3E;
        _n = _z = A;
        From(0x9D6B); At_6906B(); if (_to != 0x9D6B) return;
        At_69D6C(); return;
    }

    private void At_69D6C()
    {
        A = R[0x7E8];
        _n = _z = A;
        if (A == 0) goto L9DA7;
        R[0x7E4]--;
        _n = _z = R[0x7E4];
        if (_z != 0) goto L9DA7;
    L9D76:
        Y = R[0x7E8];
        R[0x7E8]++;
        A = Read(Word(0xE0) + Y);
        _n = _z = A;
        if (A != 0) goto L9D87;
        A = R[0xE4];
        _n = _z = A;
        R[0x7E8] = A;
        if (_z != 0) goto L9D76;
    L9D87:
        From(0x9D89); At_6906F(); if (_to != 0x9D89) return;
        R[0x7E4] = A;
        A = R[0x7FD];
        A |= R[0x7E0];
        _n = _z = A;
        if (A != 0) goto L9DA7;
        A = X;
        A &= 0x3E;
        if (A != 0) goto L9D9E;
        A = 0x10;
        _n = _z = A;
        if (A != 0) goto L9DA4;
    L9D9E:
        X = 0x0A;
        Y = 0x38;
        A = 0x17;
        _n = _z = A;
    L9DA4:
        From(0x9DA6); At_6959D(); if (_to != 0x9DA6) return;
    L9DA7:
        Back();
        return;
    }

    private bool GoIn6(int at)
    {
        switch (at)
        {
            case 0x8000: Bank6Code0_68000(); return true;
            case 0x810F: Bank6Code1_6810F(); return true;
            case 0x8116: At_68116(); return true;
            case 0x8120: At_68120(); return true;
            case 0x8122: At_68122(); return true;
            case 0x812F: At_6812F(); return true;
            case 0x8134: At_68134(); return true;
            case 0x813B: At_6813B(); return true;
            case 0x8140: At_68140(); return true;
            case 0x8143: At_68143(); return true;
            case 0x8147: At_68147(); return true;
            case 0x8149: At_68149(); return true;
            case 0x814B: At_6814B(); return true;
            case 0x814F: At_6814F(); return true;
            case 0x815A: At_6815A(); return true;
            case 0x815E: At_6815E(); return true;
            case 0x8160: At_68160(); return true;
            case 0x8167: At_68167(); return true;
            case 0x816B: At_6816B(); return true;
            case 0x816D: At_6816D(); return true;
            case 0x8172: At_68172(); return true;
            case 0x818C: At_6818C(); return true;
            case 0x81A3: At_681A3(); return true;
            case 0x81AF: At_681AF(); return true;
            case 0x81B1: At_681B1(); return true;
            case 0x81BF: At_681BF(); return true;
            case 0x81C6: At_681C6(); return true;
            case 0x81FE: At_681FE(); return true;
            case 0x8204: At_68204(); return true;
            case 0x821B: At_6821B(); return true;
            case 0x826A: At_6826A(); return true;
            case 0x8293: At_68293(); return true;
            case 0x82AC: At_682AC(); return true;
            case 0x82CF: At_682CF(); return true;
            case 0x82EF: At_682EF(); return true;
            case 0x8344: At_68344(); return true;
            case 0x8347: At_68347(); return true;
            case 0x8368: At_68368(); return true;
            case 0x837A: At_6837A(); return true;
            case 0x837C: At_6837C(); return true;
            case 0x837F: At_6837F(); return true;
            case 0x83A1: At_683A1(); return true;
            case 0x83CF: At_683CF(); return true;
            case 0x9000: Bank6Code2_69000(); return true;
            case 0x9031: At_69031(); return true;
            case 0x9038: At_69038(); return true;
            case 0x903F: At_6903F(); return true;
            case 0x9042: At_69042(); return true;
            case 0x9044: At_69044(); return true;
            case 0x9064: At_69064(); return true;
            case 0x9067: At_69067(); return true;
            case 0x906B: At_6906B(); return true;
            case 0x906F: At_6906F(); return true;
            case 0x907F: At_6907F(); return true;
            case 0x9089: At_69089(); return true;
            case 0x908C: At_6908C(); return true;
            case 0x9097: At_69097(); return true;
            case 0x909A: At_6909A(); return true;
            case 0x909E: At_6909E(); return true;
            case 0x90B5: At_690B5(); return true;
            case 0x90CB: At_690CB(); return true;
            case 0x90CC: At_690CC(); return true;
            case 0x90CD: At_690CD(); return true;
            case 0x920B: Bank6Code3_6920B(); return true;
            case 0x92F4: At_692F4(); return true;
            case 0x93C3: At_693C3(); return true;
            case 0x9408: At_69408(); return true;
            case 0x956C: At_6956C(); return true;
            case 0x9587: At_69587(); return true;
            case 0x959D: At_6959D(); return true;
            case 0x95A7: At_695A7(); return true;
            case 0x9794: Bank6Code4_69794(); return true;
            case 0x97BA: At_697BA(); return true;
            case 0x97EC: At_697EC(); return true;
            case 0x9805: At_69805(); return true;
            case 0x9828: At_69828(); return true;
            case 0x9847: At_69847(); return true;
            case 0x9860: At_69860(); return true;
            case 0x98E9: At_698E9(); return true;
            case 0x990B: At_6990B(); return true;
            case 0x9925: At_69925(); return true;
            case 0x99E6: At_699E6(); return true;
            case 0x99EC: At_699EC(); return true;
            case 0x99F0: At_699F0(); return true;
            case 0x9A04: At_69A04(); return true;
            case 0x9A15: At_69A15(); return true;
            case 0x9B18: At_69B18(); return true;
            case 0x9B3B: At_69B3B(); return true;
            case 0x9B43: At_69B43(); return true;
            case 0x9B4E: At_69B4E(); return true;
            case 0x9D54: At_69D54(); return true;
            case 0x9D6C: At_69D6C(); return true;
        }
        return false;
    }
}
