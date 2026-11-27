internal static class ResourceCatalog
{
	private static readonly int[] CoreSoundIds = { 19, 20, 28, 29, 30, 38 };

	internal static void RegisterPaths()
	{
		RegisterSound();
		RegisterPlant();
		RegisterPrePlant();
		RegisterZombie();
		RegisterPreZombie();
		RegisterBullet();
		RegisterParticle();
		RegisterCoin();
		RegisterSprite();
		RegisterMusic();
		Port41M10Resources.Register();
		foreach (int id in CoreSoundIds)
		{
			GameAPP.audioPrefab.TryGetValue(id, out _);
		}
	}

	private static void RegisterSound()
	{
		GameAPP.audioPrefab.RegisterPath(0, "Sound/BulletHit/splat");
		GameAPP.audioPrefab.RegisterPath(1, "Sound/BulletHit/splat2");
		GameAPP.audioPrefab.RegisterPath(2, "Sound/BulletHit/splat3");
		GameAPP.audioPrefab.RegisterPath(3, "Sound/PlantShoot/throw");
		GameAPP.audioPrefab.RegisterPath(4, "Sound/PlantShoot/throw2");
		GameAPP.audioPrefab.RegisterPath(5, "Sound/ZombieDie/zombie_falling_1");
		GameAPP.audioPrefab.RegisterPath(6, "Sound/ZombieDie/zombie_falling_2");
		GameAPP.audioPrefab.RegisterPath(7, "Sound/ZombieDie/limbs_pop");
		GameAPP.audioPrefab.RegisterPath(8, "Sound/ZombieEat/chomp");
		GameAPP.audioPrefab.RegisterPath(9, "Sound/ZombieEat/chomp2");
		GameAPP.audioPrefab.RegisterPath(10, "Sound/ZombieEat/chompsoft");
		GameAPP.audioPrefab.RegisterPath(11, "Sound/ZombieEat/gulp");
		GameAPP.audioPrefab.RegisterPath(12, "Sound/BulletHit/plastichit");
		GameAPP.audioPrefab.RegisterPath(13, "Sound/BulletHit/plastichit2");
		GameAPP.audioPrefab.RegisterPath(14, "Sound/BulletHit/shieldhit");
		GameAPP.audioPrefab.RegisterPath(15, "Sound/BulletHit/shieldhit2");
		GameAPP.audioPrefab.RegisterPath(16, "Sound/CollectItem/points");
		GameAPP.audioPrefab.RegisterPath(17, "Sound/CollectItem/coin");
		GameAPP.audioPrefab.RegisterPath(18, "Sound/CollectItem/coin");
		GameAPP.audioPrefab.RegisterPath(19, "Sound/BottonAndPutDown/tap", core: true);
		GameAPP.audioPrefab.RegisterPath(20, "Sound/BottonAndPutDown/tap2", core: true);
		GameAPP.audioPrefab.RegisterPath(21, "Sound/BottonAndPutDown/shovel");
		GameAPP.audioPrefab.RegisterPath(22, "Sound/PlacePlant/plant");
		GameAPP.audioPrefab.RegisterPath(23, "Sound/PlacePlant/plant2");
		GameAPP.audioPrefab.RegisterPath(24, "Sound/PlacePlant/plant_water");
		GameAPP.audioPrefab.RegisterPath(25, "Sound/PlacePlant/seedlift");
		GameAPP.audioPrefab.RegisterPath(26, "Sound/ClickFail/buzzer");
		GameAPP.audioPrefab.RegisterPath(27, "Sound/BottonAndPutDown/bleep");
		GameAPP.audioPrefab.RegisterPath(28, "Sound/BottonAndPutDown/gravebutton", core: true);
		GameAPP.audioPrefab.RegisterPath(29, "Sound/BottonAndPutDown/buttonclick", core: true);
		GameAPP.audioPrefab.RegisterPath(30, "Sound/BottonAndPutDown/pause", core: true);
		GameAPP.audioPrefab.RegisterPath(31, "Sound/TextSound/readysetplant");
		GameAPP.audioPrefab.RegisterPath(32, "Sound/TextSound/hugewave");
		GameAPP.audioPrefab.RegisterPath(33, "Sound/TextSound/finalwave");
		GameAPP.audioPrefab.RegisterPath(34, "Sound/TextSound/awooga");
		GameAPP.audioPrefab.RegisterPath(35, "Sound/TextSound/siren");
		GameAPP.audioPrefab.RegisterPath(37, "Sound/Award/lightfill");
		GameAPP.audioPrefab.RegisterPath(38, "Sound/BottonAndPutDown/roll_in", core: true);
		GameAPP.audioPrefab.RegisterPath(39, "Sound/Bomb/reverse_explosion");
		GameAPP.audioPrefab.RegisterPath(40, "Sound/Bomb/cherrybomb");
		GameAPP.audioPrefab.RegisterPath(41, "Sound/Bomb/doomshroom");
		GameAPP.audioPrefab.RegisterPath(42, "Sound/Bomb/jalapeno");
		GameAPP.audioPrefab.RegisterPath(43, "Sound/Bomb/explosion");
		GameAPP.audioPrefab.RegisterPath(44, "Sound/Zombie/newspaper_rip");
		GameAPP.audioPrefab.RegisterPath(45, "Sound/Zombie/newspaper_rarrgh");
		GameAPP.audioPrefab.RegisterPath(46, "Sound/Zombie/newspaper_rarrgh2");
		GameAPP.audioPrefab.RegisterPath(47, "Sound/Bomb/potato_mine");
		GameAPP.audioPrefab.RegisterPath(48, "Sound/plant/dirt_rise");
		GameAPP.audioPrefab.RegisterPath(49, "Sound/plant/bigchomp");
		GameAPP.audioPrefab.RegisterPath(50, "Sound/Zombie/grassstep");
		GameAPP.audioPrefab.RegisterPath(51, "Sound/Zombie/polevault");
		GameAPP.audioPrefab.RegisterPath(52, "Sound/lose/losemusic");
		GameAPP.audioPrefab.RegisterPath(53, "Sound/plant/bowling");
		GameAPP.audioPrefab.RegisterPath(54, "Sound/plant/bowlingimpact");
		GameAPP.audioPrefab.RegisterPath(55, "Sound/plant/bowlingimpact2");
		GameAPP.audioPrefab.RegisterPath(56, "Sound/plant/plantgrow");
		GameAPP.audioPrefab.RegisterPath(57, "Sound/plant/puff");
		GameAPP.audioPrefab.RegisterPath(58, "Sound/plant/fume");
		GameAPP.audioPrefab.RegisterPath(59, "Sound/fire/ignite");
		GameAPP.audioPrefab.RegisterPath(60, "Sound/fire/ignite2");
		GameAPP.audioPrefab.RegisterPath(61, "Sound/fire/firepea");
		GameAPP.audioPrefab.RegisterPath(62, "Sound/plant/floop");
		GameAPP.audioPrefab.RegisterPath(63, "Sound/plant/mindcontrolled");
		GameAPP.audioPrefab.RegisterPath(64, "Sound/Zombie/bonk");
		GameAPP.audioPrefab.RegisterPath(65, "Sound/Item/fertilizer");
		GameAPP.audioPrefab.RegisterPath(66, "Sound/Item/prize");
		GameAPP.audioPrefab.RegisterPath(67, "Sound/Zombie/frozen");
		GameAPP.audioPrefab.RegisterPath(68, "Sound/plant/snow_pea_sparkles");
		GameAPP.audioPrefab.RegisterPath(69, "Sound/Zombie/dancer");
		GameAPP.audioPrefab.RegisterPath(70, "Sound/Bomb/SmallDoom");
		GameAPP.audioPrefab.RegisterPath(71, "Sound/PlacePlant/plant_water");
		GameAPP.audioPrefab.RegisterPath(72, "Sound/plant/squash_hmm");
		GameAPP.audioPrefab.RegisterPath(73, "Sound/plant/squash_hmm2");
		GameAPP.audioPrefab.RegisterPath(74, "Sound/plant/gargantuar_thump");
		GameAPP.audioPrefab.RegisterPath(75, "Sound/Zombie/zombiesplash");
		GameAPP.audioPrefab.RegisterPath(76, "Sound/Zombie/zamboni");
		GameAPP.audioPrefab.RegisterPath(77, "Sound/Zombie/balloon_pop");
		GameAPP.audioPrefab.RegisterPath(78, "Sound/Zombie/dolphin_appears");
		GameAPP.audioPrefab.RegisterPath(79, "Sound/Zombie/dolphin_before_jumping");
		GameAPP.audioPrefab.RegisterPath(80, "Sound/Girl/Cattail_hit");
		GameAPP.audioPrefab.RegisterPath(81, "Sound/Girl/Cattail_Plant1");
		GameAPP.audioPrefab.RegisterPath(82, "Sound/Girl/Cattail_Plant2");
		GameAPP.audioPrefab.RegisterPath(83, "Sound/plant/magnetshroom");
		GameAPP.audioPrefab.RegisterPath(84, "Music/winmusic");
	}

	private static void RegisterPlant()
	{
		GameAPP.plantPrefab.RegisterPath(0, "Plants/PeaShooter/PeashooterPrefab");
		GameAPP.plantPrefab.RegisterPath(1, "Plants/SunFlower/SunflowerPrefab");
		GameAPP.plantPrefab.RegisterPath(2, "Plants/CherryBomb/CherryBombPrefab");
		GameAPP.plantPrefab.RegisterPath(3, "Plants/WallNut/WallNutPrefab");
		GameAPP.plantPrefab.RegisterPath(4, "Plants/PotatoMine/PotatoMinePrefab");
		GameAPP.plantPrefab.RegisterPath(5, "Plants/Chomper/ChomperPrefab");
		GameAPP.plantPrefab.RegisterPath(6, "Plants/SmallPuff/SmallPuffPrefab");
		GameAPP.plantPrefab.RegisterPath(7, "Plants/FumeShroom/FumeShroomPrefab");
		GameAPP.plantPrefab.RegisterPath(8, "Plants/HypnoShroom/HypnoShroomPrefab");
		GameAPP.plantPrefab.RegisterPath(9, "Plants/ScaredyShroom/ScaredyShroomPrefab");
		GameAPP.plantPrefab.RegisterPath(10, "Plants/IceShroom/IceShroomPrefab");
		GameAPP.plantPrefab.RegisterPath(11, "Plants/DoomShroom/DoomShroomPrefab");
		GameAPP.plantPrefab.RegisterPath(12, "Plants/LilyPad/LilyPadPrefab");
		GameAPP.plantPrefab.RegisterPath(13, "Plants/Squash/SquashPrefab");
		GameAPP.plantPrefab.RegisterPath(14, "Plants/ThreePeater/ThreePeaterPrefab");
		GameAPP.plantPrefab.RegisterPath(15, "Plants/Tanglekelp/TanglekelpPrefab");
		GameAPP.plantPrefab.RegisterPath(16, "Plants/Jalapeno/JalapenoPrefab");
		GameAPP.plantPrefab.RegisterPath(17, "Plants/Caltrop/CaltropPrefab");
		GameAPP.plantPrefab.RegisterPath(18, "Plants/TorchWood/TorchWoodPrefab");
		GameAPP.plantPrefab.RegisterPath(251, "Plants/Travel/SuperSunNut/BigSunNutPrefab");
		GameAPP.plantPrefab.RegisterPath(252, "Plants/UniquePlants/PlantGirls/Cattail/CattailPrefab");
		GameAPP.plantPrefab.RegisterPath(253, "Plants/UniquePlants/Wheat/WheatPrefab");
		GameAPP.plantPrefab.RegisterPath(254, "Plants/UniquePlants/Endoflame/EndoFlamePrefab");
		GameAPP.plantPrefab.RegisterPath(255, "Plants/WallNut/BigWallNutPrefab");
		GameAPP.plantPrefab.RegisterPath(256, "Plants/Present/PresentPrefab");
		GameAPP.plantPrefab.RegisterPath(900, "Plants/Travel/HyponoT/HypnoEmperorPrefab");
		GameAPP.plantPrefab.RegisterPath(901, "Plants/_Mixer/SuperCherryShooter/SuperCherryGatlingPrefab");
		GameAPP.plantPrefab.RegisterPath(902, "Plants/TorchWood/FireSquashTorchPrefab");
		GameAPP.plantPrefab.RegisterPath(903, "Plants/_Mixer/SuperChomper/SuperCherryChomperPrefab");
		GameAPP.plantPrefab.RegisterPath(904, "Plants/_Mixer/IceDoomFume/FinalFumePrefab");
		GameAPP.plantPrefab.RegisterPath(905, "Plants/Travel/SuperSunNut/SuperSunNutPrefab");
		GameAPP.plantPrefab.RegisterPath(906, "Plants/Travel/ObsidianSpike/ObsidianSpikePrefab");
		GameAPP.plantPrefab.RegisterPath(1000, "Plants/_Mixer/PeaSunFlower/PeaSunFlowerPrefab");
		GameAPP.plantPrefab.RegisterPath(1001, "Plants/_Mixer/CherryShooter/CherryshooterPrefab");
		GameAPP.plantPrefab.RegisterPath(1002, "Plants/_Mixer/SunBomb/SunBombPrefab");
		GameAPP.plantPrefab.RegisterPath(1003, "Plants/_Mixer/CherryNut/CherryNutPrefab");
		GameAPP.plantPrefab.RegisterPath(1004, "Plants/_Mixer/NutShooter/NutShooterPrefab");
		GameAPP.plantPrefab.RegisterPath(1005, "Plants/_Mixer/SuperCherryShooter/SuperCherryShooterPrefab");
		GameAPP.plantPrefab.RegisterPath(1006, "Plants/_Mixer/SunNut/SunNutPrefab");
		GameAPP.plantPrefab.RegisterPath(1007, "Plants/_Mixer/PeaMine/PeaMinePrefab");
		GameAPP.plantPrefab.RegisterPath(1008, "Plants/_Mixer/DoubleCherry/DoubleCherryPrefab");
		GameAPP.plantPrefab.RegisterPath(1009, "Plants/_Mixer/SunMine/SunMinePrefab");
		GameAPP.plantPrefab.RegisterPath(1010, "Plants/_Mixer/PotatoNut/PotatoNutPrefab");
		GameAPP.plantPrefab.RegisterPath(1011, "Plants/_Mixer/PeaChomper/PeaChomperPrefab");
		GameAPP.plantPrefab.RegisterPath(1012, "Plants/_Mixer/NutChomper/NutChomperPrefab");
		GameAPP.plantPrefab.RegisterPath(1013, "Plants/_Mixer/SuperChomper/SuperChomperPrefab");
		GameAPP.plantPrefab.RegisterPath(1014, "Plants/_Mixer/SunChomper/SunChomperPrefab");
		GameAPP.plantPrefab.RegisterPath(1015, "Plants/_Mixer/PotatoChomper/PotatoChomperPrefab");
		GameAPP.plantPrefab.RegisterPath(1016, "Plants/_Mixer/CherryChomper/CherryChomperPrefab");
		GameAPP.plantPrefab.RegisterPath(1017, "Plants/_Mixer/CherryGatlingPea/CherryGatlingPrefab");
		GameAPP.plantPrefab.RegisterPath(1018, "Plants/_Mixer/PeaSmallPuff/PeaSmallPuffPrefab");
		GameAPP.plantPrefab.RegisterPath(1019, "Plants/_Mixer/DoublePuff/DoublePuffPrefab");
		GameAPP.plantPrefab.RegisterPath(1020, "Plants/_Mixer/IronPea/IronPeaPrefab");
		GameAPP.plantPrefab.RegisterPath(1021, "Plants/_Mixer/PuffNut/PuffNutPrefab");
		GameAPP.plantPrefab.RegisterPath(1022, "Plants/_Mixer/HypnoPuff/HypnoPuffPrefab");
		GameAPP.plantPrefab.RegisterPath(1023, "Plants/_Mixer/HypnoFume/HypnoFumePrefab");
		GameAPP.plantPrefab.RegisterPath(1024, "Plants/_Mixer/ScaredyHypno/ScaredyHypnoPrefab");
		GameAPP.plantPrefab.RegisterPath(1025, "Plants/_Mixer/ScaredFume/ScaredFumePrefab");
		GameAPP.plantPrefab.RegisterPath(1026, "Plants/_Mixer/SuperHypno/SuperHypnoPrefab");
		GameAPP.plantPrefab.RegisterPath(1027, "Plants/TallNut/TallNutPrefab");
		GameAPP.plantPrefab.RegisterPath(1028, "Plants/TallNut/TallNutFootballPrefab");
		GameAPP.plantPrefab.RegisterPath(1029, "Plants/WallNut/IronNutPrefab");
		GameAPP.plantPrefab.RegisterPath(1030, "Plants/DoublePea/DoubleShooterPrefab");
		GameAPP.plantPrefab.RegisterPath(1031, "Plants/SunShroom/SunShroomPrefab");
		GameAPP.plantPrefab.RegisterPath(1032, "Plants/GatlingPea/GatlingPeaPrefab");
		GameAPP.plantPrefab.RegisterPath(1033, "Plants/TwinFlower/TwinFlowerPrefab");
		GameAPP.plantPrefab.RegisterPath(1034, "Plants/ShowPeaShooter/SnowPeaShooterPrefab");
		GameAPP.plantPrefab.RegisterPath(1035, "Plants/_Mixer/IcePuff/IcePuffPrefab");
		GameAPP.plantPrefab.RegisterPath(1036, "Plants/_Mixer/SmallIceShroom/SmallIceShroomPrefab");
		GameAPP.plantPrefab.RegisterPath(1037, "Plants/_Mixer/IceFumeShroom/IceFumeShroomPrefab");
		GameAPP.plantPrefab.RegisterPath(1038, "Plants/_Mixer/IceScaredyShroom/IceScaredyShroomPrefab");
		GameAPP.plantPrefab.RegisterPath(1039, "Plants/TallNut/TallIceNutPrefab");
		GameAPP.plantPrefab.RegisterPath(1040, "Plants/_Mixer/IceDoom/IceDoomPrefab");
		GameAPP.plantPrefab.RegisterPath(1041, "Plants/_Mixer/IceHypno/IceHypnoPrefab");
		GameAPP.plantPrefab.RegisterPath(1042, "Plants/_Mixer/ScaredyDoom/ScaredyDoomPrefab");
		GameAPP.plantPrefab.RegisterPath(1043, "Plants/_Mixer/DoomFume/DoomFumePrefab");
		GameAPP.plantPrefab.RegisterPath(1044, "Plants/_Mixer/DoomPuff/PuffDoomPrefab");
		GameAPP.plantPrefab.RegisterPath(1045, "Plants/_Mixer/HypnoDoom/HypnoDoomPrefab");
		GameAPP.plantPrefab.RegisterPath(1046, "Plants/_Mixer/IceDoomFume/IceDoomFumePrefab");
		GameAPP.plantPrefab.RegisterPath(1047, "Plants/_Mixer/ThreeSquash/ThreeSquashPrefab");
		GameAPP.plantPrefab.RegisterPath(1048, "Plants/TorchWood/EliteTorchWoodPrefab");
		GameAPP.plantPrefab.RegisterPath(1049, "Plants/_Mixer/Jalatang/JalatangPrefab");
		GameAPP.plantPrefab.RegisterPath(1050, "Plants/_Mixer/Squashtang/SquashtangPrefab");
		GameAPP.plantPrefab.RegisterPath(1051, "Plants/_Mixer/Threetang/ThreetangPrefab");
		GameAPP.plantPrefab.RegisterPath(1052, "Plants/TorchWood/EpicTorchWoodPrefab");
		GameAPP.plantPrefab.RegisterPath(1053, "Plants/TorchWood/AdvancedTorchWoodPrefab");
		GameAPP.plantPrefab.RegisterPath(1054, "Plants/Squash/JalaSquashPrefab");
		GameAPP.plantPrefab.RegisterPath(1055, "Plants/_Mixer/ThreeTorch/ThreeTorchPrefab");
		GameAPP.plantPrefab.RegisterPath(1056, "Plants/_Mixer/KelpTorch/KelpTorchPrefab");
		GameAPP.plantPrefab.RegisterPath(1057, "Plants/Squash/FireSquashPrefab");
		GameAPP.plantPrefab.RegisterPath(1058, "Plants/ThreePeater/DarkThreePeaterPrefab");
		GameAPP.plantPrefab.RegisterPath(1059, "Plants/TorchWood/SquashTorchPrefab");
		GameAPP.plantPrefab.RegisterPath(1060, "Plants/Caltrop/SpikeRock/SpikerockPrefab");
		GameAPP.plantPrefab.RegisterPath(1061, "Plants/Caltrop/FireSpike/FireSpikePrefab");
		GameAPP.plantPrefab.RegisterPath(1062, "Plants/Caltrop/JalaSpike/JalaSpikePrefab");
		GameAPP.plantPrefab.RegisterPath(1063, "Plants/Caltrop/SquashSpike/SquashSpikePrefab");
		GameAPP.plantPrefab.RegisterPath(1064, "Plants/Caltrop/ThreeSpike/ThreeSpikePrefab");
		GameAPP.plantPrefab.RegisterPath(1065, "Plants/_Mixer/DoublePuff/GatlingPuffPrefab");
		GameAPP.plantPrefab.RegisterPath(1066, "Plants/_Mixer/SuperKelp/SuperKelpPrefab");
		GameAPP.plantPrefab.RegisterPath(1067, "Plants/CattailPlant/CattailPlantPrefab");
		GameAPP.plantPrefab.RegisterPath(1068, "Plants/CattailPlant/IceCattailPrefab");
		GameAPP.plantPrefab.RegisterPath(1069, "Plants/CattailPlant/FireCattailPrefab");
		GameAPP.plantPrefab.RegisterPath(1070, "Plants/GloomShroom/GloomShroomPrefab");
		GameAPP.plantPrefab.RegisterPath(1071, "Plants/GloomShroom/FireGloomPrefab");
		GameAPP.plantPrefab.RegisterPath(1072, "Plants/GloomShroom/IceGloomPrefab");
		GameAPP.plantPrefab.RegisterPath(1073, "Plants/TallNut/TallFireNutPrefab");
		GameAPP.plantPrefab.RegisterPath(1074, "Plants/Caltrop/SpikeRock/IceSpikerockPrefab");
		GameAPP.plantPrefab.RegisterPath(1075, "Plants/Caltrop/SpikeRock/FireSpikerockPrefab");
	}

	private static void RegisterPrePlant()
	{
		GameAPP.prePlantPrefab.RegisterPath(0, "Plants/PeaShooter/PeaShooterPreview");
		GameAPP.prePlantPrefab.RegisterPath(1, "Plants/SunFlower/SunflowerPreview");
		GameAPP.prePlantPrefab.RegisterPath(2, "Plants/CherryBomb/CherryBombPreview");
		GameAPP.prePlantPrefab.RegisterPath(3, "Plants/WallNut/WallNutPreview");
		GameAPP.prePlantPrefab.RegisterPath(4, "Plants/PotatoMine/PotatoMinePreview");
		GameAPP.prePlantPrefab.RegisterPath(5, "Plants/Chomper/ChomperPreview");
		GameAPP.prePlantPrefab.RegisterPath(6, "Plants/SmallPuff/SmallPuffPreview");
		GameAPP.prePlantPrefab.RegisterPath(7, "Plants/FumeShroom/FumeShroomPreview");
		GameAPP.prePlantPrefab.RegisterPath(8, "Plants/HypnoShroom/HypnoShroomPreview");
		GameAPP.prePlantPrefab.RegisterPath(9, "Plants/ScaredyShroom/ScaredyShroomPreview");
		GameAPP.prePlantPrefab.RegisterPath(10, "Plants/IceShroom/IceShroomPreview");
		GameAPP.prePlantPrefab.RegisterPath(11, "Plants/DoomShroom/DoomShroomPreview");
		GameAPP.prePlantPrefab.RegisterPath(12, "Plants/LilyPad/LilyPadPreview");
		GameAPP.prePlantPrefab.RegisterPath(13, "Plants/Squash/SquashPreview");
		GameAPP.prePlantPrefab.RegisterPath(14, "Plants/ThreePeater/ThreePeaterPreview");
		GameAPP.prePlantPrefab.RegisterPath(15, "Plants/Tanglekelp/TanglekelpPreview");
		GameAPP.prePlantPrefab.RegisterPath(16, "Plants/Jalapeno/JalapenoPreview");
		GameAPP.prePlantPrefab.RegisterPath(17, "Plants/Caltrop/CaltropPreview");
		GameAPP.prePlantPrefab.RegisterPath(18, "Plants/TorchWood/TorchWoodPreview");
		GameAPP.prePlantPrefab.RegisterPath(252, "Plants/UniquePlants/PlantGirls/Cattail/CattailPreview");
		GameAPP.prePlantPrefab.RegisterPath(253, "Plants/UniquePlants/Wheat/WheatPreview");
		GameAPP.prePlantPrefab.RegisterPath(254, "Plants/UniquePlants/Endoflame/EndoFlamePreview");
		GameAPP.prePlantPrefab.RegisterPath(256, "Plants/Present/PresentPreview");
		GameAPP.prePlantPrefab.RegisterPath(900, "Plants/Travel/HyponoT/HypnoEmperorPreview");
		GameAPP.prePlantPrefab.RegisterPath(901, "Plants/_Mixer/SuperCherryShooter/SuperCherryGatlingPreview");
		GameAPP.prePlantPrefab.RegisterPath(902, "Plants/TorchWood/FireSquashTorchPreview");
		GameAPP.prePlantPrefab.RegisterPath(903, "Plants/_Mixer/SuperChomper/SuperCherryChomperPreview");
		GameAPP.prePlantPrefab.RegisterPath(904, "Plants/_Mixer/IceDoomFume/FinalFumePreview");
		GameAPP.prePlantPrefab.RegisterPath(905, "Plants/Travel/SuperSunNut/SuperSunNutPreview");
		GameAPP.prePlantPrefab.RegisterPath(906, "Plants/Travel/ObsidianSpike/ObsidianSpikePreview");
		GameAPP.prePlantPrefab.RegisterPath(1000, "Plants/_Mixer/PeaSunFlower/PeaSunFlowerPreview");
		GameAPP.prePlantPrefab.RegisterPath(1001, "Plants/_Mixer/CherryShooter/CherryshooterPreview");
		GameAPP.prePlantPrefab.RegisterPath(1002, "Plants/_Mixer/SunBomb/SunBombPreview");
		GameAPP.prePlantPrefab.RegisterPath(1003, "Plants/_Mixer/CherryNut/CherryNutPreview");
		GameAPP.prePlantPrefab.RegisterPath(1004, "Plants/_Mixer/NutShooter/NutShooterPreview");
		GameAPP.prePlantPrefab.RegisterPath(1005, "Plants/_Mixer/SuperCherryShooter/SuperCherryShooterPreview");
		GameAPP.prePlantPrefab.RegisterPath(1006, "Plants/_Mixer/SunNut/SunNutPreview");
		GameAPP.prePlantPrefab.RegisterPath(1007, "Plants/_Mixer/PeaMine/PeaMinePreview");
		GameAPP.prePlantPrefab.RegisterPath(1008, "Plants/_Mixer/DoubleCherry/DoubleCherryPreview");
		GameAPP.prePlantPrefab.RegisterPath(1009, "Plants/_Mixer/SunMine/SunMinePreview");
		GameAPP.prePlantPrefab.RegisterPath(1010, "Plants/_Mixer/PotatoNut/PotatoNutPreview");
		GameAPP.prePlantPrefab.RegisterPath(1011, "Plants/_Mixer/PeaChomper/PeaChomperPreview");
		GameAPP.prePlantPrefab.RegisterPath(1012, "Plants/_Mixer/NutChomper/NutChomperPreview");
		GameAPP.prePlantPrefab.RegisterPath(1013, "Plants/_Mixer/SuperChomper/SuperChomperPreview");
		GameAPP.prePlantPrefab.RegisterPath(1014, "Plants/_Mixer/SunChomper/SunChomperPreview");
		GameAPP.prePlantPrefab.RegisterPath(1015, "Plants/_Mixer/PotatoChomper/PotatoChomperPreview");
		GameAPP.prePlantPrefab.RegisterPath(1016, "Plants/_Mixer/CherryChomper/CherryChomperPreview");
		GameAPP.prePlantPrefab.RegisterPath(1017, "Plants/_Mixer/CherryGatlingPea/CherryGatlingPreview");
		GameAPP.prePlantPrefab.RegisterPath(1018, "Plants/_Mixer/PeaSmallPuff/PeaSmallPuffPreview");
		GameAPP.prePlantPrefab.RegisterPath(1019, "Plants/_Mixer/DoublePuff/DoublePuffPreview");
		GameAPP.prePlantPrefab.RegisterPath(1020, "Plants/_Mixer/IronPea/IronPeaPreview");
		GameAPP.prePlantPrefab.RegisterPath(1021, "Plants/_Mixer/PuffNut/PuffNutPreview");
		GameAPP.prePlantPrefab.RegisterPath(1022, "Plants/_Mixer/HypnoPuff/HypnoPuffPreview");
		GameAPP.prePlantPrefab.RegisterPath(1023, "Plants/_Mixer/HypnoFume/HypnoFumePreview");
		GameAPP.prePlantPrefab.RegisterPath(1024, "Plants/_Mixer/ScaredyHypno/ScaredyHypnoPreview");
		GameAPP.prePlantPrefab.RegisterPath(1025, "Plants/_Mixer/ScaredFume/ScaredFumePreview");
		GameAPP.prePlantPrefab.RegisterPath(1026, "Plants/_Mixer/SuperHypno/SuperHypnoPreview");
		GameAPP.prePlantPrefab.RegisterPath(1027, "Plants/TallNut/TallNutPreview");
		GameAPP.prePlantPrefab.RegisterPath(1028, "Plants/TallNut/TallNutFootballPreview");
		GameAPP.prePlantPrefab.RegisterPath(1029, "Plants/WallNut/IronNutPreview");
		GameAPP.prePlantPrefab.RegisterPath(1030, "Plants/DoublePea/DoubleShooterPreview");
		GameAPP.prePlantPrefab.RegisterPath(1031, "Plants/SunShroom/SunShroomPreview");
		GameAPP.prePlantPrefab.RegisterPath(1032, "Plants/GatlingPea/GatlingPeaPreview");
		GameAPP.prePlantPrefab.RegisterPath(1033, "Plants/TwinFlower/TwinFlowerPreview");
		GameAPP.prePlantPrefab.RegisterPath(1034, "Plants/ShowPeaShooter/SnowPeaShooterPreview");
		GameAPP.prePlantPrefab.RegisterPath(1035, "Plants/_Mixer/IcePuff/IcePuffPreview");
		GameAPP.prePlantPrefab.RegisterPath(1036, "Plants/_Mixer/SmallIceShroom/SmallIceShroomPreview");
		GameAPP.prePlantPrefab.RegisterPath(1037, "Plants/_Mixer/IceFumeShroom/IceFumeShroomPreview");
		GameAPP.prePlantPrefab.RegisterPath(1038, "Plants/_Mixer/IceScaredyShroom/IceScaredyShroomPreview");
		GameAPP.prePlantPrefab.RegisterPath(1039, "Plants/TallNut/TallIceNutPreview");
		GameAPP.prePlantPrefab.RegisterPath(1040, "Plants/_Mixer/IceDoom/IceDoomPreview");
		GameAPP.prePlantPrefab.RegisterPath(1041, "Plants/_Mixer/IceHypno/IceHypnoPreview");
		GameAPP.prePlantPrefab.RegisterPath(1042, "Plants/_Mixer/ScaredyDoom/ScaredyDoomPreview");
		GameAPP.prePlantPrefab.RegisterPath(1043, "Plants/_Mixer/DoomFume/DoomFumePreview");
		GameAPP.prePlantPrefab.RegisterPath(1044, "Plants/_Mixer/DoomPuff/PuffDoomPreview");
		GameAPP.prePlantPrefab.RegisterPath(1045, "Plants/_Mixer/HypnoDoom/HypnoDoomPreview");
		GameAPP.prePlantPrefab.RegisterPath(1046, "Plants/_Mixer/IceDoomFume/IceDoomFumePreview");
		GameAPP.prePlantPrefab.RegisterPath(1047, "Plants/_Mixer/ThreeSquash/ThreeSquashPreview");
		GameAPP.prePlantPrefab.RegisterPath(1048, "Plants/TorchWood/TorchWoodPreview");
		GameAPP.prePlantPrefab.RegisterPath(1049, "Plants/_Mixer/Jalatang/JalatangPreview");
		GameAPP.prePlantPrefab.RegisterPath(1050, "Plants/_Mixer/Squashtang/SquashtangPreview");
		GameAPP.prePlantPrefab.RegisterPath(1051, "Plants/_Mixer/Threetang/ThreetangPreview");
		GameAPP.prePlantPrefab.RegisterPath(1052, "Plants/TorchWood/EpicTorchWoodPreview");
		GameAPP.prePlantPrefab.RegisterPath(1053, "Plants/TorchWood/AdvancedTorchWoodPreview");
		GameAPP.prePlantPrefab.RegisterPath(1054, "Plants/Squash/JalaSquashPreview");
		GameAPP.prePlantPrefab.RegisterPath(1055, "Plants/_Mixer/ThreeTorch/ThreeTorchPreview");
		GameAPP.prePlantPrefab.RegisterPath(1056, "Plants/_Mixer/KelpTorch/KelpTorchPreview");
		GameAPP.prePlantPrefab.RegisterPath(1057, "Plants/Squash/FireSquashPreview");
		GameAPP.prePlantPrefab.RegisterPath(1058, "Plants/ThreePeater/DarkThreePeaterPreview");
		GameAPP.prePlantPrefab.RegisterPath(1059, "Plants/TorchWood/SquashTorchPreview");
		GameAPP.prePlantPrefab.RegisterPath(1060, "Plants/Caltrop/SpikeRock/SpikerockPreview");
		GameAPP.prePlantPrefab.RegisterPath(1061, "Plants/Caltrop/FireSpike/FireSpikePreview");
		GameAPP.prePlantPrefab.RegisterPath(1062, "Plants/Caltrop/JalaSpike/JalaSpikePreview");
		GameAPP.prePlantPrefab.RegisterPath(1063, "Plants/Caltrop/SquashSpike/SquashSpikePreview");
		GameAPP.prePlantPrefab.RegisterPath(1064, "Plants/Caltrop/ThreeSpike/ThreeSpikePreview");
		GameAPP.prePlantPrefab.RegisterPath(1065, "Plants/_Mixer/DoublePuff/GatlingPuffPreview");
		GameAPP.prePlantPrefab.RegisterPath(1066, "Plants/_Mixer/SuperKelp/SuperKelpPreview");
		GameAPP.prePlantPrefab.RegisterPath(1067, "Plants/CattailPlant/CattailPlantPreview");
		GameAPP.prePlantPrefab.RegisterPath(1068, "Plants/CattailPlant/IceCattailPreview");
		GameAPP.prePlantPrefab.RegisterPath(1069, "Plants/CattailPlant/FireCattailPreview");
		GameAPP.prePlantPrefab.RegisterPath(1070, "Plants/GloomShroom/GloomShroomPreview");
		GameAPP.prePlantPrefab.RegisterPath(1071, "Plants/GloomShroom/FireGloomPreview");
		GameAPP.prePlantPrefab.RegisterPath(1072, "Plants/GloomShroom/IceGloomPreview");
		GameAPP.prePlantPrefab.RegisterPath(1073, "Plants/TallNut/TallFireNutPreview");
		GameAPP.prePlantPrefab.RegisterPath(1074, "Plants/Caltrop/SpikeRock/IceSpikerockPreview");
		GameAPP.prePlantPrefab.RegisterPath(1075, "Plants/Caltrop/SpikeRock/FireSpikerockPreview");
	}

	private static void RegisterZombie()
	{
		GameAPP.zombiePrefab.RegisterPath(0, "Zombies/Zombie/Zombie");
		GameAPP.zombiePrefab.RegisterPath(1, "Zombies/Zombie/Zombie");
		GameAPP.zombiePrefab.RegisterPath(2, "Zombies/Zombie/ConeZombie");
		GameAPP.zombiePrefab.RegisterPath(3, "Zombies/Zombie_polevaulter/PolevaulterZombie");
		GameAPP.zombiePrefab.RegisterPath(4, "Zombies/Zombie/BucketZombie");
		GameAPP.zombiePrefab.RegisterPath(5, "Zombies/PaperZombie/PaperZombie");
		GameAPP.zombiePrefab.RegisterPath(6, "Zombies/Zombie_polevaulter/Dance/DancePolevaulterPrefab");
		GameAPP.zombiePrefab.RegisterPath(7, "Zombies/Zombie_polevaulter/Dance/DancePolevaulter2Prefab");
		GameAPP.zombiePrefab.RegisterPath(8, "Zombies/Door/ZombieDoor");
		GameAPP.zombiePrefab.RegisterPath(9, "Zombies/Zombie_football/Zombie_footballPrefab");
		GameAPP.zombiePrefab.RegisterPath(10, "Zombies/Zombie_Jackson/Zombie_JacksonPrefab");
		GameAPP.zombiePrefab.RegisterPath(11, "Zombies/Zombie/InWater/ZombieDuck");
		GameAPP.zombiePrefab.RegisterPath(12, "Zombies/Zombie/InWater/ZombieDuckCone");
		GameAPP.zombiePrefab.RegisterPath(13, "Zombies/Zombie/InWater/ZombieDuckBucket");
		GameAPP.zombiePrefab.RegisterPath(14, "Zombies/SubmarineZombie/SubmarineZombiePrefab");
		GameAPP.zombiePrefab.RegisterPath(15, "Zombies/PaperZombie/PaperZombie95");
		GameAPP.zombiePrefab.RegisterPath(16, "Zombies/Zombie_Driver/ZombieDriverPrefab");
		GameAPP.zombiePrefab.RegisterPath(17, "Zombies/Zombie_snorkle/Zombie_snorklePrefab");
		GameAPP.zombiePrefab.RegisterPath(18, "Zombies/Zombie_Driver/SuperDriver/SuperDriverPrefab");
		GameAPP.zombiePrefab.RegisterPath(19, "Zombies/Zombie_dolphinrider/DolphinriderPrefab");
		GameAPP.zombiePrefab.RegisterPath(20, "Zombies/Zombie_drown/DrownZombie");
		GameAPP.zombiePrefab.RegisterPath(21, "Zombies/Zombie/DollDiamondZombie");
		GameAPP.zombiePrefab.RegisterPath(22, "Zombies/Zombie/DollGoldZombie");
		GameAPP.zombiePrefab.RegisterPath(23, "Zombies/Zombie/DollSilverZombie");
		GameAPP.zombiePrefab.RegisterPath(100, "Zombies/PlantZombie/PeaShooterZ");
		GameAPP.zombiePrefab.RegisterPath(101, "Zombies/PlantZombie/CherryShooterZ");
		GameAPP.zombiePrefab.RegisterPath(102, "Zombies/PlantZombie/SuperCherryZ");
		GameAPP.zombiePrefab.RegisterPath(103, "Zombies/PlantZombie/WallNutZ");
		GameAPP.zombiePrefab.RegisterPath(104, "Zombies/PlantZombie/Paper/CherryPaper");
		GameAPP.zombiePrefab.RegisterPath(105, "Zombies/Zombie/RandomZombie");
		GameAPP.zombiePrefab.RegisterPath(106, "Zombies/PlantZombie/BucketNutZ");
		GameAPP.zombiePrefab.RegisterPath(107, "Zombies/PlantZombie/CherryNutZ/CherryNutZ");
		GameAPP.zombiePrefab.RegisterPath(108, "Zombies/PlantZombie/IronPeaZ/IronPeaZPrefab");
		GameAPP.zombiePrefab.RegisterPath(109, "Zombies/Zombie_football/TallNutFootballZ/TallNutFootballZPrefab");
		GameAPP.zombiePrefab.RegisterPath(110, "Zombies/Zombie/RandomPlusZombie");
		GameAPP.zombiePrefab.RegisterPath(111, "Zombies/PlantZombie/TallIceNutZ/TallIceNutZ");
		GameAPP.zombiePrefab.RegisterPath(200, "Zombies/InTravel/SuperSubmarine/SuperSubmarinePrefab");
		GameAPP.zombiePrefab.RegisterPath(201, "Zombies/InTravel/JacksonDriver/JacksonDriverPrefab");
		GameAPP.zombiePrefab.RegisterPath(202, "Zombies/InTravel/FootballDrown/FootballDrownPrefab");
		GameAPP.zombiePrefab.RegisterPath(203, "Zombies/InTravel/CherryPaper95/CherryPaper95");
	}

	private static void RegisterPreZombie()
	{
		GameAPP.preZombiePrefab.RegisterPath(0, "Zombies/Zombie/ZombiePreview");
		GameAPP.preZombiePrefab.RegisterPath(1, "Zombies/Zombie/ZombiePreview");
		GameAPP.preZombiePrefab.RegisterPath(2, "Zombies/Zombie/ConeZombiePreview");
		GameAPP.preZombiePrefab.RegisterPath(3, "Zombies/Zombie_polevaulter/PolevaulterZombiePreview");
		GameAPP.preZombiePrefab.RegisterPath(4, "Zombies/Zombie/BucketZombiePreview");
		GameAPP.preZombiePrefab.RegisterPath(5, "Zombies/PaperZombie/PaperZombiePreview");
		GameAPP.preZombiePrefab.RegisterPath(8, "Zombies/Door/ZombieDoorPreview");
		GameAPP.preZombiePrefab.RegisterPath(9, "Zombies/Zombie_football/Zombie_footballPreview");
		GameAPP.preZombiePrefab.RegisterPath(10, "Zombies/Zombie_Jackson/Zombie_JacksonPreview");
		GameAPP.preZombiePrefab.RegisterPath(14, "Zombies/SubmarineZombie/SubmarineZombiePreview");
		GameAPP.preZombiePrefab.RegisterPath(16, "Zombies/Zombie_Driver/ZombieDriverPreview");
		GameAPP.preZombiePrefab.RegisterPath(17, "Zombies/Zombie_snorkle/Zombie_snorklePreview");
		GameAPP.preZombiePrefab.RegisterPath(19, "Zombies/Zombie_dolphinrider/DolphinriderPreview");
		GameAPP.preZombiePrefab.RegisterPath(104, "Zombies/PlantZombie/Paper/CherryPaperPreview");
		GameAPP.preZombiePrefab.RegisterPath(105, "Zombies/Zombie/RandomZombiePreview");
		GameAPP.preZombiePrefab.RegisterPath(109, "Zombies/Zombie_football/TallNutFootballZ/TallNutFootballZPreview");
	}

	private static void RegisterBullet()
	{
		GameAPP.bulletPrefab.RegisterPath(0, "Bullet/Prefabs/ProjectilePea");
		GameAPP.bulletPrefab.RegisterPath(1, "Bullet/Prefabs/CherryBullet");
		GameAPP.bulletPrefab.RegisterPath(2, "Bullet/Prefabs/NutBullet");
		GameAPP.bulletPrefab.RegisterPath(3, "Bullet/Prefabs/SuperCherryBullet");
		GameAPP.bulletPrefab.RegisterPath(4, "Bullet/Prefabs/zombieblock1");
		GameAPP.bulletPrefab.RegisterPath(5, "Bullet/Prefabs/zombieblock2");
		GameAPP.bulletPrefab.RegisterPath(6, "Bullet/Prefabs/zombieblock3");
		GameAPP.bulletPrefab.RegisterPath(7, "Bullet/Prefabs/ProjectilePotato");
		GameAPP.bulletPrefab.RegisterPath(8, "Bullet/Prefabs/BulletSun");
		GameAPP.bulletPrefab.RegisterPath(9, "Bullet/Prefabs/Puff");
		GameAPP.bulletPrefab.RegisterPath(10, "Bullet/Prefabs/PuffPea");
		GameAPP.bulletPrefab.RegisterPath(11, "Bullet/Prefabs/ProjectileIronPea");
		GameAPP.bulletPrefab.RegisterPath(12, "Bullet/ThreeSpikeBullet/ThreeSpikeBullet");
		GameAPP.bulletPrefab.RegisterPath(13, "Bullet/Prefabs/PuffRandomColor");
		GameAPP.bulletPrefab.RegisterPath(14, "Bullet/Prefabs/PuffLove");
		GameAPP.bulletPrefab.RegisterPath(15, "Bullet/Prefabs/ProjectileSnowPea");
		GameAPP.bulletPrefab.RegisterPath(16, "Bullet/Prefabs/PuffSnowPea");
		GameAPP.bulletPrefab.RegisterPath(17, "Bullet/Prefabs/ProjectileIcicle");
		GameAPP.bulletPrefab.RegisterPath(18, "Bullet/Prefabs/ProjectileIcicleSmall");
		GameAPP.bulletPrefab.RegisterPath(19, "Bullet/Prefabs/FirePuffPea");
		GameAPP.bulletPrefab.RegisterPath(20, "Bullet/Prefabs/TrackBullet");
		GameAPP.bulletPrefab.RegisterPath(21, "Bullet/Prefabs/PuffSnow");
		GameAPP.bulletPrefab.RegisterPath(22, "Bullet/Prefabs/PuffBlack");
		GameAPP.bulletPrefab.RegisterPath(23, "Bullet/Prefabs/DoomBullet");
		GameAPP.bulletPrefab.RegisterPath(24, "Bullet/Prefabs/IceDoomBullet");
		GameAPP.bulletPrefab.RegisterPath(25, "Bullet/Prefabs/FirePea1");
		GameAPP.bulletPrefab.RegisterPath(26, "Bullet/Prefabs/FirePea2");
		GameAPP.bulletPrefab.RegisterPath(27, "Bullet/Prefabs/FirePea3");
		GameAPP.bulletPrefab.RegisterPath(28, "Bullet/Prefabs/SquashBullet");
		GameAPP.bulletPrefab.RegisterPath(29, "Bullet/Prefabs/TangkelpBullet");
		GameAPP.bulletPrefab.RegisterPath(30, "Bullet/Prefabs/FirekelpBullet");
		GameAPP.bulletPrefab.RegisterPath(31, "Bullet/FireCherryAn/FireCherry");
		GameAPP.bulletPrefab.RegisterPath(32, "Bullet/Prefabs/SquashKelpBullet");
		GameAPP.bulletPrefab.RegisterPath(33, "Bullet/Prefabs/ProjectileCactus");
		GameAPP.bulletPrefab.RegisterPath(34, "Bullet/Prefabs/ProjectileIceCactus");
		GameAPP.bulletPrefab.RegisterPath(35, "Bullet/Prefabs/ProjectileFireCactus");
		GameAPP.bulletPrefab.RegisterPath(36, "Bullet/Prefabs/CherrySquashBullet");
	}

	private static void RegisterParticle()
	{
		GameAPP.particlePrefab.RegisterPath(0, "Particle/Prefabs/PeaSplat");
		GameAPP.particlePrefab.RegisterPath(1, "Particle/Prefabs/Dirt");
		GameAPP.particlePrefab.RegisterPath(2, "Particle/Prefabs/BombCloud");
		GameAPP.particlePrefab.RegisterPath(3, "Particle/Prefabs/SunBombCloud");
		GameAPP.particlePrefab.RegisterPath(4, "Particle/Prefabs/CherrySplat");
		GameAPP.particlePrefab.RegisterPath(5, "Particle/Prefabs/NutPartical");
		GameAPP.particlePrefab.RegisterPath(6, "Particle/Prefabs/CherryNutPartical");
		GameAPP.particlePrefab.RegisterPath(7, "Particle/Prefabs/NutSplat");
		GameAPP.particlePrefab.RegisterPath(8, "Particle/Prefabs/PotaoParticle");
		GameAPP.particlePrefab.RegisterPath(9, "Particle/Prefabs/PotatoRise");
		GameAPP.particlePrefab.RegisterPath(10, "Particle/Prefabs/GreenCherrySplat");
		GameAPP.particlePrefab.RegisterPath(11, "Particle/Prefabs/RandomCloud");
		GameAPP.particlePrefab.RegisterPath(12, "Particle/Prefabs/ZombieBlockSplat");
		GameAPP.particlePrefab.RegisterPath(13, "Particle/Prefabs/PurpleNutDust");
		GameAPP.particlePrefab.RegisterPath(14, "Particle/Prefabs/BombCloudSmall");
		GameAPP.particlePrefab.RegisterPath(15, "Particle/Prefabs/PotatoSplat");
		GameAPP.particlePrefab.RegisterPath(16, "Particle/Prefabs/Health");
		GameAPP.particlePrefab.RegisterPath(17, "Particle/Prefabs/PuffSplat");
		GameAPP.particlePrefab.RegisterPath(18, "Particle/Prefabs/IronPeaSplat");
		GameAPP.particlePrefab.RegisterPath(19, "Particle/Prefabs/Fume");
		GameAPP.particlePrefab.RegisterPath(20, "Particle/Prefabs/MindControl");
		GameAPP.particlePrefab.RegisterPath(21, "Particle/Prefabs/FumeColorful");
		GameAPP.particlePrefab.RegisterPath(22, "Particle/Prefabs/FumeColorful2");
		GameAPP.particlePrefab.RegisterPath(23, "Particle/Prefabs/Star");
		GameAPP.particlePrefab.RegisterPath(24, "Particle/Prefabs/SnowPeaSplat");
		GameAPP.particlePrefab.RegisterPath(25, "Particle/Prefabs/Doom");
		GameAPP.particlePrefab.RegisterPath(26, "Particle/Prefabs/PuffBlackSplat");
		GameAPP.particlePrefab.RegisterPath(27, "Particle/Prefabs/DoomSplat");
		GameAPP.particlePrefab.RegisterPath(28, "Particle/Prefabs/IceDoomSplat");
		GameAPP.particlePrefab.RegisterPath(29, "Particle/Prefabs/IceDoom");
		GameAPP.particlePrefab.RegisterPath(30, "Particle/Prefabs/FumeIce");
		GameAPP.particlePrefab.RegisterPath(31, "Particle/Prefabs/FumeDoom");
		GameAPP.particlePrefab.RegisterPath(32, "Particle/Prefabs/WaterSplats");
		GameAPP.particlePrefab.RegisterPath(33, "Particle/Prefabs/Fire");
		GameAPP.particlePrefab.RegisterPath(34, "Particle/Prefabs/MachineExplode");
		GameAPP.particlePrefab.RegisterPath(35, "Particle/Prefabs/FireFree");
		GameAPP.particlePrefab.RegisterPath(36, "Particle/Prefabs/MachineExplodeRed");
		GameAPP.particlePrefab.RegisterPath(37, "Particle/Prefabs/Gloom");
		GameAPP.particlePrefab.RegisterPath(38, "Particle/Prefabs/GloomFire");
		GameAPP.particlePrefab.RegisterPath(39, "Particle/Prefabs/GloomIce");
	}

	private static void RegisterSprite()
	{
		GameAPP.spritePrefab.RegisterPath(0, "Zombies/Image/reanim/Zombie_outerarm_upper2");
		GameAPP.spritePrefab.RegisterPath(1, "Zombies/Image/reanim/Zombie_cone2");
		GameAPP.spritePrefab.RegisterPath(2, "Zombies/Image/reanim/Zombie_cone3");
		GameAPP.spritePrefab.RegisterPath(3, "Zombies/Image/reanim/Zombie_bucket2");
		GameAPP.spritePrefab.RegisterPath(4, "Zombies/Image/reanim/Zombie_bucket3");
		GameAPP.spritePrefab.RegisterPath(5, "Zombies/PaperZombie/paper_bone");
		GameAPP.spritePrefab.RegisterPath(6, "Zombies/PaperZombie/paper2");
		GameAPP.spritePrefab.RegisterPath(7, "Zombies/PaperZombie/paper3");
		GameAPP.spritePrefab.RegisterPath(8, "Plants/WallNut/crackedA");
		GameAPP.spritePrefab.RegisterPath(9, "Plants/WallNut/crackedB");
		GameAPP.spritePrefab.RegisterPath(10, "Zombies/PlantZombie/Paper/CherryPaper1");
		GameAPP.spritePrefab.RegisterPath(11, "Zombies/PlantZombie/Paper/CherryPaper2");
		GameAPP.spritePrefab.RegisterPath(12, "Zombies/Zombie/Zombie_cone2");
		GameAPP.spritePrefab.RegisterPath(13, "Zombies/Zombie/Zombie_cone3");
		GameAPP.spritePrefab.RegisterPath(14, "Zombies/PlantZombie/ironNut2");
		GameAPP.spritePrefab.RegisterPath(15, "Zombies/PlantZombie/ironNut3");
		GameAPP.spritePrefab.RegisterPath(16, "Plants/_Mixer/CherryNut/crack1");
		GameAPP.spritePrefab.RegisterPath(17, "Plants/_Mixer/CherryNut/crack2");
		GameAPP.spritePrefab.RegisterPath(18, "Zombies/Door/Zombie_screendoor2");
		GameAPP.spritePrefab.RegisterPath(19, "Zombies/Door/Zombie_screendoor3");
		GameAPP.spritePrefab.RegisterPath(20, "Zombies/Zombie_football/Zombie_football_helmet2");
		GameAPP.spritePrefab.RegisterPath(21, "Zombies/Zombie_football/Zombie_football_helmet3");
		GameAPP.spritePrefab.RegisterPath(22, "Zombies/Zombie_football/TallNutFootballZ/tnf2");
		GameAPP.spritePrefab.RegisterPath(23, "Zombies/Zombie_football/TallNutFootballZ/tnf3");
		GameAPP.spritePrefab.RegisterPath(24, "Zombies/Zombie/Gold2");
		GameAPP.spritePrefab.RegisterPath(25, "Zombies/Zombie/Gold3");
		GameAPP.spritePrefab.RegisterPath(26, "Zombies/Zombie_Jackson/Zombie_Jackson_outerarm_upper2");
		GameAPP.spritePrefab.RegisterPath(27, "Zombies/PlantZombie/TallIceNutZ/TallIceCracked1");
		GameAPP.spritePrefab.RegisterPath(28, "Zombies/PlantZombie/TallIceNutZ/TallIceCracked2");
		GameAPP.spritePrefab.RegisterPath(29, "Zombies/Zombie_Driver/Zombie_zamboni_1_damage1");
		GameAPP.spritePrefab.RegisterPath(30, "Zombies/Zombie_Driver/Zombie_zamboni_1_damage2");
		GameAPP.spritePrefab.RegisterPath(31, "Zombies/Zombie_Driver/Zombie_zamboni_2_damage2");
		GameAPP.spritePrefab.RegisterPath(32, "Zombies/Zombie_Driver/Zombie_zamboni_2_damage2");
		GameAPP.spritePrefab.RegisterPath(33, "Zombies/Zombie_Driver/SuperDriver/body_dmg1");
		GameAPP.spritePrefab.RegisterPath(34, "Zombies/Zombie_Driver/SuperDriver/lower_dmg1");
		GameAPP.spritePrefab.RegisterPath(35, "Zombies/Zombie_Driver/SuperDriver/body_dmg2");
		GameAPP.spritePrefab.RegisterPath(36, "Zombies/Zombie_Driver/SuperDriver/lower_dmg2");
		GameAPP.spritePrefab.RegisterPath(37, "Zombies/Zombie_Driver/SuperDriver/below_dmg");
		GameAPP.spritePrefab.RegisterPath(38, "Zombies/PaperZombie/paper_bone1");
		GameAPP.spritePrefab.RegisterPath(39, "Bullet/fireironpea");
		GameAPP.spritePrefab.RegisterPath(40, "Zombies/InTravel/FootballDrown/dmg1");
		GameAPP.spritePrefab.RegisterPath(41, "Zombies/InTravel/FootballDrown/dmg2");
		GameAPP.spritePrefab.RegisterPath(42, "Zombies/PaperZombie/book2");
		GameAPP.spritePrefab.RegisterPath(43, "Zombies/PaperZombie/book3");
		GameAPP.spritePrefab.RegisterPath(44, "Zombies/Zombie/DiamondDoll2");
		GameAPP.spritePrefab.RegisterPath(45, "Zombies/Zombie/DiamondDoll3");
		GameAPP.spritePrefab.RegisterPath(46, "Zombies/Zombie/GoldDoll2");
		GameAPP.spritePrefab.RegisterPath(47, "Zombies/Zombie/GoldDoll3");
		GameAPP.spritePrefab.RegisterPath(48, "Zombies/Zombie/SilverDoll2");
		GameAPP.spritePrefab.RegisterPath(49, "Zombies/Zombie/SilverDoll3");
		GameAPP.spritePrefab.RegisterPath(50, "Bullet/Colorfulpuffs/ColorfulPuff1");
		GameAPP.spritePrefab.RegisterPath(51, "Bullet/Colorfulpuffs/ColorfulPuff2");
		GameAPP.spritePrefab.RegisterPath(52, "Bullet/Colorfulpuffs/ColorfulPuff3");
		GameAPP.spritePrefab.RegisterPath(53, "Bullet/Colorfulpuffs/ColorfulPuff4");
		GameAPP.spritePrefab.RegisterPath(54, "Bullet/Colorfulpuffs/ColorfulPuff5");
		GameAPP.spritePrefab.RegisterPath(55, "Bullet/Colorfulpuffs/ColorfulPuff6");
		GameAPP.spritePrefab.RegisterPath(56, "Bullet/Colorfulpuffs/ColorfulPuff7");
	}

	private static void RegisterCoin()
	{
		GameAPP.coinPrefab.RegisterPath((int)ItemType.NormalSun, "Items/Sun/Sun");
		GameAPP.coinPrefab.RegisterPath((int)ItemType.BigSun, "Items/Sun/BigSun");
		GameAPP.coinPrefab.RegisterPath((int)ItemType.SmallSun, "Items/Sun/SmallSun");
	}

	private static void RegisterMusic()
	{
		GameAPP.musicPrefab.RegisterPath(0, "Music/MainMenu");
		GameAPP.musicPrefab.RegisterPath(1, "Music/SelectCard");
		GameAPP.musicPrefab.RegisterPath(2, "Music/Day");
		GameAPP.musicPrefab.RegisterPath(3, "Music/Day1");
		GameAPP.musicPrefab.RegisterPath(4, "Music/Night");
		GameAPP.musicPrefab.RegisterPath(5, "Music/Night1");
		GameAPP.musicPrefab.RegisterPath(6, "Music/Pool");
		GameAPP.musicPrefab.RegisterPath(7, "Music/Pool1");
		GameAPP.musicPrefab.RegisterPath(12, "Music/loon");
		GameAPP.musicPrefab.RegisterPath(13, "Music/battle");
		GameAPP.musicPrefab.RegisterPath(15, "Music/IZE");
	}

	internal static bool EvictModeAssets()
	{
		// Visit every map even when an earlier map released assets.
		return GameAPP.audioPrefab.EvictModeAssets()
			| GameAPP.plantPrefab.EvictModeAssets()
			| GameAPP.prePlantPrefab.EvictModeAssets()
			| GameAPP.zombiePrefab.EvictModeAssets()
			| GameAPP.preZombiePrefab.EvictModeAssets()
			| GameAPP.bulletPrefab.EvictModeAssets()
			| GameAPP.particlePrefab.EvictModeAssets()
			| GameAPP.coinPrefab.EvictModeAssets()
			| GameAPP.gridItemPrefab.EvictModeAssets()
			| GameAPP.spritePrefab.EvictModeAssets()
			| GameAPP.musicPrefab.EvictModeAssets()
			| Port41M10Resources.Evict();
	}
}
