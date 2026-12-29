// Made by tools/zelda2/translate.py from z2disassembly (CC0, https://github.com/FiendsOfTheElements/z2disassembly).
namespace Triforge.Zelda2;

public sealed partial class Zelda2Code
{
    private void At_180EE()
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

    private void At_1812F()
    {
        A = X;
        _n = _z = A;
        From(0x8132);
        PullAddrFromTableFollowingThisJSRWithIndexOfAThe_7D385();
        return;
    }

    private void BuildPointerForLayerTilesBank1And2_181A3()
    {
        X = R[0x10C];
        A = Read(0x819B + X);
        R[0x0C] = A;
        A = 0x81;
        R[0x0D] = A;
        Y = 0x08;
        _n = _z = Y;
        At_181B1(); return;
    }

    private void At_181B1()
    {
        A = Read(Word(0x0C) + Y);
        _n = _z = A;
        R[0x10D] = A;
        Back();
        return;
    }

    private void ObjectsConstructionObject2highXwide_181F3()
    {
        From(0x81F5); ObjectsConstructionObject1highXwide_18201(); if (_to != 0x81F5) return;
        A = R[0x00];
        _n = _z = A;
        R[0x112] = A;
        From(0x81FD); At_7DF4C(); if (_to != 0x81FD) return;
        At_18204();
        return;
    }

    private void ObjectsConstructionObject1highXwide_18201()
    {
        From(0x8203); At_18247(); if (_to != 0x8203) return;
        At_18204(); return;
    }

    private void At_18204()
    {
        A = R[0x731];
        _n = _z = A;
        At_18207(); return;
    }

    private void At_18207()
    {
        A &= 0x0F;
        X = A;
        _n = _z = X;
        From(0x820C); SetRAMAddressForObject0E0F_7C944(); if (_to != 0x820C) return;
    L820D:
        A = R[0x112];
        _n = _z = A;
        From(0x8212); SetTileAndMoveRight1Column_7DEE7(); if (_to != 0x8212) return;
        X--;
        _n = _z = X;
        if (X < 0x80) goto L820D;
        Back();
        return;
    }

    private void ObjectsConstructionObjectXhigh1wideSingleTileTyp_18217()
    {
        From(0x8219); At_18247(); if (_to != 0x8219) return;
        At_18234();
        return;
    }

    private void ObjectsConstructionObjectXhigh1wide_1821D()
    {
        From(0x821F); At_18247(); if (_to != 0x821F) return;
        From(0x8222); SetRAMAddressForObject0E0F_7C944(); if (_to != 0x8222) return;
        A = R[0x112];
        _n = _z = A;
        From(0x8228); At_7DF56(); if (_to != 0x8228) return;
        R[0x730] = A;
        R[0x731]--;
        A = R[0x00];
        _n = _z = A;
        R[0x112] = A;
        At_18234(); return;
    }

    private void At_18234()
    {
        A = R[0x731];
        A &= 0x0F;
        X = A;
        _n = _z = X;
        From(0x823C); SetRAMAddressForObject0E0F_7C944(); if (_to != 0x823C) return;
    L823D:
        A = R[0x112];
        _n = _z = A;
        From(0x8242); At_7DF56(); if (_to != 0x8242) return;
        X--;
        _n = _z = X;
        if (X < 0x80) goto L823D;
        Back();
        return;
    }

    private void At_18247()
    {
        A = X;
        A = (byte)(A << 1);
        X = A;
        Y = 0x01;
        A = Read(Word(0xD4) + Y);
        C = (A & 0x80) != 0;
        A = (byte)(A << 1);
        A = Read(0x81D5 + X);
        if (C) goto L8257;
        A = Read(0x81B7 + X);
    L8257:
        R[0x112] = A;
        A = Read(0x81D6 + X);
        _n = _z = A;
        if (C) goto L8262;
        A = Read(0x81B8 + X);
        _n = _z = A;
    L8262:
        R[0x00] = A;
        Back();
        return;
    }

    private void ObjectsConstructionObjectCactus_18265()
    {
        From(0x8267); SetRamAddyForObject0E0F_7C947(); if (_to != 0x8267) return;
        A = R[0x730];
        A &= 0x0F;
        A |= 0x90;
        R[0x730] = A;
        Y = A;
        A = R[0x731];
        A &= 0x0F;
        X = A;
    L8279:
        A = 0x47;
        Write(Word(0x0E) + Y, A);
        A = Y;
        C = true;
        Sub(0x10);
        Y = A;
        X--;
        if (X != 0) goto L8279;
        A = 0x46;
        _n = _z = A;
        Write(Word(0x0E) + Y, A);
        Back();
        return;
    }

    private void ObjectsConstructionObjectLavaPit_1828A()
    {
        A = R[0x730];
        A &= 0x0F;
        A |= 0xA0;
        R[0x730] = A;
        A = 0x80;
        R[0x112] = A;
    L8299:
        A = R[0x731];
        A &= 0x0F;
        X = A;
        _n = _z = X;
        From(0x82A1); SetRAMAddressForObject0E0F_7C944(); if (_to != 0x82A1) return;
    L82A2:
        A = R[0x112];
        _n = _z = A;
        From(0x82A7); SetTileAndMoveRight1Column_7DEE7(); if (_to != 0x82A7) return;
        X--;
        if (X < 0x80) goto L82A2;
        A = 0x89;
        _n = _z = A;
        R[0x112] = A;
        From(0x82B2); At_7DF4C(); if (_to != 0x82B2) return;
        A &= 0xF0;
        C = A >= 0xD0;
        _n = _z = (byte)(A - 0xD0);
        if (A < 0xD0) goto L8299;
        Back();
        return;
    }

    private void ObjectsConstructionObjectElevator_182BA()
    {
        A = R[0x10A];
        _n = _z = A;
        R[0x757] = A;
        Back();
        return;
    }

    private void SmallObjectsConstructionLockedDoorYpos8_182C1()
    {
        A = R[0x10A];
        _n = _z = A;
        R[0x758] = A;
        Back();
        return;
    }

    private void SmallObjectsConstructionTreeStump_182C8()
    {
        From(0x82CA); SetRAMAddressForObject0E0F_7C944(); if (_to != 0x82CA) return;
        A = 0x5B;
        _n = _z = A;
        From(0x82CF); At_7DF56(); if (_to != 0x82CF) return;
        A = 0x5C;
        _n = _z = A;
        Write(Word(0x0E) + Y, A);
        Back();
        return;
    }

    private void ObjectsConstructionObjectCactusWithStem_182D5()
    {
        From(0x82D7); SetRamAddyForObject0E0F_7C947(); if (_to != 0x82D7) return;
        A = R[0x730];
        A &= 0x0F;
        A |= 0x90;
        Y = A;
        A = 0x49;
        Write(Word(0x0E) + Y, A);
        A = Y;
        C = true;
        Sub(0x10);
        Y = A;
        A = 0x48;
        _n = _z = A;
        Write(Word(0x0E) + Y, A);
        Back();
        return;
    }

    private void SmallObjectsConstructionCross_182EE()
    {
        X = 0x00;
        _n = _z = X;
        if (X == 0) { At_182FB(); return; }
        SmallObjectsConstructionSlantedCross_182F2(); return;
    }

    private void SmallObjectsConstructionSlantedCross_182F2()
    {
        X = 0x01;
        _n = _z = X;
        if (X != 0) { At_182FB(); return; }
        R[0xC7]--;
        C = A >= R[0xA2];
        _n = _z = (byte)(A - R[0xA2]);
        Lost(0x82FA); return;
    }

    private void SmallObjectsConstructionGravestone_182F9()
    {
        X = 0x02;
        _n = _z = X;
        At_182FB(); return;
    }

    private void At_182FB()
    {
        From(0x82FD); SetRAMAddressForObject0E0F_7C944(); if (_to != 0x82FD) return;
        A = Read(0x82F6 + X);
        _n = _z = A;
        Write(Word(0x0E) + Y, A);
        At_18303(); return;
    }

    private void At_18303()
    {
        Back();
        return;
    }

    private void SmallObjectsConstructionDolmen_18313()
    {
        X = 0x00;
        _n = _z = X;
    L8315:
        From(0x8317); SetRAMAddressForObject0E0F_7C944(); if (_to != 0x8317) return;
    L8318:
        A = Read(0x8304 + X);
        C = A >= 0xFF;
        _n = _z = (byte)(A - 0xFF);
        if (A == 0xFF) goto L8326;
        From(0x8321); SetTileAndMoveRight1Column_7DEE7(); if (_to != 0x8321) return;
        X++;
        goto L8318;
    L8326:
        C = X >= 0x0E;
        _n = _z = (byte)(X - 0x0E);
        if (X == 0x0E) { At_18303(); return; }
        From(0x832C); At_7DF4C(); if (_to != 0x832C) return;
        X++;
        _n = _z = X;
        goto L8315;
    }

