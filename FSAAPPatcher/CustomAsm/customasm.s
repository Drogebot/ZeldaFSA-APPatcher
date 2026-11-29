#SpawnActor(objList*, objType, layer, position*, variable, objIndexInRoom, 0xffffffff);

.section .text
.global CustomTick
.global GetObjList

CustomTick:
	.CustomTick:
		stwu    r1,-0x10(r1)
		mfspr   r0,LR
		stw     r0,0x14(r1)

		bl      FixTickOverwrite

		bl      CheckAndSpawnObj
		bl      CheckAndSpawnTraps

		lwz     r0,0x14(r1)
		mtspr   LR,r0
		addi    r1,r1,0x10
		blr


GetObjList:
	.GetObjList:
		lwz     r3,-0x70c8(r13)
		cmpwi   r3,0x0
		beq     .GetObjList_done
		lwz     r3,0x4(r3)
		cmpwi   r3,0x0
		beq     .GetObjList_done
		lwz     r3,0x8(r3)

	.GetObjList_done:
		blr


CheckAndSpawnObj:
	.CheckAndSpawnObj:
		stwu    r1,-0x10(r1)
		mfspr   r0,LR
		stw     r0,0x14(r1)
	
		bl      GetObjList
		cmpwi   r3,0x0
		beq     .CheckAndSpawnObj_done

		lis     r9,0x8054
		ori     r9,r9,0x5050
		lwz     r4,0x0(r9)
		cmpwi   r4,0x0
		beq     .CheckAndSpawnObj_done
		lis     r5,0x4e55
		ori     r5,r5,0x4c4c
		cmpw    r4,r5
		beq     .CheckAndSpawnObj_done

		stw     r5,0x0(r9)
		lwz     r5,0x4(r9)
		addi    r6,r9,0x8
		lwz     r7,0x14(r9)
		li      r8,-0x1
		li      r9,-0x1
		bl      SpawnActor

	.CheckAndSpawnObj_done:
		lwz     r0,0x14(r1)
		mtspr   LR,r0
		addi    r1,r1,0x10
		blr


CheckAndSpawnTraps:
	.CheckAndSpawnTraps:
		stwu    r1,-0x10(r1)
		mfspr   r0,LR
		stw     r0,0x14(r1)
	
		bl      GetObjList
		cmpwi   r3,0x0
		beq     .CheckAndSpawnTraps_done

	.CheckAndSpawnTraps_nova:
		lis     r3,0x8054
		ori     r3,r3,0x5048
		lwz     r4,0x0(r3)
		rlwinm. r0,r4,0x0,0x1f,0x1f
		beq     .CheckAndSpawnTraps_nova_done
		rlwinm  r4,r4,0x0,0x0,0x1e
		stw	    r4,0x0(r3)
		bl      SpawnNovaBombTrap
		.CheckAndSpawnTraps_nova_done:
	
	.CheckAndSpawnTraps_cucco:
		lis     r3,0x8054
		ori     r3,r3,0x5048
		lwz     r4,0x0(r3)
		rlwinm. r0,r4,0x0,0x1e,0x1e
		beq     .CheckAndSpawnTraps_cucco_done
		rlwinm  r4,r4,0x0,0x1f,0x1d
		stw	    r4,0x0(r3)
		bl      SpawnCuccoTrap
		.CheckAndSpawnTraps_cucco_done:

	.CheckAndSpawnTraps_done:
		lwz     r0,0x14(r1)
		mtspr   LR,r0
		addi    r1,r1,0x10
		blr


SpawnNovaBombTrap:
	.SpawnNovaBombTrap:
		stwu    r1,-0x20(r1)
		mfspr   r0,LR
		stw     r0,0x24(r1)
	
		bl      GetObjList
		cmpwi   r3,0x0
		beq     .SpawnNovaBombTrap_done
		mr      r9,r3

		li      r3,0x0
		bl      GetCurrentStage
		cmpwi   r3,0x0
		beq     .SpawnNovaBombTrap_done

		lis     r4,0x4380 # 256.0f
		stw     r4,0x8(r1)
		lis     r4,0x4340 # 192.0f
		stw     r4,0xc(r1)
		li      r4,0x0
		stw     r4,0x10(r1)
		lfs     f1,0xcc(r3)
		lfs     f2,0x8(r1)
		fadds   f1,f1,f2
		stfs    f1,0x8(r1)
		lfs     f1,0xd0(r3)
		lfs     f2,0xc(r1)
		fadds   f1,f1,f2
		stfs    f1,0xc(r1)

		mr      r3,r9
		lis     r4,0x4242
		ori     r4,r4,0x4d42
		li      r5,0x0
		addi    r6,r1,0x8
		li      r7,0x0
		li      r8,-0x1
		li      r9,-0x1
		bl      SpawnActor

	.SpawnNovaBombTrap_done:
		lwz     r0,0x24(r1)
		mtspr   LR,r0
		addi    r1,r1,0x20
		blr


SpawnCuccoTrap:
	.SpawnCuccoTrap:
		stwu    r1,-0x10(r1)
		mfspr   r0,LR
		stw     r0,0x14(r1)
	
		bl      GetObjList
		cmpwi   r3,0x0
		beq     .SpawnCuccoTrap_done
		mr      r9,r3

		li      r3,0x0
		bl      GetLinkPositionById
		mr      r6,r3

		mr      r3,r9
		lis     r4,0x4e49
		ori     r4,r4,0x5741
		li      r5,0x10
		li      r7,0x0
		li      r8,-0x1
		li      r9,-0x1
		bl      SpawnActor

		cmpwi   r3,-0x1
		beq     .SpawnCuccoTrap_done

		mr      r4,r3
		bl      GetObjList
		bl      GetPtrToActorById
		li      r4,0x0
		stw     r4,0x268(r3)
		li      r4,0xca
		stw     r4,0x240(r3)
		li      r4,0x1
		stw     r4,0x230(r3)

	.SpawnCuccoTrap_done:
		lwz     r0,0x14(r1)
		mtspr   LR,r0
		addi    r1,r1,0x10
		blr
