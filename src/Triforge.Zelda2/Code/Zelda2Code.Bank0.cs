// Made by tools/zelda2/translate.py from z2disassembly (CC0, https://github.com/FiendsOfTheElements/z2disassembly).
namespace Triforge.Zelda2;

public sealed partial class Zelda2Code
{
    private void ChandeliersInNorthCastle_080E5()
    {
        A = R[0x707];
        A |= R[0x561];
        A |= R[0x706];
        _n = _z = A;
        At_080EE(); return;
    }

    private void At_080EE()
    {
        if (_z != 0) goto L813F;
        X = 0x0F;
    L80F2:
        A = Read(0x80D5 + X);
        R[0x250 + X] = A;
        X--;
        if (X < 0x80) goto L80F2;
        A = R[0x12];
        A &= 0x04;
        if (A != 0) goto L8109;
        A = 0x41;
        R[0x252] = A;
        R[0x25A] = A;
    L8109:
        A = 0x58;
        C = true;
        Sub(R[0x72C]);
        R[0x253] = A;
        R[0x257] = A;
        A = 0x01;
        SubOnly(R[0x72A]);
        if (A == 0) goto L8124;
        A = 0xF8;
        R[0x250] = A;
        R[0x254] = A;
    L8124:
        A = 0xA0;
        C = true;
        Sub(R[0x72C]);
        R[0x25B] = A;
        R[0x25F] = A;
        A = 0x01;
        Sub(R[0x72A]);
        _n = _z = A;
        if (A == 0) goto L813F;
        A = 0xF8;
        _n = _z = A;
        R[0x258] = A;
        R[0x25C] = A;
    L813F:
        Back();
        return;
    }

    private void At_08140()
    {
        A = 0x05;
        R[0x725] = A;
        R[0x73D]++;
        _n = _z = R[0x73D];
        Back();
        return;
    }

    private void InitializationStuff_08149()
    {
        A = 0x0F;
        _n = _z = A;
        From(0x814D); ConfigureMMC1_7FF9D(); if (_to != 0x814D) return;
        A = 0x10;
        _n = _z = A;
        From(0x8152); SwapCHR_7FFB1(); if (_to != 0x8152) return;
        From(0x8155); TurnPalacesIntoStoneBank1_7E01B(); if (_to != 0x8155) return;
        A = 0xFC;
        R[0x81] = A;
        A = 0x04;
        R[0x562] = A;
        A = R[0x74];
        C = true;
        SubOnly(0x08);
        R[0x76] = A;
        A = R[0x73];
        C = true;
        Sub(0x0B);
        _n = _z = A;
        R[0x75] = A;
        From(0x816F); At_7DF01(); if (_to != 0x816F) return;
        A = R[0x73];
        C = true;
        Sub(0x07);
        _n = _z = A;
        From(0x8177); At_7DF3F(); if (_to != 0x8177) return;
        A = (byte)(A << 1);
        A = (byte)(A << 1);
        C = (A & 0x80) != 0;
        A = (byte)(A << 1);
        _n = _z = A;
        At_0817B(); return;
    }

    private void At_0817B()
    {
        A = (byte)(A << 1);
        R[0xFC] = A;
        A = R[0x76];
        A = (byte)(A << 1);
        A = (byte)(A << 1);
        A = (byte)(A << 1);
        A = (byte)(A << 1);
        R[0xFD] = A;
        A = Y;
        C = (A & 0x80) != 0;
        A = (byte)(A << 1);
        A &= 0x02;
        R[0x747] = A;
        A = 0x00;
        R[0x7D] = A;
        R[0x7E] = A;
        R[0x74C] = A;
        R[0x70] = A;
        R[0x80] = A;
        R[0x768] = A;
        A = 0x17;
        R[0x71] = A;
        A = 0x0A;
        _n = _z = A;
        At_081A3(); return;
    }

    private void At_081A3()
    {
        R[0x725] = A;
        R[0x726]++;
        R[0x736]++;
        _n = _z = R[0x736];
        Back();
        return;
    }

    private void At_081B1()
    {
        From(0x81B3); At_08222(); if (_to != 0x81B3) return;
        From(0x81B6); At_081F6(); if (_to != 0x81B6) return;
        if (_z == 0) goto L81E5;
        C = A >= 0xF0;
        _n = _z = (byte)(A - 0xF0);
        if (A >= 0xF0) goto L81E5;
        At_081BD(); return;
    L81E5:
        R[0x726]++;
        A = 0x06;
        R[0x768] = A;
        A = 0x06;
        _n = _z = A;
        R[0x736] = A;
        R[0x7AA] = A;
        Back();
        return;
    }

    private void At_081BD()
    {
        From(0x81BF); At_08728(); if (_to != 0x81BF) return;
        A = 0x45;
        R[0x201] = A;
        A = 0x47;
        R[0x205] = A;
        Y = R[0x7A9];
        A = Read(0x81AE + Y);
        R[0x202] = A;
        R[0x206] = A;
        C = Y >= 0x01;
        _n = _z = (byte)(Y - 0x01);
        if (Y != 0x01) goto L81E4;
        A = 0x47;
        R[0x201] = A;
        A = 0x45;
        _n = _z = A;
        R[0x205] = A;
    L81E4:
        Back();
        return;
    }

    private void At_081F6()
    {
        Y = R[0x7A9];
        R[0x562] = Y;
        A = R[0x81];
        C = false;
        Add(Read(0x81AC + Y));
        _n = _z = A;
        R[0x81] = A;
        Back();
        return;
    }

    private void At_08207()
    {
        R[0x80]++;
        _n = _z = R[0x80];
        From(0x820B); At_081F6(); if (_to != 0x820B) return;
        From(0x820E); At_081BD(); if (_to != 0x820E) return;
        From(0x8211); At_08222(); if (_to != 0x8211) return;
        Y = R[0x7A9];
        X = Read(0x8204 + Y);
        C = X >= R[0x80];
        _n = _z = (byte)(X - R[0x80]);
        if (X != R[0x80]) { At_08221(); return; }
        A = 0x05;
        _n = _z = A;
        R[0x736] = A;
        At_08221(); return;
    }

    private void At_08221()
    {
        Back();
        return;
    }

    private void At_08222()
    {
        A = R[0x12];
        A &= 0x0F;
        _n = _z = A;
        if (A != 0) { At_08221(); return; }
        Back();
        return;
    }

    private void Overworld1_08284()
    {
        A = R[0x706];
        if (A != 0) goto L828F;
        A = R[0x73];
        C = A >= 0x3C;
        if (A < 0x3C) goto L8293;
    L828F:
        A = R[0x26];
        if (A == 0) goto L8298;
    L8293:
        A = R[0x516];
        _n = _z = A;
        if (A != 0) goto L82AF;
    L8298:
        A = R[0x73];
        R[0x01] = A;
        A = R[0x74];
        _n = _z = A;
        R[0x00] = A;
        From(0x82A2); OverworldBoundariesMountainOrWaterBank1_7DFEF(); if (_to != 0x82A2) return;
        A = R[0x02];
        Y = 0x06;
    L82A7:
        T = Read(0x8231 + Y);
        C = A >= T;
        _z = (byte)(A - T);
        if (_z == 0) goto L82B0;
        Y--;
        _n = _z = Y;
        if (Y != 0) goto L82A7;
    L82AF:
        Back();
        return;
    L82B0:
        A = R[0x26];
        if (A == 0) goto L82BA;
        A = Read(0x823F + Y);
        R[0x516] = A;
    L82BA:
        A = R[0x51C];
        A &= 0x03;
        R[0x00] = A;
        R[0x0B] = Y;
        A = Read(0x8238 + Y);
        A = (byte)(A << 1);
        A = (byte)(A << 1);
        A |= 0x03;
        R[0x09] = A;
        X = 0x07;
        R[0x80] = X;
        A = 0x03;
        R[0x0A] = A;
        A = Y;
        A = (byte)(A << 1);
        A = (byte)(A << 1);
        Y = A;
        Y--;
    L82D9:
        A = R[0x51B];
        C = A >= Read(0x824D + Y);
        if (C) goto L82E4;
        Y--;
        if (Y != 0) goto L82D9;
    L82E4:
        A = Y;
        A &= 0x03;
        A = (byte)(A << 1);
        C = (A & 0x80) != 0;
        A = (byte)(A << 1);
        A |= 0x03;
        R[0x08] = A;
    L82ED:
        A = R[(byte)(0x82 + X)];
        if (A == 0) goto L82F7;
        R[0x80]--;
        X--;
        _n = _z = X;
        if (X < 0x80) goto L82ED;
        Back();
        return;
    L82F7:
        A = R[0x00];
        C = A >= R[0x0A];
        if (A == R[0x0A]) goto L8324;
        Y = R[0x09];
        A = Read(0x8229 + Y);
        A &= 0xF0;
        C = false;
        AddOnly(R[0x7F]);
        R[(byte)(0x2A + X)] = A;
        A = Read(0x8229 + Y);
        A = (byte)(A << 1);
        A = (byte)(A << 1);
        A = (byte)(A << 1);
        A = (byte)(A << 1);
        C = false;
        Add(R[0xFD]);
        R[(byte)(0x4E + X)] = A;
        Y = R[0x0B];
        A = Read(0x8246 + Y);
        R[0x50E + X] = A;
        Y = R[0x08];
        A = Read(0x8265 + Y);
        R[(byte)(0x82 + X)] = A;
    L8324:
        R[0x08]--;
        R[0x09]--;
        R[0x0A]--;
        _n = _z = R[0x0A];
        if (R[0x0A] >= 0x80) goto L8331;
        X--;
        _n = _z = X;
        R[0x80] = X;
        if (_n < 0x80) goto L82ED;
    L8331:
        Back();
        return;
    }

    private void At_08336() => Round_08336(0);
    private void At_08368() => Round_08336(1);
    private void At_083A1() => Round_08336(2);
    private void At_083AB() => Round_08336(3);
    private void At_0840B() => Round_08336(4);
    private void At_08412() => Round_08336(5);
    private void Round_08336(int at)
    {
        switch (at)
        {
            case 0: goto L8336;
            case 1: goto L8368;
            case 2: goto L83A1;
            case 3: goto L83AB;
            case 4: goto L840B;
            case 5: goto L8412;
        }
        return;
    L8336:
        A = R[0x50E + X];
        if (A == 0) goto L833F;
        A = R[(byte)(0x82 + X)];
        if (A != 0) goto L8342;
    L833F:
        goto L840B;
    L8342:
        A = X;
        A = (byte)(A << 1);
        A = (byte)(A << 1);
        A = (byte)(A << 1);
        A = (byte)(A << 1);
        Y = A;
        A = R[(byte)(0x2A + X)];
        C = false;
        AddOnly(R[0x56D + X]);
        R[(byte)(0x2A + X)] = A;
        C = true;
        SubOnly(R[0x7F]);
        R[0x280 + Y] = A;
        R[0x284 + Y] = A;
        A = R[(byte)(0x4E + X)];
        C = false;
        AddOnly(R[0x575 + X]);
        R[(byte)(0x4E + X)] = A;
        C = true;
        SubOnly(R[0xFD]);
        R[0x283 + Y] = A;
        C = false;
    L8368:
        AddOnly(0x08);
        R[0x287 + Y] = A;
        A = X;
        Push(A);
        A = R[0x12];
        A &= 0x08;
        A = (byte)(A >> 1);
        A = (byte)(A >> 1);
        R[0x07] = A;
        A = R[(byte)(0x82 + X)];
        X = A;
        X--;
        A = Read(0x8281 + X);
        R[0x282 + Y] = A;
        R[0x286 + Y] = A;
        A = X;
        A = (byte)(A << 1);
        A = (byte)(A << 1);
        C = false;
        Add(R[0x07]);
        X = A;
        A = Read(0x8275 + X);
        R[0x281 + Y] = A;
        A = Read(0x8276 + X);
        R[0x285 + Y] = A;
        A = Pull();
        X = A;
        A = R[0x07];
        if (A == 0) goto L83AB;
        A = R[(byte)(0x82 + X)];
        _z = (byte)(A - 0x02);
    L83A1:
        if (_z != 0) goto L83AB;
        A = 0x42;
        R[0x282 + Y] = A;
        R[0x286 + Y] = A;
    L83AB:
        A = R[0x280 + Y];
        if (A < 0x64) goto L83FD;
        if (A >= 0x76) goto L83FD;
        A = R[0x283 + Y];
        if (A < 0x7A) goto L83FD;
        C = A >= 0x86;
        if (A >= 0x86) goto L83FD;
        A = R[0x70];
        _n = _z = A;
        Push(A);
        From(0x83C6); BlockedByTileOrNotRoutine_0870F(); if (_to != 0x83C6) return;
        A = Pull();
        R[0x70] = A;
        X = R[0x80];
        if (C) goto L83FD;
        A = R[0x563];
        if (A < 0x04) goto L83FD;
        if (A == 0x0D) goto L83FD;
        Y = 0xFF;
        R[0x748] = Y;
        Y++;
        R[0x75A] = Y;
        A = 0x01;
        Y = R[(byte)(0x82 + X)];
        C = Y >= 0x03;
        if (Y == 0x03) goto L83EE;
        R[0x75A] = Y;
        C = (A & 1) != 0;
        A = (byte)(A >> 1);
    L83EE:
        R[0x759] = A;
        A = Pull();
        A = Pull();
        A = 0x02;
        R[0xEE] = A;
        R[0x7AC]++;
        _n = _z = R[0x7AC];
        At_085D5();
        return;
    L83FD:
        A = R[0x280 + Y];
        C = A >= 0xF8;
        if (A >= 0xF8) goto L840B;
        A = R[0x283 + Y];
        C = A >= 0xF8;
        if (A < 0xF8) goto L8412;
    L840B:
        A = 0x00;
        R[(byte)(0x82 + X)] = A;
        R[0x50E + X] = A;
    L8412:
        X--;
        _n = _z = X;
        R[0x80] = X;
        if (_n >= 0x80) goto L841A;
        goto L8336;
    L841A:
        Back();
        return;
    }

    private void At_0841B()
    {
        goto L841B;
    L8332:
        X = 0x07;
        _n = _z = X;
        R[0x80] = X;
        At_08336(); return;
    L841B:
        A = R[0x12];
        A &= 0x0F;
        if (A != 0) goto L8432;
        X = 0x07;
    L8423:
        A = 0x00;
        R[0x56D + X] = A;
        R[0x575 + X] = A;
        A = R[(byte)(0x82 + X)];
        if (A != 0) goto L8435;
    L842F:
        X--;
        if (X < 0x80) goto L8423;
    L8432:
        goto L8332;
    L8435:
        A = R[(byte)(0x82 + X)];
        if (A >= 0x03) goto L8488;
        A = R[0x12];
        C = A >= 0x40;
        if (A < 0x40) goto L8488;
        A = 0x70;
        SubOnly(R[(byte)(0x2A + X)]);
        C = false;
        AddOnly(R[0x7F]);
        C = false;
        AddOnly(0x10);
        if (A >= 0x20) goto L8464;
        Y = 0x01;
        A = R[(byte)(0x4E + X)];
        C = true;
        Sub(R[0xFD]);
        C = A >= R[0x203];
        if (A < R[0x203]) goto L845D;
        Y = 0xFF;
    L845D:
        A = Y;
        R[0x575 + X] = A;
        goto L842F;
    L8464:
        A = R[0x203];
        C = true;
        SubOnly(R[(byte)(0x4E + X)]);
        C = false;
        AddOnly(R[0xFD]);
        C = false;
        AddOnly(0x10);
        if (A >= 0x20) goto L8488;
        Y = 0x01;
        A = R[(byte)(0x2A + X)];
        C = true;
        Sub(R[0x7F]);
        C = A >= 0x70;
        if (A < 0x70) goto L8481;
        Y = 0xFF;
    L8481:
        A = Y;
        R[0x56D + X] = A;
        goto L842F;
    L8488:
        Y = 0x01;
        A = R[0x51B + X];
        if (A < 0x80) goto L8491;
        Y = 0xFF;
    L8491:
        A &= 0x04;
        if (A != 0) goto L84A1;
        A = Y;
        R[0x56D + X] = A;
        C = false;
        Add(R[(byte)(0x2A + X)]);
        R[(byte)(0x2A + X)] = A;
        goto L842F;
    L84A1:
        A = Y;
        R[0x575 + X] = A;
        C = false;
        Add(R[(byte)(0x4E + X)]);
        R[(byte)(0x4E + X)] = A;
        goto L842F;
    }

    private void Overworld2_084BF()
    {
        Y = R[0x562];
        A = R[0x73];
        C = false;
        AddOnly(Read(0x84B6 + Y));
        R[0x75] = A;
        R[0x01] = A;
        A = R[0x74];
        C = false;
        Add(Read(0x84AD + Y));
        _n = _z = A;
        R[0x76] = A;
        From(0x84D6); At_08A0D(); if (_to != 0x84D6) return;
        A = R[0x568];
        if (A == 0) goto L84F2;
        A = R[0x567];
        _n = _z = A;
        if (A != 0) goto L84F1;
        A = R[0x74];
        R[0x00] = A;
        A = R[0x73];
        _n = _z = A;
        R[0x01] = A;
        From(0x84EB); CheckForHiddenPalaceSpotBank1_7DFF8(); if (_to != 0x84EB) return;
        A = 0x00;
        _n = _z = A;
        R[0x568] = A;
    L84F1:
        Back();
        return;
    L84F2:
        A = R[0xF5];
        A &= 0x80;
        if (A == 0) goto L8512;
        A = R[0x563];
        C = A >= 0x0E;
        if (A == 0x0E) goto L8503;
        C = A >= 0x06;
        if (A != 0x06) goto L8512;
    L8503:
        A = R[0x78B];
        if (A == 0) goto L8512;
        A = 0x04;
        _n = _z = A;
        R[0xED] = A;
        At_0850C(); return;
    L8512:
        A = R[0xF5];
        A &= 0x40;
        _n = _z = A;
        if (A == 0) goto L8527;
        A = R[0x789];
        _n = _z = A;
        if (A == 0) goto L8527;
        A = 0x08;
        _n = _z = A;
        R[0xEC] = A;
        R[0x567] = A;
        R[0x568] = A;
    L8527:
        Back();
        return;
    }

    private void At_0850C()
    {
        From(0x850E); At_7E024(); if (_to != 0x850E) return;
        At_7DFD2();
        return;
    }

    private void Overworld3_08558()
    {
        A = 0x00;
        R[0x7AC] = A;
        R[0x7AD] = A;
        R[0x729]++;
        _n = _z = R[0x729];
        From(0x8565); Overworld1_08284(); if (_to != 0x8565) return;
        From(0x8568); At_0841B(); if (_to != 0x8568) return;
        From(0x856B); At_08726(); if (_to != 0x856B) return;
        A = R[0x7D];
        _n = _z = A;
        if (A == 0) goto L8573;
        At_086AF();
        return;
    L8573:
        From(0x8575); Overworld2_084BF(); if (_to != 0x8575) return;
        A = R[0x70];
        _n = _z = A;
        if (A != 0) goto L857D;
        goto L8601;
    L857D:
        From(0x857F); At_08A07(); if (_to != 0x857F) return;
        X = 0x3D;
    L8582:
        A = Read(0x6A00 + X);
        A &= 0x7F;
        C = A >= R[0x73];
        if (A != R[0x73]) goto L8594;
        A = Read(0x6A3F + X);
        A &= 0x3F;
        C = A >= R[0x74];
        if (A == R[0x74]) goto L8599;
    L8594:
        X--;
        if (X < 0x80) goto L8582;
        if (X >= 0x80) goto L8601;
    L8599:;
        if (X != 0x29) goto L85A9;
        A = R[0x706];
        C = A >= 0x01;
        if (A == 0x01) goto L85A9;
        A = R[0x787];
        if (A == 0) goto L8601;
    L85A9:
        R[0x748] = X;
        X = 0x01;
    L85AE:
        A = R[0x74];
        T = Read(0x8528 + X);
        C = A >= T;
        _z = (byte)(A - T);
        if (_z != 0) goto L85D2;
        A = R[0x73];
        T = Read(0x852A + X);
        C = A >= T;
        _z = (byte)(A - T);
        if (_z != 0) goto L85D2;
        X++;
        R[0x7A9] = X;
        A = 0xC0;
        R[0xEC] = A;
        A = (byte)(A << 1);
        R[0x81] = A;
        C = (A & 0x80) != 0;
        A = (byte)(A << 1);
        R[0x729] = A;
        A = 0x17;
        _n = _z = A;
        R[0x736] = A;
        if (_z != 0) { At_085FB(); return; }
    L85D2:
        X--;
        _n = _z = X;
        if (X < 0x80) goto L85AE;
        At_085D5(); return;
    L8601:
        A = R[0xF7];
        A &= 0x0F;
        _n = _z = A;
        if (A == 0) { At_08600(); return; }
        R[0x70] = A;
        C = (A & 1) != 0;
        A = (byte)(A >> 1);
        if (!C) goto L863A;
        A = 0x01;
        R[0x562] = A;
        R[0x74]++;
        _n = _z = R[0x74];
        From(0x8615); BlockedByTileOrNotRoutine_0870F(); if (_to != 0x8615) return;
        if (!C) goto L861B;
        R[0x74]--;
        _n = _z = R[0x74];
        Back();
        return;
    L861B:
        A = R[0x74];
        Add(0x07);
        _n = _z = A;
        At_0861F(); return;
    L863A:
        C = (A & 1) != 0;
        A = (byte)(A >> 1);
        if (!C) goto L866B;
        A = 0x02;
        R[0x562] = A;
        R[0x74]--;
        _n = _z = R[0x74];
        From(0x8646); BlockedByTileOrNotRoutine_0870F(); if (_to != 0x8646) return;
        At_08647(); return;
    L866B:
        C = (A & 1) != 0;
        A = (byte)(A >> 1);
        if (!C) goto L8690;
        A = 0x04;
        R[0x562] = A;
        R[0x73]++;
        _n = _z = R[0x73];
        From(0x8677); BlockedByTileOrNotRoutine_0870F(); if (_to != 0x8677) return;
        if (!C) goto L867D;
        R[0x73]--;
        _n = _z = R[0x73];
        Back();
        return;
    L867D:
        A = R[0x74];
        SubOnly(0x07);
        R[0x76] = A;
        A = R[0x73];
        C = false;
        Add(0x0B);
        _n = _z = A;
        R[0x75] = A;
        From(0x868C); At_7DF01(); if (_to != 0x868C) return;
        At_086AF();
        return;
    L8690:
        A = 0x08;
        R[0x562] = A;
        R[0x73]--;
        _n = _z = R[0x73];
        From(0x8699); BlockedByTileOrNotRoutine_0870F(); if (_to != 0x8699) return;
        if (!C) goto L869F;
        R[0x73]++;
        _n = _z = R[0x73];
        At_0869E(); return;
    L869F:
        A = R[0x74];
        SubOnly(0x07);
        R[0x76] = A;
        A = R[0x73];
        C = true;
        Sub(0x0B);
        _n = _z = A;
        R[0x75] = A;
        From(0x86AE); At_7DF01(); if (_to != 0x86AE) return;
        At_086AF(); return;
    }