    private void SmallObjectsConstructionPitExtendingToGround_18331()
    {
        From(0x8333); SetRAMAddressForObject0E0F_7C944(); if (_to != 0x8333) return;
    L8334:
        A = 0x40;
        _n = _z = A;
        From(0x8338); At_7DF56(); if (_to != 0x8338) return;
        A &= 0xF0;
        C = A >= 0xD0;
        _n = _z = (byte)(A - 0xD0);
        if (A < 0xD0) goto L8334;
        Back();
        return;
    }

    private void SmallObjectsConstructionZelda_18340()
    {
        From(0x8342); SetRAMAddressForObject0E0F_7C944(); if (_to != 0x8342) return;
        X = 0x01;
        A = 0x4E;
        if (A != 0) goto L834B;
    L8349:
        A = 0x4F;
    L834B:
        Write(Word(0x0E) + Y, A);
        Y++;
        X--;
        _n = _z = X;
        if (X < 0x80) goto L8349;
        Back();
        return;
    }

    private void SmallObjectsConstructionLongCloud_18352()
    {
        X = 0x00;
        _n = _z = X;
        if (X == 0) { At_1835A(); return; }
        Lost(0x8356); return;
    }

    private void SmallObjectsConstructionShortCloud_18358()
    {
        X = 0x01;
        _n = _z = X;
        At_1835A(); return;
    }

    private void At_1835A()
    {
        From(0x835C); SetRAMAddressForObject0E0F_7C944(); if (_to != 0x835C) return;
        A = 0xC2;
        Write(Word(0x0E) + Y, A);
        Y++;
        A = Read(0x8356 + X);
        _n = _z = A;
        Write(Word(0x0E) + Y, A);
        Back();
        return;
    }

    private void CheckForHiddenPalaceSpot_18368()
    {
        A = R[0x706];
        C = A >= 0x02;
        _n = _z = (byte)(A - 0x02);
        if (A != 0x02) goto L838E;
        A = R[0x73];
        if (A != 0x64) goto L8387;
        A = R[0x74];
        C = A >= 0x2D;
        if (A != 0x2D) goto L8387;
        A = 0x0B;
        R[0x725] = A;
        R[0x01]++;
        R[0x01]++;
        _n = _z = R[0x01];
        ForestChopWithHammer_7DF79();
        return;
    L8387:
        A = R[0x563];
        C = A >= 0x0F;
        _n = _z = (byte)(A - 0x0F);
        if (A == 0x0F) goto L838F;
    L838E:
        Back();
        return;
    L838F:
        From(0x8391); At_183A1(); if (_to != 0x8391) return;
        ForestChopWithHammer_7DF79();
        return;
    }

    private void At_183A1()
    {
        From(0x83A3); At_7DF01(); if (_to != 0x83A3) return;
        A = 0x00;
        R[0x7D] = A;
        Y = 0x0B;
    L83AA:
        A = Read(0x8395 + Y);
        R[0x301 + Y] = A;
        Y--;
        if (Y < 0x80) goto L83AA;
        A = R[0x79];
        R[0x302] = A;
        R[0x307] = A;
        A = R[0x7A];
        R[0x303] = A;
        C = false;
        Add(0x01);
        R[0x308] = A;
        A = R[0x76];
        R[0x00] = A;
        A = R[0x75];
        _n = _z = A;
        R[0x01] = A;
        Back();
        return;
    }

    private void OverworldLimitCheckJmpFromBank7_183CF()
    {
        A = R[0x00];
        C = A >= 0x40;
        if (A >= 0x40) goto L8404;
        A = R[0x01];
        C = true;
        Sub(0x1E);
        R[0x04] = A;
        C = A >= 0x4B;
        _n = _z = (byte)(A - 0x4B);
        if (A >= 0x4B) goto L8404;
        From(0x83E2); At_193AC(); if (_to != 0x83E2) return;
        R[0x00]++;
        A = 0x00;
        R[0x03] = A;
        X = 0x03;
    L83EB:
        A = Read(Word(0x0E) + Y);
        A &= 0x0F;
        R[0x02] = A;
        A = Read(Word(0x0E) + Y);
        A = (byte)(A >> 1);
        A = (byte)(A >> 1);
        A = (byte)(A >> 1);
        A = (byte)(A >> 1);
        C = true;
        Add(R[0x03]);
        R[0x03] = A;
        C = A >= R[0x00];
        _n = _z = (byte)(A - R[0x00]);
        if (A >= R[0x00]) goto L8408;
        Y++;
        goto L83EB;
    L8404:
        A = 0x0C;
        _n = _z = A;
        R[0x02] = A;
    L8408:
        Back();
        return;
    }

