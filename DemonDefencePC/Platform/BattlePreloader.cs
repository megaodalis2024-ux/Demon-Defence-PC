// Precarga y warming asincrono en segundo plano para que TODOS los botones "Next"
// (Store -> TowerChoose -> DiffcultChoose -> BattleScene) respondan en < 1 segundo
// sin bloquear el hilo principal ni tocar la nitidez 2.5D.
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using DemonDefence;
using Microsoft.Xna.Framework.Graphics;

namespace DemonDefencePC
{
    public static class BattlePreloader
    {
        private static readonly ConcurrentQueue<HdTextures.DecodedTexture> s_readyToUpload = new ConcurrentQueue<HdTextures.DecodedTexture>();
        private static readonly HashSet<string> s_keepKeys = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        private static readonly object s_lock = new object();
        private static CancellationTokenSource s_cts;
        private static string s_lastSig = "";

        public static bool HasPendingUploads => !s_readyToUpload.IsEmpty;

        /// <summary>Precarga texturas de la siguiente pantalla de menu y mantiene vivas las compartidas.</summary>
        public static void WarmMenuAsync(params string[] keys)
        {
            if (!HdTextures.Enabled || keys == null || keys.Length == 0) return;
            var list = new List<string>(keys.Length);
            foreach (string k in keys)
                if (!string.IsNullOrEmpty(k)) list.Add(k);
            StartWarm("M:" + string.Join("|", list), list);
        }

        /// <summary>Precarga tanto la siguiente pantalla de menu como los atlas de la batalla.</summary>
        public static void WarmBattleAndMenuAsync(int themeId, IEnumerable<int> towerIds, params string[] extraMenuKeys)
        {
            if (!HdTextures.Enabled) return;
            var list = new List<string>();
            if (extraMenuKeys != null)
            {
                foreach (string k in extraMenuKeys)
                    if (!string.IsNullOrEmpty(k)) list.Add(k);
            }
            AppendBattleKeys(list, themeId, towerIds, out string sig);
            StartWarm("BM:" + themeId + ":" + sig + ":" + (extraMenuKeys?.Length ?? 0), list);
        }

        /// <summary>Precarga solo los atlas de la batalla (al entrar en DiffcultChoose o justo antes de batalla).</summary>
        public static void WarmBattleAsync(int themeId, IEnumerable<int> towerIds)
        {
            if (!HdTextures.Enabled) return;
            var list = new List<string>();
            AppendBattleKeys(list, themeId, towerIds, out string sig);
            StartWarm("B:" + themeId + ":" + sig, list);
        }

        private static void AppendBattleKeys(List<string> keys, int themeId, IEnumerable<int> towerIds, out string towersSig)
        {
            var towers = new List<int>();
            if (towerIds != null)
            {
                foreach (int id in towerIds)
                    if (id >= 1 && id <= Constants.totalTowerCount && !towers.Contains(id))
                        towers.Add(id);
            }
            if (towers.Count == 0) towers.Add(1);
            towers.Sort();
            towersSig = string.Join(",", towers);

            keys.Add($"GameImages/images/res_theme_{themeId}_bg");
            keys.Add($"GameImages/images/res_theme_{themeId}_object");
            keys.Add("GameImages/images/res_item");
            keys.Add("GameImages/images/res_gameStart");
            keys.Add("GameImages/images/enemy");
            keys.Add("GameImages/images/res_lb");
            keys.Add("GameImages/lifebar_grey1");
            keys.Add("GameImages/lifebar_green");
            keys.Add("GameImages/lifebar_red");
            keys.Add("GameImages/monster_number");
            keys.Add("GameImages/store_diamond_text");

            foreach (int id in towers)
            {
                string name = Constants.getTowerNameById(id);
                if (!string.IsNullOrEmpty(name))
                    keys.Add("GameImages/images/" + name);
            }
        }

        private static void StartWarm(string sig, List<string> keys)
        {
            CancellationToken ct;
            lock (s_lock)
            {
                s_keepKeys.Clear();
                foreach (string k in keys)
                    s_keepKeys.Add(HdTextures.NormalizeKey(k));

                if (s_lastSig == sig) return;
                s_cts?.Cancel();
                s_cts = new CancellationTokenSource();
                s_lastSig = sig;
                ct = s_cts.Token;
            }

            Task.Run(() =>
            {
                foreach (string key in keys)
                {
                    if (ct.IsCancellationRequested) break;
                    if (HdTextures.IsCachedOnGpu(key)) continue;
                    try
                    {
                        var decoded = HdTextures.DecodeOffThread(key);
                        if (decoded != null && !ct.IsCancellationRequested)
                            s_readyToUpload.Enqueue(decoded);
                    }
                    catch (Exception ex)
                    {
                        Console.Error.WriteLine($"[Preload] omitido {key}: {ex.Message}");
                    }
                }
            }, ct);
        }

        /// <summary>Sube a la GPU una textura decodificada por frame en menus para mantener 60 FPS.</summary>
        public static void PumpOneUpload(GraphicsDevice gd)
        {
            if (gd == null || s_readyToUpload.IsEmpty) return;
            if (s_readyToUpload.TryDequeue(out var decoded))
            {
                try
                {
                    HdTextures.UploadDecodedToGpu(gd, decoded);
                }
                catch (Exception ex)
                {
                    Console.Error.WriteLine($"[Preload] upload {decoded.Key}: {ex.Message}");
                }
            }
        }

        /// <summary>Sube de golpe las texturas ya decodificadas en RAM justo al pulsar Next.</summary>
        public static void FlushReadyUploads(GraphicsDevice gd)
        {
            if (gd == null) return;
            while (s_readyToUpload.TryDequeue(out var decoded))
            {
                try
                {
                    HdTextures.UploadDecodedToGpu(gd, decoded);
                }
                catch { }
            }
        }

        /// <summary>Claves normalizadas que NO deben purgarse en la transicion en curso.</summary>
        public static HashSet<string> GetKeepKeysSnapshot()
        {
            lock (s_lock)
            {
                return s_keepKeys.Count == 0
                    ? null
                    : new HashSet<string>(s_keepKeys, StringComparer.OrdinalIgnoreCase);
            }
        }

        public static void Reset()
        {
            lock (s_lock)
            {
                s_cts?.Cancel();
                s_lastSig = "";
                s_keepKeys.Clear();
            }
            while (s_readyToUpload.TryDequeue(out _)) { }
        }
    }
}
