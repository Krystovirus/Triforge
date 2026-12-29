// Made by tools/zelda2/translate.py from z2disassembly (CC0, https://github.com/FiendsOfTheElements/z2disassembly).
namespace Triforge.Zelda2;

public sealed partial class Zelda2Code
{
    private void At_580EE()
    {
        A = X;
        A = (byte)(A >> 1);
        A = (byte)(A >> 1);
        A = (byte)(A >> 1);
        A = (byte)(A >> 1);
        X = A;
        X--;
        A = R[0x730];
        A &= 0xF0;
        C = A >= 0xF0;
        if (A != 0xF0) goto L8103;
        A = X;
        C = false;
        Add(0x0F);
        X = A;
    L8103:
        A = X;
        _n = _z = A;
        From(0x8106);
        PullAddrFromTableFollowingThisJSRWithIndexOfAThe_7D385();
        return;
    }

    private void At_5812F()
    {
        A = X;
        _n = _z = A;
        From(0x8132);
        PullAddrFromTableFollowingThisJSRWithIndexOfAThe_7D385();
        return;
    }

    private void BuildAPointerWith81AndAValueFrom14177_5817B()
    {
        X = R[0x10C];
        A = Read(0x8177 + X);
        R[0x0C] = A;
        A = 0x81;
        R[0x0D] = A;
        Y = 0x08;
        A = Read(Word(0x0C) + Y);
        _n = _z = A;
        R[0x10D] = A;
        Back();
        return;
    }

    private void ObjectsConstructionRoutinesObject1HighXWide_581AD()
    {
        From(0x81AF); At_58201(); if (_to != 0x81AF) return;
        At_581BE();
        return;
    }

    private void ObjectsConstructionRoutines2HighXWide_581B3()
    {
        From(0x81B5); ObjectsConstructionRoutinesObject1HighXWide_581AD(); if (_to != 0x81B5) return;
        A = R[0x00];
        _n = _z = A;
        R[0x112] = A;
        From(0x81BD); At_7DF4C(); if (_to != 0x81BD) return;
        At_581BE(); return;
    }

    private void At_581BE()
    {
        A = R[0x731];
        A &= 0x0F;
        X = A;
        _n = _z = X;
        From(0x81C6); SetRAMAddressForObject0E0F_7C944(); if (_to != 0x81C6) return;
    L81C7:
        A = R[0x112];
        _n = _z = A;
        From(0x81CC); SetTileAndMoveRight1Column_7DEE7(); if (_to != 0x81CC) return;
        X--;
        _n = _z = X;
        if (X < 0x80) goto L81C7;
        Back();
        return;
    }

    private void ObjectsConstructionRoutinesXHigh1WideSingleTileT_581D1()
    {
        From(0x81D3); At_58201(); if (_to != 0x81D3) return;
        At_581EE();
        return;
    }

    private void ObjectsConstructionRoutinesObjectXHigh1Wide_581D7()
    {
        From(0x81D9); At_58201(); if (_to != 0x81D9) return;
        From(0x81DC); SetRAMAddressForObject0E0F_7C944(); if (_to != 0x81DC) return;
        A = R[0x112];
        _n = _z = A;
        From(0x81E2); At_7DF56(); if (_to != 0x81E2) return;
        R[0x730] = A;
        R[0x731]--;
        A = R[0x00];
        _n = _z = A;
        R[0x112] = A;
        At_581EE(); return;
    }

    private void At_581EE()
    {
        A = R[0x731];
        A &= 0x0F;
        X = A;
        _n = _z = X;
        From(0x81F6); SetRAMAddressForObject0E0F_7C944(); if (_to != 0x81F6) return;
    L81F7:
        A = R[0x112];
        _n = _z = A;
        From(0x81FC); At_7DF56(); if (_to != 0x81FC) return;
        X--;
        _n = _z = X;
        if (X < 0x80) goto L81F7;
        Back();
        return;
    }

    private void At_58201()
    {
        A = X;
        A = (byte)(A << 1);
        X = A;
        Y = 0x01;
        A = Read(Word(0xD4) + Y);
        C = (A & 0x80) != 0;
        A = (byte)(A << 1);
        A = Read(0x81AD + X);
        if (C) goto L8211;
        A = Read(0x818F + X);
    L8211:
        R[0x112] = A;
        A = Read(0x81AE + X);
        _n = _z = A;
        if (C) goto L821C;
        A = Read(0x8190 + X);
        _n = _z = A;
    L821C:
        R[0x00] = A;
        Back();
        return;
    }

    private void ObjectsConstructionRoutinesObjectLavaPit3HighBot_5821F()
    {
        A = R[0x730];
        A &= 0x0F;
        A |= 0xA0;
        R[0x730] = A;
        A = 0x83;
        R[0x112] = A;
    L822E:
        A = R[0x731];
        A &= 0x0F;
        X = A;
        _n = _z = X;
        From(0x8236); SetRAMAddressForObject0E0F_7C944(); if (_to != 0x8236) return;
    L8237:
        A = R[0x112];
        _n = _z = A;
        From(0x823C); SetTileAndMoveRight1Column_7DEE7(); if (_to != 0x823C) return;
        X--;
        if (X < 0x80) goto L8237;
        A = 0x84;
        _n = _z = A;
        R[0x112] = A;
        From(0x8247); At_7DF4C(); if (_to != 0x8247) return;
        A &= 0xF0;
        C = A >= 0xD0;
        _n = _z = (byte)(A - 0xD0);
        if (A < 0xD0) goto L822E;
        Back();
        return;
    }

    private void ObjectsConstructionRoutinesObjectElevator_5824F()
    {
        A = R[0x10A];
        _n = _z = A;
        R[0x757] = A;
        Back();
        return;
    }

    private void SmallObjectsConstructionRoutinesLockedDoor_58256()
    {
        A = R[0x10A];
        _n = _z = A;
        R[0x758] = A;
        Back();
        return;
    }

    private void SmallObjectsConstructionRoutinesWindow2High_5826A()
    {
        X = 0x00;
        _n = _z = X;
        if (X == 0) { At_58280(); return; }
        SmallObjectsConstructionRoutinesRaStatueFacingRi_5826E(); return;
    }

    private void SmallObjectsConstructionRoutinesRaStatueFacingRi_5826E()
    {
        X = 0x01;
        _n = _z = X;
        if (X != 0) { At_58280(); return; }
        SmallObjectsConstructionRoutinesMauStatueFacingR_58272(); return;
    }

    private void SmallObjectsConstructionRoutinesMauStatueFacingR_58272()
    {
        X = 0x02;
        _n = _z = X;
        if (X != 0) { At_58280(); return; }
        Lost(0x8276); return;
    }

    private void SmallObjectsConstructionRoutinesFokkaStatue_5827E()
    {
        X = 0x03;
        _n = _z = X;
        At_58280(); return;
    }

    private void At_58280()
    {
        From(0x8282); SetRAMAddressForObject0E0F_7C944(); if (_to != 0x8282) return;
        A = Read(0x8276 + X);
        _n = _z = A;
        From(0x8288); At_7DF56(); if (_to != 0x8288) return;
        A = Read(0x827A + X);
        _n = _z = A;
        Write(Word(0x0E) + Y, A);
        Back();
        return;
    }

    private void SmallObjectsConstructionRoutinesPitExtendingToBo_5828F()
    {
        From(0x8291); SetRAMAddressForObject0E0F_7C944(); if (_to != 0x8291) return;
    L8292:
        A = 0x40;
        _n = _z = A;
        From(0x8296); At_7DF56(); if (_to != 0x8296) return;
        A &= 0xF0;
        C = A >= 0xD0;
        _n = _z = (byte)(A - 0xD0);
        if (A < 0xD0) goto L8292;
        Back();
        return;
    }

    private void SmallObjectsConstructionRoutinesZelda_5829E()
    {
        From(0x82A0); SetRAMAddressForObject0E0F_7C944(); if (_to != 0x82A0) return;
        X = 0x01;
        A = 0x86;
        goto L82AA;
    L82A8:
        A = 0x87;
    L82AA:
        Write(Word(0x0E) + Y, A);
        Y++;
        X--;
        _n = _z = X;
        if (X < 0x80) goto L82A8;
        Back();
        return;
    }

    private void SmallObjectsConstructionRoutinesCloudLong_582B1()
    {
        X = 0x00;
        _n = _z = X;
        if (X == 0) { At_582B9(); return; }
        Lost(0x82B5); return;
    }

    private void SmallObjectsConstructionRoutinesCloudShort_582B7()
    {
        X = 0x01;
        _n = _z = X;
        At_582B9(); return;
    }

    private void At_582B9()
    {
        From(0x82BB); SetRAMAddressForObject0E0F_7C944(); if (_to != 0x82BB) return;
        A = 0xC2;
        Write(Word(0x0E) + Y, A);
        Y++;
        A = Read(0x82B5 + X);
        _n = _z = A;
        Write(Word(0x0E) + Y, A);
        Back();
        return;
    }

    private void At_5850C()
    {
        Push(A);
        A &= 0xC0;
        C = false;
        _c = (A & 0x80) != 0;
        A = (byte)(A << 1 | (C ? 1 : 0));
        C = _c;
        _c = (A & 0x80) != 0;
        A = (byte)(A << 1 | (C ? 1 : 0));
        C = _c;
        A = (byte)(A << 1 | (C ? 1 : 0));
        Y = A;
        Y--;
        A = Pull();
        T = Read(0x834B + Y);
        C = A >= T;
        _n = _z = (byte)(A - T);
        Back();
        return;
    }

    private void RoutinesRelatedToEndingSequence_58B50()
    {
        A = 0x05;
        R[0x769] = A;
        A = 0x05;
        R[0x707] = A;
        A = 0x3E;
        Y = R[0x761];
        _n = _z = Y;
        if (Y != 0) goto L8B63;
        A = 0x3D;
        _n = _z = A;
    L8B63:
        R[0x561] = A;
        At_7C722();
        return;
    }

    private void At_58B69()
    {
        Y = R[0x761];
        if (Y != 0) goto L8B77;
        X = 0x04;
        R[0xEB] = X;
        A = 0x06;
        R[0x707] = A;
    L8B77:
        A = Read(0x2002);
        A = R[0xFF];
        A &= 0xFB;
        Write(0x2000, A);
        A = 0x20;
        Write(0x2006, A);
        A = 0x00;
        Write(0x2006, A);
        Y = 0x03;
        A = 0x9A;
    L8B8F:
        X = 0x20;
    L8B91:
        Write(0x2007, A);
        X--;
        if (X != 0) goto L8B91;
        A ^= 0x01;
        Y--;
        if (Y < 0x80) goto L8B8F;
        A = 0x23;
        Write(0x2006, A);
        A = 0xC0;
        Write(0x2006, A);
        Y = 0x08;
    L8BA8:
        A = 0x55;
        Write(0x2007, A);
        Y--;
        if (Y != 0) goto L8BA8;
        goto L9255;
    L9255:
        R[0x736]++;
        _n = _z = R[0x736];
        Back();
        return;
    }

    private void At_58BBF()
    {
        X = R[0x301];
        Y = 0x00;
    L8BC4:
        A = Read(0x8BB3 + Y);
        R[0x302 + X] = A;
        X++;
        Y++;
        if (Y != 0x08) goto L8BC4;
        A = R[0x12];
        A = (byte)(A >> 1);
        C = (A & 1) != 0;
        A = (byte)(A >> 1);
        A &= 0x03;
        Y = A;
        A = Read(0x8BBB + Y);
        R[0x2FF + X] = A;
        X--;
        R[0x301] = X;
        A = R[0x761];
        _n = _z = A;
        From(0x8BE6);
        PullAddrFromTableFollowingThisJSRWithIndexOfAThe_7D385();
        return;
    }

    private void At_58C1D()
    {
        Y = 0x07;
    L8C1F:
        A = Read(0x8C05 + Y);
        R[0x230 + Y] = A;
        Y--;
        if (Y < 0x80) goto L8C1F;
        A = 0x03;
        R[0x232] = A;
        A |= 0x40;
        _n = _z = A;
        R[0x236] = A;
        From(0x8C34); At_58C38(); if (_to != 0x8C34) return;
        At_58C44();
        return;
    }

    private void At_58C38()
    {
        Y = 0x0F;
    L8C3A:
        A = Read(0x8C0D + Y);
        R[0x210 + Y] = A;
        Y--;
        _n = _z = Y;
        if (Y < 0x80) goto L8C3A;
        Back();
        return;
    }

    private void At_58C44()
    {
        A = R[0x37];
        if (A != 0) goto L8C4C;
        A = 0x60;
        R[0x37] = A;
    L8C4C:
        R[0x37]--;
        _n = _z = R[0x37];
        if (R[0x37] != 0) goto L8C5E;
        R[0x761]++;
        A = R[0x761];
        C = A >= 0x0A;
        _n = _z = (byte)(A - 0x0A);
        if (A != 0x0A) goto L8C5E;
        A = 0x08;
        _n = _z = A;
        R[0xEB] = A;
    L8C5E:
        Back();
        return;
    }

    private void At_58C5F()
    {
        From(0x8C61); At_58C38(); if (_to != 0x8C61) return;
        A = R[0x38];
        C = A >= 0x60;
        _n = _z = (byte)(A - 0x60);
        if (A != 0x60) goto L8C6E;
        From(0x8C6A); At_58C8B(); if (_to != 0x8C6A) return;
        At_58C44();
        return;
    L8C6E:
        A = R[0x38];
        if (A != 0) goto L8C7F;
        X = 0x02;
    L8C74:
        A = 0xA0;
        R[(byte)(0x38 + X)] = A;
        A = 0x78;
        R[(byte)(0x3B + X)] = A;
        X--;
        if (X < 0x80) goto L8C74;
    L8C7F:
        A = R[0x12];
        A &= 0x07;
        _n = _z = A;
        if (A != 0) { At_58C8B(); return; }
        R[0x38]--;
        R[0x3C]++;
        R[0x3D]--;
        _n = _z = R[0x3D];
        At_58C8B(); return;
    }

    private void At_58C8B()
    {
        X = 0x02;
    L8C8D:
        A = X;
        A = (byte)(A << 1);
        A = (byte)(A << 1);
        A = (byte)(A << 1);
        Y = A;
        A = R[(byte)(0x38 + X)];
        R[0x230 + Y] = A;
        R[0x234 + Y] = A;
        A = 0xD6;
        R[0x231 + Y] = A;
        R[0x235 + Y] = A;
        A = 0x03;
        R[0x232 + Y] = A;
        A |= 0x40;
        R[0x236 + Y] = A;
        A = R[(byte)(0x3B + X)];
        R[0x233 + Y] = A;
        C = false;
        Add(0x08);
        R[0x237 + Y] = A;
        X--;
        _n = _z = X;
        if (X < 0x80) goto L8C8D;
        Back();
        return;
    }

    private void At_58CBB()
    {
        From(0x8CBD); At_58C8B(); if (_to != 0x8CBD) return;
        From(0x8CC0); At_58C38(); if (_to != 0x8CC0) return;
        A = R[0x33];
        if (A != 0) goto L8CD0;
        A = 0x04;
        R[0xEC] = A;
        A = 0xE0;
        R[0x74B] = A;
        R[0x33]++;
    L8CD0:
        A = R[0x751];
        Write(0x69CC, A);
        A = R[0x74B];
        C = (A & 0x80) != 0;
        A = (byte)(A << 1);
        _n = _z = A;
        if (A != 0) goto L8CE3;
        R[0x74B] = A;
        At_58C44();
        return;
    L8CE2:
        Back();
        return;
    L8CE3:
        X = R[0x301];
        C = X >= 0x19;
        _n = _z = (byte)(X - 0x19);
        if (X >= 0x19) goto L8CE2;
        R[0x74B]--;
        A = 0x3F;
        R[0x302 + X] = A;
        A = 0x10;
        R[0x303 + X] = A;
        A = 0x04;
        R[0x304 + X] = A;
        Y = 0x03;
        A = Read(Word(0xD4) + Y);
        Y++;
        A &= 0x38;
        if (A != 0x08) goto L8D10;
        A = R[0x707];
        A |= R[0x785];
        if (A != 0) goto L8D10;
        Y++;
    L8D10:
        A = R[0x74B];
        A &= 0x7F;
        if (A == 0) goto L8D1A;
        A &= 0x03;
        Y = A;
    L8D1A:
        A = Read(0x69CE + Y);
        R[0x306 + X] = A;
        A = Read(0x69D4 + Y);
        R[0x307 + X] = A;
        A = Read(0x69DA + Y);
        R[0x308 + X] = A;
        A = R[0x74B];
        C = (A & 0x80) != 0;
        A = (byte)(A << 1);
        if (C) goto L8D34;
        Y = 0x04;
    L8D34:
        A = Read(0x69C8 + Y);
        R[0x305 + X] = A;
        A = 0xFF;
        R[0x309 + X] = A;
        A = X;
        C = false;
        Add(0x07);
        R[0x301] = A;
        A = R[0x74B];
        _n = _z = A;
        if (A != 0) { At_58D8C(); return; }
        At_58C44();
        return;
    }

    private void ChangeTileOfZeldaToWakeHerUp_58D64()
    {
        Y = 0x00;
        X = R[0x301];
    L8D69:
        A = Read(0x8D4E + Y);
        R[0x302 + X] = A;
        X++;
        Y++;
        C = Y >= 0x16;
        if (Y != 0x16) goto L8D69;
        X--;
        _n = _z = X;
        R[0x301] = X;
        From(0x8D7B); At_58C8B(); if (_to != 0x8D7B) return;
        From(0x8D7E); At_58C38(); if (_to != 0x8D7E) return;
        From(0x8D81); At_58C44(); if (_to != 0x8D81) return;
        A = R[0x37];
        _n = _z = A;
        if (A != 0) { At_58D8C(); return; }
        Write(0x2001, A);
        R[0x736] = A;
        At_58D8C(); return;
    }

    private void At_58D8C()
    {
        Back();
        return;
    }

    private void At_58DBA()
    {
        X = R[0x301];
        Y = 0x00;
    L8DBF:
        A = Read(0x8DAD + Y);
        R[0x302 + X] = A;
        X++;
        Y++;
        C = Y >= 0x0D;
        if (Y != 0x0D) goto L8DBF;
        X--;
        _n = _z = X;
        R[0x301] = X;
        From(0x8DD1); At_58DD5(); if (_to != 0x8DD1) return;
        At_58C44();
        return;
    }

    private void At_58DD5()
    {
        Y = 0x1F;
    L8DD7:
        A = Read(0x8D8D + Y);
        R[0x210 + Y] = A;
        Y--;
        _n = _z = Y;
        if (Y < 0x80) goto L8DD7;
        Back();
        return;
    }

    private void At_58E0A()
    {
    L8E0A:
        From(0x8E0C); At_58DD5(); if (_to != 0x8E0C) return;
        X = R[0x3E];
        A = Read(0x8DE1 + X);
        C = A >= 0xFF;
        if (A != 0xFF) goto L8E1D;
        A = 0x00;
        _n = _z = A;
        R[0x33] = A;
        At_58C44();
        return;
    L8E1D:
        C = A >= 0x00;
        if (A != 0x00) goto L8E26;
        R[0x3E]++;
        _n = _z = R[0x3E];
        goto L8E0A;
    L8E26:
        A = R[0x12];
        A &= 0x0F;
        _n = _z = A;
        if (A != 0) goto L8E6E;
        A = 0x21;
        R[0x00] = A;
        A = 0xCB;
        R[0x01] = A;
        A = R[0x3E];
    L8E36:
        _n = (byte)(A - 0x0A);
        if (_n >= 0x80) goto L8E4D;
        C = true;
        SubOnly(0x0A);
        Push(A);
        A = R[0x01];
        C = false;
        Add(0x40);
        R[0x01] = A;
        if (!C) goto L8E49;
        R[0x00]++;
    L8E49:
        A = Pull();
        goto L8E36;
    L8E4D:
        R[0x3E]++;
        C = false;
        Add(R[0x01]);
        R[0x303] = A;
        A = R[0x00];
        R[0x302] = A;
        A = 0x01;
        R[0x304] = A;
        A = Read(0x8DE1 + X);
        R[0x305] = A;
        A = 0xFF;
        R[0x306] = A;
        A = 0x02;
        _n = _z = A;
        R[0xEF] = A;
    L8E6E:
        Back();
        return;
    }

    private void At_58E6F()
    {
        A = R[0x761];
        C = A >= 0x0D;
        if (A == 0x0D) goto L8E83;
        C = A >= 0x09;
        _n = _z = (byte)(A - 0x09);
        if (A == 0x09) goto L8E80;
        From(0x8E7C); At_58DD5(); if (_to != 0x8E7C) return;
        goto L8E83;
    L8E80:
        From(0x8E82); At_58F6B(); if (_to != 0x8E82) return;
    L8E83:
        A = R[0x33];
        _n = _z = A;
        From(0x8E87);
        PullAddrFromTableFollowingThisJSRWithIndexOfAThe_7D385();
        return;
    }

    private void At_58E8E()
    {
        A = 0x21;
        R[0x27] = A;
        A = 0x60;
        R[0x28] = A;
        A = 0xD8;
        R[0x2E] = A;
        A = 0x00;
        R[0x3F] = A;
        R[0x33]++;
        _n = _z = R[0x33];
        Back();
        return;
    }

    private void At_58EAE()
    {
        A = R[0x12];
        A &= 0x07;
        _n = _z = A;
        if (A != 0) goto L8EFA;
        A = R[0x3F];
        if (A != 0) goto L8EF8;
        A = R[0x28];
        C = false;
        Add(0x20);
        R[0x303] = A;
        A = R[0x27];
        Add(0x00);
        R[0x302] = A;
        X = 0x06;
    L8EC9:
        A = Read(0x8EA1 + X);
        R[0x304 + X] = A;
        X--;
        if (X < 0x80) goto L8EC9;
        A = R[0x32];
        A &= 0x0E;
        A = (byte)(A >> 1);
        X = A;
        A = R[0x2E];
        R[0x307] = A;
        C = A >= 0xF0;
        if (A != 0xF0) goto L8EE3;
        X = 0x01;
    L8EE3:
        A = Read(0x8EA8 + X);
        R[0x309] = A;
        R[0x32]++;
        A = R[0x32];
        A &= 0x03;
        if (A != 0) goto L8EF8;
        A = R[0x2E];
        C = false;
        Add(0x08);
        R[0x2E] = A;
    L8EF8:
        R[0x33]++;
        _n = _z = R[0x33];
    L8EFA:
        Back();
        return;
    }

    private void At_58F1B()
    {
        A = R[0x37];
        _n = _z = A;
        if (A != 0) goto L8F62;
        A = 0x00;
        _n = _z = A;
        R[0x00] = A;
        From(0x8F25); At_58FF6(); if (_to != 0x8F25) return;
        R[0x3F]++;
        A = R[0x3F];
        C = A >= 0x04;
        if (A != 0x04) goto L8F65;
        A = 0x00;
        R[0x3F] = A;
        A = R[0x28];
        C = false;
        Add(0x20);
        R[0x28] = A;
        A = R[0x27];
        Add(0x00);
        R[0x27] = A;
        A = R[0x761];
        if (A == 0x0D) goto L8F52;
        A = R[0x27];
        if (A != 0x22) goto L8F52;
        A = R[0x28];
        C = A >= 0xE0;
        _n = _z = (byte)(A - 0xE0);
        if (A == 0xE0) goto L8F62;
    L8F52:
        A = R[0x27];
        C = A >= 0x23;
        if (A != 0x23) goto L8F65;
        A = R[0x28];
        if (A == 0) goto L8F65;
        A = 0x00;
        _n = _z = A;
        R[0x3F] = A;
        R[0x28] = A;
    L8F62:
        At_58C44();
        return;
    L8F65:
        R[0x33]--;
        _n = _z = R[0x33];
        Back();
        return;
    }

