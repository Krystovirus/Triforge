// Made by tools/zelda2/translate.py from z2disassembly (CC0, https://github.com/FiendsOfTheElements/z2disassembly).
namespace Triforge.Zelda2;

public sealed partial class Zelda2Code
{
    private void ObjectsConstructionRoutinesCrossHatchedRoof2High_380EE()
    {
        X = 0x00;
        _n = _z = X;
        if (X == 0) { At_38104(); return; }
        ObjectsConstructionRoutinesWhiteShingleRoof2High_380F2(); return;
    }

    private void ObjectsConstructionRoutinesWhiteShingleRoof2High_380F2()
    {
        X = 0x01;
        _n = _z = X;
        if (X != 0) { At_38104(); return; }
        ObjectsConstructionRoutinesGreenShingleRoof2High_380F6(); return;
    }

    private void ObjectsConstructionRoutinesGreenShingleRoof2High_380F6()
    {
        X = 0x02;
        _n = _z = X;
        if (X != 0) { At_38104(); return; }
        R[0xCF] = Y;
        Lost(0x80FC); return;
    }

    private void ObjectsConstructionRoutinesBlocksWallInCaves2Hig_38102()
    {
        X = 0x03;
        _n = _z = X;
        At_38104(); return;
    }

    private void At_38104()
    {
        A = Read(0x80FA + X);
        R[0x00] = A;
        A = Read(0x80FE + X);
        R[0x01] = A;
        A = 0x01;
        Push(A);
        A = R[0x00];
        R[0x112] = A;
    L8116:
        A = R[0x731];
        A &= 0x0F;
        X = A;
        _n = _z = X;
        From(0x811E); SetRAMAddressForObject0E0F_7C944(); if (_to != 0x811E) return;
    L811F:
        A = R[0x112];
        _n = _z = A;
        From(0x8124); SetTileAndMoveRight1Column_7DEE7(); if (_to != 0x8124) return;
        X--;
        _n = _z = X;
        if (X < 0x80) goto L811F;
        From(0x812A); At_7DF4C(); if (_to != 0x812A) return;
        A = Pull();
        X = A;
        X--;
        _n = _z = X;
        if (X >= 0x80) goto L813A;
        A = X;
        Push(A);
        A = R[0x01];
        R[0x112] = A;
        goto L8116;
    L813A:
        Back();
        return;
    }

    private void ObjectsConstructionRoutinesHouseFacadeBricksXWid_3813B()
    {
        X = 0x00;
        _n = _z = X;
        if (X == 0) { At_38157(); return; }
        ObjectsConstructionRoutinesHouseFacadeSmallBrick_3813F(); return;
    }

    private void ObjectsConstructionRoutinesHouseFacadeSmallBrick_3813F()
    {
        X = 0x01;
        _n = _z = X;
        if (X != 0) { At_38157(); return; }
        ObjectsConstructionRoutinesHouseFacadeGrassXWide_38143(); return;
    }

    private void ObjectsConstructionRoutinesHouseFacadeGrassXWide_38143()
    {
        X = 0x02;
        _n = _z = X;
        if (X != 0) { At_38157(); return; }
        ObjectsConstructionRoutinesHouseFacadeWhiteBrick_38147(); return;
    }

    private void ObjectsConstructionRoutinesHouseFacadeWhiteBrick_38147()
    {
        X = 0x03;
        _n = _z = X;
        At_38149(); return;
    }

    private void At_38149()
    {
        if (_z != 0) { At_38157(); return; }
        Lost(0x814B); return;
    }

    private void ObjectsConstructionRoutinesHouseFacadeLogsXWide9_38155()
    {
        X = 0x04;
        _n = _z = X;
        At_38157(); return;
    }

    private void At_38157()
    {
        A = Read(0x814B + X);
        R[0x00] = A;
        A = Read(0x8150 + X);
        _n = _z = A;
        R[0x01] = A;
        At_38161(); return;
    }

    private void At_38161() => Round_38161(0);
    private void At_38167() => Round_38161(1);
    private void At_3817B() => Round_38161(2);
    private void Round_38161(int at)
    {
        switch (at)
        {
            case 0: goto L8161;
            case 1: goto L8167;
            case 2: goto L817B;
        }
        return;
    L8161:
        A = R[0x731];
        A &= 0x0F;
        X = A;
        _n = _z = X;
    L8167:
        From(0x8169); SetRAMAddressForObject0E0F_7C944(); if (_to != 0x8169) return;
    L816A:
        A = R[0x00];
        _n = _z = A;
        From(0x816E); SetTileAndMoveRight1Column_7DEE7(); if (_to != 0x816E) return;
        X--;
        if (X != 0) goto L816A;
        A = R[0x01];
        _n = _z = A;
        From(0x8176); SetTileAndGoDown1RowIn2x2TilesUnits_7DF4A(); if (_to != 0x8176) return;
        A &= 0xF0;
        C = A >= 0xB0;
        _n = _z = (byte)(A - 0xB0);
    L817B:
        if (_z != 0) goto L8161;
        Back();
        return;
    }

    private void ObjectsConstructionRoutinesSquareWindow1Wide2Hig_3817E()
    {
        X = 0x00;
        _n = _z = X;
        if (X == 0) { At_3818E(); return; }
        ObjectsConstructionRoutinesRoundedWindow1Wide2Hi_38182(); return;
    }

    private void ObjectsConstructionRoutinesRoundedWindow1Wide2Hi_38182()
    {
        X = 0x01;
        _n = _z = X;
        if (X != 0) { At_3818E(); return; }
        R[0xD1] = X;
        Lost(0x8188); return;
    }

    private void ObjectsConstructionRoutinesHatchedWindow1Wide2Hi_3818C()
    {
        X = 0x02;
        _n = _z = X;
        At_3818E(); return;
    }

    private void At_3818E()
    {
        From(0x8190); SetRAMAddressForObject0E0F_7C944(); if (_to != 0x8190) return;
        At_38191(); return;
    }

    private void At_38191() => Round_38191(0);
    private void At_381A3() => Round_38191(1);
    private void Round_38191(int at)
    {
        switch (at)
        {
            case 0: goto L8191;
            case 1: goto L81A3;
        }
        return;
    L8191:
        A = Read(0x8186 + X);
        _n = _z = A;
        From(0x8196); At_7DF56(); if (_to != 0x8196) return;
        A = Read(0x8189 + X);
        Write(Word(0x0E) + Y, A);
        A = Y;
        C = false;
        Add(0x20);
        Y = A;
        A &= 0xF0;
    L81A3:
        C = A >= 0xA0;
        _n = _z = (byte)(A - 0xA0);
        if (A < 0xA0) goto L8191;
        Back();
        return;
    }

    private void ObjectsConstructionRoutinesIndoorCeiling3StepSta_381A8()
    {
        A = 0x02;
        R[0x04] = A;
        A = R[0x730];
        A &= 0x0F;
        _n = _z = A;
        At_381B1(); return;
    }

    private void At_381B1()
    {
        A |= 0x20;
        R[0x730] = A;
    L81B6:
        A = R[0x731];
        A &= 0x0F;
        X = A;
        _n = _z = X;
        From(0x81BE); SetRAMAddressForObject0E0F_7C944(); if (_to != 0x81BE) return;
    L81BF:
        A = 0x44;
        _n = _z = A;
        From(0x81C3); SetTileAndMoveRight1Column_7DEE7(); if (_to != 0x81C3) return;
        X--;
        _n = _z = X;
        if (X < 0x80) goto L81BF;
        From(0x81C9); At_7DF4C(); if (_to != 0x81C9) return;
        R[0x730]++;
        R[0x04]--;
        _n = _z = R[0x04];
        if (R[0x04] < 0x80) goto L81B6;
        Back();
        return;
    }

    private void ObjectsConstructionRoutinesIndoorCeiling3StepSta_381D2()
    {
        A = 0x02;
        R[0x04] = A;
        A = R[0x730];
        A &= 0x0F;
        A |= 0x20;
        R[0x730] = A;
    L81E0:
        A = R[0x731];
        A &= 0x0F;
        X = A;
        _n = _z = X;
        From(0x81E8); SetRAMAddressForObject0E0F_7C944(); if (_to != 0x81E8) return;
    L81E9:
        A = 0x44;
        _n = _z = A;
        From(0x81ED); SetTileAndMoveRight1Column_7DEE7(); if (_to != 0x81ED) return;
        X--;
        _n = _z = X;
        if (X < 0x80) goto L81E9;
        From(0x81F3); At_7DF4C(); if (_to != 0x81F3) return;
        R[0x731]--;
        R[0x04]--;
        _n = _z = R[0x04];
        if (R[0x04] < 0x80) goto L81E0;
        Back();
        return;
    }

    private void SmallObjectsConstructionRoutinesPortalToLeft00_3826C()
    {
        Y = 0x00;
        _n = _z = Y;
        if (Y == 0) { At_3827A(); return; }
        SmallObjectsConstructionRoutinesPortalToRight01_38270(); return;
    }

    private void SmallObjectsConstructionRoutinesPortalToRight01_38270()
    {
        Y = 0x01;
        _n = _z = Y;
        if (Y != 0) { At_3827A(); return; }
        SmallObjectsConstructionRoutinesWallToLeft02_38274(); return;
    }

    private void SmallObjectsConstructionRoutinesWallToLeft02_38274()
    {
        Y = 0x02;
        _n = _z = Y;
        if (Y != 0) { At_3827A(); return; }
        SmallObjectsConstructionRoutinesWallToRight03_38278(); return;
    }

    private void SmallObjectsConstructionRoutinesWallToRight03_38278()
    {
        Y = 0x03;
        _n = _z = Y;
        At_3827A(); return;
    }

    private void At_3827A()
    {
        X = Read(0x8268 + Y);
        A = 0x1A;
        R[0x00] = A;
        A = R[0x730];
        A &= 0x0F;
        A |= 0x20;
        _n = _z = A;
        R[0x730] = A;
        From(0x828D); SetRAMAddressForObject0E0F_7C944(); if (_to != 0x828D) return;
    L828E:
        A = Read(0x81FC + X);
        C = A >= 0x44;
        if (A == 0x44) goto L8297;
        Write(Word(0x0E) + Y, A);
    L8297:
        R[0x00]--;
        X--;
        _n = _z = X;
        From(0x829C); At_7DF58(); if (_to != 0x829C) return;
        if (A < 0xB0) goto L828E;
        R[0x730]++;
        Y = R[0x730];
        A = R[0x00];
        C = A >= 0xFF;
        _n = _z = (byte)(A - 0xFF);
        if (A != 0xFF) goto L828E;
        Back();
        return;
    }

    private void SmallObjectsConstructionRoutinesTable08_382B2()
    {
        X = 0x03;
        _n = _z = X;
        From(0x82B6); SetRAMAddressForObject0E0F_7C944(); if (_to != 0x82B6) return;
    L82B7:
        A = Read(0x82AE + X);
        Write(Word(0x0E) + Y, A);
        Y++;
        X--;
        A = Read(0x82AE + X);
        _n = _z = A;
        From(0x82C3); SetTileAndGoDown1RowIn2x2TilesUnits_7DF4A(); if (_to != 0x82C3) return;
        Y = A;
        X--;
        _n = _z = X;
        if (X < 0x80) goto L82B7;
        Back();
        return;
    }

