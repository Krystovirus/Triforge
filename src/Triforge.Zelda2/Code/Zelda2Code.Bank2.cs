// Made by tools/zelda2/translate.py from z2disassembly (CC0, https://github.com/FiendsOfTheElements/z2disassembly).
namespace Triforge.Zelda2;

public sealed partial class Zelda2Code
{
    private void At_280EE()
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

    private void At_2812F()
    {
        A = X;
        _n = _z = A;
        From(0x8132);
        PullAddrFromTableFollowingThisJSRWithIndexOfAThe_7D385();
        return;
    }

    private void BuildAPointerWith81_281A3()
    {
        X = R[0x10C];
        A = Read(0x819B + X);
        R[0x0C] = A;
        A = 0x81;
        R[0x0D] = A;
        Y = 0x08;
        _n = _z = Y;
        At_281B1(); return;
    }

    private void At_281B1()
    {
        A = Read(Word(0x0C) + Y);
        _n = _z = A;
        R[0x10D] = A;
        Back();
        return;
    }

    private void ObjectsConstructionObject2highXwide_281F3()
    {
        From(0x81F5); ObjectsConstructionObject1highXwide_28201(); if (_to != 0x81F5) return;
        A = R[0x00];
        _n = _z = A;
        R[0x112] = A;
        From(0x81FD); At_7DF4C(); if (_to != 0x81FD) return;
        At_28204();
        return;
    }

    private void ObjectsConstructionObject1highXwide_28201()
    {
        From(0x8203); At_28247(); if (_to != 0x8203) return;
        At_28204(); return;
    }

    private void At_28204()
    {
        A = R[0x731];
        _n = _z = A;
        At_28207(); return;
    }

    private void At_28207()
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

    private void ObjectsConstructionObjectXhigh1wideSingleTileTyp_28217()
    {
        From(0x8219); At_28247(); if (_to != 0x8219) return;
        At_28234();
        return;
    }

    private void ObjectsConstructionObjectXhigh1wide_2821D()
    {
        From(0x821F); At_28247(); if (_to != 0x821F) return;
        From(0x8222); SetRAMAddressForObject0E0F_7C944(); if (_to != 0x8222) return;
        A = R[0x112];
        _n = _z = A;
        From(0x8228); At_7DF56(); if (_to != 0x8228) return;
        R[0x730] = A;
        R[0x731]--;
        A = R[0x00];
        _n = _z = A;
        R[0x112] = A;
        At_28234(); return;
    }

    private void At_28234()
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

    private void At_28247()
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

    private void ObjectsConstructionObjectCactus_28265()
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

    private void ObjectsConstructionObjectLavaPit_2828A()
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

    private void ObjectsConstructionObjectElevator_282BA()
    {
        A = R[0x10A];
        _n = _z = A;
        R[0x757] = A;
        Back();
        return;
    }

    private void SmallObjectsConstructionLockedDoorYpos8_282C1()
    {
        A = R[0x10A];
        _n = _z = A;
        R[0x758] = A;
        Back();
        return;
    }

    private void SmallObjectsConstructionTreeStump_282C8()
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

    private void ObjectsConstructionObjectCactusWithStem_282D5()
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

    private void SmallObjectsConstructionCross_282EE()
    {
        X = 0x00;
        _n = _z = X;
        if (X == 0) { At_282FB(); return; }
        SmallObjectsConstructionSlantedCross_282F2(); return;
    }

    private void SmallObjectsConstructionSlantedCross_282F2()
    {
        X = 0x01;
        _n = _z = X;
        if (X != 0) { At_282FB(); return; }
        R[0xC7]--;
        C = A >= R[0xA2];
        _n = _z = (byte)(A - R[0xA2]);
        Lost(0x82FA); return;
    }

    private void SmallObjectsConstructionGravestone_282F9()
    {
        X = 0x02;
        _n = _z = X;
        At_282FB(); return;
    }

    private void At_282FB()
    {
        From(0x82FD); SetRAMAddressForObject0E0F_7C944(); if (_to != 0x82FD) return;
        A = Read(0x82F6 + X);
        _n = _z = A;
        Write(Word(0x0E) + Y, A);
        At_28303(); return;
    }

    private void At_28303()
    {
        Back();
        return;
    }