    private void At_58F68()
    {
        From(0x8F6A); At_58C44(); if (_to != 0x8F6A) return;
        At_58F6B(); return;
    }

    private void At_58F6B()
    {
        From(0x8F6D); At_58DD5(); if (_to != 0x8F6D) return;
        A = 0x75;
        R[0x213] = A;
        R[0x223] = A;
        A = 0x7D;
        R[0x217] = A;
        R[0x227] = A;
        A = 0x7B;
        R[0x21B] = A;
        R[0x22B] = A;
        A = 0x83;
        _n = _z = A;
        R[0x21F] = A;
        R[0x22F] = A;
        Back();
        return;
    }

    private void At_58F9E()
    {
        A = R[0x37];
        _n = _z = A;
        if (A != 0) goto L8FB1;
        Y = 0x0E;
    L8FA4:
        A = Read(0x8F8F + Y);
        R[0x302 + Y] = A;
        Y--;
        if (Y < 0x80) goto L8FA4;
        A = 0x01;
        _n = _z = A;
        R[0x33] = A;
    L8FB1:
        At_58F68();
        return;
    }

    private void At_58FB4()
    {
        A = R[0x37];
        _n = _z = A;
        if (A != 0) goto L8FF2;
        A = R[0x12];
        A &= 0x07;
        _n = _z = A;
        if (A != 0) goto L8FF5;
        A = 0x10;
        _n = _z = A;
        R[0x00] = A;
        From(0x8FC4); At_58FF6(); if (_to != 0x8FC4) return;
        R[0x3F]++;
        A = R[0x3F];
        C = A >= 0x04;
        _n = _z = (byte)(A - 0x04);
        if (A != 0x04) goto L8FF5;
        A = 0x00;
        R[0x3F] = A;
        A = R[0x28];
        C = true;
        Sub(0x20);
        R[0x28] = A;
        A = R[0x27];
        Sub(0x00);
        R[0x27] = A;
        C = A >= 0x21;
        _n = _z = (byte)(A - 0x21);
        if (A != 0x21) goto L8FF5;
        A = R[0x28];
        C = A >= 0x40;
        _n = _z = (byte)(A - 0x40);
        if (A != 0x40) goto L8FF5;
        A = 0x11;
        R[0x2B] = A;
        A = 0x00;
        _n = _z = A;
        R[0x2C] = A;
        R[0x33] = A;
    L8FF2:
        At_58C44();
        return;
    L8FF5:
        Back();
        return;
    }

    private void At_58FF6()
    {
        X = 0x00;
        A = R[0x3F];
        A = (byte)(A << 1);
        A = (byte)(A << 1);
        A |= R[0x00];
        Y = A;
        A = R[0x27];
        R[0x302] = A;
        A = R[0x28];
        R[0x303] = A;
        C = false;
        Add(0x20);
        R[0x326] = A;
        A = R[0x27];
        Add(0x00);
        R[0x325] = A;
        A = 0x20;
        _n = _z = A;
        R[0x304] = A;
        R[0x327] = A;
        At_5901E(); return;
    }

    private void At_5901E() => Round_5901E(0);
    private void At_5903A() => Round_5901E(1);
    private void Round_5901E(int at)
    {
        switch (at)
        {
            case 0: goto L901E;
            case 1: goto L903A;
        }
        return;
    L901E:
        A = Read(0x8EFB + Y);
        R[0x305 + X] = A;
        A = Read(0x8EFC + Y);
        R[0x306 + X] = A;
        A = Read(0x8EFD + Y);
        R[0x328 + X] = A;
        A = Read(0x8EFE + Y);
        R[0x329 + X] = A;
        X++;
        X++;
        C = X >= 0x20;
        _z = (byte)(X - 0x20);
    L903A:
        if (_z != 0) goto L901E;
        A = 0xFF;
        _n = _z = A;
        R[0x348] = A;
        Back();
        return;
    }

    private void At_59042()
    {
        A = 0x00;
        R[0x765] = A;
        A = R[0x33];
        _n = _z = A;
        From(0x904B);
        PullAddrFromTableFollowingThisJSRWithIndexOfAThe_7D385();
        return;
    }

    private void At_59075()
    {
        Y = 0x1C;
    L9077:
        A = Read(0x9058 + Y);
        R[0x302 + Y] = A;
        Y--;
        if (Y < 0x80) goto L9077;
        A = 0x11;
        R[0x29] = A;
        A = 0x00;
        R[0x2A] = A;
        R[0x3F] = A;
        R[0x33]++;
        _n = _z = R[0x33];
        Back();
        return;
    }

    private void At_5908D()
    {
        A = 0x00;
        R[0x02] = A;
        A = R[0x54];
        A = (byte)(A << 1);
        Y = A;
        A = Read(0x9259 + Y);
        R[0x00] = A;
        A = Read(0x925A + Y);
        R[0x01] = A;
        Y = 0x00;
    L90A1:
        A = Read(Word(0x00) + Y);
        R[0x302 + Y] = A;
        Y++;
        C = A >= 0xFF;
        if (A != 0xFF) goto L90A1;
        R[0x33]++;
        _n = _z = R[0x33];
        Back();
        return;
    }

    private void At_590FE()
    {
        A = R[0x37];
        if (A != 0) goto L9109;
        Y = R[0x55];
        A = Read(0x90AE + Y);
        R[0x37] = A;
    L9109:
        R[0x37]--;
        _n = _z = R[0x37];
        if (R[0x37] != 0) goto L9167;
        A = R[0x54];
        A &= 0x01;
        A = (byte)(A << 1);
        X = A;
        A = Read(0x90B6 + X);
        R[0x00] = A;
        A = Read(0x90B7 + X);
        R[0x01] = A;
        A = 0x3F;
        R[0x302] = A;
        A = R[0x54];
        A &= 0x01;
        X = A;
        A = Read(0x90FA + X);
        R[0x303] = A;
        A = 0x04;
        R[0x304] = A;
        A = R[0x55];
        A = (byte)(A << 1);
        A = (byte)(A << 1);
        Y = A;
        X = 0x00;
    L9139:
        A = Read(Word(0x00) + Y);
        R[0x305 + X] = A;
        Y++;
        X++;
        if (X != 0x04) goto L9139;
        A = 0xFF;
        R[0x309] = A;
        R[0x55]++;
        Y = R[0x55];
        A = Read(0x90AE + Y);
        R[0x37] = A;
        C = Y >= 0x04;
        _n = _z = (byte)(Y - 0x04);
        if (Y != 0x04) goto L9167;
        R[0x54]++;
        A = R[0x54];
        A &= 0x01;
        Y = A;
        A = Read(0x9056 + Y);
        R[0x33] = A;
        A = Read(0x90FC + Y);
        _n = _z = A;
        R[0x55] = A;
    L9167:
        Back();
        return;
    }

    private void At_59173()
    {
        A = R[0x54];
        C = A >= 0x12;
        if (A != 0x12) goto L9194;
        A = 0x00;
        R[0x3F] = A;
        R[0x32] = A;
        R[0x33] = A;
        X = 0x02;
    L9183:
        A = Read(0x9168 + X);
        R[(byte)(0x38 + X)] = A;
        A = Read(0x916B + X);
        R[(byte)(0x3B + X)] = A;
        X--;
        if (X < 0x80) goto L9183;
        R[0x761]++;
        _n = _z = R[0x761];
        Back();
        return;
    L9194:
        A = R[0x54];
        C = A >= 0x10;
        if (A != 0x10) goto L91A5;
        Y = 0x04;
    L919C:
        A = Read(0x916E + Y);
        R[0x302 + Y] = A;
        Y--;
        if (Y < 0x80) goto L919C;
    L91A5:
        R[0x33]++;
        _n = _z = R[0x33];
        Back();
        return;
    }

    private void At_591A8()
    {
        A = R[0x37];
        if (A != 0) goto L91B3;
        Y = R[0x55];
        A = Read(0x90AE + Y);
        R[0x37] = A;
    L91B3:
        R[0x37]--;
        _n = _z = R[0x37];
        if (R[0x37] != 0) goto L921B;
        A = Read(0x90B6);
        R[0x00] = A;
        A = Read(0x90B7);
        R[0x01] = A;
        A = 0x3F;
        R[0x302] = A;
        A = 0x00;
        R[0x303] = A;
        A = 0x04;
        R[0x304] = A;
        A = R[0x55];
        A = (byte)(A << 1);
        A = (byte)(A << 1);
        Y = A;
        X = 0x00;
    L91D7:
        A = Read(Word(0x00) + Y);
        R[0x305 + X] = A;
        Y++;
        X++;
        if (X != 0x04) goto L91D7;
        A = 0x3F;
        R[0x309] = A;
        A = 0x08;
        R[0x30A] = A;
        A = 0x04;
        R[0x30B] = A;
        X = 0x00;
        A = R[0x55];
        A = (byte)(A << 1);
        A = (byte)(A << 1);
        A |= 0x20;
        Y = A;
    L91FA:
        A = Read(Word(0x00) + Y);
        R[0x30C + X] = A;
        Y++;
        X++;
        if (X != 0x04) goto L91FA;
        A = 0xFF;
        R[0x30C + X] = A;
        R[0x55]++;
        A = R[0x55];
        C = A >= 0x08;
        _n = _z = (byte)(A - 0x08);
        if (A != 0x08) goto L921B;
        A = 0x00;
        R[0x55] = A;
        A = Read(0x9057);
        _n = _z = A;
        R[0x33] = A;
    L921B:
        Back();
        return;
    }

    private void At_5921C()
    {
        A = 0x01;
        R[0x7A0] = A;
        A = 0x00;
        R[0x775] = A;
        R[0x776] = A;
        Y = 0x69;
    L922B:
        Write(0x0700 + Y, A);
        Y--;
        if (Y != 0) goto L922B;
        Y = 0xC0;
    L9233:
        Write(0x0700 + Y, A);
        Y++;
        if (Y != 0) goto L9233;
        Y = 0x0F;
    L923B:
        R[0x0E0 + Y] = A;
        Y--;
        _n = _z = Y;
        if (Y < 0x80) goto L923B;
        From(0x9243); At_7D293(); if (_to != 0x9243) return;
        R[0x76C]++;
        _n = _z = R[0x76C];
        Back();
        return;
    }

    private void At_59248()
    {
        From(0x924A); At_58C8B(); if (_to != 0x924A) return;
        A = R[0xF7];
        A &= 0x10;
        _n = _z = A;
        if (A == 0) goto L9254;
        R[0x761]++;
        _n = _z = R[0x761];
    L9254:
        Back();
        return;
    }

    private void CodeRts_595AD()
    {
        Back();
        return;
    }

    private void EnemyRoutines2BubbleSlowOrFast_5962C()
    {
        A = 0x02;
        R[0x02] = A;
        A = R[0x12];
        A &= 0x03;
        R[0x03] = A;
        X = 0x5A;
        _n = _z = X;
        At_7EF03();
        return;
    }

    private void EnemyInitRoutinesRa_5963B()
    {
        A = R[0x29];
        Sub(0x30);
        R[(byte)(0x2A + X)] = A;
        Y = R[0x5F];
        A = R[0x72C];
        Add(Read(0x965E + Y));
        R[(byte)(0x4E + X)] = A;
        A = R[0x72A];
        Add(0x00);
        R[(byte)(0x3C + X)] = A;
        A = Read(0x9660 + Y);
        _n = _z = A;
        R[(byte)(0x71 + X)] = A;
        From(0x9659); At_7DAC7(); if (_to != 0x9659) return;
        R[(byte)(0xAF + X)] = A;
        DetermineEnemyFacingDirectionRelativeToLink_7DC91();
        return;
    }

    private void EnemyRoutines1Ra_59667()
    {
        A = R[0xC9];
        A &= 0x0C;
        _n = _z = A;
        if (A == 0) goto L9670;
        From(0x966F); EnemyInitRoutinesRa_5963B(); if (_to != 0x966F) return;
    L9670:
        From(0x9672); EnemyStopsWhenHit_7DA02(); if (_to != 0x9672) return;
        A = R[(byte)(0xAF + X)];
        A &= 0x01;
        Y = A;
        A = R[0x57E + X];
        C = false;
        Add(Read(0x9663 + Y));
        R[0x57E + X] = A;
        T = Read(0x9665 + Y);
        C = A >= T;
        _n = _z = (byte)(A - T);
        if (_z != 0) goto L9689;
        R[(byte)(0xAF + X)]++;
        _n = _z = R[(byte)(0xAF + X)];
    L9689:
        From(0x968B); SimpleVerticalMovement_7DEC8(); if (_to != 0x968B) return;
        From(0x968E); SimpleHorizontalMovement_7DEB8(); if (_to != 0x968E) return;
        From(0x9691); At_7DE40(); if (_to != 0x9691) return;
        LinkCollisionDetection_7D6C1();
        return;
    }

    private void EnemyRoutines2Ra_59695()
    {
        X = 0x4A;
        A = R[0x02];
        A ^= 0x03;
        _n = _z = A;
        R[0x02] = A;
        At_7F0D7();
        return;
    }

    private void EnemyRoutines2FireRopeJumpingOrMoving_596A0()
    {
        A = 0x46;
        _n = _z = A;
        At_7F0CC();
        return;
    }

    private void EnemyRoutines2GiantBot_596A5()
    {
        Y = 0x50;
        A = 0x02;
        R[0x02] = A;
        X = 0x3C;
        _n = _z = X;
        From(0x96AF); At_7F1F4(); if (_to != 0x96AF) return;
        From(0x96B2); At_7F0D7(); if (_to != 0x96B2) return;
        A = R[0xC9];
        Push(A);
        A = (byte)(A << 1);
        A = (byte)(A << 1);
        A &= 0x0F;
        R[0xC9] = A;
        A = R[(byte)(0x2A + X)];
        R[0x00] = A;
        A = R[0x01];
        C = false;
        Add(0x10);
        R[0x01] = A;
        R[0x02]--;
        X = 0x3C;
        _n = _z = X;
        From(0x96CD); At_7F1F4(); if (_to != 0x96CD) return;
        A = R[0x00];
        C = true;
        Sub(R[0xD9]);
        _n = _z = A;
        From(0x96D5); At_7F0D7(); if (_to != 0x96D5) return;
        A = R[(byte)(0x2A + X)];
        R[0x270] = A;
        R[0x278] = A;
        AddOnly(0x10);
        R[0x274] = A;
        R[0x27C] = A;
        A = R[0x12];
        A &= 0x10;
        A = (byte)(A >> 1);
        A = (byte)(A >> 1);
        A = (byte)(A >> 1);
        C = (A & 1) != 0;
        A = (byte)(A >> 1);
        R[0x05] = A;
        AddOnly(R[0xCD]);
        C = true;
        SubOnly(0x08);
        R[0x273] = A;
        R[0x277] = A;
        A = R[0xCD];
        C = false;
        AddOnly(0x20);
        C = true;
        SubOnly(R[0x05]);
        R[0x27B] = A;
        R[0x27F] = A;
        A = 0xF0;
        R[0x271] = A;
        R[0x279] = A;
        A = 0xF6;
        R[0x275] = A;
        R[0x27D] = A;
        A = R[0x252];
        R[0x272] = A;
        R[0x276] = A;
        A |= 0x40;
        R[0x27A] = A;
        R[0x27E] = A;
        A = R[(byte)(0x4E + X)];
        Push(A);
        C = true;
        Sub(0x08);
        R[(byte)(0x4E + X)] = A;
        A = R[(byte)(0x3C + X)];
        Push(A);
        Sub(0x00);
        R[(byte)(0x3C + X)] = A;
        X++;
        Y = 0x01;
        _n = _z = Y;
        From(0x973E); At_7F2D3(); if (_to != 0x973E) return;
        X = R[0x10];
        A &= 0x84;
        if (A == 0) goto L975A;
        if (A < 0x80) goto L974F;
        Y = 0xF8;
        R[0x270] = Y;
        R[0x274] = Y;
    L974F:
        C = (A & 0x80) != 0;
        A = (byte)(A << 1);
        if (A == 0) goto L975A;
        Y = 0xF8;
        R[0x278] = Y;
        R[0x27C] = Y;
    L975A:
        A = Pull();
        R[(byte)(0x3C + X)] = A;
        A = Pull();
        R[(byte)(0x4E + X)] = A;
        A = Pull();
        _n = _z = A;
        R[0xC9] = A;
        Back();
        return;
    }

    private void At_59764()
    {
        A = R[0x12];
        C = (A & 1) != 0;
        A = (byte)(A >> 1);
        _n = _z = A;
        if (C) goto L9795;
        From(0x976B); SpawnNewProjectile_7DBCE(); if (_to != 0x976B) return;
        if (C) goto L9795;
        A = 0x0C;
        R[0x087 + Y] = A;
        A = R[0x51B + X];
        A &= 0x1F;
        Add(R[(byte)(0x2A + X)]);
        Sub(0x06);
        R[0x030 + Y] = A;
        A = R[0x51C + X];
        A &= 0x0F;
        Sub(0x08);
        Add(R[(byte)(0x4E + X)]);
        R[0x054 + Y] = A;
        A = R[(byte)(0x3C + X)];
        R[0x042 + Y] = A;
        A = 0x10;
        _n = _z = A;
        R[0x077 + Y] = A;
    L9795:
        Back();
        return;
    }

    private void EnemyInitRoutinesDarkLinkBattleTrigger_59796()
    {
        A = 0x23;
        R[0xA1] = A;
        A = 0x08;
        R[0xC2] = A;
        A = R[(byte)(0x4E + X)];
        R[0x4E] = A;
        A = R[(byte)(0x2A + X)];
        R[0x2A] = A;
        A = R[(byte)(0x3C + X)];
        R[0x3C] = A;
        A = 0x02;
        R[0x753] = A;
        A = (byte)(A >> 1);
        R[0x1A] = A;
        R[0xB6] = A;
        C = (A & 1) != 0;
        A = (byte)(A >> 1);
        R[(byte)(0xB6 + X)] = A;
        R[0x61] = A;
        R[0x62] = A;
        R[0x63] = A;
        R[0x64] = A;
        A = R[(byte)(0xBC + X)];
        _n = _z = A;
        R[0xBC] = A;
        Back();
        return;
    }

    private void EnemyRoutines1DarkLinkBattleTrigger_597C6()
    {
        From(0x97C8); At_5A4C4(); if (_to != 0x97C8) return;
        A = R[0x63];
        _n = _z = A;
        From(0x97CD);
        PullAddrFromTableFollowingThisJSRWithIndexOfAThe_7D385();
        return;
    }

    private void At_597DE()
    {
        R[0xAF]++;
        _n = _z = R[0xAF];
        From(0x97E2); Display_7EF11(); if (_to != 0x97E2) return;
        A = R[0x72A];
        _n = _z = A;
        if (A == 0) { At_5980C(); return; }
        R[0x728]++;
        A = 0x00;
        R[0x70] = A;
        A = R[0xA7];
        A &= 0x04;
        _n = _z = A;
        if (A == 0) { At_5980C(); return; }
        A = 0xA0;
        R[0x29] = A;
        A = 0x03;
        R[0x80] = A;
        A = (byte)(A >> 1);
        R[0x9F] = A;
        C = (A & 0x80) != 0;
        A = (byte)(A << 1);
        R[0xA0] = A;
        A = 0xFF;
        _n = _z = A;
        At_59805(); return;
    }

    private void At_59805()
    {
        R[0xDE]++;
        _n = _z = R[0xDE];
        At_59807(); return;
    }

    private void At_59807()
    {
        R[0x504] = A;
        At_5980A(); return;
    }

    private void At_5980A()
    {
        R[0x63]++;
        _n = _z = R[0x63];
        At_5980C(); return;
    }

    private void At_5980C()
    {
        Back();
        return;
    }

    private void At_5980D()
    {
        A = R[0x504];
        if (A != 0) goto L982C;
        A = 0xC0;
        R[0x74B] = A;
        A = 0x04;
        R[0xEC] = A;
        A = 0x14;
        R[0x751] = A;
        A = R[0x4D];
        R[0x4E] = A;
        A = R[0x29];
        R[0x2A] = A;
        A = 0xFF;
        _n = _z = A;
        if (A != 0) { At_59807(); return; }
    L982C:
        C = A >= 0x50;
        _n = _z = (byte)(A - 0x50);
        if (A < 0x50) { At_5980C(); return; }
        C = A >= 0xC0;
        if (A >= 0xC0) goto L9839;
        C = (A & 1) != 0;
        A = (byte)(A >> 1);
        _n = _z = A;
        if (!C) { At_5980C(); return; }
        if (C) goto L983B;
    L9839:
        R[(byte)(0xAF + X)]++;
        _n = _z = R[(byte)(0xAF + X)];
    L983B:
        Display_7EF11();
        return;
    }

    private void At_5983E()
    {
        A = R[0x74B];
        C = A >= 0x81;
        _n = _z = (byte)(A - 0x81);
        if (A != 0x81) { At_59852(); return; }
        A = 0x0D;
        _n = _z = A;
        At_59847(); return;
    }

    private void At_59847()
    {
        R[0x725] = A;
        A = 0x80;
        R[0xEB] = A;
        A = 0x04;
        _n = _z = A;
        R[0xEC] = A;
        At_59852(); return;
    }

    private void At_59852()
    {
        A = R[0x504];
        C = A >= 0x80;
        _n = _z = (byte)(A - 0x80);
        if (A < 0x80) goto L9864;
        if (A != 0x80) { At_5980C(); return; }
        A = 0xFC;
        R[0x57E] = A;
        A = 0x13;
        _n = _z = A;
        R[0x71] = A;
    L9864:
        From(0x9866); At_59A0F(); if (_to != 0x9866) return;
        A = R[0x2A];
        C = A >= 0xA0;
        if (A < 0xA0) goto L9874;
        R[0x63]++;
        A = 0x70;
        R[0x505] = A;
    L9874:
        A = 0x0A;
        _n = _z = A;
        R[0x81] = A;
        At_59A77();
        return;
    }

    private void At_5987B()
    {
        Y = R[0x505];
        if (Y == 0) goto L988E;
        Y--;
        if (Y != 0) goto L9887;
        A = 0x40;
        R[0xEB] = A;
    L9887:
        A = 0x06;
        _n = _z = A;
        R[0x81] = A;
        At_59A77();
        return;
    L988E:
        A = R[0x7FB];
        if (A != 0) goto L9897;
        A = 0x40;
        R[0xEB] = A;
    L9897:
        R[0xDE] = Y;
        A = 0x01;
        _n = _z = A;
        From(0x989D); At_5A4E9(); if (_to != 0x989D) return;
        A = R[0x50D];
        _n = _z = A;
        if (A == 0) goto L98D3;
        if (A < 0x80) goto L98AD;
        A &= 0x0F;
        if (A != 0) goto L98AD;
        A = 0x01;
        R[0xE9] = A;
    L98AD:
        A = 0x0A;
        _n = _z = A;
        R[0x81] = A;
        From(0x98B3); At_59A0F(); if (_to != 0x98B3) return;
        A = R[0x2A];
        C = A >= 0xF0;
        _n = _z = (byte)(A - 0xF0);
        if (A < 0xF0) goto L98D0;
        A = 0xB0;
        R[0x74B] = A;
        A = 0x04;
        R[0xEC] = A;
        A = 0x0F;
        R[0x751] = A;
        A = 0x80;
        R[0xEB] = A;
        C = (A & 1) != 0;
        A = (byte)(A >> 1);
        _n = _z = A;
        From(0x98CF); At_59807(); if (_to != 0x98CF) return;
    L98D0:
        At_59A77();
        return;
    L98D3:
        From(0x98D5); DarkLinkAIMovementMaybe0_598EB(); if (_to != 0x98D5) return;
        From(0x98D8); At_599A4(); if (_to != 0x98D8) return;
        From(0x98DB); At_599B8(); if (_to != 0x98DB) return;
        From(0x98DE); At_59A50(); if (_to != 0x98DE) return;
        From(0x98E1); At_59A77(); if (_to != 0x98E1) return;
        From(0x98E4); At_59A8D(); if (_to != 0x98E4) return;
        From(0x98E7); At_7E4D9(); if (_to != 0x98E7) return;
        LinkCollisionDetection_7D6C1();
        return;
    }