    private void At_085D5()
    {
        Y = R[0x706];
        if (Y == 0) goto L85EB;
        A = R[0x73];
        T = Read(0x8553 + Y);
        C = A >= T;
        _z = (byte)(A - T);
        if (_z != 0) goto L85EB;
        A = R[0x74];
        T = Read(0x8555 + Y);
        C = A >= T;
        _z = (byte)(A - T);
        if (_z != 0) goto L85EB;
        R[0x7AD] = A;
    L85EB:
        A = 0x00;
        R[0x729] = A;
        R[0x726]++;
        R[0x736]++;
        A = 0x06;
        _n = _z = A;
        R[0x768] = A;
        At_085FB(); return;
    }

    private void At_085FB()
    {
        A = 0x00;
        _n = _z = A;
        R[0x74C] = A;
        At_08600(); return;
    }

    private void At_08600()
    {
        Back();
        return;
    }

    private void At_0861F()
    {
        R[0x76] = A;
        A = R[0x73];
        C = true;
        Sub(0x0B);
        _n = _z = A;
        R[0x75] = A;
        From(0x862A); At_7DF01(); if (_to != 0x862A) return;
        A = R[0x77];
        C = (A & 1) != 0;
        A = (byte)(A >> 1);
        _n = _z = A;
        if (!C) goto L8637;
        R[0x75]--;
        A = R[0x75];
        _n = _z = A;
        From(0x8636); At_7DF01(); if (_to != 0x8636) return;
    L8637:
        At_086AF();
        return;
    }

    private void At_08647()
    {
        if (!C) goto L864C;
        R[0x74]++;
        _n = _z = R[0x74];
        Back();
        return;
    L864C:
        A = R[0x74];
        SubOnly(0x07);
        R[0x76] = A;
        A = R[0x73];
        C = true;
        Sub(0x0B);
        _n = _z = A;
        R[0x75] = A;
        From(0x865B); At_7DF01(); if (_to != 0x865B) return;
        A = R[0x77];
        C = (A & 1) != 0;
        A = (byte)(A >> 1);
        _n = _z = A;
        if (!C) goto L8668;
        R[0x75]--;
        A = R[0x75];
        _n = _z = A;
        From(0x8667); At_7DF01(); if (_to != 0x8667) return;
    L8668:
        At_086AF();
        return;
    }

    private void At_0869E()
    {
        Back();
        return;
    }

    private void At_086AF()
    {
        A = R[0x563];
        if (A != 0x07) goto L86BB;
        A = R[0x12];
        C = (A & 1) != 0;
        A = (byte)(A >> 1);
        _n = _z = A;
        if (!C) { At_0869E(); return; }
    L86BB:
        R[0x7D]--;
        R[0x26]++;
        A = R[0x562];
        A &= 0x03;
        if (A == 0) goto L86D6;
        R[0xFD]--;
        C = (A & 1) != 0;
        A = (byte)(A >> 1);
        if (!C) goto L86CF;
        R[0xFD]++;
        R[0xFD]++;
    L86CF:
        A = R[0x75];
        R[0x01] = A;
        goto L88C7;
    L86D6:
        A = R[0x562];
        A = (byte)(A >> 1);
        A = (byte)(A >> 1);
        C = (A & 1) != 0;
        A = (byte)(A >> 1);
        if (!C) goto L86EE;
        R[0xFC]++;
        R[0x7F]++;
        A = R[0xFC];
        C = A >= 0xF0;
        if (A != 0xF0) goto L8704;
        A = 0x00;
        _z = A;
        R[0xFC] = A;
        if (_z == 0) goto L86FC;
    L86EE:
        R[0xFC]--;
        R[0x7F]--;
        A = R[0xFC];
        C = A >= 0xFF;
        if (A != 0xFF) goto L8704;
        A = 0xEF;
        R[0xFC] = A;
    L86FC:
        A = R[0x747];
        A ^= 0x02;
        R[0x747] = A;
    L8704:
        A = R[0x76];
        R[0x00] = A;
        A = R[0x75];
        _n = _z = A;
        R[0x01] = A;
        At_088B3();
        return;
    L88C7:
        A = R[0x7D];
        C = A >= 0x0E;
        _n = _z = (byte)(A - 0x0E);
        if (A >= 0x0E) { At_088B2(); return; }
        A = R[0x7E];
        _n = _z = A;
        From(0x88D1);
        PullAddrFromTableFollowingThisJSRWithIndexOfAThe_7D385();
        return;
    }

    private void BlockedByTileOrNotRoutine_0870F()
    {
        From(0x8711); At_08A07(); if (_to != 0x8711) return;
        if (A != 0x0D) goto L871B;
        Y = R[0x788];
        _n = _z = Y;
        if (Y != 0) goto L871F;
    L871B:
        C = A >= 0x0B;
        _n = _z = (byte)(A - 0x0B);
        if (A >= 0x0B) goto L8721;
    L871F:
        C = false;
        Back();
        return;
    L8721:
        A = 0x00;
        _n = _z = A;
        R[0x70] = A;
        Back();
        return;
    }

    private void At_08726()
    {
        A = 0x84;
        _n = _z = A;
        At_08728(); return;
    }

    private void At_08728()
    {
        R[0x203] = A;
        C = false;
        Add(0x08);
        R[0x207] = A;
        A = 0x6D;
        R[0x200] = A;
        R[0x204] = A;
        A = 0xF5;
        R[0x205] = A;
        A = 0x40;
        R[0x206] = A;
        A = R[0x562];
        if (A >= 0x04) goto L8763;
        C = (A & 1) != 0;
        A = (byte)(A >> 1);
        A = 0x00;
        A = (byte)(A >> 1 | (C ? 0x80 : 0));
        C = (A & 1) != 0;
        A = (byte)(A >> 1);
        R[0x202] = A;
        X = 0x77;
        A = R[0x7D];
        _n = A;
        if (A == 0) goto L875E;
        A &= 0x08;
        _n = A;
        if (A != 0) goto L875E;
        X--;
        X--;
        _n = X;
    L875E:
        R[0x201] = X;
        if (_n < 0x80) goto L877C;
    L8763:
        X = 0x7B;
        C = A >= 0x04;
        if (A == 0x04) goto L876B;
        X--;
        X--;
    L876B:
        R[0x201] = X;
        X = 0x40;
        A = R[0x7D];
        if (A == 0) goto L8779;
        A &= 0x08;
        if (A != 0) goto L8779;
        X = A;
    L8779:
        R[0x202] = X;
    L877C:
        X = 0x0E;
        Y = 0x00;
        _n = _z = Y;
        R[0x00] = Y;
        At_08782(); return;
    }

    private void At_08782() => Round_08782(0);
    private void At_0879B() => Round_08782(1);
    private void Round_08782(int at)
    {
        switch (at)
        {
            case 0: goto L8782;
            case 1: goto L879B;
        }
        return;
    L8782:
        A = R[0x00];
        R[0x208 + Y] = A;
        C = false;
        Add(0x10);
        R[0x00] = A;
        A = 0xFF;
        R[0x209 + Y] = A;
        A = 0xF8;
        R[0x20B + Y] = A;
        A = 0x01;
        R[0x20A + Y] = A;
    L879B:
        Y++;
        Y++;
        Y++;
        Y++;
        X--;
        _n = _z = X;
        if (X < 0x80) goto L8782;
        Back();
        return;
    }

    private void Overworld4_087F3()
    {
        A = 0x00;
        R[0x0E] = A;
        A = 0x7C;
        R[0x0F] = A;
        Y = 0x00;
        _z = Y;
        R[0x00] = Y;
        if (_z == 0) goto L880A;
    L8801:
        X = 0x00;
        R[0x03] = X;
        Y = 0x00;
        _n = _z = Y;
        From(0x8809); At_08C30(); if (_to != 0x8809) return;
    L880A:
        X = R[0x00];
        A = Y;
        C = false;
        Add(R[0x0E]);
        R[0x0E] = A;
        Write(0x6000 + X, A);
        A = R[0x0F];
        Add(0x00);
        R[0x0F] = A;
        Write(0x6001 + X, A);
        X++;
        X++;
        R[0x00] = X;
        A = X;
        A = (byte)(A >> 1);
        C = A >= 0x4B;
        if (A != 0x4B) goto L8801;
        A = 0x00;
        R[0x7E] = A;
    L882C:
        A = R[0x76];
        R[0x00] = A;
        A = R[0x75];
        _n = _z = A;
        R[0x01] = A;
        From(0x8836); At_088B3(); if (_to != 0x8836) return;
        A = 0x02;
        R[0x00] = A;
        A = 0x03;
        _n = _z = A;
        R[0x01] = A;
        From(0x8841); At_7D2EC(); if (_to != 0x8841) return;
        A = 0x00;
        R[0x301] = A;
        A = 0xFF;
        R[0x302] = A;
        A = R[0x7E];
        C = A >= 0x06;
        if (A != 0x06) goto L882C;
        R[0x75]++;
        A = R[0x75];
        _n = _z = A;
        From(0x8858); At_7DF3F(); if (_to != 0x8858) return;
        R[0x00] = A;
        A = Y;
        A = (byte)(A << 1);
        A = (byte)(A << 1);
        A = (byte)(A << 1);
        C = (A & 0x80) != 0;
        A = (byte)(A << 1);
        A |= R[0x00];
        _n = _z = A;
        R[0x77] = A;
        From(0x8866); At_7C1B6(); if (_to != 0x8866) return;
        X = 0x00;
        R[0x7E] = X;
        R[0x71]--;
        if (R[0x71] != 0) goto L882C;
        Y = 0x07;
    L8871:
        R[(byte)(0x82 + Y)] = X;
        Y--;
        if (Y < 0x80) goto L8871;
        X++;
        R[0x26] = X;
        A = 0x08;
        _n = _z = A;
        R[0x516] = A;
        From(0x8880); At_08A07(); if (_to != 0x8880) return;
        A = R[0x7AA];
        A |= R[0x7AD];
        if (A != 0) goto L889E;
        A = R[0x706];
        A |= R[0x748];
        if (A == 0) goto L8895;
        A = 0x02;
        R[0xEB] = A;
    L8895:
        X = 0x00;
        R[0xEA] = X;
        A = R[0x5E9];
        R[0xEE] = A;
    L889E:
        A = 0x04;
        Y = R[0x7AA];
        _n = _z = Y;
        if (Y == 0) goto L88AF;
        X = 0x00;
        R[0x7AA] = X;
        R[0x726] = X;
        A = 0x18;
        _n = _z = A;
    L88AF:
        R[0x736] = A;
        At_088B2(); return;
    }

    private void At_088B2()
    {
        Back();
        return;
    }

    private void At_088B3()
    {
        A = R[0x07E];
        _n = _z = A;
        From(0x88B8);
        PullAddrFromTableFollowingThisJSRWithIndexOfAThe_7D385();
        return;
    }

    private void DefineOverworldBoundariesMountainOrWater_088E8()
    {
        A = R[0x562];
        C = (A & 1) != 0;
        A = (byte)(A >> 1);
        if (C) goto L88F0;
        R[0x7A]++;
    L88F0:
        X = 0x17;
        A = 0x0C;
        Y = R[0x706];
        if (Y >= 0x02) goto L8903;
        Y = R[0x76];
        _n = (byte)(Y - 0x0C);
        if (_n < 0x80) goto L8903;
        A = 0x0B;
    L8903:
        R[0x4D0 + X] = A;
        X--;
        if (X < 0x80) goto L8903;
        A = R[0x79];
        R[0x7B] = A;
        A = R[0x7A];
        R[0x7C] = A;
        A = R[0x75];
        C = true;
        Sub(0x1E);
        R[0x0A] = A;
        A = R[0x76];
        C = A >= 0x40;
        if (A >= 0x40) goto L8941;
        X = 0x00;
    L8920:
        A = R[0x0A];
        C = A >= 0x4B;
        _n = _z = (byte)(A - 0x4B);
        if (A >= 0x4B) goto L893A;
        From(0x8928); At_08C48(); if (_to != 0x8928) return;
        A = 0xFF;
        _n = _z = A;
        R[0x03] = A;
    L892D:
        From(0x892F); At_7E001(); if (_to != 0x892F) return;
        Y++;
        C = A >= R[0x76];
        _n = _z = (byte)(A - R[0x76]);
        if (A < R[0x76]) goto L892D;
        A = R[0x02];
        R[0x4D0 + X] = A;
    L893A:
        R[0x0A]++;
        X++;
        C = X >= 0x18;
        if (X != 0x18) goto L8920;
    L8941:
        R[0x7E]++;
        A = 0x00;
        _n = _z = A;
        R[0x17] = A;
        Back();
        return;
    }

    private void OverworldRedrawingHorizontalMovement_08948()
    {
        A = R[0x79];
        R[0x302] = A;
        R[0x0E] = A;
        A = R[0x7A];
        R[0x303] = A;
        R[0x0F] = A;
        A = 0x00;
        R[0x06] = A;
        A = R[0x17];
        R[0x07] = A;
    L895E:
        X = R[0x07];
        A = R[0x4D0 + X];
        A = (byte)(A << 1);
        A = (byte)(A << 1);
        X = A;
        A = R[0x562];
        A = (byte)(A >> 1);
        if (A == 0) goto L8976;
        A = R[0x7E];
        A &= 0x04;
        if (A != 0) goto L897E;
        X++;
        X++;
        if (X != 0) goto L897E;
    L8976:
        A = R[0x7E];
        A &= 0x04;
        if (A == 0) goto L897E;
        X++;
        X++;
    L897E:
        Y = R[0x06];
        A = Read(0x87A3 + X);
        R[0x305 + Y] = A;
        R[0x06]++;
        X++;
        A = X;
        A &= 0x01;
        if (A != 0) goto L897E;
        R[0x07]++;
        A = R[0x07];
        if (A != 0x18) goto L89C8;
        A = R[0x06];
        A |= 0x80;
        R[0x304] = A;
        A = 0xFF;
        R[0x306 + Y] = A;
        A = R[0x7E];
        A &= 0x04;
        if (A != 0) goto L89AE;
        R[0x17] = A;
        A = 0x04;
        if (A != 0) goto L89B0;
    L89AE:
        A = 0x07;
    L89B0:
        R[0x7E] = A;
        A = R[0x562];
        C = (A & 1) != 0;
        A = (byte)(A >> 1);
        if (A == 0) goto L89BD;
        R[0x7C]--;
        goto L89BF;
    L89BD:
        R[0x7C]++;
    L89BF:
        A = R[0x7B];
        R[0x79] = A;
        A = R[0x7C];
        _n = _z = A;
        R[0x7A] = A;
        Back();
        return;
    L89C8:
        A = R[0x0F];
        C = false;
        Add(0x40);
        R[0x0F] = A;
        A = R[0x0E];
        Add(0x00);
        R[0x0E] = A;
        A &= 0x03;
        if (A != 0x03) goto L89E3;
        A = R[0x0F];
        A &= 0xF0;
        C = A >= 0xC0;
        if (A >= 0xC0) goto L89E6;
    L89E3:
        goto L895E;
    L89E6:
        A = R[0x06];
        A |= 0x80;
        R[0x304] = A;
        A = 0xFF;
        R[0x306 + Y] = A;
        A = R[0x7A];
        A &= 0x1F;
        R[0x7A] = A;
        A = R[0x79];
        A ^= 0x08;
        A &= 0xF8;
        R[0x79] = A;
        A = R[0x07];
        R[0x17] = A;
        R[0x7E]++;
        _n = _z = R[0x7E];
        Back();
        return;
    }

    private void At_08A07()
    {
        A = R[0x73];
        R[0x01] = A;
        A = R[0x74];
        _n = _z = A;
        At_08A0D(); return;
    }

    private void At_08A0D()
    {
        R[0x00] = A;
        From(0x8A11); OverworldBoundariesMountainOrWaterBank1_7DFEF(); if (_to != 0x8A11) return;
        A = R[0x02];
        _n = _z = A;
        R[0x563] = A;
        Back();
        return;
    }

    private void Overworld6_08A1A()
    {
        A = R[0x562];
        A &= 0x04;
        if (A == 0) goto L8A31;
        A = R[0x77];
        A &= 0x0F;
        if (A == 0x0E) goto L8A31;
        C = (A & 1) != 0;
        A = (byte)(A >> 1);
        _n = _z = A;
        if (C) goto L8A36;
    L8A2C:
        A = 0x06;
        _n = _z = A;
        R[0x7E] = A;
        Back();
        return;
    L8A31:
        A = R[0x77];
        C = (A & 1) != 0;
        A = (byte)(A >> 1);
        _n = _z = A;
        if (C) goto L8A2C;
    L8A36:
        From(0x8A38); At_08A4B(); if (_to != 0x8A38) return;
        A = R[0x562];
        A &= 0x04;
        A = (byte)(A >> 1);
        C = (A & 1) != 0;
        A = (byte)(A >> 1);
        Y = A;
        A = R[0x75];
        Add(Read(0x8A18 + Y));
        _n = _z = A;
        R[0x01] = A;
        At_08BFE();
        return;
    }

    private void At_08A4B()
    {
        Y = 0x5F;
    L8A4D:
        A = R[0x470 + Y];
        R[0x410 + Y] = A;
        Y--;
        _n = _z = Y;
        if (Y < 0x80) goto L8A4D;
        Back();
        return;
    }

    private void At_08A57()
    {
        A = R[0x76];
        A &= 0x0F;
        if (A == 0) goto L8A76;
        X = A;
        A = R[0x76];
        C = false;
        Add(0x10);
        A &= 0xF0;
        Y = A;
    L8A66:
        A = R[0x420 + Y];
        R[0x410 + Y] = A;
        A = R[0x480 + Y];
        R[0x470 + Y] = A;
        Y++;
        X--;
        if (X != 0) goto L8A66;
    L8A76:
        R[0x7E]++;
        _n = _z = R[0x7E];
        Back();
        return;
    }

    private void At_08A79()
    {
        A = R[0x77];
        A &= 0x10;
        A = (byte)(A >> 1);
        A |= 0x23;
        R[0x302] = A;
        A = R[0x77];
        A &= 0x0E;
        A = (byte)(A << 1);
        C = (A & 0x80) != 0;
        A = (byte)(A << 1);
        A |= 0xC0;
        R[0x303] = A;
        A = 0x08;
        R[0x304] = A;
        A = R[0x76];
        Add(0x10);
        A &= 0xF0;
        Y = A;
        X = 0x00;
        R[0x0E] = X;
    L8A9E:
        X = R[0x0E];
        A = 0x00;
        R[0x305 + X] = A;
        X = R[0x410 + Y];
        A = Read(0x87E3 + X);
        _n = _z = A;
        From(0x8AAD); At_08BF5(); if (_to != 0x8AAD) return;
        X = R[0x411 + Y];
        A = Read(0x87E3 + X);
        _n = _z = A;
        From(0x8AB6); At_08BF3(); if (_to != 0x8AB6) return;
        X = R[0x470 + Y];
        A = Read(0x87E3 + X);
        _n = _z = A;
        From(0x8ABF); At_08BF1(); if (_to != 0x8ABF) return;
        X = R[0x471 + Y];
        A = Read(0x87E3 + X);
        _n = _z = A;
        From(0x8AC8); At_08BEF(); if (_to != 0x8AC8) return;
        A = R[0x562];
        A &= 0x04;
        if (A == 0) goto L8AF0;
        A = R[0x77];
        A &= 0x0F;
        if (A == 0x0E) goto L8AF0;
        A = 0x00;
        R[0x00] = A;
        A = R[0x305 + X];
        C = (A & 0x80) != 0;
        A = (byte)(A << 1);
        R[0x00] = (byte)(R[0x00] << 1 | (C ? 1 : 0));
        C = (A & 0x80) != 0;
        A = (byte)(A << 1);
        R[0x00] = (byte)(R[0x00] << 1 | (C ? 1 : 0));
        C = (A & 0x80) != 0;
        A = (byte)(A << 1);
        R[0x00] = (byte)(R[0x00] << 1 | (C ? 1 : 0));
        C = (A & 0x80) != 0;
        A = (byte)(A << 1);
        R[0x00] = (byte)(R[0x00] << 1 | (C ? 1 : 0));
        A |= R[0x00];
        R[0x305 + X] = A;
    L8AF0:
        Y++;
        Y++;
        R[0x0E]++;
        A = R[0x0E];
        C = A >= 0x08;
        if (A < 0x08) goto L8A9E;
        A = 0xFF;
        R[0x30D] = A;
        R[0x7E]++;
        _n = _z = R[0x7E];
        Back();
        return;
    }

    private void At_08B02()
    {
        A = R[0x76];
        Push(A);
        A &= 0x01;
        A ^= 0x01;
        Y = A;
        Y++;
        if (Y != R[0x562]) goto L8B2E;
        C = Y >= 0x02;
        if (Y == 0x02) goto L8B18;
        R[0x76]--;
        R[0x76]--;
    L8B18:
        R[0x76]++;
    L8B1A:
        X = 0x17;
    L8B1C:
        A = R[0x4D0 + X];
        R[0x4E8 + X] = A;
        X--;
        _n = _z = X;
        if (X < 0x80) goto L8B1C;
        From(0x8B27); DefineOverworldBoundariesMountainOrWater_088E8(); if (_to != 0x8B27) return;
        A = Pull();
        _n = _z = A;
        R[0x76] = A;
        Back();
        return;
    L8B2E:
        Y--;
        A = R[0x76];
        C = false;
        Add(Read(0x8B2C + Y));
        R[0x76] = A;
        goto L8B1A;
    }

    private void At_08B3A()
    {
        A = 0x0B;
        R[0x0B] = A;
        X = 0x00;
        _n = _z = X;
        R[0x72] = X;
        At_08B42(); return;
    }

