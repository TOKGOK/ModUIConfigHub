using System;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

namespace ModUIConfigHub
{
    /// <summary>跨模组配置 API</summary>
    public static class ConfigAPI
    {
        private static bool _ready;
        private static RegistryData _registry;
        private static Dictionary<string, ConfigData> _cache;
        private static Dictionary<string, List<Action<object>>> _callbacks;
        private static List<Action> _pending;

        public static event Action OnReady;
        public static bool IsReady => _ready;

        internal static void Initialize()
        {
            if (_ready) return;
            _cache = new Dictionary<string, ConfigData>();
            _callbacks = new Dictionary<string, List<Action<object>>>();
            _pending = new List<Action>();
            _registry = ConfigStorage.LoadRegistry();
            _ready = true;
            foreach (var a in _pending) try { a(); } catch { }
            _pending.Clear();
            OnReady?.Invoke();
            Debug.Log("[配置中枢] 配置 API 已就绪");
        }

        internal static void Shutdown()
        {
            SaveAll();
            _ready = false;
            _registry = null; _cache = null; _callbacks = null; _pending = null;
            OnReady = null;
        }

        // ===== 注册 =====
        public static void Register(string modId, string key, object defaultValue, string label = "", string desc = "", string category = "通用")
        {
            var type = InferType(defaultValue);
            var entry = new ConfigEntry
            {
                key = key, type = type,
                defaultValue = Convert.ToString(defaultValue, CultureInfo.InvariantCulture),
                label = string.IsNullOrEmpty(label) ? key : label,
                description = desc, category = category
            };

            if (!_ready) { _pending?.Add(() => CompleteRegistration(modId, entry)); return; }
            CompleteRegistration(modId, entry);
        }

        private static void CompleteRegistration(string modId, ConfigEntry entry)
        {
            var modReg = ConfigStorage.FindModRegistry(_registry, modId);
            if (modReg == null) { modReg = new ModRegistry { modId = modId, version = "1.0.0" }; _registry.mods.Add(modReg); }

            bool found = false;
            for (int i = 0; i < modReg.configs.Count; i++)
            {
                if (modReg.configs[i].key == entry.key) { modReg.configs[i] = entry; found = true; break; }
            }
            if (!found) modReg.configs.Add(entry);

            ConfigStorage.SaveRegistry(_registry);
            EnsureLoaded(modId);
        }

        // ===== 读取 =====
        public static int GetInt(string modId, string key, int fallback = 0)
        {
            var raw = GetRaw(modId, key); if (raw == null) return fallback;
            return int.TryParse(raw, NumberStyles.Integer, CultureInfo.InvariantCulture, out int r) ? r : fallback;
        }

        public static float GetFloat(string modId, string key, float fallback = 0f)
        {
            var raw = GetRaw(modId, key); if (raw == null) return fallback;
            return float.TryParse(raw, NumberStyles.Float, CultureInfo.InvariantCulture, out float r) ? r : fallback;
        }

        public static bool GetBool(string modId, string key, bool fallback = false)
        {
            var raw = GetRaw(modId, key); if (raw == null) return fallback;
            return bool.TryParse(raw, out bool r) ? r : fallback;
        }

        public static string GetString(string modId, string key, string fallback = "")
            => GetRaw(modId, key) ?? fallback;

        // ===== 写入 =====
        public static void SetInt(string modId, string key, int v) => SetRaw(modId, key, v.ToString(CultureInfo.InvariantCulture));
        public static void SetFloat(string modId, string key, float v) => SetRaw(modId, key, v.ToString(CultureInfo.InvariantCulture));
        public static void SetBool(string modId, string key, bool v) => SetRaw(modId, key, v.ToString());
        public static void SetString(string modId, string key, string v) => SetRaw(modId, key, v ?? "");

        // ===== 事件 =====
        public static void Subscribe(string modId, string key, Action<object> cb)
        {
            if (!_ready || cb == null) return;
            var k = modId + "." + key;
            if (!_callbacks.ContainsKey(k)) _callbacks[k] = new List<Action<object>>();
            _callbacks[k].Add(cb);
        }

        // ===== 保存 =====
        public static void Save(string modId)
        {
            if (!_ready) return;
            if (_cache.TryGetValue(modId, out var d)) ConfigStorage.Save(modId, d);
        }

        public static void SaveAll()
        {
            if (!_ready) return;
            foreach (var kvp in _cache) ConfigStorage.Save(kvp.Key, kvp.Value);
            ConfigStorage.SaveRegistry(_registry);
        }

        // ===== 查询（UI 用）=====
        public static List<string> GetModIds()
        {
            if (!_ready || _registry?.mods == null) return new List<string>();
            var r = new List<string>();
            foreach (var m in _registry.mods) if (m.configs.Count > 0) r.Add(m.modId);
            return r;
        }

        public static List<ConfigEntry> GetEntries(string modId)
        {
            if (!_ready) return new List<ConfigEntry>();
            var mr = ConfigStorage.FindModRegistry(_registry, modId);
            return mr?.configs ?? new List<ConfigEntry>();
        }

        // ===== 内部 =====
        private static string GetRaw(string modId, string key)
        {
            if (!_ready) return null;
            EnsureLoaded(modId);
            if (!_cache.TryGetValue(modId, out var d)) return null;
            var v = ConfigStorage.FindValue(d, key);
            if (v == null) { var e = ConfigStorage.FindConfigEntry(_registry, modId, key); return e?.defaultValue; }
            return v;
        }

        private static void SetRaw(string modId, string key, string value)
        {
            if (!_ready) return;
            EnsureLoaded(modId);
            if (!_cache.TryGetValue(modId, out var d)) return;
            ConfigStorage.SetValue(d, key, value);

            var k = modId + "." + key;
            if (_callbacks.TryGetValue(k, out var cbs))
            {
                foreach (var cb in cbs) try { cb(value); } catch (Exception ex) { Debug.LogError("[配置中枢] 回调异常: " + ex.Message); }
            }
        }

        private static void EnsureLoaded(string modId)
        {
            if (_cache.ContainsKey(modId)) return;
            _cache[modId] = ConfigStorage.Load(modId);
        }

        private static ConfigDataType InferType(object v)
        {
            if (v is int) return ConfigDataType.Int;
            if (v is float) return ConfigDataType.Float;
            if (v is bool) return ConfigDataType.Bool;
            if (v is string) return ConfigDataType.String;
            if (v is Enum) return ConfigDataType.Enum;
            return ConfigDataType.String;
        }
    }
}