    private void DarkLinkAIMovementMaybe0_598EB()
    {
        A = R[0x4E];
        Sub(R[0x4D]);
        if (A < 0x80) goto L98F3;
        A ^= 0xFF;
    L98F3:
        Add(0x03);
        A = (byte)(A >> 1);
        A = (byte)(A >> 1);
        A = (byte)(A >> 1);
        A = (byte)(A >> 1);
        C = A >= 0x06;
        _n = _z = (byte)(A - 0x06);
        if (A >= 0x06) goto L990C;
        From(0x98FF);
        PullAddrFromTableFollowingThisJSRWithIndexOfAThe_7D385();
        return;
    L990C:
        A = 0x01;
        _n = _z = A;
        R[0x18] = A;
        Back();
        return;
    }

    private void At_59911()
    {
        A = R[0x62];
        _n = _z = A;
        if (A != 0) { At_5994E(); return; }
        A = R[0xF5];
        A &= 0x40;
        if (A == 0) goto L994F;
        A = R[0x17];
        R[0x18] = A;
        A = R[0x51B];
        A &= 0x07;
        _n = _z = A;
        if (A != 0) goto L994F;
        R[0x3E7] = A;
        R[0x401] = A;
        At_5992C(); return;
    L994F:
        A = R[0x51D];
        A &= 0x03;
        _n = _z = A;
        if (A != 0) goto L9964;
        From(0x9958); DetermineEnemyFacingDirectionRelativeToLink_7DC91(); if (_to != 0x9958) return;
        A = Y;
        A ^= 0x01;
        R[0x61] = A;
        A = 0x10;
        _n = _z = A;
        R[0x506] = A;
        Back();
        return;
    L9964:
        Y = R[0x401];
        Y--;
        C = Y >= 0x02;
        _n = _z = (byte)(Y - 0x02);
        if (Y < 0x02) goto L9988;
        A = R[0x2A];
        C = A >= R[0x29];
        _n = _z = (byte)(A - R[0x29]);
        if (A < R[0x29]) goto L9988;
        A = R[0x17];
        A ^= 0x01;
        R[0x18] = A;
        A = 0x01;
        R[0x401] = A;
        A = (byte)(A >> 1);
        R[0x71] = A;
        A = 0x20;
        R[0xED] = A;
        C = (A & 1) != 0;
        A = (byte)(A >> 1);
        _n = _z = A;
        R[0x504] = A;
    L9988:
        Back();
        return;
    }

    private void At_59925()
    {
        A &= 0x8D;
        _n = _z = A;
        Lost(0x9927); return;
    }

    private void At_5992C()
    {
        Y = 0x00;
        A = R[0xCD];
        Add(0x0C);
        if (A < 0x80) goto L9935;
        Y++;
    L9935:
        A = R[0x51C];
        A &= 0x03;
        if (A != 0) goto L993E;
        Y++;
        Y++;
    L993E:
        A = Read(0x999E + Y);
        R[0x71] = A;
        A = 0xFC;
        R[0x57E] = A;
        A = 0x01;
        _n = _z = A;
        R[0x62] = A;
        R[0x18] = A;
        At_5994E(); return;
    }

    private void At_5994E()
    {
        Back();
        return;
    }

    private void At_59989()
    {
        A = R[0x62];
        _n = _z = A;
        if (A != 0) goto L999D;
        A = R[0x12];
        A &= 0xC0;
        _n = _z = A;
        if (A == 0) goto L999D;
        From(0x9995); DetermineEnemyFacingDirectionRelativeToLink_7DC91(); if (_to != 0x9995) return;
        R[0x61] = Y;
        A = 0x02;
        _n = _z = A;
        R[0x506] = A;
    L999D:
        Back();
        return;
    }

    private void At_599A4()
    {
        A = R[0x506];
        if (A == 0) goto L99B1;
        Y = R[0x61];
        A = Read(0x99A2 + Y);
        _n = _z = A;
        R[0x71] = A;
        Back();
        return;
    L99B1:
        A = R[0x62];
        _n = _z = A;
        if (A != 0) goto L99B7;
        R[0x71] = A;
    L99B7:
        Back();
        return;
    }

    private void At_599B8()
    {
        From(0x99BA); At_59A0F(); if (_to != 0x99BA) return;
        A = R[0x2A];
        C = A >= 0xA0;
        _n = _z = (byte)(A - 0xA0);
        if (A < 0xA0) goto L99CC;
        From(0x99C3); FloorYPosition_7DAC1(); if (_to != 0x99C3) return;
        R[0x62] = A;
        A = 0xA0;
        _z = A;
        R[0x2A] = A;
        if (_z != 0) goto L99E2;
    L99CC:
        A = R[0x17];
        R[0x18] = A;
        A = 0x06;
        Y = R[0x57E];
        _n = _z = Y;
        if (Y >= 0x80) goto L99D9;
        A = 0x02;
        _n = _z = A;
    L99D9:
        R[0x81] = A;
        Back();
        return;
    L99E2:
        A = R[0x71];
        _n = _z = A;
        if (A == 0) goto L9A05;
        At_599E6(); return;
    L9A05:
        A = 0x03;
        Y = R[0x18];
        _n = _z = Y;
        if (Y != 0) goto L9A0C;
        C = (A & 0x80) != 0;
        A = (byte)(A << 1);
        _n = _z = A;
    L9A0C:
        R[0x81] = A;
        Back();
        return;
    }

    private void At_599E6()
    {
        Y = R[0x64];
        A = R[0x12];
        A &= 0x03;
        if (A != 0) goto L99F6;
        R[0x64]++;
        if (Y != 0x02) goto L99F6;
        R[0x64] = A;
    L99F6:
        A = R[0x60];
        C = A >= R[0xA0];
        if (A == R[0xA0]) goto L99FF;
        Y++;
        Y++;
        Y++;
    L99FF:
        A = Read(0x99DC + Y);
        _n = _z = A;
        R[0x81] = A;
        At_59A04(); return;
    }

    private void At_59A04()
    {
        Back();
        return;
    }

    private void At_59A0F()
    {
        From(0x9A11); DetermineEnemyFacingDirectionRelativeToLink_7DC91(); if (_to != 0x9A11) return;
        A = R[0x60];
        R[0xA0] = A;
        Y = 0x01;
        A = R[0x71];
        if (A < 0x80) goto L9A1D;
        Y++;
    L9A1D:
        R[0x60] = Y;
        A = R[0xC9];
        A &= 0x09;
        _n = _z = A;
        if (A == 0) goto L9A3C;
        Y = R[0x62];
        if (Y != 0) goto L9A33;
        Push(A);
        A = 0x03;
        _n = _z = A;
        R[0x51C] = A;
        From(0x9A31); At_5992C(); if (_to != 0x9A31) return;
        A = Pull();
    L9A33:
        A = (byte)(A >> 1);
        A = (byte)(A >> 1);
        A = (byte)(A >> 1);
        Y = A;
        Y++;
        C = Y >= R[0x60];
        _n = _z = (byte)(Y - R[0x60]);
        if (Y == R[0x60]) goto L9A3F;
    L9A3C:
        From(0x9A3E); SimpleHorizontalMovement_7DEB8(); if (_to != 0x9A3E) return;
    L9A3F:
        A = 0x3C;
        R[0x00] = A;
        A = 0x04;
        _n = _z = A;
        R[0x02] = A;
        At_7DECE();
        return;
    }

    private void At_59A50()
    {
        Y = R[0x401];
        _n = _z = Y;
        if (Y == 0) goto L9A76;
        A = R[0x504];
        if (A != 0) goto L9A6A;
        R[0x401]++;
        C = Y >= 0x03;
        _n = _z = (byte)(Y - 0x03);
        if (Y != 0x03) goto L9A65;
        R[0x401] = A;
        Back();
        return;
    L9A65:
        A = 0x08;
        R[0x504] = A;
    L9A6A:
        A = R[0x18];
        if (A != 0) goto L9A71;
        Y++;
        Y++;
        Y++;
    L9A71:
        A = Read(0x9A49 + Y);
        _n = _z = A;
        R[0x81] = A;
    L9A76:
        Back();
        return;
    }

    private void At_59A77()
    {
        Y = 0x01;
        R[0x11] = Y;
        A = 0x50;
        _n = _z = A;
        R[0x91] = A;
        From(0x9A81); At_7EC02(); if (_to != 0x9A81) return;
        X = R[0x10];
        _n = _z = X;
        Back();
        return;
    }

    private void At_59A8D()
    {
        A = R[0x62];
        A |= R[0x479];
        A |= R[0x509];
        _n = _z = A;
        if (A != 0) goto L9AF4;
        From(0x9A99); At_7E9A2(); if (_to != 0x9A99) return;
        Y = R[0xA0];
        A = R[0xCD];
        Add(0x08);
        Add(Read(0x9A84 + Y));
        R[0x04] = A;
        A = 0x06;
        R[0x06] = A;
        Y = R[0x18];
        A = R[0x2A];
        Add(Read(0x9A87 + Y));
        R[0x05] = A;
        A = 0x09;
        _n = _z = A;
        R[0x07] = A;
        From(0x9AB8); IdemMaybe_7E9F9(); if (_to != 0x9AB8) return;
        if (C) goto L9AF5;
        From(0x9ABD); At_7E942(); if (_to != 0x9ABD) return;
        Y = R[0x18];
        A = R[0x2A];
        R[0x05] = A;
        A = 0x1D;
        _n = _z = A;
        R[0x07] = A;
        From(0x9ACA); IdemMaybe_7E9F9(); if (_to != 0x9ACA) return;
        if (!C) goto L9B07;
        Y = 0x00;
        R[0x401] = Y;
        Y--;
        R[0xC2]--;
        _n = _z = R[0xC2];
        if (R[0xC2] == 0) goto L9ADE;
        A = 0x38;
        R[0x509] = A;
        Y = 0x18;
        _n = _z = Y;
    L9ADE:
        R[0x50D] = Y;
        From(0x9AE3); DetermineEnemyFacingDirectionRelativeToLink_7DC91(); if (_to != 0x9AE3) return;
        A = Read(0x9A8B + Y);
        R[0x71] = A;
        A = 0xFD;
        R[0x57E] = A;
        A = 0x01;
        _n = _z = A;
        R[0xE9] = A;
        R[0x62] = A;
    L9AF4:
        Back();
        return;
    L9AF5:
        A = 0x00;
        _n = _z = A;
        R[0x0B] = A;
        From(0x9AFB); At_7E371(); if (_to != 0x9AFB) return;
        A = R[0x70];
        A ^= 0xFF;
        R[0x71] = A;
        A = 0x02;
        _n = _z = A;
        R[0xEC] = A;
    L9B06:
        Back();
        return;
    L9B07:
        From(0x9B09); At_7E9D8(); if (_to != 0x9B09) return;
        Y = 0x00;
        A = R[0x47F];
        Push(A);
        C = A >= R[0xCD];
        if (A >= R[0xCD]) goto L9B15;
        Y++;
    L9B15:
        A = Pull();
        Add(Read(0x9A89 + Y));
        R[0x04] = A;
        A = 0x0E;
        R[0x06] = A;
        A = R[0x481];
        Add(0x03);
        R[0x05] = A;
        A = 0x02;
        _n = _z = A;
        R[0x07] = A;
        From(0x9B2C); IdemMaybe_7E9F9(); if (_to != 0x9B2C) return;
        if (C) goto L9AF5;
        From(0x9B31); At_7E975(); if (_to != 0x9B31) return;
        From(0x9B34); IdemMaybe_7E9F9(); if (_to != 0x9B34) return;
        if (!C) goto L9B06;
        LinkHitRoutine_7E2EF();
        return;
    }

    private void At_59B3A()
    {
        A = R[0x74B];
        C = A >= 0x81;
        if (A != 0x81) goto L9B46;
        A = 0x0E;
        R[0x725] = A;
    L9B46:
        A = R[0x479];
        A |= R[0x504];
        _n = _z = A;
        if (A != 0) { At_59B73(); return; }
        A = 0x80;
        _n = _z = A;
        At_59805();
        return;
    }

    private void At_59B53()
    {
        A = 0x03;
        R[0x80] = A;
        Y = R[0x504];
        _n = _z = Y;
        if (Y != 0) { At_59B73(); return; }
        C = (A & 1) != 0;
        A = (byte)(A >> 1);
        R[0x9F] = A;
        R[0x3B] = A;
        R[0x3C] = A;
        A = R[0x4D];
        Add(0x0B);
        C = A >= 0x6C;
        _n = _z = (byte)(A - 0x6C);
        if (A == 0x6C) { At_59B81(); return; }
        R[0x4D]--;
        _n = _z = R[0x4D];
        if (C) { At_59B73(); return; }
        R[0x4D]++;
        R[0x4D]++;
        _n = _z = R[0x4D];
        At_59B73(); return;
    }

    private void At_59B73()
    {
        Back();
        return;
    }

    private void At_59B81()
    {
        A = 0x0D;
        _n = _z = A;
        At_59B83(); return;
    }

    private void At_59B83()
    {
        R[0x512] = A;
        At_59B86(); return;
    }

    private void At_59B86()
    {
        A = 0x7C;
        R[0x4E] = A;
        A = 0xB0;
        _n = _z = A;
        R[0x2A] = A;
        At_5980A();
        return;
    }

    private void At_59B91()
    {
        goto L9B91;
    L9B74:
        A = 0xC0;
        R[0x74B] = A;
        A = 0x20;
        R[0xEB] = A;
        A = 0x15;
        _n = _z = A;
        if (A != 0) { At_59B83(); return; }
        At_59B81(); return;
    L9B91:
        A = R[0x512];
        C = A >= 0x02;
        if (A == 0x02) goto L9B74;
        C = A >= 0x09;
        _n = _z = (byte)(A - 0x09);
        if (A >= 0x09) { At_59B73(); return; }
        C = A >= 0x06;
        _n = _z = (byte)(A - 0x06);
        if (A < 0x06) goto L9BA5;
        A = R[0x12];
        C = (A & 1) != 0;
        A = (byte)(A >> 1);
        _n = _z = A;
        if (!C) { At_59B73(); return; }
    L9BA5:
        Display_7EF11();
        return;
    }

    private void At_59BA8()
    {
        A = 0x02;
        R[0x9F] = A;
        Y = R[0x512];
        if (Y == 0) goto L9BBA;
        A = 0x0B;
        R[0x80] = A;
        R[0xAF]++;
        _n = _z = R[0xAF];
        Display_7EF11();
        return;
    L9BBA:
        A = 0x03;
        R[0x76C] = A;
        A = 0x00;
        Write(0x2001, A);
        R[0x726]++;
        _n = _z = R[0x726];
        Back();
        return;
    }

    private void At_59BC8()
    {
        From(0x9BCA); At_7EA1C(); if (_to != 0x9BCA) return;
        At_59BCB(); return;
    }

    private void At_59BCB()
    {
        if (!C) { At_59C45(); return; }
        A = 0xF4;
        _n = _z = A;
        R[(byte)(0x87 + X)] = A;
        Back();
        return;
    }

    private void At_59BD2()
    {
        Y = 0x02;
        A = R[(byte)(0x77 + X)];
        if (A >= 0x80) goto L9BD9;
        Y--;
    L9BD9:
        A = Y;
        C = A >= R[(byte)(0x66 + X)];
        _n = _z = (byte)(A - R[(byte)(0x66 + X)]);
        if (A != R[(byte)(0x66 + X)]) { At_59C42(); return; }
        At_59C3D();
        return;
    }

    private void At_59BE1()
    {
        From(0x9BE3); At_7EA18(); if (_to != 0x9BE3) return;
        if (!C) { At_59C45(); return; }
        A = R[0xED];
        A |= 0x40;
        R[0xED] = A;
        A = R[(byte)(0x30 + X)];
        A &= 0xF0;
        R[(byte)(0x30 + X)] = A;
        A = R[0x45E + X];
        if (A != 0) goto L9C23;
        R[(byte)(0x77 + X)] = A;
        Y = 0x30;
        A = R[0x51B + X];
        A &= 0x03;
        if (A != 0) goto L9C15;
        Y = 0xF0;
        A = R[0xCE];
        C = A >= R[0xCC];
        A = 0x02;
        if (C) goto L9C0F;
        C = (A & 1) != 0;
        A = (byte)(A >> 1);
        Y = 0x10;
    L9C0F:
        R[(byte)(0x66 + X)] = A;
        R[(byte)(0x77 + X)] = Y;
        Y = 0xFF;
    L9C15:
        A = Y;
        R[0x44C + X] = A;
        R[0x45E + X]++;
        A = 0xF0;
        _n = _z = A;
        R[0x584 + X] = A;
        if (_z != 0) { At_59C45(); return; }
    L9C23:
        A = R[0x44C + X];
        _n = _z = A;
        if (A == 0) { At_59C5B(); return; }
        R[0x44C + X]--;
        _n = _z = R[0x44C + X];
        if (R[0x44C + X] == 0) { At_59C5B(); return; }
        A &= 0x07;
        _n = _z = A;
        if (A != 0) { At_59C3D(); return; }
        A = R[(byte)(0x77 + X)];
        _n = _z = A;
        if (A == 0) { At_59C3D(); return; }
        if (A < 0x80) goto L9C3B;
        R[(byte)(0x77 + X)]++;
        R[(byte)(0x77 + X)]++;
    L9C3B:
        R[(byte)(0x77 + X)]--;
        _n = _z = R[(byte)(0x77 + X)];
        At_59C3D(); return;
    }

    private void At_59C3D()
    {
        A = 0xFE;
        _n = _z = A;
        R[0x584 + X] = A;
        At_59C42(); return;
    }

    private void At_59C42()
    {
        R[0x584 + X]++;
        _n = _z = R[0x584 + X];
        At_59C45(); return;
    }

    private void At_59C45()
    {
        R[0x584 + X]++;
        _n = _z = R[0x584 + X];
        At_59C48(); return;
    }

    private void At_59C48()
    {
        From(0x9C4A); At_7DED4(); if (_to != 0x9C4A) return;
        A = R[0xCA];
        A &= 0xFC;
        _n = _z = A;
        if (A == 0) goto L9C60;
        A &= 0xF0;
        _n = _z = A;
        if (A != 0) { At_59C5B(); return; }
        A = R[(byte)(0x87 + X)];
        C = A >= 0x07;
        _n = _z = (byte)(A - 0x07);
        if (A == 0x07) { At_59C5F(); return; }
        At_59C5B(); return;
    L9C60:
        From(0x9C62); At_59C99(); if (_to != 0x9C62) return;
        From(0x9C65); At_7E48A(); if (_to != 0x9C65) return;
        At_7E3B9();
        return;
    }

    private void At_59C5B()
    {
        A = 0x00;
        _n = _z = A;
        R[(byte)(0x87 + X)] = A;
        At_59C5F(); return;
    }

    private void At_59C5F()
    {
        Back();
        return;
    }

    private void At_59C69()
    {
        R[(byte)(0x77 + X)]--;
        _n = _z = R[(byte)(0x77 + X)];
        if (R[(byte)(0x77 + X)] == 0) { At_59C5B(); return; }
        Y = R[(byte)(0x97 + X)];
        A = R[(byte)(0x30 + X)];
        R[0x00] = A;
        A = 0x02;
        R[0x02] = A;
        A = (byte)(A >> 1);
        R[0x03] = A;
        C = (A & 1) != 0;
        A = (byte)(A >> 1);
        R[0xC9] = A;
        A = R[(byte)(0x54 + X)];
        Sub(R[0x72C]);
        R[0x01] = A;
        A = R[(byte)(0x77 + X)];
        X = 0x00;
        C = A >= 0x08;
        _n = _z = (byte)(A - 0x08);
        if (A >= 0x08) goto L9C8E;
        X = 0x02;
        _n = _z = X;
    L9C8E:
        From(0x9C90); At_7F0C6(); if (_to != 0x9C90) return;
        A = 0x41;
        _n = _z = A;
        R[0x1FE + Y] = A;
        Back();
        return;
    }

    private void At_59C99()
    {
        A = R[(byte)(0x87 + X)];
        Push(A);
        C = (A & 0x80) != 0;
        A = (byte)(A << 1);
        Y = A;
        A = Read(0x6EC0 + Y);
        R[0x0E] = A;
        A = Read(0x6EC1 + Y);
        R[0x0F] = A;
        Y = R[(byte)(0x97 + X)];
        A = R[(byte)(0x30 + X)];
        R[0x200 + Y] = A;
        A = R[0xCE];
        R[0x203 + Y] = A;
        A = Pull();
        Y = A;
        A = Read(0x6EAD + Y);
        Push(A);
        A = Read(0x6EB6 + Y);
        Y = R[(byte)(0x66 + X)];
        A |= Read(0x9C96 + Y);
        Y = R[(byte)(0x97 + X)];
        R[0x202 + Y] = A;
        A = Pull();
        _n = _z = A;
        R[0x201 + Y] = A;
        Go(Word(0x0E));
        return;
    }

    private void At_59CCE()
    {
        From(0x9CD0); At_59D18(); if (_to != 0x9CD0) return;
        A = R[0x45E + X];
        _n = _z = A;
        if (A == 0) goto L9CFA;
        Y = R[0x44C + X];
        C = Y >= 0x20;
        if (Y >= 0x20) goto L9CEB;
        A = R[0x12];
        A &= 0x02;
        if (A == 0) goto L9CEB;
        Y = R[(byte)(0x97 + X)];
        A = 0xF8;
        _n = _z = A;
        R[0x200 + Y] = A;
        Back();
        return;
    L9CEB:
        Y = R[(byte)(0x97 + X)];
        A = R[0x202 + Y];
        A &= 0x43;
        R[0x202 + Y] = A;
        A = 0x52;
        _n = _z = A;
        R[0x201 + Y] = A;
    L9CFA:
        Back();
        return;
    }

    private void At_59CFB()
    {
        A = R[0x12];
        A &= 0x03;
        A |= R[0x202 + Y];
        _n = _z = A;
        R[0x202 + Y] = A;
        Back();
        return;
    }

    private void At_59D06()
    {
        A = R[(byte)(0x66 + X)];
        C = (A & 1) != 0;
        A = (byte)(A >> 1);
        A = 0x00;
        A = (byte)(A >> 1 | (C ? 0x80 : 0));
        Push(A);
        A = R[0x12];
        A = (byte)(A >> 1);
        A = (byte)(A >> 1);
        C = (A & 1) != 0;
        A = (byte)(A >> 1);
        A = Pull();
        _c = (A & 1) != 0;
        A = (byte)(A >> 1 | (C ? 0x80 : 0));
        C = _c;
        A |= 0x01;
        _n = _z = A;
        if (A != 0) { At_59D22(); return; }
        At_59D18(); return;
    }

    private void At_59D18()
    {
        A = R[0x12];
        A = (byte)(A << 1);
        A = (byte)(A << 1);
        A = (byte)(A << 1);
        C = true;
        A = (byte)(A << 1 | (C ? 1 : 0));
        C = (A & 0x80) != 0;
        A = (byte)(A << 1);
        A &= 0xC3;
        _n = _z = A;
        At_59D22(); return;
    }

    private void At_59D22()
    {
        R[0x202 + Y] = A;
        Back();
        return;
    }