    private void At_08B42() => Round_08B42(0);
    private void At_08B69() => Round_08B42(1);
    private void Round_08B42(int at)
    {
        switch (at)
        {
            case 0: goto L8B42;
            case 1: goto L8B69;
        }
        return;
    L8B42:
        From(0x8B44); At_08B76(); if (_to != 0x8B44) return;
        A = R[0x77];
        A &= 0x0F;
        C = A >= 0x0E;
        if (A == 0x0E) goto L8B51;
        R[0x75]++;
        R[0x72]++;
    L8B51:
        R[0x75]++;
        R[0x72]++;
        A = R[0x75];
        _n = _z = A;
        From(0x8B59); At_7DF3F(); if (_to != 0x8B59) return;
        R[0x00] = A;
        A = Y;
        A = (byte)(A << 1);
        A = (byte)(A << 1);
        A = (byte)(A << 1);
        A = (byte)(A << 1);
        A |= R[0x00];
        R[0x77] = A;
        A = R[0x72];
        C = A >= R[0x0B];
        _n = _z = (byte)(A - R[0x0B]);
    L8B69:
        if (!C) goto L8B42;
        R[0x7E]++;
        _n = _z = R[0x7E];
        Back();
        return;
    }

    private void At_08B6E()
    {
        A = 0x18;
        R[0x0B] = A;
        X = 0x00;
        _n = _z = X;
        if (X == 0) { At_08B42(); return; }
        At_08B76(); return;
    }

    private void At_08B76()
    {
        R[0x0E] = X;
        A = R[0x77];
        A &= 0x10;
        A = (byte)(A >> 1);
        A |= 0x23;
        R[0x302 + X] = A;
        A = R[0x77];
        A &= 0x0E;
        A = (byte)(A << 1);
        A = (byte)(A << 1);
        A |= 0xC0;
        R[0x00] = A;
        A = R[0x76];
        C = (A & 1) != 0;
        A = (byte)(A >> 1);
        A &= 0x07;
        A |= R[0x00];
        R[0x303 + X] = A;
        A = 0x01;
        _n = _z = A;
        R[0x304 + X] = A;
        From(0x8B9D); At_08BA8(); if (_to != 0x8B9D) return;
        A = 0xFF;
        R[0x306 + X] = A;
        X++;
        X++;
        X++;
        X++;
        _n = _z = X;
        Back();
        return;
    }

    private void At_08BA8()
    {
        A = 0x00;
        R[0x305 + X] = A;
        Y = R[0x072];
        X = R[0x4D0 + Y];
        A = Read(0x87E3 + X);
        _n = _z = A;
        From(0x8BB8); At_08BF5(); if (_to != 0x8BB8) return;
        X = R[0x4E8 + Y];
        A = Read(0x87E3 + X);
        _n = _z = A;
        At_08BBF(); return;
    }

    private void At_08BBF()
    {
        From(0x8BC1); At_08BF3(); if (_to != 0x8BC1) return;
        Y++;
        X = R[0x4D0 + Y];
        A = Read(0x87E3 + X);
        _n = _z = A;
        From(0x8BCB); At_08BF1(); if (_to != 0x8BCB) return;
        X = R[0x4E8 + Y];
        A = Read(0x87E3 + X);
        _n = _z = A;
        From(0x8BD4); At_08BEF(); if (_to != 0x8BD4) return;
        A = R[0x76];
        C = (A & 1) != 0;
        A = (byte)(A >> 1);
        _n = _z = A;
        if (C) goto L8BEE;
        A = R[0x305 + X];
        Push(A);
        A = (byte)(A >> 1);
        A = (byte)(A >> 1);
        A &= 0x33;
        R[0x00] = A;
        A = Pull();
        A = (byte)(A << 1);
        C = (A & 0x80) != 0;
        A = (byte)(A << 1);
        A &= 0xCC;
        A |= R[0x00];
        _n = _z = A;
        R[0x305 + X] = A;
    L8BEE:
        Back();
        return;
    }

    private void At_08BEF()
    {
        A = (byte)(A << 1);
        C = (A & 0x80) != 0;
        A = (byte)(A << 1);
        _n = _z = A;
        At_08BF1(); return;
    }

    private void At_08BF1()
    {
        A = (byte)(A << 1);
        C = (A & 0x80) != 0;
        A = (byte)(A << 1);
        _n = _z = A;
        At_08BF3(); return;
    }

    private void At_08BF3()
    {
        A = (byte)(A << 1);
        C = (A & 0x80) != 0;
        A = (byte)(A << 1);
        _n = _z = A;
        At_08BF5(); return;
    }

    private void At_08BF5()
    {
        X = R[0x0E];
        A |= R[0x305 + X];
        _n = _z = A;
        R[0x305 + X] = A;
        Back();
        return;
    }

    private void At_08BFE()
    {
        X = 0x3E;
        A = 0x0C;
    L8C02:
        R[0x48B + X] = A;
        X--;
        if (X < 0x80) goto L8C02;
        X = 0x14;
        Y = R[0x706];
        if (Y >= 0x02) goto L8C13;
        A = 0x0B;
    L8C13:
        R[0x477 + X] = A;
        X--;
        if (X < 0x80) goto L8C13;
        X = 0x00;
        R[0x03] = X;
        A = R[0x00];
        C = false;
        AddOnly(0x10);
        R[0x00] = A;
        A = R[0x01];
        C = true;
        Sub(0x1E);
        C = A >= 0x4B;
        _n = _z = (byte)(A - 0x4B);
        if (A >= 0x4B) { At_08C45(); return; }
        From(0x8C2F); At_08C48(); if (_to != 0x8C2F) return;
        At_08C30(); return;
    }

    private void At_08C30()
    {
    L8C30:
        From(0x8C32); At_7E001(); if (_to != 0x8C32) return;
        C = A >= 0x41;
        _n = _z = (byte)(A - 0x41);
        if (_n < 0x80) { At_08C45(); return; }
        A = R[0x02];
    L8C39:
        R[0x480 + X] = A;
        X++;
        C = X >= R[0x03];
        if (X != R[0x03]) goto L8C39;
        Y++;
        _n = _z = Y;
        goto L8C30;
    }

    private void At_08C45()
    {
        R[0x7E]++;
        _n = _z = R[0x7E];
        Back();
        return;
    }

    private void At_08C48()
    {
        C = (A & 0x80) != 0;
        A = (byte)(A << 1);
        Y = A;
        A = Read(0x6000 + Y);
        R[0x0E] = A;
        A = Read(0x6001 + Y);
        R[0x0F] = A;
        Y = 0x00;
        _n = _z = Y;
        Back();
        return;
    }

    private void At_08C57()
    {
        A = R[0x79];
        R[0x302] = A;
        A = R[0x7A];
        A &= 0xE0;
        R[0x303] = A;
        A = 0x20;
        R[0x304] = A;
        A = 0x00;
        R[0x06] = A;
        A = R[0x00];
        C = false;
        Add(0x10);
        A &= 0xF0;
        _n = _z = A;
        R[0x00] = A;
        From(0x8C77); At_08A57(); if (_to != 0x8C77) return;
    L8C78:
        Y = R[0x00];
        if (Y < 0x60) goto L8C83;
        A = 0x0C;
        goto L8C86;
    L8C83:
        A = R[0x470 + Y];
    L8C86:
        A = (byte)(A << 1);
        A = (byte)(A << 1);
        X = A;
        Y = R[0x06];
        A = 0x01;
        R[0x08] = A;
        A = R[0x07E];
        if (A == 0x02) goto L8C97;
        X++;
    L8C97:
        A = Read(0x87A3 + X);
        R[0x305 + Y] = A;
        Y++;
        X++;
        X++;
        R[0x08]--;
        if (R[0x08] < 0x80) goto L8C97;
        R[0x06] = Y;
        R[0x00]++;
        A = R[0x00];
        A &= 0x0F;
        if (A != 0) goto L8C78;
        A = 0xFF;
        R[0x325] = A;
        A = R[0x7A];
        C = false;
        Add(0x20);
        R[0x7A] = A;
        A = R[0x79];
        Add(0x00);
        R[0x79] = A;
        A &= 0x03;
        C = A >= 0x03;
        _n = _z = (byte)(A - 0x03);
        if (A != 0x03) goto L8CDC;
        A = R[0x7A];
        A &= 0xF0;
        C = A >= 0xC0;
        _n = _z = (byte)(A - 0xC0);
        if (A < 0xC0) goto L8CDC;
        A = R[0x7A];
        A &= 0x1F;
        R[0x7A] = A;
        A = R[0x79];
        A ^= 0x08;
        A &= 0xF8;
        _n = _z = A;
        R[0x79] = A;
    L8CDC:
        Back();
        return;
    }

    private void SideViewInitializationWhenEnteringAKeyArea_08CE1()
    {
        Y = 0x03;
    L8CE3:
        A = Read(0x8CDD + Y);
        R[0x200 + Y] = A;
        Y--;
        if (Y < 0x80) goto L8CE3;
        A = 0x06;
        R[0x768] = A;
        Y = 0x00;
        A = Y;
        R[0x76F] = A;
    L8CF7:
        R[0x300 + Y] = A;
        R[0x400 + Y] = A;
        Y--;
        if (Y != 0) goto L8CF7;
        R[0x728] = A;
        R[0x74B] = A;
        Y--;
        R[0x363] = Y;
        R[0x3A4] = Y;
        R[0x302] = Y;
        Y = R[0x75C];
        A = Y;
        Push(A);
        A = Read(0x6989 + Y);
        R[0x732] = A;
        A = Read(0x6990 + Y);
        R[0x733] = A;
        A = Read(0x6997 + Y);
        R[0x734] = A;
        A = Read(0x699E + Y);
        R[0x735] = A;
        A = Read(0x69BA + Y);
        R[0x71F] = A;
        R[0x720] = A;
        A = Read(0x69A5 + Y);
        R[0x72A] = A;
        A &= 0x01;
        R[0x746] = A;
        A = Read(0x69B3 + Y);
        R[0x0FD] = A;
        A = Read(0x69AC + Y);
        R[0x72C] = A;
        A &= 0x10;
        R[0x721] = A;
        A = 0x00;
        _n = _z = A;
        R[0x740] = A;
        From(0x8D59); At_099D4(); if (_to != 0x8D59) return;
        A = Pull();
        Y = A;
        A = 0xA5;
        R[0x51A] = A;
        R[0x727]++;
        A = R[0x75F];
        R[0xEB] = A;
        A = 0x00;
        _n = _z = A;
        R[0x75F] = A;
        At_7C72D();
        return;
    }

    private void SpellCastingRoutine_08DC3()
    {
        A = R[0x74C];
        A |= R[0x524];
        A |= R[0xDE];
        if (A != 0) goto L8E1F;
        Y = R[0x749];
        Y++;
        T = R[0x74A];
        C = Y >= T;
        _z = (byte)(Y - T);
        if (_z == 0) goto L8E1F;
        A = R[0xF5];
        A &= 0x20;
        if (A == 0) goto L8E1F;
        Y = R[0x749];
        A = Read(0x077B + Y);
        if (A == 0) goto L8E1F;
        A = Y;
        A = (byte)(A << 1);
        A = (byte)(A << 1);
        C = (A & 0x80) != 0;
        A = (byte)(A << 1);
        AddOnly(R[0x778]);
        Y = A;
        A = R[0x773];
        C = true;
        Sub(Read(0x8D7A + Y));
        if (!C) goto L8E3B;
    L8DF5:
        R[0x773] = A;
        Y = R[0x749];
        A = Read(0x8DBB + Y);
        A |= R[0x76F];
        R[0x76F] = A;
        Y++;
        R[0x74A] = Y;
        A = R[0x74F];
        A |= 0x80;
        R[0x74F] = A;
        A = 0x20;
        C = Y >= 0x06;
        if (Y < 0x06) goto L8E18;
        A |= 0x80;
    L8E18:
        R[0x74B] = A;
        A = 0x04;
        R[0xEC] = A;
    L8E1F:
        A = 0x00;
        _n = _z = A;
        R[0xD0] = A;
        From(0x8E25); RelatedToPaletteCyclingFlashing_09235(); if (_to != 0x8E25) return;
        Y = 0x07;
    L8E28:
        A = Y;
        Push(A);
        A = Read(0x8DBB + Y);
        T = R[0x76F];
        _n = T;
        _z = (byte)(T & A);
        V = (T & 0x40) != 0;
        if (_z == 0) goto L8E35;
        From(0x8E34); At_08E44(); if (_to != 0x8E34) return;
    L8E35:
        A = Pull();
        Y = A;
        Y--;
        _n = _z = Y;
        if (Y < 0x80) goto L8E28;
        Back();
        return;
    L8E3B:
        C = A >= 0xFF;
        if (A != 0xFF) goto L8E1F;
        A = 0x00;
        goto L8DF5;
    }

    private void At_08E44()
    {
        A = Y;
        _n = _z = A;
        From(0x8E47);
        PullAddrFromTableFollowingThisJSRWithIndexOfAThe_7D385();
        return;
    }

    private void JumpSpell_08E58()
    {
        A = 0x01;
        _n = _z = A;
        R[0xD0] = A;
        Back();
        return;
    }

    private void LifeSpell_08E5D()
    {
        A = R[0x76F];
        A &= 0xFB;
        R[0x76F] = A;
        A = R[0x70D];
        C = false;
        Add(0x30);
        _n = _z = A;
        if (!C) goto L8E6F;
        A = 0xFF;
        _n = _z = A;
    L8E6F:
        R[0x70D] = A;
        Back();
        return;
    }

    private void SpellSpell_08E73()
    {
        A = R[0x707];
        if (A == 0) goto L8E8A;
        C = A >= 0x03;
        if (A >= 0x03) goto L8E8A;
        A = R[0x561];
        C = A >= 0x14;
        _n = _z = (byte)(A - 0x14);
        if (A != 0x14) { At_08E95(); return; }
        A = 0x01;
        R[0xDE] = A;
        goto L8ED8;
    L8E8A:
        goto L91AF;
    L8ED8:
        A = R[0x763];
        C = A >= 0x10;
        if (A != 0x10) goto L8EE4;
        A = 0x00;
        _n = _z = A;
        R[0xDE] = A;
        Back();
        return;
    L8EE4:
        C = A >= 0x0F;
        _n = _z = (byte)(A - 0x0F);
        if (A != 0x0F) goto L8EEB;
        From(0x8EEA); At_08F84(); if (_to != 0x8EEA) return;
    L8EEB:
        A = R[0x49F];
        if (A != 0) goto L8EF7;
        A = 0x10;
        R[0xEC] = A;
        R[0x49F] = A;
    L8EF7:
        A = 0x54;
        Write(0x60BD, A);
        A = R[0x12];
        A &= 0x0F;
        _n = _z = A;
        if (A != 0) goto L8F57;
        A = 0x23;
        R[0x00] = A;
        A = 0x36;
        R[0x01] = A;
        X = 0x00;
        A = R[0x763];
    L8F0F:
        Push(A);
        _n = (byte)(A - 0x03);
        if (_n < 0x80) goto L8F26;
        C = (A & 0x80) != 0;
        A = (byte)(A << 1);
        Y = A;
        A = Read(0x8ED2 + Y);
        R[0x02] = A;
        A = Read(0x8ED3 + Y);
        _n = _z = A;
        R[0x03] = A;
        From(0x8F22); At_08F58(); if (_to != 0x8F22) return;
        X++;
        X++;
        X++;
    L8F26:
        A = R[0x01];
        C = true;
        Sub(0x20);
        R[0x01] = A;
        if (C) goto L8F31;
        R[0x00]--;
    L8F31:
        A = Pull();
        C = true;
        Sub(0x01);
        if (A < 0x80) goto L8F0F;
        A = R[0x764];
        if (A != 0) goto L8F4F;
        X = 0x00;
    L8F3E:
        A = Read(0x8EBA + X);
        R[0x363 + X] = A;
        X++;
        C = X >= 0x18;
        if (X != 0x18) goto L8F3E;
        R[0x764]++;
        R[0x763]--;
    L8F4F:
        A = 0xFF;
        R[0x363 + X] = A;
        R[0x763]++;
        _n = _z = R[0x763];
    L8F57:
        Back();
        return;
    L91AF:
        A = R[0x76F];
        A &= 0xBF;
        R[0x76F] = A;
        X = 0x05;
    L91B9:
        R[0x10] = X;
        A = R[(byte)(0xB6 + X)];
        if (A == 0) goto L91E2;
        Y = R[(byte)(0xA1 + X)];
        A = Read(0x6DF9 + Y);
        A &= 0x10;
        if (A != 0) goto L91E2;
        X++;
        Y = 0x01;
        _n = _z = Y;
        From(0x91CD); At_7F27D(); if (_to != 0x91CD) return;
        X = R[0x10];
        A = R[0xC9];
        if (A != 0) goto L91E2;
        R[(byte)(0x71 + X)] = A;
        R[0x57E + X] = A;
        R[0x504 + X] = A;
        R[(byte)(0xC2 + X)] = A;
        A = 0x04;
        R[(byte)(0xA1 + X)] = A;
    L91E2:
        X--;
        _n = _z = X;
        if (X < 0x80) goto L91B9;
        Back();
        return;
    }

    private void ShieldSpell_08E8D()
    {
        A = 0x16;
        _n = _z = A;
        Write(0x69DE, A);
        R[0x70F] = A;
        At_08E95(); return;
    }

    private void At_08E95()
    {
        Back();
        return;
    }

    private void ReflectSpell_08E96()
    {
        A = 0x01;
        _n = _z = A;
        R[0x710] = A;
        Back();
        return;
    }

    private void At_08F58()
    {
        A = 0x01;
        R[0x725] = A;
        A = R[0x00];
        R[0x363 + X] = A;
        A = R[0x01];
        R[0x364 + X] = A;
        A = 0x0A;
        R[0x365 + X] = A;
        Y = 0x00;
    L8F6E:
        A = Read(Word(0x02) + Y);
        R[0x366 + X] = A;
        X++;
        Y++;
        C = Y >= 0x0A;
        _n = _z = (byte)(Y - 0x0A);
        if (Y != 0x0A) goto L8F6E;
        Back();
        return;
    }

    private void At_08F84()
    {
        A = 0x00;
        R[0x0E] = A;
        A = 0x60;
        R[0x0F] = A;
        A = 0x3B;
        R[0x02] = A;
        X = 0x04;
    L8F92:
        Y = R[0x02];
        A = Read(0x8F7A + X);
        _n = _z = A;
    L8F97:
        From(0x8F99); At_7DF56(); if (_to != 0x8F99) return;
        C = A >= 0xB0;
        if (A >= 0xB0) goto L8FA4;
        A = Read(0x8F7F + X);
        _n = _z = A;
        goto L8F97;
    L8FA4:
        R[0x02]++;
        X--;
        _n = _z = X;
        if (X < 0x80) goto L8F92;
        Back();
        return;
    }

    private void At_08FB7()
    {
        R[0x29]++;
        R[0x29]++;
        A = R[0x29];
        Sub(0x08);
        R[0x2A] = A;
        A = 0x78;
        R[0xCC] = A;
        A = 0x80;
        R[0xCD] = A;
        A = 0x0A;
        R[0x80] = A;
        R[0x81] = A;
        A = R[0x9F];
        R[0xA0] = A;
        A = 0x30;
        R[0x91] = A;
        X = 0x00;
        R[0xC8] = X;
        R[0xC9] = X;
        X++;
        _n = _z = X;
        R[0x11] = X;
        R[0x753] = X;
        From(0x8FE5); At_7EC02(); if (_to != 0x8FE5) return;
        A = 0x08;
        R[0x90] = A;
        X = 0x00;
        _n = _z = X;
        R[0x11] = X;
        From(0x8FF0); At_7EC02(); if (_to != 0x8FF0) return;
        A = R[0x012];
        A &= 0x01;
        _n = _z = A;
        if (A != 0) { At_09039(); return; }
        X = 0x07;
        _n = _z = X;
        At_08FFA(); return;
    }

    private void At_08FFA() => Round_08FFA(0);
    private void At_09000() => Round_08FFA(1);
    private void Round_08FFA(int at)
    {
        switch (at)
        {
            case 0: goto L8FFA;
            case 1: goto L9000;
        }
        return;
    L8FFA:
        A = Read(0x8FAA + X);
        R[0x302 + X] = A;
    L9000:
        X--;
        if (X < 0x80) goto L8FFA;
        R[0x484]++;
        Y = R[0x484];
        if (Y < 0x03) goto L9012;
        Y = 0x00;
        R[0x484] = Y;
    L9012:
        A = Read(0x8FB2 + Y);
        R[0x306] = A;
        A = Read(0x8FB3 + Y);
        R[0x307] = A;
        A = Read(0x8FB4 + Y);
        R[0x308] = A;
        A = R[0x29];
        C = A >= 0xE8;
        _n = _z = (byte)(A - 0xE8);
        if (A < 0xE8) { At_09039(); return; }
        R[0x726]++;
        A = 0x08;
        Y = R[0x707];
        _n = _z = Y;
        if (Y == 0) goto L9036;
        A = 0x10;
        _n = _z = A;
    L9036:
        R[0x736] = A;
        At_09039(); return;
    }

    private void At_09039()
    {
        Back();
        return;
    }

    private void At_0903A()
    {
        A = R[0xB5];
        _n = _z = A;
        From(0x903E);
        PullAddrFromTableFollowingThisJSRWithIndexOfAThe_7D385();
        return;
    }

