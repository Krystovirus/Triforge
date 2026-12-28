// Made by tools/zelda2/translate.py from z2disassembly (CC0, https://github.com/FiendsOfTheElements/z2disassembly).
namespace Triforge.Zelda2;

public sealed partial class Zelda2Code
{
    private void At_480EE()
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

    private void At_4812F()
    {
        A = X;
        _n = _z = A;
        From(0x8132);
        PullAddrFromTableFollowingThisJSRWithIndexOfAThe_7D385();
        return;
    }

    private void BuildAPointerWith81AndAValueFrom10165_48167()
    {
        X = R[0x10C];
        A = Read(0x8165 + X);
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

    private void ObjectsConstructionRoutinesObject1HighXWide_48199()
    {
        From(0x819B); GetTileCodesForObject_481F0(); if (_to != 0x819B) return;
        At_481AD();
        return;
    }

    private void ObjectsConstructionRoutinesObject2HighXWide_4819F()
    {
        From(0x81A1); GetTileCodesForObject_481F0(); if (_to != 0x81A1) return;
        From(0x81A4); At_481AD(); if (_to != 0x81A4) return;
        A = R[0x00];
        _n = _z = A;
        R[0x112] = A;
        From(0x81AC); At_7DF4C(); if (_to != 0x81AC) return;
        At_481AD(); return;
    }

    private void At_481AD()
    {
        A = R[0x731];
        A &= 0x0F;
        X = A;
        _n = _z = X;
        From(0x81B5); SetRAMAddressForObject0E0F_7C944(); if (_to != 0x81B5) return;
    L81B6:
        A = R[0x112];
        _n = _z = A;
        From(0x81BB); SetTileAndMoveRight1Column_7DEE7(); if (_to != 0x81BB) return;
        X--;
        _n = _z = X;
        if (X < 0x80) goto L81B6;
        Back();
        return;
    }

    private void ObjectsConstructionRoutinesObjectXHigh1WideSingl_481C0()
    {
        From(0x81C2); GetTileCodesForObject_481F0(); if (_to != 0x81C2) return;
        At_481DD();
        return;
    }

    private void ObjectsConstructionRoutinesObjectXHigh1Wide_481C6()
    {
        From(0x81C8); GetTileCodesForObject_481F0(); if (_to != 0x81C8) return;
        From(0x81CB); SetRAMAddressForObject0E0F_7C944(); if (_to != 0x81CB) return;
        A = R[0x112];
        _n = _z = A;
        From(0x81D1); At_7DF56(); if (_to != 0x81D1) return;
        R[0x730] = A;
        R[0x731]--;
        A = R[0x00];
        _n = _z = A;
        R[0x112] = A;
        At_481DD(); return;
    }

    private void At_481DD()
    {
        A = R[0x731];
        A &= 0x0F;
        X = A;
        _n = _z = X;
        From(0x81E5); SetRAMAddressForObject0E0F_7C944(); if (_to != 0x81E5) return;
    L81E6:
        A = R[0x112];
        _n = _z = A;
        From(0x81EB); At_7DF56(); if (_to != 0x81EB) return;
        X--;
        _n = _z = X;
        if (X < 0x80) goto L81E6;
        Back();
        return;
    }

    private void GetTileCodesForObject_481F0()
    {
        A = X;
        A = (byte)(A << 1);
        X = A;
        Y = 0x01;
        A = Read(Word(0xD4) + Y);
        C = (A & 0x80) != 0;
        A = (byte)(A << 1);
        A = Read(0x8199 + X);
        if (C) goto L8200;
        A = Read(0x817B + X);
    L8200:
        R[0x112] = A;
        A = Read(0x819A + X);
        _n = _z = A;
        if (C) goto L820B;
        A = Read(0x817C + X);
        _n = _z = A;
    L820B:
        R[0x00] = A;
        Back();
        return;
    }

    private void ObjectsConstructionRoutinesLavaPit2HighBottomOfS_4820E()
    {
        A = R[0x730];
        A &= 0x0F;
        A |= 0xB0;
        R[0x730] = A;
        A = 0x83;
        R[0x112] = A;
    L821D:
        A = R[0x731];
        A &= 0x0F;
        X = A;
        _n = _z = X;
        From(0x8225); SetRAMAddressForObject0E0F_7C944(); if (_to != 0x8225) return;
    L8226:
        A = R[0x112];
        _n = _z = A;
        From(0x822B); SetTileAndMoveRight1Column_7DEE7(); if (_to != 0x822B) return;
        X--;
        if (X < 0x80) goto L8226;
        A = 0x84;
        _n = _z = A;
        R[0x112] = A;
        From(0x8236); At_7DF4C(); if (_to != 0x8236) return;
        A &= 0xF0;
        C = A >= 0xD0;
        _n = _z = (byte)(A - 0xD0);
        if (A < 0xD0) goto L821D;
        Back();
        return;
    }

    private void ObjectsConstructionRoutinesElevator_4823E()
    {
        A = R[0x10A];
        _n = _z = A;
        R[0x757] = A;
        Back();
        return;
    }

    private void SmallObjectsConstructionRoutinesLockedDoor_48245()
    {
        A = R[0x10A];
        _n = _z = A;
        R[0x758] = A;
        Back();
        return;
    }

    private void SmallObjectsConstructionRoutinesWindow2High_48259()
    {
        X = 0x00;
        _n = _z = X;
        if (X == 0) { At_4826F(); return; }
        SmallObjectsConstructionRoutinesMauStatueFacingL_4825D(); return;
    }

    private void SmallObjectsConstructionRoutinesMauStatueFacingL_4825D()
    {
        X = 0x01;
        _n = _z = X;
        if (X != 0) { At_4826F(); return; }
        SmallObjectsConstructionRoutinesRaStatueFacingRi_48261(); return;
    }

    private void SmallObjectsConstructionRoutinesRaStatueFacingRi_48261()
    {
        X = 0x02;
        _n = _z = X;
        if (X != 0) { At_4826F(); return; }
        Lost(0x8265); return;
    }

    private void SmallObjectsConstructionRoutinesIronknuckleStatu_4826D()
    {
        X = 0x03;
        _n = _z = X;
        At_4826F(); return;
    }

    private void At_4826F()
    {
        From(0x8271); SetRAMAddressForObject0E0F_7C944(); if (_to != 0x8271) return;
        A = Read(0x8265 + X);
        _n = _z = A;
        From(0x8277); At_7DF56(); if (_to != 0x8277) return;
        A = Read(0x8269 + X);
        _n = _z = A;
        Write(Word(0x0E) + Y, A);
        At_4827D(); return;
    }

    private void At_4827D()
    {
        Back();
        return;
    }

    private void SmallObjectsConstructionRoutinesCrystalStatue_48297()
    {
        X = 0x00;
        _n = _z = X;
        From(0x829B); SetRAMAddressForObject0E0F_7C944(); if (_to != 0x829B) return;
    L829C:
        A = Read(0x827E + X);
        if (A == 0xFF) goto L82AA;
        Write(Word(0x0E) + Y, A);
        Y++;
        X++;
        goto L829C;
    L82AA:
        C = X >= 0x18;
        _n = _z = (byte)(X - 0x18);
        if (X == 0x18) { At_4827D(); return; }
        From(0x82B0); At_7DF4C(); if (_to != 0x82B0) return;
        Y = A;
        X++;
        goto L829C;
    }

    private void ObjectsConstructionRoutinesPit2HighXWideExtendin_482B6()
    {
    L82B6:
        A = R[0x731];
        A &= 0x0F;
        X = A;
        _n = _z = X;
        From(0x82BE); SetRAMAddressForObject0E0F_7C944(); if (_to != 0x82BE) return;
    L82BF:
        A = 0x40;
        _n = _z = A;
        From(0x82C3); SetTileAndMoveRight1Column_7DEE7(); if (_to != 0x82C3) return;
        X--;
        _n = _z = X;
        if (X < 0x80) goto L82BF;
        From(0x82C9); At_7DF4C(); if (_to != 0x82C9) return;
        C = A >= 0xD0;
        _n = _z = (byte)(A - 0xD0);
        if (A < 0xD0) goto L82B6;
        Back();
        return;
    }

    private void SmallObjectsConstructionRoutinesCloudLong_482CF()
    {
        X = 0x00;
        _n = _z = X;
        if (X == 0) { At_482D7(); return; }
        Lost(0x82D3); return;
    }

    private void SmallObjectsConstructionRoutinesCloudShort_482D5()
    {
        X = 0x01;
        _n = _z = X;
        At_482D7(); return;
    }

    private void At_482D7()
    {
        From(0x82D9); SetRAMAddressForObject0E0F_7C944(); if (_to != 0x82D9) return;
        A = 0xC2;
        Write(Word(0x0E) + Y, A);
        Y++;
        A = Read(0x82D3 + X);
        _n = _z = A;
        Write(Word(0x0E) + Y, A);
        Back();
        return;
    }

    private void RelatedToFalseWallMaybe_4850C()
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
        T = Read(0x83D9 + Y);
        C = A >= T;
        _n = _z = (byte)(A - T);
        Back();
        return;
    }

    private void CodeRts1_495AD()
    {
        Back();
        return;
    }

    private void EnemyRoutinesStalfos_4965A()
    {
        A = R[(byte)(0xAF + X)];
        if (A != 0) goto L966B;
        A = R[0xC9];
        if (A == 0) goto L966B;
        A = 0x40;
        R[(byte)(0x2A + X)] = A;
        A = 0x00;
        _n = _z = A;
        R[(byte)(0x71 + X)] = A;
        Back();
        return;
    L966B:
        A = 0x01;
        _n = _z = A;
        R[0x444 + X] = A;
        R[(byte)(0xAF + X)] = A;
        From(0x9674); Display_7EF11(); if (_to != 0x9674) return;
        From(0x9677); At_7E617(); if (_to != 0x9677) return;
        A = R[(byte)(0x81 + X)];
        if (A == 0) goto L9695;
        Y = R[0x504 + X];
        if (Y != 0) goto L9695;
        C = A >= 0x02;
        _n = _z = (byte)(A - 0x02);
        if (A != 0x02) goto L968C;
        A = 0xFF;
        _n = _z = A;
        R[(byte)(0x81 + X)] = A;
        IncreaseAnimationFrameAndSetTimerForNextAIMaybe_4BC23();
        return;
    L968C:
        From(0x968E); IncreaseAnimationFrameAndSetTimerForNextAIMaybe_4BC23(); if (_to != 0x968E) return;
        From(0x9691); Display_7EF11(); if (_to != 0x9691) return;
        From(0x9694); At_7E563(); if (_to != 0x9694) return;
    L9695:
        A = R[0x80];
        C = A >= 0x08;
        if (A != 0x08) goto L96A0;
        A = 0xF8;
        R[0x480] = A;
    L96A0:
        Y = 0x01;
        X++;
        _n = _z = X;
        From(0x96A5); At_7F27D(); if (_to != 0x96A5) return;
        X = R[0x10];
        _n = _z = X;
        At_496A8(); return;
    }

    private void At_496A8()
    {
        A = R[(byte)(0x1A + X)];
        C = A >= 0x02;
        _n = _z = (byte)(A - 0x02);
        if (A < 0x02) goto L96B1;
        At_7DD3D();
        return;
    L96B1:
        A = R[0xC9];
        A &= 0xFC;
        _n = _z = A;
        if (A == 0) goto L96C0;
        A = R[(byte)(0xA8 + X)];
        A &= 0x0F;
        _n = _z = A;
        R[(byte)(0xA8 + X)] = A;
        At_7DE6C();
        return;
    L96C0:
        From(0x96C2); At_7E48B(); if (_to != 0x96C2) return;
        From(0x96C5); SwordHitDetectionMaybeProbablyPartOfItAtLeast_7E677(); if (_to != 0x96C5) return;
        From(0x96C8); At_7E4D9(); if (_to != 0x96C8) return;
        From(0x96CB); Gravity_7DEBE(); if (_to != 0x96CB) return;
        From(0x96CE); At_7EA32(); if (_to != 0x96CE) return;
        From(0x96D1); LinkCollisionDetection_7D6C1(); if (_to != 0x96D1) return;
        From(0x96D4); DetermineEnemyFacingDirectionRelativeToLink_7DC91(); if (_to != 0x96D4) return;
        A = R[(byte)(0xA8 + X)];
        A &= 0x08;
        if (A == 0) goto L96E0;
        A = 0x02;
        R[0x57E + X] = A;
    L96E0:
        A = R[(byte)(0xA8 + X)];
        A &= 0x04;
        _n = _z = A;
        if (A == 0) goto L9701;
        R[0x4A0 + X] = A;
        From(0x96EB); At_49E17(); if (_to != 0x96EB) return;
        From(0x96EE); FloorYPosition_7DAC1(); if (_to != 0x96EE) return;
        R[(byte)(0x71 + X)] = A;
        A = R[0x0F];
        Add(0x1E);
        C = A >= 0x3C;
        if (A < 0x3C) goto L9704;
    L96F9:
        Y = R[(byte)(0x60 + X)];
        A = Read(0x9657 + Y);
        _n = _z = A;
        R[(byte)(0x71 + X)] = A;
    L9700:
        Back();
        return;
    L9701:
        At_49E2C();
        return;
    L9704:
        A = R[0x57E + X];
        A |= R[0x504 + X];
        A |= R[(byte)(0x81 + X)];
        _n = _z = A;
        if (A != 0) goto L9700;
        A = R[0x51B + X];
        A &= 0x03;
        if (A != 0) goto L9723;
        Y = R[(byte)(0xA1 + X)];
        C = Y >= 0x23;
        if (Y != 0x23) goto L9723;
        A = 0xCD;
        R[0x57E + X] = A;
        goto L96F9;
    L9723:
        C = A >= 0x03;
        _n = _z = (byte)(A - 0x03);
        if (A != 0x03) goto L972B;
        A = 0xFF;
        _n = _z = A;
        R[(byte)(0x81 + X)] = A;
    L972B:
        IncreaseAnimationFrameAndSetTimerForNextAIMaybe_4BC23();
        return;
    }

    private void At_4973D()
    {
        Y = 0x02;
        A = R[(byte)(0x77 + X)];
        if (A >= 0x80) goto L9744;
        Y--;
    L9744:
        A = Y;
        C = A >= R[(byte)(0x66 + X)];
        _n = _z = (byte)(A - R[(byte)(0x66 + X)]);
        if (A != R[(byte)(0x66 + X)]) goto L9761;
        if (A == R[(byte)(0x66 + X)]) goto L975C;
        At_4974B(); return;
    L975C:
        A = 0xFE;
        R[0x584 + X] = A;
    L9761:
        R[0x584 + X]++;
        _n = _z = R[0x584 + X];
        At_49764(); return;
    }

    private void At_4974B()
    {
        From(0x974D); At_4BEF6(); if (_to != 0x974D) return;
        At_4974E(); return;
    }

    private void At_4974E()
    {
        A = R[(byte)(0x30 + X)];
        C = A >= 0xC5;
        _n = _z = (byte)(A - 0xC5);
        if (A < 0xC5) goto L9759;
        A = 0xF4;
        _n = _z = A;
        R[(byte)(0x87 + X)] = A;
        Back();
        return;
    L9759:
        At_49943();
        return;
    }

    private void At_49764()
    {
        At_49940();
        return;
    }

    private void At_49767()
    {
        R[(byte)(0x77 + X)]--;
        _n = _z = R[(byte)(0x77 + X)];
        if (R[(byte)(0x77 + X)] != 0) goto L976E;
        At_4995A();
        return;
    L976E:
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
        if (A >= 0x08) goto L978F;
        X = 0x02;
        _n = _z = X;
    L978F:
        From(0x9791); At_7F0C6(); if (_to != 0x9791) return;
        A = 0x41;
        _n = _z = A;
        R[0x1FE + Y] = A;
        Back();
        return;
    }

    private void At_49798()
    {
        A = R[0x12];
        A &= 0x03;
        A |= R[0x202 + Y];
        _n = _z = A;
        R[0x202 + Y] = A;
        At_497A2(); return;
    }

    private void At_497A2()
    {
        Back();
        return;
    }

    private void At_497A3()
    {
        A = R[0x12];
        A = (byte)(A << 1);
        A = (byte)(A << 1);
        A = (byte)(A << 1);
        C = true;
        A = (byte)(A << 1 | (C ? 1 : 0));
        C = (A & 0x80) != 0;
        A = (byte)(A << 1);
        A &= 0x83;
        _n = _z = A;
        R[0x202 + Y] = A;
        Back();
        return;
    }

    private void At_497B5()
    {
        A = R[0x12];
        A = (byte)(A >> 1);
        C = (A & 1) != 0;
        A = (byte)(A >> 1);
        A &= 0x03;
        Y = R[(byte)(0x66 + X)];
        Y--;
        if (Y != 0) goto L97C2;
        A ^= 0x03;
    L97C2:
        Y = A;
        A = Read(0x97B1 + Y);
        Y = R[(byte)(0x97 + X)];
        _n = _z = Y;
        R[0x202 + Y] = A;
        Back();
        return;
    }

    private void EnemyRoutines1Tinsuit_497CC()
    {
        R[0x00]++;
        A = R[(byte)(0xAF + X)];
        X = 0x7A;
        C = (A & 1) != 0;
        A = (byte)(A >> 1);
        _n = _z = A;
        if (!C) goto L97D7;
        X = 0x7E;
        _n = _z = X;
    L97D7:
        From(0x97D9); At_7F1F4(); if (_to != 0x97D9) return;
        At_7F0D7();
        return;
    }

    private void EnemyRoutines1Guma_497E1()
    {
        A = R[(byte)(0xA8 + X)];
        X = 0x22;
        A &= 0x04;
        _n = _z = A;
        if (A == 0) goto L97F1;
        A = R[0x12];
        A &= 0x10;
        _n = _z = A;
        if (A == 0) goto L97F1;
        X = 0x26;
        _n = _z = X;
    L97F1:
        From(0x97F3); At_7F1F4(); if (_to != 0x97F3) return;
        From(0x97F6); At_7F0D7(); if (_to != 0x97F6) return;
        A = R[0x504 + X];
        _n = _z = A;
        if (A == 0) goto L9814;
        A = R[0xC9];
        _n = _z = A;
        if (A != 0) goto L9814;
        A = R[(byte)(0x2A + X)];
        R[0x00] = A;
        A = R[(byte)(0x60 + X)];
        X = A;
        A = R[0xCD];
        C = false;
        Add(Read(0x97DC + X));
        R[0x01] = A;
        X = 0x2A;
        _n = _z = X;
        From(0x9813); At_7F0D7(); if (_to != 0x9813) return;
    L9814:
        Back();
        return;
    }

    private void EnemyRoutines1Horsehead_4981D()
    {
        Y = 0x50;
        A = R[(byte)(0xAF + X)];
        X = 0x58;
        A &= 0x7F;
        _n = _z = A;
        if (A == 0) goto L9832;
        A &= 0x07;
        C = true;
        Sub(0x03);
        C = A >= 0x03;
        _n = _z = (byte)(A - 0x03);
        if (A >= 0x03) goto L9832;
        X = 0x5E;
        _n = _z = X;
    L9832:
        From(0x9834); At_7F1F4(); if (_to != 0x9834) return;
        From(0x9837); At_7F1F4(); if (_to != 0x9837) return;
        From(0x983A); At_7F0D7(); if (_to != 0x983A) return;
        A = R[0xC9];
        if (A != 0) goto L9870;
        Y = R[(byte)(0x81 + X)];
        if (Y == 0) goto L9870;
        A = R[(byte)(0x2A + X)];
        C = false;
        Add(0x10);
        R[0x00] = A;
        Push(A);
        X = Read(0x9814 + Y);
        Y = 0x58;
        _n = _z = Y;
        From(0x9852); At_7F1F4(); if (_to != 0x9852) return;
        R[0xD9] = X;
        X = R[0x10];
        A = R[(byte)(0x60 + X)];
        A = (byte)(A >> 1);
        C = (A & 0x80) != 0;
        A = (byte)(A << 1);
        AddOnly(R[(byte)(0x81 + X)]);
        Y = A;
        A = Pull();
        R[0x00] = A;
        A = R[0xCD];
        C = false;
        Add(Read(0x9816 + Y));
        R[0x01] = A;
        X = R[0xD9];
        Y = 0x68;
        _n = _z = Y;
        From(0x986F); At_7F0D7(); if (_to != 0x986F) return;
    L9870:
        A = 0x58;
        R[(byte)(0x91 + X)] = A;
        A = Read(0x6E3D);
        _n = _z = A;
        if (A >= 0x80) goto L98A9;
        A = R[(byte)(0x60 + X)];
        _n = _z = A;
        Push(A);
        From(0x987E); DetermineEnemyFacingDirectionRelativeToLink_7DC91(); if (_to != 0x987E) return;
        A = Pull();
        R[(byte)(0x60 + X)] = A;
        Y++;
        A = Y;
        C = A >= R[(byte)(0x60 + X)];
        _n = _z = (byte)(A - R[(byte)(0x60 + X)]);
        if (A == R[(byte)(0x60 + X)]) goto L98A9;
        A = R[0x253];
        Push(A);
        A = R[0x257];
        C = false;
        AddOnly(Read(0x981A + Y));
        R[0x253] = A;
        A = Pull();
        C = false;
        Add(Read(0x981A + Y));
        R[0x257] = A;
        A = R[0x252];
        A ^= 0x40;
        _n = _z = A;
        R[0x252] = A;
        R[0x256] = A;
    L98A9:
        Back();
        return;
    }

