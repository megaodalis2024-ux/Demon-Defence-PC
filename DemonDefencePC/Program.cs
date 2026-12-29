DemonDefencePC.AppUpdater.WaitForPreviousVersion(args);
DemonDefencePC.CrashLog.Install(); // lo primero: cualquier fallo posterior queda en crash_log.txt
using var game = new DemonDefence.Game1();
game.Run();