    private void RelatedToSideViewInitialization_09047()
    {
        A = 0x03;
        R[0x80] = A;
        A = (byte)(A >> 1);
        R[0x19] = A;
        R[0x17] = A;
        A = (byte)(A >> 1);
        R[0x753] = A;
        R[0x57D] = A;
        X = 0x07;
    L9059:
        R[(byte)(0x87 + X)] = A;
        X--;
        if (X < 0x80) goto L9059;
        Y = R[0x75C];
        C = Y >= 0x04;
        if (Y >= 0x04) goto L9079;
        Y = R[0x701];
        A = R[0x72C];
        Add(Read(0x9045 + Y));
        R[0x4D] = A;
        A = R[0x72A];
        Add(0x00);
        X = 0x08;
        if (X != 0) goto L9081;
    L9079:
        A = R[0x5D3 + Y];
        R[0x4D] = A;
        A = R[0x5CC + Y];
    L9081:
        R[0x3B] = A;
        X++;
        R[0x503] = X;
        Y = R[0x701];
        Y++;
        R[0x5F] = Y;
        R[0x9F] = Y;
        A = R[0x704];
        _n = _z = A;
        if (A != 0) goto L9097;
        From(0x9096); At_7E030(); if (_to != 0x9096) return;
    L9097:
        From(0x9099); At_090ED(); if (_to != 0x9099) return;
        Y = R[0xD1];
        Y--;
        if (Y != 0) goto L90AB;
        A = R[0x3B];
        A &= 0x02;
        Y = A;
        Write(0x69C2, Y);
        Y++;
        Write(0x69C5, Y);
    L90AB:
        A = 0x00;
        R[0x704] = A;
        R[0x705] = A;
        R[0xC8] = A;
        R[0x741] = A;
        R[0x742] = A;
        R[0x400] = A;
        R[0x70] = A;
        R[0x710] = A;
        R[0x70F] = A;
        Y = R[0x70E];
        if (Y == 0) goto L90D7;
        R[0x29] = A;
        R[0x503] = A;
        R[0x70E] = A;
        A = 0x50;
        R[0x4D] = A;
    L90D7:
        R[0xB5]++;
        A = 0x2A;
        Write(0x69DE, A);
        A = R[0x75F];
        C = A >= 0x04;
        _n = _z = (byte)(A - 0x04);
        if (A != 0x04) goto L90EA;
        A = 0x02;
        _n = _z = A;
        R[0xEE] = A;
        Back();
        return;
    L90EA:
        R[0xEB] = A;
        Back();
        return;
    }

    private void At_090ED()
    {
        A = R[0x759];
        if (A != 0) goto L912F;
        A = R[0x757];
        _n = _z = A;
        if (A == 0) goto L90FA;
        From(0x90F9); PlaceElevatorSpawn_09150(); if (_to != 0x90F9) return;
    L90FA:
        A = R[0x758];
        _n = _z = A;
        if (A == 0) goto L912E;
        A = (byte)(A >> 1);
        A = (byte)(A >> 1);
        A = (byte)(A >> 1);
        C = (A & 1) != 0;
        A = (byte)(A >> 1);
        R[0x0D] = A;
        X = A;
        _n = _z = X;
        From(0x9108); At_7C2A6(); if (_to != 0x9108) return;
        if (_z == 0) goto L912E;
        A = R[0x0D];
        R[0x3D] = A;
        A = R[0x758];
        goto L9112;
    L9110:
        Lost(0x9111); return;
    L9112:
        A = (byte)(A << 1);
        A = (byte)(A << 1);
        A = (byte)(A << 1);
        C = (A & 0x80) != 0;
        A = (byte)(A << 1);
        R[0x4F] = A;
        A = 0xA0;
        R[0x2B] = A;
        A = 0x02;
    L911E:
        R[0xA2] = A;
        X = 0xFF;
        R[0xBD] = X;
        R[0xC3] = X;
        X++;
        R[0xB0] = X;
        X++;
        _n = _z = X;
        R[0x1B] = X;
        R[0xB7] = X;
    L912E:
        Back();
        return;
    L912F:
        A = 0x80;
        R[0x4F] = A;
        A = R[0x29];
        Sub(0x2A);
        R[0x2B] = A;
        A = 0x01;
        R[0x3D] = A;
        C = (A & 1) != 0;
        A = (byte)(A >> 1);
        _n = _z = A;
        R[0x82] = A;
        R[0xB6] = A;
        R[0xB8] = A;
        R[0xB9] = A;
        R[0xBA] = A;
        R[0xBB] = A;
        R[0xD1] = A;
        if (_n < 0x80) goto L911E;
        if (_n < 0x80) goto L9110;
        PlaceElevatorSpawn_09150(); return;
    }

    private void PlaceElevatorSpawn_09150()
    {
        Y = 0x00;
        R[0x3C] = Y;
        A = (byte)(A << 1);
        A = (byte)(A << 1);
        C = (A & 0x80) != 0;
        A = (byte)(A << 1);
        R[0x3C] = (byte)(R[0x3C] << 1 | (C ? 1 : 0));
        C = (A & 0x80) != 0;
        A = (byte)(A << 1);
        _c = (R[0x3C] & 0x80) != 0;
        R[0x3C] = (byte)(R[0x3C] << 1 | (C ? 1 : 0));
        C = _c;
        Add(0x04);
        R[0x4E] = A;
        A = 0x13;
        R[0xA1] = A;
        Y++;
        R[0x1A] = Y;
        R[0xB6] = Y;
        A = 0x98;
        R[0x2A] = A;
        R[0xBC] = A;
        Y = R[0x705];
        if (Y == 0) goto L9188;
        A = 0x70;
        R[0x4D] = A;
        A = R[0x743];
        A = (byte)(A >> 1);
        A = (byte)(A >> 1);
        C = (A & 1) != 0;
        A = (byte)(A >> 1);
        Y = A;
        A = Read(0x914E + Y);
        R[0x2A] = A;
        Add(0x08);
        R[0x29] = A;
    L9188:
        A = 0x00;
        _n = _z = A;
        R[0x743] = A;
        Back();
        return;
    }

    private void At_0918E()
    {
        A = 0x00;
        R[0x014] = A;
        A = R[0x29];
        C = A >= 0xD0;
        if (A < 0xD0) goto L919C;
        R[0x494]++;
    L919C:
        R[0x29]++;
        _n = _z = R[0x29];
        From(0x91A0); At_093AC(); if (_to != 0x91A0) return;
        LinksDisplayRoutine_7EBF0();
        return;
    }

    private void FairySpell_091A4()
    {
        A = R[0x29];
        C = A >= 0x20;
        _n = _z = (byte)(A - 0x20);
        if (A < 0x20) goto L91AE;
        A = 0x08;
        _n = _z = A;
        R[0x13] = A;
    L91AE:
        Back();
        return;
    }

    private void ThunderSpell_091E6()
    {
        A = R[0x76F];
        A &= 0x7F;
        R[0x76F] = A;
        A = 0x00;
        if (A == 0) goto L91F4;
        A = 0x0A;
    L91F4:
        R[0xD9] = A;
        A = R[0x10];
        Push(A);
        X = 0x05;
    L91FB:
        R[0x10] = X;
        A = 0x00;
        R[(byte)(0x87 + X)] = A;
        A = R[(byte)(0xB6 + X)];
        if (A == 0) goto L922D;
        C = A >= 0x01;
        if (A != 0x01) goto L922D;
        X++;
        Y = 0x01;
        _n = _z = Y;
        From(0x920E); At_7F27D(); if (_to != 0x920E) return;
        X = R[0x10];
        Y = R[0xD9];
        _n = _z = Y;
        if (Y != 0) goto L922A;
        A = R[0xC9];
        A &= 0x88;
        if (A != 0) goto L922D;
        Y = R[(byte)(0xA1 + X)];
        A = Read(0x6E41 + Y);
        Y = 0x09;
        A &= 0xA0;
        _n = _z = A;
        if (A >= 0x80) goto L922D;
        if (A == 0) goto L922A;
        Y = 0x01;
        _n = _z = Y;
    L922A:
        From(0x922C); At_7E726(); if (_to != 0x922C) return;
    L922D:
        X--;
        if (X < 0x80) goto L91FB;
        A = Pull();
        R[0x10] = A;
        X = A;
        _n = _z = X;
        Back();
        return;
    }

    private void RelatedToPaletteCyclingFlashing_09235()
    {
        A = R[0x751];
        Write(0x69CC, A);
        A = R[0x74B];
        C = (A & 0x80) != 0;
        A = (byte)(A << 1);
        _n = _z = A;
        if (A != 0) goto L9245;
        R[0x74B] = A;
    L9244:
        Back();
        return;
    L9245:
        X = R[0x301];
        C = X >= 0x19;
        _n = _z = (byte)(X - 0x19);
        if (X >= 0x19) goto L9244;
        R[0x74B]--;
        A = 0x3F;
        R[0x302 + X] = A;
        A = 0x10;
        R[0x303 + X] = A;
        A = 0x04;
        R[0x304 + X] = A;
        Y = 0x04;
        A = R[0x7AF];
        A &= 0x38;
        if (A != 0x08) goto L9272;
        A = R[0x707];
        A |= R[0x785];
        if (A != 0) goto L9272;
        Y++;
    L9272:
        A = R[0x74B];
        A &= 0x7F;
        if (A == 0) goto L927C;
        A &= 0x03;
        Y = A;
    L927C:
        A = Read(0x69CE + Y);
        R[0x306 + X] = A;
        A = Read(0x69D4 + Y);
        R[0x307 + X] = A;
        A = Read(0x69DA + Y);
        R[0x308 + X] = A;
        A = R[0x74B];
        C = (A & 0x80) != 0;
        A = (byte)(A << 1);
        if (C) goto L9296;
        Y = 0x04;
    L9296:
        A = Read(0x69C8 + Y);
        R[0x305 + X] = A;
        A = 0xFF;
        R[0x309 + X] = A;
        A = X;
        C = false;
        Add(0x07);
        _n = _z = A;
        R[0x301] = A;
        Back();
        return;
    }

    private void SideView3_092BF()
    {
        X = 0x00;
        R[0x014] = X;
        A = R[0x70E];
        if (A == 0) goto L92E9;
        R[0x70E]++;
        A = R[0x70E];
        C = A >= 0x38;
        if (A >= 0x38) goto L92E1;
        R[0x29]++;
        A = 0x20;
        R[0x752] = A;
        A = 0x06;
        _n = _z = A;
        R[0x80] = A;
        LinksDisplayRoutine_7EBF0();
        return;
    L92E1:
        R[0x75B]++;
        A = 0x16;
        _n = _z = A;
        At_7E187();
        return;
    L92E9:
        A = R[0xDE];
        _n = _z = A;
        if (A != 0) goto L9340;
        A = R[0x752];
        A |= R[0x753];
        R[0x753] = A;
        A = R[0x013];
        if (A == 0) goto L9341;
        A = 0x00;
        R[0x70] = A;
        A = 0x02;
        R[0xEF] = A;
        A = R[0xF7];
        A &= 0x0C;
        R[0x743] = A;
        A = R[0xF7];
        A &= 0x0F;
        _n = _z = A;
        if (A == 0) goto L9340;
        Y = A;
        A &= R[0x5E7];
        _n = _z = A;
        if (A != 0) goto L9340;
        A = R[0xF7];
        A &= 0x03;
        if (A == 0) goto L931E;
        R[0x5F] = A;
    L931E:
        A = Read(0x92AA + Y);
        R[0x70] = A;
        A = Read(0x92B4 + Y);
        _n = _z = A;
        R[0x57D] = A;
        From(0x932B); At_7E070(); if (_to != 0x932B) return;
        A = R[0xA7];
        Y = R[0x29];
        C = Y >= 0x18;
        if (Y >= 0x18) goto L9336;
        A |= 0x08;
    L9336:
        A &= R[0xF7];
        _n = _z = A;
        if (A != 0) goto L9340;
        From(0x933C); Goto1610_09610(); if (_to != 0x933C) return;
        At_7D20A();
        return;
    L9340:
        Back();
        return;
    L9341:
        A = R[0x49C];
        if (A == 0) goto L936B;
        R[0x49C]--;
        A = R[0x7FB];
        if (A == 0) goto L936B;
        A = R[0x29];
        C = false;
        Add(0x08);
        A &= 0xF0;
        R[0x29] = A;
        Y = 0x0C;
        A = R[0x707];
        if (A == 0) goto L9364;
        Y++;
        C = A >= 0x03;
        if (A < 0x03) goto L9364;
        Y++;
    L9364:
        R[0x80] = Y;
        A = 0x02;
        _n = _z = A;
        R[0x9F] = A;
        Back();
        return;
    L936B:
        A = R[0x50C];
        _n = _z = A;
        if (A == 0) goto L9379;
        From(0x9372); LinkJumpingRoutine_094C5(); if (_to != 0x9372) return;
        From(0x9375); At_093A3(); if (_to != 0x9375) return;
        goto L938A;
    L9379:
        A = R[0x503];
        _n = _z = A;
        if (A != 0) goto L9381;
        From(0x9380); At_0959C(); if (_to != 0x9380) return;
    L9381:
        From(0x9383); SideView4Walking_093BC(); if (_to != 0x9383) return;
        From(0x9386); LinkJumpingRoutine_094C5(); if (_to != 0x9386) return;
        From(0x9389); SwordSlash_09483(); if (_to != 0x9389) return;
    L938A:
        Y = 0x02;
        A = R[0x70];
        _n = _z = A;
        if (A == 0) goto L9395;
        if (A >= 0x80) goto L9393;
        Y--;
        _n = _z = Y;
    L9393:
        R[0x5F] = Y;
    L9395:
        From(0x9397); At_7E070(); if (_to != 0x9397) return;
        A = R[0xA7];
        A &= 0x03;
        _n = _z = A;
        if (A == 0) goto L93A2;
        A = 0x00;
        _n = _z = A;
        R[0x70] = A;
    L93A2:
        Back();
        return;
    }

    private void At_093A3()
    {
        A = R[0xA7];
        A &= 0x03;
        _n = _z = A;
        if (A != 0) { At_093AC(); return; }
        From(0x93AB); JumpTo143A_0943A(); if (_to != 0x93AB) return;
        At_093AC(); return;
    }

    private void At_093AC()
    {
        A = 0x0A;
        _n = _z = A;
        R[0x80] = A;
        At_093B0(); return;
    }

    private void At_093B0()
    {
        Back();
        return;
    }

    private void SideView4Walking_093BC()
    {
        A = R[0x503];
        if (A == 0) goto L93CD;
        Y = R[0x701];
        A = Read(0x93B5 + Y);
        C = (A & 0x80) != 0;
        A = (byte)(A << 1);
        _n = _z = A;
        R[0x70] = A;
        JumpTo143A_0943A();
        return;
    L93CD:
        A = R[0x502];
        if (A != 0) goto L93DC;
        A = R[0x400];
        if (A == 0) goto L93DC;
        A = R[0x479];
        _n = _z = A;
        if (A == 0) { At_093B0(); return; }
    L93DC:
        A = R[0x17];
        if (A == 0) goto L93E6;
        Y = R[0x742];
        Y--;
        if (Y < 0x80) goto L93FD;
    L93E6:
        A = R[0x479];
        _n = _z = A;
        if (A != 0) { At_0942B(); return; }
        Y = R[0x5F];
        Y--;
        A = R[0x70];
        if (A == 0) goto L93FA;
        C = true;
        Sub(Read(0x93B1 + Y));
        _z = A;
        R[0x70] = A;
        if (_z != 0) goto L93FA;
    L93FA:
        goto L9419;
    L93FD:
        A = R[0x70];
        T = Read(0x93B3 + Y);
        C = A >= T;
        _z = (byte)(A - T);
        if (_z == 0) goto L9419;
        C = false;
        Add(Read(0x93B1 + Y));
        Y++;
        C = Y >= R[0x5F];
        if (Y == R[0x5F]) goto L9417;
        Y--;
        T = Read(0x93B3 + Y);
        C = A >= T;
        _z = (byte)(A - T);
        if (_z == 0) goto L9417;
        C = false;
        Add(Read(0x93B1 + Y));
    L9417:
        R[0x70] = A;
    L9419:
        A = R[0x17];
        _n = _z = A;
        if (A != 0) { At_0942B(); return; }
        From(0x941F); At_0942B(); if (_to != 0x941F) return;
        A = R[0xA7];
        A &= 0x04;
        _n = _z = A;
        if (A == 0) goto L942A;
        A = 0x06;
        _n = _z = A;
        R[0x80] = A;
    L942A:
        Back();
        return;
    }

    private void At_0942B()
    {
        A = R[0xA7];
        A &= 0x03;
        _n = _z = A;
        if (A == 0) { JumpTo143A_0943A(); return; }
        A = R[0x742];
        _n = _z = A;
        if (A == 0) goto L9438;
        A = 0x05;
        _n = _z = A;
    L9438:
        if (_n < 0x80) { At_0943F(); return; }
        JumpTo143A_0943A(); return;
    }

    private void JumpTo143A_0943A()
    {
        From(0x943C); Goto1610_09610(); if (_to != 0x943C) return;
        A = R[0x70];
        _n = _z = A;
        At_0943F(); return;
    }

    private void At_0943F()
    {
        Y = R[0x479];
        if (Y != 0) goto L9468;
        C = A >= 0x00;
        _n = (byte)(A - 0x00);
        if (A == 0x00) goto L946C;
        if (_n < 0x80) goto L944F;
        A ^= 0xFF;
        C = false;
        Add(0x01);
    L944F:
        A = (byte)(A >> 1);
        A = (byte)(A >> 1);
        C = (A & 1) != 0;
        A = (byte)(A >> 1);
        Y = A;
        X = R[0x501];
        if (X != 0) goto L9468;
        A = Read(0x93B7 + Y);
        R[0x501] = A;
        R[0xAE]++;
        A = R[0xAE];
        C = A >= 0x03;
        if (A < 0x03) goto L9468;
        R[0xAE] = X;
    L9468:
        A = R[0xAE];
        _n = _z = A;
        if (A < 0x80) { At_0949B(); return; }
    L946C:
        A = 0x03;
        _n = _z = A;
        if (A != 0) { At_0949B(); return; }
        Lost(0x9470); return;
    }

    private void SwordSlash_09483()
    {
        Y = R[0x400];
        _n = _z = Y;
        if (Y == 0) { At_094C2(); return; }
        Y--;
        X = R[0x495];
        A = R[0x50A];
        if (A == 0) goto L949E;
        X--;
        if (X < 0x80) goto L9498;
        Y++;
        Y++;
        Y++;
        Y++;
    L9498:
        A = Read(0x947B + Y);
        _n = _z = A;
        At_0949B(); return;
    L949E:
        A = Y;
        T = Read(0x9481 + X);
        C = A >= T;
        _z = (byte)(A - T);
        if (_z == 0) goto L94B6;
        A = Read(0x9478 + Y);
        R[0x50A] = A;
        R[0x400]++;
        Y++;
        C = Y >= R[0x495];
        _n = _z = (byte)(Y - R[0x495]);
        if (Y != R[0x495]) { At_094C2(); return; }
        SetSoundOfSwordSlash_0960B();
        return;
    L94B6:
        A = 0x00;
        R[0x400] = A;
        A = R[0x479];
        _n = _z = A;
        if (A != 0) { At_094C2(); return; }
        R[0x70] = A;
        At_094C2(); return;
    }

    private void At_0949B()
    {
        R[0x80] = A;
        Back();
        return;
    }

    private void At_094C2()
    {
        Back();
        return;
    }

    private void LinkJumpingRoutine_094C5()
    {
        A = R[0x754];
        _n = _z = A;
        if (A != 0) { At_094C2(); return; }
        A = R[0xA7];
        A &= 0x04;
        if (A != 0) goto L94DA;
        A = R[0x479];
        if (A != 0) goto L952D;
        R[0x479]++;
        if (R[0x479] != 0) goto L952D;
    L94DA:
        A = R[0x479];
        if (A == 0) goto L94F8;
        Y = R[0x57D];
        if (Y >= 0x80) goto L952D;
        C = Y >= 0x05;
        if (Y < 0x05) goto L94ED;
        A = 0x08;
        R[0x497] = A;
    L94ED:
        A = 0x00;
        R[0x479] = A;
        R[0x57D] = A;
        R[0x400] = A;
    L94F8:
        A = R[0x29];
        A &= 0xF0;
        R[0x29] = A;
        A = R[0x741];
        A &= 0x80;
        _n = _z = A;
        if (A == 0) { At_094C2(); return; }
        Y = 0x00;
        R[0x400] = Y;
        R[0x497] = Y;
        A = R[0x70];
        Add(0x13);
        C = A >= 0x26;
        if (A < 0x26) goto L9516;
        Y++;
    L9516:
        A = R[0xD0];
        if (A != 0) goto L951C;
        Y++;
        Y++;
    L951C:
        A = Read(0x9470 + Y);
        R[0x57D] = A;
        A = Read(0x9474 + Y);
        R[0x3E6] = A;
        A = 0x02;
        R[0x479] = A;
    L952D:
        Y = 0x48;
        A = R[0xF7];
        A &= 0x80;
        if (A == 0) goto L953C;
        A = R[0x57D];
        if (A < 0x80) goto L953C;
        Y = 0x30;
    L953C:
        R[0x00] = Y;
        A = 0x05;
        R[0x02] = A;
        X = 0x00;
        A = R[0x57D];
        _n = _z = A;
        if (A < 0x80) goto L9569;
        A = R[0xA7];
        A &= 0x08;
        _n = _z = A;
        if (A == 0) goto L9569;
        Y = R[0x57D];
        Y++;
        if (Y < 0x80) goto L955E;
        Y = 0xFF;
        R[0x57D] = Y;
        Y++;
        R[0x3E6] = Y;
    L955E:
        A = R[0x29];
        _n = _z = A;
        Push(A);
        From(0x9563); ApplyGravityMotion_7D19B(); if (_to != 0x9563) return;
        A = Pull();
        _n = _z = A;
        R[0x29] = A;
        if (_z != 0) goto L956C;
    L9569:
        From(0x956B); ApplyGravityMotion_7D19B(); if (_to != 0x956B) return;
    L956C:
        Y = R[0x479];
        Y--;
        if (Y == 0) goto L958C;
        Y = 0x06;
        A = R[0x796];
        A &= 0x04;
        if (A == 0) goto L9582;
        A = R[0xF7];
        A &= 0x08;
        if (A == 0) goto L9582;
        Y = A;
    L9582:
        A = Y;
        Y = R[0x57D];
        if (Y >= 0x80) goto L958A;
        A = 0x02;
    L958A:
        R[0x80] = A;
    L958C:
        A = R[0x796];
        A &= 0x10;
        _n = _z = A;
        if (A == 0) goto L959B;
        A = R[0x17];
        _n = _z = A;
        if (A != 0) goto L959B;
        A = 0x09;
        _n = _z = A;
        R[0x80] = A;
    L959B:
        Back();
        return;
    }