    private void EnemyRoutines1Fokka_59D2C()
    {
        From(0x9D2E); Display_7EF11(); if (_to != 0x9D2E) return;
        A = R[(byte)(0x81 + X)];
        _n = _z = A;
        if (A == 0) goto L9D77;
        A &= 0x01;
        _n = _z = A;
        if (A != 0) goto L9D5A;
        From(0x9D39); SpawnNewProjectile_7DBCE(); if (_to != 0x9D39) return;
        A = Y;
        _n = _z = A;
        if (A >= 0x80) goto L9D57;
        A = 0x05;
        R[0x087 + Y] = A;
        A = R[(byte)(0x81 + X)];
        A = (byte)(A >> 1);
        A &= 0x01;
        X = A;
        A = Read(0x9D28 + X);
        X = R[0x10];
        C = false;
        Add(R[(byte)(0x2A + X)]);
        R[0x030 + Y] = A;
        A = 0x00;
        _n = _z = A;
        R[(byte)(0x81 + X)] = A;
    L9D57:
        From(0x9D59); At_7E563(); if (_to != 0x9D59) return;
    L9D5A:
        A = R[0x504 + X];
        _n = _z = A;
        if (A != 0) goto L9D70;
        R[(byte)(0x81 + X)]++;
        A = R[(byte)(0x81 + X)];
        C = A >= 0x03;
        if (A == 0x03) goto L9D73;
        C = A >= 0x05;
        if (A >= 0x05) goto L9D73;
        A = 0x10;
        _n = _z = A;
        R[0x504 + X] = A;
    L9D70:
        goto L9D77;
    L9D73:
        A = 0x00;
        _n = _z = A;
        R[(byte)(0x81 + X)] = A;
    L9D77:
        From(0x9D79); At_7E617(); if (_to != 0x9D79) return;
        From(0x9D7C); At_7EA32(); if (_to != 0x9D7C) return;
        Y = 0x01;
        X++;
        _n = _z = X;
        From(0x9D82); At_7F27D(); if (_to != 0x9D82) return;
        X = R[0x10];
        A = R[(byte)(0x1A + X)];
        C = A >= 0x02;
        _n = _z = (byte)(A - 0x02);
        if (A < 0x02) goto L9D8E;
        At_7DD3D();
        return;
    L9D8E:
        A = R[0xC9];
        A &= 0xFC;
        _n = _z = A;
        if (A == 0) goto L9DA0;
        A = R[(byte)(0xA8 + X)];
        A &= 0x0F;
        _n = _z = A;
        R[(byte)(0xA8 + X)] = A;
        From(0x9D9C); At_7DE6C(); if (_to != 0x9D9C) return;
        goto L9DA9;
    L9DA0:
        From(0x9DA2); At_7E48B(); if (_to != 0x9DA2) return;
        From(0x9DA5); SwordHitDetectionMaybeProbablyPartOfItAtLeast_7E677(); if (_to != 0x9DA5) return;
        From(0x9DA8); At_7E4D9(); if (_to != 0x9DA8) return;
    L9DA9:
        From(0x9DAB); LinkCollisionDetection_7D6C1(); if (_to != 0x9DAB) return;
        From(0x9DAE); Gravity_7DEBE(); if (_to != 0x9DAE) return;
        A = R[(byte)(0xA8 + X)];
        A &= 0x08;
        if (A == 0) goto L9DBA;
        A = 0x10;
        R[0x57E + X] = A;
    L9DBA:
        A = R[(byte)(0xA8 + X)];
        A &= 0x04;
        _n = _z = A;
        if (A == 0) goto L9DC3;
        From(0x9DC2); FloorYPosition_7DAC1(); if (_to != 0x9DC2) return;
    L9DC3:
        From(0x9DC5); At_59E42(); if (_to != 0x9DC5) return;
        A = R[0x0F5];
        A &= 0x40;
        if (A == 0) goto L9DD2;
        A = R[0x17];
        R[0x444 + X] = A;
    L9DD2:
        A = R[0x479];
        _n = _z = A;
        if (A == 0) goto L9DE6;
        Y = 0x01;
        A = R[0x29];
        Add(0x05);
        C = A >= R[(byte)(0x2A + X)];
        if (A < R[(byte)(0x2A + X)]) goto L9DE2;
        Y--;
    L9DE2:
        A = Y;
        _n = _z = A;
        R[0x444 + X] = A;
    L9DE6:
        From(0x9DE8); DetermineEnemyFacingDirectionRelativeToLink_7DC91(); if (_to != 0x9DE8) return;
        A = R[(byte)(0xA8 + X)];
        A &= 0x04;
        if (A != 0) goto L9DF1;
        if (A == 0) goto L9E1E;
    L9DF1:
        A = R[0x51B + X];
        A &= 0x1F;
        if (A != 0) goto L9E06;
        A = 0xC8;
        R[0x57E + X] = A;
        R[(byte)(0x2A + X)]--;
        A = Read(0x9D26 + Y);
        C = (A & 0x80) != 0;
        A = (byte)(A << 1);
        _n = _z = A;
        R[(byte)(0x71 + X)] = A;
        Back();
        return;
    L9E06:
        A = R[0x70];
        if (A != 0) goto L9E15;
        Y = 0x08;
        A = R[0x12];
        A &= 0x40;
        if (A != 0) goto L9E14;
        Y = 0xF8;
    L9E14:
        A = Y;
    L9E15:
        R[(byte)(0x71 + X)] = A;
        C = (A & 0x80) != 0;
        A = (byte)(A << 1);
        _c = (R[(byte)(0x71 + X)] & 1) != 0;
        R[(byte)(0x71 + X)] = (byte)(R[(byte)(0x71 + X)] >> 1 | (C ? 0x80 : 0));
        C = _c;
        A = R[(byte)(0x81 + X)];
        _n = _z = A;
        if (A != 0) goto L9E37;
    L9E1E:
        Y = R[(byte)(0xA1 + X)];
        A = Read(0x9D11 + Y);
        R[(byte)(0xAF + X)]++;
        A &= R[(byte)(0xAF + X)];
        _n = _z = A;
        if (A != 0) goto L9E37;
        A = R[0x51B + X];
        A &= 0x02;
        Y = A;
        Y++;
        R[(byte)(0x81 + X)] = Y;
        A = 0x18;
        _n = _z = A;
        R[0x504 + X] = A;
    L9E37:
        Back();
        return;
    }

    private void At_59D54()
    {
        Lost(0x9D54);
        return;
    }

    private void At_59E42()
    {
        goto L9E42;
    L9E38:
        A = R[(byte)(0xA8 + X)];
        A &= 0x03;
        _n = _z = A;
        if (A != 0) goto L9E41;
        SimpleHorizontalMovement_7DEB8();
        return;
    L9E41:
        Back();
        return;
    L9E42:
        Y = R[0x43E + X];
        if (Y == 0) goto L9E63;
        A = R[(byte)(0xA1 + X)];
        C = A >= 0x1D;
        if (A == 0x1D) goto L9E53;
        A = R[(byte)(0xA8 + X)];
        A &= 0x04;
        _n = _z = A;
        if (A == 0) goto L9E5E;
    L9E53:
        R[0x43E + X]--;
        _n = _z = R[0x43E + X];
        if (R[0x43E + X] < 0x80) goto L9E5E;
        R[0x43E + X]++;
        R[0x43E + X]++;
        _n = _z = R[0x43E + X];
    L9E5E:
        R[(byte)(0x71 + X)] = Y;
        From(0x9E62); At_7EA32(); if (_to != 0x9E62) return;
    L9E63:
        goto L9E38;
    }

    private void At_59E66()
    {
        Back();
        return;
    }

    private void EnemyRoutines1Fokkeru_59E6B()
    {
        From(0x9E6D); At_59E42(); if (_to != 0x9E6D) return;
        From(0x9E70); DetermineEnemyFacingDirectionRelativeToLink_7DC91(); if (_to != 0x9E70) return;
        R[(byte)(0xAF + X)]++;
        A = R[(byte)(0xAF + X)];
        A &= 0x3F;
        _n = _z = A;
        if (A != 0) goto L9E98;
        From(0x9E7B); SpawnNewProjectile_7DBCE(); if (_to != 0x9E7B) return;
        if (C) goto L9E98;
        A = 0x07;
        R[0x087 + Y] = A;
        A = 0xE0;
        R[0x584 + Y] = A;
        X = R[(byte)(0x66 + Y)];
        A = Read(0x9E68 + X);
        C = (A & 0x80) != 0;
        A = (byte)(A << 1);
        R[0x077 + Y] = A;
        A = 0x00;
        R[0x45E + Y] = A;
        X = R[0x10];
        _n = _z = X;
    L9E98:
        From(0x9E9A); Gravity_7DEBE(); if (_to != 0x9E9A) return;
        From(0x9E9D); At_7DE3D(); if (_to != 0x9E9D) return;
        From(0x9EA0); LinkCollisionDetection_7D6C1(); if (_to != 0x9EA0) return;
        A = R[(byte)(0xA8 + X)];
        A &= 0x04;
        _n = _z = A;
        if (A == 0) goto L9EBE;
        From(0x9EA9); FloorYPosition_7DAC1(); if (_to != 0x9EA9) return;
        A = R[0x51B + X];
        C = (A & 1) != 0;
        A = (byte)(A >> 1);
        A &= 0x03;
        Y = A;
        A = Read(0x9E67 + Y);
        R[(byte)(0x71 + X)] = A;
        A = 0xF0;
        _n = _z = A;
        if (!C) goto L9EBB;
        C = (A & 0x80) != 0;
        A = (byte)(A << 1);
        _n = _z = A;
    L9EBB:
        R[0x57E + X] = A;
    L9EBE:
        Back();
        return;
    }

    private void EnemyRoutines2Thunderbird_59EBF()
    {
        A = R[(byte)(0xC2 + X)];
        X = 0x29;
        Y = 0x02;
        C = A >= 0xC0;
        if (A == 0xC0) goto L9ED7;
        if (A >= 0xC0) goto L9ED3;
        X = 0x2B;
        A = R[0x12];
        A &= 0x18;
        if (A == 0) goto L9ED5;
    L9ED3:
        X = 0x19;
    L9ED5:
        Y = 0x03;
    L9ED7:
        R[0x03] = Y;
        Write(0x6F03, X);
        Y = 0x50;
        A = 0x02;
        R[0x02] = A;
        X = 0x2C;
        _n = _z = X;
        From(0x9EE6); At_7F1F4(); if (_to != 0x9EE6) return;
        From(0x9EE9); At_7F1F4(); if (_to != 0x9EE9) return;
        From(0x9EEC); At_7F1F4(); if (_to != 0x9EEC) return;
        From(0x9EEF); At_7F1F4(); if (_to != 0x9EEF) return;
        From(0x9EF2); At_7F0D7(); if (_to != 0x9EF2) return;
        A = R[0xC9];
        Push(A);
        A = (byte)(A << 1);
        A = (byte)(A << 1);
        A &= 0x0F;
        R[0xC9] = A;
        A = R[(byte)(0x2A + X)];
        R[0x00] = A;
        A = R[0x01];
        C = false;
        Add(0x10);
        R[0x01] = A;
        R[0x02]--;
        X = 0x2C;
        _n = _z = X;
        From(0x9F0D); At_7F1F4(); if (_to != 0x9F0D) return;
        From(0x9F10); At_7F1F4(); if (_to != 0x9F10) return;
        From(0x9F13); At_7F1F4(); if (_to != 0x9F13) return;
        From(0x9F16); At_7F1F4(); if (_to != 0x9F16) return;
        From(0x9F19); At_7F0D7(); if (_to != 0x9F19) return;
        A = R[0x12];
        A &= 0x06;
        C = (A & 1) != 0;
        A = (byte)(A >> 1);
        Add(0x0C);
        R[0x00] = A;
        A = R[(byte)(0x2A + X)];
        R[0x2A0] = A;
        R[0x2AC] = A;
        Add(R[0x00]);
        R[0x2A4] = A;
        R[0x2B0] = A;
        AddOnly(R[0x00]);
        R[0x2A8] = A;
        R[0x2B4] = A;
        A = R[0xCD];
        C = true;
        SubOnly(0x08);
        R[0x2A3] = A;
        R[0x2A7] = A;
        R[0x2AB] = A;
        C = false;
        AddOnly(0x28);
        R[0x2AF] = A;
        R[0x2B3] = A;
        R[0x2B7] = A;
        A = 0x0F;
        R[0x2A1] = A;
        R[0x2AD] = A;
        A = 0x15;
        R[0x2A5] = A;
        R[0x2B1] = A;
        A = 0x1B;
        R[0x2A9] = A;
        R[0x2B5] = A;
        A = R[0x252];
        R[0x2A2] = A;
        R[0x2A6] = A;
        R[0x2AA] = A;
        A |= 0x40;
        R[0x2AE] = A;
        R[0x2B2] = A;
        R[0x2B6] = A;
        A = R[(byte)(0x4E + X)];
        Push(A);
        C = true;
        Sub(0x08);
        R[(byte)(0x4E + X)] = A;
        A = R[(byte)(0x3C + X)];
        Push(A);
        Sub(0x00);
        R[(byte)(0x3C + X)] = A;
        X++;
        Y = 0x01;
        _n = _z = Y;
        From(0x9F98); At_7F2D3(); if (_to != 0x9F98) return;
        X = R[0x10];
        A &= 0x84;
        if (A == 0) goto L9FBA;
        if (A < 0x80) goto L9FAC;
        Y = 0xF8;
        R[0x2A0] = Y;
        R[0x2A4] = Y;
        R[0x2A8] = Y;
    L9FAC:
        C = (A & 0x80) != 0;
        A = (byte)(A << 1);
        if (A == 0) goto L9FBA;
        Y = 0xF8;
        R[0x2AC] = Y;
        R[0x2B0] = Y;
        R[0x2B4] = Y;
    L9FBA:
        A = Pull();
        R[(byte)(0x3C + X)] = A;
        A = Pull();
        R[(byte)(0x4E + X)] = A;
        A = Pull();
        _n = _z = A;
        R[0xC9] = A;
        Back();
        return;
    }

    private void EnemyRoutines2Fokka_59FD4()
    {
        A = R[0x444 + X];
        Y = 0x00;
        C = A >= 0x00;
        if (A != 0x00) goto L9FDF;
        Y = 0x08;
    L9FDF:
        A = R[(byte)(0xA8 + X)];
        A &= 0x04;
        if (A != 0) goto L9FEE;
        A = R[0x57E + X];
        _n = _z = A;
        if (A < 0x80) { At_5A008(); return; }
        Y = 0x10;
        _n = _z = Y;
        if (Y != 0) { At_5A008(); return; }
    L9FEE:
        A = R[(byte)(0x71 + X)];
        _n = _z = A;
        if (A == 0) { At_5A008(); return; }
        if (A < 0x80) goto L9FF9;
        A ^= 0xFF;
        C = false;
        Add(0x01);
    L9FF9:
        C = A >= 0x10;
        A = 0x08;
        _n = _z = A;
        if (!C) { At_5A000(); return; }
        C = (A & 1) != 0;
        A = (byte)(A >> 1);
        _n = _z = A;
        At_5A000(); return;
    }

    private void At_5A000()
    {
        A &= R[0x12];
        _n = _z = A;
        if (A != 0) { At_5A008(); return; }
        Y++;
        Y++;
        Y++;
        Y++;
        _n = _z = Y;
        At_5A008(); return;
    }

    private void At_5A008()
    {
        A = Y;
        Y = R[(byte)(0x91 + X)];
        X = A;
        _n = _z = X;
        From(0xA00E); At_7F1F4(); if (_to != 0xA00E) return;
        From(0xA011); At_7F0D7(); if (_to != 0xA011) return;
        A = R[(byte)(0x81 + X)];
        if (A == 0) goto LA058;
        R[0x06] = A;
        X = A;
        A = R[0x00];
        C = false;
        AddOnly(Read(0x9FCF + X));
        R[0x00] = A;
        A = R[0x02];
        if (A != 0x01) goto LA02B;
        X++;
        X++;
        X++;
        X++;
    LA02B:
        A = Read(0x9FC7 + X);
        X = R[0x10];
        R[0x07] = Y;
        Y = R[0x504 + X];
        if (Y < 0x03) goto LA03E;
        if (Y >= 0x0D) goto LA03E;
        A = (byte)(A << 1);
    LA03E:
        C = false;
        Add(R[0x01]);
        R[0x01] = A;
        Y = R[0x07];
        X = R[0x06];
        C = X >= 0x04;
        if (X != 0x04) goto LA051;
        A = R[0x03];
        A |= 0x80;
        R[0x03] = A;
    LA051:
        A = Read(0x9FC3 + X);
        X = A;
        _n = _z = X;
        At_7F0D7();
        return;
    LA058:
        X = R[0x10];
        _n = _z = X;
        Back();
        return;
    }

    private void EnemyRoutines2Fokkeru_5A05B()
    {
        A = R[(byte)(0xAF + X)];
        Push(A);
        X = 0x1C;
        A &= 0x10;
        if (A == 0) goto LA066;
        X = 0x24;
    LA066:
        A = Pull();
        A &= 0x08;
        _n = _z = A;
        if (A != 0) goto LA06F;
        X++;
        X++;
        X++;
        X++;
        _n = _z = X;
    LA06F:
        From(0xA071); At_7F1F4(); if (_to != 0xA071) return;
        At_7F0D7();
        return;
    }

    private void EnemyRoutines1Bubbles_5A075()
    {
        From(0xA077); EnemyStopsWhenHit_7DA02(); if (_to != 0xA077) return;
        From(0xA07A); SimpleHorizontalMovement_7DEB8(); if (_to != 0xA07A) return;
        From(0xA07D); SimpleVerticalMovement_7DEC8(); if (_to != 0xA07D) return;
        At_5A07E(); return;
    }

    private void At_5A07E()
    {
        From(0xA080); At_7DE3D(); if (_to != 0xA080) return;
        A = R[(byte)(0xA8 + X)];
        A &= 0x10;
        if (A == 0) goto LA094;
        A = R[0x773];
        C = true;
        Sub(0x01);
        if (C) goto LA091;
        A = 0x00;
    LA091:
        R[0x773] = A;
    LA094:
        A = R[0x74F];
        A |= 0x80;
        _n = _z = A;
        R[0x74F] = A;
        From(0xA09E); LinkCollisionDetection_7D6C1(); if (_to != 0xA09E) return;
        A = R[(byte)(0xA1 + X)];
        C = A >= 0x17;
        if (A != 0x17) goto LA0FB;
        A = R[(byte)(0xC2 + X)];
        C = A >= 0xC0;
        if (A >= 0xC0) goto LA0FB;
        R[(byte)(0x71 + X)] = (byte)(R[(byte)(0x71 + X)] << 1);
        C = (R[0x57E + X] & 0x80) != 0;
        R[0x57E + X] = (byte)(R[0x57E + X] << 1);
        A = 0x15;
        R[(byte)(0xA1 + X)] = A;
        Y = 0x05;
    LA0B6:
        A = R[0x0B6 + Y];
        if (A == 0) goto LA0C0;
        Y--;
        if (Y < 0x80) goto LA0B6;
        if (Y >= 0x80) goto LA0FB;
    LA0C0:
        A = 0x01;
        R[0x0B6 + Y] = A;
        R[0x01A + Y] = A;
        A = R[(byte)(0xC2 + X)];
        R[0x0C2 + Y] = A;
        A = 0x15;
        R[0x0A1 + Y] = A;
        A = R[(byte)(0x71 + X)];
        R[0x071 + Y] = A;
        A = R[0x57E + X];
        A ^= 0xFF;
        R[0x57E + Y] = A;
        A = R[(byte)(0x2A + X)];
        Add(0x10);
        R[0x02A + Y] = A;
        A = R[(byte)(0x4E + X)];
        Add(0x10);
        R[0x04E + Y] = A;
        A = R[(byte)(0x3C + X)];
        Add(0x00);
        R[0x03C + Y] = A;
        A = 0xFF;
        R[0x0C2 + Y] = A;
        R[(byte)(0xC2 + X)] = A;
    LA0FB:
        A = R[0xC9];
        A &= 0x0F;
        _n = _z = A;
        if (A != 0) goto LA107;
        A = R[(byte)(0xA8 + X)];
        A &= 0x03;
        _n = _z = A;
        if (A == 0) goto LA10D;
    LA107:
        From(0xA109); ChangeEnemyFacingDirectionAndXVelocity_7E8EB(); if (_to != 0xA109) return;
        From(0xA10C); SimpleHorizontalMovement_7DEB8(); if (_to != 0xA10C) return;
    LA10D:
        A = R[0xC9];
        A &= 0xF0;
        if (A != 0) goto LA119;
        A = R[(byte)(0xA8 + X)];
        A &= 0x0C;
        _n = _z = A;
        if (A == 0) { At_5A132(); return; }
    LA119:
        A = R[0x57E + X];
        A ^= 0xFF;
        C = false;
        Add(0x01);
        _n = _z = A;
        R[0x57E + X] = A;
        SimpleVerticalMovement_7DEC8();
        return;
    }

    private void At_5A0FC()
    {
        C = A >= 0x29;
        _n = _z = (byte)(A - 0x29);
        Lost(0xA0FE); return;
    }

    private void EnemyInitRoutinesBubble_5A127()
    {
        A = 0xF0;
        _n = _z = A;
        if (A != 0) { At_5A12D(); return; }
        EnemyInitRoutinesBubbleFast_5A12B(); return;
    }

    private void EnemyInitRoutinesBubbleFast_5A12B()
    {
        A = 0xE0;
        _n = _z = A;
        At_5A12D(); return;
    }

    private void At_5A12D()
    {
        R[(byte)(0x71 + X)] = A;
        R[0x57E + X] = A;
        At_5A132(); return;
    }

    private void At_5A132()
    {
        Back();
        return;
    }

    private void EnemyRoutines2BigBubble_5A133()
    {
        A = 0x02;
        R[0x02] = A;
        A = R[0x12];
        A = (byte)(A >> 1);
        A &= 0x03;
        R[0x03] = A;
        X = 0x40;
        A = R[0xC9];
        Push(A);
        C = (R[0xC9] & 0x80) != 0;
        R[0xC9] = (byte)(R[0xC9] << 1);
        A = R[0x01];
        Add(0x08);
        _n = _z = A;
        R[0x01] = A;
        From(0xA14D); At_7F1F4(); if (_to != 0xA14D) return;
        From(0xA150); At_7EF08(); if (_to != 0xA150) return;
        From(0xA153); At_7F1F4(); if (_to != 0xA153) return;
        From(0xA156); At_7EF08(); if (_to != 0xA156) return;
        A = Pull();
        A &= 0x09;
        if (A != 0) goto LA178;
        A = R[0x00];
        C = true;
        Sub(0x18);
        R[0x00] = A;
        A = R[0x01];
        Sub(0x08);
        _n = _z = A;
        R[0x01] = A;
        From(0xA16B); At_7F0D7(); if (_to != 0xA16B) return;
        From(0xA16E); At_7EF08(); if (_to != 0xA16E) return;
        A = R[0x1FF + Y];
        C = false;
        Add(0x10);
        R[0x1FF + Y] = A;
    LA178:
        X = R[0x10];
        _n = _z = X;
        Back();
        return;
    }

