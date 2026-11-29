OUTPUT_ARCH(powerpc)

FixTickOverwrite = 0x8030a078;

SpawnActor = 0x801f9484;
GetPtrToActorById = 0x801f666c;
GetLinkPositionById = 0x8023e724;
GetCurrentStage = 0x802d6a9c;

SECTIONS
{
    . = 0x80544000;
    .text : { *(.text) }
}