    private void At_0959C()
    {
        A = R[0xF7];
        A &= 0x87;
        if (A == 0) goto L95B5;
        Y = R[0x400];
        C = Y >= 0x04;
        if (Y != 0x04) goto L95B5;
        Y = 0x00;
        R[0x400] = Y;
        A = R[0x479];
        if (A != 0) goto L95B5;
        R[0x70] = A;
    L95B5:
        A = R[0xF7];
        A &= 0x0C;
        R[0x743] = A;
        Y = 0x00;
        A &= 0x04;
        if (A != 0) goto L95C3;
        Y++;
    L95C3:
        R[0x017] = Y;
        A = R[0xF7];
        A &= 0x03;
        _z = A;
        R[0x742] = A;
        if (_z == 0) goto L95D1;
        R[0x9F] = A;
    L95D1:
        A = R[0xF5];
        A &= 0xC0;
        R[0x741] = A;
        A &= 0x40;
        _n = _z = A;
        if (A == 0) { At_0960F(); return; }
        A = R[0x9F];
        R[0x44A] = A;
        A = R[0x479];
        if (A != 0) goto L95ED;
        A = R[0x502];
        if (A != 0) goto L95ED;
        R[0x70] = A;
    L95ED:
        Y = 0x01;
        A = R[0x400];
        if (A == 0) goto L95FC;
        C = A >= 0x04;
        _n = _z = (byte)(A - 0x04);
        if (A != 0x04) { At_0960F(); return; }
        From(0x95FA); SetSoundOfSwordSlash_0960B(); if (_to != 0x95FA) return;
        Y++;
    L95FC:
        R[0x400] = Y;
        A = 0x06;
        R[0x50A] = A;
        A = R[0x17];
        _n = _z = A;
        R[0x495] = A;
        if (_z != 0) { At_0960F(); return; }
        SetSoundOfSwordSlash_0960B(); return;
    }

    private void SetSoundOfSwordSlash_0960B()
    {
        A = 0x20;
        _n = _z = A;
        R[0xED] = A;
        At_0960F(); return;
    }

    private void At_0960F()
    {
        Back();
        return;
    }

    private void Goto1610_09610()
    {
        A = R[0x752];
        if (A == 0) goto L9626;
        A = R[0x12];
        C = (A & 1) != 0;
        A = (byte)(A >> 1);
        _n = _z = A;
        if (!C) goto L962D;
        A &= 0x03;
        if (A != 0) goto L9626;
        Y = R[0x70];
        if (Y == 0) goto L9626;
        A = 0x20;
        R[0xEE] = A;
    L9626:
        X = 0x00;
        _n = _z = X;
        From(0x962A); XYMovementsRoutine_7D1CE(); if (_to != 0x962A) return;
        R[0x14] = A;
    L962D:
        Back();
        return;
    }

    private void HubUpdateRoutine_0968D()
    {
        A = R[0x776];
        C = true;
        Sub(R[0x771]);
        A = R[0x775];
        Sub(R[0x770]);
        if (!C) goto L96A1;
        A = 0x01;
        R[0x74C] = A;
    L96A1:
        Y = R[0x301];
        C = Y >= 0x08;
        _n = _z = (byte)(Y - 0x08);
        if (Y >= 0x08) { At_0971C(); return; }
        At_096A8(); return;
    }

    private void At_096A8()
    {
        X = 0x00;
        A = R[0x750];
        T = R[0x74F];
        _n = T;
        _z = (byte)(T & A);
        V = (T & 0x40) != 0;
        if (_z == 0) goto L971F;
        T = R[0x750];
        _n = T;
        if (_n < 0x80) goto L9723;
    L96B7:
        R[0x74F] = (byte)(R[0x74F] << 1);
        R[0x74F] = (byte)(R[0x74F] >> 1);
        A = Read(0x962E + X);
        R[0x302 + Y] = A;
        Y++;
        X++;
        if (X < 0x13) goto L96B7;
        A = Y;
        Push(A);
        Y = R[0x301];
        A = R[0x777];
        C = false;
        AddOnly(0xD0);
        R[0x309 + Y] = A;
        A = R[0x778];
        C = false;
        AddOnly(0xD0);
        R[0x305 + Y] = A;
        A = R[0x783];
        X = A;
        C = false;
        Add(R[0x301]);
        Y = A;
        Y--;
        A = 0x97;
    L96EC:
        R[0x30C + Y] = A;
        Y--;
        X--;
        if (X != 0) goto L96EC;
        Y++;
        A = R[0x773];
        R[0x564] = A;
        A = (byte)(A >> 1);
        A = (byte)(A >> 1);
        A = (byte)(A >> 1);
        A = (byte)(A >> 1);
        C = (A & 1) != 0;
        A = (byte)(A >> 1);
        R[0x00] = A;
    L9701:
        R[0x00]--;
        if (R[0x00] >= 0x80) goto L970E;
        A = 0xC6;
        R[0x30C + Y] = A;
        Y++;
        goto L9701;
    L970E:
        A = R[0x750];
        A ^= 0xC0;
        R[0x750] = A;
        A = Pull();
        Y = A;
        Y--;
        _n = _z = Y;
        R[0x301] = Y;
        At_0971C(); return;
    L971F:
        if (_n >= 0x80) goto L96B7;
        if (!V) { At_0971C(); return; }
    L9723:
        A = R[0x74F];
        A &= 0xBF;
        R[0x74F] = A;
        Y = R[0x301];
    L972E:
        A = Read(0x9641 + X);
        R[0x302 + Y] = A;
        Y++;
        X++;
        if (X < 0x18) goto L972E;
        A = Y;
        Push(A);
        Y = R[0x301];
        A = R[0x779];
        C = false;
        Add(0xD0);
        R[0x305 + Y] = A;
        A = R[0x775];
        R[0x00] = A;
        A = R[0x776];
        _n = _z = A;
        From(0x9752); ExperienceConvertionAndDisplayRoutine_0A5A4(); if (_to != 0x9752) return;
        Push(A);
        A = Y;
        Y = R[0x301];
        R[0x313 + Y] = A;
        A = R[0x00];
        R[0x312 + Y] = A;
        A = R[0x01];
        R[0x311 + Y] = A;
        A = Pull();
        R[0x314 + Y] = A;
        A = R[0x770];
        R[0x00] = A;
        A = R[0x771];
        _n = _z = A;
        From(0x9773); ExperienceConvertionAndDisplayRoutine_0A5A4(); if (_to != 0x9773) return;
        A = Y;
        Y = R[0x301];
        R[0x318 + Y] = A;
        A = R[0x00];
        R[0x317 + Y] = A;
        A = R[0x01];
        R[0x316 + Y] = A;
        Y = R[0x301];
        A = R[0x784];
        X = A;
        C = false;
        Add(R[0x301]);
        Y = A;
        Y--;
        A = 0xC8;
    L9794:
        R[0x309 + Y] = A;
        Y--;
        X--;
        if (X != 0) goto L9794;
        Y++;
        A = R[0x774];
        R[0x565] = A;
        A = (byte)(A >> 1);
        A = (byte)(A >> 1);
        A = (byte)(A >> 1);
        A = (byte)(A >> 1);
        C = (A & 1) != 0;
        A = (byte)(A >> 1);
        R[0x00] = A;
    L97A9:
        R[0x00]--;
        if (R[0x00] >= 0x80) goto L97B6;
        A = 0xC7;
        R[0x309 + Y] = A;
        Y++;
        goto L97A9;
    L97B6:
        goto L970E;
    }

    private void At_0971C()
    {
        goto L97BB;
    L97BB:
        X = 0x01;
        A = Read(0x97B9);
        R[0x00] = A;
        A = Read(0x97BA);
        R[0x01] = A;
    L97C7:
        A = X;
        Push(A);
        A = (byte)(A << 1);
        A = (byte)(A << 1);
        Y = A;
        A = X;
        A &= 0x01;
        X = A;
        A = 0x0F;
        Write(Word(0x00) + Y, A);
        Y++;
        A = Read(0x9689 + X);
        Write(Word(0x00) + Y, A);
        Y++;
        A = 0x21;
        Write(Word(0x00) + Y, A);
        Y++;
        A = R[0x564 + X];
        A = (byte)(A >> 1);
        A = (byte)(A >> 1);
        C = false;
        Add(Read(0x968B + X));
        Write(Word(0x00) + Y, A);
        A = Pull();
        X = A;
        X--;
        _n = _z = X;
        if (X < 0x80) goto L97C7;
        Back();
        return;
    }

    private void FireSpell_097F1()
    {
        X = 0x01;
        A = R[0x777];
        C = A >= 0x04;
        _n = _z = (byte)(A - 0x04);
        if (A >= 0x04) { At_097FC(); return; }
        ElseGoto17FA_097FA(); return;
    }

    private void ElseGoto17FA_097FA()
    {
        X = 0x00;
        _n = _z = X;
        At_097FC(); return;
    }

    private void At_097FC()
    {
        Y = R[0x400];
        Y--;
        _n = _z = (byte)(Y - R[0x495]);
        if (Y != R[0x495]) goto L9813;
        A = R[0x50A];
        C = A >= 0x05;
        _n = _z = (byte)(A - 0x05);
        if (A != 0x05) goto L9813;
    L980C:
        A = R[(byte)(0x8D + X)];
        if (A == 0) goto L981B;
        X--;
        _n = _z = X;
        if (X < 0x80) goto L980C;
    L9813:
        C = false;
        Back();
        return;
    L981B:
        R[(byte)(0x8D + X)]++;
        A = R[0x4D];
        Add(0x0C);
        R[(byte)(0x5A + X)] = A;
        A = R[0x3B];
        Add(0x00);
        R[(byte)(0x48 + X)] = A;
        A = R[0x29];
        Y = R[0x017];
        Add(Read(0x9815 + Y));
        R[(byte)(0x36 + X)] = A;
        A = 0x01;
        R[(byte)(0x26 + X)] = A;
        C = (A & 1) != 0;
        A = (byte)(A >> 1);
        R[0x5CA + X] = A;
        Y = R[0x9F];
        R[(byte)(0x6D + X)] = Y;
        A = Read(0x9818 + Y);
        _n = _z = A;
        R[(byte)(0x7D + X)] = A;
        Back();
        return;
    }

    private void CheckForFireSpell_09847()
    {
        A = R[0x76F];
        A &= 0x10;
        if (A != 0) goto L9878;
        A = R[0x784];
        A = (byte)(A << 1);
        A = (byte)(A << 1);
        A = (byte)(A << 1);
        A = (byte)(A << 1);
        A = (byte)(A << 1);
        C = true;
        Sub(0x01);
        T = R[0x774];
        C = A >= T;
        _n = _z = (byte)(A - T);
        if (_z != 0) goto L9878;
        From(0x9860); ElseGoto17FA_097FA(); if (_to != 0x9860) return;
        if (!C) goto L9878;
        A = R[0x29];
        Y = R[0x495];
        Add(Read(0x9817 + Y));
        R[(byte)(0x36 + X)] = A;
        A = 0xD2;
        R[0x5CA] = A;
        A = R[0xEF];
        A |= 0x08;
        R[0xEF] = A;
    L9878:
        X = 0x00;
        A = R[0x777];
        C = A >= 0x04;
        _n = _z = (byte)(A - 0x04);
        if (A < 0x04) goto L9882;
        X++;
        _n = _z = X;
    L9882:
        From(0x9884); At_09888(); if (_to != 0x9884) return;
        X--;
        _n = _z = X;
        if (X >= 0x80) { At_098BF(); return; }
        At_09888(); return;
    }

    private void At_09888()
    {
        R[0x10] = X;
        A = Read(0x9845 + X);
        R[(byte)(0x9D + X)] = A;
        A = R[(byte)(0x8D + X)];
        _n = _z = A;
        if (A == 0) { At_098BF(); return; }
        if (A >= 0x80) goto L9908;
        A = R[0x5CA + X];
        _n = _z = A;
        if (A == 0) goto L98A3;
        R[0x5CA + X]++;
        C = A >= 0xF2;
        _n = _z = (byte)(A - 0xF2);
        if (A == 0xF2) { At_098BD(); return; }
        if (A != 0xF2) { At_098A6(); return; }
    L98A3:
        From(0x98A5); SetSoundEffectToFlame_09901(); if (_to != 0x98A5) return;
        At_098A6(); return;
    L9908:
        From(0x990A); At_098A6(); if (_to != 0x990A) return;
        Y = R[(byte)(0x9D + X)];
        A = R[(byte)(0x8D + X)];
        _n = _z = A;
        From(0x9911); At_7D55E(); if (_to != 0x9911) return;
        A = R[(byte)(0x36 + X)];
        R[0x200 + Y] = A;
        A = R[(byte)(0x5A + X)];
        Sub(R[0x72C]);
        R[0x203 + Y] = A;
        R[(byte)(0x8D + X)]++;
        R[(byte)(0x8D + X)]++;
        _n = _z = R[(byte)(0x8D + X)];
        Back();
        return;
    }

    private void At_098A6()
    {
        A = X;
        C = false;
        Add(0x0D);
        X = A;
        _n = _z = X;
        From(0x98AD); XYMovementsRoutine_7D1CE(); if (_to != 0x98AD) return;
        Y = 0x03;
        _n = _z = Y;
        From(0x98B2); At_7F27D(); if (_to != 0x98B2) return;
        X = R[0x10];
        A = R[0xCB];
        A &= 0xFC;
        if (A == 0) goto L98C0;
        A = 0x00;
        _n = _z = A;
        At_098BD(); return;
    L98C0:
        Y = R[(byte)(0x9D + X)];
        A = R[(byte)(0x36 + X)];
        R[0x200 + Y] = A;
        A = R[(byte)(0x6D + X)];
        C = (A & 1) != 0;
        A = (byte)(A >> 1);
        A = 0x00;
        _c = (A & 1) != 0;
        A = (byte)(A >> 1 | (C ? 0x80 : 0));
        C = _c;
        A = (byte)(A >> 1 | (C ? 0x80 : 0));
        R[0x00] = A;
        A = R[0x12];
        A = (byte)(A << 1);
        A = (byte)(A << 1);
        A = (byte)(A << 1);
        A = (byte)(A << 1);
        C = (A & 0x80) != 0;
        A = (byte)(A << 1);
        A &= 0x80;
        A |= R[0x00];
        A |= 0x01;
        R[0x202 + Y] = A;
        A = 0x84;
        R[0x201 + Y] = A;
        A = R[0x5CA + X];
        if (A == 0) goto L98FB;
        A = 0x32;
        R[0x201 + Y] = A;
        A = R[0x12];
        A &= 0x03;
        A |= R[0x202 + Y];
        A &= 0x7F;
        R[0x202 + Y] = A;
    L98FB:
        A = R[0xCF];
        _n = _z = A;
        R[0x203 + Y] = A;
        Back();
        return;
    }

    private void At_098BD()
    {
        R[(byte)(0x8D + X)] = A;
        At_098BF(); return;
    }

    private void At_098BF()
    {
        Back();
        return;
    }

    private void SetSoundEffectToFlame_09901()
    {
        A = R[0xED];
        A |= 0x40;
        _n = _z = A;
        R[0xED] = A;
        Back();
        return;
    }

    private void At_09925()
    {
        goto L9925;
    L9924:
        Back();
        return;
    L9925:
        Y = R[0xD1];
        _n = _z = Y;
        if (Y == 0) goto L9924;
        A = R[0x728];
        _n = _z = A;
        if (A != 0) goto L9924;
        R[0x5C9] = A;
        A = R[0x014];
        R[0x00] = A;
        X = R[0x5F];
        A = R[0x72A];
        T = Read(0x69C1 + Y);
        C = A >= T;
        _n = _z = (byte)(A - T);
        if (_n >= 0x80) goto L9949;
        if (_z != 0) goto L9955;
        A = R[0x72C];
        C = A >= 0x04;
        if (A >= 0x04) goto L9955;
    L9949:
        X--;
        if (X != 0) goto L9971;
        A = R[0xCC];
        C = false;
        Add(0x20);
        C = A >= 0x90;
        if (A < 0x90) goto L9971;
    L9955:
        A = R[0x72C];
        C = false;
        Add(0x02);
        A = R[0x72A];
        Add(0x00);
        T = Read(0x69C4 + Y);
        C = A >= T;
        _z = (byte)(A - T);
        if (_z != 0) goto L9977;
        X--;
        if (X == 0) goto L9971;
        A = R[0xCC];
        C = true;
        Sub(0x20);
        C = A >= 0x51;
        if (A < 0x51) goto L9977;
    L9971:
        R[0x5C9]++;
        _n = _z = R[0x5C9];
        At_099D4();
        return;
    L9977:
        Y = R[0x00];
        A = Y;
        _n = _z = A;
        if (A == 0) { At_099E5(); return; }
        C = false;
        Add(R[0x721]);
        R[0x721] = A;
        X = 0x01;
        R[0x71F] = X;
        X--;
        A = Y;
        _n = A;
        Push(A);
        if (_n < 0x80) goto L9991;
        X--;
        R[0x71F]++;
    L9991:
        R[0x00] = X;
        Y = R[0x71F];
        _z = (byte)(Y - R[0x720]);
        if (_z == 0) goto L99BD;
        A = R[0x721];
        if (A >= 0x80) goto L99A4;
        if (A < 0x20) goto L99BD;
    L99A4:
        R[0x720] = Y;
        A = R[0x740];
        if (A >= 0x06) goto L99B8;
        C = A >= 0x02;
        _n = _z = (byte)(A - 0x02);
        if (A >= 0x02) goto L99B5;
        From(0x99B4); At_09A30(); if (_to != 0x99B4) return;
    L99B5:
        From(0x99B7); At_09A30(); if (_to != 0x99B7) return;
    L99B8:
        A = 0x00;
        R[0x740] = A;
    L99BD:
        A = Pull();
        C = false;
        Add(R[0x72C]);
        R[0x72C] = A;
        R[0xFD] = A;
        A = R[0x72A];
        Add(R[0x00]);
        R[0x72A] = A;
        A &= 0x01;
        _n = _z = A;
        R[0x746] = A;
        At_099D4(); return;
    }

    private void At_099D4()
    {
        A = R[0x72C];
        C = false;
        Add(0xFF);
        R[0x72D] = A;
        A = R[0x72A];
        Add(0x00);
        _n = _z = A;
        R[0x72B] = A;
        At_099E5(); return;
    }

    private void At_099E5()
    {
        Back();
        return;
    }

    private void At_099E6()
    {
        A = R[0x740];
        _n = _z = A;
        if (A != 0) { At_09A04(); return; }
        A = R[0x721];
        if (A >= 0x80) goto L99F9;
        C = A >= 0x20;
        _n = _z = (byte)(A - 0x20);
        if (A < 0x20) { At_099E5(); return; }
        Sub(0x20);
        goto L99FC;
    L99F9:
        C = false;
        Add(0x20);
    L99FC:
        R[0x721] = A;
        A = 0x00;
        _n = _z = A;
        R[0x3A3] = A;
        At_09A04(); return;
    }

    private void At_09A04()
    {
        R[0x740]--;
        _n = R[0x740];
        if (_n < 0x80) goto L9A18;
        A = 0x08;
        R[0x740] = A;
        A = 0x00;
        X = 0x07;
    L9A12:
        R[0x471 + X] = A;
        X--;
        if (X != 0) goto L9A12;
    L9A18:
        A = R[0x740];
        _n = _z = A;
        From(0x9A1D);
        PullAddrFromTableFollowingThisJSRWithIndexOfAThe_7D385();
        return;
    }

    private void At_09A30()
    {
        A = R[0x720];
        X = 0x01;
        C = (A & 1) != 0;
        A = (byte)(A >> 1);
        if (!C) goto L9A5A;
    L9A38:
        Y = Read(0x0734 + X);
        Y++;
        A = Y;
        A &= 0x0F;
        _z = A;
        Write(0x0734 + X, A);
        if (_z != 0) goto L9A56;
        T = (byte)(Read(0x0732 + X) + 1);
        Write(0x0732 + X, T);
        A = Read(0x0732 + X);
        T = R[0x71B];
        C = A >= T;
        _z = (byte)(A - T);
        if (!C) goto L9A56;
        if (_z == 0) goto L9A56;
        A = 0x00;
        Write(0x0732 + X, A);
    L9A56:
        X--;
        _n = _z = X;
        if (X < 0x80) goto L9A38;
        Back();
        return;
    L9A5A:
        Y = Read(0x0734 + X);
        Y--;
        A = Y;
        A &= 0x0F;
        Write(0x0734 + X, A);
        C = A >= 0x0F;
        if (A != 0x0F) goto L9A73;
        T = (byte)(Read(0x0732 + X) - 1);
        Write(0x0732 + X, T);
        _n = T;
        if (_n < 0x80) goto L9A73;
        A = R[0x71B];
        Write(0x0732 + X, A);
    L9A73:
        X--;
        _n = _z = X;
        if (X < 0x80) goto L9A5A;
        Back();
        return;
    }

    private void At_09A77()
    {
        A = R[0x720];
        C = (A & 1) != 0;
        A = (byte)(A >> 1);
        X = R[0x734];
        A = R[0x732];
        _n = _z = A;
        if (!C) goto L9A89;
        X = R[0x735];
        A = R[0x733];
        _n = _z = A;
    L9A89:
        From(0x9A8B); At_09AA8(); if (_to != 0x9A8B) return;
        A = X;
        Y = A;
        X = 0x00;
    L9A90:
        A = Read(Word(0x0E) + Y);
        R[0x464 + X] = A;
        A = Y;
        C = false;
        Add(0x10);
        Y = A;
        X++;
        C = X >= 0x0D;
        _n = _z = (byte)(X - 0x0D);
        if (X != 0x0D) goto L9A90;
        Back();
        return;
    }

    private void At_09AA8()
    {
        A &= 0x03;
        Y = A;
        A = Read(0x9AA0 + Y);
        R[0x0E] = A;
        A = Read(0x9AA4 + Y);
        _n = _z = A;
        R[0x0F] = A;
        Back();
        return;
    }

    private void At_09AB8()
    {
        A = R[0x720];
        A &= 0x01;
        Y = A;
        A = Read(0x0734 + Y);
        A &= 0x01;
        R[0x05] = A;
        A = Read(0x0732 + Y);
        A &= 0x01;
        X = A;
        A = Read(0x9AB6 + X);
        R[0x71D] = A;
        A = R[0x740];
        A &= 0x01;
        A ^= 0x01;
        C = (A & 1) != 0;
        A = (byte)(A >> 1);
        A = Read(0x0734 + Y);
        _c = (A & 0x80) != 0;
        A = (byte)(A << 1 | (C ? 1 : 0));
        C = _c;
        Add(0x80);
        R[0x71E] = A;
        Y = R[0x3A3];
        R[0x00] = Y;
        A = R[0x71E];
        R[0x3A5 + Y] = A;
        A = R[0x71D];
        R[0x3A4 + Y] = A;
        A = 0x9A;
        R[0x3A6 + Y] = A;
        A = 0x00;
        R[0x04] = A;
        X = A;
        _n = _z = X;
        From(0x9AFF); At_7FED0(); if (_to != 0x9AFF) return;
        Y = R[0x00];
        Y++;
        Y++;
        Y++;
        A = 0xFF;
        R[0x3A4 + Y] = A;
        R[0x3A3] = Y;
        A = 0x02;
        _n = _z = A;
        R[0x725] = A;
        Back();
        return;
    }