    private void EnemyRoutines1GiantBot_5A180()
    {
        A = R[(byte)(0xC2 + X)];
        C = A >= 0x30;
        if (A >= 0x30) goto LA1CA;
        Y = 0x05;
        _n = _z = Y;
        At_5A188(); return;
    LA1CA:
        A = R[(byte)(0x81 + X)];
        if (A != 0) goto LA1DF;
        A = R[0xC9];
        _n = _z = A;
        if (A != 0) { At_5A1C9(); return; }
        From(0xA1D4); DetermineEnemyFacingDirectionRelativeToLink_7DC91(); if (_to != 0xA1D4) return;
        A = R[0x0F];
        Add(0x30);
        C = A >= 0x60;
        _n = _z = (byte)(A - 0x60);
        if (A >= 0x60) { At_5A1C9(); return; }
        R[(byte)(0x81 + X)]++;
    LA1DF:
        A = R[(byte)(0xA8 + X)];
        A &= 0x04;
        _n = _z = A;
        if (A == 0) goto LA1EB;
        From(0xA1E7); FloorYPosition_7DAC1(); if (_to != 0xA1E7) return;
    LA1E8:
        R[0x57E + X] = A;
    LA1EB:
        From(0xA1ED); Gravity_7DEBE(); if (_to != 0xA1ED) return;
        From(0xA1F0); At_7DE3D(); if (_to != 0xA1F0) return;
        A = R[(byte)(0xA8 + X)];
        A &= 0x04;
        _n = _z = A;
        if (A == 0) goto LA20A;
        A = R[0x51B + X];
        A &= 0x07;
        _n = _z = A;
        if (A != 0) goto LA20D;
        From(0xA200); DetermineEnemyFacingDirectionRelativeToLink_7DC91(); if (_to != 0xA200) return;
        A = Read(0x962A + Y);
        R[(byte)(0x71 + X)] = A;
        A = 0xE8;
        _n = _z = A;
        if (A != 0) goto LA1E8;
    LA20A:
        From(0xA20C); SimpleHorizontalMovement_7DEB8(); if (_to != 0xA20C) return;
    LA20D:
        LinkCollisionDetection_7D6C1();
        return;
    }

    private void At_5A188() => Round_5A188(0);
    private void At_5A199() => Round_5A188(1);
    private void At_5A19C() => Round_5A188(2);
    private void Round_5A188(int at)
    {
        switch (at)
        {
            case 0: goto LA188;
            case 1: goto LA199;
            case 2: goto LA19C;
        }
        return;
    LA188:
        A = 0x04;
        R[0x0A1 + Y] = A;
        A = 0x01;
        R[0x0B6 + Y] = A;
        R[0x40E + Y] = A;
        R[0x01A + Y] = A;
        C = (A & 1) != 0;
        A = (byte)(A >> 1);
    LA199:
        R[0x0A8 + Y] = A;
    LA19C:
        A = R[(byte)(0x4E + X)];
        Add(Read(0x961F + Y));
        R[0x04E + Y] = A;
        A = R[(byte)(0x3C + X)];
        Add(Read(0x9624 + Y));
        R[0x03C + Y] = A;
        A = R[(byte)(0x2A + X)];
        Add(Read(0xA17A + Y));
        R[0x02A + Y] = A;
        A = 0xD0;
        R[0x57E + Y] = A;
        R[0x0C2 + Y] = A;
        A = R[0x51C + Y];
        A &= 0x1F;
        Add(0xF0);
        R[0x071 + Y] = A;
        Y--;
        _n = _z = Y;
        if (Y != 0) goto LA188;
        At_5A1C9(); return;
    }

    private void At_5A1C9()
    {
        Back();
        return;
    }

    private void EnemyRoutines1ElectricBarrier_5A234()
    {
        A = R[(byte)(0xAF + X)];
        if (A != 0) goto LA2A7;
        A = R[0x794];
        A |= R[0xC9];
        if (A != 0) goto LA25F;
        A = R[0x3B];
        if (A != 0) goto LA25F;
        A = R[0x4D];
        C = A >= 0xC0;
        if (A < 0xC0) goto LA25F;
        _c = (R[0xDE] & 0x80) != 0;
        R[0xDE] = (byte)(R[0xDE] << 1 | (C ? 1 : 0));
        C = _c;
        A = 0x00;
        R[(byte)(0x71 + X)] = A;
        R[0x3F] = A;
        R[0x51] = A;
        R[0x84] = A;
        A = 0x40;
        R[0xEC] = A;
        A = 0x03;
        R[(byte)(0xAF + X)] = A;
        R[0x80] = A;
    LA25F:
        A = R[0xC9];
        A |= R[0x494];
        _n = _z = A;
        if (A != 0) goto LA27C;
        R[0x518] = A;
        From(0xA26B); At_7E4D9(); if (_to != 0xA26B) return;
        From(0xA26E); LinkCollisionDetection_7D6C1(); if (_to != 0xA26E) return;
        A = R[(byte)(0xA8 + X)];
        A &= 0x10;
        if (A == 0) goto LA27C;
        A = R[0x13];
        if (A == 0) goto LA27C;
        R[0x494]++;
    LA27C:
        A = 0x00;
        Y = R[(byte)(0xAF + X)];
        if (Y != 0) goto LA28D;
        A = R[0x12];
        A &= 0x03;
        _n = _z = A;
        if (A != 0) goto LA2A6;
        A = R[0x12];
        A &= 0x0C;
        A = (byte)(A << 1);
    LA28D:
        X = A;
        Y = 0x00;
    LA290:
        A = Read(0xA210 + X);
        R[0x363 + Y] = A;
        X++;
        Y++;
        C = Y >= 0x08;
        if (Y != 0x08) goto LA290;
        A = 0x07;
        R[0x362] = A;
        A = 0x01;
        _n = _z = A;
        R[0x725] = A;
    LA2A6:
        Back();
        return;
    LA2A7:
        A = R[0x3F];
        if (A != 0) goto LA2B7;
        A = 0x81;
        R[0x84] = A;
        A = 0xA2;
        R[0x51] = A;
        A = 0x26;
        R[0x3F] = A;
    LA2B7:
        C = A >= 0x24;
        if (A != 0x24) goto LA2C4;
        A = R[0x51];
        C = A >= 0xE2;
        if (A != 0xE2) goto LA2C4;
        C = (R[0xDE] & 1) != 0;
        R[0xDE] = (byte)(R[0xDE] >> 1);
        _n = _z = R[0xDE];
    LA2C3:
        Back();
        return;
    LA2C4:
        R[(byte)(0x71 + X)]++;
        A = R[(byte)(0x71 + X)];
        A &= 0x03;
        _n = _z = A;
        if (A != 0) goto LA2C3;
        A = R[(byte)(0x71 + X)];
        A &= 0x04;
        if (A == 0) goto LA2E6;
        Y = R[0x84];
        X = 0x06;
        A = 0x40;
    LA2D8:
        Write(0x60D0 + Y, A);
        Y++;
        X--;
        if (X < 0x80) goto LA2D8;
        A = R[0x84];
        C = true;
        SubOnly(0x10);
        R[0x84] = A;
    LA2E6:
        A = R[0x3F];
        R[0x363] = A;
        A = R[0x51];
        R[0x364] = A;
        X = 0x0C;
        R[0x365] = X;
        A = 0xFF;
        R[0x372] = A;
        X--;
    LA2FB:
        A = 0xF4;
        R[0x366 + X] = A;
        X--;
        if (X < 0x80) goto LA2FB;
        A = R[0x51];
        C = true;
        Sub(0x20);
        R[0x51] = A;
        A = R[0x3F];
        Sub(0x00);
        R[0x3F] = A;
        A = 0x0F;
        _n = _z = A;
        R[0x362] = A;
        At_5A315(); return;
    }

    private void At_5A256()
    {
        BackFromFrame();
        return;
    }

    private void At_5A315()
    {
        A = 0x01;
        R[0x725] = A;
        X = R[0x10];
        _n = _z = X;
        Back();
        return;
    }

    private void EnemyInitRoutinesFireBagoBagoGenerator_5A31D()
    {
        Y = 0x05;
    LA31F:
        C = Y >= R[0x10];
        if (Y == R[0x10]) goto LA32F;
        A = R[0x0B6 + Y];
        if (A == 0) goto LA32F;
        A = R[0x0A1 + Y];
        C = A >= R[(byte)(0xA1 + X)];
        if (A == R[(byte)(0xA1 + X)]) goto LA333;
    LA32F:
        Y--;
        _n = _z = Y;
        if (Y < 0x80) goto LA31F;
        Back();
        return;
    LA333:
        A = Y;
        _n = _z = A;
        At_5A334(); return;
    }

    private void At_5A334()
    {
        X = A;
        _n = _z = X;
        From(0xA337); At_7DD3D(); if (_to != 0xA337) return;
        At_5A338(); return;
    }

    private void At_5A338()
    {
        X = R[0x10];
        _n = _z = X;
        Back();
        return;
    }

    private void EnemyInitRoutinesThunderbird_5A33B()
    {
        X = 0x01;
        _n = _z = X;
        From(0xA33F); At_7C2A6(); if (_to != 0xA33F) return;
        X = R[0x10];
        C = A >= 0x00;
        _n = _z = (byte)(A - 0x00);
        if (A != 0x00) goto LA349;
        R[(byte)(0xB6 + X)] = A;
        Back();
        return;
    LA349:
        A = 0x08;
        _n = _z = A;
        R[0x57E + X] = A;
        Back();
        return;
    }

    private void EnemyRoutines1Thunderbird_5A359()
    {
        A = R[0x728];
        if (A != 0) goto LA36B;
        A = R[0x72A];
        if (A == 0) goto LA3BD;
        R[0x728]++;
        A = 0x90;
        R[0x504 + X] = A;
    LA36B:
        A = Read(0x6E3F);
        if (A < 0x80) goto LA3C2;
        Y = R[0x40E + X];
        if (Y != 0) goto LA3BD;
        R[(byte)(0xB6 + X)]++;
        A = 0x0A;
        R[0xD9] = A;
        A = R[0x10];
        Push(A);
        X = 0x05;
    LA380:
        R[0x10] = X;
        A = 0x00;
        R[(byte)(0x87 + X)] = A;
        A = R[(byte)(0xB6 + X)];
        if (A == 0) goto LA3B2;
        C = A >= 0x01;
        if (A != 0x01) goto LA3B2;
        X++;
        Y = 0x01;
        _n = _z = Y;
        From(0xA393); At_7F27D(); if (_to != 0xA393) return;
        X = R[0x10];
        Y = R[0xD9];
        _n = _z = Y;
        if (Y != 0) goto LA3AF;
        A = R[0xC9];
        A &= 0x88;
        if (A != 0) goto LA3B2;
        Y = R[(byte)(0xA1 + X)];
        A = Read(0x6E41 + Y);
        Y = 0x09;
        A &= 0xA0;
        _n = _z = A;
        if (A >= 0x80) goto LA3B2;
        if (A == 0) goto LA3AF;
        Y = 0x01;
        _n = _z = Y;
    LA3AF:
        From(0xA3B1); At_7E726(); if (_to != 0xA3B1) return;
    LA3B2:
        X--;
        if (X < 0x80) goto LA380;
        A = Pull();
        R[0x10] = A;
        X = A;
        A = 0x80;
        R[0xEB] = A;
    LA3BD:
        A = Pull();
        A = Pull();
        _n = _z = A;
        Display_7EF11();
        return;
    LA3C2:
        A = R[0x400];
        if (A != 0) goto LA3CC;
        A = 0xF8;
        R[0x480] = A;
    LA3CC:
        A = R[(byte)(0xC2 + X)];
        C = A >= 0xC0;
        _n = _z = (byte)(A - 0xC0);
        if (A < 0xC0) goto LA3D8;
        From(0xA3D4); Display_7EF11(); if (_to != 0xA3D4) return;
        goto LA3DB;
    LA3D8:
        From(0xA3DA); At_7DE40(); if (_to != 0xA3DA) return;
    LA3DB:
        A = 0x01;
        C = A >= R[(byte)(0xB6 + X)];
        if (A == R[(byte)(0xB6 + X)]) goto LA3EF;
        R[(byte)(0xB6 + X)] = A;
        A = 0xFF;
        Write(0x6E3F, A);
        R[0x504 + X] = A;
        C = (A & 1) != 0;
        A = (byte)(A >> 1);
        R[0x40E + X] = A;
    LA3EF:
        A = R[0x504 + X];
        _n = _z = A;
        if (A == 0) goto LA3F5;
        Back();
        return;
    LA3F5:
        A = 0x18;
        _n = _z = A;
        From(0xA3F9); At_5A4E9(); if (_to != 0xA3F9) return;
        A = R[0x12];
        if (A != 0) goto LA3FE;
    LA3FE:
        A = 0x1F;
        Y = R[(byte)(0xC2 + X)];
        C = Y >= 0x60;
        if (Y >= 0x60) goto LA407;
        C = (A & 1) != 0;
        A = (byte)(A >> 1);
    LA407:
        A &= R[0x12];
        _n = _z = A;
        if (A != 0) goto LA436;
        From(0xA40D); SpawnNewProjectile_7DBCE(); if (_to != 0xA40D) return;
        if (C) goto LA436;
        A = 0x08;
        R[0x087 + Y] = A;
        A = R[(byte)(0x4E + X)];
        Add(0x0C);
        R[0x054 + Y] = A;
        A = R[(byte)(0x3C + X)];
        Add(0x00);
        R[0x042 + Y] = A;
        A = R[0x51C];
        A &= 0x07;
        X = A;
        A = Read(0xA351 + X);
        R[0x077 + Y] = A;
        A = 0xF0;
        R[0x584 + Y] = A;
        X = R[0x10];
        _n = _z = X;
    LA436:
        From(0xA438); SimpleHorizontalMovement_7DEB8(); if (_to != 0xA438) return;
        From(0xA43B); SimpleVerticalMovement_7DEC8(); if (_to != 0xA43B) return;
        A = R[0x12];
        A &= 0x03;
        if (A != 0) goto LA45D;
        A = R[0x57E + X];
        if (A == 0x10) goto LA44D;
        if (A != 0xF0) goto LA44F;
    LA44D:
        R[(byte)(0xAF + X)]++;
    LA44F:
        A = R[(byte)(0xAF + X)];
        C = (A & 1) != 0;
        A = (byte)(A >> 1);
        R[0x57E + X]++;
        if (C) goto LA45D;
        R[0x57E + X]--;
        R[0x57E + X]--;
    LA45D:
        A = R[0x12];
        A &= 0x1F;
        _n = _z = A;
        if (A != 0) goto LA46B;
        From(0xA465); DetermineEnemyFacingDirectionRelativeToLink_7DC91(); if (_to != 0xA465) return;
        A = Read(0xA34F + Y);
        _n = _z = A;
        R[(byte)(0x71 + X)] = A;
    LA46B:
        Back();
        return;
    }

    private void EnemyRoutines2DarkLinkBattleTrigger_5A472()
    {
        A = 0x02;
        R[0x02] = A;
        X = 0x36;
        A = R[0xAF];
        A &= 0x18;
        _n = _z = A;
        if (A != 0) goto LA480;
        X++;
        X++;
        _n = _z = X;
    LA480:
        From(0xA482); At_7F0D7(); if (_to != 0xA482) return;
        X = 0x00;
        A = R[0x63];
        if (A < 0x06) goto LA491;
        X++;
        if (A != 0x07) goto LA491;
        X++;
    LA491:
        A = R[0x2A];
        C = false;
        AddOnly(Read(0xA46F + X));
        R[0x00] = A;
        A = R[0xCD];
        C = false;
        Add(Read(0xA46C + X));
        R[0x01] = A;
        A = R[0xC9];
        A = (byte)(A << 1);
        C = (A & 0x80) != 0;
        A = (byte)(A << 1);
        A &= 0x0F;
        R[0xC9] = A;
        A = 0x03;
        R[0x03] = A;
        X = 0x3A;
        _n = _z = X;
        From(0xA4B1); At_7F0D7(); if (_to != 0xA4B1) return;
        A = 0x43;
        _n = _z = A;
        R[0x1FE + Y] = A;
        Back();
        return;
    }

    private void At_5A4C4()
    {
        X = R[0x301];
        Y = 0x00;
    LA4C9:
        A = Read(0xA4B8 + Y);
        R[0x302 + X] = A;
        X++;
        Y++;
        if (Y < 0x08) goto LA4C9;
        A = R[0x12];
        A = (byte)(A >> 1);
        C = (A & 1) != 0;
        A = (byte)(A >> 1);
        A &= 0x03;
        Y = A;
        A = Read(0xA4C0 + Y);
        R[0x2FF + X] = A;
        X--;
        R[0x301] = X;
        X = R[0x10];
        _n = _z = X;
        Back();
        return;
    }

    private void At_5A4E9()
    {
        R[0x00] = A;
        Y = 0x00;
        A = R[(byte)(0xC2 + X)];
        C = false;
    LA4F0:
        Sub(R[0x00]);
        Y++;
        if (C) goto LA4F0;
        X = 0x1C;
        A = 0x70;
        R[0x00] = A;
    LA4FB:
        A = 0x70;
        Y--;
        if (Y >= 0x80) goto LA502;
        A = 0x6E;
    LA502:
        R[0x2C1 + X] = A;
        A = 0x01;
        R[0x2C2 + X] = A;
        A = 0x10;
        R[0x2C3 + X] = A;
        A = R[0x00];
        R[0x2C0 + X] = A;
        Add(0xF8);
        R[0x00] = A;
        X--;
        X--;
        X--;
        X--;
        if (X < 0x80) goto LA4FB;
        X = R[0x10];
        _n = _z = X;
        Back();
        return;
    }

    private void EnemyRoutines1HiddenRedJar_5A521()
    {
        A = R[0xC9];
        _n = _z = A;
        if (A != 0) goto LA54E;
        From(0xA527); SwordHitDetectionMaybeProbablyPartOfItAtLeast_7E677(); if (_to != 0xA527) return;
        A = R[(byte)(0xA8 + X)];
        A &= 0x20;
        _n = _z = A;
        if (A == 0) goto LA54E;
        A = 0x11;
        R[(byte)(0xAF + X)] = A;
        Y = 0x01;
        R[(byte)(0xC2 + X)] = Y;
        A = R[0x51B + X];
        if (A < 0x80) goto LA541;
        A = 0x30;
        R[(byte)(0xC2 + X)] = A;
        Y = 0x19;
    LA541:
        R[(byte)(0xA1 + X)] = Y;
        A = 0x08;
        R[0x40E + X] = A;
        A = R[(byte)(0x4E + X)];
        Add(0x03);
        _n = _z = A;
        R[(byte)(0x4E + X)] = A;
    LA54E:
        Back();
        return;
    }

    private void At_5A610()
    {
        A = R[0xFF];
        A &= 0x7C;
        A |= R[0x747];
        R[0xFF] = A;
        Write(0x2000, A);
        A = R[0xFE];
        A &= 0xE0;
        Write(0x2001, A);
        Y = R[0x726];
        if (Y != 0) goto LA62C;
        A = R[0xFE];
        A |= 0x1E;
    LA62C:
        R[0xFE] = A;
        X = Read(0x2002);
        A = 0x00;
        Write(0x2005, A);
        Write(0x2005, A);
        Write(0x2003, A);
        A = 0x02;
        Write(0x4014, A);
        A = R[0x725];
        C = (A & 0x80) != 0;
        A = (byte)(A << 1);
        X = A;
        A = Read(0xA600 + X);
        R[0x00] = A;
        A = Read(0xA601 + X);
        _n = _z = A;
        R[0x01] = A;
        From(0xA652); At_7D2EC(); if (_to != 0xA652) return;
        A = 0x3F;
        Write(0x2006, A);
        Y = 0x00;
        Write(0x2006, Y);
        Write(0x2006, Y);
        Write(0x2006, Y);
        A = R[0xFF];
        Write(0x2000, A);
        A = Read(0x2002);
        A = R[0xFC];
        Write(0x2005, Y);
        Write(0x2005, A);
        A = R[0xFE];
        Write(0x2001, A);
        R[0x301] = Y;
        R[0x725] = Y;
        Y--;
        _n = _z = Y;
        R[0x302] = Y;
        From(0xA684); LBank6Code0_7C032(); if (_to != 0xA684) return;
        A = R[0xF7];
        _n = _z = A;
        R[0x744] = A;
        From(0xA68C); ControllersInput_7D346(); if (_to != 0xA68C) return;
        R[0x012]++;
        _n = _z = R[0x012];
        From(0xA692); At_5A6D9(); if (_to != 0xA692) return;
        A = Read(0x2002);
        A = R[0xFF];
        A |= 0x80;
        _n = _z = A;
        R[0xFF] = A;
        Write(0x2000, A);
        BackFromFrame();
        return;
    }

    private void ResetMemory()
    {
        From(0xA6A2); At_5B960(); if (_to != 0xA6A2) return;
        From(0xA6A5); ResetMemoryRanges_7D281(); if (_to != 0xA6A5) return;
        Y = 0x1F;
    LA6A8:
        R[0x0E0 + Y] = A;
        Y--;
        if (Y < 0x80) goto LA6A8;
        Write(0x4011, A);
        A = 0x0F;
        Write(0x4015, A);
        R[0x76B] = A;
        A = 0x00;
        _n = _z = A;
        Write(0x2001, A);
        From(0xA6C0); RemoveAllSprites_7D24C(); if (_to != 0xA6C0) return;
        From(0xA6C3); EraseNameTables0and1SetScrollTo00_7D266(); if (_to != 0xA6C3) return;
        R[0x726]++;
        A = 0x06;
        R[0x768] = A;
        A = 0x80;
        R[0x100] = A;
        A = 0xB0;
        _n = _z = A;
        R[0xFF] = A;
        Write(0x2000, A);
        Back();
        return;
    }

    private void At_5A6D9()
    {
        From(0xA6DB); At_7D174(); if (_to != 0xA6DB) return;
        From(0xA6DE);
        PullAddrFromTableFollowingThisJSRWithIndexOfAThe_7D385();
        return;
    }

    private void At_5A6E5()
    {
        A = 0xC0;
        R[0x100] = A;
        A = 0x00;
        _n = _z = A;
        R[0x76C] = A;
        Back();
        return;
    }

    private void At_5A6F0()
    {
        A = R[0x736];
        C = A >= 0x03;
        _n = _z = (byte)(A - 0x03);
        if (A < 0x03) goto LA6FF;
        From(0xA6F9); AnimationOfStarsInTheSky_5A8CF(); if (_to != 0xA6F9) return;
        From(0xA6FC); AnimationOfGlintsInWater_5A918(); if (_to != 0xA6FC) return;
        A = 0x00;
        _n = _z = A;
    LA6FF:
        From(0xA701); At_7D168(); if (_to != 0xA701) return;
        From(0xA704);
        PullAddrFromTableFollowingThisJSRWithIndexOfAThe_7D385();
        return;
    }

    private void At_5A70F()
    {
        From(0xA711); SetMemory3004FFAnd00DFToZero_7D29C(); if (_to != 0xA711) return;
        A = 0x0F;
        _n = _z = A;
        From(0xA716); ConfigureMMC1_7FF9D(); if (_to != 0xA716) return;
        A = R[0x568];
        _n = _z = A;
        if (A != 0) goto LA723;
        A = 0x01;
        R[0xEA] = A;
        R[0x568]++;
        _n = _z = R[0x568];
    LA723:
        From(0xA725); CodeADE0_5ADE0(); if (_to != 0xA725) return;
        A = 0x00;
        _n = _z = A;
        From(0xA72A); SwapCHR_7FFB1(); if (_to != 0xA72A) return;
        At_7C722();
        return;
    }

    private void At_5A72E()
    {
        From(0xA730); At_5A8C1(); if (_to != 0xA730) return;
        R[0x727]++;
        _n = _z = R[0x727];
        At_7C72D();
        return;
    }