    private void SmallObjectsConstructionRoutinesFireplace04_382CF()
    {
        X = 0x05;
        A = R[0x730];
        A &= 0x0F;
        A |= 0x90;
        _n = _z = A;
        R[0x730] = A;
    L82DB:
        From(0x82DD); SetRAMAddressForObject0E0F_7C944(); if (_to != 0x82DD) return;
    L82DE:
        A = Read(0x82C9 + X);
        Write(Word(0x0E) + Y, A);
        X--;
        _n = _z = X;
        From(0x82E6); At_7DF58(); if (_to != 0x82E6) return;
        A &= 0xF0;
        C = A >= 0xC0;
        if (A < 0xC0) goto L82DE;
        R[0x730]++;
        C = X >= 0xFF;
        _n = _z = (byte)(X - 0xFF);
        if (X != 0xFF) goto L82DB;
        Back();
        return;
    }

    private void SmallObjectsConstructionRoutinesUndefinedObject2_382F5()
    {
        From(0x82F7); SetRAMAddressForObject0E0F_7C944(); if (_to != 0x82F7) return;
    L82F8:
        A = 0x49;
        Write(Word(0x0E) + Y, A);
        Y++;
        A = 0x49;
        _n = _z = A;
        From(0x8301); SetTileAndGoDown1RowIn2x2TilesUnits_7DF4A(); if (_to != 0x8301) return;
        Y = A;
        A &= 0xF0;
        C = A >= 0xB0;
        _n = _z = (byte)(A - 0xB0);
        if (A < 0xB0) goto L82F8;
        Back();
        return;
    }

    private void ObjectsConstructionRoutinesWaterXWideYPositionA7_3830A()
    {
        A = R[0x730];
        A &= 0x0F;
        A |= 0xB0;
        R[0x730] = A;
        A = 0x40;
        R[0x00] = A;
    L8318:
        A = R[0x731];
        A &= 0x0F;
        X = A;
        _n = _z = X;
        From(0x8320); SetRAMAddressForObject0E0F_7C944(); if (_to != 0x8320) return;
    L8321:
        A = R[0x00];
        _n = _z = A;
        From(0x8325); SetTileAndMoveRight1Column_7DEE7(); if (_to != 0x8325) return;
        X--;
        if (X < 0x80) goto L8321;
        A = 0x92;
        _n = _z = A;
        R[0x00] = A;
        From(0x832F); At_7DF4C(); if (_to != 0x832F) return;
        A &= 0xF0;
        C = A >= 0xD0;
        _n = _z = (byte)(A - 0xD0);
        if (A < 0xD0) goto L8318;
        Back();
        return;
    }

    private void ObjectsConstructionRoutinesBackgroundWall3WideXH_3833A()
    {
        A = R[0x731];
        A &= 0x0F;
        R[0x731] = A;
        A = R[0x730];
        A &= 0x0F;
        A |= 0x40;
        R[0x730] = A;
    L834C:
        X = 0x02;
        _n = _z = X;
        From(0x8350); SetRAMAddressForObject0E0F_7C944(); if (_to != 0x8350) return;
    L8351:
        A = Read(0x8337 + X);
        Write(Word(0x0E) + Y, A);
        Y++;
        X--;
        _n = _z = X;
        if (X < 0x80) goto L8351;
        From(0x835C); At_7DF4C(); if (_to != 0x835C) return;
        R[0x731]--;
        _n = _z = R[0x731];
        if (_n < 0x80) goto L834C;
        Back();
        return;
    }

    private void ObjectsConstructionRoutinesBridgeWithWaterXWideY_38366()
    {
        A = 0x02;
        _n = _z = A;
        At_38368(); return;
    }

    private void At_38368()
    {
        R[0x00] = A;
        A = R[0x730];
        A &= 0x0F;
        A |= 0xA0;
        R[0x730] = A;
    L8374:
        X = R[0x00];
        A = Read(0x8363 + X);
        R[0x01] = A;
        A = R[0x731];
        A &= 0x0F;
        X = A;
        _n = _z = X;
        From(0x8383); SetRAMAddressForObject0E0F_7C944(); if (_to != 0x8383) return;
    L8384:
        A = R[0x01];
        _n = _z = A;
        From(0x8388); SetTileAndMoveRight1Column_7DEE7(); if (_to != 0x8388) return;
        X--;
        _n = _z = X;
        if (X < 0x80) goto L8384;
        From(0x838E); At_7DF4C(); if (_to != 0x838E) return;
        R[0x00]--;
        _n = _z = R[0x00];
        if (R[0x00] < 0x80) goto L8374;
        Back();
        return;
    }

    private void SmallObjectsConstructionRoutinesClosedDoorWithGr_383A4()
    {
        A = 0x00;
        _n = _z = A;
        if (A == 0) { At_383B2(); return; }
        SmallObjectsConstructionRoutinesOpenDoorWithGras_383A8(); return;
    }

    private void SmallObjectsConstructionRoutinesOpenDoorWithGras_383A8()
    {
        A = 0x01;
        _n = _z = A;
        if (A != 0) { At_383B2(); return; }
        SmallObjectsConstructionRoutinesOpenDoorWithLine_383AC(); return;
    }

    private void SmallObjectsConstructionRoutinesOpenDoorWithLine_383AC()
    {
        A = 0x02;
        _n = _z = A;
        if (A != 0) { At_383B2(); return; }
        SmallObjectsConstructionRoutinesOpenDoorWithBric_383B0(); return;
    }

    private void SmallObjectsConstructionRoutinesOpenDoorWithBric_383B0()
    {
        A = 0x03;
        _n = _z = A;
        At_383B2(); return;
    }

    private void At_383B2()
    {
        A = (byte)(A << 1);
        C = (A & 0x80) != 0;
        A = (byte)(A << 1);
        A |= 0x03;
        X = A;
        A = 0x03;
        _n = _z = A;
        R[0x00] = A;
        From(0x83BD); SetRAMAddressForObject0E0F_7C944(); if (_to != 0x83BD) return;
    L83BE:
        A = Read(0x8394 + X);
        _n = _z = A;
        From(0x83C3); At_7DF56(); if (_to != 0x83C3) return;
        X--;
        R[0x00]--;
        _n = _z = R[0x00];
        if (R[0x00] < 0x80) goto L83BE;
        Back();
        return;
    }