    private void At_09B13()
    {
        A = 0x01;
        _n = _z = A;
        R[0x7AE] = A;
        Back();
        return;
    }

    private void At_09B19()
    {
        A = R[0x72C];
        A &= 0x0F;
        R[0x01] = A;
        C = A >= 0x08;
        if (A >= 0x08) goto L9B2C;
        A = 0x98;
        C = true;
        Sub(R[0x01]);
        goto L9B30;
    L9B2C:
        A = 0xA8;
        Sub(R[0x01]);
    L9B30:
        R[0x01] = A;
        Y = 0x07;
    L9B34:
        A = Read(0x0785 + Y);
        if (A == 0) goto L9B56;
        A = Y;
        A = (byte)(A << 1);
        A = (byte)(A << 1);
        Push(A);
        X = A;
        A = 0xB7;
        R[0x204 + X] = A;
        A = Y;
        C = (A & 0x80) != 0;
        A = (byte)(A << 1);
        AddOnly(0x8C);
        R[0x205 + X] = A;
        A = 0x01;
        R[0x206 + X] = A;
        A = Pull();
        C = (A & 0x80) != 0;
        A = (byte)(A << 1);
        Add(R[0x01]);
        R[0x207 + X] = A;
    L9B56:
        Y--;
        _n = _z = Y;
        if (Y < 0x80) goto L9B34;
        Back();
        return;
    }

    private void At_09D54()
    {
        Y = 0x50;
    L9D56:
        Y--;
        if (Y != 0) goto L9D56;
    L9D59:
        T = Screen.AfterCounters();
        V = (T & 0x40) != 0;
        if (!V) goto L9D59;
        A = R[0xFF];
        A |= R[0x746];
        R[0xFF] = A;
        X = R[0xFD];
        Y = 0x10;
    L9D69:
        Y--;
        if (Y != 0) goto L9D69;
        Write(0x2000, A);
        Write(0x2005, X);
        Write(0x2005, Y);
        A = R[0x524];
        _n = _z = A;
        From(0x9D7A);
        PullAddrFromTableFollowingThisJSRWithIndexOfAThe_7D385();
        return;
    }

    private void At_09D91()
    {
        A = R[0x524];
        _n = _z = A;
        if (A != 0) goto L9DCD;
        A = R[0x744];
        A &= 0x10;
        R[0x00] = A;
        A = R[0xF7];
        A &= 0x10;
        _n = _z = A;
        if (A == 0) { At_09DCC(); return; }
        C = A >= R[0x00];
        _n = _z = (byte)(A - R[0x00]);
        if (A == R[0x00]) { At_09DCC(); return; }
        R[0x524]++;
        Y = 0x00;
    L9DAC:;
        Y--;
        _n = _z = Y;
        if (Y != 0) goto L9DAC;
        At_09DB0(); return;
    L9DCD:
        From(0x9DCF); At_09DB0(); if (_to != 0x9DCF) return;
        A = R[0x524];
        C = A >= 0x05;
        if (A < 0x05) goto L9DDE;
        C = A >= 0x07;
        _n = _z = (byte)(A - 0x07);
        if (A >= 0x07) goto L9DDE;
        From(0x9DDD); At_09B19(); if (_to != 0x9DDD) return;
    L9DDE:
        A = R[0x524];
        _n = _z = A;
        From(0x9DE3);
        PullAddrFromTableFollowingThisJSRWithIndexOfAThe_7D385();
        return;
    }

    private void At_09DB0()
    {
    L9DB0:
        T = Screen.AfterCounters();
        V = (T & 0x40) != 0;
        if (!V) goto L9DB0;
        A = R[0xFF];
        A |= R[0x746];
        R[0xFF] = A;
        X = R[0xFD];
        Y = 0x10;
    L9DC0:
        Y--;
        _n = _z = Y;
        if (Y != 0) goto L9DC0;
        Write(0x2000, A);
        Write(0x2005, X);
        Write(0x2005, Y);
        At_09DCC(); return;
    }

    private void At_09DCC()
    {
        Back();
        return;
    }

    private void At_09DF6()
    {
        A = R[0x744];
        A &= 0x0C;
        R[0x01] = A;
        A = 0x0C;
        R[0x00] = A;
        A = R[0xF7];
        A &= 0x0C;
        _n = R[0x00];
        _z = (byte)(R[0x00] & A);
        V = (R[0x00] & 0x40) != 0;
        if (_z == 0) goto L9E1D;
        if (A != R[0x01]) goto L9E16;
        R[0x487]--;
        _n = _z = R[0x487];
        if (R[0x487] != 0) goto L9E1D;
        Y = 0x07;
        _n = _z = Y;
        if (Y != 0) goto L9E18;
    L9E16:
        Y = 0x10;
        _n = _z = Y;
    L9E18:
        R[0x487] = Y;
        C = true;
        Back();
        return;
    L9E1D:
        C = false;
        Back();
        return;
    }

    private void At_09E7A()
    {
        From(0x9E7C); At_09DF6(); if (_to != 0x9E7C) return;
        if (C) goto L9E82;
        goto L9F3D;
    L9E82:
        A &= 0x08;
        Y = R[0x74E];
        Y++;
        _z = (byte)(R[0x00] & A);
        V = (R[0x00] & 0x40) != 0;
        if (_z == 0) goto L9E92;
        Y--;
        Y--;
        if (Y < 0x80) goto L9E92;
        Y = 0x03;
    L9E92:;
        if (Y < 0x04) goto L9E98;
        Y = 0x00;
    L9E98:
        R[0x74E] = Y;
        C = Y >= 0x03;
        _n = _z = (byte)(Y - 0x03);
        if (Y == 0x03) goto L9EBA;
        A = Y;
        A = (byte)(A << 1);
        A = (byte)(A << 1);
        C = (A & 0x80) != 0;
        A = (byte)(A << 1);
        AddOnly(Read(0x0777 + Y));
        X = A;
        A = R[0x776];
        C = true;
        Sub(Read(0x9670 + X));
        A = R[0x775];
        Sub(Read(0x9658 + X));
        A = R[0xF7];
        _n = _z = A;
        if (!C) goto L9E82;
        if (C) goto L9ECA;
    L9EBA:
        From(0x9EBC); At_0A0CE(); if (_to != 0x9EBC) return;
        A = R[0x02];
        A |= R[0x03];
        A |= R[0x04];
        if (A != 0) goto L9ECA;
        A = R[0xF7];
        goto L9E82;
    L9ECA:
        A = 0x10;
        R[0xEF] = A;
        Y = 0x00;
        X = 0x00;
    L9ED2:
        A = Read(0x9E1F + X);
        R[0x302 + Y] = A;
        X++;
        A = X;
        A &= 0x03;
        X = A;
        Y++;
        if (Y < 0x10) goto L9ED2;
        A = R[0x72C];
        C = false;
        Add(0xA8);
        A &= 0xF0;
        R[0x01] = A;
        A = R[0x72A];
        AddOnly(0x00);
        A &= 0x01;
        A = (byte)(A << 1);
        C = (A & 0x80) != 0;
        A = (byte)(A << 1);
        AddOnly(0x21);
        R[0x302] = A;
        R[0x306] = A;
        R[0x30A] = A;
        R[0x30E] = A;
        A = R[0x01];
        A = (byte)(A >> 1);
        A = (byte)(A >> 1);
        C = (A & 1) != 0;
        A = (byte)(A >> 1);
        AddOnly(0x00);
        R[0x303] = A;
        C = false;
        AddOnly(0x60);
        R[0x307] = A;
        C = false;
        AddOnly(0xA0);
        R[0x30B] = A;
        R[0x30A]++;
        C = false;
        AddOnly(0xA0);
        R[0x30F] = A;
        R[0x30E]++;
        A = 0xFF;
        R[0x312] = A;
        Y = R[0x74E];
        Y++;
        if (Y != 0x04) goto L9F34;
        Y = 0x00;
    L9F34:
        A = Y;
        A = (byte)(A << 1);
        C = (A & 0x80) != 0;
        A = (byte)(A << 1);
        Y = A;
        A = 0xFB;
        R[0x305 + Y] = A;
    L9F3D:
        A = R[0xF7];
        A &= 0x10;
        T = R[0x744];
        _n = T;
        _z = (byte)(T & A);
        V = (T & 0x40) != 0;
        if (_z != 0) goto L9FBC;
        A &= 0x10;
        _n = _z = A;
        if (A == 0) goto L9FBC;
        X = R[0x74E];
        C = X >= 0x03;
        _n = _z = (byte)(X - 0x03);
        if (X == 0x03) goto L9FBD;
        A = 0x10;
        R[0xEB] = A;
        X--;
        _n = _z = X;
        if (X >= 0x80) goto L9F5B;
        From(0x9F5A); LCB18FillHpOrMpToFullProvideXRegisterMaybe_7CB18(); if (_to != 0x9F5A) return;
    L9F5B:
        X++;
        A = X;
        A = (byte)(A << 1);
        A = (byte)(A << 1);
        C = (A & 0x80) != 0;
        A = (byte)(A << 1);
        AddOnly(Read(0x0777 + X));
        Y = A;
        A = R[0x776];
        C = true;
        Sub(Read(0x9670 + Y));
        R[0x776] = A;
        A = R[0x775];
        Sub(Read(0x9658 + Y));
        R[0x775] = A;
        X = R[0x74E];
        A = Read(0x0777 + X);
        C = A >= 0x08;
        if (A >= 0x08) goto L9FC3;
        X = R[0x74E];
        T = (byte)(Read(0x0777 + X) + 1);
        Write(0x0777 + X, T);
    L9F87:
        A = 0x01;
        _n = _z = A;
        R[0x02] = A;
        R[0x03] = A;
        R[0x04] = A;
        From(0x9F91); At_0A08B(); if (_to != 0x9F91) return;
        X = 0x02;
    L9F94:
        A = X;
        A = (byte)(A << 1);
        Y = A;
        A = Read(0x9D4E + Y);
        R[0x00] = A;
        A = Read(0x9D4F + Y);
        R[0x01] = A;
        A = Read(0x0777 + X);
        R[0x02] = A;
        Y = 0x07;
    L9FA8:
        A = 0xF4;
        C = Y >= R[0x02];
        if (Y >= R[0x02]) goto L9FB1;
        A = Read(0x9E23 + X);
    L9FB1:
        Write(Word(0x00) + Y, A);
        Y--;
        if (Y < 0x80) goto L9FA8;
        X--;
        if (X < 0x80) goto L9F94;
    L9FB9:
        R[0x524]++;
        _n = _z = R[0x524];
    L9FBC:
        Back();
        return;
    L9FBD:
        From(0x9FBF); At_0A088(); if (_to != 0x9FBF) return;
        goto L9FB9;
    L9FC3:
        R[0x700]++;
        _n = R[0x700];
        if (_n < 0x80) goto L9F87;
        R[0x700]--;
        goto L9F87;
    }

    private void At_09FCE()
    {
        X = 0x02;
        _n = _z = X;
        At_09FD0(); return;
    }

    private void At_09FD0() => Round_09FD0(0);
    private void At_0A000() => Round_09FD0(1);
    private void At_0A012() => Round_09FD0(2);
    private void Round_09FD0(int at)
    {
        switch (at)
        {
            case 0: goto L9FD0;
            case 1: goto LA000;
            case 2: goto LA012;
        }
        return;
    L9FD0:
        A = X;
        A = (byte)(A << 1);
        Y = A;
        A = Read(0x9E26 + Y);
        R[0x00] = A;
        A = Read(0x9E27 + Y);
        R[0x01] = A;
        A = Read(0x9E2C + Y);
        R[0x02] = A;
        A = Read(0x9E2D + Y);
        R[0x03] = A;
        A = X;
        Push(A);
        A = (byte)(A << 1);
        A = (byte)(A << 1);
        C = (A & 0x80) != 0;
        A = (byte)(A << 1);
        AddOnly(Read(0x0777 + X));
        Push(A);
        Y = A;
        A = R[0x776];
        C = true;
        Sub(Read(0x9670 + Y));
        A = R[0x775];
        Sub(Read(0x9658 + Y));
        if (!C) goto LA012;
    LA000:
        R[0x74E] = X;
        Y = 0x0D;
    LA005:
        A = Read(0x9D32 + Y);
        Write(Word(0x00) + Y, A);
        A = Read(0x9D40 + Y);
        Write(Word(0x02) + Y, A);
        Y--;
        if (Y < 0x80) goto LA005;
    LA012:
        A = Pull();
        X = A;
        Y = 0x01;
        A = Read(0x9E61 + X);
        Write(Word(0x00) + Y, A);
        Y++;
        A = Read(0x9E49 + X);
        Write(Word(0x00) + Y, A);
        Y++;
        A = Read(0x9E31 + X);
        Write(Word(0x00) + Y, A);
        A = Pull();
        X = A;
        X--;
        if (X < 0x80) goto L9FD0;
        X = 0x02;
    LA02E:
        A = X;
        A = (byte)(A << 1);
        Y = A;
        A = Read(0x9D4E + Y);
        R[0x00] = A;
        A = Read(0x9D4F + Y);
        R[0x01] = A;
        A = Read(0x0777 + X);
        R[0x02] = A;
        Y = 0x07;
    LA042:
        A = 0xF4;
        C = Y >= R[0x02];
        if (Y >= R[0x02]) goto LA04B;
        A = Read(0x9E23 + X);
    LA04B:
        Write(Word(0x00) + Y, A);
        Y--;
        if (Y < 0x80) goto LA042;
        X--;
        if (X < 0x80) goto LA02E;
        R[0x524]++;
        _n = _z = R[0x524];
        Back();
        return;
    }

    private void UpdateNextLevelExp_0A057()
    {
        A = 0xFF;
        R[0x770] = A;
        R[0x771] = A;
        X = 0x02;
        _n = _z = X;
        At_0A061(); return;
    }

    private void At_0A061() => Round_0A061(0);
    private void At_0A07E() => Round_0A061(1);
    private void At_0A084() => Round_0A061(2);
    private void Round_0A061(int at)
    {
        switch (at)
        {
            case 0: goto LA061;
            case 1: goto LA07E;
            case 2: goto LA084;
        }
        return;
    LA061:
        A = X;
        A = (byte)(A << 1);
        A = (byte)(A << 1);
        C = (A & 0x80) != 0;
        A = (byte)(A << 1);
        AddOnly(Read(0x0777 + X));
        Y = A;
        A = Read(0x9670 + Y);
        C = true;
        Sub(R[0x771]);
        A = Read(0x9658 + Y);
        Sub(R[0x770]);
        if (C) goto LA084;
        A = Read(0x9658 + Y);
        R[0x770] = A;
    LA07E:
        A = Read(0x9670 + Y);
        R[0x771] = A;
    LA084:
        X--;
        _n = _z = X;
        if (X < 0x80) goto LA061;
        Back();
        return;
    }

    private void At_0A088()
    {
        From(0xA08A); At_0A0CE(); if (_to != 0xA08A) return;
        At_0A08B(); return;
    }

    private void At_0A08B()
    {
        A = R[0x02];
        A |= R[0x03];
        A |= R[0x04];
        if (A != 0) goto LA099;
        R[0x02]++;
        R[0x03]++;
        R[0x04]++;
    LA099:
        A = 0xFF;
        R[0x770] = A;
        R[0x771] = A;
        X = 0x02;
    LA0A3:
        A = R[(byte)(0x02 + X)];
        if (A == 0) goto LA0CA;
        A = X;
        A = (byte)(A << 1);
        A = (byte)(A << 1);
        C = (A & 0x80) != 0;
        A = (byte)(A << 1);
        AddOnly(Read(0x0777 + X));
        Y = A;
        A = Read(0x9670 + Y);
        C = true;
        Sub(R[0x771]);
        A = Read(0x9658 + Y);
        Sub(R[0x770]);
        if (C) goto LA0CA;
        A = Read(0x9658 + Y);
        R[0x770] = A;
        A = Read(0x9670 + Y);
        R[0x771] = A;
    LA0CA:
        X--;
        _n = _z = X;
        if (X < 0x80) goto LA0A3;
        Back();
        return;
    }

    private void At_0A0CE()
    {
        X = 0x02;
    LA0D0:
        A = 0x00;
        R[(byte)(0x02 + X)] = A;
        A = X;
        A = (byte)(A << 1);
        A = (byte)(A << 1);
        C = (A & 0x80) != 0;
        A = (byte)(A << 1);
        AddOnly(Read(0x0777 + X));
        Y = A;
        A = R[0x771];
        C = true;
        Sub(Read(0x9670 + Y));
        A = R[0x770];
        Sub(Read(0x9658 + Y));
        if (C) goto LA0ED;
        R[(byte)(0x02 + X)]++;
    LA0ED:
        X--;
        _n = _z = X;
        if (X < 0x80) goto LA0D0;
        At_0A0F0(); return;
    }

    private void At_0A0F0()
    {
        Back();
        return;
    }

    private void At_0A0F1()
    {
        R[0x487]--;
        A = R[0x7FB];
        C = A >= 0x10;
        _n = _z = (byte)(A - 0x10);
        if (A == 0x10) goto LA0FE;
        At_0A325();
        return;
    LA0FE:
        A = R[0x301];
        _n = _z = A;
        if (A != 0) { At_0A0F0(); return; }
        A = R[0x525];
        C = A >= 0x03;
        if (A == 0x03) goto LA140;
        Push(A);
        Y = R[0x74E];
        A = Read(0xA688 + Y);
        _n = _z = A;
        R[0x525] = A;
        From(0xA116); PausePaneLOADFROMROMTORAMFORMENUTEXTLEVELUP_0A647(); if (_to != 0xA116) return;
        A = R[0x487];
        A &= 0x0F;
        C = A >= 0x08;
        _n = _z = (byte)(A - 0x08);
        if (A < 0x08) goto LA130;
        Y = 0x07;
        A = R[0x74E];
        C = (A & 1) != 0;
        A = (byte)(A >> 1);
        A = 0xF4;
        if (C) goto LA138;
    LA12A:
        R[0x543 + Y] = A;
        Y--;
        _n = _z = Y;
        if (Y < 0x80) goto LA12A;
    LA130:
        From(0xA132); PartOfBank0PausePaneLOADFROMROMTORAMFORMENUTEXTS_0A35F(); if (_to != 0xA132) return;
        A = Pull();
        _n = _z = A;
        R[0x525] = A;
    LA137:
        Back();
        return;
    LA138:
        R[0x551 + Y] = A;
        Y--;
        _n = _z = Y;
        if (Y < 0x80) goto LA138;
        if (Y >= 0x80) goto LA130;
    LA140:
        A = R[0x487];
        _n = _z = A;
        if (A != 0) goto LA137;
        At_0A325();
        return;
    }

    private void At_0A148()
    {
        A = 0x00;
        R[0x74A] = A;
        R[0x362] = A;
        A = R[0x793];
        C = false;
        AddOnly(0xD0);
        Write(0x7881, A);
        A = R[0x794];
        C = false;
        AddOnly(0xD0);
        Write(0x788F, A);
        A = R[0x700];
        C = false;
        AddOnly(0xCF);
        Write(0x7803, A);
        A = R[0x778];
        C = false;
        Add(0x37);
        Y = A;
        X = 0x62;
    LA174:
        A = Y;
        Push(A);
        A = 0x00;
        R[0x00] = A;
        A = Read(0x8D7B + Y);
        C = (A & 1) != 0;
        A = (byte)(A >> 1);
        _n = _z = A;
        From(0xA180); ExperienceConvertionAndDisplayRoutine_0A5A4(); if (_to != 0xA180) return;
        Write(0x781A + X, A);
        A = Y;
        Write(0x7819 + X, A);
        A = R[0x00];
        Write(0x7818 + X, A);
        A = Pull();
        C = true;
        SubOnly(0x08);
        Y = A;
        A = X;
        C = true;
        Sub(0x0E);
        X = A;
        _n = _z = X;
        if (X < 0x80) goto LA174;
        At_0A199(); return;
    }

    private void At_0A199()
    {
        At_0A267();
        return;
    }

    private void ManualSaveGameRoutineUPANDA_0A19C()
    {
        From(0xA19E); At_0A256(); if (_to != 0xA19E) return;
        A = R[0xF8];
        C = A >= 0x88;
        _n = _z = (byte)(A - 0x88);
        if (A != 0x88) { At_0A1DC(); return; }
        At_0A1A5(); return;
    }

    private void At_0A1A5()
    {
        From(0xA1A7); RemoveAllSprites_7D24C(); if (_to != 0xA1A7) return;
        From(0xA1AA); MuteMusicWhenLoadingBetweenAreas_7D03D(); if (_to != 0xA1AA) return;
        A = 0x02;
        R[0x76C] = A;
        R[0x76D] = A;
        A = 0x05;
        R[0x736] = A;
        A = 0x00;
        R[0x74C] = A;
        R[0x524] = A;
        R[0x525] = A;
        R[0x488] = A;
        R[0x759] = A;
        R[0x775] = A;
        R[0x776] = A;
        A = 0x06;
        R[0x768] = A;
        X = 0x01;
        _n = _z = X;
    LA1D6:
        From(0xA1D8); LCB18FillHpOrMpToFullProvideXRegisterMaybe_7CB18(); if (_to != 0xA1D8) return;
        X--;
        _n = _z = X;
        if (X < 0x80) goto LA1D6;
        At_0A1DC(); return;
    }

    private void At_0A1DC()
    {
        Back();
        return;
    }