    private void SmallObjectsConstructionDolmen_28313()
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
        if (X == 0x0E) { At_28303(); return; }
        From(0x832C); At_7DF4C(); if (_to != 0x832C) return;
        X++;
        _n = _z = X;
        goto L8315;
    }

    private void SmallObjectsConstructionPitExtendingToGround_28331()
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

    private void SmallObjectsConstructionZelda_28340()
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

    private void SmallObjectsConstructionLongCloud_28352()
    {
        X = 0x00;
        _n = _z = X;
        if (X == 0) { At_2835A(); return; }
        Lost(0x8356); return;
    }

    private void SmallObjectsConstructionShortCloud_28358()
    {
        X = 0x01;
        _n = _z = X;
        At_2835A(); return;
    }

    private void At_2835A()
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

    private void CheckForHiddenPalaceSpot_28368()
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
        From(0x8391); At_283A1(); if (_to != 0x8391) return;
        ForestChopWithHammer_7DF79();
        return;
    }

    private void At_283A1()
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

    private void At_283CF()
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
        From(0x83E2); At_293BA(); if (_to != 0x83E2) return;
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

    private void At_2850C()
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
        T = Read(0x938C + Y);
        C = A >= T;
        _n = _z = (byte)(A - T);
        Back();
        return;
    }

    private void TransformCompletedPalacesIntoStone_2879B()
    {
        X = 0x03;
        A = R[0x706];
        if (A != 0x02) goto L87A6;
        X = 0x01;
    L87A6:
        A = Read(0x8797 + X);
        if (A == 0xFF) goto L87CB;
        Y = A;
        A = Read(0x0785 + Y);
        if (A == 0) goto L87CB;
        A = Read(0x078D + Y);
        if (A == 0) goto L87CB;
        A = X;
        A = (byte)(A << 1);
        Y = A;
        A = Read(0x878F + Y);
        R[0x0E] = A;
        A = Read(0x8790 + Y);
        R[0x0F] = A;
        Y = 0x00;
        A = 0x0B;
        Write(Word(0x0E) + Y, A);
    L87CB:
        C = X >= 0x03;
        _n = _z = (byte)(X - 0x03);
        if (X == 0x03) goto L87D2;
        X--;
        _n = _z = X;
        if (X < 0x80) goto L87A6;
    L87D2:
        Back();
        return;
    }

    private void UsedForPalisadePass_2938F()
    {
        A = 0x03;
        R[0x05] = A;
        A = R[0x730];
        R[0x04] = A;
    L9398:
        X = 0x0D;
        _n = _z = X;
        From(0x939C); ObjectsConstructionObjectXhigh1wide_2821D(); if (_to != 0x939C) return;
        R[0x731]++;
        R[0x04]++;
        A = R[0x04];
        R[0x730] = A;
        A &= 0x0F;
        if (A != 0) goto L9398;
        A = 0x30;
        R[0x04] = A;
        R[0x730] = A;
        R[0x717]++;
        R[0x05]--;
        _n = _z = R[0x05];
        if (R[0x05] < 0x80) goto L9398;
        Back();
        return;
    }

    private void At_293BA()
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

    private void RTS_295AD()
    {
        Back();
        return;
    }

    private void EnemyInitRoutinesRedJar_29610()
    {
        A = 0x11;
        R[(byte)(0xAF + X)] = A;
        A = R[(byte)(0x4E + X)];
        Add(0x03);
        _n = _z = A;
        R[(byte)(0x4E + X)] = A;
        Back();
        return;
    }

    private void EnemyInitRoutinesRedBlueDeeler_2961B()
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

    private void ProjectilesRoutinesFlame_29627()
    {
        A = R[0xED];
        A |= 0x40;
        _n = _z = A;
        R[0xED] = A;
        if (_z != 0) { ProjectilesRoutinesEnergyBallBlueAndMaceAndLinkD_2962F(); return; }
        ProjectilesRoutinesEnergyBallBlueAndMaceAndLinkD_2962F(); return;
    }

    private void ProjectilesRoutinesEnergyBallBlueAndMaceAndLinkD_2962F()
    {
        A = 0x00;
        _n = _z = A;
        R[0x584 + X] = A;
        At_29665();
        return;
    }

    private void ProjectilesRoutinesRaisingBubbleWithNoYVelocity_29637()
    {
        Y = 0x04;
        R[0x44C + X]++;
        A = R[0x44C + X];
        A &= 0x10;
        _n = _z = A;
        if (A == 0) goto L9645;
        Y = 0xFC;
        _n = _z = Y;
    L9645:
        R[(byte)(0x77 + X)] = Y;
        At_29665();
        return;
    }

    private void ProjectilesRoutinesRockMovesHorizontally_2964A()
    {
        Y = 0x02;
        A = R[(byte)(0x77 + X)];
        if (A >= 0x80) goto L9651;
        Y--;
    L9651:
        A = Y;
        C = A >= R[(byte)(0x66 + X)];
        _n = _z = (byte)(A - R[(byte)(0x66 + X)]);
        if (A == R[(byte)(0x66 + X)]) { ProjectilesRoutinesEnergyBallBlueAndMaceAndLinkD_2962F(); return; }
        R[0x584 + X]++;
        _n = _z = R[0x584 + X];
        if (R[0x584 + X] != 0) { At_29662(); return; }
        ProjectilesRoutinesRockWithGravity_2965B(); return;
    }

    private void ProjectilesRoutinesRockWithGravity_2965B()
    {
        From(0x965D); At_7EA1C(); if (_to != 0x965D) return;
        A = 0xF3;
        _n = _z = A;
        if (C) { At_29670(); return; }
        At_29662(); return;
    }

    private void At_29662()
    {
        R[0x584 + X]++;
        _n = _z = R[0x584 + X];
        At_29665(); return;
    }

    private void At_29665()
    {
        From(0x9667); At_7DED4(); if (_to != 0x9667) return;
        A = R[0xCA];
        A &= 0xFC;
        _n = _z = A;
        if (A == 0) goto L9673;
        A = 0x00;
        _n = _z = A;
        At_29670(); return;
    L9673:
        From(0x9675); At_2967E(); if (_to != 0x9675) return;
        From(0x9678); At_7E48A(); if (_to != 0x9678) return;
        At_7E3B9();
        return;
    }

    private void At_29670()
    {
        R[(byte)(0x87 + X)] = A;
        Back();
        return;
    }

    private void At_2967E()
    {
        A = R[(byte)(0x87 + X)];
        Push(A);
        C = (A & 0x80) != 0;
        A = (byte)(A << 1);
        Y = A;
        A = Read(0x6EC0 + Y);
        R[0x0E] = A;
        A = Read(0x6EC1 + Y);
        _n = _z = A;
        R[0x0F] = A;
        At_2968D(); return;
    }

    private void At_2968D()
    {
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
        A |= Read(0x967B + Y);
        Y = R[(byte)(0x97 + X)];
        R[0x202 + Y] = A;
        A = Pull();
        _n = _z = A;
        R[0x201 + Y] = A;
        Go(Word(0x0E));
        return;
    }

    private void ProjectilesRoutines2EnergyBallTektite_296B3()
    {
        A = R[0x12];
        A &= 0x03;
        _n = _z = A;
        R[0x202 + Y] = A;
        ProjectilesRoutines2EnergyBallBlueNotFlashingCau_296BA(); return;
    }

    private void ProjectilesRoutines2EnergyBallBlueNotFlashingCau_296BA()
    {
        Back();
        return;
    }

    private void ProjectilesRoutines2LinkDoll_296BF()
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
        Add(Read(0x96BB + X));
        R[0x200 + Y] = A;
        X = R[0x10];
        _n = _z = X;
        ProjectilesRoutines2RockHoriFlameRockGravity_296D3(); return;
    }

    private void ProjectilesRoutines2RockHoriFlameRockGravity_296D3()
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
        if (A != 0) { At_296EB(); return; }
        ProjectilesRoutines2RaisingBubbleWithNoYVelocity_296E1(); return;
    }

    private void ProjectilesRoutines2RaisingBubbleWithNoYVelocity_296E1()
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
        At_296EB(); return;
    }

    private void At_296EB()
    {
        R[0x202 + Y] = A;
        Back();
        return;
    }

    private void ProjectilesRoutines2MaceCausesLotsOfDamage_296F3()
    {
        A = R[0x12];
        A = (byte)(A >> 1);
        C = (A & 1) != 0;
        A = (byte)(A >> 1);
        A &= 0x03;
        Y = R[(byte)(0x66 + X)];
        Y--;
        if (Y != 0) goto L9700;
        A ^= 0x03;
    L9700:
        Y = A;
        A = Read(0x96EF + Y);
        Y = R[(byte)(0x97 + X)];
        _n = _z = Y;
        R[0x202 + Y] = A;
        Back();
        return;
    }

    private void EnemyInitRoutinesBubbleRockBagoBagoGenerator_2970A()
    {
        Y = 0x05;
    L970C:
        C = Y >= R[0x10];
        if (Y == R[0x10]) goto L971C;
        A = R[0x0B6 + Y];
        if (A == 0) goto L971C;
        A = R[0x0A1 + Y];
        C = A >= R[(byte)(0xA1 + X)];
        if (A == R[(byte)(0xA1 + X)]) goto L9720;
    L971C:
        Y--;
        _n = _z = Y;
        if (Y < 0x80) goto L970C;
        Back();
        return;
    L9720:
        A = Y;
        X = A;
        _n = _z = X;
        From(0x9724); At_7DD3D(); if (_to != 0x9724) return;
        X = R[0x10];
        _n = _z = X;
        Back();
        return;
    }

    private void EnemyRoutines1LizalfosRockTossing_29730()
    {
        From(0x9732); DetermineEnemyFacingDirectionRelativeToLink_7DC91(); if (_to != 0x9732) return;
        A = R[(byte)(0x81 + X)];
        _n = _z = A;
        if (A == 0) { At_2977C(); return; }
        Y = R[0x444 + X];
        _n = _z = Y;
        if (Y != 0) { At_29773(); return; }
        R[0x081 + X]++;
        C = A >= 0x02;
        _n = _z = (byte)(A - 0x02);
        if (A == 0x02) { At_29778(); return; }
        A = 0x10;
        _n = _z = A;
        R[0x444 + X] = A;
        From(0x974A); SpawnRockWithGravityWithXYVelocitySetTo0_29A11(); if (_to != 0x974A) return;
        if (C) { At_2977C(); return; }
        A = R[0x0F];
        if (A < 0x80) goto L9753;
        A ^= 0xFF;
    L9753:
        A = (byte)(A >> 1);
        C = (A & 1) != 0;
        A = (byte)(A >> 1);
        X = R[(byte)(0x66 + Y)];
        X--;
        if (X == 0) goto L975C;
        A ^= 0xFF;
    L975C:
        Add(R[0x70]);
        R[0x077 + Y] = A;
        A = R[0x29];
        C = (A & 1) != 0;
        A = (byte)(A >> 1);
        _n = _z = A;
        At_29764(); return;
    }

    private void At_29764()
    {
        A = (byte)(A >> 1);
        A = (byte)(A >> 1);
        A = (byte)(A >> 1);
        C = (A & 1) != 0;
        A = (byte)(A >> 1);
        X = A;
        A = Read(0x9728 + X);
        R[0x584 + Y] = A;
        X = R[0x10];
        _n = _z = X;
        if (X < 0x80) { At_2977C(); return; }
        At_29773(); return;
    }

    private void At_29773()
    {
        R[0x444 + X]--;
        _n = _z = R[0x444 + X];
        if (R[0x444 + X] < 0x80) { At_2977C(); return; }
        At_29778(); return;
    }

    private void At_29778()
    {
        A = 0x00;
        _n = _z = A;
        R[(byte)(0x81 + X)] = A;
        At_2977C(); return;
    }

    private void At_2977C()
    {
        From(0x977E); Display_7EF11(); if (_to != 0x977E) return;
        A = R[(byte)(0xAF + X)];
        A &= 0x03;
        _n = _z = A;
        From(0x9785);
        PullAddrFromTableFollowingThisJSRWithIndexOfAThe_7D385();
        return;
    }

    private void At_2978E()
    {
        A = R[0x504 + X];
        _n = _z = A;
        if (A != 0) { At_297B6(); return; }
        A = R[0x51B + X];
        C = (A & 1) != 0;
        A = (byte)(A >> 1);
        Add(0x40);
        Add(R[0x70]);
        Add(R[0x70]);
        Add(R[0x70]);
        Add(R[0x72C]);
        R[(byte)(0x4E + X)] = A;
        Push(A);
        A = R[0x72A];
        Add(0x00);
        R[(byte)(0x3C + X)] = A;
        A = Pull();
        A &= 0x1F;
        Add(0x24);
        _n = _z = A;
        At_297B1(); return;
    }

    private void At_297B1()
    {
        R[0x504 + X] = A;
        R[(byte)(0xAF + X)]++;
        _n = _z = R[(byte)(0xAF + X)];
        At_297B6(); return;
    }

    private void At_297B6()
    {
        Back();
        return;
    }

    private void At_297B7()
    {
        A = R[0x504 + X];
        if (A == 0) goto L97C5;
        A = R[(byte)(0x2A + X)];
        C = A >= 0x4C;
        _n = _z = (byte)(A - 0x4C);
        if (A < 0x4C) goto L97C4;
        R[(byte)(0x2A + X)]--;
        _n = _z = R[(byte)(0x2A + X)];
    L97C4:
        Back();
        return;
    L97C5:
        R[(byte)(0xAF + X)]++;
        _n = _z = R[(byte)(0xAF + X)];
        Back();
        return;
    }

    private void At_297C8()
    {
        A = R[(byte)(0x2A + X)];
        C = A >= 0x45;
        if (A < 0x45) goto L97D1;
        R[(byte)(0x2A + X)]--;
        _n = _z = R[(byte)(0x2A + X)];
        Back();
        return;
    L97D1:
        A = R[0x51B + X];
        C = (A & 1) != 0;
        A = (byte)(A >> 1);
        _n = _z = A;
        At_297D5(); return;
    }

    private void At_297D5()
    {
        A |= 0x40;
        _n = _z = A;
        At_297B1();
        return;
    }

    private void At_297DA()
    {
        A = R[0x504 + X];
        _n = _z = A;
        if (A == 0) { At_297D5(); return; }
        C = A >= 0x11;
        if (A < 0x11) goto L97F0;
        A = R[(byte)(0x81 + X)];
        _n = _z = A;
        if (A != 0) goto L97EF;
        R[0x081 + X]++;
        A = 0x10;
        _n = _z = A;
        R[0x444 + X] = A;
    L97EF:
        Back();
        return;
    L97F0:
        R[(byte)(0x2A + X)]++;
        _n = _z = R[(byte)(0x2A + X)];
        Back();
        return;
    }

    private void EnemyInitRoutinesLeever_297F3()
    {
        A = R[0x51B + X];
        R[0x504 + X] = A;
        A = R[(byte)(0x2A + X)];
        C = false;
        Add(0x1C);
        _n = _z = A;
        R[(byte)(0x81 + X)] = A;
        R[(byte)(0x2A + X)] = A;
        Back();
        return;
    }

    private void EnemyRoutines1Tektite_29805()
    {
        From(0x9807); EnemyStopsWhenHit_7DA02(); if (_to != 0x9807) return;
        From(0x980A); Display_7EF11(); if (_to != 0x980A) return;
        A = R[0x57E + X];
        if (A == 0) goto L9814;
        A &= 0x02;
        if (A == 0) goto L9820;
    L9814:
        R[(byte)(0xAF + X)]++;
        A = R[(byte)(0xAF + X)];
        if (A != 0x11) goto L9820;
        A = 0xF1;
        R[(byte)(0xAF + X)] = A;
    L9820:
        C = A >= 0xF8;
        _n = _z = (byte)(A - 0xF8);
        if (A != 0xF8) goto L9837;
        A = R[0x51B + X];
        C = (A & 1) != 0;
        A = (byte)(A >> 1);
        _n = _z = A;
        if (!C) goto L9837;
        A = R[(byte)(0xA8 + X)];
        A &= 0x04;
        _n = _z = A;
        if (A == 0) goto L9837;
        A = 0xC5;
        R[0x57E + X] = A;
        R[(byte)(0x2A + X)]--;
        _n = _z = R[(byte)(0x2A + X)];
    L9837:
        From(0x9839); At_29B42(); if (_to != 0x9839) return;
        A = R[(byte)(0xA8 + X)];
        A &= 0x03;
        _n = _z = A;
        if (A == 0) goto L9843;
        From(0x9842); ChangeEnemyFacingDirectionAndXVelocity_7E8EB(); if (_to != 0x9842) return;
    L9843:
        Y = R[(byte)(0x60 + X)];
        Y--;
        A = R[0x57E + X];
        _n = _z = A;
        if (A != 0) goto L9854;
        From(0x984D); DetermineEnemyFacingDirectionRelativeToLink_7DC91(); if (_to != 0x984D) return;
        A = R[(byte)(0xA8 + X)];
        A &= 0x04;
        if (A != 0) goto L985C;
    L9854:
        A = Read(0x9803 + Y);
        _n = _z = A;
        R[(byte)(0x71 + X)] = A;
        From(0x985B); SimpleHorizontalMovement_7DEB8(); if (_to != 0x985B) return;
    L985C:
        A = R[0x12];
        A &= 0x3F;
        if (A != 0) goto L987F;
        A = R[0x51B + X];
        A &= 0x01;
        _n = _z = A;
        if (A != 0) goto L987F;
        From(0x986B); SpawnNewProjectile_7DBCE(); if (_to != 0x986B) return;
        if (C) goto L987F;
        A = 0x06;
        R[0x087 + Y] = A;
        R[0x00] = Y;
        Y = R[(byte)(0x91 + X)];
        A = R[0x200 + Y];
        Y = R[0x00];
        R[0x030 + Y] = A;
    L987F:
        Y = 0x80;
        A = R[(byte)(0xAF + X)];
        Add(0x08);
        C = A >= 0x10;
        if (A < 0x10) goto L988B;
        Y = 0x89;
    L988B:
        Write(0x6E31, Y);
        Y = 0x01;
        X++;
        _n = _z = X;
        From(0x9893); At_7F27D(); if (_to != 0x9893) return;
        X = R[0x10];
        A = R[(byte)(0x1A + X)];
        C = A >= 0x02;
        _n = _z = (byte)(A - 0x02);
        if (A < 0x02) goto L989F;
        At_7DD3D();
        return;
    L989F:
        A = R[0xC9];
        A &= 0xFC;
        _n = _z = A;
        if (A == 0) goto L98AE;
        A = R[(byte)(0xA8 + X)];
        A &= 0x0F;
        _n = _z = A;
        R[(byte)(0xA8 + X)] = A;
        At_7DE6C();
        return;
    L98AE:
        From(0x98B0); At_7E48B(); if (_to != 0x98B0) return;
        From(0x98B3); SwordHitDetectionMaybeProbablyPartOfItAtLeast_7E677(); if (_to != 0x98B3) return;
        From(0x98B6); At_7E4D9(); if (_to != 0x98B6) return;
        LinkCollisionDetection_7D6C1();
        return;
    }

    private void EnemyRoutines1Girobokku_298BC()
    {
        From(0x98BE); LinkCollisionDetection_7D6C1(); if (_to != 0x98BE) return;
        A = R[0x504 + X];
        _n = _z = A;
        if (A == 0) goto L98C7;
        At_7DE40();
        return;
    L98C7:
        A = R[(byte)(0xAF + X)];
        A &= 0x20;
        if (A == 0) goto L98DE;
        A = R[(byte)(0xAF + X)];
        A = (byte)(A << 1);
        C = (A & 0x80) != 0;
        A = (byte)(A << 1);
        A = 0x00;
        _c = (A & 0x80) != 0;
        A = (byte)(A << 1 | (C ? 1 : 0));
        C = _c;
        Y = A;
        A = Read(0x98BA + Y);
        _n = _z = A;
        R[0x57E + X] = A;
        From(0x98DD); SimpleVerticalMovement_7DEC8(); if (_to != 0x98DD) return;
    L98DE:
        R[(byte)(0xAF + X)]++;
        A = R[(byte)(0xAF + X)];
        A &= 0x3F;
        _n = _z = A;
        if (A != 0) goto L98E9;
        From(0x98E8); DetermineEnemyFacingDirectionRelativeToLink_7DC91(); if (_to != 0x98E8) return;
    L98E9:
        Y = R[(byte)(0x60 + X)];
        A = Read(0x98B9 + Y);
        _n = _z = A;
        R[(byte)(0x71 + X)] = A;
        From(0x98F2); SimpleHorizontalMovement_7DEB8(); if (_to != 0x98F2) return;
        From(0x98F5); Display_7EF11(); if (_to != 0x98F5) return;
        A = 0x05;
        _n = _z = A;
        R[0x444 + X] = A;
        From(0x98FD); At_7E617(); if (_to != 0x98FD) return;
        From(0x9900); At_7DE40(); if (_to != 0x9900) return;
        A = R[0x51B + X];
        A &= 0x1F;
        _n = _z = A;
        if (A != 0) goto L990D;
        A = 0x3F;
        _n = _z = A;
        R[0x504 + X] = A;
    L990D:
        Back();
        return;
    }

    private void EnemyRoutines1Leever_29910()
    {
        From(0x9912); EnemyStopsWhenHit_7DA02(); if (_to != 0x9912) return;
        From(0x9915); At_7DE40(); if (_to != 0x9915) return;
        From(0x9918); LinkCollisionDetection_7D6C1(); if (_to != 0x9918) return;
        A = R[(byte)(0xAF + X)];
        A &= 0x03;
        _n = _z = A;
        From(0x991F);
        PullAddrFromTableFollowingThisJSRWithIndexOfAThe_7D385();
        return;
    }

    private void LeeverRoutinesLurking_29928()
    {
        A = R[0x504 + X];
        _n = _z = A;
        if (A != 0) goto L994F;
        A = 0x50;
        R[0x504 + X] = A;
        A = R[0x51B + X];
        Add(R[0x72C]);
        R[(byte)(0x4E + X)] = A;
        A = R[0x72A];
        Add(0x00);
        _n = _z = A;
        R[(byte)(0x3C + X)] = A;
        From(0x9943); DetermineEnemyFacingDirectionRelativeToLink_7DC91(); if (_to != 0x9943) return;
        A = Read(0x990E + Y);
        R[(byte)(0x71 + X)] = A;
        A = R[(byte)(0x81 + X)];
        R[(byte)(0x2A + X)] = A;
        R[(byte)(0xAF + X)]++;
        _n = _z = R[(byte)(0xAF + X)];
    L994F:
        Back();
        return;
    }

    private void LeeverRoutinesEmerging_29950()
    {
        A = R[0x504 + X];
        _n = _z = A;
        if (A == 0) { At_29960(); return; }
        C = A >= 0x1A;
        _n = _z = (byte)(A - 0x1A);
        if (A >= 0x1A) goto L995F;
        A &= 0x01;
        _n = _z = A;
        if (A != 0) goto L995F;
        R[(byte)(0x2A + X)]--;
        _n = _z = R[(byte)(0x2A + X)];
    L995F:
        Back();
        return;
    }

    private void At_29960()
    {
        R[(byte)(0xAF + X)]++;
        A = R[0x51B + X];
        C = (A & 1) != 0;
        A = (byte)(A >> 1);
        A |= 0x30;
        _n = _z = A;
        R[0x504 + X] = A;
        Back();
        return;
    }

    private void LeeverRoutinesMoving_2996C()
    {
        From(0x996E); SimpleHorizontalMovement_7DEB8(); if (_to != 0x996E) return;
        A = R[0x504 + X];
        _n = _z = A;
        if (A != 0) goto L997B;
        R[(byte)(0xAF + X)]++;
        A = 0x20;
        _n = _z = A;
        R[0x504 + X] = A;
    L997B:
        Back();
        return;
    }

    private void LeeverRoutinesRetreating_2997C()
    {
        A = R[0x504 + X];
        _n = _z = A;
        if (A == 0) { At_29960(); return; }
        C = (A & 1) != 0;
        A = (byte)(A >> 1);
        _n = _z = A;
        if (!C) goto L9986;
        R[(byte)(0x2A + X)]++;
        _n = _z = R[(byte)(0x2A + X)];
    L9986:
        Back();
        return;
    }

    private void EnemyRoutines1Boon_29989()
    {
        A = R[(byte)(0x2A + X)];
        C = A >= 0x70;
        if (A >= 0x70) goto L9998;
        A = R[0x12];
        A &= 0x1F;
        _n = _z = A;
        if (A != 0) goto L9998;
        From(0x9997); SpawnRockWithGravityWithXYVelocitySetTo0_29A11(); if (_to != 0x9997) return;
    L9998:
        Y = 0x01;
        A = R[(byte)(0x71 + X)];
        _n = _z = A;
        if (A < 0x80) goto L999F;
        Y++;
        _n = _z = Y;
    L999F:
        R[(byte)(0x60 + X)] = Y;
        From(0x99A3); EnemyStopsWhenHit_7DA02(); if (_to != 0x99A3) return;
        From(0x99A6); At_7DE40(); if (_to != 0x99A6) return;
        From(0x99A9); LinkCollisionDetection_7D6C1(); if (_to != 0x99A9) return;
        From(0x99AC); DetermineEnemyFacingDirectionRelativeToLink_7DC91(); if (_to != 0x99AC) return;
        A = R[(byte)(0xAF + X)];
        if (A != 0) goto L99D2;
        R[(byte)(0x81 + X)] = A;
        A = 0x30;
        R[(byte)(0x2A + X)] = A;
        A = 0x01;
        R[(byte)(0x1A + X)] = A;
        A = R[0x51B + X];
        Add(R[0x72C]);
        R[(byte)(0x4E + X)] = A;
        A = R[0x72A];
        Add(0x00);
        R[(byte)(0x3C + X)] = A;
        A = 0x20;
        R[0x504 + X] = A;
        R[(byte)(0xAF + X)]++;
        _n = _z = R[(byte)(0xAF + X)];
        Back();
        return;
    L99D2:
        A = R[0xC9];
        A &= 0xCC;
        if (A == 0) goto L99DA;
        R[(byte)(0xAF + X)]--;
    L99DA:
        A = R[0x504 + X];
        if (A != 0) goto L99EF;
        A = R[0x51B + X];
        Push(A);
        A &= 0x0F;
        A |= 0x08;
        R[0x504 + X] = A;
        A = Pull();
        A &= 0x03;
        R[(byte)(0x81 + X)] = A;
    L99EF:
        A = R[(byte)(0x81 + X)];
        _n = _z = A;
        From(0x99F3);
        PullAddrFromTableFollowingThisJSRWithIndexOfAThe_7D385();
        return;
    }

    private void At_299FC()
    {
        Y = R[(byte)(0x81 + X)];
        A = Read(0x9987 + Y);
        _n = _z = A;
        R[0x57E + X] = A;
        At_29A04(); return;
    }

    private void At_29A04()
    {
        SimpleVerticalMovement_7DEC8();
        return;
    }

    private void At_29A07()
    {
        Y = R[(byte)(0x81 + X)];
        A = Read(0x9985 + Y);
        _n = _z = A;
        R[(byte)(0x71 + X)] = A;
        SimpleHorizontalMovement_7DEB8();
        return;
    }

    private void SpawnRockWithGravityWithXYVelocitySetTo0_29A11()
    {
        From(0x9A13); SpawnNewProjectile_7DBCE(); if (_to != 0x9A13) return;
        if (C) goto L9A23;
        A = 0x08;
        R[0x087 + Y] = A;
        A = 0x00;
        _n = _z = A;
        R[0x584 + Y] = A;
        R[0x077 + Y] = A;
    L9A23:
        Back();
        return;
    }

    private void EnemyRoutines1Zora_29A2A()
    {
        A = R[0x12];
        A &= 0x3F;
        _n = _z = A;
        if (A != 0) goto L9A3A;
        A = R[0x51B + X];
        C = (A & 1) != 0;
        A = (byte)(A >> 1);
        _n = _z = A;
        if (!C) goto L9A3A;
        A = 0x0A;
        _n = _z = A;
        R[(byte)(0x81 + X)] = A;
    L9A3A:
        From(0x9A3C); At_29B42(); if (_to != 0x9A3C) return;
        A = 0x80;
        Y = R[0x504 + X];
        _n = _z = Y;
        if (Y != 0) { At_29A46(); return; }
        A = 0x89;
        _n = _z = A;
        At_29A46(); return;
    }

    private void At_29A46()
    {
        Write(0x6E35, A);
        From(0x9A4B); At_7DE40(); if (_to != 0x9A4B) return;
        From(0x9A4E); LinkCollisionDetection_7D6C1(); if (_to != 0x9A4E) return;
        From(0x9A51); At_29B24(); if (_to != 0x9A51) return;
        A = R[0x12];
        A &= 0x3F;
        _n = _z = A;
        if (A != 0) goto L9A5B;
        From(0x9A5A); DetermineEnemyFacingDirectionRelativeToLink_7DC91(); if (_to != 0x9A5A) return;
    L9A5B:
        A = 0x00;
        R[(byte)(0x71 + X)] = A;
        A = R[0x504 + X];
        if (A != 0) goto L9A70;
        A = R[0x12];
        _n = _z = A;
        if (A != 0) goto L9A6D;
        A = 0x50;
        _n = _z = A;
        R[0x504 + X] = A;
    L9A6D:
        From(0x9A6F); At_29B09(); if (_to != 0x9A6F) return;
    L9A70:
        A = R[(byte)(0x81 + X)];
        _n = _z = A;
        if (A == 0) goto L9AAD;
        R[(byte)(0x81 + X)]--;
        _n = _z = R[(byte)(0x81 + X)];
        if (R[(byte)(0x81 + X)] != 0) goto L9AAD;
        From(0x9A7A); SpawnNewProjectile_7DBCE(); if (_to != 0x9A7A) return;
        if (C) goto L9AAD;
        A = 0x06;
        R[0x087 + Y] = A;
        A = R[0x030 + Y];
        Add(0x04);
        R[0x030 + Y] = A;
        A = R[0x504 + X];
        if (A != 0) goto L9A99;
        A = R[0x030 + Y];
        C = false;
        Add(0x0C);
        _n = _z = A;
        R[0x030 + Y] = A;
        Back();
        return;
    L9A99:
        X = R[(byte)(0x66 + Y)];
        A = R[0x054 + Y];
        Add(Read(0x9A25 + X));
        R[0x054 + Y] = A;
        A = R[0x042 + Y];
        Add(Read(0x9A27 + X));
        _n = _z = A;
        R[0x042 + Y] = A;
    L9AAD:
        Back();
        return;
    }

    private void EnemyRoutines1AruLowder_29AAE()
    {
        From(0x9AB0); At_29B42(); if (_to != 0x9AB0) return;
        A = R[(byte)(0x81 + X)];
        _n = _z = A;
        if (A != 0) goto L9AC3;
        From(0x9AB7); Display_7EF11(); if (_to != 0x9AB7) return;
        A = 0x03;
        _n = _z = A;
        R[0x444 + X] = A;
        From(0x9ABF); At_7E617(); if (_to != 0x9ABF) return;
        goto L9AC5;
    L9AC3:
        R[(byte)(0x81 + X)]--;
        _n = _z = R[(byte)(0x81 + X)];
    L9AC5:
        From(0x9AC7); At_7DE40(); if (_to != 0x9AC7) return;
        From(0x9ACA); LinkCollisionDetection_7D6C1(); if (_to != 0x9ACA) return;
        From(0x9ACD); At_29B24(); if (_to != 0x9ACD) return;
        A = R[0x12];
        A &= 0x3F;
        _n = _z = A;
        if (A != 0) goto L9AD7;
        From(0x9AD6); DetermineEnemyFacingDirectionRelativeToLink_7DC91(); if (_to != 0x9AD6) return;
    L9AD7:
        A = R[0x51B + X];
        A ^= 0xFF;
        A &= 0xFC;
        if (A != 0) goto L9AE4;
        A = 0x20;
        R[(byte)(0x81 + X)] = A;
    L9AE4:
        A = R[0x51C + X];
        A &= 0x3F;
        if (A != 0) goto L9AF0;
        A = 0x10;
        R[0x504 + X] = A;
    L9AF0:
        A = 0x00;
        _n = _z = A;
        R[(byte)(0x71 + X)] = A;
        From(0x9AF6); At_29B09(); if (_to != 0x9AF6) return;
        A = R[0x504 + X];
        C = A >= 0x08;
        _n = _z = (byte)(A - 0x08);
        if (A != 0x08) goto L9B08;
        From(0x9B00); SpawnNewProjectile_7DBCE(); if (_to != 0x9B00) return;
        if (C) goto L9B08;
        A = 0x04;
        _n = _z = A;
        R[0x087 + Y] = A;
    L9B08:
        Back();
        return;
    }

    private void At_29B09()
    {
        R[(byte)(0xAF + X)]++;
        Y = R[(byte)(0x60 + X)];
        A = R[(byte)(0xAF + X)];
        A &= 0xC0;
        if (A != 0) goto L9B18;
        A = Read(0x9A23 + Y);
        _n = _z = A;
        if (A != 0) goto L9B21;
    L9B18:
        C = (A & 0x80) != 0;
        A = (byte)(A << 1);
        _n = _z = A;
        if (A != 0) { At_29B23(); return; }
        A = Read(0x9A23 + Y);
        C = (A & 0x80) != 0;
        A = (byte)(A << 1);
        A ^= 0xFF;
        _n = _z = A;
    L9B21:
        R[(byte)(0x71 + X)] = A;
        At_29B23(); return;
    }

    private void At_29B23()
    {
        Back();
        return;
    }

    private void At_29B24()
    {
        A = R[0x43E + X];
        _n = _z = A;
        if (A == 0) { At_29B39(); return; }
        R[0x43E + X]--;
        _n = _z = R[0x43E + X];
        if (R[0x43E + X] < 0x80) goto L9B34;
        R[0x43E + X]++;
        R[0x43E + X]++;
        _n = _z = R[0x43E + X];
    L9B34:
        R[(byte)(0x71 + X)] = A;
        From(0x9B38); At_7EA32(); if (_to != 0x9B38) return;
        At_29B39(); return;
    }

    private void At_29B39()
    {
        A = R[(byte)(0xA8 + X)];
        A &= 0x03;
        _n = _z = A;
        if (A != 0) { At_29B23(); return; }
        SimpleHorizontalMovement_7DEB8();
        return;
    }

    private void At_29B42()
    {
        From(0x9B44); At_7EA32(); if (_to != 0x9B44) return;
        A = R[0x57E + X];
        _n = _z = A;
        if (A >= 0x80) goto L9B53;
        A = R[(byte)(0xA8 + X)];
        A &= 0x04;
        _n = _z = A;
        if (A == 0) goto L9B53;
        FloorYPosition_7DAC1();
        return;
    L9B53:
        Gravity_7DEBE();
        return;
    }

    private void EnemyRoutines1LizalfosOrange_29B56()
    {
        From(0x9B58); Display_7EF11(); if (_to != 0x9B58) return;
        A = R[(byte)(0x81 + X)];
        _n = _z = A;
        if (A == 0) goto L9B7E;
        C = A >= 0x02;
        _n = _z = (byte)(A - 0x02);
        if (A == 0x02) goto L9B65;
        C = A >= 0x05;
        _n = _z = (byte)(A - 0x05);
        if (A != 0x05) goto L9B68;
    L9B65:
        From(0x9B67); At_7E563(); if (_to != 0x9B67) return;
    L9B68:
        A = R[0x504 + X];
        _n = _z = A;
        if (A != 0) goto L9B7E;
        R[(byte)(0x81 + X)]++;
        A = R[(byte)(0x81 + X)];
        C = A >= 0x04;
        if (A == 0x04) goto L9B81;
        C = A >= 0x07;
        if (A >= 0x07) goto L9B81;
        A = 0x0C;
        _n = _z = A;
        R[0x504 + X] = A;
    L9B7E:
        goto L9B85;
    L9B81:
        A = 0x00;
        _n = _z = A;
        R[(byte)(0x81 + X)] = A;
    L9B85:
        At_29B96();
        return;
    }

    private void EnemyRoutines1LizalfosRedBlue_29B90()
    {
        From(0x9B92); Display_7EF11(); if (_to != 0x9B92) return;
        From(0x9B95); At_29CBE(); if (_to != 0x9B95) return;
        At_29B96(); return;
    }

    private void At_29B96()
    {
        Y = R[(byte)(0xA1 + X)];
        A = Read(0x9B73 + Y);
        R[0x5E4] = A;
        C = (A & 0x80) != 0;
        A = (byte)(A << 1);
        R[0x5E5] = A;
        A = R[0xF5];
        A &= 0x40;
        _n = _z = A;
        if (A == 0) goto L9BB4;
        A = R[0x51B + X];
        A &= 0x03;
        _n = _z = A;
        if (A == 0) goto L9BB4;
        A = R[0x17];
        _n = _z = A;
        R[0x444 + X] = A;
    L9BB4:
        From(0x9BB6); At_7E617(); if (_to != 0x9BB6) return;
        From(0x9BB9); At_7EA32(); if (_to != 0x9BB9) return;
        Y = 0x01;
        X++;
        _n = _z = X;
        From(0x9BBF); At_7F27D(); if (_to != 0x9BBF) return;
        X = R[0x10];
        A = R[(byte)(0x1A + X)];
        C = A >= 0x02;
        _n = _z = (byte)(A - 0x02);
        if (A < 0x02) { At_29BCB(); return; }
        At_7DD3D();
        return;
    }

    private void At_29BCB()
    {
        A = R[0xC9];
        A &= 0xFC;
        _n = _z = A;
        if (A == 0) goto L9BDD;
        A = R[(byte)(0xA8 + X)];
        A &= 0x0F;
        _n = _z = A;
        R[(byte)(0xA8 + X)] = A;
        From(0x9BD9); At_7DE6C(); if (_to != 0x9BD9) return;
        goto L9BE6;
    L9BDD:
        From(0x9BDF); At_7E48B(); if (_to != 0x9BDF) return;
        From(0x9BE2); SwordHitDetectionMaybeProbablyPartOfItAtLeast_7E677(); if (_to != 0x9BE2) return;
        From(0x9BE5); At_7E4D9(); if (_to != 0x9BE5) return;
    L9BE6:
        From(0x9BE8); LinkCollisionDetection_7D6C1(); if (_to != 0x9BE8) return;
        From(0x9BEB); Gravity_7DEBE(); if (_to != 0x9BEB) return;
        A = R[(byte)(0xA8 + X)];
        A &= 0x04;
        _n = _z = A;
        if (A == 0) goto L9BF5;
        From(0x9BF4); FloorYPosition_7DAC1(); if (_to != 0x9BF4) return;
    L9BF5:
        From(0x9BF7); At_29D13(); if (_to != 0x9BF7) return;
        From(0x9BFA); DetermineEnemyFacingDirectionRelativeToLink_7DC91(); if (_to != 0x9BFA) return;
        A = R[0x0F];
        C = false;
        Add(R[0x5E4]);
        C = A >= R[0x5E5];
        _n = _z = (byte)(A - R[0x5E5]);
        if (A < R[0x5E5]) { At_29C1C(); return; }
        A = R[0x0F];
        C = false;
        Add(0x50);
        C = A >= 0xA0;
        _n = _z = (byte)(A - 0xA0);
        if (A >= 0xA0) goto L9C15;
        From(0x9C11); At_29C1C(); if (_to != 0x9C11) return;
        From(0x9C14); DetermineEnemyFacingDirectionRelativeToLink_7DC91(); if (_to != 0x9C14) return;
    L9C15:
        A = Read(0x9B8B + Y);
        C = (A & 0x80) != 0;
        A = (byte)(A << 1);
        _n = _z = A;
        R[(byte)(0x71 + X)] = A;
        Back();
        return;
    }

    private void At_29C1C()
    {
        A = R[(byte)(0x81 + X)];
        if (A != 0) goto L9C66;
        A = R[0x479];
        if (A == 0) goto L9C34;
        Y = 0x01;
        A = R[0x29];
        Add(0x0A);
        C = A >= R[(byte)(0x2A + X)];
        if (A < R[(byte)(0x2A + X)]) goto L9C30;
        Y--;
    L9C30:
        A = Y;
        R[0x444 + X] = A;
    L9C34:
        R[(byte)(0xAF + X)]++;
        Y = R[(byte)(0xA1 + X)];
        A = Read(0x9B6E + Y);
        A &= R[(byte)(0xAF + X)];
        if (A != 0) goto L9C66;
        A = R[0x51B + X];
        A &= 0x03;
        if (A != 0) goto L9C4A;
        A = 0xC0;
        R[(byte)(0xAF + X)] = A;
    L9C4A:
        Y = 0x01;
        A = R[(byte)(0xA1 + X)];
        C = A >= 0x1B;
        if (A != 0x1B) goto L9C5F;
        A = R[0x51B + X];
        C = (A & 1) != 0;
        A = (byte)(A >> 1);
        if (C) goto L9C5C;
        A = R[0x17];
        if (A != 0) goto L9C5F;
    L9C5C:
        Y++;
        Y++;
        Y++;
    L9C5F:
        R[(byte)(0x81 + X)] = Y;
        A = 0x18;
        R[0x504 + X] = A;
    L9C66:
        A = 0x00;
        R[(byte)(0x71 + X)] = A;
        A = R[0xA7];
        A &= 0x03;
        _n = _z = A;
        if (A != 0) goto L9C89;
        A = R[0x742];
        if (A == 0) goto L9C79;
        A = R[0x70];
        if (A != 0) goto L9C84;
    L9C79:
        Y = 0x04;
        A = R[0x12];
        A &= 0x40;
        if (A != 0) goto L9C83;
        Y = 0xFC;
    L9C83:
        A = Y;
    L9C84:
        R[(byte)(0x71 + X)] = A;
        C = (A & 0x80) != 0;
        A = (byte)(A << 1);
        _c = (R[(byte)(0x71 + X)] & 1) != 0;
        R[(byte)(0x71 + X)] = (byte)(R[(byte)(0x71 + X)] >> 1 | (C ? 0x80 : 0));
        C = _c;
        _n = _z = R[(byte)(0x71 + X)];
    L9C89:
        Back();
        return;
    }

    private void At_29CBE()
    {
        A = R[(byte)(0x81 + X)];
        _n = _z = A;
        if (A == 0) goto L9D07;
        A = R[0x504 + X];
        _n = _z = A;
        if (A != 0) goto L9D07;
        R[(byte)(0x81 + X)]++;
        A = R[(byte)(0x81 + X)];
        C = A >= 0x04;
        if (A == 0x04) goto L9D08;
        C = A >= 0x02;
        _n = _z = (byte)(A - 0x02);
        if (A != 0x02) goto L9D02;
        From(0x9CD5); Display_7EF11(); if (_to != 0x9CD5) return;
        From(0x9CD8); At_7E558(); if (_to != 0x9CD8) return;
        A = R[(byte)(0xA1 + X)];
        C = A >= 0x1C;
        _n = _z = (byte)(A - 0x1C);
        if (A != 0x1C) goto L9D02;
        From(0x9CE1); SpawnNewProjectile_7DBCE(); if (_to != 0x9CE1) return;
        if (C) goto L9D02;
        X = R[(byte)(0x66 + Y)];
        A = R[0x054 + Y];
        Add(Read(0x9CB9 + X));
        R[0x054 + Y] = A;
        A = R[0x042 + Y];
        Add(Read(0x9CBB + X));
        R[0x042 + Y] = A;
        A = 0x07;
        R[0x087 + Y] = A;
        X = R[0x10];
        goto L9D08;
    L9D02:
        A = 0x05;
        _n = _z = A;
        R[0x504 + X] = A;
    L9D07:
        Back();
        return;
    L9D08:
        A = 0x00;
        _n = _z = A;
        R[(byte)(0x81 + X)] = A;
        Back();
        return;
    }

    private void At_29D13()
    {
        A = R[0x43E + X];
        _n = _z = A;
        if (A == 0) goto L9D27;
        R[0x43E + X]--;
        if (R[0x43E + X] < 0x80) goto L9D23;
        R[0x43E + X]++;
        R[0x43E + X]++;
    L9D23:
        R[(byte)(0x71 + X)] = A;
        A = Pull();
        A = Pull();
        _n = _z = A;
    L9D27:
        At_29B39();
        return;
    }

    private void EnemyRoutines2LizalfosRockTossing_29D32()
    {
        A = R[0x03];
        A |= 0x20;
        R[0x03] = A;
        X = 0x2C;
        _n = _z = X;
        From(0x9D3C); At_7F0D7(); if (_to != 0x9D3C) return;
        A = R[0xC9];
        if (A != 0) goto L9DA9;
        A = R[(byte)(0x81 + X)];
        if (A == 0) goto L9DA9;
        X = A;
        A = 0x23;
        R[0x201 + Y] = A;
        A = R[0x00];
        AddOnly(Read(0x9D2D + X));
        R[0x200 + Y] = A;
        A = R[0x1FA + Y];
        if (X != 0x02) goto L9D5C;
        A ^= 0xC0;
    L9D5C:
        R[0x202 + Y] = A;
        R[0x206 + Y] = A;
        A = R[0x02];
        A = (byte)(A >> 1);
        if (A != 0) goto L9D69;
        X++;
        X++;
    L9D69:
        R[0x0E] = X;
        R[0x0F] = Y;
        A = Read(0x9D29 + X);
        if (X == 0x01) goto L9D78;
        if (X != 0x03) goto L9D81;
    L9D78:
        X = R[0x10];
        Y = R[0x444 + X];
        if (Y >= 0x07) goto L9D82;
    L9D81:
        A = (byte)(A << 1);
    L9D82:
        C = false;
        Add(R[0x01]);
        Y = R[0x0F];
        R[0x203 + Y] = A;
        A = R[0x0E];
        A &= 0x01;
        if (A == 0) goto L9DA9;
        X = R[0x02];
        A = R[0x203 + Y];
        C = false;
        Add(Read(0x9D2F + X));
        R[0x207 + Y] = A;
        A = 0xAE;
        R[0x205 + Y] = A;
        A = R[0x200 + Y];
        Sub(0x03);
        R[0x204 + Y] = A;
    L9DA9:
        X = R[0x10];
        _n = _z = X;
        Back();
        return;
    }

    private void EnemyRoutines2Tektite_29DAC()
    {
        X = 0x00;
        A = Read(0x6E31);
        C = A >= 0x89;
        _n = _z = (byte)(A - 0x89);
        if (A != 0x89) goto L9DB7;
        X = 0x04;
        _n = _z = X;
    L9DB7:
        From(0x9DB9); At_7F1F4(); if (_to != 0x9DB9) return;
        From(0x9DBC); At_7F0D7(); if (_to != 0x9DBC) return;
        A = R[(byte)(0xAF + X)];
        if (A < 0x80) goto L9DC3;
        A ^= 0xFF;
    L9DC3:
        R[0x00] = A;
        A = R[0x1F0 + Y];
        C = A >= 0xF0;
        if (A >= 0xF0) goto L9DD1;
        Add(R[0x00]);
        R[0x1F0 + Y] = A;
    L9DD1:
        A = R[0x1F4 + Y];
        C = A >= 0xF0;
        _n = _z = (byte)(A - 0xF0);
        if (A >= 0xF0) goto L9DDD;
        Add(R[0x00]);
        _n = _z = A;
        R[0x1F4 + Y] = A;
    L9DDD:
        Back();
        return;
    }

    private void EnemyRoutines2Girobokku_29DDE()
    {
        A = R[0x504 + X];
        X = 0x0A;
        C = (A & 0x80) != 0;
        A = (byte)(A << 1);
        _n = _z = A;
        if (A == 0) goto L9DE8;
        X = 0x08;
        _n = _z = X;
    L9DE8:
        At_7F0D7();
        return;
    }

    private void EnemyRoutines2Leever_29DEB()
    {
        X = 0x02;
        R[0x02] = X;
        A = 0x23;
        R[0x03] = A;
        A = 0x0C;
        _n = _z = A;
        From(0x9DF7); At_7F0CC(); if (_to != 0x9DF7) return;
        A = R[0x1FE + Y];
        A |= 0x40;
        _n = _z = A;
        R[0x1FE + Y] = A;
        Back();
        return;
    }

    private void EnemyRoutines2Boon_29E01()
    {
        X = 0x10;
        A = R[0x12];
        C = (A & 1) != 0;
        A = (byte)(A >> 1);
        _n = _z = A;
        if (!C) goto L9E0A;
        X++;
        X++;
        _n = _z = X;
    L9E0A:
        At_7F0D7();
        return;
    }

    private void EnemyRoutines2Zora_29E13()
    {
        A = R[0x03];
        A |= R[0x753];
        R[0x03] = A;
        A = R[0x504 + X];
        if (A != 0) goto L9E7C;
        A = R[0x00];
        C = false;
        Add(0x10);
        R[0x00] = A;
        A = R[(byte)(0x71 + X)];
        X = 0x14;
        C = A >= 0x00;
        _n = _z = (byte)(A - 0x00);
        if (A == 0x00) goto L9E3F;
        if (_n < 0x80) goto L9E32;
        A ^= 0xFF;
    L9E32:
        C = A >= 0x09;
        A = 0x04;
        if (C) goto L9E39;
        C = (A & 0x80) != 0;
        A = (byte)(A << 1);
    L9E39:
        A &= R[0x12];
        _n = _z = A;
        if (A != 0) goto L9E3F;
        X = 0x16;
        _n = _z = X;
    L9E3F:
        From(0x9E41); At_7F0D7(); if (_to != 0x9E41) return;
        X = R[0x02];
        A = R[0xC9];
        A &= Read(0x9E10 + X);
        if (A != 0) goto L9E79;
        A = R[0x00];
        C = true;
        SubOnly(0x10);
        R[0x200 + Y] = A;
        A = R[0x1FE + Y];
        R[0x202 + Y] = A;
        A = 0xDC;
        R[0x201 + Y] = A;
        A = R[0x01];
        C = false;
        Add(Read(0x9E0C + X));
        R[0x203 + Y] = A;
        X = R[0x10];
        A = R[(byte)(0x81 + X)];
        if (A == 0) goto L9E79;
        X = R[0x02];
        A = R[0x203 + Y];
        C = false;
        Add(Read(0x9E0E + X));
        R[0x203 + Y] = A;
    L9E79:
        X = R[0x10];
        _n = _z = X;
        Back();
        return;
    L9E7C:
        X = 0x18;
        _n = _z = X;
        From(0x9E80); At_7F1F4(); if (_to != 0x9E80) return;
        At_7F0D7();
        return;
    }

    private void EnemyRoutines2AruLowder_29E84()
    {
        A = R[0x504 + X];
        X = 0x20;
        C = (A & 0x80) != 0;
        A = (byte)(A << 1);
        _n = _z = A;
        if (A == 0) goto L9E8E;
        X = 0x22;
        _n = _z = X;
    L9E8E:
        From(0x9E90); At_7F0D7(); if (_to != 0x9E90) return;
        A = R[(byte)(0x71 + X)];
        X = 0x1C;
        C = (A & 0x80) != 0;
        A = (byte)(A << 1);
        _n = _z = A;
        if (A == 0) goto L9EA0;
        A = R[0x12];
        A &= 0x04;
        _n = _z = A;
        if (A != 0) goto L9EA0;
        X = 0x1E;
        _n = _z = X;
    L9EA0:
        From(0x9EA2); At_7F0D7(); if (_to != 0x9EA2) return;
        X = R[0x02];
        A = R[0xC9];
        A &= Read(0x9E10 + X);
        if (A != 0) goto L9ED2;
        A = R[0x00];
        C = true;
        SubOnly(0x10);
        R[0x200 + Y] = A;
        A = R[0x1FE + Y];
        R[0x202 + Y] = A;
        A = R[0x01];
        C = false;
        Add(Read(0x9E0C + X));
        R[0x203 + Y] = A;
        X = R[0x10];
        A = R[(byte)(0x81 + X)];
        X = 0xEE;
        C = (A & 0x80) != 0;
        A = (byte)(A << 1);
        if (A == 0) goto L9ECE;
        X = 0xFA;
    L9ECE:
        A = X;
        R[0x201 + Y] = A;
    L9ED2:
        X = R[0x10];
        _n = _z = X;
        Back();
        return;
    }

    private void EnemyRoutines2LizalfosRedOrangeBlue_29EE1()
    {
        A = R[(byte)(0xA8 + X)];
        R[0xD9] = A;
        A = R[(byte)(0x71 + X)];
        Push(A);
        A = R[0x444 + X];
        X = 0x24;
        C = (A & 0x80) != 0;
        A = (byte)(A << 1);
        if (A != 0) goto L9EF2;
        X = 0x2C;
    L9EF2:
        A = Pull();
        _n = _z = A;
        if (A == 0) goto L9F05;
        A = R[0xD9];
        A &= 0x04;
        _n = _z = A;
        if (A == 0) goto L9F05;
        A = R[0x12];
        A &= 0x08;
        _n = _z = A;
        if (A != 0) goto L9F05;
        X++;
        X++;
        X++;
        X++;
        _n = _z = X;
    L9F05:
        From(0x9F07); At_7F1F4(); if (_to != 0x9F07) return;
        From(0x9F0A); At_7F0D7(); if (_to != 0x9F0A) return;
        A = R[0xC9];
        A &= 0xFC;
        _n = _z = A;
        if (A != 0) goto L9F84;
        A = R[(byte)(0xA1 + X)];
        R[0xD9] = A;
        A = R[(byte)(0x2A + X)];
        R[0x00] = A;
        A = R[(byte)(0x81 + X)];
        _n = _z = A;
        if (A == 0) goto L9F84;
        X = A;
        C = X >= 0x04;
        if (X < 0x04) goto L9F2B;
        X--;
        X--;
        X--;
        A = R[0x00];
        AddOnly(0x08);
        R[0x00] = A;
    L9F2B:
        R[0x0F] = X;
        A = R[0x02];
        C = (A & 1) != 0;
        A = (byte)(A >> 1);
        if (!C) goto L9F35;
        X++;
        X++;
        X++;
    L9F35:
        A = Read(0x9ED4 + X);
        R[0x07] = Y;
        X = R[0x10];
        Y = R[(byte)(0xA1 + X)];
        if (Y == 0x1A) goto L9F4D;
        Y = R[0x504 + X];
        if (Y < 0x03) goto L9F4E;
        if (Y >= 0x09) goto L9F4E;
    L9F4D:
        A = (byte)(A << 1);
    L9F4E:
        C = false;
        Add(R[0x01]);
        R[0x01] = A;
        Y = R[0x07];
        X = R[0x0F];
        A = R[0xD9];
        C = A >= 0x1B;
        if (A == 0x1B) goto L9F7A;
        C = X >= 0x03;
        if (X != 0x03) goto L9F67;
        A = R[0x00];
        Add(0x0D);
        R[0x00] = A;
    L9F67:
        C = X >= 0x02;
        if (X != 0x02) goto L9F7D;
        A = R[0x02];
        A ^= 0x03;
        R[0x02] = A;
        A = R[0x03];
        A |= 0x80;
        R[0x03] = A;
        goto L9F7D;
    L9F7A:
        X++;
        X++;
        X++;
    L9F7D:
        A = Read(0x9EDA + X);
        X = A;
        _n = _z = X;
        At_7F0D7();
        return;
    L9F84:
        Back();
        return;
    }

    private bool GoIn2(int at)
    {
        switch (at)
        {
            case 0x80EE: At_280EE(); return true;
            case 0x812F: At_2812F(); return true;
            case 0x81A3: BuildAPointerWith81_281A3(); return true;
            case 0x81B1: At_281B1(); return true;
            case 0x81F3: ObjectsConstructionObject2highXwide_281F3(); return true;
            case 0x8201: ObjectsConstructionObject1highXwide_28201(); return true;
            case 0x8204: At_28204(); return true;
            case 0x8207: At_28207(); return true;
            case 0x8217: ObjectsConstructionObjectXhigh1wideSingleTileTyp_28217(); return true;
            case 0x821D: ObjectsConstructionObjectXhigh1wide_2821D(); return true;
            case 0x8234: At_28234(); return true;
            case 0x8247: At_28247(); return true;
            case 0x8265: ObjectsConstructionObjectCactus_28265(); return true;
            case 0x828A: ObjectsConstructionObjectLavaPit_2828A(); return true;
            case 0x82BA: ObjectsConstructionObjectElevator_282BA(); return true;
            case 0x82C1: SmallObjectsConstructionLockedDoorYpos8_282C1(); return true;
            case 0x82C8: SmallObjectsConstructionTreeStump_282C8(); return true;
            case 0x82D5: ObjectsConstructionObjectCactusWithStem_282D5(); return true;
            case 0x82EE: SmallObjectsConstructionCross_282EE(); return true;
            case 0x82F2: SmallObjectsConstructionSlantedCross_282F2(); return true;
            case 0x82F9: SmallObjectsConstructionGravestone_282F9(); return true;
            case 0x82FB: At_282FB(); return true;
            case 0x8303: At_28303(); return true;
            case 0x8313: SmallObjectsConstructionDolmen_28313(); return true;
            case 0x8331: SmallObjectsConstructionPitExtendingToGround_28331(); return true;
            case 0x8340: SmallObjectsConstructionZelda_28340(); return true;
            case 0x8352: SmallObjectsConstructionLongCloud_28352(); return true;
            case 0x8358: SmallObjectsConstructionShortCloud_28358(); return true;
            case 0x835A: At_2835A(); return true;
            case 0x8368: CheckForHiddenPalaceSpot_28368(); return true;
            case 0x83A1: At_283A1(); return true;
            case 0x83CF: At_283CF(); return true;
            case 0x850C: At_2850C(); return true;
            case 0x879B: TransformCompletedPalacesIntoStone_2879B(); return true;
            case 0x938F: UsedForPalisadePass_2938F(); return true;
            case 0x93BA: At_293BA(); return true;
            case 0x95AD: RTS_295AD(); return true;
            case 0x9610: EnemyInitRoutinesRedJar_29610(); return true;
            case 0x961B: EnemyInitRoutinesRedBlueDeeler_2961B(); return true;
            case 0x9627: ProjectilesRoutinesFlame_29627(); return true;
            case 0x962F: ProjectilesRoutinesEnergyBallBlueAndMaceAndLinkD_2962F(); return true;
            case 0x9637: ProjectilesRoutinesRaisingBubbleWithNoYVelocity_29637(); return true;
            case 0x964A: ProjectilesRoutinesRockMovesHorizontally_2964A(); return true;
            case 0x965B: ProjectilesRoutinesRockWithGravity_2965B(); return true;
            case 0x9662: At_29662(); return true;
            case 0x9665: At_29665(); return true;
            case 0x9670: At_29670(); return true;
            case 0x967E: At_2967E(); return true;
            case 0x968D: At_2968D(); return true;
            case 0x96B3: ProjectilesRoutines2EnergyBallTektite_296B3(); return true;
            case 0x96BA: ProjectilesRoutines2EnergyBallBlueNotFlashingCau_296BA(); return true;
            case 0x96BF: ProjectilesRoutines2LinkDoll_296BF(); return true;
            case 0x96D3: ProjectilesRoutines2RockHoriFlameRockGravity_296D3(); return true;
            case 0x96E1: ProjectilesRoutines2RaisingBubbleWithNoYVelocity_296E1(); return true;
            case 0x96EB: At_296EB(); return true;
            case 0x96F3: ProjectilesRoutines2MaceCausesLotsOfDamage_296F3(); return true;
            case 0x970A: EnemyInitRoutinesBubbleRockBagoBagoGenerator_2970A(); return true;
            case 0x9730: EnemyRoutines1LizalfosRockTossing_29730(); return true;
            case 0x9764: At_29764(); return true;
            case 0x9773: At_29773(); return true;
            case 0x9778: At_29778(); return true;
            case 0x977C: At_2977C(); return true;
            case 0x978E: At_2978E(); return true;
            case 0x97B1: At_297B1(); return true;
            case 0x97B6: At_297B6(); return true;
            case 0x97B7: At_297B7(); return true;
            case 0x97C8: At_297C8(); return true;
            case 0x97D5: At_297D5(); return true;
            case 0x97DA: At_297DA(); return true;
            case 0x97F3: EnemyInitRoutinesLeever_297F3(); return true;
            case 0x9805: EnemyRoutines1Tektite_29805(); return true;
            case 0x98BC: EnemyRoutines1Girobokku_298BC(); return true;
            case 0x9910: EnemyRoutines1Leever_29910(); return true;
            case 0x9928: LeeverRoutinesLurking_29928(); return true;
            case 0x9950: LeeverRoutinesEmerging_29950(); return true;
            case 0x9960: At_29960(); return true;
            case 0x996C: LeeverRoutinesMoving_2996C(); return true;
            case 0x997C: LeeverRoutinesRetreating_2997C(); return true;
            case 0x9989: EnemyRoutines1Boon_29989(); return true;
            case 0x99FC: At_299FC(); return true;
            case 0x9A04: At_29A04(); return true;
            case 0x9A07: At_29A07(); return true;
            case 0x9A11: SpawnRockWithGravityWithXYVelocitySetTo0_29A11(); return true;
            case 0x9A2A: EnemyRoutines1Zora_29A2A(); return true;
            case 0x9A46: At_29A46(); return true;
            case 0x9AAE: EnemyRoutines1AruLowder_29AAE(); return true;
            case 0x9B09: At_29B09(); return true;
            case 0x9B23: At_29B23(); return true;
            case 0x9B24: At_29B24(); return true;
            case 0x9B39: At_29B39(); return true;
            case 0x9B42: At_29B42(); return true;
            case 0x9B56: EnemyRoutines1LizalfosOrange_29B56(); return true;
            case 0x9B90: EnemyRoutines1LizalfosRedBlue_29B90(); return true;
            case 0x9B96: At_29B96(); return true;
            case 0x9BCB: At_29BCB(); return true;
            case 0x9C1C: At_29C1C(); return true;
            case 0x9CBE: At_29CBE(); return true;
            case 0x9D13: At_29D13(); return true;
            case 0x9D32: EnemyRoutines2LizalfosRockTossing_29D32(); return true;
            case 0x9DAC: EnemyRoutines2Tektite_29DAC(); return true;
            case 0x9DDE: EnemyRoutines2Girobokku_29DDE(); return true;
            case 0x9DEB: EnemyRoutines2Leever_29DEB(); return true;
            case 0x9E01: EnemyRoutines2Boon_29E01(); return true;
            case 0x9E13: EnemyRoutines2Zora_29E13(); return true;
            case 0x9E84: EnemyRoutines2AruLowder_29E84(); return true;
            case 0x9EE1: EnemyRoutines2LizalfosRedOrangeBlue_29EE1(); return true;
        }
        return false;
    }
}