    private void At_5A737()
    {
        Y = 0x00;
    LA739:;
        Y--;
        if (Y != 0) goto LA739;
    LA73D:
        T = Screen.AfterCounters();
        V = (T & 0x40) != 0;
        if (!V) goto LA73D;
        Y = 0x00;
    LA744:
        Y--;
        if (Y != 0) goto LA744;
        Y = 0x4A;
    LA749:
        Y--;
        if (Y != 0) goto LA749;
        A = R[0xFF];
        A &= 0xFC;
        A |= R[0x36];
        R[0xFF] = A;
        Write(0x2000, A);
        A = R[0x27];
        Y = R[0x28];
        Write(0x2006, A);
        Write(0x2006, Y);
        A = Read(0x2007);
        A = Read(0x2007);
        A = Read(0x2002);
        A = R[0xFC];
        C = A >= 0x60;
        if (A != 0x60) goto LA787;
        A = 0x80;
        _n = _z = A;
        R[0x504] = A;
        From(0xA777); At_5A795(); if (_to != 0xA777) return;
        A = R[0xE8];
        C = A >= 0x08;
        _n = _z = (byte)(A - 0x08);
        if (A == 0x08) goto LA781;
        CodeABF7_5ABF7();
        return;
    LA781:
        R[0x736]++;
        _n = _z = R[0x736];
        At_5A795();
        return;
    LA787:
        A = R[0xE8];
        C = A >= 0x02;
        _n = _z = (byte)(A - 0x02);
        if (A != 0x02) { At_5A795(); return; }
        A = R[0x12];
        A &= 0x03;
        _n = _z = A;
        if (A != 0) { At_5A795(); return; }
        R[0xFC]++;
        _n = _z = R[0xFC];
        At_5A795(); return;
    }

    private void At_5A795()
    {
        A = R[0xF7];
        T = R[0x744];
        C = A >= T;
        _n = _z = (byte)(A - T);
        if (_z == 0) { At_5A7C0(); return; }
        A &= 0x10;
        _n = _z = A;
        if (A == 0) { At_5A7C0(); return; }
        A = 0x00;
        _n = _z = A;
        R[0x727] = A;
        R[0x761] = A;
        From(0xA7AA); RemoveAllSpritesExceptSprite0_7D250(); if (_to != 0xA7AA) return;
        At_5A7AB(); return;
    }

    private void At_5A7AB()
    {
        A = 0x80;
        R[0xEA] = A;
        A = 0x00;
        R[0x747] = A;
        R[0x568] = A;
        R[0x73E] = A;
        R[0x726]++;
        R[0x76C]++;
        _n = _z = R[0x76C];
        At_5A7C0(); return;
    }

    private void At_5A7C0()
    {
        Back();
        return;
    }

    private void At_5A8C1()
    {
        Y = 0xFF;
    LA8C3:
        A = Read(0xA7C1 + Y);
        R[0x200 + Y] = A;
        Y--;
        C = Y >= 0xFF;
        _n = _z = (byte)(Y - 0xFF);
        if (Y != 0xFF) goto LA8C3;
        Back();
        return;
    }

    private void AnimationOfStarsInTheSky_5A8CF()
    {
        X = 0x6B;
        A = R[0x12];
        A &= 0x0F;
        if (A != 0) goto LA8E8;
    LA8D7:
        R[0x267 + X]++;
        A = R[0x267 + X];
        A &= 0x23;
        R[0x267 + X] = A;
        X--;
        X--;
        X--;
        X--;
        if (X < 0x80) goto LA8D7;
    LA8E8:
        A = R[0x12];
        if (A != 0) goto LA8EE;
        R[0x26]++;
    LA8EE:
        A = R[0x26C];
        C = A >= 0x37;
        if (A < 0x37) goto LA8FE;
        A = 0x00;
        R[0x26] = A;
        A = 0xF8;
        R[0x26C] = A;
    LA8FE:
        A = R[0x26];
        _n = _z = A;
        if (A == 0) goto LA917;
        A = R[0x12];
        A &= 0x03;
        _n = _z = A;
        if (A != 0) goto LA917;
        R[0x26C]++;
        R[0x26C]++;
        R[0x26F]++;
        R[0x26F]++;
        R[0x26F]++;
        _n = _z = R[0x26F];
    LA917:
        Back();
        return;
    }

    private void AnimationOfGlintsInWater_5A918()
    {
        X = 0x2B;
        A = R[0x12];
        A &= 0x07;
        _n = _z = A;
        if (A != 0) goto LA931;
    LA920:
        R[0x2D3 + X]++;
        A = R[0x2D3 + X];
        A &= 0x03;
        R[0x2D3 + X] = A;
        X--;
        X--;
        X--;
        X--;
        _n = _z = X;
        if (X < 0x80) goto LA920;
    LA931:
        Back();
        return;
    }

    private void At_5AB6D()
    {
        Y = 0x00;
    LAB6F:;
        Y--;
        if (Y != 0) goto LAB6F;
    LAB73:
        T = Screen.AfterCounters();
        V = (T & 0x40) != 0;
        if (!V) goto LAB73;
        Y = 0x00;
    LAB7A:
        Y--;
        if (Y != 0) goto LAB7A;
        Y = 0x4A;
    LAB7F:
        Y--;
        if (Y != 0) goto LAB7F;
        A = R[0xFF];
        A &= 0xFC;
        A |= R[0x36];
        R[0xFF] = A;
        Write(0x2000, A);
        A = R[0x27];
        Y = R[0x28];
        Write(0x2006, A);
        Write(0x2006, Y);
        A = Read(0x2007);
        A = Read(0x2007);
        A = Read(0x2002);
        _n = _z = A;
        From(0xABA2); At_5A795(); if (_to != 0xABA2) return;
        A = R[0x726];
        _n = _z = A;
        if (A != 0) { At_5AC06(); return; }
        A = R[0x504];
        _n = _z = A;
        if (A != 0) { CodeABF7_5ABF7(); return; }
        A = R[0x3F];
        _n = _z = A;
        if (A != 0) { At_5ABE5(); return; }
        A = R[0x12];
        A &= 0x03;
        _n = _z = A;
        if (A != 0) { At_5AC06(); return; }
        R[0xFC]++;
        A = R[0xFC];
        C = A >= 0xF0;
        if (A != 0xF0) goto LABCB;
        A = 0x00;
        R[0xFC] = A;
        A = R[0x747];
        A ^= 0x02;
        R[0x747] = A;
    LABCB:
        A = R[0x761];
        _n = _z = A;
        if (A != 0) { At_5ABE5(); return; }
        A = R[0x31];
        if (A != 0) goto LABDF;
        A = R[0xFC];
        C = A >= 0x60;
        if (A != 0x60) goto LABDF;
        A = 0x05;
        R[0x761] = A;
    LABDF:
        A = R[0xFC];
        A &= 0x07;
        _n = _z = A;
        if (A != 0) { At_5AC06(); return; }
        At_5ABE5(); return;
    }

    private void At_5ABE5()
    {
        A = R[0x761];
        _n = _z = A;
        From(0xABEA);
        PullAddrFromTableFollowingThisJSRWithIndexOfAThe_7D385();
        return;
    }

    private void At_5ABE9()
    {
        R[0xD3] = A;
        A &= Read(Word(0xAC) + Y);
        _n = _z = A;
        Lost(0xABED); return;
    }

    private void CodeABF7_5ABF7()
    {
        From(0xABF9); At_5AC07(); if (_to != 0xABF9) return;
        A = R[0x33];
        _n = _z = A;
        if (A == 0) { At_5ABE5(); return; }
        A = R[0x761];
        _n = _z = A;
        if (A == 0) { At_5AC06(); return; }
        At_5ABE5();
        return;
    }

    private void At_5AC06()
    {
        Back();
        return;
    }

    private void At_5AC07()
    {
        A = R[0x12];
        A &= 0x03;
        _n = _z = A;
        if (A != 0) goto LAC10;
        R[0x504]--;
        _n = _z = R[0x504];
    LAC10:
        Back();
        return;
    }

    private void At_5AC31()
    {
        A = R[0xFC];
        A &= 0x0F;
        if (A == 0) goto LAC3D;
        A = 0x03;
        _n = _z = A;
        R[0x761] = A;
        Back();
        return;
    LAC3D:
        A = R[0x2B];
        R[0x302] = A;
        A = R[0x2C];
        _n = _z = A;
        R[0x303] = A;
        From(0xAC49); At_5AEC1(); if (_to != 0xAC49) return;
        A = R[0x2B];
        R[0x325] = A;
        A = R[0x2C];
        R[0x326] = A;
        A = 0x20;
        R[0x304] = A;
        R[0x327] = A;
        Y = 0x1F;
    LAC5E:
        A = Read(0xAC11 + Y);
        R[0x305 + Y] = A;
        R[0x328 + Y] = A;
        Y--;
        if (Y < 0x80) goto LAC5E;
        A = 0xFF;
        R[0x348] = A;
        R[0x761]++;
        _n = _z = R[0x761];
        Back();
        return;
    }

    private void At_5AC73()
    {
        X = R[0x33];
        A = Read(0xAAE5 + X);
        R[0x00] = A;
        A = Read(0xAAF4 + X);
        R[0x01] = A;
        Y = 0x1D;
        A = R[0x2B];
        R[0x302] = A;
        A = R[0x2C];
        C = false;
        Add(0x03);
        R[0x303] = A;
        R[0x304] = Y;
        A = 0xFF;
        R[0x305 + Y] = A;
        Y--;
    LAC97:
        A = Read(Word(0x00) + Y);
        R[0x305 + Y] = A;
        Y--;
        _n = _z = Y;
        if (Y < 0x80) goto LAC97;
        From(0xACA1); At_5AEC1(); if (_to != 0xACA1) return;
        R[0x33]++;
        R[0x761]++;
        _n = _z = R[0x761];
        Back();
        return;
    }

    private void At_5ACA8()
    {
        A = R[0x33];
        A &= 0x01;
        if (A == 0) goto LACF6;
        A = R[0x33];
        if (A != 0x0F) goto LACB8;
        A = 0x00;
        R[0x33] = A;
    LACB8:
        X = R[0x32];
        A = Read(0xAB13 + X);
        R[0x02] = A;
        A = Read(0xAB1B + X);
        R[0x03] = A;
        Y = 0x08;
        A = R[0x2D];
        R[0x302] = A;
        A = R[0x2E];
        R[0x303] = A;
        R[0x304] = Y;
        A = 0xFF;
        R[0x305 + Y] = A;
        Y--;
    LACD9:
        A = Read(Word(0x02) + Y);
        R[0x305 + Y] = A;
        Y--;
        if (Y < 0x80) goto LACD9;
        A = R[0x2E];
        C = false;
        Add(0x08);
        _z = A;
        R[0x2E] = A;
        if (_z != 0) goto LACEE;
        A = 0xC0;
        R[0x2E] = A;
    LACEE:
        R[0x32]++;
        A = R[0x32];
        A &= 0x07;
        R[0x32] = A;
    LACF6:
        R[0x761]++;
        _n = _z = R[0x761];
        Back();
        return;
    }

    private void At_5ACFA()
    {
        X = R[0x31];
        A = Read(0xAB23 + X);
        R[0x00] = A;
        A = Read(0xAB41 + X);
        R[0x01] = A;
        Y = 0x20;
        A = R[0x29];
        R[0x302] = A;
        A = R[0x2A];
        R[0x303] = A;
        R[0x304] = Y;
        A = 0xFF;
        R[0x305 + Y] = A;
        Y--;
    LAD1B:
        A = Read(Word(0x00) + Y);
        R[0x305 + Y] = A;
        Y--;
        if (Y < 0x80) goto LAD1B;
        A = R[0x2A];
        C = false;
        Add(0x20);
        R[0x2A] = A;
        A = R[0x29];
        Add(0x00);
        R[0x29] = A;
        R[0x31]++;
        A = R[0x31];
        if (A == 0x10) goto LAD40;
        C = A >= 0x1E;
        _n = _z = (byte)(A - 0x1E);
        if (A != 0x1E) { At_5AD5E(); return; }
        A = 0x00;
        R[0x31] = A;
    LAD40:
        A = R[0x2A];
        C = A >= 0xC0;
        if (A != 0xC0) goto LAD5A;
        A = R[0x29];
        A &= 0x23;
        C = A >= 0x23;
        if (A != 0x23) goto LAD5A;
        A = 0x00;
        R[0x2A] = A;
        A = R[0x29];
        A &= 0x28;
        A ^= 0x08;
        R[0x29] = A;
    LAD5A:
        R[0x761]++;
        _n = _z = R[0x761];
        Back();
        return;
    }

    private void At_5AD5E()
    {
        A = 0x00;
        _n = _z = A;
        R[0x761] = A;
        Back();
        return;
    }

    private void CodeAD7C_5AD7C()
    {
        A = 0x14;
        R[0x02] = A;
        A = 0xB2;
        R[0x03] = A;
        Y = 0x18;
        A = R[0x2F];
        R[0x302] = A;
        R[0x31D] = A;
        A = R[0x30];
        R[0x303] = A;
        A ^= 0x20;
        R[0x31E] = A;
        R[0x304] = Y;
        R[0x31F] = Y;
        A = 0xFF;
        R[0x320 + Y] = A;
        Y--;
    LADA4:
        A = Read(Word(0x02) + Y);
        R[0x305 + Y] = A;
        A = Read(0xAD64 + Y);
        R[0x320 + Y] = A;
        Y--;
        if (Y < 0x80) goto LADA4;
        A = R[0x30];
        C = false;
        Add(0x20);
        _z = A;
        R[0x30] = A;
        if (_z != 0) goto LADC5;
        A = R[0x2F];
        A ^= 0x08;
        R[0x2F] = A;
        A = 0xC0;
        R[0x30] = A;
    LADC5:
        R[0x27]++;
        R[0x27]++;
        A = R[0x27];
        A &= 0x04;
        _n = _z = A;
        if (A == 0) goto LADDD;
        A = R[0x36];
        A ^= 0x02;
        R[0x36] = A;
        A = R[0x27];
        A &= 0x28;
        A ^= 0x08;
        _n = _z = A;
        R[0x27] = A;
    LADDD:
        At_5AD5E();
        return;
    }

    private void CodeADE0_5ADE0()
    {
        A = 0x2A;
        R[0x27] = A;
        A = 0x20;
        R[0x29] = A;
        A = 0x28;
        R[0x2B] = A;
        A = 0x2B;
        R[0x2D] = A;
        A = 0x23;
        R[0x2F] = A;
        A = 0x00;
        R[0x28] = A;
        R[0x2A] = A;
        R[0x2C] = A;
        R[0x31] = A;
        R[0x32] = A;
        R[0x33] = A;
        R[0x761] = A;
        R[0x747] = A;
        R[0xFC] = A;
        A = 0xC0;
        R[0x2E] = A;
        R[0x30] = A;
        A = 0x02;
        _n = _z = A;
        R[0x36] = A;
        At_5AE14(); return;
    }

    private void At_5AE14()
    {
        Back();
        return;
    }

    private void At_5AE15()
    {
        A = R[0x747];
        if (A != 0) goto LAE4A;
        A = R[0x504];
        _n = _z = A;
        if (A == 0) goto LAE30;
        From(0xAE21); At_5AC07(); if (_to != 0xAE21) return;
        A = 0x01;
        R[0x3F] = A;
        A = R[0xE8];
        C = A >= 0x02;
        _n = _z = (byte)(A - 0x02);
        if (A != 0x02) goto LAE49;
        A = 0x00;
        R[0x3F] = A;
    LAE30:
        A = R[0x31];
        if (A != 0) goto LAE4A;
        A = R[0x35];
        if (A != 0) goto LAE4A;
        A = 0x00;
        _n = _z = A;
        R[0x761] = A;
        R[0x35] = A;
        R[0x34] = A;
        From(0xAE43); At_5A8C1(); if (_to != 0xAE43) return;
        A = 0x03;
        _n = _z = A;
        R[0x736] = A;
    LAE49:
        Back();
        return;
    LAE4A:
        A = R[0x35];
        _n = _z = A;
        From(0xAE4E);
        PullAddrFromTableFollowingThisJSRWithIndexOfAThe_7D385();
        return;
    }

    private void At_5AE55()
    {
        A = R[0xFC];
        A &= 0x07;
        _n = _z = A;
        if (A != 0) { At_5AE14(); return; }
        A = R[0xFC];
        if (A != 0xF0) goto LAE72;
        A = 0x00;
        R[0xFC] = A;
        A = R[0x747];
        A ^= 0x02;
        R[0x747] = A;
        A = 0x90;
        R[0x504] = A;
    LAE72:
        A = R[0x34];
        A = (byte)(A << 1);
        X = A;
        A = Read(0xAB5F + X);
        R[0x00] = A;
        A = Read(0xAB60 + X);
        R[0x01] = A;
        A = R[0x2B];
        R[0x302] = A;
        A = R[0x2C];
        R[0x303] = A;
        A = 0x20;
        R[0x304] = A;
        A = 0xFF;
        Y = 0x1F;
        R[0x306 + Y] = A;
    LAE96:
        A = Read(0xAC11 + Y);
        R[0x305 + Y] = A;
        Y--;
        if (Y < 0x80) goto LAE96;
        A = R[0x34];
        C = A >= 0x07;
        _n = _z = (byte)(A - 0x07);
        if (A == 0x07) goto LAEBB;
        Y = 0x00;
        A = Read(Word(0x00) + Y);
        C = A >= R[0x2B];
        _n = _z = (byte)(A - R[0x2B]);
        if (A != R[0x2B]) goto LAEBB;
        Y++;
        A = Read(Word(0x00) + Y);
        A &= 0xF0;
        C = A >= R[0x2C];
        _n = _z = (byte)(A - R[0x2C]);
        if (A != R[0x2C]) goto LAEBB;
        From(0xAEB8); At_5AEEE(); if (_to != 0xAEB8) return;
        R[0x34]++;
        _n = _z = R[0x34];
    LAEBB:
        From(0xAEBD); At_5AEC1(); if (_to != 0xAEBD) return;
        R[0x35]++;
        _n = _z = R[0x35];
        Back();
        return;
    }

    private void At_5AEC1()
    {
        A = R[0x2C];
        C = false;
        Add(0x20);
        R[0x2C] = A;
        A = R[0x2B];
        Add(0x00);
        R[0x2B] = A;
        A &= 0x03;
        C = A >= 0x03;
        _n = _z = (byte)(A - 0x03);
        if (A != 0x03) goto LAEE6;
        A = R[0x2C];
        C = A >= 0xC0;
        _n = _z = (byte)(A - 0xC0);
        if (A != 0xC0) goto LAEE6;
        A = 0x00;
        R[0x2C] = A;
        A = R[0x2B];
        A &= 0x28;
        A ^= 0x08;
        _n = _z = A;
        R[0x2B] = A;
    LAEE6:
        Back();
        return;
    }

    private void At_5AEEE()
    {
        X = R[0x34];
        Y = Read(0xAEE7 + X);
        A = 0xFF;
        R[0x325 + Y] = A;
        Y--;
    LAEF9:
        A = Read(Word(0x00) + Y);
        R[0x325 + Y] = A;
        Y--;
        _n = _z = Y;
        if (Y < 0x80) goto LAEF9;
        Back();
        return;
    }

    private void At_5AF02()
    {
        From(0xAF04); At_5ACFA(); if (_to != 0xAF04) return;
        A = R[0x761];
        _n = _z = A;
        if (A == 0) { At_5AF0F(); return; }
        R[0x35]++;
        _n = _z = R[0x35];
        At_5AF13();
        return;
    }

    private void At_5AF0F()
    {
        A = 0x00;
        _n = _z = A;
        R[0x35] = A;
        At_5AF13(); return;
    }

    private void At_5AF13()
    {
        A = 0x05;
        _n = _z = A;
        R[0x761] = A;
        Back();
        return;
    }

    private void At_5AF19()
    {
        From(0xAF1B); CodeAD7C_5AD7C(); if (_to != 0xAF1B) return;
        At_5AF0F();
        return;
    }

    private void At_5AF1F()
    {
        A = R[0x73D];
        _n = _z = A;
        From(0xAF24);
        PullAddrFromTableFollowingThisJSRWithIndexOfAThe_7D385();
        return;
    }

    private void At_5AF2B()
    {
        A = 0x01;
        R[0x725] = A;
        R[0x73D]++;
        _n = _z = R[0x73D];
        Back();
        return;
    }

    private void At_5AF34()
    {
        A = 0x04;
        R[0x725] = A;
        R[0x736]++;
        _n = _z = R[0x736];
        Back();
        return;
    }

    private void At_5B22D()
    {
        From(0xB22F); RemoveAllSprites_7D24C(); if (_to != 0xB22F) return;
        From(0xB232); At_7D168(); if (_to != 0xB232) return;
        From(0xB235);
        PullAddrFromTableFollowingThisJSRWithIndexOfAThe_7D385();
        return;
    }

    private void At_5B242()
    {
        A = R[0x73B];
        _n = _z = A;
        From(0xB247);
        PullAddrFromTableFollowingThisJSRWithIndexOfAThe_7D385();
        return;
    }

    private void At_5B24E()
    {
        Y = 0x00;
    LB250:
        A = Read(0xBC19 + Y);
        Write(0x7F00 + Y, A);
        Y++;
        C = Y >= 0xA6;
        _n = _z = (byte)(Y - 0xA6);
        if (Y < 0xA6) goto LB250;
        From(0xB25D); EraseNameTables0and1SetScrollTo00_7D266(); if (_to != 0xB25D) return;
        At073BPlusEqual1AndRTS_5B41D();
        return;
    }