    private void PausePanePointer5Table1DE4_0A1DD()
    {
        A = R[0xF8];
        C = A >= 0x88;
        _n = _z = (byte)(A - 0x88);
        if (A == 0x88) { At_0A1A5(); return; }
        Y = 0x07;
        A = 0x00;
    LA1E7:
        A |= Read(0x077B + Y);
        Y--;
        if (Y < 0x80) goto LA1E7;
        C = A >= 0x00;
        _n = _z = (byte)(A - 0x00);
        if (A == 0x00) { At_0A256(); return; }
        From(0xA1F3); At_09DF6(); if (_to != 0xA1F3) return;
        if (!C) { At_0A256(); return; }
        A &= 0x08;
        Y = R[0x749];
    LA1FB:
        Y++;
        _z = (byte)(R[0x00] & A);
        if (_z == 0) goto LA206;
        Y--;
        Y--;
        if (Y < 0x80) goto LA206;
        Y = 0x07;
    LA206:;
        if (Y < 0x08) goto LA20C;
        Y = 0x00;
    LA20C:
        X = Read(0x077B + Y);
        if (X == 0) goto LA1FB;
        R[0x749] = Y;
        A = 0x10;
        R[0xEF] = A;
        A = R[0x72C];
        C = false;
        Add(0x78);
        A &= 0xF0;
        R[0x01] = A;
        A = R[0x72A];
        AddOnly(0x00);
        A &= 0x01;
        A = (byte)(A << 1);
        C = (A & 0x80) != 0;
        A = (byte)(A << 1);
        AddOnly(0x20);
        R[0x302] = A;
        A = R[0x01];
        A = (byte)(A >> 1);
        A = (byte)(A >> 1);
        C = (A & 1) != 0;
        A = (byte)(A >> 1);
        Add(0xE1);
        R[0x303] = A;
        A = 0x8F;
        R[0x304] = A;
        Y = 0x0E;
        A = 0xF4;
    LA243:
        R[0x305 + Y] = A;
        Y--;
        if (Y < 0x80) goto LA243;
        R[0x314] = Y;
        A = R[0x749];
        C = (A & 0x80) != 0;
        A = (byte)(A << 1);
        Y = A;
        A = 0xFA;
        _n = _z = A;
        R[0x305 + Y] = A;
        At_0A256(); return;
    }

    private void At_0A256()
    {
        A = R[0x744];
        A &= 0x10;
        R[0x00] = A;
        A = R[0xF7];
        A &= 0x10;
        _n = _z = A;
        if (A == 0) { At_0A26A(); return; }
        C = A >= R[0x00];
        _n = _z = (byte)(A - R[0x00]);
        if (A == R[0x00]) { At_0A26A(); return; }
        At_0A267(); return;
    }

    private void At_0A267()
    {
        R[0x524]++;
        _n = _z = R[0x524];
        At_0A26A(); return;
    }

    private void At_0A26A()
    {
        Back();
        return;
    }

    private void At_0A26B()
    {
        A = R[0x72C];
        C = false;
        Add(0x78);
        X = A;
        A = R[0x72A];
        Add(0x00);
        _n = _z = A;
        From(0xA279); At_09AA8(); if (_to != 0xA279) return;
        A = X;
        A &= 0xE0;
        A = (byte)(A >> 1);
        A = (byte)(A >> 1);
        A = (byte)(A >> 1);
        C = (A & 1) != 0;
        A = (byte)(A >> 1);
        Y = A;
        X = 0x00;
        A = 0x04;
        R[0x00] = A;
    LA288:
        A = 0x00;
        R[0x01] = A;
    LA28C:
        A = 0x0C;
        _n = _z = A;
        R[0x02] = A;
    LA290:
        From(0xA292); At_0A2D4(); if (_to != 0xA292) return;
        A = Y;
        C = false;
        Add(0x10);
        Y = A;
        A = (byte)(A << 1);
        A = (byte)(A << 1);
        A = (byte)(A << 1);
        C = (A & 0x80) != 0;
        A = (byte)(A << 1);
        if (C) goto LA2A2;
        X++;
        X++;
        X++;
        X++;
    LA2A2:
        R[0x02]--;
        _n = _z = R[0x02];
        if (R[0x02] != 0) goto LA290;
        A = Y;
        C = true;
        SubOnly(0xBF);
        Y = A;
        A &= 0x0F;
        if (A != 0) goto LA2BF;
        A = R[0x0E];
        C = false;
        Add(0xD0);
        R[0x0E] = A;
        if (!C) goto LA2BA;
        R[0x0F]++;
    LA2BA:
        A = Y;
        C = true;
        SubOnly(0x10);
        Y = A;
    LA2BF:
        A = X;
        C = true;
        Sub(0x18);
        X = A;
        A = R[0x01];
        A ^= 0x80;
        _z = A;
        R[0x01] = A;
        if (_z != 0) goto LA28C;
        X++;
        R[0x00]--;
        _n = _z = R[0x00];
        if (R[0x00] != 0) goto LA288;
        At_0A267();
        return;
    }

    private void At_0A2D4()
    {
        A = Y;
        A = (byte)(A << 1);
        A = (byte)(A << 1);
        A = (byte)(A << 1);
        C = (A & 0x80) != 0;
        A = (byte)(A << 1);
        A = Read(Word(0x0E) + Y);
        A &= 0xC0;
        if (C) goto LA2EB;
        C = (A & 0x80) != 0;
        A = (byte)(A << 1);
        _c = (A & 0x80) != 0;
        A = (byte)(A << 1 | (C ? 1 : 0));
        C = _c;
        _c = (A & 0x80) != 0;
        A = (byte)(A << 1 | (C ? 1 : 0));
        C = _c;
        _n = R[0x01];
        _z = (byte)(R[0x01] & A);
        V = (R[0x01] & 0x40) != 0;
        if (_n < 0x80) goto LA2F4;
        A = (byte)(A << 1);
        C = (A & 0x80) != 0;
        A = (byte)(A << 1);
        goto LA2F1;
    LA2EB:
        _n = R[0x01];
        V = (R[0x01] & 0x40) != 0;
        if (_n >= 0x80) goto LA2F1;
        A = (byte)(A >> 1);
        C = (A & 1) != 0;
        A = (byte)(A >> 1);
    LA2F1:
        A |= R[0x526 + X];
        _n = _z = A;
    LA2F4:
        R[0x526 + X] = A;
        Back();
        return;
    }

    private void At_0A2F8()
    {
        From(0xA2FA); PausePaneLOADFROMROMTORAMFORMENUTEXTLEVELUP_0A647(); if (_to != 0xA2FA) return;
        At_0A301();
        return;
    }

    private void InvolvesPausePaneDecidingWhatToDrawBasedOnWhatSp_0A2FE()
    {
        From(0xA300); InvolvesPausePaneDecidingWhatToDrawBasedOnWhatSp_0A5E3(); if (_to != 0xA300) return;
        At_0A301(); return;
    }

    private void At_0A301()
    {
        From(0xA303); PartOfBank0PausePaneLOADFROMROMTORAMFORMENUTEXTS_0A35F(); if (_to != 0xA303) return;
        R[0x525]++;
        A = R[0x525];
        C = A >= 0x0A;
        _n = _z = (byte)(A - 0x0A);
        if (A >= 0x0A) { At_0A325(); return; }
        Back();
        return;
    }

    private void At_0A30F()
    {
        A = 0x01;
        _n = _z = A;
        R[0xEA] = A;
        if (_z != 0) { At_0A325(); return; }
        At_0A315(); return;
    }

    private void At_0A315()
    {
        A = 0x88;
        _n = _z = A;
        R[0x566] = A;
        if (_z != 0) { At_0A325(); return; }
        At_0A31C(); return;
    }

    private void At_0A31C()
    {
        A = 0xC0;
        R[0x74F] = A;
        A = 0x08;
        _n = _z = A;
        R[0xEE] = A;
        At_0A325(); return;
    }

    private void At_0A325()
    {
        R[0x524]++;
        _n = _z = R[0x524];
        Back();
        return;
    }

    private void At_0A329()
    {
        R[0x566]--;
        A = R[0x566];
        C = A >= 0xFF;
        _n = _z = (byte)(A - 0xFF);
        if (A == 0xFF) { At_0A325(); return; }
        Back();
        return;
    }

    private void At_0A334()
    {
        A = 0x00;
        _n = _z = A;
        R[0xEA] = A;
        At_0A338(); return;
    }

    private void At_0A338()
    {
        A = 0x00;
        _n = _z = A;
        R[0x74C] = A;
        R[0x525] = A;
        R[0x524] = A;
        R[0x567] = A;
        Back();
        return;
    }

    private void PausePaneLOADFROMROMTORAMFORMENUTEXTSPELL_0A347()
    {
        Y = 0x00;
    LA349:
        A = Read(0x9C1A + Y);
        Write(0x7800 + Y, A);
        Y++;
        if (Y != 0) goto LA349;
    LA352:
        A = Read(0x9D1A + Y);
        Write(0x7900 + Y, A);
        Y++;
        C = Y >= 0x18;
        _n = _z = (byte)(Y - 0x18);
        if (Y == 0x18) { At_0A31C(); return; }
        if (Y != 0x18) goto LA352;
        PartOfBank0PausePaneLOADFROMROMTORAMFORMENUTEXTS_0A35F(); return;
    }

    private void PartOfBank0PausePaneLOADFROMROMTORAMFORMENUTEXTS_0A35F()
    {
        From(0xA361); At_0A546(); if (_to != 0xA361) return;
    LA362:
        From(0xA364); At_0A3B3(); if (_to != 0xA364) return;
        A &= 0xFE;
        A = (byte)(A << 1);
        C = (A & 0x80) != 0;
        A = (byte)(A << 1);
        Add(0xC8);
        _n = _z = A;
        From(0xA36D); At_0A558(); if (_to != 0xA36D) return;
        A = 0x0F;
        _n = _z = A;
        R[0x05] = A;
        From(0xA374); At_0A56B(); if (_to != 0xA374) return;
        if (_z == 0) goto LA383;
        A = R[0x04];
        if (A != 0) goto LA391;
        A = 0x3F;
        R[0x05] = A;
        A = 0xF3;
        if (A != 0) goto LA38F;
    LA383:
        A = R[0x04];
        if (A != 0x03) goto LA391;
        A = 0xCF;
        R[0x05] = A;
        A = 0xFC;
    LA38F:
        R[0x06] = A;
    LA391:
        A = R[0x02];
        C = (A & 1) != 0;
        A = (byte)(A >> 1);
        A = R[0x05];
        if (C) goto LA39A;
        A = R[0x06];
    LA39A:
        A &= R[0x526 + X];
        _n = _z = A;
        R[0x526 + X] = A;
        From(0xA3A2); At_0A589(); if (_to != 0xA3A2) return;
        if (!C) goto LA362;
        At_0A3A5(); return;
    }

    private void At_0A3A5()
    {
        A = 0xFF;
        R[0x363 + Y] = A;
        R[0x362] = Y;
        A = 0x01;
        _n = _z = A;
        R[0x725] = A;
        Back();
        return;
    }

    private void At_0A3B3()
    {
        A = R[0x01];
        C = false;
        Add(0x78);
        _n = _z = A;
        Push(Flags);
        A = (byte)(A >> 1);
        A = (byte)(A >> 1);
        A = (byte)(A >> 1);
        A = (byte)(A >> 1);
        A = (byte)(A >> 1);
        R[0x03] = A;
        Flags = Pull();
        A = R[0x00];
        AddOnly(0x00);
        A &= 0x01;
        A = (byte)(A << 1);
        C = (A & 0x80) != 0;
        A = (byte)(A << 1);
        AddOnly(0x23);
        R[0x363 + Y] = A;
        A = R[0x525];
        C = false;
        Add(0x01);
        _n = _z = A;
        R[0x02] = A;
        Back();
        return;
    }

    private void At_0A3D7()
    {
        R[0x525]--;
        _n = _z = R[0x525];
        if (R[0x525] < 0x80) goto LA3DF;
        At_0A267();
        return;
    LA3DF:
        A = R[0x72C];
        C = false;
        Add(0x78);
        X = A;
        A = R[0x72A];
        Add(0x00);
        _n = _z = A;
        From(0xA3ED); At_09AA8(); if (_to != 0xA3ED) return;
        A = X;
        A = (byte)(A >> 1);
        A = (byte)(A >> 1);
        A = (byte)(A >> 1);
        A = (byte)(A >> 1);
        Y = A;
        A = R[0x525];
        A = (byte)(A << 1);
        A = (byte)(A << 1);
        A = (byte)(A << 1);
        C = (A & 0x80) != 0;
        A = (byte)(A << 1);
        Add(0x10);
        _n = _z = A;
        From(0xA3FF); At_0A57E(); if (_to != 0xA3FF) return;
        X = 0x00;
    LA402:
        A = Read(Word(0x0E) + Y);
        R[0x55A + X] = A;
        Y++;
        A = Y;
        A &= 0x0F;
        if (A != 0) goto LA418;
        A = 0xD0;
        _n = _z = A;
        C = false;
        From(0xA412); At_0A57E(); if (_to != 0xA412) return;
        A = Y;
        C = true;
        Sub(0x10);
        Y = A;
    LA418:
        X++;
        if (X < 0x07) goto LA402;
        A = 0x00;
        R[0x00] = A;
        R[0x01] = A;
    LA423:
        X = R[0x00];
        A = R[0x55A + X];
        A &= 0xC0;
        C = (A & 0x80) != 0;
        A = (byte)(A << 1);
        _c = (A & 0x80) != 0;
        A = (byte)(A << 1 | (C ? 1 : 0));
        C = _c;
        A = (byte)(A << 1 | (C ? 1 : 0));
        C = (A & 0x80) != 0;
        A = (byte)(A << 1);
        Y = A;
        _n = _z = Y;
        From(0xA431); At_7DFDB(); if (_to != 0xA431) return;
        A = R[0x55A + X];
        A = (byte)(A << 1);
        C = (A & 0x80) != 0;
        A = (byte)(A << 1);
        Y = A;
        X = R[0x01];
        _n = _z = X;
        From(0xA43C); At_7C24F(); if (_to != 0xA43C) return;
        Y++;
        _n = _z = Y;
        From(0xA440); At_7C24F(); if (_to != 0xA440) return;
        R[0x01] = X;
        R[0x00]++;
        C = X >= 0x0E;
        _n = _z = (byte)(X - 0x0E);
        if (X < 0x0E) goto LA423;
        From(0xA44B); At_0A546(); if (_to != 0xA44B) return;
    LA44C:
        From(0xA44E); At_0A3B3(); if (_to != 0xA44E) return;
        A = (byte)(A >> 1);
        C = false;
        AddOnly(0x01);
        A = (byte)(A << 1);
        A = (byte)(A << 1);
        C = (A & 0x80) != 0;
        A = (byte)(A << 1);
        Add(0xC0);
        _n = _z = A;
        From(0xA45A); At_0A558(); if (_to != 0xA45A) return;
        From(0xA45D); At_0A56B(); if (_to != 0xA45D) return;
        A = 0xF0;
        R[0x06] = A;
        A = R[0x72C];
        C = false;
        Add(0x78);
        A &= 0xF0;
        R[0x07] = A;
        A &= 0xE0;
        if (A == R[0x07]) goto LA47A;
        A = R[0x04];
        if (A != 0) goto LA484;
        A = 0xF3;
        if (A != 0) goto LA482;
    LA47A:
        A = R[0x04];
        if (A != 0x03) goto LA484;
        A = 0xFC;
    LA482:
        R[0x06] = A;
    LA484:
        C = X >= 0x04;
        if (X < 0x04) goto LA48F;
        A = R[0x02];
        C = (A & 1) != 0;
        A = (byte)(A >> 1);
        A = R[0x06];
        if (C) goto LA491;
    LA48F:
        A = 0xFF;
    LA491:
        A &= R[0x526 + X];
        _n = _z = A;
        From(0xA496); At_0A589(); if (_to != 0xA496) return;
        if (C) goto LA49C;
        goto LA44C;
    LA49C:
        At_0A3A5();
        return;
    }

    private void InvolvesDrawingTheSpellMenu_0A49F()
    {
        Y = R[0x362];
        A = 0xC0;
        R[0x07] = A;
        A = 0x02;
        R[0x08] = A;
        X = 0x00;
    LA4AC:
        A = R[0x72C];
        C = false;
        Add(0x78);
        A &= 0xF0;
        R[0x01] = A;
        A = R[0x72A];
        AddOnly(0x00);
        R[0x00] = A;
        A = R[0x01];
        A ^= 0xFF;
        C = false;
        AddOnly(0x01);
        A = (byte)(A >> 1);
        A = (byte)(A >> 1);
        A = (byte)(A >> 1);
        A = (byte)(A >> 1);
        if (A == 0) goto LA4CE;
        if (A < 0x07) goto LA4D0;
    LA4CE:
        A = 0x07;
    LA4D0:
        R[0x06] = A;
        A = 0x07;
        R[0x03] = A;
    LA4D6:
        A = R[0x525];
        A = (byte)(A << 1);
        A = (byte)(A << 1);
        A = (byte)(A << 1);
        A = (byte)(A << 1);
        C = (A & 0x80) != 0;
        A = (byte)(A << 1);
        R[0x04] = (byte)(R[0x04] << 1 | (C ? 1 : 0));
        C = (A & 0x80) != 0;
        A = (byte)(A << 1);
        R[0x04] = (byte)(R[0x04] << 1 | (C ? 1 : 0));
        C = false;
        Add(R[0x07]);
        R[0x05] = A;
        A = R[0x04];
        AddOnly(0x00);
        A &= 0x03;
        R[0x04] = A;
        A = R[0x01];
        A = (byte)(A >> 1);
        A = (byte)(A >> 1);
        C = (A & 1) != 0;
        A = (byte)(A >> 1);
        AddOnly(R[0x05]);
        R[0x364 + Y] = A;
        A = R[0x00];
        A &= 0x01;
        A = (byte)(A << 1);
        C = (A & 0x80) != 0;
        A = (byte)(A << 1);
        Add(0x20);
        AddOnly(R[0x04]);
        R[0x363 + Y] = A;
        A = R[0x06];
        A = (byte)(A << 1);
        R[0x365 + Y] = A;
        Y++;
        Y++;
        Y++;
    LA510:
        A = R[0x53E + X];
        R[0x363 + Y] = A;
        X++;
        A = R[0x53E + X];
        R[0x364 + Y] = A;
        X++;
        A = R[0x01];
        C = false;
        Add(0x10);
        R[0x01] = A;
        if (!C) goto LA529;
        R[0x00]++;
    LA529:
        Y++;
        Y++;
        R[0x03]--;
        if (R[0x03] == 0) goto LA53A;
        R[0x06]--;
        if (R[0x06] != 0) goto LA510;
        A = R[0x03];
        R[0x06] = A;
        goto LA4D6;
    LA53A:
        A = 0xE0;
        R[0x07] = A;
        R[0x08]--;
        _n = _z = R[0x08];
        if (R[0x08] == 0) goto LA545;
        goto LA4AC;
    LA545:
        Back();
        return;
    }

    private void At_0A546()
    {
        From(0xA548); InvolvesDrawingTheSpellMenu_0A49F(); if (_to != 0xA548) return;
        A = R[0x72A];
        R[0x00] = A;
        A = R[0x72C];
        R[0x01] = A;
        A = 0x00;
        _n = _z = A;
        R[0x04] = A;
        Back();
        return;
    }

    private void At_0A558()
    {
        AddOnly(R[0x03]);
        R[0x364 + Y] = A;
        A = 0x01;
        R[0x365 + Y] = A;
        A = R[0x02];
        A &= 0xFE;
        C = (A & 0x80) != 0;
        A = (byte)(A << 1);
        Add(R[0x04]);
        X = A;
        _n = _z = X;
        Back();
        return;
    }

    private void At_0A56B()
    {
        A = 0xF0;
        R[0x06] = A;
        A = R[0x72C];
        C = false;
        Add(0x78);
        A &= 0xF0;
        R[0x07] = A;
        A &= 0xE0;
        C = A >= R[0x07];
        _n = _z = (byte)(A - R[0x07]);
        Back();
        return;
    }

    private void At_0A57E()
    {
        Add(R[0x0E]);
        R[0x0E] = A;
        A = R[0x0F];
        Add(0x00);
        _n = _z = A;
        R[0x0F] = A;
        Back();
        return;
    }

    private void At_0A589()
    {
        R[0x366 + Y] = A;
        Y++;
        Y++;
        Y++;
        Y++;
        A = R[0x01];
        C = false;
        Add(0x20);
        R[0x01] = A;
        A = R[0x00];
        Add(0x00);
        R[0x00] = A;
        R[0x04]++;
        A = R[0x04];
        C = A >= 0x04;
        _n = _z = (byte)(A - 0x04);
        Back();
        return;
    }

    private void ExperienceConvertionAndDisplayRoutine_0A5A4()
    {
        Y = 0xD0;
    LA5A6:
        Y++;
        C = true;
        Sub(0xE8);
        if (C) goto LA5AE;
        R[0x00]--;
    LA5AE:
        R[0x00]--;
        R[0x00]--;
        R[0x00]--;
        if (R[0x00] < 0x80) goto LA5A6;
        C = false;
        Add(0xE8);
        if (!C) goto LA5BD;
        R[0x00]++;
    LA5BD:
        R[0x00]++;
        R[0x00]++;
        R[0x00]++;
        Y--;
        R[0x01] = Y;
        Y = 0xD0;
    LA5C8:
        Y++;
        C = true;
        Sub(0x64);
        if (C) goto LA5C8;
        R[0x00]--;
        if (R[0x00] < 0x80) goto LA5C8;
        AddOnly(0x64);
        Y--;
        R[0x00] = Y;
        Y = 0xD0;
    LA5D9:
        Y++;
        C = true;
        Sub(0x0A);
        if (C) goto LA5D9;
        Add(0xDA);
        Y--;
        _n = _z = Y;
        Back();
        return;
    }

    private void InvolvesPausePaneDecidingWhatToDrawBasedOnWhatSp_0A5E3()
    {
        A = R[0x525];
        C = (A & 0x80) != 0;
        A = (byte)(A << 1);
        Y = A;
        A = Read(0x9B5A + Y);
        R[0x02] = A;
        A = Read(0x9B5B + Y);
        R[0x03] = A;
        A = Read(0x9B6E + Y);
        R[0x04] = A;
        A = Read(0x9B6F + Y);
        R[0x05] = A;
        Y = 0x0D;
        _n = _z = Y;
        At_0A5FE(); return;
    }