    private void At_1850C()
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
        T = Read(0x93A9 + Y);
        C = A >= T;
        _n = _z = (byte)(A - T);
        Back();
        return;
    }

    private void TransformCompletedPalacesIntoStone_1879B()
    {
        X = 0x02;
    L879D:
        A = Read(0x8797 + X);
        C = A >= 0xFF;
        if (A == 0xFF) goto L87C2;
        Y = A;
        A = Read(0x0785 + Y);
        if (A == 0) goto L87C2;
        A = Read(0x078D + Y);
        if (A == 0) goto L87C2;
        A = X;
        C = (A & 0x80) != 0;
        A = (byte)(A << 1);
        Y = A;
        A = Read(0x878F + Y);
        R[0x0E] = A;
        A = Read(0x8790 + Y);
        R[0x0F] = A;
        Y = 0x00;
        A = 0x0B;
        Write(Word(0x0E) + Y, A);
    L87C2:
        X--;
        _n = _z = X;
        if (X < 0x80) goto L879D;
        Back();
        return;
    }

    private void At_193AC()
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

    private void RTS_195AD()
    {
        Back();
        return;
    }

    private void EnemyInitRoutinesRedJar_19620()
    {
        A = 0x11;
        _n = _z = A;
        R[(byte)(0xAF + X)] = A;
        Back();
        return;
    }

    private void EnemyInitRoutinesRedBlueDeeler_19625()
    {
        A = R[(byte)(0x2A + X)];
        R[0x5DD] = A;
        C = false;
        Add(0x60);
        _n = _z = A;
        R[0x5DC] = A;
        Back();
        return;
    }

    private void EnemyInitRoutinesMoblinDairaGoriya_19631()
    {
        R[(byte)(0xAF + X)]--;
        _n = _z = R[(byte)(0xAF + X)];
        Back();
        return;
    }

    private void At_19634()
    {
        From(0x9636); At_19EB2(); if (_to != 0x9636) return;
        if (_z != 0) { VariousProjectiles_19639(); return; }
        VariousProjectiles_19639(); return;
    }

    private void VariousProjectiles_19639()
    {
        A = 0xFE;
        _n = _z = A;
        R[0x584 + X] = A;
        At_1963E(); return;
    }

    private void At_1963E()
    {
        R[0x584 + X]++;
        R[0x584 + X]++;
        _n = _z = R[0x584 + X];
        At_196FF();
        return;
    }

    private void At_19647()
    {
        Y = 0x04;
        R[0x44C + X]++;
        A = R[0x44C + X];
        A &= 0x10;
        _n = _z = A;
        if (A == 0) goto L9655;
        Y = 0xFC;
        _n = _z = Y;
    L9655:
        R[(byte)(0x77 + X)] = Y;
        At_196FF();
        return;
    }

    private void At_1965A()
    {
        From(0x965C); At_196EB(); if (_to != 0x965C) return;
        VariousProjectiles_19639();
        return;
    }

    private void At_19664()
    {
        From(0x9666); At_196EB(); if (_to != 0x9666) return;
        A = R[0x12];
        C = (A & 1) != 0;
        A = (byte)(A >> 1);
        if (!C) goto L9680;
        A = 0x80;
        R[0xED] = A;
        A = R[0x584 + X];
        if (A >= 0x80) goto L967D;
        if (A == 0) goto L9680;
        R[0x584 + X]--;
        R[0x584 + X]--;
    L967D:
        R[0x584 + X]++;
    L9680:
        A = R[0x44C + X];
        _n = _z = A;
        if (A >= 0x80) { At_196B4(); return; }
        if (A != 0) { At_196B1(); return; }
        Y = R[0x458 + X];
        A = Read(0x9662 + Y);
        _n = _z = A;
        At_1968D(); return;
    }

    private void At_1968D()
    {
        R[0x584 + X] = A;
        Y = R[0x452 + X];
        A = R[(byte)(0x77 + X)];
        C = false;
        Add(Read(0x965F + Y));
        R[(byte)(0x77 + X)] = A;
        Y = 0x02;
        _n = (byte)(A - 0x00);
        if (_n >= 0x80) goto L96A2;
        Y--;
    L96A2:
        R[(byte)(0x66 + X)] = Y;
        A &= 0x3F;
        C = A >= 0x20;
        _n = _z = (byte)(A - 0x20);
        At_196A8(); return;
    }

    private void At_196A8()
    {
        if (_z != 0) { At_196B4(); return; }
        A = 0xFF;
        _n = _z = A;
        R[0x44C + X] = A;
        if (_z != 0) { At_196B4(); return; }
        At_196B1(); return;
    }

    private void At_196B1()
    {
        R[0x44C + X]--;
        _n = _z = R[0x44C + X];
        At_196B4(); return;
    }

    private void At_196B4()
    {
        From(0x96B6); At_196FF(); if (_to != 0x96B6) return;
        Y = R[0x44C + X];
        Y--;
        _n = _z = Y;
        if (Y < 0x80) { At_196EA(); return; }
        A = R[0x45E + X];
        X = A;
        A = R[(byte)(0xB6 + X)];
        C = A >= 0x01;
        _n = _z = (byte)(A - 0x01);
        if (A != 0x01) { At_196EA(); return; }
        A = R[(byte)(0x4E + X)];
        Sub(R[0x72C]);
        Y = 0x00;
        _n = _z = Y;
        From(0x96D0); At_7E94C(); if (_to != 0x96D0) return;
        Y = 0x03;
    L96D3:
        A = R[0x004 + Y];
        R[0x000 + Y] = A;
        Y--;
        if (Y < 0x80) goto L96D3;
        X = R[0x10];
        _n = _z = X;
        From(0x96E0); At_7E469(); if (_to != 0x96E0) return;
        From(0x96E3); IdemMaybe_7E9F9(); if (_to != 0x96E3) return;
        if (!C) { At_196EA(); return; }
        A = 0x00;
        _n = _z = A;
        R[(byte)(0x87 + X)] = A;
        At_196EA(); return;
    }

    private void At_196EA()
    {
        Back();
        return;
    }

    private void At_196EB()
    {
        Y = 0x02;
        A = R[(byte)(0x77 + X)];
        if (A >= 0x80) goto L96F2;
        Y--;
    L96F2:
        A = Y;
        C = A >= R[(byte)(0x66 + X)];
        _n = _z = (byte)(A - R[(byte)(0x66 + X)]);
        if (A == R[(byte)(0x66 + X)]) { At_196EA(); return; }
        A = Pull();
        A = Pull();
        R[0x584 + X]++;
        R[0x584 + X]++;
        _n = _z = R[0x584 + X];
        At_196FF(); return;
    }

    private void At_196FF()
    {
        From(0x9701); At_7DED4(); if (_to != 0x9701) return;
        A = R[0xCA];
        A &= 0xFC;
        _n = _z = A;
        if (A == 0) goto L970D;
        A = 0x00;
        _n = _z = A;
        R[(byte)(0x87 + X)] = A;
        Back();
        return;
    L970D:
        From(0x970F); At_19718(); if (_to != 0x970F) return;
        From(0x9712); At_7E48A(); if (_to != 0x9712) return;
        At_7E3B9();
        return;
    }

    private void At_19718()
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
        R[0x00] = A;
        A = R[0xCE];
        R[0x01] = A;
        R[0x203 + Y] = A;
        A = Pull();
        Y = A;
        A = Read(0x6EAD + Y);
        Push(A);
        A = Read(0x6EB6 + Y);
        R[0x03] = A;
        Y = R[(byte)(0x66 + X)];
        R[0x02] = Y;
        A |= Read(0x9715 + Y);
        Y = R[(byte)(0x97 + X)];
        R[0x202 + Y] = A;
        A = Pull();
        _n = _z = A;
        R[0x201 + Y] = A;
        Go(Word(0x0E));
        return;
    }

    private void ProjectilesRoutinesDesertRock_19759()
    {
        A = R[0x12];
        A &= 0x30;
        A = (byte)(A >> 1);
        A = (byte)(A >> 1);
        A = (byte)(A >> 1);
        C = (A & 1) != 0;
        A = (byte)(A >> 1);
        X = A;
        A = R[0x200 + Y];
        Add(Read(0x9755 + X));
        R[0x200 + Y] = A;
        X = R[0x10];
        _n = _z = X;
        ProjectilesRoutinesOctorokRockOrFlame_1976D(); return;
    }

    private void ProjectilesRoutinesOctorokRockOrFlame_1976D()
    {
        A = R[0x12];
        A = (byte)(A << 1);
        A = (byte)(A << 1);
        A = (byte)(A << 1);
        A = (byte)(A << 1);
        C = (A & 0x80) != 0;
        A = (byte)(A << 1);
        A &= 0x80;
        A |= R[0x202 + Y];
        _n = _z = A;
        if (A != 0) { At_19785(); return; }
        ProjectilesRoutinesRaisingBubble_1977B(); return;
    }

    private void ProjectilesRoutinesRaisingBubble_1977B()
    {
        A = R[0x12];
        A = (byte)(A << 1);
        A = (byte)(A << 1);
        A = (byte)(A << 1);
        C = true;
        A = (byte)(A << 1 | (C ? 1 : 0));
        C = (A & 0x80) != 0;
        A = (byte)(A << 1);
        A &= 0x43;
        _n = _z = A;
        At_19785(); return;
    }

    private void At_19785()
    {
        R[0x202 + Y] = A;
        Back();
        return;
    }

    private void ProjectilesRoutinesMoblinSpear_19789()
    {
        A = R[0x40E + X];
        Push(A);
        A = R[0x45E + X];
        if (A == 0) goto L9794;
        R[0x03] = A;
    L9794:
        A = 0x00;
        R[0xC9] = A;
        R[0x40E + X] = A;
        X = 0x48;
        _n = _z = X;
        From(0x979F); At_7F0D7(); if (_to != 0x979F) return;
        A = Pull();
        _n = _z = A;
        R[0x40E + X] = A;
        Back();
        return;
    }

    private void ProjectilesRoutinesBoomerang_197A9()
    {
        A = R[0x12];
        A = (byte)(A >> 1);
        C = (A & 1) != 0;
        A = (byte)(A >> 1);
        A &= 0x03;
        Y = R[(byte)(0x66 + X)];
        Y--;
        if (Y != 0) goto L97B6;
        A ^= 0x03;
    L97B6:
        Y = A;
        A = Read(0x97A5 + Y);
        Y = R[(byte)(0x97 + X)];
        _n = _z = Y;
        R[0x202 + Y] = A;
        Back();
        return;
    }

    private void ProjectilesRoutinesRedDariaAxe_197C0()
    {
        A = R[0x12];
        A &= 0x04;
        R[0x00] = A;
        A = 0xF6;
        C = false;
        Add(R[0x00]);
        R[0x201 + Y] = A;
        X = 0x02;
        A = R[0x12];
        A &= 0x08;
        if (A != 0) goto L97D8;
        X = 0xC2;
    L97D8:
        R[0x00] = X;
        X = R[0x10];
        A = R[(byte)(0x66 + X)];
        C = A >= 0x01;
        if (A != 0x01) goto L97E8;
        A = R[0x00];
        A ^= 0x40;
        R[0x00] = A;
    L97E8:
        A = R[0x00];
        _n = _z = A;
        R[0x202 + Y] = A;
        Back();
        return;
    }

    private void At_197F2()
    {
        Y = 0x05;
    L97F4:
        A = R[0x087 + Y];
        if (A == 0) goto L97FD;
        Y--;
        _n = _z = Y;
        if (Y < 0x80) goto L97F4;
        Back();
        return;
    L97FD:
        R[0x45E + Y] = A;
        A = 0x05;
        R[0x087 + Y] = A;
        A = R[(byte)(0x4E + X)];
        R[0x00] = Y;
        Y = R[(byte)(0x60 + X)];
        Add(Read(0x97EF + Y));
        Y = R[0x00];
        R[0x054 + Y] = A;
        Y = R[(byte)(0x60 + X)];
        A = R[(byte)(0x3C + X)];
        Add(Read(0x97EF + Y));
        Y = R[0x00];
        R[0x042 + Y] = A;
        A = R[(byte)(0x2A + X)];
        Add(0x05);
        R[0x030 + Y] = A;
        A = R[(byte)(0x1A + X)];
        Add(0x00);
        R[0x020 + Y] = A;
        R[0x00] = Y;
        A = R[(byte)(0x60 + X)];
        R[0x066 + Y] = A;
        Y = A;
        A = Read(0x97ED + Y);
        Y = R[0x00];
        R[0x077 + Y] = A;
        A = 0xE8;
        R[0x584 + Y] = A;
        A = R[(byte)(0xA1 + X)];
        C = A >= 0x14;
        _n = _z = (byte)(A - 0x14);
        if (A != 0x14) goto L984D;
        A = 0x01;
        _n = _z = A;
        R[0x45E + Y] = A;
    L984D:
        Back();
        return;
    }

    private void EnemyInitRoutinesBubbleRockBagoBagoMobyDumbMobli_1984E()
    {
        Y = 0x05;
    L9850:
        C = Y >= R[0x10];
        if (Y == R[0x10]) goto L9860;
        A = R[0x0B6 + Y];
        if (A == 0) goto L9860;
        A = R[0x0A1 + Y];
        C = A >= R[(byte)(0xA1 + X)];
        if (A == R[(byte)(0xA1 + X)]) goto L9864;
    L9860:
        Y--;
        _n = _z = Y;
        if (Y < 0x80) goto L9850;
        Back();
        return;
    L9864:
        A = Y;
        X = A;
        _n = _z = X;
        From(0x9868); At_7DD3D(); if (_to != 0x9868) return;
        X = R[0x10];
        _n = _z = X;
        Back();
        return;
    }

    private void EnemyInitRoutinesGeldarm_1986C()
    {
        A = 0x01;
        R[(byte)(0xAF + X)] = A;
        C = (A & 1) != 0;
        A = (byte)(A >> 1);
        R[(byte)(0x60 + X)] = A;
        A = R[(byte)(0x2A + X)];
        Add(0x3F);
        _n = _z = A;
        R[(byte)(0x81 + X)] = A;
        Back();
        return;
    }

    private void EnemyRoutines1Megmat_1987E()
    {
        From(0x9880); EnemyStopsWhenHit_7DA02(); if (_to != 0x9880) return;
        A = R[(byte)(0xA8 + X)];
        A &= 0x08;
        _n = _z = A;
        if (A == 0) goto L988C;
        From(0x9889); At_7DAC7(); if (_to != 0x9889) return;
        R[(byte)(0x2A + X)]++;
    L988C:
        A = R[(byte)(0xA8 + X)];
        A &= 0x03;
        _n = _z = A;
        if (A == 0) goto L9895;
        From(0x9894); ChangeEnemyFacingDirectionAndXVelocity_7E8EB(); if (_to != 0x9894) return;
    L9895:
        From(0x9897); SimpleHorizontalMovement_7DEB8(); if (_to != 0x9897) return;
        A = R[(byte)(0xA8 + X)];
        A &= 0x04;
        if (A == 0) goto L98B2;
        A = R[0x51B + X];
        A &= 0x01;
        Y = A;
        A = Read(0x987C + Y);
        _n = _z = A;
        R[0x57E + X] = A;
        From(0x98AC); DetermineEnemyFacingDirectionRelativeToLink_7DC91(); if (_to != 0x98AC) return;
        A = Read(0x987A + Y);
        R[(byte)(0x71 + X)] = A;
    L98B2:
        A = 0x30;
        _n = _z = A;
        R[0x00] = A;
        R[0x02] = A;
        From(0x98BA); At_7DECE(); if (_to != 0x98BA) return;
        From(0x98BD); At_7DE3D(); if (_to != 0x98BD) return;
        LinkCollisionDetection_7D6C1();
        return;
    }

    private void EnemyRoutines1Lowder_198C3()
    {
        From(0x98C5); EnemyStopsWhenHit_7DA02(); if (_to != 0x98C5) return;
        From(0x98C8); LinkCollisionDetection_7D6C1(); if (_to != 0x98C8) return;
        From(0x98CB); At_7DE3D(); if (_to != 0x98CB) return;
        A = R[(byte)(0x71 + X)];
        Push(A);
        A = R[(byte)(0x60 + X)];
        _n = _z = A;
        Push(A);
        From(0x98D4); DetermineEnemyFacingDirectionRelativeToLink_7DC91(); if (_to != 0x98D4) return;
        A = Pull();
        R[(byte)(0x60 + X)] = A;
        Y++;
        A = Y;
        C = A >= R[(byte)(0x60 + X)];
        _n = _z = (byte)(A - R[(byte)(0x60 + X)]);
        if (A != R[(byte)(0x60 + X)]) goto L98E0;
        C = (R[(byte)(0x71 + X)] & 0x80) != 0;
        R[(byte)(0x71 + X)] = (byte)(R[(byte)(0x71 + X)] << 1);
        _n = _z = R[(byte)(0x71 + X)];
    L98E0:
        From(0x98E2); SimpleHorizontalMovement_7DEB8(); if (_to != 0x98E2) return;
        A = Pull();
        R[(byte)(0x71 + X)] = A;
        A = R[0x29];
        C = false;
        Add(0x10);
        C = A >= R[(byte)(0x2A + X)];
        if (A != R[(byte)(0x2A + X)]) goto L9901;
        A = R[0x504 + X];
        if (A != 0) goto L9901;
        A = 0xA0;
        _n = _z = A;
        R[0x504 + X] = A;
        From(0x98FB); DetermineEnemyFacingDirectionRelativeToLink_7DC91(); if (_to != 0x98FB) return;
        A = Read(0x98C1 + Y);
        R[(byte)(0x71 + X)] = A;
    L9901:
        A = R[(byte)(0xA8 + X)];
        A &= 0x04;
        _n = _z = A;
        if (A == 0) goto L9910;
        From(0x9909); FloorYPosition_7DAC1(); if (_to != 0x9909) return;
        A = R[(byte)(0xA8 + X)];
        A &= 0x03;
        _n = _z = A;
        if (A == 0) goto L992A;
    L9910:
        A = R[(byte)(0x81 + X)];
        if (A == 0) goto L991F;
        A = 0x20;
        R[0x00] = A;
        A = 0x03;
        _n = _z = A;
        R[0x02] = A;
        At_7DECE();
        return;
    L991F:
        R[(byte)(0x81 + X)]++;
        _n = _z = R[(byte)(0x81 + X)];
        From(0x9923); ChangeEnemyFacingDirectionAndXVelocity_7E8EB(); if (_to != 0x9923) return;
        From(0x9926); SimpleHorizontalMovement_7DEB8(); if (_to != 0x9926) return;
        SimpleHorizontalMovement_7DEB8();
        return;
    L992A:
        R[(byte)(0x81 + X)] = A;
        Back();
        return;
    }

    private void EnemyRoutines1DumbMoblinGenerator_1992F()
    {
        A = R[0x5C9];
        _n = _z = A;
        if (A != 0) goto L994E;
        From(0x9936); EnemyRoutines1Generators_19B31(); if (_to != 0x9936) return;
        if (C) goto L994E;
        X = R[0x00];
        R[(byte)(0xC2 + X)]--;
        A = 0x22;
        R[(byte)(0xA1 + X)] = A;
        Y = R[(byte)(0x60 + X)];
        A = Read(0x992C + Y);
        R[(byte)(0x71 + X)] = A;
        A = 0xA0;
        R[(byte)(0x2A + X)] = A;
        X = R[0x10];
        _n = _z = X;
    L994E:
        Back();
        return;
    }

    private void EnemyRoutines1DumbMoblin_1994F()
    {
        A = 0x08;
        _n = _z = A;
        R[0x504 + X] = A;
        From(0x9956); EnemyStopsWhenHit_7DA02(); if (_to != 0x9956) return;
        From(0x9959); At_7DE3D(); if (_to != 0x9959) return;
        From(0x995C); At_7E563(); if (_to != 0x995C) return;
        From(0x995F); LinkCollisionDetection_7D6C1(); if (_to != 0x995F) return;
        From(0x9962); At_19B22(); if (_to != 0x9962) return;
        From(0x9965); Gravity_7DEBE(); if (_to != 0x9965) return;
        A = R[(byte)(0xA8 + X)];
        A &= 0x04;
        _n = _z = A;
        if (A == 0) goto L996F;
        FloorYPosition_7DAC1();
        return;
    L996F:
        Back();
        return;
    }

    private void EnemyRoutines1Goriya_19972()
    {
        A = R[(byte)(0x81 + X)];
        _n = _z = A;
        if (A == 0) { At_199EB(); return; }
        A &= 0x01;
        _n = _z = A;
        if (A != 0) goto L9980;
        From(0x997C); Display_7EF11(); if (_to != 0x997C) return;
        From(0x997F); At_7E558(); if (_to != 0x997F) return;
    L9980:
        A = R[0x504 + X];
        _n = _z = A;
        if (A != 0) { At_199EB(); return; }
        A = R[(byte)(0xA1 + X)];
        C = A >= 0x19;
        _n = _z = (byte)(A - 0x19);
        if (A < 0x19) goto L99C9;
        From(0x998D); SpawnNewProjectile_7DBCE(); if (_to != 0x998D) return;
        if (C) goto L99C6;
        A = X;
        R[0x45E + Y] = A;
        A = R[0x066 + Y];
        R[0x452 + Y] = A;
        A = R[(byte)(0x81 + X)];
        C = (A & 1) != 0;
        A = (byte)(A >> 1);
        R[0x458 + Y] = A;
        X = A;
        A = Read(0x9970 + X);
        X = R[0x10];
        Add(R[(byte)(0x2A + X)]);
        R[0x030 + Y] = A;
        A = R[0x51B + X];
        A &= 0x10;
        X = R[0x458 + Y];
        if (X == 0) goto L99B7;
        A = 0xF0;
    L99B7:
        R[0x584 + Y] = A;
        X = R[0x10];
        A = 0x20;
        R[0x44C + Y] = A;
        A = 0x06;
        R[0x087 + Y] = A;
    L99C6:
        goto L99EE;
    L99C9:
        R[(byte)(0x81 + X)]++;
        A = R[(byte)(0x81 + X)];
        C = A >= 0x03;
        if (A == 0x03) goto L99EE;
        C = A >= 0x05;
        if (A >= 0x05) goto L99EE;
        C = A >= 0x04;
        _n = _z = (byte)(A - 0x04);
        if (A != 0x04) { At_199E6(); return; }
        A = R[(byte)(0xA1 + X)];
        C = A >= 0x15;
        _n = _z = (byte)(A - 0x15);
        if (A == 0x15) { At_199E6(); return; }
        From(0x99E1); At_197F2(); if (_to != 0x99E1) return;
        A = 0x05;
        _n = _z = A;
        R[(byte)(0x81 + X)] = A;
        At_199E6(); return;
    L99EE:
        A = 0x00;
        _n = _z = A;
        R[(byte)(0x81 + X)] = A;
        At_199F2(); return;
    }

    private void At_199E6()
    {
        A = 0x10;
        _n = _z = A;
        R[0x504 + X] = A;
        At_199EB(); return;
    }

    private void At_199EB()
    {
        At_199F2();
        return;
    }

    private void At_199F2()
    {
        A = 0x16;
        Y = R[(byte)(0xA1 + X)];
        C = Y >= 0x14;
        if (Y == 0x14) goto L99FE;
        C = Y >= 0x19;
        _n = _z = (byte)(Y - 0x19);
        if (Y < 0x19) goto L9A00;
    L99FE:
        A = 0x60;
        _n = _z = A;
    L9A00:
        At_19A22();
        return;
    }

    private void EnemyRoutines1Daira_19A15()
    {
        From(0x9A17); At_19AD1(); if (_to != 0x9A17) return;
        A = 0x1E;
        Y = R[(byte)(0xA1 + X)];
        C = Y >= 0x18;
        _n = _z = (byte)(Y - 0x18);
        if (Y != 0x18) { At_19A22(); return; }
        A = 0x37;
        _n = _z = A;
        At_19A22(); return;
    }

    private void At_19A22()
    {
        R[0x5E5] = A;
        C = (A & 0x80) != 0;
        A = (byte)(A << 1);
        _n = _z = A;
        R[0x5E6] = A;
        From(0x9A2B); At_7DE3D(); if (_to != 0x9A2B) return;
        From(0x9A2E); LinkCollisionDetection_7D6C1(); if (_to != 0x9A2E) return;
        From(0x9A31); Gravity_7DEBE(); if (_to != 0x9A31) return;
        A = R[(byte)(0xA8 + X)];
        A &= 0x04;
        _n = _z = A;
        if (A == 0) goto L9A3B;
        From(0x9A3A); FloorYPosition_7DAC1(); if (_to != 0x9A3A) return;
    L9A3B:
        From(0x9A3D); At_19B0A(); if (_to != 0x9A3D) return;
        From(0x9A40); DetermineEnemyFacingDirectionRelativeToLink_7DC91(); if (_to != 0x9A40) return;
        A = R[0x0F];
        C = false;
        Add(R[0x5E5]);
        C = A >= R[0x5E6];
        if (A < R[0x5E6]) goto L9A6B;
        A = R[0x0F];
        Add(0x50);
        if (A >= 0xA0) goto L9A64;
        A = R[(byte)(0xA1 + X)];
        C = A >= 0x18;
        _n = _z = (byte)(A - 0x18);
        if (A >= 0x18) goto L9A61;
        A = R[(byte)(0x81 + X)];
        _n = _z = A;
        if (A != 0) goto L9A61;
        From(0x9A60); At_19A82(); if (_to != 0x9A60) return;
    L9A61:
        From(0x9A63); DetermineEnemyFacingDirectionRelativeToLink_7DC91(); if (_to != 0x9A63) return;
    L9A64:
        A = Read(0x9A13 + Y);
        C = (A & 0x80) != 0;
        A = (byte)(A << 1);
        _n = _z = A;
        R[(byte)(0x71 + X)] = A;
        Back();
        return;
    L9A6B:
        Y = R[(byte)(0xA1 + X)];
        A = Read(0x99F7 + Y);
        R[(byte)(0xAF + X)]++;
        A &= R[(byte)(0xAF + X)];
        _n = _z = A;
        if (A != 0) { At_19AAB(); return; }
        A = R[0x51B + X];
        A &= Read(0x99EF + Y);
        _n = _z = A;
        if (A != 0) { At_19A82(); return; }
        A = 0xE0;
        _n = _z = A;
        R[(byte)(0xAF + X)] = A;
        At_19A82(); return;
    }

    private void At_19A82()
    {
        Y = 0x01;
        A = R[(byte)(0xA1 + X)];
        C = A >= 0x14;
        if (A == 0x14) goto L9AA2;
        C = A >= 0x17;
        if (A == 0x17) goto L9AA4;
        C = A >= 0x18;
        if (A == 0x18) goto L9AA4;
        A = R[0x51B + X];
        C = (A & 1) != 0;
        A = (byte)(A >> 1);
        if (C) goto L9A9E;
        A &= 0x02;
        Y = A;
        Y++;
        if (Y != 0) goto L9AA4;
    L9A9E:
        A = R[0x17];
        if (A != 0) goto L9AA4;
    L9AA2:
        Y++;
        Y++;
    L9AA4:
        R[(byte)(0x81 + X)] = Y;
        A = 0x18;
        _n = _z = A;
        R[0x504 + X] = A;
        At_19AAB(); return;
    }

    private void At_19AAB()
    {
        A = 0x00;
        R[(byte)(0x71 + X)] = A;
        A = R[0xA7];
        A &= 0x03;
        _n = _z = A;
        if (A != 0) goto L9ACE;
        A = R[0x742];
        if (A == 0) goto L9ABE;
        A = R[0x70];
        if (A != 0) goto L9AC9;
    L9ABE:
        Y = 0x04;
        A = R[0x12];
        A &= 0x40;
        if (A != 0) goto L9AC8;
        Y = 0xFC;
    L9AC8:
        A = Y;
    L9AC9:
        R[(byte)(0x71 + X)] = A;
        C = (A & 0x80) != 0;
        A = (byte)(A << 1);
        _c = (R[(byte)(0x71 + X)] & 1) != 0;
        R[(byte)(0x71 + X)] = (byte)(R[(byte)(0x71 + X)] >> 1 | (C ? 0x80 : 0));
        C = _c;
        _n = _z = R[(byte)(0x71 + X)];
    L9ACE:
        Back();
        return;
    }

    private void At_19AD1()
    {
        A = R[(byte)(0x81 + X)];
        _n = _z = A;
        if (A == 0) goto L9B04;
        A = R[0x504 + X];
        _n = _z = A;
        if (A != 0) goto L9B04;
        R[(byte)(0x81 + X)]++;
        Y = R[(byte)(0xA1 + X)];
        A = R[(byte)(0x81 + X)];
        T = Read(0x9AB8 + Y);
        C = A >= T;
        _z = (byte)(A - T);
        if (_z == 0) goto L9B05;
        C = A >= 0x02;
        _n = _z = (byte)(A - 0x02);
        if (A != 0x02) goto L9AFF;
        From(0x9AEB); Display_7EF11(); if (_to != 0x9AEB) return;
        From(0x9AEE); At_7E558(); if (_to != 0x9AEE) return;
        A = R[(byte)(0xA1 + X)];
        C = A >= 0x18;
        _n = _z = (byte)(A - 0x18);
        if (A != 0x18) goto L9AFF;
        From(0x9AF7); SpawnNewProjectile_7DBCE(); if (_to != 0x9AF7) return;
        if (C) goto L9AFF;
        A = 0x07;
        R[0x087 + Y] = A;
    L9AFF:
        A = 0x05;
        _n = _z = A;
        R[0x504 + X] = A;
    L9B04:
        Back();
        return;
    L9B05:
        A = 0x00;
        _n = _z = A;
        R[(byte)(0x81 + X)] = A;
        Back();
        return;
    }

    private void At_19B0A()
    {
        A = R[0x43E + X];
        _n = _z = A;
        if (A == 0) goto L9B1E;
        R[0x43E + X]--;
        if (R[0x43E + X] < 0x80) goto L9B1A;
        R[0x43E + X]++;
        R[0x43E + X]++;
    L9B1A:
        R[(byte)(0x71 + X)] = A;
        A = Pull();
        A = Pull();
        _n = _z = A;
    L9B1E:
        At_19B22();
        return;
    }

    private void At_19B22()
    {
        goto L9B22;
    L9B21:
        Back();
        return;
    L9B22:
        A = R[(byte)(0xA8 + X)];
        A &= 0x03;
        _n = _z = A;
        if (A != 0) goto L9B21;
        SimpleHorizontalMovement_7DEB8();
        return;
    }

    private void EnemyRoutines1Generators_19B31()
    {
        A = R[0x12];
        A &= 0x7F;
        if (A != 0) goto L9B44;
        A = R[(byte)(0xA1 + X)];
        R[0x0D] = A;
        X = 0x05;
    L9B3D:
        A = R[(byte)(0xB6 + X)];
        if (A == 0) goto L9B48;
        X--;
        if (X < 0x80) goto L9B3D;
    L9B44:
        X = R[0x10];
        _n = _z = X;
        C = true;
        Back();
        return;
    L9B48:
        R[(byte)(0xB6 + X)]++;
        A = 0xFF;
        R[0x0BC + X] = A;
        A = 0x03;
        R[0x0C2 + X] = A;
        A = 0x1E;
        R[(byte)(0xA1 + X)] = A;
        A = R[0x51B + X];
        A &= 0x01;
        Y = A;
        A = R[0x0D];
        C = A >= 0x21;
        if (A != 0x21) goto L9B66;
        Y++;
        Y++;
    L9B66:
        A = R[0x72C];
        Add(Read(0x9B2D + Y));
        R[(byte)(0x4E + X)] = A;
        A = R[0x72A];
        Add(0x00);
        R[(byte)(0x3C + X)] = A;
        A = 0x20;
        _n = _z = A;
        R[(byte)(0x2A + X)] = A;
        R[0x57E + X] = A;
        From(0x9B7E); DetermineEnemyFacingDirectionRelativeToLink_7DC91(); if (_to != 0x9B7E) return;
        A = 0x01;
        R[(byte)(0x1A + X)] = A;
        A = (byte)(A >> 1);
        R[0x40E + X] = A;
        R[(byte)(0xAF + X)] = A;
        R[(byte)(0x71 + X)] = A;
        R[0x444 + X] = A;
        R[0x00] = X;
        X = R[0x10];
        _n = _z = X;
        C = false;
        Back();
        return;
    }

    private void EnemyRoutines1Moby_19B94()
    {
        From(0x9B96); EnemyStopsWhenHit_7DA02(); if (_to != 0x9B96) return;
        A = R[(byte)(0x2A + X)];
        C = A >= R[0x29];
        _n = _z = (byte)(A - R[0x29]);
        if (A < R[0x29]) goto L9BA7;
        Y = R[(byte)(0x60 + X)];
        A = Read(0x9B2A + Y);
        _n = _z = A;
        R[(byte)(0x71 + X)] = A;
        From(0x9BA6); At_7DAC7(); if (_to != 0x9BA6) return;
    L9BA7:
        From(0x9BA9); SimpleVerticalMovement_7DEC8(); if (_to != 0x9BA9) return;
        From(0x9BAC); SimpleHorizontalMovement_7DEB8(); if (_to != 0x9BAC) return;
        From(0x9BAF); At_7DE40(); if (_to != 0x9BAF) return;
        LinkCollisionDetection_7D6C1();
        return;
    }

    private void EnemyRoutines1Geldarm_19BB5()
    {
        A = R[(byte)(0xAF + X)];
        if (A != 0) goto L9BEE;
        Y = R[(byte)(0x60 + X)];
        if (Y != 0) goto L9BCA;
        A = R[(byte)(0x2A + X)];
        C = false;
        AddOnly(Read(0x9BB3 + Y));
        R[(byte)(0x2A + X)] = A;
        A = R[0x504 + X];
        if (A != 0) goto L9C35;
    L9BCA:
        A = R[(byte)(0x2A + X)];
        C = false;
        AddOnly(Read(0x9BB3 + Y));
        R[(byte)(0x2A + X)] = A;
        A = 0x05;
        R[0x504 + X] = A;
        A = R[(byte)(0x81 + X)];
        C = true;
        Sub(R[(byte)(0x2A + X)]);
        if (A != 0) goto L9BE6;
        A = 0x80;
        R[0x504 + X] = A;
        goto L9C2C;
    L9BE6:
        C = A >= 0x40;
        _n = _z = (byte)(A - 0x40);
        if (A != 0x40) goto L9C3D;
        A = 0x01;
        R[(byte)(0xAF + X)] = A;
    L9BEE:
        A = R[0xC9];
        _n = _z = A;
        if (A != 0) goto L9C3D;
        A = R[(byte)(0x2A + X)];
        AddOnly(0x08);
        R[0x05] = A;
        A = R[(byte)(0x81 + X)];
        C = true;
        Sub(R[(byte)(0x2A + X)]);
        R[0x07] = A;
        A = R[0xCD];
        R[0x04] = A;
        A = 0x08;
        _n = _z = A;
        R[0x06] = A;
        From(0x9C09); At_7E9A2(); if (_to != 0x9C09) return;
        From(0x9C0C); IdemMaybe_7E9F9(); if (_to != 0x9C0C) return;
        if (!C) goto L9C1E;
        A = 0x00;
        R[(byte)(0xAF + X)] = A;
        A = 0x01;
        R[0x504 + X] = A;
        A = 0x10;
        _n = _z = A;
        R[0xED] = A;
        if (_z != 0) goto L9C2C;
    L9C1E:
        From(0x9C20); At_7E975(); if (_to != 0x9C20) return;
        From(0x9C23); IdemMaybe_7E9F9(); if (_to != 0x9C23) return;
        if (!C) goto L9C29;
        From(0x9C28); LinkHitRoutine_7E2EF(); if (_to != 0x9C28) return;
    L9C29:
        goto L9C3D;
    L9C2C:
        A = R[(byte)(0x60 + X)];
        A ^= 0x01;
        _n = _z = A;
        R[(byte)(0x60 + X)] = A;
        goto L9C3D;
    L9C35:
        A = R[(byte)(0x2A + X)];
        C = true;
        Sub(Read(0x9BB3 + Y));
        _n = _z = A;
        R[(byte)(0x2A + X)] = A;
    L9C3D:
        From(0x9C3F); At_7DE40(); if (_to != 0x9C3F) return;
        LinkCollisionDetection_7D6C1();
        return;
    }

    private void EnemyRoutines2DumbMoblin_19C43()
    {
        A = R[0x12];
        A &= 0x10;
        A = (byte)(A >> 1);
        A = (byte)(A >> 1);
        A = (byte)(A >> 1);
        C = (A & 1) != 0;
        A = (byte)(A >> 1);
        Add(0x03);
        _n = _z = A;
        R[(byte)(0x81 + X)] = A;
        From(0x9C51); EnemyRoutines2Moblin_19CA4(); if (_to != 0x9C51) return;
        A = R[(byte)(0x91 + X)];
        C = false;
        Add(0x08);
        Y = A;
        A = R[(byte)(0x2A + X)];
        Add(0x10);
        R[0x00] = A;
        A = R[0xCD];
        R[0x01] = A;
        X = 0x38;
        A = R[0x12];
        A &= 0x08;
        _n = _z = A;
        if (A != 0) goto L9C6C;
        X = 0x4A;
        _n = _z = X;
    L9C6C:
        At_7F0D7();
        return;
    }

    private void EnemyRoutines2Goriya_19C6F()
    {
        Y = 0x0C;
        A = R[(byte)(0x81 + X)];
        if (A == 0) goto L9C7D;
        C = A >= 0x01;
        if (A != 0x01) goto L9C8B;
        Y = 0x08;
        if (Y != 0) goto L9C8B;
    L9C7D:
        Y = 0x00;
        A = R[(byte)(0x71 + X)];
        if (A == 0) goto L9C8B;
        A = R[0x12];
        A &= 0x08;
        if (A == 0) goto L9C8B;
        Y = 0x04;
    L9C8B:
        A = Y;
        Y = R[(byte)(0x91 + X)];
        X = A;
        _n = _z = X;
        From(0x9C91); At_7F1F4(); if (_to != 0x9C91) return;
        At_7F0D7();
        return;
    }

    private void EnemyRoutines2Moblin_19CA4()
    {
        A = R[0x02];
        R[0xD9] = A;
        A = R[(byte)(0x81 + X)];
        if (A != 0x02) goto L9CB8;
        A = R[0x504 + X];
        C = A >= 0x08;
        A = R[(byte)(0x81 + X)];
        if (C) goto L9CB8;
        A = (byte)(A >> 1);
    L9CB8:
        R[0x5E4] = A;
        X = A;
        A = Read(0x9C95 + X);
        C = X >= 0x00;
        if (X != 0x00) goto L9CD4;
        X = R[0x10];
        Y = R[(byte)(0x71 + X)];
        if (Y == 0) goto L9CD4;
        Y = 0x24;
        A = R[0x12];
        A &= 0x08;
        if (A == 0) goto L9CD3;
        Y = 0x1E;
    L9CD3:
        A = Y;
    L9CD4:
        X = R[0x10];
        Y = R[(byte)(0x91 + X)];
        X = A;
        _n = _z = X;
        From(0x9CDB); At_7F1F4(); if (_to != 0x9CDB) return;
        From(0x9CDE); At_7F1F4(); if (_to != 0x9CDE) return;
        R[0x0D] = X;
        X = R[0x10];
        A = R[0xC9];
        if (A != 0) goto L9D56;
        A = R[0x5E4];
        if (A == 0) goto L9D56;
        if (A != 0x01) goto L9CF6;
        A = R[0x02];
        A ^= 0x03;
        R[0x02] = A;
    L9CF6:
        A = R[0x00];
        C = true;
        SubOnly(0x18);
        R[0x00] = A;
        A = R[0x5E4];
        if (A < 0x03) goto L9D08;
        A = R[(byte)(0x2A + X)];
        R[0x00] = A;
    L9D08:
        A = R[0x5E4];
        X = A;
        X--;
        A = Read(0x9C9F + X);
        X = A;
        A = R[0xD9];
        if (A != 0x01) goto L9D19;
        X++;
        X++;
    L9D19:
        A = Y;
        Push(A);
        A = Read(0x9C9B + X);
        X = R[0x10];
        Y = R[0x504 + X];
        if (Y < 0x03) goto L9D2C;
        if (Y >= 0x0D) goto L9D2C;
        A = (byte)(A << 1);
    L9D2C:
        C = false;
        Add(R[0x01]);
        R[0x01] = A;
        A = Pull();
        Y = A;
        X = R[0x0D];
        _n = _z = X;
        From(0x9D37); At_7F0D7(); if (_to != 0x9D37) return;
        A = R[0x5E4];
        C = false;
        Add(0x01);
        A &= 0x03;
        if (A != 0) goto L9D56;
        A = 0xF3;
        X = R[0xD9];
        C = X >= 0x02;
        if (X == 0x02) goto L9D50;
        A = 0x0C;
        Y++;
        Y++;
        Y++;
        Y++;
    L9D50:
        Add(R[0x1FB + Y]);
        R[0x1FB + Y] = A;
    L9D56:
        X = R[0x10];
        _n = _z = X;
        Back();
        return;
    }

    private void EnemyRoutines2DairaOrange_19D65()
    {
        A = 0xF6;
        _n = _z = A;
        if (A != 0) { At_19D6B(); return; }
        EnemyRoutines2DairaRed_19D69(); return;
    }

    private void EnemyRoutines2DairaRed_19D69()
    {
        A = 0xF5;
        _n = _z = A;
        At_19D6B(); return;
    }

    private void At_19D6B()
    {
        Write(0x95E6, A);
        A = 0x00;
        R[0x0D] = A;
        A = R[0x02];
        R[0xD9] = A;
        A = R[(byte)(0xA8 + X)];
        A &= 0x04;
        _n = _z = A;
        if (A == 0) { At_19D91(); return; }
        A = R[(byte)(0x71 + X)];
        _n = _z = A;
        if (A == 0) { At_19D91(); return; }
        C = false;
        Add(0x08);
        Y = A;
        A = 0x08;
        C = Y >= 0x11;
        if (Y < 0x11) goto L9D8B;
        C = (A & 1) != 0;
        A = (byte)(A >> 1);
    L9D8B:
        A &= R[0x12];
        _n = _z = A;
        if (A != 0) { At_19D91(); return; }
        R[0x0D]++;
        _n = _z = R[0x0D];
        At_19D91(); return;
    }

    private void At_19D91()
    {
        Y = R[(byte)(0x81 + X)];
        Y--;
        R[0x0E] = Y;
        Y = R[(byte)(0x91 + X)];
        X = 0x16;
        A = R[0x0D];
        _n = _z = A;
        if (A != 0) goto L9DA0;
        X = 0x1A;
        _n = _z = X;
    L9DA0:
        From(0x9DA2); At_7F1F4(); if (_to != 0x9DA2) return;
        From(0x9DA5); At_7F1F4(); if (_to != 0x9DA5) return;
        A = R[0xC9];
        if (A != 0) goto L9DEE;
        X = R[0x0E];
        if (X >= 0x80) goto L9DEE;
        if (X != 0) goto L9DBC;
        A = R[0x02];
        A ^= 0x03;
        R[0x02] = A;
        A = R[0x03];
        A |= 0x80;
        R[0x03] = A;
    L9DBC:
        A = Read(0x9D59 + X);
        X = A;
        _n = _z = X;
        From(0x9DC2); At_7F0D7(); if (_to != 0x9DC2) return;
        A = R[(byte)(0x2A + X)];
        X = R[0x0E];
        C = false;
        AddOnly(Read(0x9D5C + X));
        R[0x1F8 + Y] = A;
        R[0x1FC + Y] = A;
        A = R[0xD9];
        C = (A & 1) != 0;
        A = (byte)(A >> 1);
        if (!C) goto L9DDB;
        A = X;
        C = false;
        AddOnly(0x03);
        X = A;
    L9DDB:
        A = Read(0x9D5F + X);
        Push(A);
        C = false;
        AddOnly(R[0x1FB + Y]);
        R[0x1FB + Y] = A;
        A = Pull();
        C = false;
        Add(R[0x1FF + Y]);
        R[0x1FF + Y] = A;
    L9DEE:
        X = R[0x10];
        _n = _z = X;
        Back();
        return;
    }

    private void EnemyRoutines2Lowder_19DF1()
    {
        A = 0x3C;
        _n = _z = A;
        At_7F0CC();
        return;
    }

    private void EnemyRoutines2Moby_19DF6()
    {
        A = 0x44;
        _n = _z = A;
        At_7F0CC();
        return;
    }

    private void EnemyRoutines2Megmat_19DFB()
    {
        A = R[0x57E + X];
        X = 0x40;
        C = A >= 0x02;
        _n = _z = (byte)(A - 0x02);
        if (_n >= 0x80) goto L9E06;
        X++;
        X++;
        _n = _z = X;
    L9E06:
        At_7F0D7();
        return;
    }

    private void GeldarmBodyTilesLayout_19E0C()
    {
        goto L9E0C;
    L9E09:
        Back();
        return;
    L9E0C:
        A = R[0x40E + X];
        if (A == 0) goto L9E15;
        A &= 0x03;
        R[0x03] = A;
    L9E15:
        A = R[0xC9];
        A &= 0x08;
        _n = _z = A;
        if (A != 0) goto L9E09;
        A = 0x00;
        R[0x00] = A;
        A = R[(byte)(0x81 + X)];
        C = true;
        SubOnly(R[(byte)(0x2A + X)]);
        R[0x02] = A;
    L9E26:;
        if (A < 0x05) goto L9E32;
        R[0x00]++;
        C = true;
        SubOnly(0x05);
        goto L9E26;
    L9E32:
        R[0x01] = A;
        Y = R[(byte)(0x91 + X)];
        A = Y;
        C = false;
        AddOnly(0x14);
        R[0x0F] = A;
        A = R[(byte)(0x2A + X)];
        R[0x200 + Y] = A;
        A = 0x62;
        R[0x201 + Y] = A;
        A = R[0x02];
        if (A != 0) goto L9E53;
        A = Y;
        C = false;
        Add(0x04);
        R[0x0F] = A;
        goto L9E70;
    L9E53:
        A = R[0x200 + Y];
        C = false;
        Add(R[0x00]);
        R[0x204 + Y] = A;
        A = R[0x01];
        if (A == 0) goto L9E6B;
        R[0x01]--;
        A = R[0x204 + Y];
        C = false;
        Add(0x01);
        R[0x204 + Y] = A;
    L9E6B:
        A = 0x64;
        R[0x205 + Y] = A;
    L9E70:
        A = R[0x12];
        A &= 0x10;
        A = (byte)(A << 1);
        A = (byte)(A << 1);
        A |= R[0x03];
        R[0x202 + Y] = A;
        R[0x206 + Y] = A;
        A = R[0xCD];
        R[0x203 + Y] = A;
        R[0x207 + Y] = A;
        Y++;
        Y++;
        Y++;
        Y++;
        C = Y >= R[0x0F];
        if (Y != R[0x0F]) goto L9E53;
        Y = R[(byte)(0x91 + X)];
        A = R[(byte)(0xAF + X)];
        if (A == 0) goto L9EAF;
        A = R[0x12];
        A &= 0x20;
        A = (byte)(A >> 1);
        A = (byte)(A >> 1);
        A = (byte)(A >> 1);
        A = (byte)(A >> 1);
        A = (byte)(A >> 1);
        X = A;
        A = R[0x203 + Y];
        C = false;
        AddOnly(Read(0x9E0A + X));
        R[0x207 + Y] = A;
        C = false;
        Add(Read(0x9E0A + X));
        R[0x203 + Y] = A;
    L9EAF:
        X = R[0x10];
        _n = _z = X;
        Back();
        return;
    }

    private void At_19EB2()
    {
        A = R[0xED];
        A |= 0x40;
        _n = _z = A;
        R[0xED] = A;
        Back();
        return;
    }

    private bool GoIn1(int at)
    {
        switch (at)
        {
            case 0x80EE: At_180EE(); return true;
            case 0x812F: At_1812F(); return true;
            case 0x81A3: BuildPointerForLayerTilesBank1And2_181A3(); return true;
            case 0x81B1: At_181B1(); return true;
            case 0x81F3: ObjectsConstructionObject2highXwide_181F3(); return true;
            case 0x8201: ObjectsConstructionObject1highXwide_18201(); return true;
            case 0x8204: At_18204(); return true;
            case 0x8207: At_18207(); return true;
            case 0x8217: ObjectsConstructionObjectXhigh1wideSingleTileTyp_18217(); return true;
            case 0x821D: ObjectsConstructionObjectXhigh1wide_1821D(); return true;
            case 0x8234: At_18234(); return true;
            case 0x8247: At_18247(); return true;
            case 0x8265: ObjectsConstructionObjectCactus_18265(); return true;
            case 0x828A: ObjectsConstructionObjectLavaPit_1828A(); return true;
            case 0x82BA: ObjectsConstructionObjectElevator_182BA(); return true;
            case 0x82C1: SmallObjectsConstructionLockedDoorYpos8_182C1(); return true;
            case 0x82C8: SmallObjectsConstructionTreeStump_182C8(); return true;
            case 0x82D5: ObjectsConstructionObjectCactusWithStem_182D5(); return true;
            case 0x82EE: SmallObjectsConstructionCross_182EE(); return true;
            case 0x82F2: SmallObjectsConstructionSlantedCross_182F2(); return true;
            case 0x82F9: SmallObjectsConstructionGravestone_182F9(); return true;
            case 0x82FB: At_182FB(); return true;
            case 0x8303: At_18303(); return true;
            case 0x8313: SmallObjectsConstructionDolmen_18313(); return true;
            case 0x8331: SmallObjectsConstructionPitExtendingToGround_18331(); return true;
            case 0x8340: SmallObjectsConstructionZelda_18340(); return true;
            case 0x8352: SmallObjectsConstructionLongCloud_18352(); return true;
            case 0x8358: SmallObjectsConstructionShortCloud_18358(); return true;
            case 0x835A: At_1835A(); return true;
            case 0x8368: CheckForHiddenPalaceSpot_18368(); return true;
            case 0x83A1: At_183A1(); return true;
            case 0x83CF: OverworldLimitCheckJmpFromBank7_183CF(); return true;
            case 0x850C: At_1850C(); return true;
            case 0x879B: TransformCompletedPalacesIntoStone_1879B(); return true;
            case 0x93AC: At_193AC(); return true;
            case 0x95AD: RTS_195AD(); return true;
            case 0x9620: EnemyInitRoutinesRedJar_19620(); return true;
            case 0x9625: EnemyInitRoutinesRedBlueDeeler_19625(); return true;
            case 0x9631: EnemyInitRoutinesMoblinDairaGoriya_19631(); return true;
            case 0x9634: At_19634(); return true;
            case 0x9639: VariousProjectiles_19639(); return true;
            case 0x963E: At_1963E(); return true;
            case 0x9647: At_19647(); return true;
            case 0x965A: At_1965A(); return true;
            case 0x9664: At_19664(); return true;
            case 0x968D: At_1968D(); return true;
            case 0x96A8: At_196A8(); return true;
            case 0x96B1: At_196B1(); return true;
            case 0x96B4: At_196B4(); return true;
            case 0x96EA: At_196EA(); return true;
            case 0x96EB: At_196EB(); return true;
            case 0x96FF: At_196FF(); return true;
            case 0x9718: At_19718(); return true;
            case 0x9759: ProjectilesRoutinesDesertRock_19759(); return true;
            case 0x976D: ProjectilesRoutinesOctorokRockOrFlame_1976D(); return true;
            case 0x977B: ProjectilesRoutinesRaisingBubble_1977B(); return true;
            case 0x9785: At_19785(); return true;
            case 0x9789: ProjectilesRoutinesMoblinSpear_19789(); return true;
            case 0x97A9: ProjectilesRoutinesBoomerang_197A9(); return true;
            case 0x97C0: ProjectilesRoutinesRedDariaAxe_197C0(); return true;
            case 0x97F2: At_197F2(); return true;
            case 0x984E: EnemyInitRoutinesBubbleRockBagoBagoMobyDumbMobli_1984E(); return true;
            case 0x986C: EnemyInitRoutinesGeldarm_1986C(); return true;
            case 0x987E: EnemyRoutines1Megmat_1987E(); return true;
            case 0x98C3: EnemyRoutines1Lowder_198C3(); return true;
            case 0x992F: EnemyRoutines1DumbMoblinGenerator_1992F(); return true;
            case 0x994F: EnemyRoutines1DumbMoblin_1994F(); return true;
            case 0x9972: EnemyRoutines1Goriya_19972(); return true;
            case 0x99E6: At_199E6(); return true;
            case 0x99EB: At_199EB(); return true;
            case 0x99F2: At_199F2(); return true;
            case 0x9A15: EnemyRoutines1Daira_19A15(); return true;
            case 0x9A22: At_19A22(); return true;
            case 0x9A82: At_19A82(); return true;
            case 0x9AAB: At_19AAB(); return true;
            case 0x9AD1: At_19AD1(); return true;
            case 0x9B0A: At_19B0A(); return true;
            case 0x9B22: At_19B22(); return true;
            case 0x9B31: EnemyRoutines1Generators_19B31(); return true;
            case 0x9B94: EnemyRoutines1Moby_19B94(); return true;
            case 0x9BB5: EnemyRoutines1Geldarm_19BB5(); return true;
            case 0x9C43: EnemyRoutines2DumbMoblin_19C43(); return true;
            case 0x9C6F: EnemyRoutines2Goriya_19C6F(); return true;
            case 0x9CA4: EnemyRoutines2Moblin_19CA4(); return true;
            case 0x9D65: EnemyRoutines2DairaOrange_19D65(); return true;
            case 0x9D69: EnemyRoutines2DairaRed_19D69(); return true;
            case 0x9D6B: At_19D6B(); return true;
            case 0x9D91: At_19D91(); return true;
            case 0x9DF1: EnemyRoutines2Lowder_19DF1(); return true;
            case 0x9DF6: EnemyRoutines2Moby_19DF6(); return true;
            case 0x9DFB: EnemyRoutines2Megmat_19DFB(); return true;
            case 0x9E0C: GeldarmBodyTilesLayout_19E0C(); return true;
            case 0x9EB2: At_19EB2(); return true;
        }
        return false;
    }
}