    private void EnemyInitRoutinesBubbleSlow_498AA()
    {
        A = 0xF0;
        _n = _z = A;
        if (A != 0) { At_498B0(); return; }
        EnemyInitRoutinesBubbleFast_498AE(); return;
    }

    private void EnemyInitRoutinesBubbleFast_498AE()
    {
        A = 0xE0;
        _n = _z = A;
        At_498B0(); return;
    }

    private void At_498B0()
    {
        R[(byte)(0x71 + X)] = A;
        R[0x57E + X] = A;
        Back();
        return;
    }

    private void EnemyInitRoutinesTinsuit_498B6()
    {
        C = (R[(byte)(0x71 + X)] & 0x80) != 0;
        R[(byte)(0x71 + X)] = (byte)(R[(byte)(0x71 + X)] << 1);
        _n = _z = R[(byte)(0x71 + X)];
        Back();
        return;
    }

    private void At_498B9()
    {
        From(0x98BB); At_4BEF6(); if (_to != 0x98BB) return;
        A = R[0x44C + X];
        _n = _z = A;
        if (A == 0) goto L98C6;
        R[0x44C + X]--;
        _n = _z = R[0x44C + X];
        if (R[0x44C + X] != 0) goto L98C9;
    L98C6:
        At_4995A();
        return;
    L98C9:
        A &= 0x07;
        _n = _z = A;
        if (A != 0) goto L98D9;
        A = R[(byte)(0x77 + X)];
        _n = _z = A;
        if (A == 0) goto L98D9;
        if (A < 0x80) goto L98D7;
        R[(byte)(0x77 + X)]++;
        R[(byte)(0x77 + X)]++;
    L98D7:
        R[(byte)(0x77 + X)]--;
        _n = _z = R[(byte)(0x77 + X)];
    L98D9:
        From(0x98DB); At_7EA14(); if (_to != 0x98DB) return;
        if (!C) goto L98E9;
        A = R[(byte)(0x30 + X)];
        A &= 0xF0;
        R[(byte)(0x30 + X)] = A;
        A = 0xFF;
        _n = _z = A;
        R[0x584 + X] = A;
    L98E9:
        At_49940();
        return;
    }

    private void EnemyRoutines1DrippingColumn_498EC()
    {
        A = R[0x00];
        C = false;
        Add(0x0E);
        R[0x00] = A;
        X = 0x18;
        _n = _z = X;
        At_7F0D7();
        return;
    }

    private void At_498F8()
    {
        From(0x98FA); At_7EA1C(); if (_to != 0x98FA) return;
        Y = 0x02;
        A = R[0x44C + X];
        _n = _z = A;
        if (A != 0) goto L9903;
        Y++;
        _n = _z = Y;
    L9903:
        Write(0x6EBE, Y);
        if (!C) { At_49940(); return; }
        Y = A;
        _n = _z = Y;
        if (Y != 0) goto L993C;
        From(0x990D); At_4B869(); if (_to != 0x990D) return;
        if (C) goto L993C;
        X = R[0x00];
        Y = R[0x10];
        C = (R[(byte)(0xC2 + X)] & 0x80) != 0;
        R[(byte)(0xC2 + X)] = (byte)(R[(byte)(0xC2 + X)] << 1);
        A = 0x04;
        R[(byte)(0xA1 + X)] = A;
        A = R[0x030 + Y];
        A &= 0xF0;
        R[(byte)(0x2A + X)] = A;
        A = 0xE0;
        R[0x57E + X] = A;
        A = R[0x054 + Y];
        R[(byte)(0x4E + X)] = A;
        A = R[0x042 + Y];
        _n = _z = A;
        R[(byte)(0x3C + X)] = A;
        From(0x9932); DetermineEnemyFacingDirectionRelativeToLink_7DC91(); if (_to != 0x9932) return;
        A = Read(0x9C80 + Y);
        R[(byte)(0x71 + X)] = A;
        X = R[0x10];
        _n = _z = X;
        if (X < 0x80) { At_4995A(); return; }
    L993C:
        A = 0xF2;
        _n = _z = A;
        if (A != 0) { At_4995C(); return; }
        At_49940(); return;
    }

    private void At_49940()
    {
        R[0x584 + X]++;
        _n = _z = R[0x584 + X];
        At_49943(); return;
    }

    private void At_49943()
    {
        From(0x9945); At_7DED4(); if (_to != 0x9945) return;
        A = R[0xCA];
        A &= 0xFC;
        _n = _z = A;
        if (A == 0) goto L995F;
        A &= 0xF0;
        _n = _z = A;
        if (A != 0) { At_4995A(); return; }
        Y = R[(byte)(0x87 + X)];
        C = Y >= 0x06;
        _n = _z = (byte)(Y - 0x06);
        if (Y == 0x06) { At_4995E(); return; }
        C = Y >= 0x08;
        _n = _z = (byte)(Y - 0x08);
        if (Y == 0x08) { At_4995E(); return; }
        At_4995A(); return;
    L995F:
        From(0x9961); Code996A_4996A(); if (_to != 0x9961) return;
        From(0x9964); At_7E48A(); if (_to != 0x9964) return;
        At_7E3B9();
        return;
    }

    private void At_4995A()
    {
        A = 0x00;
        _n = _z = A;
        At_4995C(); return;
    }

    private void At_4995C()
    {
        R[(byte)(0x87 + X)] = A;
        At_4995E(); return;
    }

    private void At_4995E()
    {
        Back();
        return;
    }