    private void LoadSavedGamesData_5B261()
    {
        From(0xB263); RelatedToAttackMagicLifeLevelsAndConvertNumbersT_5B5D8(); if (_to != 0xB263) return;
        From(0xB266); LoadNumberOfSaves_5B603(); if (_to != 0xB266) return;
        From(0xB269); At_5B63C(); if (_to != 0xB269) return;
        From(0xB26C); At_5B5B5(); if (_to != 0xB26C) return;
        Y = R[0x73E];
        if (Y != 0) goto LB27B;
        A = 0x02;
        R[0x725] = A;
        R[0x73E]++;
        _n = _z = R[0x73E];
        Back();
        return;
    LB27B:
        Y--;
        if (Y != 0) goto LB28B;
        R[0x73E]++;
        A = 0x05;
        R[0x725] = A;
        A = 0x00;
        _n = _z = A;
        R[0x19] = A;
        Back();
        return;
    LB28B:
        A = 0x00;
        R[0x726] = A;
        A = R[0xF5];
        A &= 0x10;
        if (A == 0) goto LB303;
        A = 0x00;
        R[0x73E] = A;
        R[0x73B] = A;
        A = R[0x19];
        C = A >= 0x03;
        if (A != 0x03) goto LB2AA;
        A = 0x01;
        _n = _z = A;
        R[0x736] = A;
        Back();
        return;
    LB2AA:
        C = A >= 0x04;
        if (A != 0x04) goto LB2B4;
        A = 0x02;
        _n = _z = A;
        R[0x736] = A;
        Back();
        return;
    LB2B4:
        A = R[0x19];
        _n = _z = A;
        R[0x772] = A;
        From(0xB2BB); At_5B911(); if (_to != 0xB2BB) return;
        A = R[0x7A0];
        C = A >= 0x01;
        if (A != 0x01) goto LB2EE;
        A = R[0x796];
        A &= 0x14;
        R[0x00] = A;
        Y = 0x29;
    LB2CC:
        A = Read(0xBAE3 + Y);
        Write(0x0777 + Y, A);
        Y--;
        if (Y >= 0x0C) goto LB2CC;
        Y = 0xDF;
    LB2D9:
        A = Read(0xBB15 + Y);
        R[0x600 + Y] = A;
        Y--;
        C = Y >= 0xFF;
        if (Y != 0xFF) goto LB2D9;
        A = R[0x00];
        R[0x796] = A;
        A = 0x02;
        R[0x7A0] = A;
    LB2EE:
        X = 0x0F;
        A = 0x00;
    LB2F2:
        R[(byte)(0xE0 + X)] = A;
        X--;
        if (X < 0x80) goto LB2F2;
        Y = 0xDA;
    LB2F9:
        Write(0x0700 + Y, A);
        Y++;
        if (Y != 0) goto LB2F9;
        R[0x76C]++;
        _n = _z = R[0x76C];
        Back();
        return;
    LB303:
        A = R[0xF5];
        A &= 0x20;
        if (A == 0) goto LB319;
        A = 0x04;
        R[0xEB] = A;
        R[0x19]++;
        A = R[0x19];
        C = A >= 0x05;
        if (A != 0x05) goto LB319;
        A = 0x00;
        R[0x19] = A;
    LB319:
        A = R[0x19];
        if (A != 0) goto LB32F;
        A = R[0x1A];
        A &= 0x01;
        if (A == 0) goto LB328;
        R[0x19]++;
        goto LB32F;
    LB328:
        A = 0x40;
        R[0x1B] = A;
        goto LB384;
    LB32F:
        A = R[0x19];
        C = A >= 0x01;
        if (A != 0x01) goto LB347;
        A = R[0x1A];
        A &= 0x02;
        if (A == 0) goto LB340;
        R[0x19]++;
        goto LB347;
    LB340:
        A = 0x58;
        R[0x1B] = A;
        goto LB384;
    LB347:
        A = R[0x19];
        C = A >= 0x02;
        if (A != 0x02) goto LB35F;
        A = R[0x1A];
        A &= 0x04;
        if (A == 0) goto LB358;
        R[0x19]++;
        goto LB35F;
    LB358:
        A = 0x70;
        R[0x1B] = A;
        goto LB384;
    LB35F:
        A = R[0x19];
        C = A >= 0x03;
        if (A != 0x03) goto LB375;
        A = R[0x1A];
        if (A != 0) goto LB36E;
        R[0x19]++;
        goto LB375;
    LB36E:
        A = 0x90;
        R[0x1B] = A;
        goto LB384;
    LB375:
        A = R[0x1A];
        C = A >= 0x07;
        if (A != 0x07) goto LB380;
        R[0x19]--;
        goto LB35F;
    LB380:
        A = 0xA8;
        R[0x1B] = A;
    LB384:
        A = 0x1C;
        R[0x04D] = A;
        Y = R[0x1B];
        _n = _z = Y;
        From(0xB38D); At_5B574(); if (_to != 0xB38D) return;
        A = 0x40;
        Y = 0x28;
        _n = _z = Y;
        From(0xB394); At_5B596(); if (_to != 0xB394) return;
        From(0xB397); At_5B5B5(); if (_to != 0xB397) return;
        X = 0x08;
        A = 0x43;
        R[0x00] = A;
    LB39E:
        C = (R[0x02] & 1) != 0;
        R[0x02] = (byte)(R[0x02] >> 1);
        if (!C) goto LB3B6;
        A = R[0x00];
        R[0x218 + X] = A;
        A = 0xD2;
        R[0x219 + X] = A;
        A = 0x01;
        R[0x21A + X] = A;
        A = 0x30;
        R[0x21B + X] = A;
    LB3B6:
        A = R[0x00];
        C = false;
        Add(0x18);
        R[0x00] = A;
        X--;
        X--;
        X--;
        X--;
        if (X < 0x80) goto LB39E;
        A = 0x21;
        R[0x00] = A;
        A = 0x07;
        _n = _z = A;
        R[0x01] = A;
        From(0xB3CD); DisplaySavedGamesNames_5B529(); if (_to != 0xB3CD) return;
        Back();
        return;
    }

    private void At_5B3CF()
    {
        A = R[0x73B];
        _n = _z = A;
        From(0xB3D4);
        PullAddrFromTableFollowingThisJSRWithIndexOfAThe_7D385();
        return;
    }

    private void At_5B3DF()
    {
        X = 0x02;
    LB3E1:
        A = X;
        _n = _z = A;
        Push(A);
        From(0xB3E5); At_5BA18(); if (_to != 0xB3E5) return;
        A = Pull();
        X = A;
        X--;
        if (X < 0x80) goto LB3E1;
        A = 0x00;
        Write(0x4015, A);
        R[0x73B]++;
        _n = _z = R[0x73B];
        Back();
        return;
    }

    private void At_5B3F4()
    {
        A = 0x00;
        _n = _z = A;
        R[0x736] = A;
        Back();
        return;
    }

    private void At_5B3FA()
    {
        A = R[0x73B];
        _n = _z = A;
        From(0xB3FF);
        PullAddrFromTableFollowingThisJSRWithIndexOfAThe_7D385();
        return;
    }

    private void At_5B40A()
    {
        X = 0x02;
        _n = _z = X;
    LB40C:
        From(0xB40E); At_5BA40(); if (_to != 0xB40E) return;
        X--;
        _n = _z = X;
        if (X < 0x80) goto LB40C;
        At_5B412(); return;
    }

    private void At_5B412()
    {
        R[0x726]++;
        _n = _z = R[0x726];
        At073BPlusEqual1AndRTS_5B41D();
        return;
    }

    private void At073BPlusEqual1AndRTS_5B41D()
    {
        R[0x73B]++;
        _n = _z = R[0x73B];
        Back();
        return;
    }

    private void At_5B425()
    {
        Y = R[0x73E];
        if (Y != 0) goto LB433;
        A = 0x06;
        R[0x725] = A;
        R[0x73E]++;
        _n = _z = R[0x73E];
        Back();
        return;
    LB433:
        Y--;
        if (Y != 0) goto LB443;
        A = 0x07;
        R[0x725] = A;
        R[0x73E]++;
        A = 0x00;
        _n = _z = A;
        R[0x19] = A;
        Back();
        return;
    LB443:
        A = 0x00;
        R[0x726] = A;
        A = R[0xF5];
        A &= 0x10;
        if (A == 0) goto LB4A6;
        A = R[0x19];
        C = A >= 0x03;
        if (A != 0x03) goto LB462;
        A = 0x00;
        R[0x73E] = A;
        R[0x73B] = A;
        A = 0x01;
        _n = _z = A;
        R[0x736] = A;
        Back();
        return;
    LB462:
        A = R[0x19];
        C = (A & 0x80) != 0;
        A = (byte)(A << 1);
        X = A;
        A = Read(0xBAD1 + X);
        R[0x00] = A;
        A = Read(0xBAD2 + X);
        R[0x01] = A;
        Y = 0x31;
    LB472:
        A = Read(0xBAE3 + Y);
        Write(Word(0x00) + Y, A);
        Y--;
        if (Y < 0x80) goto LB472;
        A = 0x08;
        R[0xEB] = A;
        Y++;
        A = Read(0xB95E);
        R[0x00] = A;
        A = Read(0xB95F);
        R[0x01] = A;
        A = Read(0xBAD7 + X);
        R[0x02] = A;
        A = Read(0xBAD8 + X);
        R[0x03] = A;
    LB493:
        A = Read(Word(0x00) + Y);
        _n = _z = A;
        Write(Word(0x02) + Y, A);
        From(0xB499); At_5BAB8(); if (_to != 0xB499) return;
        A = R[0x00];
        C = A >= 0xF5;
        if (A != 0xF5) goto LB493;
        A = R[0x01];
        C = A >= 0xBB;
        if (A != 0xBB) goto LB493;
    LB4A6:
        A = R[0xF5];
        A &= 0x20;
        _n = _z = A;
        if (A == 0) goto LB4BC;
        A = 0x04;
        R[0xEB] = A;
        R[0x19]++;
        A = R[0x19];
        C = A >= 0x04;
        _n = _z = (byte)(A - 0x04);
        if (A != 0x04) goto LB4BC;
        A = 0x00;
        _n = _z = A;
        R[0x19] = A;
    LB4BC:
        From(0xB4BE); At_5B502(); if (_to != 0xB4BE) return;
        A = R[0x19];
        C = A >= 0x03;
        if (A == 0x03) goto LB4D5;
        C = (A & 0x80) != 0;
        A = (byte)(A << 1);
        if (A != 0) goto LB4CB;
        C = false;
        Add(0x01);
    LB4CB:
        A &= R[0x1A];
        if (A == 0) goto LB4D5;
        R[0x19]++;
        C = (A & 0x80) != 0;
        A = (byte)(A << 1);
        goto LB4CB;
    LB4D5:
        X = R[0x19];
        A = Read(0xB421 + X);
        R[0x1B] = A;
        A = 0x4C;
        R[0x04D] = A;
        Y = R[0x1B];
        Y--;
        Y--;
        Y--;
        Y--;
        _n = _z = Y;
        From(0xB4E9); At_5B574(); if (_to != 0xB4E9) return;
        A = 0x2C;
        Y = 0x58;
        _n = _z = Y;
        From(0xB4F0); At_5B596(); if (_to != 0xB4F0) return;
        A = 0x20;
        R[0x00] = A;
        A = 0xCD;
        _n = _z = A;
        R[0x01] = A;
        From(0xB4FB); DisplaySavedGamesNames_5B529(); if (_to != 0xB4FB) return;
        Back();
        return;
    }

    private void At_5B502()
    {
        A = 0x00;
        R[0x1A] = A;
        X = 0x04;
    LB508:
        A = Read(0xB23C + X);
        R[0x00] = A;
        A = Read(0xB23D + X);
        R[0x01] = A;
        Y = 0x07;
    LB514:
        A = Read(Word(0x00) + Y);
        C = A >= 0xF4;
        if (A != 0xF4) goto LB524;
        Y--;
        if (Y < 0x80) goto LB514;
        A = Read(0xB4FD + X);
        A |= R[0x1A];
        R[0x1A] = A;
    LB524:
        X--;
        X--;
        _n = _z = X;
        if (X < 0x80) goto LB508;
        Back();
        return;
    }

    private void DisplaySavedGamesNames_5B529()
    {
        A = 0x00;
        X = 0x00;
    LB52D:
        Push(A);
        A = (byte)(A << 1);
        Y = A;
        A = Read(0xB23C + Y);
        R[0x02] = A;
        A = Read(0xB23D + Y);
        R[0x03] = A;
        A = R[0x00];
        R[0x302 + X] = A;
        A = R[0x01];
        R[0x303 + X] = A;
        A = 0x08;
        R[0x304 + X] = A;
        Y = 0x00;
    LB54B:
        A = Read(Word(0x02) + Y);
        R[0x305 + X] = A;
        X++;
        Y++;
        if (Y != 0x08) goto LB54B;
        A = R[0x01];
        C = false;
        Add(0x60);
        R[0x01] = A;
        A = R[0x00];
        AddOnly(0x00);
        R[0x00] = A;
        A = Pull();
        C = false;
        Add(0x01);
        X++;
        X++;
        X++;
        C = X >= 0x21;
        if (X != 0x21) goto LB52D;
        A = 0xFF;
        _n = _z = A;
        R[0x302 + X] = A;
        Back();
        return;
    }

    private void At_5B574()
    {
        R[0x1D]++;
        X = 0x68;
        A = R[0x1D];
        A &= 0x04;
        if (A == 0) goto LB580;
        X++;
        X++;
    LB580:
        R[0x1C] = X;
        R[0x200] = Y;
        A = 0x01;
        R[0x202] = A;
        A = R[0x04D];
        R[0x203] = A;
        A = R[0x1C];
        _n = _z = A;
        R[0x201] = A;
        Back();
        return;
    }

    private void At_5B596()
    {
        X = 0x08;
    LB598:
        Push(A);
        R[0x20C + X] = A;
        A = Y;
        R[0x20F + X] = A;
        A = 0xD0;
        R[0x20D + X] = A;
        A = 0x00;
        R[0x20E + X] = A;
        A = Pull();
        C = false;
        Add(0x18);
        X--;
        X--;
        X--;
        X--;
        _n = _z = X;
        if (X < 0x80) goto LB598;
        Back();
        return;
    }

    private void At_5B5B5()
    {
        A = 0x00;
        R[0x02] = A;
        Y = 0x29;
        X = 0x04;
    LB5BD:
        A = Read(0xBAC5 + X);
        R[0x00] = A;
        A = Read(0xBAC6 + X);
        R[0x01] = A;
        C = (R[0x02] & 0x80) != 0;
        R[0x02] = (byte)(R[0x02] << 1);
        A = Read(Word(0x00) + Y);
        if (A == 0) goto LB5D3;
        A = R[0x02];
        A |= 0x01;
        R[0x02] = A;
    LB5D3:
        X--;
        X--;
        _n = _z = X;
        if (X < 0x80) goto LB5BD;
        Back();
        return;
    }

    private void RelatedToAttackMagicLifeLevelsAndConvertNumbersT_5B5D8()
    {
        X = 0x00;
        Y = 0x00;
        _n = _z = Y;
        From(0xB5DE); At_5B5EA(); if (_to != 0xB5DE) return;
        X = 0x32;
        Y = 0x0E;
        _n = _z = Y;
        From(0xB5E5); At_5B5EA(); if (_to != 0xB5E5) return;
        X = 0x64;
        Y = 0x1C;
        _n = _z = Y;
        At_5B5EA(); return;
    }

    private void At_5B5EA()
    {
        A = Read(0x6002 + X);
        A |= 0xD0;
        Write(0x7F3A + Y, A);
        A = Read(0x6003 + X);
        A |= 0xD0;
        Write(0x7F3E + Y, A);
        A = Read(0x6004 + X);
        A |= 0xD0;
        _n = _z = A;
        Write(0x7F42 + Y, A);
        Back();
        return;
    }

    private void LoadNumberOfSaves_5B603()
    {
        X = 0x28;
        A = 0x00;
        _n = _z = A;
        R[0x02] = A;
        From(0xB60B); At_5B623(); if (_to != 0xB60B) return;
        A = 0x28;
        C = false;
        Add(0x32);
        X = A;
        A = 0x06;
        _n = _z = A;
        R[0x02] = A;
        From(0xB618); At_5B623(); if (_to != 0xB618) return;
        A = 0x28;
        C = false;
        Add(0x64);
        X = A;
        A = 0x0C;
        _n = _z = A;
        R[0x02] = A;
        At_5B623(); return;
    }

    private void At_5B623()
    {
        A = 0x00;
        R[0x00] = A;
        A = Read(0x6002 + X);
        _n = _z = A;
        From(0xB62C); At_5B8D2(); if (_to != 0xB62C) return;
        X = R[0x02];
        Write(0x7F79 + X, A);
        A = Y;
        Write(0x7F78 + X, A);
        A = R[0x00];
        _n = _z = A;
        Write(0x7F77 + X, A);
        Back();
        return;
    }

    private void At_5B63C()
    {
        From(0xB63E); At_5B502(); if (_to != 0xB63E) return;
        A = R[0x1A];
        A &= 0x01;
        if (A == 0) goto LB64C;
        X = 0x00;
        Y = 0x00;
        _n = _z = Y;
        From(0xB64B); At_5B663(); if (_to != 0xB64B) return;
    LB64C:
        A = R[0x1A];
        A &= 0x02;
        if (A == 0) goto LB659;
        X = 0x0E;
        Y = 0x06;
        _n = _z = Y;
        From(0xB658); At_5B663(); if (_to != 0xB658) return;
    LB659:
        A = R[0x1A];
        A &= 0x04;
        _n = _z = A;
        if (A == 0) { At_5B677(); return; }
        X = 0x1C;
        Y = 0x0C;
        _n = _z = Y;
        At_5B663(); return;
    }

    private void At_5B663()
    {
        A = 0xF4;
        _n = _z = A;
        Write(0x7F3A + X, A);
        Write(0x7F3E + X, A);
        Write(0x7F42 + X, A);
        Write(0x7F77 + Y, A);
        Write(0x7F78 + Y, A);
        Write(0x7F79 + Y, A);
        At_5B677(); return;
    }

    private void At_5B677()
    {
        Back();
        return;
    }

    private void At_5B678()
    {
        Y = R[0x73E];
        if (Y != 0) goto LB692;
        A = 0x06;
        R[0x725] = A;
        R[0x73E]++;
        A = 0x00;
        _n = _z = A;
        R[0x19] = A;
        R[0x1E] = A;
        R[0x1F] = A;
        R[0x20] = A;
        At_5B502();
        return;
    LB692:
        A = 0x00;
        R[0x726] = A;
        A = R[0xF5];
        A &= 0x10;
        if (A == 0) goto LB6AC;
        A = R[0x19];
        C = A >= 0x03;
        if (A != 0x03) goto LB6AC;
        A = 0x00;
        R[0x73E] = A;
        R[0x73B]++;
        _n = _z = R[0x73B];
        Back();
        return;
    LB6AC:
        A = R[0xF5];
        A &= 0x20;
        if (A == 0) goto LB6C6;
        A = 0x04;
        R[0xEB] = A;
        R[0x19]++;
        A = R[0x19];
        if (A != 0x04) goto LB6C2;
        A = 0x00;
        R[0x19] = A;
    LB6C2:
        A = 0x00;
        R[0x1E] = A;
    LB6C6:
        A = R[0x1A];
        A |= 0x08;
        R[0x1A] = A;
        A = R[0x19];
        C = A >= 0x03;
        if (A == 0x03) goto LB6E4;
        C = (A & 0x80) != 0;
        A = (byte)(A << 1);
        if (A != 0) goto LB6D8;
        C = false;
        Add(0x01);
    LB6D8:
        Y = A;
        A &= R[0x1A];
        if (A != 0) goto LB6E4;
        R[0x19]++;
        A = Y;
        C = (A & 0x80) != 0;
        A = (byte)(A << 1);
        goto LB6D8;
    LB6E4:
        X = R[0x19];
        A = Read(0xB421 + X);
        R[0x1B] = A;
        A = 0x4C;
        R[0x04D] = A;
        Y = R[0x1B];
        Y--;
        Y--;
        Y--;
        Y--;
        _n = _z = Y;
        From(0xB6F8); At_5B574(); if (_to != 0xB6F8) return;
        A = 0x2C;
        Y = 0x58;
        _n = _z = Y;
        From(0xB6FF); At_5B596(); if (_to != 0xB6FF) return;
        A = R[0x1B];
        C = A >= 0x78;
        if (A != 0x78) goto LB711;
        A = 0xF8;
        R[0x204] = A;
        R[0x208] = A;
        goto LB8C4;
    LB711:
        A = R[0xF5];
        A &= 0xC0;
        if (A == 0) goto LB727;
        A = 0x01;
        R[0xEB] = A;
        R[0x1E]++;
        A = R[0x1E];
        if (A != 0x08) goto LB727;
        A = 0x00;
        R[0x1E] = A;
    LB727:
        A = 0x68;
        X = R[0x1E];
        _z = X;
    LB72B:
        if (_z == 0) goto LB734;
        C = false;
        Add(0x08);
        X--;
        _z = X;
        goto LB72B;
    LB734:
        R[0x3D6] = A;
        A = R[0x1B];
        if (A != 0x78) goto LB73F;
        A = 0xF8;
    LB73F:
        R[0x24] = A;
        A = R[0x1D];
        A &= 0x08;
        if (A == 0) goto LB74B;
        A = 0xF8;
        R[0x24] = A;
    LB74B:
        A = R[0x24];
        R[0x204] = A;
        R[0x204]--;
        A = R[0x3D6];
        R[0x207] = A;
        A = 0xFF;
        R[0x205] = A;
        A = 0x03;
        R[0x206] = A;
        A = R[0xF7];
        A &= 0x0F;
        if (A != 0) goto LB772;
        A = 0x00;
        R[0x21] = A;
        R[0x22] = A;
        goto LB831;
    LB772:
        A = R[0x21];
        if (A == 0) goto LB78E;
        R[0x22]++;
        A = R[0x22];
        _n = (byte)(A - 0x1F);
        if (_n >= 0x80) goto LB78B;
        A &= 0x07;
        if (A != 0) goto LB78B;
        A = 0x20;
        R[0x22] = A;
        goto LB78E;
    LB78B:
        goto LB831;
    LB78E:
        A = 0x01;
        R[0x21] = A;
        A = 0x02;
        R[0xEB] = A;
        A = R[0xF7];
        A &= 0x03;
        if (A == 0) goto LB7F2;
        if (A != 0x01) goto LB7CF;
        R[0x1F]++;
        A = R[0x1F];
        if (A != 0x0B) goto LB7AE;
        R[0x20]++;
        A = 0x00;
        R[0x1F] = A;
    LB7AE:
        A = R[0x20];
        if (A != 0x04) goto LB7BA;
        A = 0x00;
        R[0x1F] = A;
        R[0x20] = A;
    LB7BA:
        A = R[0x20];
        if (A != 0x02) goto LB7CC;
        A = R[0x1F];
        if (A != 0x06) goto LB7CC;
        A = 0x00;
        R[0x1F] = A;
        R[0x20]++;
    LB7CC:
        goto LB831;
    LB7CF:
        R[0x1F]--;
        if (R[0x1F] < 0x80) goto LB7E3;
        R[0x20]--;
        A = 0x0A;
        R[0x1F] = A;
        A = R[0x20];
        if (A != 0x02) goto LB7E3;
        A = 0x05;
        R[0x1F] = A;
    LB7E3:
        A = R[0x20];
        if (A < 0x80) goto LB7EF;
        A = 0x03;
        R[0x20] = A;
        A = 0x0A;
        R[0x1F] = A;
    LB7EF:
        goto LB831;
    LB7F2:
        A = R[0xF7];
        A &= 0x08;
        if (A == 0) goto LB814;
        R[0x20]--;
        if (R[0x20] < 0x80) goto LB803;
        A = 0x03;
        R[0x20] = A;
        goto LB811;
    LB803:
        A = R[0x1F];
        _n = (byte)(A - 0x06);
        if (_n >= 0x80) goto LB811;
        A = R[0x20];
        if (A != 0x02) goto LB811;
        R[0x20]--;
    LB811:
        goto LB831;
    LB814:
        R[0x20]++;
        A = R[0x20];
        if (A != 0x04) goto LB823;
        A = 0x00;
        R[0x20] = A;
        goto LB831;
    LB823:
        A = R[0x1F];
        _n = (byte)(A - 0x06);
        if (_n >= 0x80) goto LB831;
        A = R[0x20];
        if (A != 0x02) goto LB831;
        R[0x20]++;
    LB831:
        A = 0x30;
        X = R[0x1F];
        _z = X;
    LB835:
        if (_z == 0) goto LB83E;
        C = false;
        Add(0x10);
        X--;
        _z = X;
        goto LB835;
    LB83E:
        R[0x23] = A;
        A = 0x90;
        X = R[0x20];
        _z = X;
    LB844:
        if (_z == 0) goto LB84D;
        C = false;
        Add(0x10);
        X--;
        _z = X;
        goto LB844;
    LB84D:
        R[0x25] = A;
        A = R[0x22];
        C = A >= 0x1F;
        _n = (byte)(A - 0x1F);
        if (_n < 0x80) goto LB85F;
        A = R[0x1D];
        A &= 0x08;
        if (A == 0) goto LB85F;
        A = 0xF8;
        R[0x25] = A;
    LB85F:
        A = R[0x25];
        R[0x244] = A;
        R[0x244]--;
        A = R[0x23];
        R[0x247] = A;
        A = 0xFF;
        R[0x245] = A;
        A = 0x03;
        R[0x246] = A;
        X = 0x1C;
    LB878:
        A = 0xC7;
        R[0x224 + X] = A;
        A = 0xF5;
        R[0x225 + X] = A;
        A = 0x00;
        R[0x226 + X] = A;
        A = 0x10;
        R[0x227 + X] = A;
        X--;
        X--;
        X--;
        X--;
        if (X < 0x80) goto LB878;
        A = R[0xF5];
        A &= 0x80;
        if (A == 0) goto LB8C4;
        X = R[0x20];
        A = R[0x1F];
    LB89C:;
        if (X == 0x00) goto LB8A7;
        C = false;
        Add(0x0B);
        X--;
        goto LB89C;
    LB8A7:
        Push(A);
        Y = R[0x1E];
        if (Y != 0) goto LB8AE;
        Y = 0x08;
    LB8AE:
        Y--;
        A = R[0x19];
        C = (A & 0x80) != 0;
        A = (byte)(A << 1);
        X = A;
        A = Read(0xB23C + X);
        R[0x00] = A;
        A = Read(0xB23D + X);
        R[0x01] = A;
        A = Pull();
        X = A;
        A = Read(0xBD75 + X);
        Write(Word(0x00) + Y, A);
    LB8C4:
        A = 0x20;
        R[0x00] = A;
        A = 0xCD;
        _n = _z = A;
        R[0x01] = A;
        DisplaySavedGamesNames_5B529();
        return;
    }