    private void At_0A5FE() => Round_0A5FE(0);
    private void At_0A610() => Round_0A5FE(1);
    private void At_0A619() => Round_0A5FE(2);
    private void Round_0A5FE(int at)
    {
        switch (at)
        {
            case 0: goto LA5FE;
            case 1: goto LA610;
            case 2: goto LA619;
        }
        return;
    LA5FE:
        A = Read(Word(0x02) + Y);
        R[0x53E + Y] = A;
        A = Read(Word(0x04) + Y);
        X = R[0x525];
        if (X >= 0x08) goto LA619;
        Push(A);
        A = Read(0x077B + X);
    LA610:
        X = A;
        A = Pull();
        if (X != 0x00) goto LA619;
        A = Read(0x9BC6 + Y);
    LA619:
        R[0x54C + Y] = A;
        Y--;
        if (Y < 0x80) goto LA5FE;
        X = R[0x749];
        if (X != 0) goto LA633;
    LA624:
        R[0x749] = X;
        A = Read(0x077B + X);
        if (A != 0) goto LA633;
        X++;
        C = X >= 0x08;
        _n = _z = (byte)(X - 0x08);
        if (X < 0x08) goto LA624;
        if (X >= 0x08) goto LA642;
    LA633:
        C = X >= R[0x525];
        _n = _z = (byte)(X - R[0x525]);
        if (X != R[0x525]) goto LA642;
        A = Read(0x077B + X);
        _n = _z = A;
        if (A == 0) goto LA642;
        A = 0xFA;
        _n = _z = A;
        R[0x54D] = A;
    LA642:
        Back();
        return;
    }

    private void PausePaneLOADFROMROMTORAMFORMENUTEXTLEVELUP_0A647()
    {
        A = R[0x525];
        A = (byte)(A << 1);
        Y = A;
        A = Read(0x9B82 + Y);
        R[0x02] = A;
        A = Read(0x9B83 + Y);
        R[0x03] = A;
        A = Read(0x9B96 + Y);
        R[0x04] = A;
        A = Read(0x9B97 + Y);
        R[0x05] = A;
        Y = 0x0D;
    LA662:
        A = Read(Word(0x02) + Y);
        R[0x53E + Y] = A;
        A = Read(Word(0x04) + Y);
        R[0x54C + Y] = A;
        Y--;
        if (Y < 0x80) goto LA662;
        X = R[0x74E];
        A = Read(0xA643 + X);
        C = A >= R[0x525];
        _n = _z = (byte)(A - R[0x525]);
        if (A != R[0x525]) goto LA683;
        A = X;
        X = 0xFB;
        C = (A & 1) != 0;
        A = (byte)(A >> 1);
        _n = _z = A;
        if (C) goto LA684;
        R[0x552] = X;
    LA683:
        Back();
        return;
    LA684:
        R[0x544] = X;
        Back();
        return;
    }

    private void At_0A68B()
    {
        Y = R[0x74E];
        C = Y >= 0x03;
        if (Y == 0x03) goto LA6B6;
        A = R[0x525];
        Push(A);
        A = Read(0xA688 + Y);
        _n = _z = A;
        R[0x525] = A;
        From(0xA69E); PausePaneLOADFROMROMTORAMFORMENUTEXTLEVELUP_0A647(); if (_to != 0xA69E) return;
        From(0xA6A1); PartOfBank0PausePaneLOADFROMROMTORAMFORMENUTEXTS_0A35F(); if (_to != 0xA6A1) return;
        A = Pull();
        R[0x525] = A;
        A = 0x60;
    LA6A8:
        R[0x487] = A;
        A = R[0x74F];
        A |= 0xC0;
        _n = _z = A;
        R[0x74F] = A;
        At_0A325();
        return;
    LA6B6:
        A = 0x20;
        _n = _z = A;
        if (A != 0) goto LA6A8;
        R[(byte)(0x95 + X)] = Y;
        R[(byte)(0x95 + X)] = Y;
        Lost(0xA6BE); return;
    }

    private void At_0A6D2()
    {
        X = 0x04;
        _n = _z = X;
    LA6D4:
        R[0x10] = X;
        From(0xA6D8); OccursWhenBreakBlockStabBlock_0A6DD(); if (_to != 0xA6D8) return;
        X--;
        _n = _z = X;
        if (X < 0x80) goto LA6D4;
        At_0A6DC(); return;
    }

    private void At_0A6DC()
    {
        Back();
        return;
    }

    private void OccursWhenBreakBlockStabBlock_0A6DD()
    {
        A = R[0x41A + X];
        _n = _z = A;
        if (A == 0) { At_0A6DC(); return; }
        R[0x41A + X]++;
        Y = A;
        if (Y >= 0x80) goto LA711;
        C = A >= 0x12;
        if (A < 0x12) goto LA703;
    LA6EC:
        A = 0x00;
        R[0x41A + X] = A;
    LA6F1:
        A = R[0x433 + X];
        R[0x00] = A;
        A = R[0x438 + X];
        R[0x01] = A;
        Y = R[0x42E + X];
        A = 0x42;
        _n = _z = A;
        Write(Word(0x00) + Y, A);
        Back();
        return;
    LA703:
        A &= 0x07;
        C = A >= 0x01;
        _n = _z = (byte)(A - 0x01);
        if (A != 0x01) { At_0A6DC(); return; }
        A = Y;
        A &= 0x18;
        C = (A & 1) != 0;
        A = (byte)(A >> 1);
        Add(0x0C);
        if (A != 0) goto LA726;
    LA711:
        A &= 0x7F;
        C = A >= 0x20;
        if (A == 0x20) goto LA6F1;
        C = A >= 0x30;
        if (A >= 0x30) goto LA6EC;
        A &= 0x0F;
        C = A >= 0x07;
        _n = _z = (byte)(A - 0x07);
        if (A != 0x07) { At_0A6DC(); return; }
        A = Y;
        A = (byte)(A >> 1);
        A = (byte)(A >> 1);
        A &= 0x0C;
    LA726:
        Y = A;
        X = R[0x362];
        A = Read(0xA6BA + Y);
        R[0x366 + X] = A;
        A = Read(0xA6BB + Y);
        R[0x367 + X] = A;
        A = Read(0xA6BC + Y);
        R[0x36B + X] = A;
        A = Read(0xA6BD + Y);
        R[0x36C + X] = A;
        X = R[0x10];
        A = R[0x41F + X];
        A &= 0x01;
        A = (byte)(A << 1);
        A = (byte)(A << 1);
        Push(A);
        A = R[0x429 + X];
        R[0x02] = A;
        A = R[0x424 + X];
        R[0x03] = A;
        A = 0x08;
        R[0x00] = A;
        A = R[0x02];
        C = (A & 0x80) != 0;
        A = (byte)(A << 1);
        R[0x00] = (byte)(R[0x00] << 1 | (C ? 1 : 0));
        C = (A & 0x80) != 0;
        A = (byte)(A << 1);
        R[0x00] = (byte)(R[0x00] << 1 | (C ? 1 : 0));
        A &= 0xE0;
        R[0x01] = A;
        A = R[0x03];
        A = (byte)(A >> 1);
        A = (byte)(A >> 1);
        A = (byte)(A >> 1);
        A |= R[0x01];
        R[0x01] = A;
        X = R[0x362];
        A = Pull();
        A |= R[0x00];
        R[0x363 + X] = A;
        R[0x368 + X] = A;
        A = X;
        C = false;
        Add(0x0A);
        R[0x362] = A;
        A = R[0x01];
        R[0x364 + X] = A;
        Add(0x01);
        R[0x369 + X] = A;
        A = 0x82;
        R[0x365 + X] = A;
        R[0x36A + X] = A;
        A = 0xFF;
        R[0x36D + X] = A;
        A = 0x01;
        R[0x725] = A;
        X = R[0x10];
        _n = _z = X;
        Back();
        return;
    }

    private void At_0A7AB()
    {
        Y = 0xF0;
    LA7AD:;
        Y--;
        if (Y != 0) goto LA7AD;
    LA7B1:
        T = Screen.AfterCounters();
        V = (T & 0x40) != 0;
        if (!V) goto LA7B1;
        A = R[0xFF];
        A |= R[0x746];
        R[0xFF] = A;
        X = R[0xFD];
        Y = 0x10;
    LA7C1:
        Y--;
        if (Y != 0) goto LA7C1;
        Write(0x2000, A);
        Write(0x2005, X);
        Write(0x2005, Y);
        R[0x012]++;
        A = R[0x012];
        A &= 0x07;
        _n = _z = A;
        if (A != 0) goto LA829;
        Y = 0x09;
    LA7D9:
        A = Read(0xA7A1 + Y);
        R[0x302 + Y] = A;
        Y--;
        if (Y < 0x80) goto LA7D9;
        A = R[0x303];
        C = true;
        Sub(R[0x762]);
        R[0x303] = A;
        A = 0x02;
        R[0xED] = A;
        R[0x762]++;
        A = R[0x762];
        A &= 0x0F;
        _n = _z = A;
        if (A != 0) goto LA829;
        R[0x762] = A;
        A = 0x10;
        R[0x00] = A;
        A = 0x63;
        R[0x01] = A;
        X = 0x51;
    LA807:
        Y = 0x07;
    LA809:
        A = X;
        Write(Word(0x00) + Y, A);
        Y--;
        if (Y < 0x80) goto LA809;
        X = 0x56;
        A = R[0x00];
        C = false;
        Add(0x10);
        R[0x00] = A;
        C = A >= 0x30;
        if (A != 0x30) goto LA807;
        A = 0x00;
        R[0x524] = A;
        A = R[0x796];
        A &= 0xFE;
        _n = _z = A;
        R[0x796] = A;
    LA829:
        Back();
        return;
    }

    private void At_0A82A()
    {
        A = R[0x73D];
        _n = _z = A;
        From(0xA82F);
        PullAddrFromTableFollowingThisJSRWithIndexOfAThe_7D385();
        return;
    }

    private void At_0A85A()
    {
        From(0xA85C); RemoveAllSprites_7D24C(); if (_to != 0xA85C) return;
        A = 0x06;
        R[0x725] = A;
        R[0x73D]++;
        _n = _z = R[0x73D];
        Back();
        return;
    }

    private void At_0A869()
    {
        A = 0x02;
        _n = _z = A;
        From(0xA86D); SwapCHR_7FFB1(); if (_to != 0xA86D) return;
        A = R[0xFF];
        A &= 0xFB;
        Write(0x2000, A);
        A = Read(0x2002);
        A = 0x20;
        Y = 0x00;
        Write(0x2006, A);
        Write(0x2006, Y);
        A = 0x09;
        R[0x00] = A;
    LA886:
        X = 0x02;
    LA888:
        Y = 0x1F;
        A = Read(0xA866 + X);
    LA88D:
        Write(0x2007, A);
        Y--;
        if (Y < 0x80) goto LA88D;
        X--;
        if (X < 0x80) goto LA888;
        R[0x00]--;
        if (R[0x00] < 0x80) goto LA886;
        R[0x736]++;
        _n = _z = R[0x736];
        Back();
        return;
    }

    private void StartupInitBeginGame_0AA08()
    {
        R[0x738] = A;
        R[0x706] = A;
        R[0x707] = A;
        R[0x561] = A;
        R[0x748] = A;
        R[0x73F] = A;
        R[0x75C] = A;
        R[0x701] = A;
        X = 0x01;
        _n = _z = X;
        R[0x75D] = X;
        R[0x75F] = X;
    LAA28:
        From(0xAA2A); LCB18FillHpOrMpToFullProvideXRegisterMaybe_7CB18(); if (_to != 0xAA2A) return;
        X--;
        _n = _z = X;
        if (X < 0x80) goto LAA28;
        R[0x708] = X;
        From(0xAA33); UpdateNextLevelExp_0A057(); if (_to != 0xAA33) return;
        Y = 0x88;
    LAA36:
        A = Read(0xA97F + Y);
        Write(0x6957 + Y, A);
        Y--;
        _n = _z = Y;
        if (Y != 0) goto LAA36;
        Back();
        return;
    }

    private bool GoIn0(int at)
    {
        switch (at)
        {
            case 0x80E5: ChandeliersInNorthCastle_080E5(); return true;
            case 0x80EE: At_080EE(); return true;
            case 0x8140: At_08140(); return true;
            case 0x8149: InitializationStuff_08149(); return true;
            case 0x817B: At_0817B(); return true;
            case 0x81A3: At_081A3(); return true;
            case 0x81B1: At_081B1(); return true;
            case 0x81BD: At_081BD(); return true;
            case 0x81F6: At_081F6(); return true;
            case 0x8207: At_08207(); return true;
            case 0x8221: At_08221(); return true;
            case 0x8222: At_08222(); return true;
            case 0x8284: Overworld1_08284(); return true;
            case 0x8336: At_08336(); return true;
            case 0x8368: At_08368(); return true;
            case 0x83A1: At_083A1(); return true;
            case 0x83AB: At_083AB(); return true;
            case 0x840B: At_0840B(); return true;
            case 0x8412: At_08412(); return true;
            case 0x841B: At_0841B(); return true;
            case 0x84BF: Overworld2_084BF(); return true;
            case 0x850C: At_0850C(); return true;
            case 0x8558: Overworld3_08558(); return true;
            case 0x85D5: At_085D5(); return true;
            case 0x85FB: At_085FB(); return true;
            case 0x8600: At_08600(); return true;
            case 0x861F: At_0861F(); return true;
            case 0x8647: At_08647(); return true;
            case 0x869E: At_0869E(); return true;
            case 0x86AF: At_086AF(); return true;
            case 0x870F: BlockedByTileOrNotRoutine_0870F(); return true;
            case 0x8726: At_08726(); return true;
            case 0x8728: At_08728(); return true;
            case 0x8782: At_08782(); return true;
            case 0x879B: At_0879B(); return true;
            case 0x87F3: Overworld4_087F3(); return true;
            case 0x88B2: At_088B2(); return true;
            case 0x88B3: At_088B3(); return true;
            case 0x88E8: DefineOverworldBoundariesMountainOrWater_088E8(); return true;
            case 0x8948: OverworldRedrawingHorizontalMovement_08948(); return true;
            case 0x8A07: At_08A07(); return true;
            case 0x8A0D: At_08A0D(); return true;
            case 0x8A1A: Overworld6_08A1A(); return true;
            case 0x8A4B: At_08A4B(); return true;
            case 0x8A57: At_08A57(); return true;
            case 0x8A79: At_08A79(); return true;
            case 0x8B02: At_08B02(); return true;
            case 0x8B3A: At_08B3A(); return true;
            case 0x8B42: At_08B42(); return true;
            case 0x8B69: At_08B69(); return true;
            case 0x8B6E: At_08B6E(); return true;
            case 0x8B76: At_08B76(); return true;
            case 0x8BA8: At_08BA8(); return true;
            case 0x8BBF: At_08BBF(); return true;
            case 0x8BEF: At_08BEF(); return true;
            case 0x8BF1: At_08BF1(); return true;
            case 0x8BF3: At_08BF3(); return true;
            case 0x8BF5: At_08BF5(); return true;
            case 0x8BFE: At_08BFE(); return true;
            case 0x8C30: At_08C30(); return true;
            case 0x8C45: At_08C45(); return true;
            case 0x8C48: At_08C48(); return true;
            case 0x8C57: At_08C57(); return true;
            case 0x8CE1: SideViewInitializationWhenEnteringAKeyArea_08CE1(); return true;
            case 0x8DC3: SpellCastingRoutine_08DC3(); return true;
            case 0x8E44: At_08E44(); return true;
            case 0x8E58: JumpSpell_08E58(); return true;
            case 0x8E5D: LifeSpell_08E5D(); return true;
            case 0x8E73: SpellSpell_08E73(); return true;
            case 0x8E8D: ShieldSpell_08E8D(); return true;
            case 0x8E95: At_08E95(); return true;
            case 0x8E96: ReflectSpell_08E96(); return true;
            case 0x8F58: At_08F58(); return true;
            case 0x8F84: At_08F84(); return true;
            case 0x8FB7: At_08FB7(); return true;
            case 0x8FFA: At_08FFA(); return true;
            case 0x9000: At_09000(); return true;
            case 0x9039: At_09039(); return true;
            case 0x903A: At_0903A(); return true;
            case 0x9047: RelatedToSideViewInitialization_09047(); return true;
            case 0x90ED: At_090ED(); return true;
            case 0x9150: PlaceElevatorSpawn_09150(); return true;
            case 0x918E: At_0918E(); return true;
            case 0x91A4: FairySpell_091A4(); return true;
            case 0x91E6: ThunderSpell_091E6(); return true;
            case 0x9235: RelatedToPaletteCyclingFlashing_09235(); return true;
            case 0x92BF: SideView3_092BF(); return true;
            case 0x93A3: At_093A3(); return true;
            case 0x93AC: At_093AC(); return true;
            case 0x93B0: At_093B0(); return true;
            case 0x93BC: SideView4Walking_093BC(); return true;
            case 0x942B: At_0942B(); return true;
            case 0x943A: JumpTo143A_0943A(); return true;
            case 0x943F: At_0943F(); return true;
            case 0x9483: SwordSlash_09483(); return true;
            case 0x949B: At_0949B(); return true;
            case 0x94C2: At_094C2(); return true;
            case 0x94C5: LinkJumpingRoutine_094C5(); return true;
            case 0x959C: At_0959C(); return true;
            case 0x960B: SetSoundOfSwordSlash_0960B(); return true;
            case 0x960F: At_0960F(); return true;
            case 0x9610: Goto1610_09610(); return true;
            case 0x968D: HubUpdateRoutine_0968D(); return true;
            case 0x96A8: At_096A8(); return true;
            case 0x971C: At_0971C(); return true;
            case 0x97F1: FireSpell_097F1(); return true;
            case 0x97FA: ElseGoto17FA_097FA(); return true;
            case 0x97FC: At_097FC(); return true;
            case 0x9847: CheckForFireSpell_09847(); return true;
            case 0x9888: At_09888(); return true;
            case 0x98A6: At_098A6(); return true;
            case 0x98BD: At_098BD(); return true;
            case 0x98BF: At_098BF(); return true;
            case 0x9901: SetSoundEffectToFlame_09901(); return true;
            case 0x9925: At_09925(); return true;
            case 0x99D4: At_099D4(); return true;
            case 0x99E5: At_099E5(); return true;
            case 0x99E6: At_099E6(); return true;
            case 0x9A04: At_09A04(); return true;
            case 0x9A30: At_09A30(); return true;
            case 0x9A77: At_09A77(); return true;
            case 0x9AA8: At_09AA8(); return true;
            case 0x9AB8: At_09AB8(); return true;
            case 0x9B13: At_09B13(); return true;
            case 0x9B19: At_09B19(); return true;
            case 0x9D54: At_09D54(); return true;
            case 0x9D91: At_09D91(); return true;
            case 0x9DB0: At_09DB0(); return true;
            case 0x9DCC: At_09DCC(); return true;
            case 0x9DF6: At_09DF6(); return true;
            case 0x9E7A: At_09E7A(); return true;
            case 0x9FCE: At_09FCE(); return true;
            case 0x9FD0: At_09FD0(); return true;
            case 0xA000: At_0A000(); return true;
            case 0xA012: At_0A012(); return true;
            case 0xA057: UpdateNextLevelExp_0A057(); return true;
            case 0xA061: At_0A061(); return true;
            case 0xA07E: At_0A07E(); return true;
            case 0xA084: At_0A084(); return true;
            case 0xA088: At_0A088(); return true;
            case 0xA08B: At_0A08B(); return true;
            case 0xA0CE: At_0A0CE(); return true;
            case 0xA0F0: At_0A0F0(); return true;
            case 0xA0F1: At_0A0F1(); return true;
            case 0xA148: At_0A148(); return true;
            case 0xA199: At_0A199(); return true;
            case 0xA19C: ManualSaveGameRoutineUPANDA_0A19C(); return true;
            case 0xA1A5: At_0A1A5(); return true;
            case 0xA1DC: At_0A1DC(); return true;
            case 0xA1DD: PausePanePointer5Table1DE4_0A1DD(); return true;
            case 0xA256: At_0A256(); return true;
            case 0xA267: At_0A267(); return true;
            case 0xA26A: At_0A26A(); return true;
            case 0xA26B: At_0A26B(); return true;
            case 0xA2D4: At_0A2D4(); return true;
            case 0xA2F8: At_0A2F8(); return true;
            case 0xA2FE: InvolvesPausePaneDecidingWhatToDrawBasedOnWhatSp_0A2FE(); return true;
            case 0xA301: At_0A301(); return true;
            case 0xA30F: At_0A30F(); return true;
            case 0xA315: At_0A315(); return true;
            case 0xA31C: At_0A31C(); return true;
            case 0xA325: At_0A325(); return true;
            case 0xA329: At_0A329(); return true;
            case 0xA334: At_0A334(); return true;
            case 0xA338: At_0A338(); return true;
            case 0xA347: PausePaneLOADFROMROMTORAMFORMENUTEXTSPELL_0A347(); return true;
            case 0xA35F: PartOfBank0PausePaneLOADFROMROMTORAMFORMENUTEXTS_0A35F(); return true;
            case 0xA3A5: At_0A3A5(); return true;
            case 0xA3B3: At_0A3B3(); return true;
            case 0xA3D7: At_0A3D7(); return true;
            case 0xA49F: InvolvesDrawingTheSpellMenu_0A49F(); return true;
            case 0xA546: At_0A546(); return true;
            case 0xA558: At_0A558(); return true;
            case 0xA56B: At_0A56B(); return true;
            case 0xA57E: At_0A57E(); return true;
            case 0xA589: At_0A589(); return true;
            case 0xA5A4: ExperienceConvertionAndDisplayRoutine_0A5A4(); return true;
            case 0xA5E3: InvolvesPausePaneDecidingWhatToDrawBasedOnWhatSp_0A5E3(); return true;
            case 0xA5FE: At_0A5FE(); return true;
            case 0xA610: At_0A610(); return true;
            case 0xA619: At_0A619(); return true;
            case 0xA647: PausePaneLOADFROMROMTORAMFORMENUTEXTLEVELUP_0A647(); return true;
            case 0xA68B: At_0A68B(); return true;
            case 0xA6D2: At_0A6D2(); return true;
            case 0xA6DC: At_0A6DC(); return true;
            case 0xA6DD: OccursWhenBreakBlockStabBlock_0A6DD(); return true;
            case 0xA7AB: At_0A7AB(); return true;
            case 0xA82A: At_0A82A(); return true;
            case 0xA85A: At_0A85A(); return true;
            case 0xA869: At_0A869(); return true;
            case 0xAA08: StartupInitBeginGame_0AA08(); return true;
        }
        return false;
    }
}
