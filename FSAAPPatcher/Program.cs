using FSAAPPatcher.Archive;
using FSAAPPatcher.Models;
using FSAAPPatcher.Services;

namespace FSAAPPatcher
{
	internal class Program
	{
		static void Main(string[] args)
		{
			//var values = new int[] { 1, 5, 20, 50, 100, 150, 200, 300, 1000, 1500, 2000, 3000 };

			var progress = new Progress<string>(message => Console.WriteLine(message));

			LevelService levelService = new LevelService();
			Console.WriteLine("Enter path to/Drag the ISO file here:");
			var iso = Console.ReadLine();
			iso = iso?.Trim('"', '\'');
			var game = levelService.OpenIso(iso, progress, false);

			var levels = game.Levels.Where(l => l.Id[0] == '0' && l.Id[1] != '0' && l.Id[1] != '9' && (l.Id[0] < '8' && l.Id[2] != '2' || l.Id[0] == '8' && l.Id[2] != '2'));

			//foreach (var level in levels)
			//{
			//	Console.WriteLine($"Level: {level.Name} ({level.Id}), Rooms: {level.Rooms.Count}, Chests: {level.Rooms.Sum(r => r.Actors.Where(a => a.Name == "TKRA").Count())}, Keys: {level.Rooms.Sum(r => r.Actors.Where(a => a.Name == "KEY0" || a.Name == "TKRA" && (a.VariableByte1 == 16 || a.VariableByte1 == 22)).Count())}");
			//}
			//var totalChests = levels.Sum(l => l.Rooms.Sum(r => r.Actors.Where(a => a.Name == "TKRA").Count()));
			//var totalGems = levels.Sum(l => l.Rooms.Sum(r => r.Actors.Where(a => a.Name == "RUPY").Count()));
			//var totalGemValue = levels.Sum(l => l.Rooms.Sum(r => r.Actors.Where(a => a.Name == "TKRA" && a.VariableByte1 <= 11).Select(r => values[r.VariableByte1]).Sum()));
			//var test = levels.SelectMany(l => l.Rooms.SelectMany(r => r.Actors.Where(a => a.Name == "TKRA"))).CountBy(a => GameData.ChestItems[a.VariableByte1]).ToDictionary();
			//Console.WriteLine($"Total Chests: {totalChests}, Total Gems: {totalGems}, Total Gem Value: {totalGemValue}");


			foreach (var level in levels)
			{
				foreach (var room in level.Rooms)
				{
					for (int i = 0; i < room.Actors.Count; i++)
					{
						var a = room.Actors[i];
						// Remove keys, change chest contents, remove characters that give key-items, fix RNG chests access
						if(a.Name == "KEY0")
						{
							a.XCoord = 31;
							a.YCoord = 63;
						}
						else if (a.Name == "TKRA")
						{
							a.VariableByte1 = 0;
						}
						else if (a.Name == "SWEL" && (a.VariableByte1 == 5 || a.VariableByte1 == 6 || a.VariableByte1 == 7))
						{
							a.VariableByte1 = 4;
						}
						else if (a.Name == "SNBL" && a.VariableByte1 == 1)
						{
							a.VariableByte1 = 0;
						}
						else if (a.Name == "PNPC" && (a.VariableByte2 & 0b1100) > 0)
						{
							a.VariableByte2 |= 0b1100;
						}

						if (level.Id == "021")
						{
							if (room.RoomIndex == 0 && a.Name == "SNPC" && a.Layer == 0)
							{
								a.XCoord = 31;
								a.YCoord = 63;
							}
							else if (room.RoomIndex == 3 && a.Name == "JIJI" && a.Layer == 3)
							{
								a.XCoord = 31;
								a.YCoord = 63;
							}
							else if (room.RoomIndex == 4 && a.Name == "JIJI" && a.Layer == 2)
							{
								a.XCoord = 31;
								a.YCoord = 63;
							}
							else if (room.RoomIndex == 6 && a.Name == "SNPC" && a.Layer == 4)
							{
								a.XCoord = 31;
								a.YCoord = 63;
							}
						}
						else if (level.Id == "040")
						{
							if (room.RoomIndex == 2 && a.Name == "JIJI" && a.Layer == 2)
							{
								a.XCoord = 31;
								a.YCoord = 63;
							}
						}
						else if (level.Id == "050")
						{
							if (room.RoomIndex == 23 && a.Name == "JIJI" && a.Layer == 1)
							{
								a.XCoord = 31;
								a.YCoord = 63;
							}
						}
						else if (level.Id == "051")
						{
							if (room.RoomIndex == 7 && a.Name == "JIJI" && a.Layer == 2)
							{
								a.XCoord = 31;
								a.YCoord = 63;
							}
						}
						else if (level.Id == "083")
						{
							if (room.RoomIndex == 2 && (a.Name == "PNPC" || a.Name == "TKRA") && a.Layer == 0 && a.YCoord == 6) // move top row of chests one back
							{
								a.YCoord -= 2;
							}
						}

						// QoL: Make certain doors open after defeating bosses to allow backtracking to previous rooms in certain levels
						if (level.Id == "033")
						{
							if (room.RoomIndex == 6 && a.Name == "DOOR" && a.Layer == 0)    // reopen door after the ball and chain fight
							{
								a.VariableByte4 = 0xA0;
							}
							else if (room.RoomIndex == 10 && a.Name == "DOOR" && a.Layer == 0)	// reopen door after the shadow fight
							{
								a.VariableByte4 = 0xA0;
							}
						}
						else if (level.Id == "043")
						{
							if (room.RoomIndex == 13 && a.Name == "DOOR" && a.Layer == 0)  // allow reopening door
							{
								a.VariableByte4 = 0xA0;
							}
							else if (room.RoomIndex == 20 && a.Name == "PNPC" && a.VariableByte4 == 0b10101000)  // don't block door
							{
								a.VariableByte4 = 0b1111100;
							}
						}
						else if (level.Id == "053")
						{
							if (room.RoomIndex == 2 && a.Name == "PONT" && a.Layer == 0 && a.YCoord == 20)	// reopen door instantly
							{
								a.XCoord = 30;
								a.YCoord = 44;
							}
						}

						room.Actors[i] = a;
					}

					// QoL:Add one way warps to allow backtracking to previous rooms in certain levels
					if (level.Id == "040" && room.RoomIndex == 3)
					{
						room.Actors.Add(new FSALib.Structs.Actor
						{
							Name = "WARP",
							Layer = 0,
							XCoord = 46,
							YCoord = 20,
							Variable = 3018268,
						});
						room.Actors.Add(new FSALib.Structs.Actor
						{
							Name = "YAJI",
							Layer = 0,
							XCoord = 49,
							YCoord = 21,
							Variable = 1,
						});
					}
					else if (level.Id == "081" && room.RoomIndex == 10)
					{
						room.Actors.Add(new FSALib.Structs.Actor
						{
							Name = "WARP",
							Layer = 0,
							XCoord = 2,
							YCoord = 38,
							Variable = 3933698,
						});
						room.Actors.Add(new FSALib.Structs.Actor
						{
							Name = "YAJI",
							Layer = 0,
							XCoord = 3,
							YCoord = 39,
							Variable = 3,
						});
					}
					else if (level.Id == "081" && room.RoomIndex == 30)
					{
						room.Actors.Add(new FSALib.Structs.Actor
						{
							Name = "WARP",
							Layer = 0,
							XCoord = 2,
							YCoord = 38,
							Variable = 3933698,
						});
						room.Actors.Add(new FSALib.Structs.Actor
						{
							Name = "YAJI",
							Layer = 0,
							XCoord = 3,
							YCoord = 39,
							Variable = 3,
						});
					}

					levelService.SaveRoom(room);
				}

				//levelService.RepackLevel(level);
			}

			var patches = new List<(uint, uint)>
			{
				// disable key item changes
				(0x80241618, 0x60000000),	// stw r4, 0xc10(r3) -> ori r0, r0, 0x0
				// disable placing key items on pedestals
				(0x802ac10c, 0x4280013c),	// bgt 0x0x802ac25c -> b 0x802ac248
				(0x802ac24c, 0x38e00000),	// li r7, 0xfff -> li r7, 0x0
				(0x802ac254, 0x39000000),	// li r8, 0x100f -> li r8, 0x0
				//// stop changing gem total
				//(0x8024edac, 0x60000000),	// stw r0, 0xc04(r3) -> ori r0, r0, 0x0
				//(0x8024ede0, 0x60000000),	// stw r0, 0xc04(r3) -> ori r0, r0, 0x0
				//// stop gems from despawning
				//(0x8032c8f8, 0x60000000),	// stw r0, 0x24c(r30) -> ori r0, r0, 0x0
				//// disable default z button behaviour
				//(0x80288a60, 0x42800038),	// bne 0x80288a98 -> b 0x80288a98
				// disable d-pad button behaviour
				(0x8030a8d0, 0x42800078),	// rlwinm. r0, r3, 0x0, 0x1f, 0x1f -> b 0x8030a948
				// Insert custom tick function (inserted after controller input stuff)
				(0x8030aadc, 0x48239525),	// bl 0x8030a078 -> bl 0x80544000
				// disable fairy upgrades
				(0x8038df9c, 0x60000000),	// blt 0x8038dfa8 -> ori r0, r0, 0x0
				// savedata crc check always passes
				(0x803ce538, 0x60000000),	// beq 0x803ce850 -> ori r0, r0, 0x0
				// death restores healthMax because if you die with <=4 healthMax, you will be stuck in a death loop
				(0x803d9de4, 0x3bc30000),	// subi r30, r3, 0x4 -> addi r30, r3, 0x0
				(0x803d9e14, 0x38840000),	// subi r4, r4, 0x4 -> addi r4, r4, 0x0
				// skip the intro cutscene
				(0x803ec450, 0x60000000),	// beq 0x803ec470 -> ori r0, r0, 0x0
				// unlock all levels
				(0x80404da0, 0x60000000),	// beq 0x804050e8 -> ori r0, r0, 0x0
				// default level 0
				(0x8040f5b8, 0x60000000),	// bge 0x8040f5cc -> ori r0, r0, 0x0
				(0x8040f5c0, 0x60000000),	// blt 0x8040f5cc -> ori r0, r0, 0x0
				// zoom out on the map
				(0x8040f34c, 0x38000013),	// li r0, 0xf -> li r0, 0x13
				(0x8040f51c, 0x4280000c),	// bne 0x8040f528 -> b 0x8040f528
				(0x8041005c, 0x38000013),	// li r0, 0xf -> li r0, 0x13
				(0x80410170, 0x38000013),	// li r0, 0xf -> li r0, 0x13
				(0x8041087c, 0x38000013),	// li r0, 0x8 -> li r0, 0x13
				// enable level select
				(0x80413f08, 0x901f038c),	// stw r7, 0x38c(r31) -> stw r0, 0x38c(r31)
			};

			// door logic will check for a global amount of keys for the level, stored at 0x80545000 + (level << 2) + stage, instead of a held key
			patches.AddRange(new List<(uint, uint)>
			{
				(0x802c66d0, 0x480103cd),	// bl       0x802d6a9c               #GetCurrentStage
				(0x802c66d4, 0x80830004),	// lwz      r4, 0x4 (r3)
				(0x802c66d8, 0x80630008),	// lwz      r3, 0x8 (r3)
				(0x802c66dc, 0x1c840004),	// rlwinm   r4, r4, 0x2, 0x0, 0x1d
				(0x802c66e0, 0x7c841a14),	// add      r4, r4, r3
				(0x802c66e4, 0x3c608054),	// lis      r3, 0x8054
				(0x802c66e8, 0x60635000),	// ori      r3, r3, 0x5000
				(0x802c66ec, 0x7c632214),	// add      r3, r3, r4
				(0x802c66f0, 0x88830000),	// lbz      r4, 0x0 (r3)
				(0x802c66f4, 0x2c040001),	// cmpwi    r4, 0x1
				(0x802c66f8, 0x418015a0),	// blt      0x802c7c94               #switchD_802c5a44::caseD_f
				(0x802c66fc, 0x3884ffff),	// subi     r4, r4, 0x1
				(0x802c6700, 0x98830000),	// stb      r4, 0x0 (r3)
				(0x802c6704, 0x3800000a),	// li       r0, 0xa
				(0x802c6708, 0x901f0230),	// stw      r0, 0x230 (r31)
				(0x802c670c, 0x4280158c),	// b        0x802c7c94               #switchD_802c5a44::caseD_f
			});

			// moon gate logic will check for a global amount of moon pearls for the level, stored at 0x80545020 + (level << 2) + stage, instead of a held moon pearl
			patches.AddRange(new List<(uint, uint)>
			{
				(0x802e86cc, 0x4bfee3d1),	// bl       0x802d6a9c               #GetCurrentStage
				(0x802e86d0, 0x80830004),	// lwz      r4, 0x4 (r3)
				(0x802e86d4, 0x80630008),	// lwz      r3, 0x8 (r3)
				(0x802e86d8, 0x5484103a),	// rlwinm   r4, r4, 0x2, 0x0, 0x1d
				(0x802e86dc, 0x7c841a14),	// add      r4, r4, r3
				(0x802e86e0, 0x3c608054),	// lis      r3, 0x8054
				(0x802e86e4, 0x60635020),	// ori      r3, r3, 0x5020
				(0x802e86e8, 0x7c632214),	// add      r3, r3, r4
				(0x802e86ec, 0x88830000),	// lbz      r4, 0x0 (r3)
				(0x802e86f0, 0x2c040001),	// cmpwi    r4, 0x1
				(0x802e86f4, 0x4180018c),	// blt      0x802e8880
				(0x802e86f8, 0x3884ffff),	// subi     r4, r4, 0x1
				(0x802e86fc, 0x98830000),	// stb      r4, 0x0 (r3)

				(0x802e8700, 0x38600001),	// li       r3, 0x1
				(0x802e8704, 0x38000014),	// li       r0, 0x14
				(0x802e8708, 0x4280001c),	// b        0x802e8724
				
				(0x802e8864, 0x60000000),	// ori      r0, r0, 0x0
				(0x802e8868, 0x60000000),	// ori      r0, r0, 0x0
				(0x802e886c, 0x60000000),	// ori      r0, r0, 0x0
				(0x802e8870, 0x60000000),	// ori      r0, r0, 0x0
			});

			// big chest logic will check for a global amount of big keys for the level, stored at 0x80545040 + (level >> 1), instead of a held big key
			patches.AddRange(new List<(uint, uint)>
			{
				(0x802c6bac, 0x4800fef1),	// bl       0x802d6a9c               #GetCurrentStage
				(0x802c6bb0, 0x80830004),	// lwz      r4, 0x4 (r3)
				(0x802c6bb4, 0x5484f87e),	// rlwinm   r4, r4, 0x1f, 0x1, 0x1f
				(0x802c6bb8, 0x3c608054),	// lis      r3, 0x8054
				(0x802c6bbc, 0x60635040),	// ori      r3, r3, 0x5040
				(0x802c6bc0, 0x7c632214),	// add      r3, r3, r4
				(0x802c6bc4, 0x88830000),	// lbz      r4, 0x0 (r3)
				(0x802c6bc8, 0x2c040001),	// cmpwi    r4, 0x1
				(0x802c6bcc, 0x418010c8),	// blt      0x802c7c94               #switchD_802c5a44::caseD_f
				(0x802c6bd0, 0x3884ffff),	// subi     r4, r4, 0x1
				(0x802c6bd4, 0x98830000),	// stb      r4, 0x0 (r3)
				(0x802c6bd8, 0x42800024),	// b        0x802c6bfc
			});

			// letter/book logic will check for a global amount of letter/book, stored at 0x80545044 + (0/1), instead of a held letter/book
			// if any npc requires a different key item, that check will always fail now (removed cases for key and big key)
			patches.AddRange(new List<(uint, uint)>
			{
				(0x803840d0, 0x57c0063e),	// rlwinm   r0, r30, 0x0, 0x18, 0x1f
				(0x803840d4, 0x28000002),	// cmplwi   r0, 0x2
				(0x803840d8, 0x4182000c),	// beq      0x803840e4
				(0x803840dc, 0x28000010),	// cmplwi   r0, 0x10
				(0x803840e0, 0x40820284),	// bne      0x80384364
				(0x803840e4, 0x3c608054),	// lis      r3, 0x8054
				(0x803840e8, 0x60635044),	// ori      r3, r3, 0x5044
				(0x803840ec, 0x57c0e63e),	// rlwinm   r0, r30, 0x1c, 0x18, 0x1f
				(0x803840f0, 0x7c630214),	// add      r3, r3, r0
				(0x803840f4, 0x88830000),	// lbz      r4, 0x0 (r3)
				(0x803840f8, 0x2c040000),	// cmpwi    r4, 0x0
				(0x803840fc, 0x41820268),	// beq      0x80384364
				(0x80384100, 0x7efabb78),	// or       r26, r23, r23
				(0x80384104, 0x42800260),	// b        0x80384364
			});

			// move the memclear start address from 0x80543f6c to 0x80546000, this is to stop it from clearing the custom asm down below
			patches.AddRange(new List<(uint, uint)>
			{
				(0x8004513c, 0x38036000),	// addi r0,r3,0x3f6c -> addi r0,r3,0x6000
			});

			var outputIso = Path.Join(Path.GetDirectoryName(iso), $"{Path.GetFileNameWithoutExtension(iso)}_modified.iso");
			levelService.ExportIso(game, outputIso, patches, progress: progress);

			((IProgress<string>)progress).Report($"Press any key to exit...");
		}
	}
}