    private void At_3850C()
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
        T = Read(0x870E + Y);
        C = A >= T;
        _n = _z = (byte)(A - T);
        Back();
        return;
    }

    private void BuildAPointerWith86AndAValueFromC643_38647()
    {
        X = R[0x10C];
        A = Read(0x8643 + X);
        R[0x0C] = A;
        A = 0x86;
        R[0x0D] = A;
        Y = 0x08;
        A = Read(Word(0x0C) + Y);
        _n = _z = A;
        R[0x10D] = A;
        Back();
        return;
    }

    private void ObjectsConstructionRoutinesBaguMaybeConfusedRedL_3865B()
    {
        A = R[0x10A];
        _n = _z = A;
        R[0x757] = A;
        Back();
        return;
    }

    private void SmallObjectsConstructionRoutinesCloudLong06_38662()
    {
        X = 0x00;
        _n = _z = X;
        if (X == 0) { At_3866A(); return; }
        C = A >= R[0xC6];
        _n = _z = (byte)(A - R[0xC6]);
        SmallObjectsConstructionRoutinesCloudShort07_38668(); return;
    }

    private void SmallObjectsConstructionRoutinesCloudShort07_38668()
    {
        X = 0x01;
        _n = _z = X;
        At_3866A(); return;
    }

    private void At_3866A()
    {
        From(0x866C); SetRAMAddressForObject0E0F_7C944(); if (_to != 0x866C) return;
        A = 0xC4;
        Write(Word(0x0E) + Y, A);
        Y++;
        A = Read(0x8666 + X);
        _n = _z = A;
        Write(Word(0x0E) + Y, A);
        Back();
        return;
    }

    private void SmallObjectsConstructionRoutinesChurchbell0D_38678()
    {
        X = 0x02;
        _n = _z = X;
        if (X != 0) { At_38685(); return; }
        SmallObjectsConstructionRoutinesCross0A_3867C(); return;
    }

    private void SmallObjectsConstructionRoutinesCross0A_3867C()
    {
        X = 0x00;
        _n = _z = X;
        if (X == 0) { At_38685(); return; }
        Lost(0x8680); return;
    }

    private void SmallObjectsConstructionRoutinesChair05_38683()
    {
        X = 0x01;
        _n = _z = X;
        At_38685(); return;
    }

    private void At_38685()
    {
        From(0x8687); SetRAMAddressForObject0E0F_7C944(); if (_to != 0x8687) return;
        A = Read(0x8680 + X);
        _n = _z = A;
        Write(Word(0x0E) + Y, A);
        Back();
        return;
    }

    private void SmallObjectsConstructionRoutinesBench09_38693()
    {
        X = 0x04;
        _n = _z = X;
        From(0x8697); SetRAMAddressForObject0E0F_7C944(); if (_to != 0x8697) return;
    L8698:
        A = Read(0x868E + X);
        Write(Word(0x0E) + Y, A);
        Y++;
        X--;
        _n = _z = X;
        if (X < 0x80) goto L8698;
        Back();
        return;
    }

    private void SmallObjectsConstructionRoutinesLockedDoorGlitch_38B8E()
    {
        A = R[0x10A];
        _n = _z = A;
        R[0x758] = A;
        Back();
        return;
    }

    private void ObjectsConstructionRoutinesBushes1HighXWideYPosi_38B95()
    {
        A = R[0x731];
        A &= 0x0F;
        X = A;
        A = R[0x730];
        A &= 0x0F;
        A |= 0xA0;
        _n = _z = A;
        R[0x730] = A;
        From(0x8BA7); SetRAMAddressForObject0E0F_7C944(); if (_to != 0x8BA7) return;
    L8BA8:
        A = 0x45;
        _n = _z = A;
        From(0x8BAC); SetTileAndMoveRight1Column_7DEE7(); if (_to != 0x8BAC) return;
        X--;
        _n = _z = X;
        if (X < 0x80) goto L8BA8;
        Back();
        return;
    }

    private void Rts_395AD()
    {
        Back();
        return;
    }

    private void At_396A8()
    {
        A = R[0xC9];
        _n = _z = A;
        if (A == 0) goto L96AF;
        At_7DD3D();
        return;
    L96AF:
        EnemyRoutines1AcheAndAcheman_7DB53();
        return;
    }

    private void At_396B2()
    {
        Y = 0x05;
    L96B4:
        C = Y >= R[0x10];
        if (Y == R[0x10]) goto L96C4;
        A = R[0x0B6 + Y];
        if (A == 0) goto L96C4;
        A = R[0x0A1 + Y];
        C = A >= R[(byte)(0xA1 + X)];
        if (A == R[(byte)(0xA1 + X)]) goto L96C8;
    L96C4:
        Y--;
        _n = _z = Y;
        if (Y < 0x80) goto L96B4;
        Back();
        return;
    L96C8:
        A = Y;
        X = A;
        _n = _z = X;
        From(0x96CC); At_7DD3D(); if (_to != 0x96CC) return;
        X = R[0x10];
        _n = _z = X;
        Back();
        return;
    }

    private void At_396E0()
    {
        R[(byte)(0xAF + X)]++;
        _n = _z = R[(byte)(0xAF + X)];
        if (R[(byte)(0xAF + X)] != 0) goto L96EF;
        X = 0x05;
    L96E6:
        A = R[(byte)(0xB6 + X)];
        if (A == 0) goto L96F0;
        X--;
        if (X < 0x80) goto L96E6;
        X = R[0x10];
        _n = _z = X;
    L96EF:
        Back();
        return;
    L96F0:
        A = R[0x51B + X];
        R[0x02] = A;
        A &= 0x03;
        Y = A;
        A = (byte)(A << 1);
        R[0x00] = A;
        A = Read(0x96D0 + Y);
        R[(byte)(0xA1 + X)] = A;
        A = 0x01;
        R[(byte)(0xB6 + X)] = A;
        A = 0xFF;
        R[(byte)(0xBC + X)] = A;
        A = 0x01;
        R[(byte)(0x1A + X)] = A;
        A = (byte)(A >> 1);
        R[(byte)(0xAF + X)] = A;
        A = 0xB0;
        R[(byte)(0x2A + X)] = A;
        A = R[0xF7];
        A &= 0x03;
        if (A != 0) goto L971B;
        A = R[0x02];
    L971B:
        A &= 0x01;
        Y = A;
        A = R[0x72C];
        C = false;
        Add(Read(0x96DC + Y));
        R[(byte)(0x4E + X)] = A;
        A = R[0x72A];
        Add(Read(0x96DE + Y));
        R[(byte)(0x3C + X)] = A;
        Y++;
        R[(byte)(0x60 + X)] = Y;
        A = Y;
        Add(R[0x00]);
        Y = A;
        A = Read(0x96D3 + Y);
        _n = _z = A;
        R[(byte)(0x71 + X)] = A;
        From(0x973D); At_3976B(); if (_to != 0x973D) return;
        X = R[0x10];
        _n = _z = X;
        Back();
        return;
    }

    private void At_39743()
    {
        From(0x9745); DetermineEnemyFacingDirectionRelativeToLink_7DC91(); if (_to != 0x9745) return;
        R[0x00] = Y;
        A = R[(byte)(0xA1 + X)];
        C = (A & 0x80) != 0;
        A = (byte)(A << 1);
        Add(R[0x00]);
        Y = A;
        A = Read(0x969A + Y);
        _n = _z = A;
        R[(byte)(0x71 + X)] = A;
        At_3976B();
        return;
    }

    private void At_39756()
    {
        A = R[(byte)(0x2A + X)];
        C = true;
        Sub(0x08);
        _n = _z = A;
        R[(byte)(0x2A + X)] = A;
        At_3975D(); return;
    }

    private void At_3975D()
    {
        A = 0x80;
        R[(byte)(0xAF + X)] = A;
        Y = R[(byte)(0x60 + X)];
        A = R[(byte)(0x4E + X)];
        C = false;
        Add(Read(0x9740 + Y));
        _n = _z = A;
        R[(byte)(0x4E + X)] = A;
        At_3976B(); return;
    }

    private void At_3976B()
    {
        A = 0x00;
        R[0x5A5 + X] = A;
        R[0x5B7 + X] = A;
        R[0x5AB + X] = A;
        A = 0x10;
        R[0x5B1 + X] = A;
        A = 0x90;
        _n = _z = A;
        R[0x5BD + X] = A;
        Back();
        return;
    }

    private void At_39783()
    {
        A = R[0x12];
        A &= 0x80;
        _n = _z = A;
        if (A != 0) goto L9791;
        A = R[0x12];
        A &= 0x18;
        R[(byte)(0x81 + X)] = A;
        A = 0x00;
        _n = _z = A;
    L9791:
        R[(byte)(0xAF + X)] = A;
        At_39793(); return;
    }

    private void At_39793()
    {
        From(0x9795); At_39A9B(); if (_to != 0x9795) return;
        From(0x9798); At_39A8D(); if (_to != 0x9798) return;
        A = R[0x12];
        A &= 0x3F;
        _n = _z = A;
        if (A != 0) goto L97A2;
        From(0x97A1); DetermineEnemyFacingDirectionRelativeToLink_7DC91(); if (_to != 0x97A1) return;
    L97A2:
        A = 0x00;
        _n = _z = A;
        R[(byte)(0xAF + X)] = A;
        At_399B9();
        return;
    }

    private void At_397A9()
    {
        From(0x97AB); At_39A9B(); if (_to != 0x97AB) return;
        From(0x97AE); At_39A8D(); if (_to != 0x97AE) return;
        A = R[0xC9];
        _n = _z = A;
        if (A != 0) goto L97D3;
        From(0x97B5); DetermineEnemyFacingDirectionRelativeToLink_7DC91(); if (_to != 0x97B5) return;
        A = R[0x5A5 + X];
        _n = _z = A;
        if (A != 0) goto L97D3;
        A = R[0x0F];
        Add(0x20);
        C = A >= 0x40;
        _n = _z = (byte)(A - 0x40);
        if (A >= 0x40) goto L97D3;
        A = R[0xA7];
        A = R[0x479];
        _n = _z = A;
        if (A != 0) goto L97D3;
        R[0x48B] = X;
        At_39A33();
        return;
    L97D3:
        Back();
        return;
    }

    private void At_397D4()
    {
        From(0x97D6); At_39A9B(); if (_to != 0x97D6) return;
        A = R[(byte)(0xAF + X)];
        _n = _z = A;
        if (A == 0) goto L983F;
        if (A < 0x80) { At_3983C(); return; }
        C = A >= 0x80;
        _n = _z = (byte)(A - 0x80);
        if (A != 0x80) goto L9808;
        From(0x97E3); At_39A90(); if (_to != 0x97E3) return;
        A = R[0xC9];
        A |= R[0x5BD + X];
        _n = _z = A;
        if (A != 0) goto L983B;
        A = R[0xCC];
        Sub(R[0xCD]);
        Add(0x60);
        C = A >= 0xC0;
        _n = _z = (byte)(A - 0xC0);
        if (A >= 0xC0) goto L983B;
        From(0x97F7); At_7EA32(); if (_to != 0x97F7) return;
        From(0x97FA); At_3989F(); if (_to != 0x97FA) return;
        Y = R[(byte)(0x60 + X)];
        A = R[(byte)(0x4E + X)];
        C = true;
        Sub(Read(0x9740 + Y));
        _n = _z = A;
        R[(byte)(0x4E + X)] = A;
        RelatedToWomanOpeningDoor_39946();
        return;
    L9808:
        R[(byte)(0xAF + X)]++;
        C = A >= 0x90;
        if (A < 0x90) goto L981B;
        A = R[(byte)(0xAF + X)];
        Push(A);
        A = 0x01;
        _n = _z = A;
        R[(byte)(0xAF + X)] = A;
        From(0x9817); At_39A8A(); if (_to != 0x9817) return;
        A = Pull();
        R[(byte)(0xAF + X)] = A;
    L981B:
        A = R[(byte)(0xAF + X)];
        C = A >= 0x90;
        _n = _z = (byte)(A - 0x90);
        if (A != 0x90) goto L9824;
        At_3994A();
        return;
    L9824:
        C = A >= 0xA0;
        _n = _z = (byte)(A - 0xA0);
        if (A != 0xA0) goto L982B;
        RelatedToWomanOpeningDoor_39946();
        return;
    L982B:
        C = A >= 0xB0;
        _n = _z = (byte)(A - 0xB0);
        if (A != 0xB0) goto L983B;
        A = 0x00;
        R[(byte)(0xAF + X)] = A;
        A = 0x90;
        _n = _z = A;
        R[0x5BD + X] = A;
        At_3994E();
        return;
    L983B:
        Back();
        return;
    L983F:
        A = R[(byte)(0x2A + X)];
        C = A >= 0xB0;
        _n = _z = (byte)(A - 0xB0);
        if (A >= 0xB0) { At_39851(); return; }
        A = R[0x12];
        _n = _z = A;
        At_39847(); return;
    }

    private void At_3983C()
    {
        At_39878();
        return;
    }

    private void At_39847()
    {
        A &= 0x0F;
        _n = _z = A;
        if (A != 0) { At_39851(); return; }
        A = R[(byte)(0x2A + X)];
        Add(0x04);
        _n = _z = A;
        R[(byte)(0x2A + X)] = A;
        At_39851(); return;
    }

    private void At_39851()
    {
        A = R[0x5BD + X];
        _n = _z = A;
        if (A == 0) goto L9868;
        C = A >= 0x40;
        _n = _z = (byte)(A - 0x40);
        if (A >= 0x40) { At_39870(); return; }
        A = R[(byte)(0x71 + X)];
        Push(A);
        A = 0x00;
        _n = _z = A;
        R[(byte)(0x71 + X)] = A;
        From(0x9863); At_39870(); if (_to != 0x9863) return;
        A = Pull();
        _n = _z = A;
        R[(byte)(0x71 + X)] = A;
        Back();
        return;
    L9868:
        From(0x986A); ChangeEnemyFacingDirectionAndXVelocity_7E8EB(); if (_to != 0x986A) return;
        A = 0xE0;
        _n = _z = A;
        R[0x5BD + X] = A;
        At_39870(); return;
    }

    private void At_39870()
    {
        A = R[0x5B7 + X];
        _n = _z = A;
        if (A != 0) { At_3983C(); return; }
        goto L99B0;
    L99B0:
        From(0x99B2); At_39A9B(); if (_to != 0x99B2) return;
        From(0x99B5); At_39A8A(); if (_to != 0x99B5) return;
        From(0x99B8); At_39A68(); if (_to != 0x99B8) return;
        At_399B9(); return;
    }

    private void At_39878()
    {
        From(0x987A); At_39A9B(); if (_to != 0x987A) return;
        From(0x987D); At_399B9(); if (_to != 0x987D) return;
        From(0x9880); At_39A8A(); if (_to != 0x9880) return;
        A = R[(byte)(0xAF + X)];
        _n = _z = A;
        if (A != 0) goto L98BC;
        From(0x9887); At_39A68(); if (_to != 0x9887) return;
        A = R[(byte)(0xA1 + X)];
        C = A >= 0x0A;
        _n = _z = (byte)(A - 0x0A);
        if (A < 0x0A) { At_398BB(); return; }
        C = A >= 0x19;
        _n = _z = (byte)(A - 0x19);
        if (A < 0x19) goto L9896;
        C = A >= 0x21;
        _n = _z = (byte)(A - 0x21);
        if (A < 0x21) { At_398BB(); return; }
    L9896:
        From(0x9898); At_7EA32(); if (_to != 0x9898) return;
        A = R[0xD9];
        C = A >= 0x8B;
        _n = _z = (byte)(A - 0x8B);
        if (A != 0x8B) { At_398BB(); return; }
        At_3989F(); return;
    L98BC:
        R[(byte)(0xAF + X)]++;
        C = A >= 0x10;
        _n = _z = (byte)(A - 0x10);
        if (A != 0x10) goto L98C5;
        RelatedToWomanOpeningDoor_39946();
        return;
    L98C5:
        C = A >= 0x20;
        _n = _z = (byte)(A - 0x20);
        if (A != 0x20) goto L98CC;
        At_3994A();
        return;
    L98CC:
        C = A >= 0x40;
        _n = _z = (byte)(A - 0x40);
        if (A != 0x40) goto L98D8;
        From(0x98D2); At_398F9(); if (_to != 0x98D2) return;
        A = 0x54;
        _n = _z = A;
        Write(Word(0x00) + Y, A);
        Back();
        return;
    L98D8:
        C = A >= 0x70;
        _n = _z = (byte)(A - 0x70);
        if (A != 0x70) goto L98DF;
        RelatedToWomanOpeningDoor_39946();
        return;
    L98DF:
        C = A >= 0x7E;
        _n = _z = (byte)(A - 0x7E);
        if (A != 0x7E) goto L990A;
        From(0x98E5); At_3994E(); if (_to != 0x98E5) return;
        A = R[(byte)(0xA1 + X)];
        C = A >= 0x17;
        _n = _z = (byte)(A - 0x17);
        if (A < 0x17) goto L98F6;
        From(0x98EE); At_3975D(); if (_to != 0x98EE) return;
        A = 0xFF;
        _n = _z = A;
        R[0x5BD + X] = A;
        if (_z != 0) { At_398F9(); return; }
    L98F6:
        From(0x98F8); At_7DD3D(); if (_to != 0x98F8) return;
        At_398F9(); return;
    L990A:
        C = A >= 0x20;
        _n = _z = (byte)(A - 0x20);
        if (A < 0x20) goto L9921;
        C = A >= 0x40;
        _n = _z = (byte)(A - 0x40);
        if (A >= 0x40) goto L9921;
        A &= 0x0F;
        C = A >= 0x07;
        _n = _z = (byte)(A - 0x07);
        if (A != 0x07) goto L991E;
        A = R[(byte)(0x2A + X)];
        Sub(0x04);
        _n = _z = A;
        R[(byte)(0x2A + X)] = A;
    L991E:
        At_39A68();
        return;
    L9921:
        Back();
        return;
    }

    private void At_3989F()
    {
        R[(byte)(0xAF + X)]++;
        A = R[0xDC];
        R[0x58D + X] = A;
        A = R[0xDD];
        R[0x593 + X] = A;
        Y = R[(byte)(0x60 + X)];
        A = R[(byte)(0x4E + X)];
        C = false;
        Add(Read(0x9780 + Y));
        R[0x599 + X] = A;
        A = R[(byte)(0x3C + X)];
        _n = _z = A;
        R[0x59F + X] = A;
        At_398BB(); return;
    }

    private void At_398BB()
    {
        Back();
        return;
    }

    private void At_398F9()
    {
        A = R[0x58D + X];
        R[0x00] = A;
        A = R[0x593 + X];
        R[0x01] = A;
        Y = 0xB0;
        A = 0x53;
        _n = _z = A;
        Write(Word(0x00) + Y, A);
        Back();
        return;
    }

    private void RelatedToWomanOpeningDoor_39946()
    {
        X = 0x00;
        _n = _z = X;
        if (X == 0) { At_39950(); return; }
        At_3994A(); return;
    }

    private void At_3994A()
    {
        X = 0x06;
        _n = _z = X;
        if (X != 0) { At_39950(); return; }
        At_3994E(); return;
    }

    private void At_3994E()
    {
        X = 0x0C;
        _n = _z = X;
        At_39950(); return;
    }

    private void At_39950()
    {
        A = R[0xC9];
        A &= 0x0C;
        if (A != 0x0C) goto L995A;
        X = 0x0C;
    L995A:
        A = 0x05;
        R[0x00] = A;
        Y = R[0x301];
    L9961:
        A = Read(0x9922 + X);
        R[0x305 + Y] = A;
        A = Read(0x9934 + X);
        R[0x30E + Y] = A;
        X++;
        Y++;
        R[0x00]--;
        if (R[0x00] < 0x80) goto L9961;
        X = R[0x10];
        Y = R[0x301];
        A = R[0x599 + X];
        A = (byte)(A >> 1);
        A = (byte)(A >> 1);
        A = (byte)(A >> 1);
        A = (byte)(A >> 1);
        C = (A & 0x80) != 0;
        A = (byte)(A << 1);
        Add(0x80);
        R[0x303 + Y] = A;
        AddOnly(0x01);
        R[0x30C + Y] = A;
        A = R[0x59F + X];
        A &= 0x01;
        A = (byte)(A << 1);
        A = (byte)(A << 1);
        A |= 0x22;
        R[0x302 + Y] = A;
        R[0x30B + Y] = A;
        A = 0x86;
        R[0x304 + Y] = A;
        R[0x30D + Y] = A;
        A = 0xFF;
        R[0x314 + Y] = A;
        A = Y;
        C = false;
        Add(0x12);
        R[0x301] = A;
        X = R[0x10];
        _n = _z = X;
        Back();
        return;
    }

    private void At_399B9()
    {
        A = R[0xC9];
        A |= R[0x74C];
        _n = _z = A;
        if (A != 0) { At_39A1C(); return; }
        A = R[(byte)(0xA1 + X)];
        C = A >= 0x0A;
        _n = _z = (byte)(A - 0x0A);
        if (A == 0x0A) goto L99CB;
        A = R[0x479];
        _n = _z = A;
        if (A != 0) { At_39A1C(); return; }
    L99CB:
        From(0x99CD); At_7E4D9(); if (_to != 0x99CD) return;
        A = R[(byte)(0xA8 + X)];
        A &= 0x10;
        _n = _z = A;
        if (A == 0) { At_39A1C(); return; }
        R[0x48B] = X;
        A = R[0x736];
        if (A != 0x16) goto L9A1D;
        A = R[(byte)(0xAF + X)];
        C = A >= 0x40;
        _n = _z = (byte)(A - 0x40);
        if (A < 0x40) { At_39A1C(); return; }
        A = R[(byte)(0xA1 + X)];
        _n = _z = A;
        At_399E6(); return;
    L9A1D:
        A = R[0x5BD + X];
        C = A >= 0x65;
        if (A < 0x65) goto L9A28;
        C = A >= 0xAC;
        _n = _z = (byte)(A - 0xAC);
        if (A < 0xAC) { At_39A4F(); return; }
    L9A28:
        A = R[(byte)(0xAF + X)];
        _n = _z = A;
        if (A != 0) { At_39A4F(); return; }
        A = R[0x0F5];
        A &= 0x40;
        _n = _z = A;
        if (A == 0) { At_39A4F(); return; }
        At_39A33(); return;
    }

    private void At_399E6()
    {
        C = A >= 0x17;
        _n = _z = (byte)(A - 0x17);
        if (A < 0x17) { At_39A1C(); return; }
        From(0x99EC); At_398F9(); if (_to != 0x99EC) return;
        Y = 0x04;
        R[0x74C] = Y;
        R[0xDE] = Y;
        R[0x5C3 + X]++;
        A = 0x0B;
        R[0x736] = A;
        R[0x75B]--;
        R[0x48D]++;
        A = 0x00;
        _n = _z = A;
        At_39A04(); return;
    }

    private void At_39A04()
    {
        R[0x726] = A;
        X = 0x05;
    L9A09:
        A = R[(byte)(0xB6 + X)];
        if (A == 0) goto L9A17;
        Y = R[(byte)(0xBC + X)];
        if (Y >= 0x80) goto L9A17;
        A = Read(Word(0xD6) + Y);
        A |= 0x80;
        Write(Word(0xD6) + Y, A);
    L9A17:
        X--;
        if (X < 0x80) goto L9A09;
        X = R[0x10];
        _n = _z = X;
        At_39A1C(); return;
    }

    private void At_39A1C()
    {
        Back();
        return;
    }

    private void At_39A33()
    {
        A = 0x02;
        R[0x74C] = A;
        R[0xDE] = A;
        R[0x5C3 + X]++;
        A = 0x00;
        R[0x400] = A;
        A = 0x03;
        _n = _z = A;
        R[0x80] = A;
        At_39A46(); return;
    }

    private void At_39A46()
    {
        A = R[0x29];
        A &= 0xF0;
        R[0x29] = A;
        R[0x5A5 + X]++;
        _n = _z = R[0x5A5 + X];
        At_39A4F(); return;
    }

    private void At_39A4F()
    {
        Back();
        return;
    }

    private void At_39A50()
    {
        A = 0xFF;
        R[0x5BD + X] = A;
        A = 0x02;
        R[0x5B7 + X] = A;
        Y = R[0x5AB + X];
        if (Y < 0x80) goto L9A60;
        A = (byte)(A >> 1);
    L9A60:
        C = A >= R[(byte)(0x60 + X)];
        _n = _z = (byte)(A - R[(byte)(0x60 + X)]);
        if (A == R[(byte)(0x60 + X)]) goto L9A67;
        From(0x9A66); ChangeEnemyFacingDirectionAndXVelocity_7E8EB(); if (_to != 0x9A66) return;
    L9A67:
        Back();
        return;
    }

    private void At_39A68()
    {
        From(0x9A6A); SimpleHorizontalMovement_7DEB8(); if (_to != 0x9A6A) return;
        R[0x5B1 + X]++;
        A = R[0x5B1 + X];
        A &= 0x0F;
        _n = _z = A;
        if (A != 0) goto L9A89;
        A = 0x01;
        Y = R[(byte)(0x71 + X)];
        _n = _z = Y;
        if (Y == 0) goto L9A89;
        if (Y < 0x80) goto L9A84;
        C = (A & 0x80) != 0;
        A = (byte)(A << 1);
        R[0x5AB + X]--;
        R[0x5AB + X]--;
    L9A84:
        R[0x5AB + X]++;
        _n = _z = R[0x5AB + X];
        R[(byte)(0x60 + X)] = A;
    L9A89:
        Back();
        return;
    }

    private void At_39A8A()
    {
        From(0x9A8C); At_7DE6C(); if (_to != 0x9A8C) return;
        At_39A8D(); return;
    }

    private void At_39A8D()
    {
        From(0x9A8F); Display_7EF11(); if (_to != 0x9A8F) return;
        At_39A90(); return;
    }

    private void At_39A90()
    {
        A = R[0x5BD + X];
        _n = _z = A;
        if (A == 0) { At_39A98(); return; }
        R[0x5BD + X]--;
        _n = _z = R[0x5BD + X];
        At_39A98(); return;
    }

    private void At_39A98()
    {
        Back();
        return;
    }

    private void At_39A9B()
    {
        A = R[0x5C3 + X];
        _n = _z = A;
        if (A == 0) { At_39A98(); return; }
        A = R[(byte)(0x60 + X)];
        _n = _z = A;
        Push(A);
        From(0x9AA5); DetermineEnemyFacingDirectionRelativeToLink_7DC91(); if (_to != 0x9AA5) return;
        A = Read(0x9A99 + Y);
        R[0x9F] = A;
        A = Pull();
        Y = R[(byte)(0xA1 + X)];
        C = Y >= 0x13;
        if (Y < 0x13) goto L9AB8;
        C = Y >= 0x19;
        if (Y >= 0x19) goto L9AB8;
        R[(byte)(0x60 + X)] = A;
    L9AB8:
        A = Pull();
        A = Pull();
        _n = _z = A;
        Display_7EF11();
        return;
    }

    private void At_39ABD()
    {
        A = 0x00;
        _n = _z = A;
        R[0x5BD + X] = A;
        From(0x9AC4); At_399B9(); if (_to != 0x9AC4) return;
        At_7DE6C();
        return;
    }

    private void EnemyRoutines1WiseMan_39AC8()
    {
        A = R[0x49E];
        _n = _z = A;
        if (A == 0) { EnemyRoutines1ManyNPC_39AE8(); return; }
        R[0x49E]--;
        A = 0x00;
        R[0x5C3 + X] = A;
        R[0x00]--;
        R[0x00]--;
        R[0x00]--;
        R[0x00]--;
        A = 0x01;
        R[0x03] = A;
        Y = R[(byte)(0x91 + X)];
        X = 0x4C;
        _n = _z = X;
        At_39B3F();
        return;
    }

    private void EnemyRoutines1ManyNPC_39AE8()
    {
        A = R[(byte)(0x71 + X)];
        R[0x09] = A;
        A = R[(byte)(0xAF + X)];
        Push(A);
        A = R[0x5C3 + X];
        R[0x05] = A;
        Y = R[(byte)(0xA1 + X)];
        A = Read(0x6DF9 + Y);
        R[0x03] = A;
        A = Read(0x6DD5 + Y);
        Y = R[(byte)(0x91 + X)];
        R[0x0F] = Y;
        X = A;
        A = Pull();
        C = (R[0x03] & 0x80) != 0;
        R[0x03] = (byte)(R[0x03] << 1);
        if (!C) goto L9B0A;
        if (C) goto L9B3B;
    L9B0A:
        C = A >= 0x40;
        if (A >= 0x40) goto L9B45;
        R[0x05] = (byte)(R[0x05] << 1);
        if (R[0x05] != 0) goto L9B3B;
        if (A == 0x00) goto L9B20;
        C = A >= 0x40;
        if (A < 0x40) goto L9B1C;
        if (A >= 0x40) goto L9B45;
    L9B1C:;
        if (A < 0x20) goto L9B37;
    L9B20:
        A = R[0x09];
        if (A == 0) goto L9B3B;
        if (A < 0x80) goto L9B2B;
        A ^= 0xFF;
        C = false;
        Add(0x01);
    L9B2B:
        Y = A;
        A = 0x08;
        if (Y >= 0x10) goto L9B33;
        A = (byte)(A << 1);
    L9B33:
        A &= R[0x12];
        if (A != 0) goto L9B3B;
    L9B37:
        X++;
        X++;
        X++;
        X++;
    L9B3B:
        C = (R[0x03] & 1) != 0;
        R[0x03] = (byte)(R[0x03] >> 1);
        Y = R[0x0F];
        _n = _z = Y;
        At_39B3F(); return;
    L9B45:
        X = R[0x10];
        _n = _z = X;
        Back();
        return;
    }

    private void At_39B3F()
    {
        From(0x9B41); At_7F1F4(); if (_to != 0x9B41) return;
        At_7F0D7();
        return;
    }

    private void At_39B86()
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
        if (A != 0xF0) goto L9B9B;
        A = X;
        C = false;
        Add(0x0F);
        X = A;
    L9B9B:
        A = X;
        _n = _z = A;
        From(0x9B9E);
        PullAddrFromTableFollowingThisJSRWithIndexOfAThe_7D385();
        return;
    }

    private void At_39BCB()
    {
        A = R[0x730];
        A &= 0xF0;
        C = A >= 0xF0;
        if (A != 0xF0) goto L9BD9;
        A = X;
        C = false;
        Add(0x10);
        X = A;
    L9BD9:
        A = X;
        _n = _z = A;
        From(0x9BDC);
        PullAddrFromTableFollowingThisJSRWithIndexOfAThe_7D385();
        return;
    }

    private void SmallObjectsConstructionRoutinesSign06_39C11()
    {
        A = R[0x730];
        A &= 0x0F;
        A |= 0x90;
        _n = _z = A;
        R[0x730] = A;
        From(0x9C1D); SetRAMAddressForObject0E0F_7C944(); if (_to != 0x9C1D) return;
        A = 0xE3;
        _n = _z = A;
        From(0x9C22); At_7DF56(); if (_to != 0x9C22) return;
        A = 0xE4;
        _n = _z = A;
        Write(Word(0x0E) + Y, A);
        Back();
        return;
    }

    private void SmallObjectsConstructionRoutinesFountain05_39C32()
    {
        X = 0x09;
        A = R[0x730];
        A &= 0x0F;
        A |= 0x90;
        _n = _z = A;
        R[0x730] = A;
        From(0x9C40); SetRAMAddressForObject0E0F_7C944(); if (_to != 0x9C40) return;
    L9C41:
        A = Read(0x9C28 + X);
        _n = _z = A;
        From(0x9C46); SetTileAndMoveRight1Column_7DEE7(); if (_to != 0x9C46) return;
        X--;
        _n = _z = X;
        if (X >= 0x80) goto L9C55;
        C = X >= 0x04;
        _n = _z = (byte)(X - 0x04);
        if (X != 0x04) goto L9C41;
        From(0x9C50); At_7DF4C(); if (_to != 0x9C50) return;
        Y = A;
        goto L9C41;
    L9C55:
        Back();
        return;
    }

    private void SmallObjectsConstructionRoutinesChimney2Wide1Hig_39C5C()
    {
        X = 0x01;
        _n = _z = X;
        From(0x9C60); SetRAMAddressForObject0E0F_7C944(); if (_to != 0x9C60) return;
        A = Read(0x9C5A + X);
        _n = _z = A;
        From(0x9C66); SetTileAndMoveRight1Column_7DEE7(); if (_to != 0x9C66) return;
        A = Read(0x9C5A + X);
        _n = _z = A;
        Write(Word(0x0E) + Y, A);
        Back();
        return;
    }

    private void ObjectsConstructionRoutinesColumnXHigh1WideEx_39C6D()
    {
        A = R[0x731];
        A &= 0x0F;
        X = A;
        Y = R[0x730];
        _n = _z = Y;
        From(0x9C78); SetRAMAddressForObject0E0F_7C944(); if (_to != 0x9C78) return;
        A = 0x94;
        _z = A;
        Write(Word(0x0E) + Y, A);
        if (_z != 0) goto L9C83;
    L9C7F:
        A = 0x93;
        Write(Word(0x0E) + Y, A);
    L9C83:
        A = Y;
        C = false;
        Add(0x10);
        Y = A;
        X--;
        _n = _z = X;
        if (X < 0x80) goto L9C7F;
        Back();
        return;
    }

    private void ObjectsConstructionRoutinesSquareBrickWall1HighX_39C8C()
    {
        A = R[0x731];
        A &= 0x0F;
        X = A;
        Y = R[0x730];
        _n = _z = Y;
        From(0x9C97); SetRAMAddressForObject0E0F_7C944(); if (_to != 0x9C97) return;
    L9C98:
        A = 0x98;
        _n = _z = A;
        From(0x9C9C); SetTileAndMoveRight1Column_7DEE7(); if (_to != 0x9C9C) return;
        X--;
        _n = _z = X;
        if (X < 0x80) goto L9C98;
        Back();
        return;
    }

    private void SmallObjectsConstructionRoutinesGravestone07_39CA1()
    {
        X = 0x00;
        _n = _z = X;
        if (X == 0) { At_39CAE(); return; }
        SmallObjectsConstructionRoutinesTombDecorationLe_39CA5(); return;
    }

    private void SmallObjectsConstructionRoutinesTombDecorationLe_39CA5()
    {
        X = 0x01;
        _n = _z = X;
        if (X != 0) { At_39CAE(); return; }
        R[(byte)(0x96 + X)] = A;
        Lost(0x9CAB); return;
    }

    private void SmallObjectsConstructionRoutinesTombDecorationRi_39CAC()
    {
        X = 0x02;
        _n = _z = X;
        At_39CAE(); return;
    }

    private void At_39CAE()
    {
        A = R[0x730];
        A &= 0x0F;
        A |= 0x90;
        R[0x730] = A;
        Y = A;
        _n = _z = Y;
        From(0x9CBB); SetRAMAddressForObject0E0F_7C944(); if (_to != 0x9CBB) return;
        A = Read(0x9CA9 + X);
        _n = _z = A;
        Write(Word(0x0E) + Y, A);
        Back();
        return;
    }

    private void At_3B082()
    {
        A = R[0x524];
        C = A >= 0x0C;
        _n = _z = (byte)(A - 0x0C);
        if (A == 0x0C) goto LB0AE;
        Y = 0xF0;
    LB08B:;
        Y--;
        if (Y != 0) goto LB08B;
    LB08F:
        T = Screen.AfterCounters();
        V = (T & 0x40) != 0;
        if (!V) goto LB08F;
        A = R[0xFF];
        A |= R[0x746];
        R[0xFF] = A;
        X = R[0xFD];
        Y = 0x10;
    LB09F:
        Y--;
        if (Y != 0) goto LB09F;
        Write(0x2000, A);
        Write(0x2005, X);
        Write(0x2005, Y);
        A = R[0x524];
        _n = _z = A;
    LB0AE:
        From(0xB0B0);
        PullAddrFromTableFollowingThisJSRWithIndexOfAThe_7D385();
        return;
    }

    private void DialogRoutinesPlaySoundR0_3B0CB()
    {
        A = 0x08;
        _n = _z = A;
        R[0xEE] = A;
        DialogRoutinesAdvanceToNextRoutineInThisTableR2D_3B621();
        return;
    }

    private void DialogRoutinesLoadTilesToDrawTheDialogBoxLinesAn_3B0D2()
    {
        A = R[0x525];
        C = (A & 0x80) != 0;
        A = (byte)(A << 1);
        Y = A;
        A = Read((Read(0xB0D8) | Read(0xB0D9) << 8) + Y);
        R[0x02] = A;
        A = Read((Read(0xB0DD) | Read(0xB0DE) << 8) + Y);
        R[0x03] = A;
        A = Read((Read(0xB0E2) | Read(0xB0E3) << 8) + Y);
        R[0x04] = A;
        A = Read((Read(0xB0E7) | Read(0xB0E8) << 8) + Y);
        R[0x05] = A;
        Y = 0x0D;
    LB0ED:
        A = Read(Word(0x02) + Y);
        R[0x53E + Y] = A;
        A = Read(Word(0x04) + Y);
        R[0x54C + Y] = A;
        Y--;
        _n = _z = Y;
        if (Y < 0x80) goto LB0ED;
        From(0xB0FC); PaletteModificationRoutine_3B10B(); if (_to != 0xB0FC) return;
        R[0x525]++;
        A = R[0x525];
        T = Read(0xB104);
        C = A >= T;
        _n = _z = (byte)(A - T);
        if (!C) { At_3B10A(); return; }
        DialogRoutinesAdvanceToNextRoutineInThisTableR2_3B107(); return;
    }

    private void DialogRoutinesAdvanceToNextRoutineInThisTableR2_3B107()
    {
        R[0x524]++;
        _n = _z = R[0x524];
        At_3B10A(); return;
    }

    private void At_3B10A()
    {
        Back();
        return;
    }

    private void PaletteModificationRoutine_3B10B()
    {
        From(0xB10D); DrawTilesFor2Rows_3B2F2(); if (_to != 0xB10D) return;
    LB10E:
        From(0xB110); At_3B15F(); if (_to != 0xB110) return;
        A &= 0xFE;
        A = (byte)(A << 1);
        C = (A & 0x80) != 0;
        A = (byte)(A << 1);
        Add(0xC8);
        _n = _z = A;
        From(0xB119); At_3B304(); if (_to != 0xB119) return;
        A = 0x0F;
        _n = _z = A;
        R[0x05] = A;
        From(0xB120); CheckIfScrollingOffsetBits4To7IsEven_3B317(); if (_to != 0xB120) return;
        if (_z == 0) goto LB12F;
        A = R[0x04];
        if (A != 0) goto LB13D;
        A = 0x3F;
        R[0x05] = A;
        A = 0xF3;
        if (A != 0) goto LB13B;
    LB12F:
        A = R[0x04];
        if (A != 0x03) goto LB13D;
        A = 0xCF;
        R[0x05] = A;
        A = 0xFC;
    LB13B:
        R[0x06] = A;
    LB13D:
        A = R[0x02];
        C = (A & 1) != 0;
        A = (byte)(A >> 1);
        A = R[0x05];
        if (C) goto LB146;
        A = R[0x06];
    LB146:
        A &= R[0x526 + X];
        _n = _z = A;
        R[0x526 + X] = A;
        From(0xB14E); At_3B335(); if (_to != 0xB14E) return;
        if (!C) goto LB10E;
        EndPPUMacro_3B151(); return;
    }

    private void EndPPUMacro_3B151()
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

    private void At_3B15F()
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

    private void DialogRoutinesDecreaseTheLineCountWhenErasingThe_3B183()
    {
        R[0x525]--;
        _n = _z = R[0x525];
        if (R[0x525] < 0x80) goto LB18B;
        DialogRoutinesAdvanceToNextRoutineInThisTableR2_3B107();
        return;
    LB18B:
        A = R[0x72C];
        C = false;
        Add(0x78);
        X = A;
        A = R[0x72A];
        Add(0x00);
        _n = _z = A;
        From(0xB199); SetRAMAddressAccordingToScreenNumber_3B3E5(); if (_to != 0xB199) return;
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
        From(0xB1AB); At_3B32A(); if (_to != 0xB1AB) return;
        X = 0x00;
    LB1AE:
        A = Read(Word(0x0E) + Y);
        R[0x55A + X] = A;
        Y++;
        A = Y;
        A &= 0x0F;
        if (A != 0) goto LB1C4;
        A = 0xD0;
        _n = _z = A;
        C = false;
        From(0xB1BE); At_3B32A(); if (_to != 0xB1BE) return;
        A = Y;
        C = true;
        Sub(0x10);
        Y = A;
    LB1C4:
        X++;
        if (X < 0x07) goto LB1AE;
        A = 0x00;
        R[0x00] = A;
        R[0x01] = A;
    LB1CF:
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
        From(0xB1DD); Set0E0FPointerAccordingToObjectGroup_7DFE4(); if (_to != 0xB1DD) return;
        A = R[0x55A + X];
        A = (byte)(A << 1);
        C = (A & 0x80) != 0;
        A = (byte)(A << 1);
        Y = A;
        X = R[0x01];
        _n = _z = X;
        From(0xB1E8); At_7C258(); if (_to != 0xB1E8) return;
        Y++;
        _n = _z = Y;
        From(0xB1EC); At_7C258(); if (_to != 0xB1EC) return;
        R[0x01] = X;
        R[0x00]++;
        C = X >= 0x0E;
        _n = _z = (byte)(X - 0x0E);
        if (X < 0x0E) goto LB1CF;
        From(0xB1F7); DrawTilesFor2Rows_3B2F2(); if (_to != 0xB1F7) return;
    LB1F8:
        From(0xB1FA); At_3B15F(); if (_to != 0xB1FA) return;
        A = (byte)(A >> 1);
        C = false;
        AddOnly(0x01);
        A = (byte)(A << 1);
        A = (byte)(A << 1);
        C = (A & 0x80) != 0;
        A = (byte)(A << 1);
        Add(0xC0);
        _n = _z = A;
        From(0xB206); At_3B304(); if (_to != 0xB206) return;
        From(0xB209); CheckIfScrollingOffsetBits4To7IsEven_3B317(); if (_to != 0xB209) return;
        A = 0xF0;
        R[0x06] = A;
        A = R[0x72C];
        C = false;
        Add(0x78);
        A &= 0xF0;
        R[0x07] = A;
        A &= 0xE0;
        if (A == R[0x07]) goto LB226;
        A = R[0x04];
        if (A != 0) goto LB230;
        A = 0xF3;
        if (A != 0) goto LB22E;
    LB226:
        A = R[0x04];
        if (A != 0x03) goto LB230;
        A = 0xFC;
    LB22E:
        R[0x06] = A;
    LB230:
        C = X >= 0x04;
        if (X < 0x04) goto LB23B;
        A = R[0x02];
        C = (A & 1) != 0;
        A = (byte)(A >> 1);
        A = R[0x06];
        if (C) goto LB23D;
    LB23B:
        A = 0xFF;
    LB23D:
        A &= R[0x526 + X];
        _n = _z = A;
        From(0xB242); At_3B335(); if (_to != 0xB242) return;
        if (C) goto LB248;
        goto LB1F8;
    LB248:
        EndPPUMacro_3B151();
        return;
    }

    private void At_3B24B()
    {
        Y = R[0x362];
        A = 0xC0;
        R[0x07] = A;
        A = 0x02;
        R[0x08] = A;
        X = 0x00;
    LB258:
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
        if (A == 0) goto LB27A;
        if (A < 0x07) goto LB27C;
    LB27A:
        A = 0x07;
    LB27C:
        R[0x06] = A;
        A = 0x07;
        R[0x03] = A;
    LB282:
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
    LB2BC:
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
        if (!C) goto LB2D5;
        R[0x00]++;
    LB2D5:
        Y++;
        Y++;
        R[0x03]--;
        if (R[0x03] == 0) goto LB2E6;
        R[0x06]--;
        if (R[0x06] != 0) goto LB2BC;
        A = R[0x03];
        R[0x06] = A;
        goto LB282;
    LB2E6:
        A = 0xE0;
        R[0x07] = A;
        R[0x08]--;
        _n = _z = R[0x08];
        if (R[0x08] == 0) goto LB2F1;
        goto LB258;
    LB2F1:
        Back();
        return;
    }

    private void DrawTilesFor2Rows_3B2F2()
    {
        From(0xB2F4); At_3B24B(); if (_to != 0xB2F4) return;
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

    private void At_3B304()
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

    private void CheckIfScrollingOffsetBits4To7IsEven_3B317()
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

    private void At_3B32A()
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

    private void At_3B335()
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

    private void DialogRoutinesSavePaletteMappingsToMemoryR4_3B350()
    {
        A = R[0x72C];
        C = false;
        Add(0x78);
        X = A;
        A = R[0x72A];
        Add(0x00);
        _n = _z = A;
        From(0xB35E); SetRAMAddressAccordingToScreenNumber_3B3E5(); if (_to != 0xB35E) return;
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
    LB36D:
        A = 0x00;
        R[0x01] = A;
    LB371:
        A = 0x0C;
        _n = _z = A;
        R[0x02] = A;
    LB375:
        From(0xB377); At_3B3B9(); if (_to != 0xB377) return;
        A = Y;
        C = false;
        Add(0x10);
        Y = A;
        A = (byte)(A << 1);
        A = (byte)(A << 1);
        A = (byte)(A << 1);
        C = (A & 0x80) != 0;
        A = (byte)(A << 1);
        if (C) goto LB387;
        X++;
        X++;
        X++;
        X++;
    LB387:
        R[0x02]--;
        _n = _z = R[0x02];
        if (R[0x02] != 0) goto LB375;
        A = Y;
        C = true;
        SubOnly(0xBF);
        Y = A;
        A &= 0x0F;
        if (A != 0) goto LB3A4;
        A = R[0x0E];
        C = false;
        Add(0xD0);
        R[0x0E] = A;
        if (!C) goto LB39F;
        R[0x0F]++;
    LB39F:
        A = Y;
        C = true;
        SubOnly(0x10);
        Y = A;
    LB3A4:
        A = X;
        C = true;
        Sub(0x18);
        X = A;
        A = R[0x01];
        A ^= 0x80;
        _z = A;
        R[0x01] = A;
        if (_z != 0) goto LB371;
        X++;
        R[0x00]--;
        _n = _z = R[0x00];
        if (R[0x00] != 0) goto LB36D;
        DialogRoutinesAdvanceToNextRoutineInThisTableR2_3B107();
        return;
    }

    private void At_3B3B9()
    {
        A = Y;
        A = (byte)(A << 1);
        A = (byte)(A << 1);
        A = (byte)(A << 1);
        C = (A & 0x80) != 0;
        A = (byte)(A << 1);
        A = Read(Word(0x0E) + Y);
        A &= 0xC0;
        if (C) goto LB3D0;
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
        if (_n < 0x80) goto LB3D9;
        A = (byte)(A << 1);
        C = (A & 0x80) != 0;
        A = (byte)(A << 1);
        goto LB3D6;
    LB3D0:
        _n = R[0x01];
        V = (R[0x01] & 0x40) != 0;
        if (_n >= 0x80) goto LB3D6;
        A = (byte)(A >> 1);
        C = (A & 1) != 0;
        A = (byte)(A >> 1);
    LB3D6:
        A |= R[0x526 + X];
        _n = _z = A;
    LB3D9:
        R[0x526 + X] = A;
        Back();
        return;
    }

    private void SetRAMAddressAccordingToScreenNumber_3B3E5()
    {
        A &= 0x03;
        Y = A;
        A = Read(0xB3DD + Y);
        R[0x0E] = A;
        A = Read(0xB3E1 + Y);
        _n = _z = A;
        R[0x0F] = A;
        Back();
        return;
    }

    private void DialogRoutinesSetTextPointerAccordingToTownfolkT_3B480()
    {
        A = 0x00;
        R[0x05] = A;
        R[0x48C] = A;
        X = R[0x48B];
        A = R[(byte)(0xA1 + X)];
        C = true;
        Sub(0x0A);
        R[0x00] = A;
        C = (A & 0x80) != 0;
        A = (byte)(A << 1);
        Y = A;
        A = Read(0xB44E + Y);
        R[0x02] = A;
        A = Read(0xB44F + Y);
        R[0x03] = A;
        Y = R[0x56B];
        _n = _z = Y;
        Go(Word(0x02));
        return;
    }

    private void DialogConditionsBlueOldWomanImmobileRiverMan_3B4A3()
    {
        C = Y >= 0x02;
        if (Y != 0x02) goto LB4BB;
        A = R[0x79A];
        A &= 0x08;
        _n = _z = A;
        if (A == 0) goto LB4B8;
        A = R[0x796];
        A |= 0x01;
        R[0x796] = A;
        R[0x05]++;
        _n = _z = R[0x05];
    LB4B8:
        DialogConditionsDefault_3B5C7();
        return;
    LB4BB:
        C = Y >= 0x03;
        if (Y != 0x03) goto LB4D3;
        A = R[0x796];
        A &= 0x10;
        if (A == 0) goto LB4CB;
        R[0x05]++;
        R[0x48C]++;
    LB4CB:
        A = R[0x796];
        A |= 0x10;
        _n = _z = A;
        goto LB4E8;
    LB4D3:
        C = Y >= 0x00;
        _n = _z = (byte)(Y - 0x00);
        if (Y == 0x00) goto LB4EB;
        A = R[0x796];
        A &= 0x04;
        if (A == 0) goto LB4E3;
        R[0x05]++;
        R[0x48C]++;
    LB4E3:
        A = R[0x796];
        A |= 0x04;
        _n = _z = A;
    LB4E8:
        R[0x796] = A;
    LB4EB:
        DialogConditionsDefault_3B5C7();
        return;
    }

    private void DialogConditionsBlueLumberjackImmobile_3B4EE()
    {
        C = Y >= 0x03;
        if (Y != 0x03) goto LB4FD;
        A = R[0x796];
        A |= 0x02;
        _n = _z = A;
        R[0x796] = A;
        DialogConditionsDefault_3B5C7();
        return;
    LB4FD:
        C = Y >= 0x01;
        if (Y != 0x01) goto LB50D;
        A = R[0x796];
        A &= 0x02;
        _n = _z = A;
        if (A == 0) goto LB50A;
    LB508:
        R[0x05]++;
        _n = _z = R[0x05];
    LB50A:
        DialogConditionsDefault_3B5C7();
        return;
    LB50D:
        C = Y >= 0x00;
        _n = _z = (byte)(Y - 0x00);
        if (Y == 0x00) goto LB50A;
        A = R[0x78A];
        _n = _z = A;
        if (A != 0) goto LB508;
        if (A == 0) goto LB50A;
        DialogConditionsWiseMan_3B518(); return;
    }

    private void DialogConditionsWiseMan_3B518()
    {
        R[0x01] = Y;
        R[0x01]++;
        A = Read(0x077B + Y);
        if (A == 0) goto LB526;
        R[0x48C]++;
        if (R[0x48C] != 0) goto LB52D;
    LB526:
        A = R[0x783];
        C = A >= R[0x01];
        _n = _z = (byte)(A - R[0x01]);
        if (A < R[0x01]) goto LB54B;
    LB52D:
        R[0x05]++;
        A = 0x01;
        Write(0x077B + Y, A);
        R[0x01] = Y;
        X = 0x07;
        A = 0x00;
    LB53A:;
        if (X == R[0x01]) goto LB541;
        A |= Read(0x077B + X);
    LB541:
        X--;
        if (X < 0x80) goto LB53A;
        C = A >= 0x00;
        _n = _z = (byte)(A - 0x00);
        if (A != 0x00) goto LB54B;
        R[0x749] = Y;
    LB54B:
        DialogConditionsDefault_3B5C7();
        return;
    }

    private void DialogConditionsImmobile_3B54E()
    {
        A = R[0x00];
        C = true;
        Sub(0x06);
        X = A;
        A = Read(0x0797 + Y);
        A |= Read(0xB42B + X);
        _n = _z = A;
        Write(0x0797 + Y, A);
        DialogConditionsDefault_3B5C7();
        return;
    }

    private void DialogConditionsIdle_3B560()
    {
        C = Y >= 0x00;
        if (Y == 0x00) goto LB579;
        R[0x01] = Y;
        A = R[0x00];
        C = true;
        SubOnly(0x09);
        A = (byte)(A << 1);
        A = (byte)(A << 1);
        C = (A & 0x80) != 0;
        A = (byte)(A << 1);
        Add(R[0x01]);
        X = A;
        A = Read(0x0797 + Y);
        A &= Read(0xB42E + X);
        _n = _z = A;
        if (A == 0) { DialogConditionsDefault_3B5C7(); return; }
    LB579:
        R[0x05]++;
        _n = _z = R[0x05];
        if (R[0x05] != 0) { At_3B589(); return; }
        DialogConditionsHealerLadyMagicLady_3B57D(); return;
    }

    private void DialogConditionsHealerLadyMagicLady_3B57D()
    {
        X = R[0x74C];
        C = X >= 0x02;
        _n = _z = (byte)(X - 0x02);
        if (X == 0x02) { At_3B589(); return; }
        R[0x05]++;
        _n = _z = R[0x05];
        DialogConditionsDefault_3B5C7();
        return;
    }

    private void At_3B589()
    {
        X = R[0x48B];
        _n = _z = X;
        From(0xB58E); At_39A50(); if (_to != 0xB58E) return;
        DialogConditionsDefault_3B5C7();
        return;
    }

    private void DialogConditionsWalking_3B592()
    {
        A = R[0x00];
        C = true;
        Sub(0x13);
        X = A;
        A = Read(0x0797 + Y);
        A |= Read(0xB427 + X);
        _n = _z = A;
        Write(0x0797 + Y, A);
        DialogConditionsDefault_3B5C7();
        return;
    }

    private void DialogConditionsInvisibleDialogMirror_3B5AE()
    {
        A = Read(0x0797 + Y);
        A |= 0x01;
        _n = _z = A;
        Write(0x0797 + Y, A);
        DialogConditionsDefault_3B5C7();
        return;
    }

    private void DialogConditionsAcheBitTalker_3B5B9()
    {
        A = R[0x5A5 + X];
        C = A >= 0x04;
        _n = _z = (byte)(A - 0x04);
        if (A < 0x04) { DialogConditionsDefault_3B5C7(); return; }
        A = 0x04;
        R[0x5A5 + X] = A;
        R[0x05]++;
        _n = _z = R[0x05];
        DialogConditionsDefault_3B5C7(); return;
    }

    private void DialogConditionsDefault_3B5C7()
    {
        A = R[0x00];
        X = R[0x48C];
        if (X == 0) goto LB5D0;
        A = 0x0F;
    LB5D0:
        A = (byte)(A << 1);
        A = (byte)(A << 1);
        R[0x00] = A;
        A = R[0x56B];
        A &= 0x03;
        C = false;
        Add(R[0x00]);
        Y = A;
        A = Read(0xA238 + Y);
        X = R[0x05];
        if (X == 0) goto LB5E7;
        A = Read(0xA29C + Y);
    LB5E7:
        X = R[0x707];
        if (X != 0x02) goto LB5F8;
        A = Read(0xA2DC + Y);
        X = R[0x05];
        if (X == 0) goto LB5F8;
        A = Read(0xA340 + Y);
    LB5F8:
        A = (byte)(A << 1);
        Y = A;
        A = R[0x707];
        C = (A & 0x80) != 0;
        A = (byte)(A << 1);
        X = A;
        A = Read(0xB421 + X);
        R[0x00] = A;
        A = Read(0xB422 + X);
        R[0x01] = A;
        A = Read(Word(0x00) + Y);
        R[0x569] = A;
        Y++;
        A = Read(Word(0x00) + Y);
        R[0x56A] = A;
        A = 0x2A;
        R[0x566] = A;
        A = 0x00;
        _n = _z = A;
        R[0x489] = A;
        R[0x48A] = A;
        DialogRoutinesAdvanceToNextRoutineInThisTableR2D_3B621(); return;
    }

    private void DialogRoutinesAdvanceToNextRoutineInThisTableR2D_3B621()
    {
        R[0x524]++;
        _n = _z = R[0x524];
        Back();
        return;
    }

    private void At_3B6A2()
    {
        goto LB6A2;
    LB639:
        A = R[0x56B];
        C = A >= 0x03;
        if (A >= 0x03) goto LB64A;
        if (A < 0x03) goto LB690;
    LB642:
        Y = R[0x56B];
        A = Read(0x077B + Y);
        if (A == 0) goto LB690;
    LB64A:
        A = R[0x48C];
        if (A != 0) goto LB690;
        A = 0x04;
        _n = _z = A;
        R[0xEC] = A;
        DialogRoutinesAdvanceToNextRoutineInThisTableR2D_3B621();
        return;
    LB656:
        Y = 0x0B;
        if (A == 0xFD) goto LB65E;
        Y = 0x2D;
    LB65E:
        R[0x566] = Y;
        A = 0x00;
        R[0x489] = A;
        A = R[0x48A];
        C = false;
        Add(0x40);
        R[0x48A] = A;
        goto LB752;
    LB672:
        A = R[0x74C];
        C = A >= 0x04;
        _n = _z = (byte)(A - 0x04);
        if (A == 0x04) { DialogRoutinesAdvanceToNextRoutineInThisTableR2D_3B621(); return; }
        A = 0xC0;
        R[0x74B] = A;
        A = 0x40;
        R[0x49E] = A;
        X = R[0x48B];
        A = R[(byte)(0xA1 + X)];
        C = A >= 0x0F;
        if (A == 0x0F) goto LB642;
        C = A >= 0x0D;
        if (A == 0x0D) goto LB639;
    LB690:
        A = 0x00;
        R[0x74B] = A;
        R[0x49E] = A;
        R[0x524]++;
        _n = _z = R[0x524];
        DialogRoutinesAdvanceToNextRoutineInThisTableR2D_3B621();
        return;
    LB69E:
        R[0x566]--;
        _n = _z = R[0x566];
        Back();
        return;
    LB6A2:
        A = 0x00;
        R[0x766] = A;
        X = R[0x48B];
        A = R[(byte)(0xA1 + X)];
        C = A >= 0x0D;
        if (A == 0x0D) goto LB6BA;
        C = A >= 0x0F;
        if (A == 0x0F) goto LB6BA;
        A = R[0xF5];
        A &= 0x40;
        if (A != 0) goto LB672;
    LB6BA:
        A = R[0x566];
        if (A != 0) goto LB69E;
        R[0x766]++;
        X = 0xF4;
        A = R[0x569];
        R[0x00] = A;
        A = R[0x56A];
        R[0x01] = A;
        Y = 0x00;
        A = Read(Word(0x00) + Y);
        if (A == 0xFF) goto LB672;
        if (A < 0xFD) goto LB6DD;
        goto LB656;
    LB6DD:
        C = (A & 0x80) != 0;
        A = (byte)(A << 1);
        if (!C) goto LB6ED;
        C = (A & 0x80) != 0;
        A = (byte)(A << 1);
        if (C) goto LB6E7;
        X = 0x33;
        if (!C) goto LB6F2;
    LB6E7:
        A = Read(Word(0x00) + Y);
        A |= 0xC0;
        if (A != 0) goto LB6F6;
    LB6ED:
        C = (A & 0x80) != 0;
        A = (byte)(A << 1);
        if (!C) goto LB6F2;
        X = 0x32;
    LB6F2:
        A = Read(Word(0x00) + Y);
        A &= 0x3F;
    LB6F6:
        R[0x306] = A;
        A = R[0x489];
        A = (byte)(A << 1);
        A = (byte)(A << 1);
        A = (byte)(A << 1);
        R[0x02] = A;
        A = R[0x72C];
        C = false;
        Add(0x88);
        A &= 0xF0;
        _n = _z = A;
        Push(Flags);
        C = false;
        Add(R[0x02]);
        R[0x02] = A;
        A = R[0x72A];
        AddOnly(0x00);
        Flags = Pull();
        AddOnly(0x00);
        A &= 0x01;
        A = (byte)(A << 1);
        C = (A & 0x80) != 0;
        A = (byte)(A << 1);
        AddOnly(0x20);
        R[0x03] = A;
        A = R[0x02];
        A = (byte)(A >> 1);
        A = (byte)(A >> 1);
        C = (A & 1) != 0;
        A = (byte)(A >> 1);
        Add(0xE0);
        Add(R[0x48A]);
        R[0x303] = A;
        A = R[0x003];
        Add(0x00);
        R[0x302] = A;
        A = 0x82;
        R[0x304] = A;
        R[0x305] = X;
        A = 0xFF;
        R[0x307] = A;
        A = 0x05;
        R[0x301] = A;
        A = 0x60;
        R[0xEC] = A;
        R[0x489]++;
        A = 0x05;
        R[0x566] = A;
    LB752:
        R[0x569]++;
        _n = _z = R[0x569];
        if (R[0x569] != 0) goto LB75A;
        R[0x56A]++;
        _n = _z = R[0x56A];
    LB75A:
        Back();
        return;
    }

    private void DialogRoutinesLifeMagicRestore_3B75B()
    {
        X = R[0x48B];
        A = R[(byte)(0xA1 + X)];
        X = 0x00;
        if (A == 0x0F) goto LB776;
        if (A == 0x0D) goto LB776;
        C = A >= 0x18;
        if (A >= 0x18) goto LB76F;
        X++;
    LB76F:
        A = 0xFF;
        _n = _z = A;
        Write(0x070C + X, A);
        if (_z != 0) { At_3B7A2(); return; }
    LB776:
        A = R[0x7FC];
        C = A >= 0x04;
        _n = _z = (byte)(A - 0x04);
        if (A == 0x04) { At_3B7A5(); return; }
        A = 0x10;
        R[0xEB] = A;
        X = R[0x48B];
        A = R[(byte)(0xA1 + X)];
        C = A >= 0x0F;
        _n = _z = (byte)(A - 0x0F);
        if (A != 0x0F) { At_3B7A2(); return; }
        A = 0x00;
        R[0x524] = A;
        R[0x74C] = A;
        R[0x525] = A;
        R[0xDE] = A;
        R[0x48D] = A;
        Y = 0x05;
    LB79C:
        R[0x5C3 + Y] = A;
        Y--;
        _n = _z = Y;
        if (Y < 0x80) goto LB79C;
        At_3B7A2(); return;
    }

    private void At_3B7A2()
    {
        R[0x524]++;
        _n = _z = R[0x524];
        At_3B7A5(); return;
    }

    private void At_3B7A5()
    {
        Back();
        return;
    }

    private void DialogRoutinesWaitForBButton_3B7A6()
    {
        A = R[0x766];
        _n = _z = A;
        if (A == 0) { At_3B7A2(); return; }
        A = R[0xF5];
        A &= 0x40;
        _n = _z = A;
        if (A != 0) { At_3B7A2(); return; }
        Back();
        return;
    }

    private void At_3B7B2()
    {
        Y = 0x05;
        A = 0x00;
    LB7B6:
        R[0x5C3 + Y] = A;
        Y--;
        if (Y < 0x80) goto LB7B6;
        R[0xDE] = A;
        R[0x48D] = A;
        A = R[0x56B];
        if (A == 0x02) goto LB7CC;
        C = A >= 0x05;
        if (A != 0x05) goto LB7F0;
    LB7CC:
        X = R[0x48B];
        A = R[(byte)(0xA1 + X)];
        C = A >= 0x19;
        if (A < 0x19) goto LB7F0;
        C = A >= 0x1D;
        if (A >= 0x1D) goto LB7F0;
        A = R[0x51C + X];
        C = A >= 0x67;
        if (A >= 0x67) goto LB7F0;
        A = 0x03;
        R[(byte)(0xA1 + X)] = A;
        R[(byte)(0x81 + X)] = A;
        A = 0x80;
        R[(byte)(0xAF + X)] = A;
        C = (A & 0x80) != 0;
        A = (byte)(A << 1);
        R[0x57E + X] = A;
        R[(byte)(0x71 + X)] = A;
    LB7F0:
        A = 0x08;
        R[0xEE] = A;
        A = 0x00;
        _n = _z = A;
        R[0x74C] = A;
        R[0x525] = A;
        R[0x524] = A;
        R[0x567] = A;
        Back();
        return;
    }

    private bool GoIn3(int at)
    {
        switch (at)
        {
            case 0x80EE: ObjectsConstructionRoutinesCrossHatchedRoof2High_380EE(); return true;
            case 0x80F2: ObjectsConstructionRoutinesWhiteShingleRoof2High_380F2(); return true;
            case 0x80F6: ObjectsConstructionRoutinesGreenShingleRoof2High_380F6(); return true;
            case 0x8102: ObjectsConstructionRoutinesBlocksWallInCaves2Hig_38102(); return true;
            case 0x8104: At_38104(); return true;
            case 0x813B: ObjectsConstructionRoutinesHouseFacadeBricksXWid_3813B(); return true;
            case 0x813F: ObjectsConstructionRoutinesHouseFacadeSmallBrick_3813F(); return true;
            case 0x8143: ObjectsConstructionRoutinesHouseFacadeGrassXWide_38143(); return true;
            case 0x8147: ObjectsConstructionRoutinesHouseFacadeWhiteBrick_38147(); return true;
            case 0x8149: At_38149(); return true;
            case 0x8155: ObjectsConstructionRoutinesHouseFacadeLogsXWide9_38155(); return true;
            case 0x8157: At_38157(); return true;
            case 0x8161: At_38161(); return true;
            case 0x8167: At_38167(); return true;
            case 0x817B: At_3817B(); return true;
            case 0x817E: ObjectsConstructionRoutinesSquareWindow1Wide2Hig_3817E(); return true;
            case 0x8182: ObjectsConstructionRoutinesRoundedWindow1Wide2Hi_38182(); return true;
            case 0x818C: ObjectsConstructionRoutinesHatchedWindow1Wide2Hi_3818C(); return true;
            case 0x818E: At_3818E(); return true;
            case 0x8191: At_38191(); return true;
            case 0x81A3: At_381A3(); return true;
            case 0x81A8: ObjectsConstructionRoutinesIndoorCeiling3StepSta_381A8(); return true;
            case 0x81B1: At_381B1(); return true;
            case 0x81D2: ObjectsConstructionRoutinesIndoorCeiling3StepSta_381D2(); return true;
            case 0x826C: SmallObjectsConstructionRoutinesPortalToLeft00_3826C(); return true;
            case 0x8270: SmallObjectsConstructionRoutinesPortalToRight01_38270(); return true;
            case 0x8274: SmallObjectsConstructionRoutinesWallToLeft02_38274(); return true;
            case 0x8278: SmallObjectsConstructionRoutinesWallToRight03_38278(); return true;
            case 0x827A: At_3827A(); return true;
            case 0x82B2: SmallObjectsConstructionRoutinesTable08_382B2(); return true;
            case 0x82CF: SmallObjectsConstructionRoutinesFireplace04_382CF(); return true;
            case 0x82F5: SmallObjectsConstructionRoutinesUndefinedObject2_382F5(); return true;
            case 0x830A: ObjectsConstructionRoutinesWaterXWideYPositionA7_3830A(); return true;
            case 0x833A: ObjectsConstructionRoutinesBackgroundWall3WideXH_3833A(); return true;
            case 0x8366: ObjectsConstructionRoutinesBridgeWithWaterXWideY_38366(); return true;
            case 0x8368: At_38368(); return true;
            case 0x83A4: SmallObjectsConstructionRoutinesClosedDoorWithGr_383A4(); return true;
            case 0x83A8: SmallObjectsConstructionRoutinesOpenDoorWithGras_383A8(); return true;
            case 0x83AC: SmallObjectsConstructionRoutinesOpenDoorWithLine_383AC(); return true;
            case 0x83B0: SmallObjectsConstructionRoutinesOpenDoorWithBric_383B0(); return true;
            case 0x83B2: At_383B2(); return true;
            case 0x850C: At_3850C(); return true;
            case 0x8647: BuildAPointerWith86AndAValueFromC643_38647(); return true;
            case 0x865B: ObjectsConstructionRoutinesBaguMaybeConfusedRedL_3865B(); return true;
            case 0x8662: SmallObjectsConstructionRoutinesCloudLong06_38662(); return true;
            case 0x8668: SmallObjectsConstructionRoutinesCloudShort07_38668(); return true;
            case 0x866A: At_3866A(); return true;
            case 0x8678: SmallObjectsConstructionRoutinesChurchbell0D_38678(); return true;
            case 0x867C: SmallObjectsConstructionRoutinesCross0A_3867C(); return true;
            case 0x8683: SmallObjectsConstructionRoutinesChair05_38683(); return true;
            case 0x8685: At_38685(); return true;
            case 0x8693: SmallObjectsConstructionRoutinesBench09_38693(); return true;
            case 0x8B8E: SmallObjectsConstructionRoutinesLockedDoorGlitch_38B8E(); return true;
            case 0x8B95: ObjectsConstructionRoutinesBushes1HighXWideYPosi_38B95(); return true;
            case 0x95AD: Rts_395AD(); return true;
            case 0x96A8: At_396A8(); return true;
            case 0x96B2: At_396B2(); return true;
            case 0x96E0: At_396E0(); return true;
            case 0x9743: At_39743(); return true;
            case 0x9756: At_39756(); return true;
            case 0x975D: At_3975D(); return true;
            case 0x976B: At_3976B(); return true;
            case 0x9783: At_39783(); return true;
            case 0x9793: At_39793(); return true;
            case 0x97A9: At_397A9(); return true;
            case 0x97D4: At_397D4(); return true;
            case 0x983C: At_3983C(); return true;
            case 0x9847: At_39847(); return true;
            case 0x9851: At_39851(); return true;
            case 0x9870: At_39870(); return true;
            case 0x9878: At_39878(); return true;
            case 0x989F: At_3989F(); return true;
            case 0x98BB: At_398BB(); return true;
            case 0x98F9: At_398F9(); return true;
            case 0x9946: RelatedToWomanOpeningDoor_39946(); return true;
            case 0x994A: At_3994A(); return true;
            case 0x994E: At_3994E(); return true;
            case 0x9950: At_39950(); return true;
            case 0x99B9: At_399B9(); return true;
            case 0x99E6: At_399E6(); return true;
            case 0x9A04: At_39A04(); return true;
            case 0x9A1C: At_39A1C(); return true;
            case 0x9A33: At_39A33(); return true;
            case 0x9A46: At_39A46(); return true;
            case 0x9A4F: At_39A4F(); return true;
            case 0x9A50: At_39A50(); return true;
            case 0x9A68: At_39A68(); return true;
            case 0x9A8A: At_39A8A(); return true;
            case 0x9A8D: At_39A8D(); return true;
            case 0x9A90: At_39A90(); return true;
            case 0x9A98: At_39A98(); return true;
            case 0x9A9B: At_39A9B(); return true;
            case 0x9ABD: At_39ABD(); return true;
            case 0x9AC8: EnemyRoutines1WiseMan_39AC8(); return true;
            case 0x9AE8: EnemyRoutines1ManyNPC_39AE8(); return true;
            case 0x9B3F: At_39B3F(); return true;
            case 0x9B86: At_39B86(); return true;
            case 0x9BCB: At_39BCB(); return true;
            case 0x9C11: SmallObjectsConstructionRoutinesSign06_39C11(); return true;
            case 0x9C32: SmallObjectsConstructionRoutinesFountain05_39C32(); return true;
            case 0x9C5C: SmallObjectsConstructionRoutinesChimney2Wide1Hig_39C5C(); return true;
            case 0x9C6D: ObjectsConstructionRoutinesColumnXHigh1WideEx_39C6D(); return true;
            case 0x9C8C: ObjectsConstructionRoutinesSquareBrickWall1HighX_39C8C(); return true;
            case 0x9CA1: SmallObjectsConstructionRoutinesGravestone07_39CA1(); return true;
            case 0x9CA5: SmallObjectsConstructionRoutinesTombDecorationLe_39CA5(); return true;
            case 0x9CAC: SmallObjectsConstructionRoutinesTombDecorationRi_39CAC(); return true;
            case 0x9CAE: At_39CAE(); return true;
            case 0xB082: At_3B082(); return true;
            case 0xB0CB: DialogRoutinesPlaySoundR0_3B0CB(); return true;
            case 0xB0D2: DialogRoutinesLoadTilesToDrawTheDialogBoxLinesAn_3B0D2(); return true;
            case 0xB107: DialogRoutinesAdvanceToNextRoutineInThisTableR2_3B107(); return true;
            case 0xB10A: At_3B10A(); return true;
            case 0xB10B: PaletteModificationRoutine_3B10B(); return true;
            case 0xB151: EndPPUMacro_3B151(); return true;
            case 0xB15F: At_3B15F(); return true;
            case 0xB183: DialogRoutinesDecreaseTheLineCountWhenErasingThe_3B183(); return true;
            case 0xB24B: At_3B24B(); return true;
            case 0xB2F2: DrawTilesFor2Rows_3B2F2(); return true;
            case 0xB304: At_3B304(); return true;
            case 0xB317: CheckIfScrollingOffsetBits4To7IsEven_3B317(); return true;
            case 0xB32A: At_3B32A(); return true;
            case 0xB335: At_3B335(); return true;
            case 0xB350: DialogRoutinesSavePaletteMappingsToMemoryR4_3B350(); return true;
            case 0xB3B9: At_3B3B9(); return true;
            case 0xB3E5: SetRAMAddressAccordingToScreenNumber_3B3E5(); return true;
            case 0xB480: DialogRoutinesSetTextPointerAccordingToTownfolkT_3B480(); return true;
            case 0xB4A3: DialogConditionsBlueOldWomanImmobileRiverMan_3B4A3(); return true;
            case 0xB4EE: DialogConditionsBlueLumberjackImmobile_3B4EE(); return true;
            case 0xB518: DialogConditionsWiseMan_3B518(); return true;
            case 0xB54E: DialogConditionsImmobile_3B54E(); return true;
            case 0xB560: DialogConditionsIdle_3B560(); return true;
            case 0xB57D: DialogConditionsHealerLadyMagicLady_3B57D(); return true;
            case 0xB589: At_3B589(); return true;
            case 0xB592: DialogConditionsWalking_3B592(); return true;
            case 0xB5AE: DialogConditionsInvisibleDialogMirror_3B5AE(); return true;
            case 0xB5B9: DialogConditionsAcheBitTalker_3B5B9(); return true;
            case 0xB5C7: DialogConditionsDefault_3B5C7(); return true;
            case 0xB621: DialogRoutinesAdvanceToNextRoutineInThisTableR2D_3B621(); return true;
            case 0xB6A2: At_3B6A2(); return true;
            case 0xB75B: DialogRoutinesLifeMagicRestore_3B75B(); return true;
            case 0xB7A2: At_3B7A2(); return true;
            case 0xB7A5: At_3B7A5(); return true;
            case 0xB7A6: DialogRoutinesWaitForBButton_3B7A6(); return true;
            case 0xB7B2: At_3B7B2(); return true;
        }
        return false;
    }
}