    private void Code996A_4996A()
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
        A |= Read(0x9967 + Y);
        Y = R[(byte)(0x97 + X)];
        R[0x202 + Y] = A;
        A = Pull();
        _n = _z = A;
        R[0x201 + Y] = A;
        Go(Word(0x0E));
        return;
    }

    private void At_4999F()
    {
        Y = R[0x44C + X];
        C = Y >= 0x50;
        if (Y >= 0x50) goto L99BE;
        A = 0x01;
        if (Y >= 0x38) goto L99AD;
        A = (byte)(A << 1);
    L99AD:
        C = Y >= 0x1C;
        if (Y >= 0x1C) goto L99B2;
        C = (A & 0x80) != 0;
        A = (byte)(A << 1);
    L99B2:
        A &= R[0x12];
        if (A == 0) goto L99BE;
        Y = R[(byte)(0x97 + X)];
        A = 0xF8;
        _n = _z = A;
        R[0x200 + Y] = A;
        Back();
        return;
    L99BE:
        Y = R[(byte)(0x97 + X)];
        X = 0x01;
        A = R[0x12];
        A &= 0x04;
        if (A != 0) goto L99CA;
        X = 0x41;
    L99CA:
        A = X;
        R[0x202 + Y] = A;
        X = R[0x10];
        _n = _z = X;
        At_499D0(); return;
    }

    private void At_499D0()
    {
        Back();
        return;
    }

    private void EnemyRoutinesBubbleSlowFast_499D1()
    {
        From(0x99D3); EnemyStopsWhenHit_7DA02(); if (_to != 0x99D3) return;
        From(0x99D6); SimpleHorizontalMovement_7DEB8(); if (_to != 0x99D6) return;
        From(0x99D9); SimpleVerticalMovement_7DEC8(); if (_to != 0x99D9) return;
        From(0x99DC); At_7DE3D(); if (_to != 0x99DC) return;
        A = R[(byte)(0xA8 + X)];
        A &= 0x10;
        _n = _z = A;
        if (A == 0) { At_499F0(); return; }
        A = R[0x773];
        _n = _z = A;
        At_499E6(); return;
    }

    private void At_499E6()
    {
        C = true;
        Sub(0x01);
        _n = _z = A;
        if (C) goto L99ED;
        A = 0x00;
        _n = _z = A;
    L99ED:
        R[0x773] = A;
        At_499F0(); return;
    }

    private void At_499F0()
    {
        A = R[0x74F];
        A |= 0x80;
        _n = _z = A;
        R[0x74F] = A;
        From(0x99FA); LinkCollisionDetection_7D6C1(); if (_to != 0x99FA) return;
        A = R[0xC9];
        A &= 0x0C;
        _n = _z = A;
        if (A != 0) goto L9A07;
        A = R[(byte)(0xA8 + X)];
        A &= 0x03;
        _n = _z = A;
        if (A == 0) goto L9A0D;
    L9A07:
        From(0x9A09); ChangeEnemyFacingDirectionAndXVelocity_7E8EB(); if (_to != 0x9A09) return;
        From(0x9A0C); SimpleHorizontalMovement_7DEB8(); if (_to != 0x9A0C) return;
    L9A0D:
        A = R[0xC9];
        A &= 0xF0;
        if (A != 0) goto L9A19;
        A = R[(byte)(0xA8 + X)];
        A &= 0x0C;
        _n = _z = A;
        if (A == 0) goto L9A27;
    L9A19:
        A = R[0x57E + X];
        A ^= 0xFF;
        C = false;
        Add(0x01);
        _n = _z = A;
        R[0x57E + X] = A;
        From(0x9A26); SimpleVerticalMovement_7DEC8(); if (_to != 0x9A26) return;
    L9A27:
        Back();
        return;
    }

    private void EnemyInitRoutinesGenerator_49A28()
    {
        Y = 0x05;
    L9A2A:
        C = Y >= R[0x10];
        if (Y == R[0x10]) goto L9A3A;
        A = R[0x0B6 + Y];
        if (A == 0) goto L9A3A;
        A = R[0x0A1 + Y];
        C = A >= R[(byte)(0xA1 + X)];
        if (A == R[(byte)(0xA1 + X)]) goto L9A3E;
    L9A3A:
        Y--;
        _n = _z = Y;
        if (Y < 0x80) goto L9A2A;
        Back();
        return;
    L9A3E:
        A = Y;
        X = A;
        _n = _z = X;
        From(0x9A42); At_7DD3D(); if (_to != 0x9A42) return;
        X = R[0x10];
        _n = _z = X;
        Back();
        return;
    }

    private void At_49A46()
    {
        A = R[0x12];
        C = (A & 1) != 0;
        A = (byte)(A >> 1);
        _n = _z = A;
        if (C) goto L9A72;
        From(0x9A4D); SpawnNewProjectile_7DBCE(); if (_to != 0x9A4D) return;
        if (C) goto L9A72;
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
        A = 0x10;
        _n = _z = A;
        R[0x077 + Y] = A;
    L9A72:
        Back();
        return;
    }

    private void EnemyInitRoutinesCrystalSlotAndCrystal_49A73()
    {
        X = 0x03;
        _n = _z = X;
        From(0x9A77); At_7C2A6(); if (_to != 0x9A77) return;
        X = R[0x10];
        C = A >= 0x00;
        if (A != 0x00) goto L9A82;
        A = 0x15;
        R[(byte)(0xA1 + X)] = A;
    L9A82:
        A = 0x62;
        R[(byte)(0x2A + X)] = A;
        A = 0x7C;
        _n = _z = A;
        R[(byte)(0x4E + X)] = A;
        Back();
        return;
    }

    private void EnemyRoutinesCrystal_49A8B()
    {
        A = R[0xC9];
        A &= 0x08;
        _n = _z = A;
        if (A != 0) goto L9AA9;
        Y = R[(byte)(0x91 + X)];
        A = R[(byte)(0x2A + X)];
        R[0x200 + Y] = A;
        A = 0x3D;
        R[0x201 + Y] = A;
        A = R[0x12];
        A &= 0x03;
        R[0x202 + Y] = A;
        A = R[0xCD];
        _n = _z = A;
        R[0x203 + Y] = A;
    L9AA9:
        Back();
        return;
    }

    private void EnemyRoutinesCrystalSlot_49AD4()
    {
        From(0x9AD6); At_49B95(); if (_to != 0x9AD6) return;
        A = R[(byte)(0x81 + X)];
        _n = _z = A;
        if (A == 0) goto L9ADE;
        From(0x9ADD); EnemyRoutinesCrystal_49A8B(); if (_to != 0x9ADD) return;
    L9ADE:
        A = R[(byte)(0xAF + X)];
        _n = _z = A;
        From(0x9AE2);
        PullAddrFromTableFollowingThisJSRWithIndexOfAThe_7D385();
        return;
    }

    private void RelatedToPlacingCrystalOntoStatue_49AEB()
    {
        A = R[0xC9];
        _n = _z = A;
        if (A != 0) goto L9B2A;
        A = R[0x794];
        _n = _z = A;
        if (A == 0) goto L9B2A;
        From(0x9AF6); At_7E4D9(); if (_to != 0x9AF6) return;
        A = R[(byte)(0xA8 + X)];
        A &= 0x10;
        _n = _z = A;
        if (A == 0) goto L9B2A;
        A = R[0xA7];
        A &= 0x04;
        _n = _z = A;
        if (A == 0) goto L9B2A;
        R[(byte)(0xAF + X)]++;
        R[0xDE]++;
        A = 0x03;
        R[0x80] = A;
        A = 0xA0;
        R[(byte)(0x2A + X)] = A;
        R[0x794]--;
        A = 0x08;
        R[0xEF] = A;
        A = 0x80;
        R[0xEB] = A;
        A = R[0x706];
        if (A == 0) goto L9B22;
        C = false;
        AddOnly(0x02);
    L9B22:
        C = true;
        Add(R[0x56C]);
        Y = A;
        _n = _z = Y;
        Write(0x078C + Y, A);
    L9B2A:
        Back();
        return;
    }

    private void CrystalFlyingUp_49B2B()
    {
        R[(byte)(0x2A + X)]--;
        A = R[(byte)(0x2A + X)];
        R[(byte)(0x81 + X)] = A;
        C = A >= 0x62;
        _n = _z = (byte)(A - 0x62);
        if (A != 0x62) goto L9B46;
        R[0x767] = A;
        R[(byte)(0xAF + X)]++;
        A = 0x40;
        R[0xEB] = A;
        A = 0x02;
        R[0xEC] = A;
        A = 0x00;
        _n = _z = A;
        R[0x70] = A;
    L9B46:
        Back();
        return;
    }

    private void At_49B47()
    {
        Y = R[0x7FB];
        _n = _z = Y;
        if (Y != 0) goto L9B55;
        Y--;
        R[0x70C] = Y;
        R[0x70D] = Y;
        R[(byte)(0xAF + X)]++;
        _n = _z = R[(byte)(0xAF + X)];
    L9B55:
        Back();
        return;
    }

    private void At_49B56()
    {
        A = R[0x70C];
        A |= R[0x70D];
        _n = _z = A;
        if (A != 0) { At_49B88(); return; }
        R[0xDE] = A;
        A = R[0x771];
        C = true;
        Sub(R[0x776]);
        R[0x756] = A;
        A = R[0x770];
        Sub(R[0x775]);
        R[0x755] = A;
        Y = R[(byte)(0xBC + X)];
        Y++;
        A = 0xD5;
        Write(Word(0xD6) + Y, A);
        A = 0x15;
        R[(byte)(0xA1 + X)] = A;
        X = 0x02;
        R[0xEB] = X;
        X++;
        _n = _z = X;
        From(0x9B85); SetItemRAMBitTo0Bits03_7C295(); if (_to != 0x9B85) return;
        At_49B86(); return;
    }

    private void At_49B86()
    {
        X = R[0x10];
        _n = _z = X;
        At_49B88(); return;
    }

    private void At_49B88()
    {
        Back();
        return;
    }

    private void At_49B95()
    {
        A = R[0x767];
        _n = _z = A;
        if (A == 0) goto L9BCC;
        R[0x767]--;
        Y = 0x07;
    L9B9F:
        A = Read(0x9B8D + Y);
        R[0x302 + Y] = A;
        Y--;
        if (Y < 0x80) goto L9B9F;
        A = R[0x767];
        if (A != 0) goto L9BBE;
        A = Read(0x7936);
        R[0x306] = A;
        A = Read(0x7938);
        R[0x308] = A;
        A = Read(0x7937);
        if (A != 0) goto L9BC4;
    L9BBE:
        A &= 0x03;
        Y = A;
        A = Read(0x9B89 + Y);
    L9BC4:
        R[0x307] = A;
        A = 0x07;
        _n = _z = A;
        R[0x301] = A;
    L9BCC:
        Back();
        return;
    }

    private void EnemyRoutinesEnergyBallShooterLeftRight_49BDD()
    {
        A = R[0x12];
        A &= 0x1F;
        A |= R[0xC9];
        _n = _z = A;
        if (A != 0) { At_49C3E(); return; }
        At_49BE5(); return;
    }

    private void At_49BE5()
    {
        From(0x9BE7); SpawnNewProjectile_7DBCE(); if (_to != 0x9BE7) return;
        if (C) { At_49C3E(); return; }
        R[0x05] = Y;
        A = R[(byte)(0x60 + X)];
        _n = _z = A;
        Push(A);
        From(0x9BF1); DetermineEnemyFacingDirectionRelativeToLink_7DC91(); if (_to != 0x9BF1) return;
        A = Pull();
        R[(byte)(0x60 + X)] = A;
        Y++;
        A = Y;
        Y = R[0x05];
        C = A >= R[(byte)(0x60 + X)];
        if (A != R[(byte)(0x60 + X)]) goto L9C3F;
        R[0x066 + Y] = A;
        A = R[0x0F];
        if (A < 0x80) goto L9C06;
        A ^= 0xFF;
    L9C06:
        Sub(0x14);
        A = (byte)(A >> 1);
        A = (byte)(A >> 1);
        A = (byte)(A >> 1);
        A = (byte)(A >> 1);
        C = A >= 0x08;
        if (A >= 0x08) goto L9C3F;
        X = A;
        A = Read(0x9BD5 + X);
        R[0x584 + Y] = A;
        A = Read(0x9BCD + X);
        X = R[(byte)(0x66 + Y)];
        X--;
        if (X == 0) goto L9C21;
        A ^= 0xFF;
    L9C21:
        R[0x077 + Y] = A;
        X = R[0x10];
        A = R[(byte)(0x2A + X)];
        Add(0x05);
        R[0x030 + Y] = A;
        A = R[(byte)(0x4E + X)];
        Add(0x04);
        R[0x054 + Y] = A;
        A = R[(byte)(0x3C + X)];
        R[0x042 + Y] = A;
        A = 0x01;
        _n = _z = A;
        R[0x087 + Y] = A;
        At_49C3E(); return;
    L9C3F:
        A = 0x00;
        _n = _z = A;
        R[0x087 + Y] = A;
        Back();
        return;
    }

    private void At_49C3E()
    {
        Back();
        return;
    }

    private void At_49C45()
    {
        R[0x00] = A;
        Y = 0x00;
        A = R[(byte)(0xC2 + X)];
        C = false;
    L9C4C:
        Sub(R[0x00]);
        Y++;
        if (C) goto L9C4C;
        X = 0x1C;
        A = 0x70;
        R[0x00] = A;
    L9C57:
        A = 0x70;
        Y--;
        if (Y >= 0x80) goto L9C5E;
        A = 0x6E;
    L9C5E:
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
        if (X < 0x80) goto L9C57;
        X = R[0x10];
        _n = _z = X;
        Back();
        return;
    }

    private void EnemyRoutinesIronKnuckle_49C8C()
    {
        From(0x9C8E); Display_7EF11(); if (_to != 0x9C8E) return;
        A = R[(byte)(0xA1 + X)];
        C = A >= 0x18;
        if (A >= 0x18) goto L9C97;
        A = 0x1A;
    L9C97:
        R[0xDF] = A;
        A = R[(byte)(0x81 + X)];
        _n = _z = A;
        if (A == 0) goto L9CE3;
        A &= 0x01;
        if (A != 0) goto L9CC6;
        A = R[0xDF];
        C = A >= 0x1A;
        _n = _z = (byte)(A - 0x1A);
        if (A != 0x1A) goto L9CC3;
        From(0x9CA9); SpawnNewProjectile_7DBCE(); if (_to != 0x9CA9) return;
        if (C) goto L9CC3;
        A = 0x05;
        R[0x087 + Y] = A;
        A = R[(byte)(0x81 + X)];
        C = (A & 1) != 0;
        A = (byte)(A >> 1);
        A &= 0x01;
        X = A;
        A = Read(0x9C82 + X);
        X = R[0x10];
        Add(R[(byte)(0x2A + X)]);
        _n = _z = A;
        R[0x030 + Y] = A;
        if (_z != 0) goto L9CDF;
    L9CC3:
        From(0x9CC5); At_7E563(); if (_to != 0x9CC5) return;
    L9CC6:
        A = R[0x504 + X];
        _n = _z = A;
        if (A != 0) goto L9CDC;
        R[(byte)(0x81 + X)]++;
        A = R[(byte)(0x81 + X)];
        C = A >= 0x03;
        if (A == 0x03) goto L9CDF;
        C = A >= 0x05;
        if (A >= 0x05) goto L9CDF;
        A = 0x10;
        _n = _z = A;
        R[0x504 + X] = A;
    L9CDC:
        goto L9CE3;
    L9CDF:
        A = 0x00;
        _n = _z = A;
        R[(byte)(0x81 + X)] = A;
    L9CE3:
        From(0x9CE5); At_7E617(); if (_to != 0x9CE5) return;
        From(0x9CE8); At_7EA32(); if (_to != 0x9CE8) return;
        Y = 0x01;
        X++;
        _n = _z = X;
        From(0x9CEE); At_7F27D(); if (_to != 0x9CEE) return;
        X = R[0x10];
        A = R[(byte)(0x1A + X)];
        C = A >= 0x02;
        _n = _z = (byte)(A - 0x02);
        if (A < 0x02) goto L9CFA;
        At_7DD3D();
        return;
    L9CFA:
        A = R[0xC9];
        A &= 0xFC;
        _n = _z = A;
        if (A == 0) goto L9D0C;
        A = R[(byte)(0xA8 + X)];
        A &= 0x0F;
        _n = _z = A;
        R[(byte)(0xA8 + X)] = A;
        From(0x9D08); At_7DE6C(); if (_to != 0x9D08) return;
        goto L9D15;
    L9D0C:
        From(0x9D0E); At_7E48B(); if (_to != 0x9D0E) return;
        From(0x9D11); SwordHitDetectionMaybeProbablyPartOfItAtLeast_7E677(); if (_to != 0x9D11) return;
        From(0x9D14); At_7E4D9(); if (_to != 0x9D14) return;
    L9D15:
        From(0x9D17); LinkCollisionDetection_7D6C1(); if (_to != 0x9D17) return;
        From(0x9D1A); Gravity_7DEBE(); if (_to != 0x9D1A) return;
        A = R[(byte)(0xA8 + X)];
        A &= 0x04;
        _n = _z = A;
        if (A == 0) goto L9D24;
        From(0x9D23); FloorYPosition_7DAC1(); if (_to != 0x9D23) return;
    L9D24:
        From(0x9D26); At_49E17(); if (_to != 0x9D26) return;
        A = R[0x40E + X];
        if (A != 0x02) goto L9D38;
        A = R[0x51B + X];
        A &= 0x03;
        A |= 0x04;
        R[0x401 + X] = A;
    L9D38:
        A = R[(byte)(0xA1 + X)];
        if (A < 0x18) goto L9D44;
        A = R[0xC9];
        A &= 0x0C;
        if (A != 0) goto L9D4F;
    L9D44:
        A = R[(byte)(0x2A + X)];
        C = true;
        Sub(R[0x29]);
        if (!C) goto L9D4F;
        C = A >= 0x2A;
        if (A < 0x2A) goto L9D52;
    L9D4F:
        goto L9DEE;
    L9D52:
        A = R[0xF5];
        _n = _z = A;
        At_49D54(); return;
    L9DEE:
        A = R[(byte)(0xAF + X)];
        C = (A & 1) != 0;
        A = (byte)(A >> 1);
        if (C) goto L9E03;
        A = R[0x504 + X];
        _n = _z = A;
        if (A != 0) goto L9DFB;
        From(0x9DFA); At_49E0F(); if (_to != 0x9DFA) return;
    L9DFB:
        Y = R[(byte)(0x60 + X)];
        A = Read(0x9C7F + Y);
        _n = _z = A;
        R[(byte)(0x71 + X)] = A;
        Back();
        return;
    L9E03:
        A = 0x00;
        R[(byte)(0x71 + X)] = A;
        A = R[0x504 + X];
        _n = _z = A;
        if (A != 0) { At_49E16(); return; }
        From(0x9E0E); ChangeEnemyFacingDirectionAndXVelocity_7E8EB(); if (_to != 0x9E0E) return;
        At_49E0F(); return;
    }

    private void At_49D54()
    {
        A &= 0x40;
        if (A == 0) goto L9D67;
        Y = R[0xDF];
        A = R[0x51B + X];
        A &= Read(0x9C65 + Y);
        if (A == 0) goto L9D67;
        A = R[0x17];
        R[0x444 + X] = A;
    L9D67:
        A = R[0x29];
        C = A >= R[(byte)(0x2A + X)];
        _n = _z = (byte)(A - R[(byte)(0x2A + X)]);
        if (A == R[(byte)(0x2A + X)]) goto L9D7B;
        Y = 0x01;
        C = false;
        Add(0x0A);
        C = A >= R[(byte)(0x2A + X)];
        if (A < R[(byte)(0x2A + X)]) goto L9D77;
        Y--;
    L9D77:
        A = Y;
        _n = _z = A;
        R[0x444 + X] = A;
    L9D7B:
        From(0x9D7D); DetermineEnemyFacingDirectionRelativeToLink_7DC91(); if (_to != 0x9D7D) return;
        A = Read(0x9C80 + Y);
        C = (A & 0x80) != 0;
        A = (byte)(A << 1);
        R[(byte)(0x71 + X)] = A;
        Y = R[0xDF];
        A = R[0x0F];
        Add(Read(0x9C6C + Y));
        T = Read(0x9C70 + Y);
        C = A >= T;
        _n = _z = (byte)(A - T);
        if (!C) { At_49D91(); return; }
        Back();
        return;
    }

    private void At_49D91()
    {
        Y = R[0x70];
        if (Y != 0) goto L9D9F;
        Y = 0x08;
        A = R[0x12];
        A &= 0x40;
        if (A != 0) goto L9D9F;
        Y = 0xF8;
    L9D9F:
        R[(byte)(0x71 + X)] = Y;
        A = Y;
        Y = R[0xDF];
        C = Y >= 0x1A;
        if (Y == 0x1A) goto L9DAD;
        Y = R[0x479];
        if (Y != 0) goto L9DB0;
    L9DAD:
        C = (A & 0x80) != 0;
        A = (byte)(A << 1);
        _c = (R[(byte)(0x71 + X)] & 1) != 0;
        R[(byte)(0x71 + X)] = (byte)(R[(byte)(0x71 + X)] >> 1 | (C ? 0x80 : 0));
        C = _c;
    L9DB0:
        A = R[(byte)(0x81 + X)];
        _n = _z = A;
        if (A != 0) goto L9DED;
        A = R[0x401 + X];
        if (A == 0) goto L9DBF;
        R[0x401 + X]--;
        goto L9DD2;
    L9DBF:
        A = 0x3F;
        R[(byte)(0xAF + X)]++;
        A &= R[(byte)(0xAF + X)];
        _n = _z = A;
        if (A != 0) goto L9DED;
        A = R[0x51B + X];
        A &= 0x0F;
        if (A != 0) goto L9DD2;
        A = 0xE0;
        R[(byte)(0xAF + X)] = A;
    L9DD2:
        Y = 0x01;
        A = R[0x51B + X];
        C = (A & 1) != 0;
        A = (byte)(A >> 1);
        if (C) goto L9DE0;
        A &= 0x02;
        Y = A;
        Y++;
        if (Y != 0) goto L9DE6;
    L9DE0:
        A = R[0x17];
        if (A != 0) goto L9DE6;
        Y++;
        Y++;
    L9DE6:
        R[(byte)(0x81 + X)] = Y;
        A = 0x18;
        _n = _z = A;
        R[0x504 + X] = A;
    L9DED:
        Back();
        return;
    }

    private void At_49E0F()
    {
        A = 0x50;
        R[0x504 + X] = A;
        R[(byte)(0xAF + X)]++;
        _n = _z = R[(byte)(0xAF + X)];
        At_49E16(); return;
    }

    private void At_49E16()
    {
        Back();
        return;
    }

    private void At_49E17()
    {
        A = R[0x43E + X];
        _n = _z = A;
        if (A == 0) { At_49E2C(); return; }
        R[0x43E + X]--;
        _n = _z = R[0x43E + X];
        if (R[0x43E + X] < 0x80) goto L9E27;
        R[0x43E + X]++;
        R[0x43E + X]++;
        _n = _z = R[0x43E + X];
    L9E27:
        R[(byte)(0x71 + X)] = A;
        From(0x9E2B); At_7EA32(); if (_to != 0x9E2B) return;
        At_49E2C(); return;
    }

    private void At_49E2C()
    {
        A = R[(byte)(0xA8 + X)];
        A &= 0x03;
        _n = _z = A;
        if (A != 0) { At_49E16(); return; }
        SimpleHorizontalMovement_7DEB8();
        return;
    }

    private void EnemyRoutines1IronKnuckle_49E45()
    {
        A = R[0x444 + X];
        Y = 0x00;
        C = (A & 0x80) != 0;
        A = (byte)(A << 1);
        if (A != 0) goto L9E4F;
        Y = 0x08;
    L9E4F:
        A = R[(byte)(0xA8 + X)];
        A &= 0x04;
        if (A == 0) goto L9E6C;
        A = R[(byte)(0x71 + X)];
        if (A == 0) goto L9E6C;
        if (A < 0x80) goto L9E5D;
        A ^= 0xFF;
    L9E5D:
        C = A >= 0x0F;
        A = 0x08;
        if (!C) goto L9E64;
        C = (A & 1) != 0;
        A = (byte)(A >> 1);
    L9E64:
        A &= R[0x12];
        if (A != 0) goto L9E6C;
        Y++;
        Y++;
        Y++;
        Y++;
    L9E6C:
        A = Y;
        Y = R[(byte)(0x91 + X)];
        X = A;
        _n = _z = X;
        From(0x9E72); At_7F1F4(); if (_to != 0x9E72) return;
        From(0x9E75); At_7F0D7(); if (_to != 0x9E75) return;
        A = R[0xC9];
        _n = _z = A;
        if (A != 0) { At_49E16(); return; }
        A = R[(byte)(0x81 + X)];
        _n = _z = A;
        if (A == 0) { At_49E16(); return; }
        R[0x06] = A;
        X = A;
        A = R[0x00];
        AddOnly(Read(0x9E40 + X));
        R[0x00] = A;
        A = R[0x02];
        C = (A & 1) != 0;
        A = (byte)(A >> 1);
        if (!C) goto L9E91;
        X++;
        X++;
        X++;
        X++;
    L9E91:
        A = Read(0x9E38 + X);
        X = R[0x10];
        R[0x07] = Y;
        Y = R[0x504 + X];
        C = Y >= 0x03;
        if (Y < 0x03) goto L9EA4;
        C = Y >= 0x0D;
        if (Y >= 0x0D) goto L9EA4;
        C = (A & 0x80) != 0;
        A = (byte)(A << 1);
    L9EA4:
        Add(R[0x01]);
        R[0x01] = A;
        Y = R[0x07];
        X = R[0x06];
        C = X >= 0x04;
        if (X != 0x04) goto L9EB6;
        A = R[0x03];
        A |= 0x80;
        R[0x03] = A;
    L9EB6:
        A = Read(0x9E34 + X);
        X = A;
        _n = _z = X;
        At_49EBA(); return;
    }

    private void At_49EBA()
    {
        At_7F0D7();
        return;
    }

    private void EnemyRoutinesTinsuitGenerator_49EC1()
    {
        From(0x9EC3); EnemyRoutinesMauGenerator_4B861(); if (_to != 0x9EC3) return;
        if (C) goto L9EDF;
        X = R[0x00];
        A = 0xB0;
        R[(byte)(0x2A + X)] = A;
        A = 0x0C;
        R[(byte)(0xA1 + X)] = A;
        A = R[0x51B + X];
        A &= 0x02;
        Add(R[(byte)(0x60 + X)]);
        Y = A;
        A = Read(0x9EBC + Y);
        R[(byte)(0x71 + X)] = A;
        X = R[0x10];
        _n = _z = X;
    L9EDF:
        Back();
        return;
    }

    private void CodeRts2_4AAAD()
    {
        Back();
        return;
    }

    private void EnemyRoutinesFallingBlockGenerator_4AB98()
    {
        A = R[0xC9];
        _n = _z = A;
        if (A != 0) goto LABE8;
        A = R[0x10];
        Push(A);
        A = R[0x12];
        A &= 0x0F;
        if (A != 0) goto LABE4;
        X = 0x05;
    LABA7:
        A = R[(byte)(0xB6 + X)];
        if (A == 0) goto LABB0;
    LABAB:
        X--;
        if (X < 0x80) goto LABA7;
        if (X >= 0x80) goto LABE4;
    LABB0:
        A = R[0x51B + X];
        A &= 0xF0;
        C = A >= 0x60;
        if (A < 0x60) goto LABAB;
        R[(byte)(0x4E + X)] = A;
        R[(byte)(0xB6 + X)]++;
        A = 0x09;
        R[(byte)(0xA1 + X)] = A;
        A = 0xFF;
        R[(byte)(0xBC + X)] = A;
        R[(byte)(0xC2 + X)] = A;
        A = 0x1F;
        R[(byte)(0x2A + X)] = A;
        A = 0x01;
        _n = _z = A;
        R[(byte)(0x1A + X)] = A;
        R[(byte)(0x3C + X)] = A;
        From(0xABD3); At_7DAC7(); if (_to != 0xABD3) return;
        R[(byte)(0xAF + X)] = A;
        R[0x10] = X;
        From(0xABDA); At_7EA32(); if (_to != 0xABDA) return;
        A = R[(byte)(0xA8 + X)];
        A &= 0x04;
        _n = _z = A;
        if (A == 0) goto LABE4;
        From(0xABE3); At_7DD3D(); if (_to != 0xABE3) return;
    LABE4:
        A = Pull();
        R[0x10] = A;
        X = A;
        _n = _z = X;
    LABE8:
        Back();
        return;
    }

    private void EnemyRoutinesFallingBlock_4ABE9()
    {
        A = 0x00;
        R[0x40E + X] = A;
        A = R[(byte)(0xAF + X)];
        _n = _z = A;
        if (A == 0) goto LAC00;
        R[(byte)(0x2A + X)]++;
        R[(byte)(0xAF + X)]++;
        C = A >= 0x10;
        _n = _z = (byte)(A - 0x10);
        if (A != 0x10) goto LABFD;
        RemoveEnemyOrItem_7DD47();
        return;
    LABFD:
        Display_7EF11();
        return;
    LAC00:
        From(0xAC02); Gravity_7DEBE(); if (_to != 0xAC02) return;
        From(0xAC05); At_7EA32(); if (_to != 0xAC05) return;
        From(0xAC08); SwordHitDetectionMaybeProbablyPartOfItAtLeast_7E677(); if (_to != 0xAC08) return;
        From(0xAC0B); At_7E4D9(); if (_to != 0xAC0B) return;
        A = R[(byte)(0xA8 + X)];
        A &= 0x30;
        if (A == 0) goto LAC1F;
        A &= 0x10;
        _n = _z = A;
        if (A == 0) goto LAC19;
        From(0xAC18); LinkHitRoutine_7E2EF(); if (_to != 0xAC18) return;
    LAC19:
        R[(byte)(0xAF + X)]++;
        A = 0x04;
        R[0xED] = A;
    LAC1F:
        A = R[(byte)(0xA8 + X)];
        A &= 0x04;
        _n = _z = A;
        if (A == 0) goto LABFD;
        A = 0x02;
        _n = _z = A;
        R[0xED] = A;
        From(0xAC2B); RemoveEnemyOrItem_7DD47(); if (_to != 0xAC2B) return;
        Y = R[0x44B];
        A = Read(0x851E);
        Write(Word(0xDA) + Y, A);
        A = R[(byte)(0x2A + X)];
        A &= 0xF8;
        R[0x02] = A;
        A = R[(byte)(0x4E + X)];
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
        X = R[0x10];
        A = R[(byte)(0x3C + X)];
        A &= 0x01;
        A = (byte)(A << 1);
        C = (A & 0x80) != 0;
        A = (byte)(A << 1);
        A |= R[0x00];
        X = R[0x301];
        R[0x302 + X] = A;
        Push(A);
        A = R[0x01];
        R[0x303 + X] = A;
        Add(0x20);
        R[0x308 + X] = A;
        A = Pull();
        Add(0x00);
        R[0x307 + X] = A;
        A = 0x02;
        R[0x304 + X] = A;
        R[0x309 + X] = A;
        A = 0xBA;
        R[0x305 + X] = A;
        A = 0xBC;
        R[0x306 + X] = A;
        A = 0xBB;
        R[0x30A + X] = A;
        A = 0xBD;
        R[0x30B + X] = A;
        A = 0xFF;
        R[0x30C + X] = A;
        A = X;
        Add(0x0A);
        R[0x301] = A;
        X = R[0x10];
        _n = _z = X;
        Back();
        return;
    }

    private void At_4ACA2()
    {
        X = 0xC0;
        A = R[0x02];
        A ^= 0x03;
        _n = _z = A;
        R[0x02] = A;
        At_7F0D7();
        return;
    }

    private void At_4ACAD()
    {
        A = R[0x29];
        Sub(0x24);
        R[(byte)(0x2A + X)] = A;
        Y = R[0x5F];
        A = R[0x72C];
        Add(Read(0xACD0 + Y));
        R[(byte)(0x4E + X)] = A;
        A = R[0x72A];
        Add(0x00);
        R[(byte)(0x3C + X)] = A;
        A = Read(0xACD2 + Y);
        _n = _z = A;
        R[(byte)(0x71 + X)] = A;
        From(0xACCB); At_7DAC7(); if (_to != 0xACCB) return;
        R[(byte)(0xAF + X)] = A;
        DetermineEnemyFacingDirectionRelativeToLink_7DC91();
        return;
    }

    private void At_4ACDA()
    {
        goto LACDA;
    LACD9:
        Back();
        return;
    LACDA:
        A = R[0xC9];
        A &= 0x0C;
        _n = _z = A;
        if (A == 0) goto LACE8;
        A = R[0x5C9];
        _n = _z = A;
        if (A != 0) goto LACD9;
        From(0xACE7); At_4ACAD(); if (_to != 0xACE7) return;
    LACE8:
        From(0xACEA); EnemyStopsWhenHit_7DA02(); if (_to != 0xACEA) return;
        A = R[(byte)(0xAF + X)];
        A &= 0x01;
        Y = A;
        A = R[0x57E + X];
        C = false;
        Add(Read(0xACD5 + Y));
        R[0x57E + X] = A;
        T = Read(0xACD7 + Y);
        C = A >= T;
        _n = _z = (byte)(A - T);
        if (_z != 0) goto LAD01;
        R[(byte)(0xAF + X)]++;
        _n = _z = R[(byte)(0xAF + X)];
    LAD01:
        From(0xAD03); SimpleVerticalMovement_7DEC8(); if (_to != 0xAD03) return;
        From(0xAD06); SimpleHorizontalMovement_7DEB8(); if (_to != 0xAD06) return;
        From(0xAD09); At_7DE40(); if (_to != 0xAD09) return;
        LinkCollisionDetection_7D6C1();
        return;
    }

    private void At_4AD0D()
    {
        A = R[0x44C + X];
        if (A == 0) goto LAD17;
        R[0x44C + X]--;
        _n = _z = R[0x44C + X];
        if (R[0x44C + X] < 0x80) { RelatedToHelmetheadMaybe1_4AD90(); return; }
    LAD17:
        A = X;
        C = false;
        Add(0x06);
        X = A;
        _n = _z = X;
        From(0xAD1E); ChangeEnemyFacingDirectionAndXVelocity_7E8EB(); if (_to != 0xAD1E) return;
        X = R[0x10];
        A = 0x80;
        _n = _z = A;
        R[0x44C + X] = A;
        RelatedToHelmetheadMaybe1_4AD90();
        return;
    }

    private void RelatedToHelmetheadMaybe0_4AD29()
    {
        A = R[0x44C + X];
        _n = _z = A;
        if (A != 0) { RelatedToHelmetheadMaybe1_4AD90(); return; }
        A = R[0x45E + X];
        X = A;
        R[0x11] = X;
        A = R[(byte)(0x81 + X)];
        _n = _z = A;
        if (A == 0) { RelatedToHelmetheadMaybe1_4AD90(); return; }
        A = R[(byte)(0xB6 + X)];
        C = A >= 0x01;
        _n = _z = (byte)(A - 0x01);
        if (A != 0x01) { RelatedToHelmetheadMaybe1_4AD90(); return; }
        A = R[(byte)(0x4E + X)];
        Sub(R[0x72C]);
        _n = _z = A;
        R[0xCD] = A;
        From(0xAD47); At_7E942(); if (_to != 0xAD47) return;
        Y = 0x03;
    LAD4A:
        A = R[0x004 + Y];
        R[0x000 + Y] = A;
        Y--;
        if (Y < 0x80) goto LAD4A;
        X = R[0x10];
        _n = _z = X;
        From(0xAD57); At_7E469(); if (_to != 0xAD57) return;
        From(0xAD5A); IdemMaybe_7E9F9(); if (_to != 0xAD5A) return;
        if (!C) { RelatedToHelmetheadMaybe1_4AD90(); return; }
        From(0xAD5F); At_4ADA4(); if (_to != 0xAD5F) return;
        A = R[0x10];
        Push(A);
        X = R[0x11];
        R[0x10] = X;
        Y = 0x01;
        _n = _z = Y;
        R[0x0B] = Y;
        From(0xAD6D); At_7E726(); if (_to != 0xAD6D) return;
        A = Pull();
        R[0x10] = A;
        X = R[0x11];
        A = R[(byte)(0xA1 + X)];
        C = A >= 0x22;
        if (A != 0x22) goto LAD8D;
        A = 0x01;
        C = A >= R[(byte)(0xB6 + X)];
        if (A == R[(byte)(0xB6 + X)]) goto LAD8D;
        R[(byte)(0xB6 + X)] = A;
        A = 0xFF;
        Write(0x6E3F, A);
        R[0x504 + X] = A;
        C = (A & 1) != 0;
        A = (byte)(A >> 1);
        R[0x40E + X] = A;
    LAD8D:
        X = R[0x10];
        _n = _z = X;
        Back();
        return;
    }

    private void RelatedToHelmetheadMaybe1_4AD90()
    {
        X = R[0x10];
        _n = _z = X;
        if (X < 0x80) { At_4ADB4(); return; }
        At_4AD94(); return;
    }

    private void At_4AD94()
    {
        From(0xAD96); At_4BEF6(); if (_to != 0xAD96) return;
        From(0xAD99); At_7EA1C(); if (_to != 0xAD99) return;
        if (C) { At_4ADA4(); return; }
        if (!C) { At_4ADBF(); return; }
        At_4AD9E(); return;
    }

    private void At_4AD9E()
    {
        A = R[(byte)(0x30 + X)];
        C = A >= 0xC5;
        _n = _z = (byte)(A - 0xC5);
        if (A < 0xC5) { At_4ADBF(); return; }
        At_4ADA4(); return;
    }

    private void At_4ADA4()
    {
        A = 0xF2;
        _n = _z = A;
        if (A != 0) { At_4ADD4(); return; }
        At_4ADA8(); return;
    }

    private void At_4ADA8()
    {
        Y = 0x02;
        A = R[(byte)(0x77 + X)];
        if (A >= 0x80) goto LADAF;
        Y--;
    LADAF:
        A = Y;
        C = A >= R[(byte)(0x66 + X)];
        _n = _z = (byte)(A - R[(byte)(0x66 + X)]);
        if (A != R[(byte)(0x66 + X)]) { At_4ADB9(); return; }
        At_4ADB4(); return;
    }

    private void At_4ADB4()
    {
        A = 0xFE;
        _n = _z = A;
        R[0x584 + X] = A;
        At_4ADB9(); return;
    }

    private void At_4ADB9()
    {
        R[0x584 + X]++;
        R[0x584 + X]++;
        _n = _z = R[0x584 + X];
        At_4ADBF(); return;
    }

    private void At_4ADBF()
    {
        From(0xADC1); At_7DED4(); if (_to != 0xADC1) return;
        A = R[0xCA];
        A &= 0xFC;
        _n = _z = A;
        if (A == 0) goto LADD7;
        A &= 0xF0;
        _n = _z = A;
        if (A != 0) { At_4ADD2(); return; }
        A = R[(byte)(0x87 + X)];
        C = A >= 0x08;
        _n = _z = (byte)(A - 0x08);
        if (A == 0x08) { At_4ADD6(); return; }
        At_4ADD2(); return;
    LADD7:
        From(0xADD9); Code996A_4996A(); if (_to != 0xADD9) return;
        From(0xADDC); At_7E48A(); if (_to != 0xADDC) return;
        At_7E3B9();
        return;
    }

    private void At_4ADD2()
    {
        A = 0x00;
        _n = _z = A;
        At_4ADD4(); return;
    }

    private void At_4ADD4()
    {
        R[(byte)(0x87 + X)] = A;
        At_4ADD6(); return;
    }

    private void At_4ADD6()
    {
        Back();
        return;
    }

    private void At_4ADE0()
    {
        R[(byte)(0x77 + X)]--;
        _n = _z = R[(byte)(0x77 + X)];
        if (R[(byte)(0x77 + X)] != 0) goto LADE7;
        At_4ADD2();
        return;
    LADE7:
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
        if (A >= 0x08) goto LAE08;
        X = 0x02;
        _n = _z = X;
    LAE08:
        From(0xAE0A); At_7F0C6(); if (_to != 0xAE0A) return;
        A = 0x41;
        _n = _z = A;
        R[0x1FE + Y] = A;
        At_4AE10(); return;
    }

    private void At_4AE10()
    {
        Back();
        return;
    }

    private void At_4AE11()
    {
        A = R[0x12];
        A &= 0x03;
        Y = R[(byte)(0x77 + X)];
        if (Y >= 0x80) goto LAE1B;
        A |= 0x40;
    LAE1B:
        Y = R[0x097 + X];
        _n = _z = Y;
        if (Y != 0) { At_4AE43(); return; }
        At_4AE20(); return;
    }

    private void At_4AE20()
    {
        A = R[0x12];
        A = (byte)(A << 1);
        A = (byte)(A << 1);
        A = (byte)(A << 1);
        C = true;
        A = (byte)(A << 1 | (C ? 1 : 0));
        C = (A & 0x80) != 0;
        A = (byte)(A << 1);
        A &= 0x83;
        _n = _z = A;
        if (A != 0) { At_4AE43(); return; }
        Lost(0xAE2C); return;
    }

    private void At_4AE30()
    {
        A = R[0x12];
        A = (byte)(A >> 1);
        C = (A & 1) != 0;
        A = (byte)(A >> 1);
        A &= 0x03;
        Y = R[(byte)(0x66 + X)];
        Y--;
        if (Y != 0) goto LAE3D;
        A ^= 0x03;
    LAE3D:
        Y = A;
        A = Read(0xAE2C + Y);
        Y = R[(byte)(0x97 + X)];
        _n = _z = Y;
        At_4AE43(); return;
    }

    private void At_4AE43()
    {
        R[0x202 + Y] = A;
        At_4AE46(); return;
    }

    private void At_4AE46()
    {
        Back();
        return;
    }

    private void At_4AE4F()
    {
        A = 0x00;
        _n = _z = A;
        R[(byte)(0x81 + X)] = A;
        From(0xAE55); DetermineEnemyFacingDirectionRelativeToLink_7DC91(); if (_to != 0xAE55) return;
        R[(byte)(0xAF + X)]--;
        A = R[(byte)(0xAF + X)];
        if (A < 0xC0) goto LAE64;
        C = (A & 1) != 0;
        A = (byte)(A >> 1);
        _n = _z = A;
        if (!C) { At_4AE46(); return; }
        Display_7EF11();
        return;
    LAE64:
        C = A >= 0xB0;
        if (A != 0xB0) goto LAE6D;
        A = 0x00;
        _n = _z = A;
        From(0xAE6C); At_4AED3(); if (_to != 0xAE6C) return;
    LAE6D:
        A = R[(byte)(0xAF + X)];
        C = A >= 0x40;
        _n = _z = (byte)(A - 0x40);
        if (A < 0x40) { At_4AEBD(); return; }
        C = A >= 0x80;
        _n = _z = (byte)(A - 0x80);
        if (A >= 0x80) { At_4AEB2(); return; }
        C = (A & 1) != 0;
        A = (byte)(A >> 1);
        _n = _z = A;
        if (!C) { At_4AEBA(); return; }
        Back();
        return;
    }

    private void At_4AE7B()
    {
        From(0xAE7D); At_4B20D(); if (_to != 0xAE7D) return;
        From(0xAE80); At_4B1E9(); if (_to != 0xAE80) return;
        A = 0x02;
        _n = _z = A;
        From(0xAE85); At_49C45(); if (_to != 0xAE85) return;
        A = 0x00;
        _n = _z = A;
        R[(byte)(0x81 + X)] = A;
        From(0xAE8C); DetermineEnemyFacingDirectionRelativeToLink_7DC91(); if (_to != 0xAE8C) return;
        R[(byte)(0xAF + X)]--;
        A = R[(byte)(0xAF + X)];
        if (A < 0xF0) goto LAE9B;
        C = (A & 1) != 0;
        A = (byte)(A >> 1);
        _n = _z = A;
        if (!C) { At_4AE46(); return; }
        Display_7EF11();
        return;
    LAE9B:
        C = A >= 0xE8;
        if (A != 0xE8) goto LAEA4;
        A = 0x02;
        _n = _z = A;
        From(0xAEA3); At_4AED3(); if (_to != 0xAEA3) return;
    LAEA4:
        A = R[(byte)(0xAF + X)];
        C = A >= 0xD0;
        _n = _z = (byte)(A - 0xD0);
        if (A < 0xD0) { At_4AEBD(); return; }
        C = A >= 0xE0;
        _n = _z = (byte)(A - 0xE0);
        if (A >= 0xE0) { At_4AEB2(); return; }
        C = (A & 1) != 0;
        A = (byte)(A >> 1);
        _n = _z = A;
        if (!C) { At_4AEBA(); return; }
        Back();
        return;
    }

    private void At_4AEB2()
    {
        R[(byte)(0x81 + X)]++;
        _n = _z = R[(byte)(0x81 + X)];
        From(0xAEB6); At_7E4D9(); if (_to != 0xAEB6) return;
        From(0xAEB9); LinkCollisionDetection_7D6C1(); if (_to != 0xAEB9) return;
        At_4AEBA(); return;
    }

    private void At_4AEBA()
    {
        Display_7EF11();
        return;
    }

    private void At_4AEBD()
    {
        A = 0x00;
        R[0x40E + X] = A;
        R[(byte)(0xAF + X)] = A;
        A = R[0x51B + X];
        C = A >= 0xE0;
        if (A < 0xE0) goto LAECC;
        C = (A & 1) != 0;
        A = (byte)(A >> 1);
    LAECC:
        R[(byte)(0x4E + X)] = A;
        A = 0x01;
        _n = _z = A;
        R[(byte)(0x3C + X)] = A;
        Back();
        return;
    }

    private void At_4AED3()
    {
        R[0x00] = A;
        A = R[0xC9];
        _n = _z = A;
        if (A != 0) { At_4AF11(); return; }
        From(0xAEDB); SpawnNewProjectile_7DBCE(); if (_to != 0xAEDB) return;
        A = R[0x00];
        _n = _z = A;
        if (C) { At_4AF11(); return; }
        Add(R[0x066 + Y]);
        X = A;
        R[0x44C + Y] = A;
        A = Read(0xAE46 + X);
        X = R[0x10];
        Add(R[(byte)(0x4E + X)]);
        R[0x054 + Y] = A;
        A = R[(byte)(0x3C + X)];
        X = R[(byte)(0x66 + Y)];
        Add(Read(0xAE4A + X));
        R[0x042 + Y] = A;
        A = Read(0xAE4C + X);
        R[0x077 + Y] = A;
        A = 0x09;
        R[0x087 + Y] = A;
        A = 0xC0;
        R[0x030 + Y] = A;
        X = R[0x10];
        A = X;
        _n = _z = A;
        R[0x45E + Y] = A;
        At_4AF11(); return;
    }

    private void At_4AF11()
    {
        Back();
        return;
    }

    private void At_4AF12()
    {
        Y = 0x80;
        R[(byte)(0x91 + X)] = Y;
        A = Read(0x6E27);
        _n = _z = A;
        if (A < 0x80) goto LAF1F;
        A = 0x00;
        _n = _z = A;
        R[(byte)(0x71 + X)] = A;
    LAF1F:
        EnemyRoutines1IronKnuckle_49E45();
        return;
    }

    private void At_4AF26()
    {
        A = R[(byte)(0xA8 + X)];
        X = 0x22;
        A &= 0x04;
        _n = _z = A;
        if (A == 0) goto LAF36;
        A = R[0x12];
        A &= 0x10;
        _n = _z = A;
        if (A == 0) goto LAF36;
        X = 0x26;
        _n = _z = X;
    LAF36:
        From(0xAF38); At_4B477(); if (_to != 0xAF38) return;
        A = R[0x504 + X];
        _n = _z = A;
        if (A == 0) { At_4AF11(); return; }
        A = R[0xC9];
        _n = _z = A;
        if (A != 0) { At_4AF11(); return; }
        A = R[(byte)(0x2A + X)];
        R[0x00] = A;
        A = R[(byte)(0x60 + X)];
        X = A;
        A = R[0xCD];
        Add(Read(0xAF21 + X));
        R[0x01] = A;
        X = 0x2A;
        _n = _z = X;
        At_7F0D7();
        return;
    }

    private void At_4AF55()
    {
        A = 0xF0;
        _n = _z = A;
        if (A != 0) { At_4AF5B(); return; }
        At_4AF59(); return;
    }

    private void At_4AF59()
    {
        A = 0xE0;
        _n = _z = A;
        At_4AF5B(); return;
    }

    private void At_4AF5B()
    {
        R[(byte)(0x71 + X)] = A;
        R[0x57E + X] = A;
        Back();
        return;
    }

    private void At_4AF61()
    {
        A = R[0xC9];
        _n = _z = A;
        if (A != 0) goto LAF90;
        From(0xAF67); SwordHitDetectionMaybeProbablyPartOfItAtLeast_7E677(); if (_to != 0xAF67) return;
        A = R[(byte)(0xA8 + X)];
        A &= 0x20;
        _n = _z = A;
        if (A == 0) goto LAF90;
        A = 0x11;
        R[(byte)(0xAF + X)] = A;
        A = 0x00;
        R[(byte)(0xC2 + X)] = A;
        Y = 0x01;
        A = R[0x51B + X];
        if (A < 0x80) goto LAF83;
        A = 0x18;
        R[(byte)(0xC2 + X)] = A;
        Y = 0x19;
    LAF83:
        R[(byte)(0xA1 + X)] = Y;
        A = 0x08;
        R[0x40E + X] = A;
        A = R[(byte)(0x4E + X)];
        Add(0x03);
        _n = _z = A;
        R[(byte)(0x4E + X)] = A;
    LAF90:
        Back();
        return;
    }

    private void At_4AF91()
    {
        X = 0x01;
        _n = _z = X;
        From(0xAF95); At_7C2A6(); if (_to != 0xAF95) return;
        X = R[0x10];
        C = A >= 0x00;
        _n = _z = (byte)(A - 0x00);
        if (A != 0x00) goto LAF9F;
        R[(byte)(0xB6 + X)] = A;
        Back();
        return;
    LAF9F:
        A = 0xAC;
        R[(byte)(0x2A + X)] = A;
        A = R[0x80];
        Write(0x6E27, A);
        R[0x504 + X] = A;
        A = 0x02;
        R[(byte)(0x3C + X)] = A;
        A = 0x20;
        _n = _z = A;
        R[(byte)(0x4E + X)] = A;
        At_4AFB3(); return;
    }

    private void At_4AFB3()
    {
        Back();
        return;
    }

    private void At_4AFBC()
    {
        A = R[0x728];
        if (A == 0) goto LAFC6;
        A = 0x09;
        _n = _z = A;
        From(0xAFC5); At_49C45(); if (_to != 0xAFC5) return;
    LAFC6:
        A = R[0x50D];
        _n = _z = A;
        if (A != 0) { At_4AFB3(); return; }
        From(0xAFCD); Display_7EF11(); if (_to != 0xAFCD) return;
        A = 0x04;
        _n = _z = A;
        R[0x444 + X] = A;
        From(0xAFD5); At_7E617(); if (_to != 0xAFD5) return;
        A = R[0x12];
        A &= 0x03;
        _n = _z = A;
        if (A != 0) goto LAFEC;
        A = R[0x12];
        A &= 0x10;
        A = (byte)(A >> 1);
        A = (byte)(A >> 1);
        A = (byte)(A >> 1);
        C = (A & 1) != 0;
        A = (byte)(A >> 1);
        Y = A;
        A = R[(byte)(0x2A + X)];
        Add(Read(0xAFB8 + Y));
        _n = _z = A;
        R[(byte)(0x2A + X)] = A;
    LAFEC:
        From(0xAFEE); At_4B20D(); if (_to != 0xAFEE) return;
        From(0xAFF1); SimpleHorizontalMovement_7DEB8(); if (_to != 0xAFF1) return;
        A = R[(byte)(0x81 + X)];
        _n = _z = A;
        if (A == 0) goto LB003;
        A = 0x01;
        R[(byte)(0xB6 + X)] = A;
        A = R[0xC9];
        C = A >= 0x0F;
        _n = _z = (byte)(A - 0x0F);
        if (A != 0x0F) goto LB04C;
        At_7DD3D();
        return;
    LB003:
        From(0xB005); At_4B1E3(); if (_to != 0xB005) return;
        From(0xB008); At_7E579(); if (_to != 0xB008) return;
        A = R[(byte)(0xC2 + X)];
        C = A >= 0x24;
        if (A >= 0x24) goto LB04D;
        R[(byte)(0x81 + X)]++;
        A = R[(byte)(0x4E + X)];
        Add(0x18);
        R[0x51] = A;
        A = R[(byte)(0x3C + X)];
        Add(0x00);
        R[0x3F] = A;
        A = R[(byte)(0x2A + X)];
        R[0x2D] = A;
        A = R[(byte)(0x1A + X)];
        R[0x1D] = A;
        A = 0x0A;
        R[0xA4] = A;
        A = 0x01;
        R[0xB9] = A;
        R[0x447] = A;
        A = 0x30;
        R[0xC5] = A;
        A = 0xFF;
        R[0xBF] = A;
        A = 0xEA;
        R[0x581] = A;
        Y = R[(byte)(0x60 + X)];
        A = Read(0xAFB3 + Y);
        R[(byte)(0x71 + X)] = A;
        A ^= 0xFF;
        A = (byte)(A << 1);
        R[0x74] = A;
        C = (R[0x57D] & 0x80) != 0;
        R[0x57D] = (byte)(R[0x57D] << 1);
        _n = _z = R[0x57D];
    LB04C:
        Back();
        return;
    LB04D:
        A = R[(byte)(0xAF + X)];
        if (A == 0) goto LB05A;
        R[(byte)(0xAF + X)]--;
        C = A >= 0x10;
        _n = _z = (byte)(A - 0x10);
        if (A != 0x10) goto LB05A;
        From(0xB059); DetermineEnemyFacingDirectionRelativeToLink_7DC91(); if (_to != 0xB059) return;
    LB05A:
        A = R[(byte)(0x60 + X)];
        _n = _z = A;
        Push(A);
        From(0xB05F); DetermineEnemyFacingDirectionRelativeToLink_7DC91(); if (_to != 0xB05F) return;
        A = Pull();
        R[(byte)(0x60 + X)] = A;
        Y++;
        A = Y;
        C = A >= R[(byte)(0x60 + X)];
        if (A == R[(byte)(0x60 + X)]) goto LB07A;
        A = R[(byte)(0x71 + X)];
        C = false;
        Add(0x08);
        C = A >= 0x11;
        if (A >= 0x11) goto LB07A;
        A = R[(byte)(0xAF + X)];
        if (A != 0) goto LB07A;
        A = 0x1F;
        R[(byte)(0xAF + X)] = A;
    LB07A:
        A = R[0x504 + X];
        if (A == 0) goto LB08D;
        A = R[0x12];
        C = (A & 0x80) != 0;
        A = (byte)(A << 1);
        _n = _z = A;
        At_4B082(); return;
    LB08D:
        A = R[0x12];
        A &= 0x01;
        _n = _z = A;
        if (A != 0) goto LB0A9;
        A = R[(byte)(0x71 + X)];
        T = Read(0xAFB9 + Y);
        C = A >= T;
        _n = _z = (byte)(A - T);
        if (_z == 0) goto LB0A9;
        A = R[(byte)(0x71 + X)];
        C = false;
        Add(Read(0xAFB7 + Y));
        _n = _z = A;
        R[(byte)(0x71 + X)] = A;
        if (_z != 0) goto LB0A9;
        A = 0x53;
        _n = _z = A;
        R[0x504 + X] = A;
    LB0A9:
        Back();
        return;
    }

    private void At_4B082()
    {
        C = (A & 0x80) != 0;
        A = (byte)(A << 1);
        A = 0x00;
        _c = (A & 0x80) != 0;
        A = (byte)(A << 1 | (C ? 1 : 0));
        C = _c;
        Y = A;
        A = Read(0xAFB6 + Y);
        _n = _z = A;
        R[(byte)(0x71 + X)] = A;
        Back();
        return;
    }

    private void At_4B0AD()
    {
        A = R[0x12];
        if (A != 0) goto LB0B6;
        A = 0xD0;
        R[0x57E + X] = A;
    LB0B6:
        A = R[(byte)(0xAF + X)];
        A &= 0x7F;
        if (A != 0) goto LB0C1;
        A = 0x10;
        R[0x504 + X] = A;
    LB0C1:
        A = R[0x504 + X];
        C = A >= 0x01;
        _n = _z = (byte)(A - 0x01);
        if (A != 0x01) goto LB0D7;
        From(0xB0CA); SpawnNewProjectile_7DBCE(); if (_to != 0xB0CA) return;
        if (C) goto LB0D7;
        A = 0x06;
        R[0x087 + Y] = A;
        A = 0x40;
        R[0x44C + Y] = A;
    LB0D7:
        A = R[(byte)(0xAF + X)];
        A = (byte)(A << 1);
        C = (A & 0x80) != 0;
        A = (byte)(A << 1);
        A = 0x00;
        _c = (A & 0x80) != 0;
        A = (byte)(A << 1 | (C ? 1 : 0));
        C = _c;
        Y = A;
        A = Read(0xB0AA + Y);
        _n = _z = A;
        R[(byte)(0x71 + X)] = A;
        From(0xB0E6); Gravity_7DEBE(); if (_to != 0xB0E6) return;
        From(0xB0E9); At_49E17(); if (_to != 0xB0E9) return;
        From(0xB0EC); At_7DE3D(); if (_to != 0xB0EC) return;
        From(0xB0EF); LinkCollisionDetection_7D6C1(); if (_to != 0xB0EF) return;
        A = R[(byte)(0xA8 + X)];
        A &= 0x04;
        _n = _z = A;
        if (A == 0) goto LB0FB;
        From(0xB0F8); FloorYPosition_7DAC1(); if (_to != 0xB0F8) return;
        R[(byte)(0xAF + X)]++;
        _n = _z = R[(byte)(0xAF + X)];
    LB0FB:
        DetermineEnemyFacingDirectionRelativeToLink_7DC91();
        return;
    }

    private void At_4B0FE()
    {
        A = 0x00;
        R[0x499] = A;
        A = 0xF0;
        _n = _z = A;
        R[(byte)(0x2A + X)] = A;
        At_4B107(); return;
    }

    private void At_4B107()
    {
        X = 0x01;
        _n = _z = X;
        From(0xB10B); At_7C2A6(); if (_to != 0xB10B) return;
        X = R[0x10];
        C = A >= 0x00;
        _n = _z = (byte)(A - 0x00);
        if (A != 0x00) goto LB114;
        R[(byte)(0xB6 + X)] = A;
    LB114:
        Back();
        return;
    }

    private void At_4B11F()
    {
        From(0xB121); At_4B20D(); if (_to != 0xB121) return;
        From(0xB124); At_4B1DE(); if (_to != 0xB124) return;
        A = 0x18;
        _n = _z = A;
        From(0xB129); At_49C45(); if (_to != 0xB129) return;
        From(0xB12C); DetermineEnemyFacingDirectionRelativeToLink_7DC91(); if (_to != 0xB12C) return;
        A = R[0x50D];
        _n = _z = A;
        if (A != 0) { At_4B153(); return; }
        A = R[0x499];
        _n = _z = A;
        From(0xB137);
        PullAddrFromTableFollowingThisJSRWithIndexOfAThe_7D385();
        return;
    }

    private void At_4B140()
    {
        A = R[0x504 + X];
        _n = _z = A;
        if (A != 0) { At_4B153(); return; }
        A = R[0x51B + X];
        A &= 0x07;
        Y = A;
        A = Read(0xB117 + Y);
        R[(byte)(0x4E + X)] = A;
        R[0x499]++;
        _n = _z = R[0x499];
        At_4B153(); return;
    }

    private void At_4B153()
    {
        Back();
        return;
    }

    private void At_4B154()
    {
        A = R[(byte)(0x2A + X)];
        C = A >= 0x80;
        if (A < 0x80) goto LB161;
        R[(byte)(0x2A + X)]--;
        R[(byte)(0x2A + X)]--;
        R[(byte)(0x2A + X)]--;
        _n = _z = R[(byte)(0x2A + X)];
        Back();
        return;
    LB161:
        A = 0xA0;
        R[0x504 + X] = A;
        R[0x499]++;
        _n = _z = R[0x499];
        Back();
        return;
    }

    private void At_4B16A()
    {
        A = R[0x504 + X];
        if (A == 0) goto LB1BF;
        A &= 0x01;
        if (A != 0) goto LB180;
        R[(byte)(0x2A + X)]++;
        A = R[0x504 + X];
        A &= 0x20;
        if (A != 0) goto LB180;
        R[(byte)(0x2A + X)]--;
        R[(byte)(0x2A + X)]--;
    LB180:
        A = R[0x504 + X];
        Sub(0x30);
        C = A >= 0x30;
        _n = _z = (byte)(A - 0x30);
        if (A >= 0x30) goto LB1BE;
        A = R[0x504 + X];
        A &= 0x30;
        _n = _z = A;
        if (A != 0) goto LB1BE;
        A = R[0x12];
        C = (A & 1) != 0;
        A = (byte)(A >> 1);
        _n = _z = A;
        if (!C) goto LB1BE;
        From(0xB197); At_49BE5(); if (_to != 0xB197) return;
        if (C) goto LB1BE;
        A = 0x04;
        R[0x087 + Y] = A;
        A = Y;
        X = A;
        R[(byte)(0x77 + X)] = (byte)(R[(byte)(0x77 + X)] << 1);
        R[(byte)(0x77 + X)] = (byte)(R[(byte)(0x77 + X)] << 1);
        R[0x584 + X] = (byte)(R[0x584 + X] << 1);
        R[0x584 + X] = (byte)(R[0x584 + X] << 1);
        R[(byte)(0x30 + X)]--;
        R[(byte)(0x30 + X)]--;
        R[(byte)(0x30 + X)]--;
        Y = R[(byte)(0x66 + X)];
        A = R[0x49A];
        C = false;
        Add(Read(0xB114 + Y));
        R[(byte)(0x54 + X)] = A;
        X = R[0x10];
        _n = _z = X;
    LB1BE:
        Back();
        return;
    LB1BF:
        A = 0x80;
        R[0x504 + X] = A;
        R[0x499]++;
        _n = _z = R[0x499];
        Back();
        return;
    }

    private void At_4B1C8()
    {
        A = R[(byte)(0x2A + X)];
        C = A >= 0xF0;
        if (A >= 0xF0) goto LB1D3;
        R[(byte)(0x2A + X)]++;
        R[(byte)(0x2A + X)]++;
        _n = _z = R[(byte)(0x2A + X)];
        Back();
        return;
    LB1D3:
        A = 0x00;
        R[0x499] = A;
        A = 0x60;
        _n = _z = A;
        R[0x504 + X] = A;
        Back();
        return;
    }

    private void At_4B1DE()
    {
        A = R[0x12];
        C = (A & 0x80) != 0;
        A = (byte)(A << 1);
        _n = _z = A;
        if (A != 0) { At_4B1E3(); return; }
        At_4B1E3(); return;
    }

    private void At_4B1E3()
    {
        From(0xB1E5); Display_7EF11(); if (_to != 0xB1E5) return;
        From(0xB1E8); LinkCollisionDetection_7D6C1(); if (_to != 0xB1E8) return;
        At_4B1E9(); return;
    }

    private void At_4B1E9()
    {
        A = R[(byte)(0xA1 + X)];
        C = A >= 0x22;
        if (A == 0x22) goto LB1F6;
        A = R[0xC9];
        _n = _z = A;
        if (A != 0) goto LB1F6;
        From(0xB1F5); At_7DE40(); if (_to != 0xB1F5) return;
    LB1F6:
        A = 0x01;
        C = A >= R[(byte)(0xB6 + X)];
        _n = _z = (byte)(A - R[(byte)(0xB6 + X)]);
        if (A == R[(byte)(0xB6 + X)]) goto LB20C;
        R[(byte)(0xB6 + X)] = A;
        A = 0xFF;
        Y = R[(byte)(0xA1 + X)];
        Write(0x6E1D + Y, A);
        R[0x504 + X] = A;
        C = (A & 1) != 0;
        A = (byte)(A >> 1);
        _n = _z = A;
        R[0x40E + X] = A;
    LB20C:
        Back();
        return;
    }

    private void At_4B20D()
    {
        A = R[0x728];
        if (A != 0) goto LB225;
        A = R[0x72A];
        if (A == 0) goto LB23C;
        A = 0xFF;
        R[0x50D] = A;
        A = 0x08;
        R[0xEB] = A;
        R[0x728]++;
        _z = R[0x728];
        if (_z != 0) goto LB23C;
    LB225:
        Y = R[(byte)(0xA1 + X)];
        A = Read(0x6E1D + Y);
        _n = _z = A;
        if (A < 0x80) goto LB23E;
        Y = R[0x40E + X];
        _n = _z = Y;
        if (Y != 0) goto LB239;
        A = 0x80;
        R[(byte)(0xB6 + X)]++;
        A = 0x80;
        _n = _z = A;
        R[0xEB] = A;
    LB239:
        From(0xB23B); Display_7EF11(); if (_to != 0xB23B) return;
    LB23C:
        A = Pull();
        A = Pull();
        _n = _z = A;
    LB23E:
        Back();
        return;
    }

    private void At_4B23F()
    {
        Y = R[(byte)(0xA1 + X)];
        A = Read(0x6E1D + Y);
        _n = _z = A;
        if (A >= 0x80) goto LB260;
        A = R[0x728];
        _n = _z = A;
        if (A == 0) goto LB250;
        A = 0x06;
        _n = _z = A;
        From(0xB24F); At_49C45(); if (_to != 0xB24F) return;
    LB250:
        From(0xB252); Display_7EF11(); if (_to != 0xB252) return;
        From(0xB255); At_7E617(); if (_to != 0xB255) return;
        A = R[0x12];
        A &= 0x40;
        _n = _z = A;
        R[0x401 + X] = A;
        From(0xB25F); EnemyRoutinesIronKnuckle_49C8C(); if (_to != 0xB25F) return;
    LB260:
        From(0xB262); At_4B20D(); if (_to != 0xB262) return;
        At_4B1E9();
        return;
    }

    private void At_4B290()
    {
        A = R[0x00];
        R[0x0D] = A;
        A = 0xE8;
        C = true;
        Sub(R[0x00]);
        if (!C) goto LB304;
        A = (byte)(A >> 1);
        A = (byte)(A >> 1);
        A = (byte)(A >> 1);
        A = (byte)(A >> 1);
        A &= 0x07;
        R[0xD9] = A;
        A = R[0x504 + X];
        R[0x06] = A;
        X = 0x64;
        Y = R[0x499];
        C = Y >= 0x02;
        if (Y != 0x02) goto LB2C3;
        SubOnly(0x30);
        if (A >= 0x30) goto LB2C3;
        A = R[0x06];
        A &= 0x30;
        A = (byte)(A >> 1);
        A = (byte)(A >> 1);
        A = (byte)(A >> 1);
        A = (byte)(A >> 1);
        Y = A;
        X = Read(0xB28C + Y);
    LB2C3:
        Y = 0x48;
        A = 0x00;
        R[0x0E] = A;
    LB2C9:
        A = Y;
        Push(A);
        Y = R[0x0E];
        A = R[0x0D];
        C = false;
        AddOnly(Read(0xB266 + Y));
        R[0x00] = A;
        A = R[0x12];
        A = (byte)(A >> 1);
        A = (byte)(A >> 1);
        A = (byte)(A >> 1);
        A &= 0x07;
        C = false;
        AddOnly(R[0x0E]);
        Y = A;
        A = Read(0xB276 + Y);
        Y = R[0x499];
        if (Y != 0x02) goto LB2EB;
        A = (byte)(A << 1);
    LB2EB:
        C = false;
        Add(R[0xCD]);
        R[0x01] = A;
        A = Pull();
        Y = A;
        C = Y >= 0x48;
        _n = _z = (byte)(Y - 0x48);
        if (Y != 0x48) goto LB2FB;
        A = R[0x01];
        _n = _z = A;
        R[0x49A] = A;
    LB2FB:
        From(0xB2FD); At_7F1F4(); if (_to != 0xB2FD) return;
        R[0x0E]++;
        R[0xD9]--;
        if (R[0xD9] < 0x80) goto LB2C9;
    LB304:
        X = R[0x10];
        A = R[0x504 + X];
        R[0x07] = A;
        A = R[0x0D];
        R[0x00] = A;
        X = R[0x02];
        A = R[0x49A];
        C = false;
        Add(Read(0xB285 + X));
        R[0x01] = A;
        X = 0x9A;
        A = R[0x499];
        C = A >= 0x02;
        _n = _z = (byte)(A - 0x02);
        if (A != 0x02) goto LB339;
        A = R[0x07];
        C = true;
        Sub(0x30);
        C = A >= 0x30;
        _n = _z = (byte)(A - 0x30);
        if (A >= 0x30) goto LB339;
        A = R[0x07];
        A &= 0x30;
        A = (byte)(A >> 1);
        A = (byte)(A >> 1);
        A = (byte)(A >> 1);
        C = (A & 1) != 0;
        A = (byte)(A >> 1);
        X = A;
        A = Read(0xB288 + X);
        X = A;
        _n = _z = X;
    LB339:
        At_7F0D7();
        return;
    }

    private void At_4B33C()
    {
        C = (R[(byte)(0x71 + X)] & 0x80) != 0;
        R[(byte)(0x71 + X)] = (byte)(R[(byte)(0x71 + X)] << 1);
        _n = _z = R[(byte)(0x71 + X)];
        Back();
        return;
    }

    private void At_4B343()
    {
        From(0xB345); EnemyRoutinesMauGenerator_4B861(); if (_to != 0xB345) return;
        if (C) goto LB361;
        X = R[0x00];
        A = 0xB0;
        R[(byte)(0x2A + X)] = A;
        A = 0x0C;
        R[(byte)(0xA1 + X)] = A;
        A = R[0x51B + X];
        A &= 0x02;
        Add(R[(byte)(0x60 + X)]);
        Y = A;
        A = Read(0xB33E + Y);
        R[(byte)(0x71 + X)] = A;
        X = R[0x10];
        _n = _z = X;
    LB361:
        Back();
        return;
    }

    private void At_4B362()
    {
        From(0xB364); At_7DE3D(); if (_to != 0xB364) return;
        From(0xB367); LinkCollisionDetection_7D6C1(); if (_to != 0xB367) return;
        A = R[(byte)(0xA8 + X)];
        A &= 0x04;
        _n = _z = A;
        if (A == 0) goto LB37B;
        A = R[(byte)(0x2A + X)];
        A &= 0xF8;
        R[(byte)(0x2A + X)] = A;
        A = 0xF0;
        R[0x57E + X] = A;
        R[(byte)(0xAF + X)]++;
        _n = _z = R[(byte)(0xAF + X)];
    LB37B:
        From(0xB37D); Gravity_7DEBE(); if (_to != 0xB37D) return;
        A = R[(byte)(0xA8 + X)];
        A &= 0x03;
        _n = _z = A;
        if (A == 0) goto LB387;
        From(0xB386); ChangeEnemyFacingDirectionAndXVelocity_7E8EB(); if (_to != 0xB386) return;
    LB387:
        SimpleHorizontalMovement_7DEB8();
        return;
    }

    private void At_4B38A()
    {
        R[0x00]++;
        A = R[(byte)(0xAF + X)];
        X = 0xB8;
        C = (A & 1) != 0;
        A = (byte)(A >> 1);
        _n = _z = A;
        if (!C) goto LB395;
        X = 0xBC;
        _n = _z = X;
    LB395:
        At_4B477();
        return;
    }

    private void At_4B3A8()
    {
        A = R[(byte)(0xAF + X)];
        A = (byte)(A >> 1);
        A = (byte)(A >> 1);
        R[0xD9] = A;
        Y = R[0x02];
        A = R[0xC9];
        Push(A);
        Push(A);
        C = Y >= 0x01;
        if (Y != 0x01) goto LB3C6;
        A = R[0xCD];
        AddOnly(0x0F);
        R[0x01] = A;
        A = R[0xC9];
        A = (byte)(A << 1);
        A = (byte)(A << 1);
        A &= 0x0F;
        R[0xC9] = A;
    LB3C6:
        Y--;
        A = Y;
        A = (byte)(A << 1);
        A = (byte)(A << 1);
        C = (A & 0x80) != 0;
        A = (byte)(A << 1);
        Add(R[0xD9]);
        Y = A;
        A = R[0x01];
        Add(Read(0xB398 + Y));
        R[0x01] = A;
        Y = 0x50;
        X = 0x58;
        _n = _z = X;
        From(0xB3DB); At_4B477(); if (_to != 0xB3DB) return;
        A = R[(byte)(0x2A + X)];
        R[0x00] = A;
        Y = R[0x02];
        A = Pull();
        R[0xC9] = A;
        A = R[0xCD];
        R[0x01] = A;
        C = Y >= 0x02;
        if (Y != 0x02) goto LB3F9;
        AddOnly(0x0F);
        R[0x01] = A;
        A = R[0xC9];
        A = (byte)(A << 1);
        A = (byte)(A << 1);
        A &= 0x0F;
        R[0xC9] = A;
    LB3F9:
        A = R[(byte)(0x81 + X)];
        X = 0x5C;
        A = (byte)(A << 1);
        if (A == 0) goto LB402;
        X = 0x60;
    LB402:
        Y--;
        A = Y;
        A ^= 0x01;
        A = (byte)(A << 1);
        A = (byte)(A << 1);
        C = (A & 0x80) != 0;
        A = (byte)(A << 1);
        Add(R[0xD9]);
        Y = A;
        A = R[0x01];
        Add(Read(0xB398 + Y));
        R[0x01] = A;
        Y = 0x60;
        _n = _z = Y;
        From(0xB417); At_4B477(); if (_to != 0xB417) return;
        A = R[0x12];
        A &= 0x10;
        if (A == 0) goto LB424;
        R[0x260]++;
        R[0x264]++;
    LB424:
        A = Pull();
        R[0xC9] = A;
        A = 0x48;
        _n = _z = A;
        R[(byte)(0x91 + X)] = A;
        Back();
        return;
    }

    private void At_4B42C()
    {
        A = R[(byte)(0xAF + X)];
        X = 0x1E;
        C = A >= 0xC0;
        _n = _z = (byte)(A - 0xC0);
        if (A >= 0xC0) goto LB436;
        X = 0x1A;
        _n = _z = X;
    LB436:
        At_4B477();
        return;
    }

    private void At_4B439()
    {
        A = R[0x01];
        C = false;
        Add(0x10);
        R[0xD9] = A;
        A = R[0x02];
        if (A != 0x01) goto LB44F;
        A = R[0xCD];
        R[0xD9] = A;
        C = false;
        Add(0x10);
        R[0x01] = A;
    LB44F:
        A = R[(byte)(0xAF + X)];
        X = 0xA0;
        C = A >= 0xF0;
        _n = _z = (byte)(A - 0xF0);
        if (A >= 0xF0) goto LB459;
        X = 0xAC;
        _n = _z = X;
    LB459:
        From(0xB45B); At_7F1F4(); if (_to != 0xB45B) return;
        From(0xB45E); At_7F1F4(); if (_to != 0xB45E) return;
        From(0xB461); At_7F0D7(); if (_to != 0xB461) return;
        A = R[0xD9];
        R[0x01] = A;
        A = R[(byte)(0x2A + X)];
        R[0x00] = A;
        A = R[(byte)(0xAF + X)];
        X = 0xA6;
        C = A >= 0xF0;
        _n = _z = (byte)(A - 0xF0);
        if (A >= 0xF0) goto LB474;
        X = 0xB2;
        _n = _z = X;
    LB474:
        From(0xB476); At_7F1F4(); if (_to != 0xB476) return;
        At_4B477(); return;
    }

    private void At_4B477()
    {
        From(0xB479); At_7F1F4(); if (_to != 0xB479) return;
        At_7F0D7();
        return;
    }

    private void At_4B47D()
    {
        A = R[(byte)(0x4E + X)];
        C = false;
        Add(0x04);
        _n = _z = A;
        R[(byte)(0x4E + X)] = A;
        Back();
        return;
    }

    private void At_4B485()
    {
        From(0xB487); EnemyRoutines1RedJar_7D959(); if (_to != 0xB487) return;
        LinkCollisionDetection_7D6C1();
        return;
    }

    private void At_4B48B()
    {
        A = R[0xC9];
        A &= 0x08;
        _n = _z = A;
        if (A != 0) goto LB4AC;
        A = R[0x00];
        R[0x200 + Y] = A;
        A = R[0x01];
        R[0x203 + Y] = A;
        A = 0x52;
        R[0x201 + Y] = A;
        A = R[0x12];
        A &= 0x04;
        A = (byte)(A << 1);
        A = (byte)(A << 1);
        C = true;
        A = (byte)(A << 1 | (C ? 1 : 0));
        C = (A & 0x80) != 0;
        A = (byte)(A << 1);
        _n = _z = A;
        R[0x202 + Y] = A;
    LB4AC:
        Back();
        return;
    }

    private void At_4B4F6()
    {
        A = R[(byte)(0xAF + X)];
        A &= 0x7F;
        A |= 0x10;
        _n = _z = A;
        R[(byte)(0xAF + X)] = A;
        Back();
        return;
    }

    private void At_4B53B()
    {
        A = R[(byte)(0x81 + X)];
        _n = _z = A;
        if (A == 0) { At_4B55C(); return; }
        Y = R[0x504 + X];
        _n = _z = Y;
        if (Y != 0) { At_4B55C(); return; }
        A = R[(byte)(0x81 + X)];
        C = A >= 0x02;
        if (A != 0x02) goto LB551;
        Y--;
        R[(byte)(0x81 + X)] = Y;
        A = 0x20;
        _n = _z = A;
        if (A != 0) { At_4B557(); return; }
    LB551:
        A = 0x0F;
        _n = _z = A;
        if (A != 0) { At_4B557(); return; }
        A = 0x0F;
        _n = _z = A;
        At_4B557(); return;
    }

    private void At_4B557()
    {
        R[0x504 + X] = A;
        R[(byte)(0x81 + X)]++;
        _n = _z = R[(byte)(0x81 + X)];
        At_4B55C(); return;
    }

    private void At_4B55C()
    {
        Back();
        return;
    }

    private void At_4B72D()
    {
        A = Read(0xB55D + X);
        R[0x201 + Y] = A;
        A = Read(0xB55E + X);
        R[0x205 + Y] = A;
        A = Read(0xB55F + X);
        R[0x209 + Y] = A;
        A = 0x00;
        R[0x05] = A;
        A = R[0x02];
        if (A != 0x01) goto LB759;
        A = Read(0xB55D + X);
        R[0x209 + Y] = A;
        A = Read(0xB55F + X);
        R[0x201 + Y] = A;
        A = 0x40;
        R[0x05] = A;
    LB759:
        A = R[0x05];
        A |= R[0x06];
        R[0x202 + Y] = A;
        R[0x206 + Y] = A;
        R[0x20A + Y] = A;
        A = R[0xC9];
        A &= 0x08;
        if (A != 0) goto LB771;
        A = R[0x00];
        R[0x200 + Y] = A;
    LB771:
        A = R[0xC9];
        A &= 0x04;
        if (A != 0) goto LB77C;
        A = R[0x00];
        R[0x204 + Y] = A;
    LB77C:
        A = R[0xC9];
        A &= 0x02;
        if (A != 0) goto LB787;
        A = R[0x00];
        R[0x208 + Y] = A;
    LB787:
        A = R[0x00];
        C = false;
        AddOnly(0x10);
        R[0x00] = A;
        A = R[0x01];
        R[0x203 + Y] = A;
        C = false;
        AddOnly(0x08);
        R[0x207 + Y] = A;
        C = false;
        AddOnly(0x08);
        R[0x20B + Y] = A;
        X++;
        X++;
        X++;
        A = Y;
        C = false;
        Add(0x0C);
        Y = A;
        _n = _z = Y;
        Back();
        return;
    }

    private void EnemyRoutines1Bubble_4B7B0()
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

    private void EnemyRoutinesMago_4B7C5()
    {
        From(0xB7C7); DetermineEnemyFacingDirectionRelativeToLink_7DC91(); if (_to != 0xB7C7) return;
        R[(byte)(0xAF + X)]--;
        A = R[(byte)(0xAF + X)];
        if (A < 0xE0) goto LB7D6;
        C = (A & 1) != 0;
        A = (byte)(A >> 1);
        _n = _z = A;
        if (!C) goto LB814;
        Display_7EF11();
        return;
    LB7D6:
        C = A >= 0xD0;
        _n = _z = (byte)(A - 0xD0);
        if (A != 0xD0) goto LB807;
        From(0xB7DC); At_4B9A4(); if (_to != 0xB7DC) return;
        if (C) goto LB807;
        A = 0xC0;
        R[0x030 + Y] = A;
        A = R[(byte)(0x60 + X)];
        R[0x066 + Y] = A;
        X = A;
        A = R[0x054 + Y];
        Add(Read(0xB7BE + X));
        R[0x054 + Y] = A;
        A = R[0x042 + Y];
        Add(Read(0xB7C0 + X));
        R[0x042 + Y] = A;
        A = Read(0xB7C2 + X);
        R[0x077 + Y] = A;
        R[0x45E + Y] = A;
        X = R[0x10];
    LB807:
        A = R[(byte)(0xAF + X)];
        C = A >= 0xA0;
        if (A < 0xA0) goto LB81E;
        C = A >= 0xC0;
        _n = _z = (byte)(A - 0xC0);
        if (A >= 0xC0) goto LB815;
        C = (A & 1) != 0;
        A = (byte)(A >> 1);
        _n = _z = A;
        if (!C) goto LB81B;
    LB814:
        Back();
        return;
    LB815:
        From(0xB817); At_7DE40(); if (_to != 0xB817) return;
        LinkCollisionDetection_7D6C1();
        return;
    LB81B:
        Display_7EF11();
        return;
    LB81E:
        A = R[0x72C];
        Add(R[0x51B + X]);
        R[(byte)(0x4E + X)] = A;
        A = R[0x72A];
        Add(0x00);
        R[(byte)(0x3C + X)] = A;
        A = 0x00;
        _n = _z = A;
        R[0x40E + X] = A;
        Back();
        return;
    }

    private void EnemyRoutines1RaFlyingUnicornHead_4B833()
    {
        X = 0x82;
        A = R[0x02];
        A ^= 0x03;
        _n = _z = A;
        R[0x02] = A;
        At_7F0D7();
        return;
    }

    private void EnemyRoutinesHiddenRedJar_4B83E()
    {
        A = R[0xC9];
        _n = _z = A;
        if (A != 0) goto LB85E;
        From(0xB844); SwordHitDetectionMaybeProbablyPartOfItAtLeast_7E677(); if (_to != 0xB844) return;
        A = R[(byte)(0xA8 + X)];
        A &= 0x20;
        _n = _z = A;
        if (A == 0) goto LB85E;
        A = 0x11;
        R[(byte)(0xAF + X)] = A;
        A = 0x01;
        R[(byte)(0xA1 + X)] = A;
        R[(byte)(0xC2 + X)] = A;
        C = (R[0x40E + X] & 1) != 0;
        R[0x40E + X] = (byte)(R[0x40E + X] >> 1);
        A = R[(byte)(0x4E + X)];
        Add(0x03);
        _n = _z = A;
        R[(byte)(0x4E + X)] = A;
    LB85E:
        Back();
        return;
    }

    private void EnemyRoutinesMauGenerator_4B861()
    {
        A = R[0x12];
        C = (A & 0x80) != 0;
        A = (byte)(A << 1);
        A |= R[0x5C9];
        _n = _z = A;
        if (A != 0) { At_4B872(); return; }
        At_4B869(); return;
    }

    private void At_4B869()
    {
        X = 0x05;
    LB86B:
        A = R[(byte)(0xB6 + X)];
        if (A == 0) goto LB876;
        X--;
        _n = _z = X;
        if (X < 0x80) goto LB86B;
        At_4B872(); return;
    LB876:
        A = 0x02;
        R[(byte)(0xC2 + X)] = A;
        A = (byte)(A >> 1);
        R[(byte)(0xB6 + X)] = A;
        R[(byte)(0x1A + X)] = A;
        C = (A & 1) != 0;
        A = (byte)(A >> 1);
        R[0x40E + X] = A;
        A = R[0x29];
        Sub(0x02);
        R[(byte)(0x2A + X)] = A;
        A = 0x1C;
        R[(byte)(0xA1 + X)] = A;
        A = R[0xF7];
        A &= 0x03;
        if (A != 0) goto LB896;
        A = R[0x51B + X];
    LB896:
        A &= 0x01;
        Y = A;
        A = R[0x72C];
        Add(Read(0xB85F + Y));
        R[(byte)(0x4E + X)] = A;
        A = R[0x72A];
        Add(0x00);
        R[(byte)(0x3C + X)] = A;
        A = Read(0xB85F + Y);
        R[(byte)(0x71 + X)] = A;
        A = 0xFF;
        R[(byte)(0xBC + X)] = A;
        R[(byte)(0xAF + X)] = A;
        Y++;
        R[(byte)(0x60 + X)] = Y;
        R[0x00] = X;
        X = R[0x10];
        _n = _z = X;
        Back();
        return;
    }

    private void At_4B872()
    {
        X = R[0x10];
        _n = _z = X;
        C = true;
        Back();
        return;
    }

    private void EnemyRoutinesMauWolfHead_4B8BB()
    {
        From(0xB8BD); At_7DE40(); if (_to != 0xB8BD) return;
        From(0xB8C0); LinkCollisionDetection_7D6C1(); if (_to != 0xB8C0) return;
        R[(byte)(0xAF + X)]++;
        A = R[(byte)(0xAF + X)];
        A = (byte)(A >> 1);
        A = (byte)(A >> 1);
        A = (byte)(A >> 1);
        A = (byte)(A >> 1);
        A = (byte)(A >> 1);
        C = (A & 1) != 0;
        A = (byte)(A >> 1);
        if (C) goto LB8F0;
        A = R[(byte)(0xAF + X)];
        A &= 0x3F;
        _n = _z = A;
        if (A != 0) goto LB8ED;
        A = R[(byte)(0x60 + X)];
        _n = _z = A;
        R[0x05] = A;
        Push(A);
        From(0xB8DA); DetermineEnemyFacingDirectionRelativeToLink_7DC91(); if (_to != 0xB8DA) return;
        Y++;
        C = Y >= R[0x05];
        _n = _z = (byte)(Y - R[0x05]);
        if (Y != R[0x05]) goto LB8EA;
        From(0xB8E2); SpawnNewProjectile_7DBCE(); if (_to != 0xB8E2) return;
        if (C) goto LB8EA;
        A = 0x01;
        R[0x087 + Y] = A;
    LB8EA:
        A = Pull();
        _n = _z = A;
        R[(byte)(0x60 + X)] = A;
    LB8ED:
        SimpleHorizontalMovement_7DEB8();
        return;
    LB8F0:
        A &= 0x01;
        Y = A;
        A = Read(0xB85F + Y);
        _n = _z = A;
        R[0x57E + X] = A;
        SimpleVerticalMovement_7DEC8();
        return;
    }

    private void EnemyInitRoutinesEnergyBallShooterLeftRight_4B8FC()
    {
        A = R[(byte)(0xA1 + X)];
        C = true;
        Sub(0x15);
        _n = _z = A;
        R[(byte)(0x60 + X)] = A;
        Back();
        return;
    }

    private void EnemyRoutines1Mau_4B904()
    {
        X = 0x16;
        _n = _z = X;
        At_49EBA();
        return;
    }

    private void EnemyRoutinesMoa_4B909()
    {
        A = R[(byte)(0xAF + X)];
        A &= 0x03;
        if (A == 0) goto LB929;
        Y = 0x04;
        A = R[0x12];
        A &= 0x10;
        if (A != 0) goto LB919;
        Y = 0xFC;
    LB919:
        A = Y;
        _n = _z = A;
        R[0x57E + X] = A;
        From(0xB91F); SimpleVerticalMovement_7DEC8(); if (_to != 0xB91F) return;
        From(0xB922); SimpleHorizontalMovement_7DEB8(); if (_to != 0xB922) return;
        From(0xB925); At_7DE3D(); if (_to != 0xB925) return;
        From(0xB928); LinkCollisionDetection_7D6C1(); if (_to != 0xB928) return;
    LB929:
        A = R[(byte)(0xAF + X)];
        A &= 0x03;
        _n = _z = A;
        From(0xB92F);
        PullAddrFromTableFollowingThisJSRWithIndexOfAThe_7D385();
        return;
    }

    private void At_4B93C()
    {
        A = R[0x504 + X];
        _n = _z = A;
        if (A != 0) goto LB96C;
        Y = R[0x5F];
        A = R[0x72C];
        Add(Read(0xB937 + Y));
        R[(byte)(0x4E + X)] = A;
        A = R[0x72A];
        Add(0x00);
        R[(byte)(0x3C + X)] = A;
        A = Read(0xB939 + Y);
        R[(byte)(0x71 + X)] = A;
        A = 0x7D;
        R[(byte)(0x2A + X)] = A;
        R[(byte)(0x81 + X)] = Y;
        R[(byte)(0x60 + X)] = Y;
        A = 0x10;
        Y = R[0x70];
        if (Y != 0) goto LB967;
        A = 0x50;
    LB967:
        R[0x504 + X] = A;
        R[(byte)(0xAF + X)]++;
        _n = _z = R[(byte)(0xAF + X)];
    LB96C:
        Back();
        return;
    }

    private void At_4B96D()
    {
        A = R[0x504 + X];
        _n = _z = A;
        if (A != 0) goto LB979;
        A = 0x40;
        R[0x504 + X] = A;
        R[(byte)(0xAF + X)]++;
        _n = _z = R[(byte)(0xAF + X)];
    LB979:
        Back();
        return;
    }

    private void At_4B97C()
    {
        A = R[0x504 + X];
        if (A == 0) goto LB98E;
        R[(byte)(0x2A + X)]--;
        Y = R[(byte)(0x81 + X)];
        A = R[(byte)(0x71 + X)];
        C = false;
        Add(Read(0xB979 + Y));
        _n = _z = A;
        R[(byte)(0x71 + X)] = A;
        Back();
        return;
    LB98E:
        R[(byte)(0xAF + X)]++;
        _n = _z = R[(byte)(0xAF + X)];
        Back();
        return;
    }

    private void At_4B991()
    {
        A = R[0xC9];
        if (A == 0) goto LB99C;
        A = 0xBF;
        R[0x504 + X] = A;
        R[(byte)(0xAF + X)]++;
    LB99C:
        A = R[0x12];
        A &= 0x2F;
        A |= R[(byte)(0xA8 + X)];
        _n = _z = A;
        if (A != 0) { At_4B9BE(); return; }
        At_4B9A4(); return;
    }

    private void At_4B9A4()
    {
        From(0xB9A6); SpawnNewProjectile_7DBCE(); if (_to != 0xB9A6) return;
        if (C) { At_4B9BE(); return; }
        A = 0x07;
        R[0x087 + Y] = A;
        A = 0xFF;
        R[0x44C + Y] = A;
        A = 0x00;
        _n = _z = A;
        R[0x45E + Y] = A;
        R[0x077 + Y] = A;
        R[0x584 + Y] = A;
        At_4B9BE(); return;
    }

    private void At_4B9BE()
    {
        Back();
        return;
    }

    private void EnemyRoutinesDrippingColumn_4B9BF()
    {
        From(0xB9C1); Display_7EF11(); if (_to != 0xB9C1) return;
        R[(byte)(0xAF + X)]++;
        A = R[(byte)(0xAF + X)];
        A &= 0x3F;
        _n = _z = A;
        if (A != 0) { At_4B9F3(); return; }
        At_4B9CA(); return;
    }

    private void At_4B9CA()
    {
        From(0xB9CC); SpawnNewProjectile_7DBCE(); if (_to != 0xB9CC) return;
        if (C) { At_4B9F3(); return; }
        A = 0x08;
        R[0x087 + Y] = A;
        A = R[(byte)(0x4E + X)];
        Add(0x04);
        R[0x054 + Y] = A;
        A = R[0x030 + Y];
        Add(0x12);
        R[0x030 + Y] = A;
        A = 0x00;
        R[0x077 + Y] = A;
        R[0x584 + Y] = A;
        A = R[0x51B + X];
        A &= 0x07;
        _n = _z = A;
        R[0x44C + Y] = A;
        At_4B9F3(); return;
    }

    private void At_4B9F3()
    {
        Back();
        return;
    }

    private void EnemyInitRoutinesRaUnicornHead_4B9F4()
    {
        A = R[0x29];
        Sub(0x20);
        R[(byte)(0x2A + X)] = A;
        Y = R[0x5F];
        A = R[0x72C];
        Add(Read(0xBA17 + Y));
        R[(byte)(0x4E + X)] = A;
        A = R[0x72A];
        Add(0x00);
        R[(byte)(0x3C + X)] = A;
        A = Read(0xBA19 + Y);
        _n = _z = A;
        R[(byte)(0x71 + X)] = A;
        From(0xBA12); At_7DAC7(); if (_to != 0xBA12) return;
        R[(byte)(0xAF + X)] = A;
        DetermineEnemyFacingDirectionRelativeToLink_7DC91();
        return;
    }

    private void EnemyRoutinesRaUnicornHead_4BA20()
    {
        A = R[0xC9];
        A &= 0x0C;
        _n = _z = A;
        if (A == 0) goto LBA2E;
        A = R[0x5C9];
        _n = _z = A;
        if (A != 0) goto LBA53;
        From(0xBA2D); EnemyInitRoutinesRaUnicornHead_4B9F4(); if (_to != 0xBA2D) return;
    LBA2E:
        From(0xBA30); EnemyStopsWhenHit_7DA02(); if (_to != 0xBA30) return;
        A = R[(byte)(0xAF + X)];
        A &= 0x01;
        Y = A;
        A = R[0x57E + X];
        C = false;
        Add(Read(0xBA1C + Y));
        R[0x57E + X] = A;
        T = Read(0xBA1E + Y);
        C = A >= T;
        _n = _z = (byte)(A - T);
        if (_z != 0) goto LBA47;
        R[(byte)(0xAF + X)]++;
        _n = _z = R[(byte)(0xAF + X)];
    LBA47:
        From(0xBA49); SimpleVerticalMovement_7DEC8(); if (_to != 0xBA49) return;
        From(0xBA4C); SimpleHorizontalMovement_7DEB8(); if (_to != 0xBA4C) return;
        From(0xBA4F); At_7DE40(); if (_to != 0xBA4F) return;
        LinkCollisionDetection_7D6C1();
        return;
    LBA53:
        Back();
        return;
    }

    private void EnemyRoutinesGuma_4BA57()
    {
        A = R[0x12];
        if (A != 0) goto LBA60;
        A = 0xD0;
        R[0x57E + X] = A;
    LBA60:
        A = R[(byte)(0xAF + X)];
        C = A >= 0xD8;
        if (A >= 0xD8) goto LBA6D;
        A &= 0x1F;
        _n = _z = A;
        if (A != 0) goto LBA6D;
        From(0xBA6C); IncreaseAnimationFrameAndSetTimerForNextAIMaybe_4BC23(); if (_to != 0xBA6C) return;
    LBA6D:
        A = R[0x504 + X];
        C = A >= 0x01;
        _n = _z = (byte)(A - 0x01);
        if (A != 0x01) goto LBA90;
        R[(byte)(0x81 + X)] = A;
        From(0xBA78); SpawnNewProjectile_7DBCE(); if (_to != 0xBA78) return;
        if (C) goto LBA90;
        A = 0x06;
        R[0x087 + Y] = A;
        A = 0xD5;
        R[0x584 + Y] = A;
        A = R[0x077 + Y];
        C = (A & 0x80) != 0;
        A = (byte)(A << 1);
        A = R[0x077 + Y];
        A = (byte)(A >> 1 | (C ? 0x80 : 0));
        R[0x077 + Y] = A;
    LBA90:
        A = R[(byte)(0xAF + X)];
        A = (byte)(A << 1);
        C = (A & 0x80) != 0;
        A = (byte)(A << 1);
        A = 0x00;
        _c = (A & 0x80) != 0;
        A = (byte)(A << 1 | (C ? 1 : 0));
        C = _c;
        Y = A;
        A = Read(0xBA54 + Y);
        _n = _z = A;
        R[(byte)(0x71 + X)] = A;
        From(0xBA9F); Gravity_7DEBE(); if (_to != 0xBA9F) return;
        R[(byte)(0xAF + X)]++;
        _n = _z = R[(byte)(0xAF + X)];
        From(0xBAA4); At_7EA32(); if (_to != 0xBAA4) return;
        A = R[(byte)(0xA8 + X)];
        A &= 0x04;
        _n = _z = A;
        if (A == 0) goto LBAAE;
        From(0xBAAD); FloorYPosition_7DAC1(); if (_to != 0xBAAD) return;
    LBAAE:
        From(0xBAB0); At_49E17(); if (_to != 0xBAB0) return;
        From(0xBAB3); At_7DE3D(); if (_to != 0xBAB3) return;
        From(0xBAB6); LinkCollisionDetection_7D6C1(); if (_to != 0xBAB6) return;
        A = R[0x12];
        A &= 0x0F;
        _n = _z = A;
        if (A != 0) goto LBAC0;
        DetermineEnemyFacingDirectionRelativeToLink_7DC91();
        return;
    LBAC0:
        Back();
        return;
    }

    private void EnemyRoutinesHelmetheadGooma_4BAC3()
    {
        goto LBAC3;
    LB4AD:
        A = 0x06;
        _n = _z = A;
        R[0x444 + X] = A;
        From(0xB4B4); At_4BE8B(); if (_to != 0xB4B4) return;
        From(0xB4B7); RelatedToHorsehead_4BC4E(); if (_to != 0xB4B7) return;
        From(0xB4BA); At_7E579(); if (_to != 0xB4BA) return;
        From(0xB4BD); At_4B53B(); if (_to != 0xB4BD) return;
        A = 0x12;
        _n = _z = A;
        From(0xB4C2); At_49C45(); if (_to != 0xB4C2) return;
        A = R[(byte)(0x60 + X)];
        _n = _z = A;
        Push(A);
        From(0xB4C8); DetermineEnemyFacingDirectionRelativeToLink_7DC91(); if (_to != 0xB4C8) return;
        A = Pull();
        R[0x00] = A;
        A = R[0x12];
        A &= 0x1F;
        if (A == 0) goto LB4D6;
        A = R[0x00];
        R[(byte)(0x60 + X)] = A;
    LB4D6:
        A = R[(byte)(0xAF + X)];
        C = (A & 0x80) != 0;
        A = (byte)(A << 1);
        _z = A;
        R[(byte)(0x71 + X)] = A;
        if (_z == 0) goto LB4EC;
        if (!C) goto LB4E0;
        Y++;
    LB4E0:
        A = Read(0xB0AA + Y);
        R[(byte)(0x71 + X)] = A;
        A = R[0x12];
        C = (A & 1) != 0;
        A = (byte)(A >> 1);
        if (!C) goto LB4EC;
        R[(byte)(0xAF + X)]--;
    LB4EC:
        A = R[0x0F];
        if (A < 0x80) goto LB4F2;
        A ^= 0xFF;
    LB4F2:
        C = A >= 0x60;
        _n = _z = (byte)(A - 0x60);
        if (A < 0x60) goto LB4FF;
        At_4B4F6(); return;
    LB4FF:
        C = A >= 0x40;
        if (A < 0x40) goto LB511;
        A = R[0x12];
        A &= 0x3F;
        _n = _z = A;
        if (A != 0) goto LB510;
        A = R[0x51B + X];
        A &= 0x03;
        _n = _z = A;
        if (A != 0) { At_4B4F6(); return; }
    LB510:
        Back();
        return;
    LB511:
        A = R[0x51B + X];
        A &= 0x07;
        A |= R[(byte)(0x81 + X)];
        A |= R[0x504 + X];
        if (A != 0) goto LB522;
        A = 0x2F;
        _n = _z = A;
        From(0xB521); At_4B557(); if (_to != 0xB521) return;
    LB522:
        A = R[(byte)(0xAF + X)];
        C = (A & 0x80) != 0;
        A = (byte)(A << 1);
        _n = _z = A;
        if (A != 0) goto LB53A;
        A = R[0x51B + X];
        A &= 0x07;
        _n = _z = A;
        if (A != 0) goto LB53A;
        From(0xB530); At_4B4F6(); if (_to != 0xB530) return;
        A = R[0x51B + X];
        A &= 0x80;
        A |= R[(byte)(0xAF + X)];
        _n = _z = A;
        R[(byte)(0xAF + X)] = A;
    LB53A:
        Back();
        return;
    LBAC3:
        A = R[0x706];
        _n = _z = A;
        if (A == 0) goto LBACB;
        goto LB4AD;
    LBACB:
        From(0xBACD); At_4BE8B(); if (_to != 0xBACD) return;
        From(0xBAD0); RelatedToHorsehead_4BC4E(); if (_to != 0xBAD0) return;
        A = 0x06;
        Y = R[0x706];
        _n = _z = Y;
        if (Y == 0) goto LBADA;
        A = 0x12;
        _n = _z = A;
    LBADA:
        From(0xBADC); At_4BB71(); if (_to != 0xBADC) return;
        A = R[0x12];
        A &= 0x7F;
        _n = _z = A;
        if (A != 0) goto LBAFA;
        From(0xBAE5); SpawnNewProjectile_7DBCE(); if (_to != 0xBAE5) return;
        if (C) goto LBAFA;
        A = 0x02;
        R[0x087 + Y] = A;
        A = R[0x030 + Y];
        Sub(0x08);
        R[0x030 + Y] = A;
        A = 0x02;
        R[0x584 + Y] = A;
    LBAFA:
        A = R[0x5DE];
        if (A != 0) goto LBB55;
        A = R[(byte)(0xA8 + X)];
        A &= 0x20;
        _n = _z = A;
        if (A == 0) goto LBB54;
        A = R[(byte)(0x81 + X)];
        C = A >= 0x02;
        _n = _z = (byte)(A - 0x02);
        if (A == 0x02) goto LBB54;
        A = 0x10;
        _n = _z = A;
        R[0x5DE] = A;
        From(0xBB12); At_4B869(); if (_to != 0xBB12) return;
        if (C) goto LBB54;
        Y = R[0x00];
        A = R[(byte)(0x2A + X)];
        Sub(0x0C);
        R[0x02A + Y] = A;
        A = R[(byte)(0x4E + X)];
        R[0x04E + Y] = A;
        A = R[(byte)(0x3C + X)];
        R[0x03C + Y] = A;
        A = R[(byte)(0x60 + X)];
        R[0x060 + Y] = A;
        A = 0x22;
        R[0x0A1 + Y] = A;
        A = 0x00;
        R[0x444 + Y] = A;
        R[0x0AF + Y] = A;
        A = 0xD0;
        R[0x57E + Y] = A;
        R[0x0C2 + Y] = A;
        A = R[(byte)(0x60 + X)];
        X = A;
        A = Read(0xBAC0 + X);
        R[0x071 + Y] = A;
        X = R[0x10];
        A = R[(byte)(0x81 + X)];
        R[0x081 + Y] = A;
        R[(byte)(0x81 + X)]++;
        _n = _z = R[(byte)(0x81 + X)];
    LBB54:
        Back();
        return;
    LBB55:
        A = R[0x12];
        A &= 0x03;
        _n = _z = A;
        if (A != 0) goto LBB5E;
        R[0x5DE]--;
        _n = _z = R[0x5DE];
    LBB5E:
        Back();
        return;
    }

    private void EnemyRoutinesHorsehead_4BB5F()
    {
        From(0xBB61); At_4BE8B(); if (_to != 0xBB61) return;
        From(0xBB64); RelatedToHorsehead_4BC4E(); if (_to != 0xBB64) return;
        From(0xBB67); At_7E579(); if (_to != 0xBB67) return;
        From(0xBB6A); At_4BC11(); if (_to != 0xBB6A) return;
        A = R[0x12];
        if (A != 0) goto LBB6F;
    LBB6F:
        A = 0x04;
        _n = _z = A;
        At_4BB71(); return;
    }

    private void At_4BB71()
    {
        From(0xBB73); At_49C45(); if (_to != 0xBB73) return;
        A = R[(byte)(0x60 + X)];
        _n = _z = A;
        Push(A);
        From(0xBB79); DetermineEnemyFacingDirectionRelativeToLink_7DC91(); if (_to != 0xBB79) return;
        Y++;
        R[0x01] = Y;
        A = Pull();
        R[0x00] = A;
        A = R[(byte)(0xA1 + X)];
        if (A != 0x20) goto LBB8A;
        A = R[(byte)(0x81 + X)];
        if (A != 0) goto LBB90;
    LBB8A:
        A = R[0x12];
        A &= 0x1F;
        if (A == 0) goto LBB94;
    LBB90:
        A = R[0x00];
        R[(byte)(0x60 + X)] = A;
    LBB94:
        A = 0x00;
        R[(byte)(0x71 + X)] = A;
        A = R[(byte)(0xAF + X)];
        C = (A & 0x80) != 0;
        A = (byte)(A << 1);
        if (A == 0) goto LBBB2;
        if (!C) goto LBBA0;
        Y++;
    LBBA0:
        A = R[0x01];
        C = A >= R[(byte)(0x60 + X)];
        _n = _z = (byte)(A - R[(byte)(0x60 + X)]);
        if (A != R[(byte)(0x60 + X)]) { At_4BBC4(); return; }
        A = Read(0xBA53 + Y);
        R[(byte)(0x71 + X)] = A;
        A = R[0x12];
        C = (A & 1) != 0;
        A = (byte)(A >> 1);
        if (!C) goto LBBB2;
        R[(byte)(0xAF + X)]--;
    LBBB2:
        A = R[0x0F];
        if (A < 0x80) goto LBBB8;
        A ^= 0xFF;
    LBBB8:
        C = A >= 0x60;
        _n = _z = (byte)(A - 0x60);
        if (A < 0x60) goto LBBC5;
        At_4BBBC(); return;
    LBBC5:
        C = A >= 0x20;
        if (A < 0x20) goto LBBD7;
        A = R[0x12];
        A &= 0x3F;
        _n = _z = A;
        if (A != 0) goto LBBD6;
        A = R[0x51B + X];
        A &= 0x03;
        _n = _z = A;
        if (A != 0) { At_4BBBC(); return; }
    LBBD6:
        Back();
        return;
    LBBD7:
        A = R[(byte)(0xA1 + X)];
        C = A >= 0x20;
        if (A != 0x20) goto LBBF8;
        A = R[0x51B + X];
        A &= 0x07;
        A |= R[(byte)(0x81 + X)];
        if (A != 0) goto LBBF8;
        A = R[(byte)(0x60 + X)];
        _n = _z = A;
        Push(A);
        From(0xBBEB); DetermineEnemyFacingDirectionRelativeToLink_7DC91(); if (_to != 0xBBEB) return;
        A = Pull();
        R[(byte)(0x60 + X)] = A;
        Y++;
        A = Y;
        C = A >= R[(byte)(0x60 + X)];
        _n = _z = (byte)(A - R[(byte)(0x60 + X)]);
        if (A != R[(byte)(0x60 + X)]) goto LBBF8;
        From(0xBBF7); IncreaseAnimationFrameAndSetTimerForNextAIMaybe_4BC23(); if (_to != 0xBBF7) return;
    LBBF8:
        A = R[(byte)(0xAF + X)];
        C = (A & 0x80) != 0;
        A = (byte)(A << 1);
        _n = _z = A;
        if (A != 0) goto LBC10;
        A = R[0x51B + X];
        A &= 0x07;
        _n = _z = A;
        if (A != 0) goto LBC10;
        From(0xBC06); At_4BBBC(); if (_to != 0xBC06) return;
        A = R[0x51B + X];
        A &= 0x80;
        A |= R[(byte)(0xAF + X)];
        _n = _z = A;
        R[(byte)(0xAF + X)] = A;
    LBC10:
        Back();
        return;
    }

    private void At_4BBBC()
    {
        A = R[(byte)(0xAF + X)];
        A &= 0x7F;
        A |= 0x10;
        _n = _z = A;
        R[(byte)(0xAF + X)] = A;
        At_4BBC4(); return;
    }

    private void At_4BBC4()
    {
        Back();
        return;
    }

    private void At_4BC11()
    {
        A = R[(byte)(0x81 + X)];
        _n = _z = A;
        if (A == 0) { At_4BC2A(); return; }
        Y = R[0x504 + X];
        _n = _z = Y;
        if (Y != 0) { At_4BC2A(); return; }
        A = R[(byte)(0x81 + X)];
        C = A >= 0x02;
        _n = _z = (byte)(A - 0x02);
        if (A != 0x02) { IncreaseAnimationFrameAndSetTimerForNextAIMaybe_4BC23(); return; }
        Y--;
        _n = _z = Y;
        R[(byte)(0x81 + X)] = Y;
        IncreaseAnimationFrameAndSetTimerForNextAIMaybe_4BC23(); return;
    }

    private void IncreaseAnimationFrameAndSetTimerForNextAIMaybe_4BC23()
    {
        R[(byte)(0x81 + X)]++;
        A = 0x0F;
        _n = _z = A;
        R[0x504 + X] = A;
        At_4BC2A(); return;
    }

    private void At_4BC2A()
    {
        Back();
        return;
    }

    private void RelatedToHorsehead_4BC4E()
    {
        From(0xBC50); Display_7EF11(); if (_to != 0xBC50) return;
        From(0xBC53); At_49E17(); if (_to != 0xBC53) return;
        From(0xBC56); At_7E617(); if (_to != 0xBC56) return;
        From(0xBC59); At_7DE3D(); if (_to != 0xBC59) return;
        From(0xBC5C); LinkCollisionDetection_7D6C1(); if (_to != 0xBC5C) return;
        A = 0x01;
        C = A >= R[(byte)(0xB6 + X)];
        _n = _z = (byte)(A - R[(byte)(0xB6 + X)]);
        if (A == R[(byte)(0xB6 + X)]) goto LBC75;
        R[(byte)(0xB6 + X)] = A;
        A = 0xFF;
        Y = R[(byte)(0xA1 + X)];
        Write(0x6E1D + Y, A);
        R[0x504 + X] = A;
        C = (A & 1) != 0;
        A = (byte)(A >> 1);
        R[0x40E + X] = A;
        A = Pull();
        A = Pull();
        _n = _z = A;
    LBC75:
        Back();
        return;
    }

    private void EnemyInitRoutinesHelmetheadGoomaBarba_4BC7E()
    {
        From(0xBC80); EnemyInitRoutinesHorseheadRebonack_4BCA1(); if (_to != 0xBC80) return;
        Y = 0x00;
        A = R[0x706];
        if (A == 0) goto LBC89;
        Y++;
    LBC89:
        A = Read(0xBC76 + Y);
        R[(byte)(0xC2 + X)] = A;
        A = Read(0xBC78 + Y);
        Write(0x6DF6, A);
        A = Read(0xBC7A + Y);
        Write(0x6E1A, A);
        A = Read(0xBC7C + Y);
        _n = _z = A;
        Write(0x6E3E, A);
        Back();
        return;
    }

    private void EnemyInitRoutinesHorseheadRebonack_4BCA1()
    {
        X = 0x01;
        _n = _z = X;
        From(0xBCA5); At_7C2A6(); if (_to != 0xBCA5) return;
        X = R[0x10];
        C = A >= 0x00;
        _n = _z = (byte)(A - 0x00);
        if (A != 0x00) goto LBCAF;
        R[(byte)(0xB6 + X)] = A;
        Back();
        return;
    LBCAF:
        A = 0x02;
        R[0x444 + X] = A;
        A = 0x07;
        Y = R[(byte)(0xA1 + X)];
        _n = _z = Y;
        Write(0x6E1D + Y, A);
        Back();
        return;
    }

    private void EnemyRoutinesTinsuit_4BCBC()
    {
        From(0xBCBE); EnemyStopsWhenHit_7DA02(); if (_to != 0xBCBE) return;
        From(0xBCC1); At_7DE3D(); if (_to != 0xBCC1) return;
        From(0xBCC4); LinkCollisionDetection_7D6C1(); if (_to != 0xBCC4) return;
        A = R[(byte)(0xA8 + X)];
        A &= 0x04;
        _n = _z = A;
        if (A == 0) goto LBCD5;
        From(0xBCCD); FloorYPosition_7DAC1(); if (_to != 0xBCCD) return;
        A = 0xF0;
        R[0x57E + X] = A;
        R[(byte)(0xAF + X)]++;
        _n = _z = R[(byte)(0xAF + X)];
    LBCD5:
        From(0xBCD7); Gravity_7DEBE(); if (_to != 0xBCD7) return;
        A = R[(byte)(0xA8 + X)];
        A &= 0x03;
        _n = _z = A;
        if (A == 0) goto LBCE1;
        From(0xBCE0); ChangeEnemyFacingDirectionAndXVelocity_7E8EB(); if (_to != 0xBCE0) return;
    LBCE1:
        SimpleHorizontalMovement_7DEB8();
        return;
    }

    private void EnemyRoutinesFloatingHelmet_4BCEF()
    {
        From(0xBCF1); Display_7EF11(); if (_to != 0xBCF1) return;
        From(0xBCF4); At_7E4D9(); if (_to != 0xBCF4) return;
        From(0xBCF7); LinkCollisionDetection_7D6C1(); if (_to != 0xBCF7) return;
        From(0xBCFA); SimpleHorizontalMovement_7DEB8(); if (_to != 0xBCFA) return;
        A = R[(byte)(0x2A + X)];
        Y = R[(byte)(0xAF + X)];
        C = Y >= 0x03;
        if (Y >= 0x03) goto LBD24;
        C = A >= 0xC4;
        _n = _z = (byte)(A - 0xC4);
        if (A < 0xC4) goto LBD21;
        A = 0x30;
        R[0x504 + X] = A;
        R[(byte)(0xAF + X)]++;
        A = Read(0xBCEC + Y);
        R[0x57E + X] = A;
        A = 0x10;
        R[0xEE] = A;
        A = 0xC3;
        R[(byte)(0x2A + X)] = A;
        A = R[(byte)(0x71 + X)];
        C = (A & 0x80) != 0;
        A = (byte)(A << 1);
        _c = (R[(byte)(0x71 + X)] & 1) != 0;
        R[(byte)(0x71 + X)] = (byte)(R[(byte)(0x71 + X)] >> 1 | (C ? 0x80 : 0));
        C = _c;
        _n = _z = R[(byte)(0x71 + X)];
    LBD21:
        Gravity_7DEBE();
        return;
    LBD24:
        Y = R[0x444 + X];
        _n = _z = Y;
        if (Y != 0) goto LBD3E;
        C = A >= 0x70;
        _n = _z = (byte)(A - 0x70);
        if (A < 0x70) goto LBD3E;
        A = 0x00;
        R[(byte)(0x71 + X)] = A;
        R[0x57E + X] = A;
        Y = R[0x504 + X];
        _n = _z = Y;
        if (Y != 0) goto LBD3D;
        R[(byte)(0x2A + X)]--;
        R[(byte)(0x2A + X)]--;
        _n = _z = R[(byte)(0x2A + X)];
    LBD3D:
        Back();
        return;
    LBD3E:
        R[0x444 + X] = A;
        From(0xBD43); SimpleVerticalMovement_7DEC8(); if (_to != 0xBD43) return;
        A = R[(byte)(0xAF + X)];
        A &= 0x01;
        Y = A;
        A = R[0x57E + X];
        C = false;
        Add(Read(0xBCE6 + Y));
        R[0x57E + X] = A;
        T = Read(0xBCE4 + Y);
        C = A >= T;
        _z = (byte)(A - T);
        if (_z != 0) goto LBD5A;
        R[(byte)(0xAF + X)]++;
    LBD5A:
        A = R[0x12];
        _n = _z = A;
        if (A != 0) goto LBD66;
        From(0xBD60); DetermineEnemyFacingDirectionRelativeToLink_7DC91(); if (_to != 0xBD60) return;
        A = Read(0xBCE8 + Y);
        R[(byte)(0x71 + X)] = A;
    LBD66:
        R[0x401 + X]++;
        A = R[0x401 + X];
        C = (A & 0x80) != 0;
        A = (byte)(A << 1);
        _n = _z = A;
        if (A != 0) { At_4BD72(); return; }
        From(0xBD71); At_49BE5(); if (_to != 0xBD71) return;
        At_4BD72(); return;
    }

    private void At_4BD72()
    {
        Back();
        return;
    }

    private void EnemyRoutines1HelmetheadGooma_4BD75()
    {
        goto LBD75;
    LB5AE:
        A = R[(byte)(0x2A + X)];
        R[0x00] = A;
        A = R[0x0CD];
        R[0x01] = A;
        A = R[(byte)(0x60 + X)];
        R[0x02] = A;
        A = 0x02;
        Y = R[0x40E + X];
        if (Y == 0) goto LB5C5;
        A = Y;
        A &= 0x03;
    LB5C5:
        R[0x06] = A;
        Y = 0x00;
        A = R[(byte)(0x71 + X)];
        A |= R[(byte)(0x81 + X)];
        if (A == 0) goto LB600;
        A = R[0x728];
        if (A == 0) goto LB600;
        A = R[(byte)(0xAF + X)];
        Y = 0x09;
        A &= 0x7F;
        if (A == 0) goto LB5E7;
        A &= 0x07;
        C = true;
        Sub(0x03);
        C = A >= 0x03;
        if (A >= 0x03) goto LB5E7;
        Y = 0x12;
    LB5E7:
        A = Read(0x6E3E);
        if (A >= 0x80) goto LB600;
        A = R[(byte)(0x81 + X)];
        if (A == 0) goto LB600;
        Y = 0x24;
        C = A >= 0x02;
        if (A == 0x02) goto LB600;
        Y = 0x1B;
        A = R[0x12];
        A &= 0x08;
        if (A != 0) goto LB600;
        Y = 0x00;
    LB600:
        A = Y;
        X = A;
        Y = 0x60;
        _n = _z = Y;
        From(0xB606); At_4B72D(); if (_to != 0xB606) return;
        From(0xB609); At_4B72D(); if (_to != 0xB609) return;
        From(0xB60C); At_4B72D(); if (_to != 0xB60C) return;
        X = R[0x10];
        A = Read(0x6E3E);
        if (A >= 0x80) goto LB653;
        A = R[(byte)(0x81 + X)];
        if (A == 0x02) goto LB656;
        C = A >= 0x01;
        if (A != 0x01) goto LB653;
        A = R[0x504 + X];
        A = (byte)(A >> 1);
        A &= 0x07;
        Y = R[0x02];
        C = Y >= 0x01;
        if (Y != 0x01) goto LB62C;
        A ^= 0x07;
    LB62C:
        Y = A;
        A = R[0xC9];
        if (A != 0) goto LB653;
        A = R[(byte)(0x2A + X)];
        C = false;
        AddOnly(Read(0xB59E + Y));
        R[0x240] = A;
        R[0x244] = A;
        A = R[0xCD];
        C = false;
        AddOnly(Read(0xB5A6 + Y));
        R[0x243] = A;
        C = false;
        Add(0x08);
        R[0x247] = A;
        A = R[0xC9];
        if (A != 0) goto LB653;
        goto LB709;
    LB653:
        goto LB728;
    LB656:
        R[0x05] = Y;
        Y = R[(byte)(0x60 + X)];
        A = R[0x0CD];
        C = false;
        Add(Read(0xB589 + Y));
        Y--;
        _n = _z = Y;
        if (Y == 0) goto LB66C;
        Push(A);
        Push(Flags);
        A = Pull();
        A ^= 0x01;
        Push(A);
        Flags = Pull();
        A = Pull();
    LB66C:
        if (!C) goto LB671;
    LB66E:
        goto LB728;
    LB671:
        Y = R[0xC9];
        if (Y != 0) goto LB66E;
        Y = R[0x05];
        R[0x203 + Y] = A;
        R[0x207 + Y] = A;
        A = R[0x1FE + Y];
        R[0x202 + Y] = A;
        R[0x206 + Y] = A;
        A = R[(byte)(0x2A + X)];
        R[0x200 + Y] = A;
        C = false;
        AddOnly(0x10);
        R[0x204 + Y] = A;
        A = 0x27;
        R[0x201 + Y] = A;
        A = 0x2F;
        R[0x205 + Y] = A;
        A = R[0x12];
        A = (byte)(A >> 1);
        A &= 0x07;
        Y = A;
        A = R[(byte)(0x60 + X)];
        if (A != 0x02) goto LB6AC;
        A = Y;
        C = false;
        AddOnly(0x08);
        Y = A;
    LB6AC:
        A = R[0x0CD];
        C = false;
        Add(Read(0xB58C + Y));
        Y = R[(byte)(0x60 + X)];
        Y--;
        _n = _z = Y;
        if (Y == 0) goto LB6C0;
        Push(A);
        Push(Flags);
        A = Pull();
        A ^= 0x01;
        Push(A);
        Flags = Pull();
        A = Pull();
    LB6C0:
        if (!C) goto LB6C5;
        goto LB728;
    LB6C5:
        R[0x243] = A;
        C = false;
        AddOnly(0x08);
        R[0x247] = A;
        Y = R[(byte)(0x60 + X)];
        A = R[0x12];
        A &= 0x01;
        A = (byte)(A << 1);
        A = (byte)(A << 1);
        C = (A & 0x80) != 0;
        A = (byte)(A << 1);
        AddOnly(R[0x243]);
        C = false;
        AddOnly(Read(0xB59B + Y));
        R[0x293] = A;
        C = false;
        AddOnly(0x10);
        R[0x297] = A;
        A = 0xBE;
        R[0x291] = A;
        R[0x295] = A;
        A = R[0x242];
        R[0x292] = A;
        R[0x296] = A;
        A = R[(byte)(0x2A + X)];
        C = false;
        Add(0x12);
        R[0x240] = A;
        R[0x244] = A;
        R[0x290] = A;
        R[0x294] = A;
    LB709:
        A = R[0x262];
        A |= 0x03;
        R[0x242] = A;
        R[0x246] = A;
        C = A >= 0x40;
        Y = 0xBA;
        A = 0xBC;
        R[0x241] = Y;
        R[0x245] = A;
        if (!C) goto LB728;
        R[0x241] = A;
        R[0x245] = Y;
    LB728:
        A = 0x30;
        _n = _z = A;
        R[(byte)(0x91 + X)] = A;
        Back();
        return;
    LBD75:
        A = R[0x706];
        if (A == 0) goto LBD7D;
        goto LB5AE;
    LBD7D:
        Y = 0x50;
        A = R[(byte)(0xAF + X)];
        X = 0x6C;
        A &= 0x7F;
        _n = _z = A;
        if (A == 0) goto LBD92;
        A &= 0x07;
        C = true;
        Sub(0x03);
        C = A >= 0x03;
        _n = _z = (byte)(A - 0x03);
        if (A >= 0x03) goto LBD92;
        X = 0x70;
        _n = _z = X;
    LBD92:
        From(0xBD94); At_7F1F4(); if (_to != 0xBD94) return;
        From(0xBD97); At_7F0D7(); if (_to != 0xBD97) return;
        A = R[0xC9];
        A &= 0x0C;
        _n = _z = A;
        if (A != 0) { At_4BD72(); return; }
        A = R[0x1F0 + Y];
        C = true;
        Sub(0x0C);
        Add(R[0x5DE]);
        R[0x00] = A;
        Y = 0x60;
        _n = _z = Y;
        From(0xBDAD); At_4BDD6(); if (_to != 0xBDAD) return;
        A = Read(0x6E3E);
        _n = _z = A;
        if (A >= 0x80) goto LBDCD;
        A = R[(byte)(0x60 + X)];
        _n = _z = A;
        Push(A);
        From(0xBDB8); DetermineEnemyFacingDirectionRelativeToLink_7DC91(); if (_to != 0xBDB8) return;
        A = Pull();
        R[(byte)(0x60 + X)] = A;
        Y++;
        A = Y;
        C = A >= R[(byte)(0x60 + X)];
        _n = _z = (byte)(A - R[(byte)(0x60 + X)]);
        if (A == R[(byte)(0x60 + X)]) goto LBDCD;
        A = R[0x262];
        A ^= 0x40;
        _n = _z = A;
        R[0x262] = A;
        R[0x266] = A;
    LBDCD:
        Back();
        return;
    }

    private void EnemyRoutines1FloatingHelmet_4BDD0()
    {
        Y = R[(byte)(0x81 + X)];
        A = Read(0xBDCE + Y);
        Y = A;
        _n = _z = Y;
        At_4BDD6(); return;
    }

    private void At_4BDD6()
    {
        X = R[0x02];
        A = R[0x01];
        C = false;
        AddOnly(Read(0xBD72 + X));
        R[0x01] = A;
        X = R[0x10];
        A = R[(byte)(0x81 + X)];
        C = (A & 0x80) != 0;
        A = (byte)(A << 1);
        Add(0x74);
        X = A;
        _n = _z = X;
        At_7F0D7();
        return;
    }

    private void EnemyRoutines1Stalfos_4BDED()
    {
        A = Y;
        _n = _z = A;
        Push(A);
        From(0xBDF1); DetermineEnemyFacingDirectionRelativeToLink_7DC91(); if (_to != 0xBDF1) return;
        A = Pull();
        Y = A;
        A = R[0x4A0 + X];
        R[0x0E] = A;
        A = 0x00;
        R[0x0D] = A;
        A = R[0x57E + X];
        if (A == 0) goto LBE18;
        X = 0x34;
        C = (A & 0x80) != 0;
        A = (byte)(A << 1);
        if (C) goto LBE31;
        A = R[0x0E];
        if (A == 0) goto LBE13;
        A = R[0x0F];
        AddOnly(0x30);
        if (A >= 0x60) goto LBE2F;
    LBE13:
        X = 0x38;
        goto LBE31;
    LBE18:
        A = R[(byte)(0x81 + X)];
        X = 0x3C;
        if (A >= 0x02) goto LBE31;
        C = (A & 1) != 0;
        A = (byte)(A >> 1);
        if (!C) goto LBE27;
        A = 0x16;
        R[0x0D] = A;
    LBE27:
        X = 0x2C;
        A = R[0x12];
        A &= 0x08;
        if (A == 0) goto LBE31;
    LBE2F:
        X = 0x30;
    LBE31:
        R[0xD9] = X;
        A = X;
        C = false;
        Add(R[0x0D]);
        X = A;
        _n = _z = X;
        From(0xBE3A); At_7F1F4(); if (_to != 0xBE3A) return;
        From(0xBE3D); At_7F0D7(); if (_to != 0xBE3D) return;
        A = R[0xD9];
        if (A != 0x38) goto LBE57;
        A = R[0x1F2 + Y];
        A &= 0x3F;
        R[0x1F2 + Y] = A;
        R[0x1FA + Y] = A;
        A |= 0x40;
        R[0x1F6 + Y] = A;
        R[0x1FE + Y] = A;
    LBE57:
        A = R[(byte)(0x81 + X)];
        C = A >= 0x02;
        _n = _z = (byte)(A - 0x02);
        if (A != 0x02) goto LBE7A;
        A = R[0xC9];
        A |= R[0x57E + X];
        _n = _z = A;
        if (A != 0) goto LBE7A;
        A = Y;
        Push(A);
        Y = R[(byte)(0x60 + X)];
        A = R[0x01];
        Add(Read(0xBDEA + Y));
        R[0x01] = A;
        A = R[(byte)(0x2A + X)];
        R[0x00] = A;
        A = Pull();
        Y = A;
        X = 0x40;
        _n = _z = X;
        At_7F0D7();
        return;
    LBE7A:
        Back();
        return;
    }

    private void EnemyRoutines1Mago_4BE7B()
    {
        A = R[(byte)(0xAF + X)];
        X = 0x1A;
        C = A >= 0xD3;
        _n = _z = (byte)(A - 0xD3);
        if (A >= 0xD3) goto LBE85;
        X = 0x1E;
        _n = _z = X;
    LBE85:
        From(0xBE87); At_7F1F4(); if (_to != 0xBE87) return;
        At_7F0D7();
        return;
    }

    private void At_4BE8B()
    {
        A = R[0x728];
        if (A != 0) goto LBE9C;
        A = R[0x72A];
        if (A == 0) goto LBEF0;
        A = 0x08;
        R[0xEB] = A;
        R[0x728]++;
    LBE9C:
        Y = R[(byte)(0xA1 + X)];
        A = Read(0x6E1D + Y);
        _n = _z = A;
        if (A < 0x80) goto LBEF5;
        Y = R[0x40E + X];
        if (Y != 0) goto LBEF0;
        R[(byte)(0xB6 + X)]++;
        A = 0x0A;
        R[0xD9] = A;
        A = R[0x10];
        Push(A);
        X = 0x05;
    LBEB3:
        R[0x10] = X;
        A = 0x00;
        R[(byte)(0x87 + X)] = A;
        A = R[(byte)(0xB6 + X)];
        if (A == 0) goto LBEE5;
        C = A >= 0x01;
        if (A != 0x01) goto LBEE5;
        X++;
        Y = 0x01;
        _n = _z = Y;
        From(0xBEC6); At_7F27D(); if (_to != 0xBEC6) return;
        X = R[0x10];
        Y = R[0xD9];
        _n = _z = Y;
        if (Y != 0) goto LBEE2;
        A = R[0xC9];
        A &= 0x88;
        if (A != 0) goto LBEE5;
        Y = R[(byte)(0xA1 + X)];
        A = Read(0x6E41 + Y);
        Y = 0x09;
        A &= 0xA0;
        _n = _z = A;
        if (A >= 0x80) goto LBEE5;
        if (A == 0) goto LBEE2;
        Y = 0x01;
        _n = _z = Y;
    LBEE2:
        From(0xBEE4); At_7E726(); if (_to != 0xBEE4) return;
    LBEE5:
        X--;
        if (X < 0x80) goto LBEB3;
        A = Pull();
        R[0x10] = A;
        X = A;
        A = 0x80;
        R[0xEB] = A;
    LBEF0:
        A = Pull();
        A = Pull();
        _n = _z = A;
        Display_7EF11();
        return;
    LBEF5:
        Back();
        return;
    }

    private void At_4BEF6()
    {
        A = R[0xED];
        A |= 0x40;
        _n = _z = A;
        R[0xED] = A;
        Back();
        return;
    }

    private bool GoIn4(int at)
    {
        switch (at)
        {
            case 0x80EE: At_480EE(); return true;
            case 0x812F: At_4812F(); return true;
            case 0x8167: BuildAPointerWith81AndAValueFrom10165_48167(); return true;
            case 0x8199: ObjectsConstructionRoutinesObject1HighXWide_48199(); return true;
            case 0x819F: ObjectsConstructionRoutinesObject2HighXWide_4819F(); return true;
            case 0x81AD: At_481AD(); return true;
            case 0x81C0: ObjectsConstructionRoutinesObjectXHigh1WideSingl_481C0(); return true;
            case 0x81C6: ObjectsConstructionRoutinesObjectXHigh1Wide_481C6(); return true;
            case 0x81DD: At_481DD(); return true;
            case 0x81F0: GetTileCodesForObject_481F0(); return true;
            case 0x820E: ObjectsConstructionRoutinesLavaPit2HighBottomOfS_4820E(); return true;
            case 0x823E: ObjectsConstructionRoutinesElevator_4823E(); return true;
            case 0x8245: SmallObjectsConstructionRoutinesLockedDoor_48245(); return true;
            case 0x8259: SmallObjectsConstructionRoutinesWindow2High_48259(); return true;
            case 0x825D: SmallObjectsConstructionRoutinesMauStatueFacingL_4825D(); return true;
            case 0x8261: SmallObjectsConstructionRoutinesRaStatueFacingRi_48261(); return true;
            case 0x826D: SmallObjectsConstructionRoutinesIronknuckleStatu_4826D(); return true;
            case 0x826F: At_4826F(); return true;
            case 0x827D: At_4827D(); return true;
            case 0x8297: SmallObjectsConstructionRoutinesCrystalStatue_48297(); return true;
            case 0x82B6: ObjectsConstructionRoutinesPit2HighXWideExtendin_482B6(); return true;
            case 0x82CF: SmallObjectsConstructionRoutinesCloudLong_482CF(); return true;
            case 0x82D5: SmallObjectsConstructionRoutinesCloudShort_482D5(); return true;
            case 0x82D7: At_482D7(); return true;
            case 0x850C: RelatedToFalseWallMaybe_4850C(); return true;
            case 0x95AD: CodeRts1_495AD(); return true;
            case 0x965A: EnemyRoutinesStalfos_4965A(); return true;
            case 0x96A8: At_496A8(); return true;
            case 0x973D: At_4973D(); return true;
            case 0x974B: At_4974B(); return true;
            case 0x974E: At_4974E(); return true;
            case 0x9764: At_49764(); return true;
            case 0x9767: At_49767(); return true;
            case 0x9798: At_49798(); return true;
            case 0x97A2: At_497A2(); return true;
            case 0x97A3: At_497A3(); return true;
            case 0x97B5: At_497B5(); return true;
            case 0x97CC: EnemyRoutines1Tinsuit_497CC(); return true;
            case 0x97E1: EnemyRoutines1Guma_497E1(); return true;
            case 0x981D: EnemyRoutines1Horsehead_4981D(); return true;
            case 0x98AA: EnemyInitRoutinesBubbleSlow_498AA(); return true;
            case 0x98AE: EnemyInitRoutinesBubbleFast_498AE(); return true;
            case 0x98B0: At_498B0(); return true;
            case 0x98B6: EnemyInitRoutinesTinsuit_498B6(); return true;
            case 0x98B9: At_498B9(); return true;
            case 0x98EC: EnemyRoutines1DrippingColumn_498EC(); return true;
            case 0x98F8: At_498F8(); return true;
            case 0x9940: At_49940(); return true;
            case 0x9943: At_49943(); return true;
            case 0x995A: At_4995A(); return true;
            case 0x995C: At_4995C(); return true;
            case 0x995E: At_4995E(); return true;
            case 0x996A: Code996A_4996A(); return true;
            case 0x999F: At_4999F(); return true;
            case 0x99D0: At_499D0(); return true;
            case 0x99D1: EnemyRoutinesBubbleSlowFast_499D1(); return true;
            case 0x99E6: At_499E6(); return true;
            case 0x99F0: At_499F0(); return true;
            case 0x9A28: EnemyInitRoutinesGenerator_49A28(); return true;
            case 0x9A46: At_49A46(); return true;
            case 0x9A73: EnemyInitRoutinesCrystalSlotAndCrystal_49A73(); return true;
            case 0x9A8B: EnemyRoutinesCrystal_49A8B(); return true;
            case 0x9AD4: EnemyRoutinesCrystalSlot_49AD4(); return true;
            case 0x9AEB: RelatedToPlacingCrystalOntoStatue_49AEB(); return true;
            case 0x9B2B: CrystalFlyingUp_49B2B(); return true;
            case 0x9B47: At_49B47(); return true;
            case 0x9B56: At_49B56(); return true;
            case 0x9B86: At_49B86(); return true;
            case 0x9B88: At_49B88(); return true;
            case 0x9B95: At_49B95(); return true;
            case 0x9BDD: EnemyRoutinesEnergyBallShooterLeftRight_49BDD(); return true;
            case 0x9BE5: At_49BE5(); return true;
            case 0x9C3E: At_49C3E(); return true;
            case 0x9C45: At_49C45(); return true;
            case 0x9C8C: EnemyRoutinesIronKnuckle_49C8C(); return true;
            case 0x9D54: At_49D54(); return true;
            case 0x9D91: At_49D91(); return true;
            case 0x9E0F: At_49E0F(); return true;
            case 0x9E16: At_49E16(); return true;
            case 0x9E17: At_49E17(); return true;
            case 0x9E2C: At_49E2C(); return true;
            case 0x9E45: EnemyRoutines1IronKnuckle_49E45(); return true;
            case 0x9EBA: At_49EBA(); return true;
            case 0x9EC1: EnemyRoutinesTinsuitGenerator_49EC1(); return true;
            case 0xAAAD: CodeRts2_4AAAD(); return true;
            case 0xAB98: EnemyRoutinesFallingBlockGenerator_4AB98(); return true;
            case 0xABE9: EnemyRoutinesFallingBlock_4ABE9(); return true;
            case 0xACA2: At_4ACA2(); return true;
            case 0xACAD: At_4ACAD(); return true;
            case 0xACDA: At_4ACDA(); return true;
            case 0xAD0D: At_4AD0D(); return true;
            case 0xAD29: RelatedToHelmetheadMaybe0_4AD29(); return true;
            case 0xAD90: RelatedToHelmetheadMaybe1_4AD90(); return true;
            case 0xAD94: At_4AD94(); return true;
            case 0xAD9E: At_4AD9E(); return true;
            case 0xADA4: At_4ADA4(); return true;
            case 0xADA8: At_4ADA8(); return true;
            case 0xADB4: At_4ADB4(); return true;
            case 0xADB9: At_4ADB9(); return true;
            case 0xADBF: At_4ADBF(); return true;
            case 0xADD2: At_4ADD2(); return true;
            case 0xADD4: At_4ADD4(); return true;
            case 0xADD6: At_4ADD6(); return true;
            case 0xADE0: At_4ADE0(); return true;
            case 0xAE10: At_4AE10(); return true;
            case 0xAE11: At_4AE11(); return true;
            case 0xAE20: At_4AE20(); return true;
            case 0xAE30: At_4AE30(); return true;
            case 0xAE43: At_4AE43(); return true;
            case 0xAE46: At_4AE46(); return true;
            case 0xAE4F: At_4AE4F(); return true;
            case 0xAE7B: At_4AE7B(); return true;
            case 0xAEB2: At_4AEB2(); return true;
            case 0xAEBA: At_4AEBA(); return true;
            case 0xAEBD: At_4AEBD(); return true;
            case 0xAED3: At_4AED3(); return true;
            case 0xAF11: At_4AF11(); return true;
            case 0xAF12: At_4AF12(); return true;
            case 0xAF26: At_4AF26(); return true;
            case 0xAF55: At_4AF55(); return true;
            case 0xAF59: At_4AF59(); return true;
            case 0xAF5B: At_4AF5B(); return true;
            case 0xAF61: At_4AF61(); return true;
            case 0xAF91: At_4AF91(); return true;
            case 0xAFB3: At_4AFB3(); return true;
            case 0xAFBC: At_4AFBC(); return true;
            case 0xB082: At_4B082(); return true;
            case 0xB0AD: At_4B0AD(); return true;
            case 0xB0FE: At_4B0FE(); return true;
            case 0xB107: At_4B107(); return true;
            case 0xB11F: At_4B11F(); return true;
            case 0xB140: At_4B140(); return true;
            case 0xB153: At_4B153(); return true;
            case 0xB154: At_4B154(); return true;
            case 0xB16A: At_4B16A(); return true;
            case 0xB1C8: At_4B1C8(); return true;
            case 0xB1DE: At_4B1DE(); return true;
            case 0xB1E3: At_4B1E3(); return true;
            case 0xB1E9: At_4B1E9(); return true;
            case 0xB20D: At_4B20D(); return true;
            case 0xB23F: At_4B23F(); return true;
            case 0xB290: At_4B290(); return true;
            case 0xB33C: At_4B33C(); return true;
            case 0xB343: At_4B343(); return true;
            case 0xB362: At_4B362(); return true;
            case 0xB38A: At_4B38A(); return true;
            case 0xB3A8: At_4B3A8(); return true;
            case 0xB42C: At_4B42C(); return true;
            case 0xB439: At_4B439(); return true;
            case 0xB477: At_4B477(); return true;
            case 0xB47D: At_4B47D(); return true;
            case 0xB485: At_4B485(); return true;
            case 0xB48B: At_4B48B(); return true;
            case 0xB4F6: At_4B4F6(); return true;
            case 0xB53B: At_4B53B(); return true;
            case 0xB557: At_4B557(); return true;
            case 0xB55C: At_4B55C(); return true;
            case 0xB72D: At_4B72D(); return true;
            case 0xB7B0: EnemyRoutines1Bubble_4B7B0(); return true;
            case 0xB7C5: EnemyRoutinesMago_4B7C5(); return true;
            case 0xB833: EnemyRoutines1RaFlyingUnicornHead_4B833(); return true;
            case 0xB83E: EnemyRoutinesHiddenRedJar_4B83E(); return true;
            case 0xB861: EnemyRoutinesMauGenerator_4B861(); return true;
            case 0xB869: At_4B869(); return true;
            case 0xB872: At_4B872(); return true;
            case 0xB8BB: EnemyRoutinesMauWolfHead_4B8BB(); return true;
            case 0xB8FC: EnemyInitRoutinesEnergyBallShooterLeftRight_4B8FC(); return true;
            case 0xB904: EnemyRoutines1Mau_4B904(); return true;
            case 0xB909: EnemyRoutinesMoa_4B909(); return true;
            case 0xB93C: At_4B93C(); return true;
            case 0xB96D: At_4B96D(); return true;
            case 0xB97C: At_4B97C(); return true;
            case 0xB991: At_4B991(); return true;
            case 0xB9A4: At_4B9A4(); return true;
            case 0xB9BE: At_4B9BE(); return true;
            case 0xB9BF: EnemyRoutinesDrippingColumn_4B9BF(); return true;
            case 0xB9CA: At_4B9CA(); return true;
            case 0xB9F3: At_4B9F3(); return true;
            case 0xB9F4: EnemyInitRoutinesRaUnicornHead_4B9F4(); return true;
            case 0xBA20: EnemyRoutinesRaUnicornHead_4BA20(); return true;
            case 0xBA57: EnemyRoutinesGuma_4BA57(); return true;
            case 0xBAC3: EnemyRoutinesHelmetheadGooma_4BAC3(); return true;
            case 0xBB5F: EnemyRoutinesHorsehead_4BB5F(); return true;
            case 0xBB71: At_4BB71(); return true;
            case 0xBBBC: At_4BBBC(); return true;
            case 0xBBC4: At_4BBC4(); return true;
            case 0xBC11: At_4BC11(); return true;
            case 0xBC23: IncreaseAnimationFrameAndSetTimerForNextAIMaybe_4BC23(); return true;
            case 0xBC2A: At_4BC2A(); return true;
            case 0xBC4E: RelatedToHorsehead_4BC4E(); return true;
            case 0xBC7E: EnemyInitRoutinesHelmetheadGoomaBarba_4BC7E(); return true;
            case 0xBCA1: EnemyInitRoutinesHorseheadRebonack_4BCA1(); return true;
            case 0xBCBC: EnemyRoutinesTinsuit_4BCBC(); return true;
            case 0xBCEF: EnemyRoutinesFloatingHelmet_4BCEF(); return true;
            case 0xBD72: At_4BD72(); return true;
            case 0xBD75: EnemyRoutines1HelmetheadGooma_4BD75(); return true;
            case 0xBDD0: EnemyRoutines1FloatingHelmet_4BDD0(); return true;
            case 0xBDD6: At_4BDD6(); return true;
            case 0xBDED: EnemyRoutines1Stalfos_4BDED(); return true;
            case 0xBE7B: EnemyRoutines1Mago_4BE7B(); return true;
            case 0xBE8B: At_4BE8B(); return true;
            case 0xBEF6: At_4BEF6(); return true;
        }
        return false;
    }
}