    private void At_5B8D2()
    {
        Y = 0xD0;
    LB8D4:
        Y++;
        C = true;
        Sub(0xE8);
        if (C) goto LB8DC;
        R[0x00]--;
    LB8DC:
        R[0x00]--;
        R[0x00]--;
        R[0x00]--;
        if (R[0x00] < 0x80) goto LB8D4;
        C = false;
        Add(0xE8);
        if (!C) goto LB8EB;
        R[0x00]++;
    LB8EB:
        R[0x00]++;
        R[0x00]++;
        R[0x00]++;
        Y--;
        R[0x01] = Y;
        Y = 0xD0;
    LB8F6:
        Y++;
        C = true;
        Sub(0x64);
        if (C) goto LB8F6;
        R[0x00]--;
        if (R[0x00] < 0x80) goto LB8F6;
        AddOnly(0x64);
        Y--;
        R[0x00] = Y;
        Y = 0xD0;
    LB907:
        Y++;
        C = true;
        Sub(0x0A);
        if (C) goto LB907;
        Add(0xDA);
        Y--;
        _n = _z = Y;
        Back();
        return;
    }

    private void At_5B911()
    {
        From(0xB913); At_5BA6C(); if (_to != 0xB913) return;
    LB914:
        A = Read(Word(0x00) + Y);
        Write(0x0777 + Y, A);
        Y--;
        if (Y < 0x80) goto LB914;
        Y++;
    LB91D:
        A = Read(Word(0x02) + Y);
        _n = _z = A;
        Write(Word(0x04) + Y, A);
        From(0xB923); At_5BAB8(); if (_to != 0xB923) return;
        A = R[0x06];
        C = A >= 0xF5;
        if (A != 0xF5) goto LB91D;
        A = R[0x07];
        C = A >= 0xBB;
        _n = _z = (byte)(A - 0xBB);
        if (A != 0xBB) goto LB91D;
        Back();
        return;
    }

    private void At_5B960()
    {
        X = 0x02;
    LB962:
        A = X;
        _n = _z = A;
        From(0xB965); At_5BA6F(); if (_to != 0xB965) return;
        Y = 0x00;
        A = Read(Word(0x0C) + Y);
        C = A >= 0xA5;
        if (A == 0xA5) goto LB9A3;
        C = A >= 0x5A;
        if (A == 0x5A) goto LB99D;
        C = A >= 0x69;
        if (A == 0x69) goto LB9A7;
        Y = 0x31;
    LB978:
        A = Read(0xBAE3 + Y);
        Write(Word(0x00) + Y, A);
        Y--;
        if (Y < 0x80) goto LB978;
        Y++;
    LB981:
        A = Read(Word(0x06) + Y);
        Write(Word(0x02) + Y, A);
        R[0x06]++;
        if (R[0x06] != 0) goto LB98B;
        R[0x07]++;
    LB98B:
        R[0x02]++;
        if (R[0x02] != 0) goto LB991;
        R[0x03]++;
    LB991:
        A = R[0x06];
        if (A != 0xF5) goto LB981;
        A = R[0x07];
        C = A >= 0xBB;
        if (A != 0xBB) goto LB981;
    LB99D:
        Y = 0x00;
        A = 0xA5;
        Write(Word(0x0C) + Y, A);
    LB9A3:
        X--;
        _n = _z = X;
        if (X < 0x80) goto LB962;
        Back();
        return;
    LB9A7:
        Y = 0x31;
    LB9A9:
        A = Read(Word(0x08) + Y);
        Write(Word(0x00) + Y, A);
        Y--;
        if (Y < 0x80) goto LB9A9;
        Y++;
    LB9B1:
        A = Read(Word(0x0A) + Y);
        Write(Word(0x02) + Y, A);
        A = X;
        _n = _z = A;
        Push(A);
        From(0xB9B9); At_5BAB8(); if (_to != 0xB9B9) return;
        A = Pull();
        X = A;
        A = R[0x06];
        C = A >= 0xF5;
        if (A != 0xF5) goto LB9B1;
        A = R[0x07];
        C = A >= 0xBB;
        _n = _z = (byte)(A - 0xBB);
        if (A == 0xBB) goto LB99D;
        if (A != 0xBB) goto LB9B1;
        SaveFile(); return;
    }

    private void SaveFile()
    {
        From(0xB9CC); At_5BA6C(); if (_to != 0xB9CC) return;
        Y = 0x00;
        A = 0x5A;
        Write(Word(0x0C) + Y, A);
        Y = 0x31;
    LB9D5:
        A = Read(0x0777 + Y);
        Write(Word(0x08) + Y, A);
        Y--;
        if (Y < 0x80) goto LB9D5;
        Y++;
    LB9DE:
        A = Read(Word(0x04) + Y);
        _n = _z = A;
        Write(Word(0x0A) + Y, A);
        From(0xB9E4); At_5BAB8(); if (_to != 0xB9E4) return;
        A = R[0x06];
        C = A >= 0xF5;
        if (A != 0xF5) goto LB9DE;
        A = R[0x07];
        C = A >= 0xBB;
        if (A != 0xBB) goto LB9DE;
        A = 0x69;
        _n = _z = A;
        Write(Word(0x0C) + Y, A);
        From(0xB9F7); At_5BA6C(); if (_to != 0xB9F7) return;
    LB9F8:
        A = Read(Word(0x08) + Y);
        Write(Word(0x00) + Y, A);
        Y--;
        if (Y < 0x80) goto LB9F8;
        Y++;
    LBA00:
        A = Read(Word(0x0A) + Y);
        _n = _z = A;
        Write(Word(0x02) + Y, A);
        From(0xBA06); At_5BAB8(); if (_to != 0xBA06) return;
        A = R[0x06];
        C = A >= 0xF5;
        if (A != 0xF5) goto LBA00;
        A = R[0x07];
        C = A >= 0xBB;
        _n = _z = (byte)(A - 0xBB);
        if (A != 0xBB) goto LBA00;
        At_5BA13(); return;
    }

    private void At_5BA13()
    {
        A = 0xA5;
        _n = _z = A;
        Write(Word(0x0C) + Y, A);
        Back();
        return;
    }

    private void At_5BA18()
    {
        From(0xBA1A); At_5BA6F(); if (_to != 0xBA1A) return;
        Y = 0x00;
        A = 0x69;
        Write(Word(0x0C) + Y, A);
        Y = 0x31;
    LBA23:
        A = Read(Word(0x08) + Y);
        Write(Word(0x00) + Y, A);
        Y--;
        if (Y < 0x80) goto LBA23;
        Y++;
    LBA2B:
        A = Read(Word(0x0A) + Y);
        _n = _z = A;
        Write(Word(0x02) + Y, A);
        From(0xBA31); At_5BAB8(); if (_to != 0xBA31) return;
        A = R[0x06];
        C = A >= 0xF5;
        if (A != 0xF5) goto LBA2B;
        A = R[0x07];
        C = A >= 0xBB;
        _n = _z = (byte)(A - 0xBB);
        if (A == 0xBB) { At_5BA13(); return; }
        if (A != 0xBB) goto LBA2B;
        At_5BA40(); return;
    }

    private void At_5BA40()
    {
        A = X;
        _n = _z = A;
        From(0xBA43); At_5BA6F(); if (_to != 0xBA43) return;
        Y = 0x00;
        A = 0x5A;
        Write(Word(0x0C) + Y, A);
        Y = 0x31;
    LBA4C:
        A = Read(Word(0x00) + Y);
        Write(Word(0x08) + Y, A);
        Y--;
        if (Y < 0x80) goto LBA4C;
        Y++;
    LBA54:
        A = Read(Word(0x02) + Y);
        Write(Word(0x0A) + Y, A);
        A = X;
        _n = _z = A;
        Push(A);
        From(0xBA5C); At_5BAB8(); if (_to != 0xBA5C) return;
        A = Pull();
        X = A;
        A = R[0x06];
        C = A >= 0xF5;
        if (A != 0xF5) goto LBA54;
        A = R[0x07];
        C = A >= 0xBB;
        _n = _z = (byte)(A - 0xBB);
        if (A != 0xBB) goto LBA54;
        Back();
        return;
    }

    private void At_5BA6C()
    {
        A = R[0x772];
        _n = _z = A;
        At_5BA6F(); return;
    }

    private void At_5BA6F()
    {
        C = (A & 0x80) != 0;
        A = (byte)(A << 1);
        Y = A;
        A = Read(0xBAC5 + Y);
        R[0x00] = A;
        A = Read(0xBAC6 + Y);
        R[0x01] = A;
        A = Read(0xBACB + Y);
        R[0x02] = A;
        A = Read(0xBACC + Y);
        R[0x03] = A;
        A = 0x00;
        R[0x04] = A;
        A = 0x06;
        R[0x05] = A;
        A = Read(0xB95E);
        R[0x06] = A;
        A = Read(0xB95F);
        R[0x07] = A;
        A = Read(0xBAD1 + Y);
        R[0x08] = A;
        A = Read(0xBAD2 + Y);
        R[0x09] = A;
        A = Read(0xBAD7 + Y);
        R[0x0A] = A;
        A = Read(0xBAD8 + Y);
        R[0x0B] = A;
        A = Read(0xBADD + Y);
        R[0x0C] = A;
        A = Read(0xBADE + Y);
        R[0x0D] = A;
        Y = 0x31;
        _n = _z = Y;
        Back();
        return;
    }

    private void At_5BAB8()
    {
        X = 0x0A;
    LBABA:
        R[(byte)(0x00 + X)]++;
        if (R[(byte)(0x00 + X)] != 0) goto LBAC0;
        R[(byte)(0x01 + X)]++;
    LBAC0:
        X--;
        X--;
        _n = _z = X;
        if (X < 0x80) goto LBABA;
        Back();
        return;
    }

    private bool GoIn5(int at)
    {
        switch (at)
        {
            case 0x80EE: At_580EE(); return true;
            case 0x812F: At_5812F(); return true;
            case 0x817B: BuildAPointerWith81AndAValueFrom14177_5817B(); return true;
            case 0x81AD: ObjectsConstructionRoutinesObject1HighXWide_581AD(); return true;
            case 0x81B3: ObjectsConstructionRoutines2HighXWide_581B3(); return true;
            case 0x81BE: At_581BE(); return true;
            case 0x81D1: ObjectsConstructionRoutinesXHigh1WideSingleTileT_581D1(); return true;
            case 0x81D7: ObjectsConstructionRoutinesObjectXHigh1Wide_581D7(); return true;
            case 0x81EE: At_581EE(); return true;
            case 0x8201: At_58201(); return true;
            case 0x821F: ObjectsConstructionRoutinesObjectLavaPit3HighBot_5821F(); return true;
            case 0x824F: ObjectsConstructionRoutinesObjectElevator_5824F(); return true;
            case 0x8256: SmallObjectsConstructionRoutinesLockedDoor_58256(); return true;
            case 0x826A: SmallObjectsConstructionRoutinesWindow2High_5826A(); return true;
            case 0x826E: SmallObjectsConstructionRoutinesRaStatueFacingRi_5826E(); return true;
            case 0x8272: SmallObjectsConstructionRoutinesMauStatueFacingR_58272(); return true;
            case 0x827E: SmallObjectsConstructionRoutinesFokkaStatue_5827E(); return true;
            case 0x8280: At_58280(); return true;
            case 0x828F: SmallObjectsConstructionRoutinesPitExtendingToBo_5828F(); return true;
            case 0x829E: SmallObjectsConstructionRoutinesZelda_5829E(); return true;
            case 0x82B1: SmallObjectsConstructionRoutinesCloudLong_582B1(); return true;
            case 0x82B7: SmallObjectsConstructionRoutinesCloudShort_582B7(); return true;
            case 0x82B9: At_582B9(); return true;
            case 0x850C: At_5850C(); return true;
            case 0x8B50: RoutinesRelatedToEndingSequence_58B50(); return true;
            case 0x8B69: At_58B69(); return true;
            case 0x8BBF: At_58BBF(); return true;
            case 0x8C1D: At_58C1D(); return true;
            case 0x8C38: At_58C38(); return true;
            case 0x8C44: At_58C44(); return true;
            case 0x8C5F: At_58C5F(); return true;
            case 0x8C8B: At_58C8B(); return true;
            case 0x8CBB: At_58CBB(); return true;
            case 0x8D64: ChangeTileOfZeldaToWakeHerUp_58D64(); return true;
            case 0x8D8C: At_58D8C(); return true;
            case 0x8DBA: At_58DBA(); return true;
            case 0x8DD5: At_58DD5(); return true;
            case 0x8E0A: At_58E0A(); return true;
            case 0x8E6F: At_58E6F(); return true;
            case 0x8E8E: At_58E8E(); return true;
            case 0x8EAE: At_58EAE(); return true;
            case 0x8F1B: At_58F1B(); return true;
            case 0x8F68: At_58F68(); return true;
            case 0x8F6B: At_58F6B(); return true;
            case 0x8F9E: At_58F9E(); return true;
            case 0x8FB4: At_58FB4(); return true;
            case 0x8FF6: At_58FF6(); return true;
            case 0x901E: At_5901E(); return true;
            case 0x903A: At_5903A(); return true;
            case 0x9042: At_59042(); return true;
            case 0x9075: At_59075(); return true;
            case 0x908D: At_5908D(); return true;
            case 0x90FE: At_590FE(); return true;
            case 0x9173: At_59173(); return true;
            case 0x91A8: At_591A8(); return true;
            case 0x921C: At_5921C(); return true;
            case 0x9248: At_59248(); return true;
            case 0x95AD: CodeRts_595AD(); return true;
            case 0x962C: EnemyRoutines2BubbleSlowOrFast_5962C(); return true;
            case 0x963B: EnemyInitRoutinesRa_5963B(); return true;
            case 0x9667: EnemyRoutines1Ra_59667(); return true;
            case 0x9695: EnemyRoutines2Ra_59695(); return true;
            case 0x96A0: EnemyRoutines2FireRopeJumpingOrMoving_596A0(); return true;
            case 0x96A5: EnemyRoutines2GiantBot_596A5(); return true;
            case 0x9764: At_59764(); return true;
            case 0x9796: EnemyInitRoutinesDarkLinkBattleTrigger_59796(); return true;
            case 0x97C6: EnemyRoutines1DarkLinkBattleTrigger_597C6(); return true;
            case 0x97DE: At_597DE(); return true;
            case 0x9805: At_59805(); return true;
            case 0x9807: At_59807(); return true;
            case 0x980A: At_5980A(); return true;
            case 0x980C: At_5980C(); return true;
            case 0x980D: At_5980D(); return true;
            case 0x983E: At_5983E(); return true;
            case 0x9847: At_59847(); return true;
            case 0x9852: At_59852(); return true;
            case 0x987B: At_5987B(); return true;
            case 0x98EB: DarkLinkAIMovementMaybe0_598EB(); return true;
            case 0x9911: At_59911(); return true;
            case 0x9925: At_59925(); return true;
            case 0x992C: At_5992C(); return true;
            case 0x994E: At_5994E(); return true;
            case 0x9989: At_59989(); return true;
            case 0x99A4: At_599A4(); return true;
            case 0x99B8: At_599B8(); return true;
            case 0x99E6: At_599E6(); return true;
            case 0x9A04: At_59A04(); return true;
            case 0x9A0F: At_59A0F(); return true;
            case 0x9A50: At_59A50(); return true;
            case 0x9A77: At_59A77(); return true;
            case 0x9A8D: At_59A8D(); return true;
            case 0x9B3A: At_59B3A(); return true;
            case 0x9B53: At_59B53(); return true;
            case 0x9B73: At_59B73(); return true;
            case 0x9B81: At_59B81(); return true;
            case 0x9B83: At_59B83(); return true;
            case 0x9B86: At_59B86(); return true;
            case 0x9B91: At_59B91(); return true;
            case 0x9BA8: At_59BA8(); return true;
            case 0x9BC8: At_59BC8(); return true;
            case 0x9BCB: At_59BCB(); return true;
            case 0x9BD2: At_59BD2(); return true;
            case 0x9BE1: At_59BE1(); return true;
            case 0x9C3D: At_59C3D(); return true;
            case 0x9C42: At_59C42(); return true;
            case 0x9C45: At_59C45(); return true;
            case 0x9C48: At_59C48(); return true;
            case 0x9C5B: At_59C5B(); return true;
            case 0x9C5F: At_59C5F(); return true;
            case 0x9C69: At_59C69(); return true;
            case 0x9C99: At_59C99(); return true;
            case 0x9CCE: At_59CCE(); return true;
            case 0x9CFB: At_59CFB(); return true;
            case 0x9D06: At_59D06(); return true;
            case 0x9D18: At_59D18(); return true;
            case 0x9D22: At_59D22(); return true;
            case 0x9D2C: EnemyRoutines1Fokka_59D2C(); return true;
            case 0x9D54: At_59D54(); return true;
            case 0x9E42: At_59E42(); return true;
            case 0x9E66: At_59E66(); return true;
            case 0x9E6B: EnemyRoutines1Fokkeru_59E6B(); return true;
            case 0x9EBF: EnemyRoutines2Thunderbird_59EBF(); return true;
            case 0x9FD4: EnemyRoutines2Fokka_59FD4(); return true;
            case 0xA000: At_5A000(); return true;
            case 0xA008: At_5A008(); return true;
            case 0xA05B: EnemyRoutines2Fokkeru_5A05B(); return true;
            case 0xA075: EnemyRoutines1Bubbles_5A075(); return true;
            case 0xA07E: At_5A07E(); return true;
            case 0xA0FC: At_5A0FC(); return true;
            case 0xA127: EnemyInitRoutinesBubble_5A127(); return true;
            case 0xA12B: EnemyInitRoutinesBubbleFast_5A12B(); return true;
            case 0xA12D: At_5A12D(); return true;
            case 0xA132: At_5A132(); return true;
            case 0xA133: EnemyRoutines2BigBubble_5A133(); return true;
            case 0xA180: EnemyRoutines1GiantBot_5A180(); return true;
            case 0xA188: At_5A188(); return true;
            case 0xA199: At_5A199(); return true;
            case 0xA19C: At_5A19C(); return true;
            case 0xA1C9: At_5A1C9(); return true;
            case 0xA234: EnemyRoutines1ElectricBarrier_5A234(); return true;
            case 0xA256: At_5A256(); return true;
            case 0xA315: At_5A315(); return true;
            case 0xA31D: EnemyInitRoutinesFireBagoBagoGenerator_5A31D(); return true;
            case 0xA334: At_5A334(); return true;
            case 0xA338: At_5A338(); return true;
            case 0xA33B: EnemyInitRoutinesThunderbird_5A33B(); return true;
            case 0xA359: EnemyRoutines1Thunderbird_5A359(); return true;
            case 0xA472: EnemyRoutines2DarkLinkBattleTrigger_5A472(); return true;
            case 0xA4C4: At_5A4C4(); return true;
            case 0xA4E9: At_5A4E9(); return true;
            case 0xA521: EnemyRoutines1HiddenRedJar_5A521(); return true;
            case 0xA610: At_5A610(); return true;
            case 0xA6A0: ResetMemory(); return true;
            case 0xA6D9: At_5A6D9(); return true;
            case 0xA6E5: At_5A6E5(); return true;
            case 0xA6F0: At_5A6F0(); return true;
            case 0xA70F: At_5A70F(); return true;
            case 0xA72E: At_5A72E(); return true;
            case 0xA737: At_5A737(); return true;
            case 0xA795: At_5A795(); return true;
            case 0xA7AB: At_5A7AB(); return true;
            case 0xA7C0: At_5A7C0(); return true;
            case 0xA8C1: At_5A8C1(); return true;
            case 0xA8CF: AnimationOfStarsInTheSky_5A8CF(); return true;
            case 0xA918: AnimationOfGlintsInWater_5A918(); return true;
            case 0xAB6D: At_5AB6D(); return true;
            case 0xABE5: At_5ABE5(); return true;
            case 0xABE9: At_5ABE9(); return true;
            case 0xABF7: CodeABF7_5ABF7(); return true;
            case 0xAC06: At_5AC06(); return true;
            case 0xAC07: At_5AC07(); return true;
            case 0xAC31: At_5AC31(); return true;
            case 0xAC73: At_5AC73(); return true;
            case 0xACA8: At_5ACA8(); return true;
            case 0xACFA: At_5ACFA(); return true;
            case 0xAD5E: At_5AD5E(); return true;
            case 0xAD7C: CodeAD7C_5AD7C(); return true;
            case 0xADE0: CodeADE0_5ADE0(); return true;
            case 0xAE14: At_5AE14(); return true;
            case 0xAE15: At_5AE15(); return true;
            case 0xAE55: At_5AE55(); return true;
            case 0xAEC1: At_5AEC1(); return true;
            case 0xAEEE: At_5AEEE(); return true;
            case 0xAF02: At_5AF02(); return true;
            case 0xAF0F: At_5AF0F(); return true;
            case 0xAF13: At_5AF13(); return true;
            case 0xAF19: At_5AF19(); return true;
            case 0xAF1F: At_5AF1F(); return true;
            case 0xAF2B: At_5AF2B(); return true;
            case 0xAF34: At_5AF34(); return true;
            case 0xB22D: At_5B22D(); return true;
            case 0xB242: At_5B242(); return true;
            case 0xB24E: At_5B24E(); return true;
            case 0xB261: LoadSavedGamesData_5B261(); return true;
            case 0xB3CF: At_5B3CF(); return true;
            case 0xB3DF: At_5B3DF(); return true;
            case 0xB3F4: At_5B3F4(); return true;
            case 0xB3FA: At_5B3FA(); return true;
            case 0xB40A: At_5B40A(); return true;
            case 0xB412: At_5B412(); return true;
            case 0xB41D: At073BPlusEqual1AndRTS_5B41D(); return true;
            case 0xB425: At_5B425(); return true;
            case 0xB502: At_5B502(); return true;
            case 0xB529: DisplaySavedGamesNames_5B529(); return true;
            case 0xB574: At_5B574(); return true;
            case 0xB596: At_5B596(); return true;
            case 0xB5B5: At_5B5B5(); return true;
            case 0xB5D8: RelatedToAttackMagicLifeLevelsAndConvertNumbersT_5B5D8(); return true;
            case 0xB5EA: At_5B5EA(); return true;
            case 0xB603: LoadNumberOfSaves_5B603(); return true;
            case 0xB623: At_5B623(); return true;
            case 0xB63C: At_5B63C(); return true;
            case 0xB663: At_5B663(); return true;
            case 0xB677: At_5B677(); return true;
            case 0xB678: At_5B678(); return true;
            case 0xB8D2: At_5B8D2(); return true;
            case 0xB911: At_5B911(); return true;
            case 0xB960: At_5B960(); return true;
            case 0xB9CA: SaveFile(); return true;
            case 0xBA13: At_5BA13(); return true;
            case 0xBA18: At_5BA18(); return true;
            case 0xBA40: At_5BA40(); return true;
            case 0xBA6C: At_5BA6C(); return true;
            case 0xBA6F: At_5BA6F(); return true;
            case 0xBAB8: At_5BAB8(); return true;
        }
        return false;
    }
}
