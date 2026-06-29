using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace ModUIConfigHub
{
    /// <summary>配置文件读写层</summary>
    public static class ConfigStorage
    {
        private static string _configRoot;

        public static void Initialize(string modFolder)
        {
            _configRoot = Path.Combine(modFolder, "configs");
            Directory.CreateDirectory(_configRoot);
        }

        public static string GetConfigPath(string modId) => Path.Combine(_configRoot, modId + ".json");
        public static string GetRegistryPath() => Path.Combine(_configRoot, "_registry.json");

        public static ConfigData Load(string modId)
        {
            string path = GetConfigPath(modId);
            if (!File.Exists(path)) return new ConfigData();
            try
            {
                return JsonUtility.FromJson<ConfigData>(File.ReadAllText(path)) ?? new ConfigData();
            }
            catch { return new ConfigData(); }
        }

        public static void Save(string modId, ConfigData data)
        {
            data.lastModified = DateTime.UtcNow.ToString("o");
            try { File.WriteAllText(GetConfigPath(modId), JsonUtility.ToJson(data, true)); }
            catch (Exception ex) { Debug.LogError("[配置中枢] 保存失败: " + ex.Message); }
        }

        public static RegistryData LoadRegistry()
        {
            string path = GetRegistryPath();
            if (!File.Exists(path)) return new RegistryData();
            try { return JsonUtility.FromJson<RegistryData>(File.ReadAllText(path)) ?? new RegistryData(); }
            catch { return new RegistryData(); }
        }

        public static void SaveRegistry(RegistryData data)
        {
            try { File.WriteAllText(GetRegistryPath(), JsonUtility.ToJson(data, true)); }
            catch (Exception ex) { Debug.LogError("[配置中枢] 保存注册表失败: " + ex.Message); }
        }

        public static string FindValue(ConfigData data, string key)
        {
            if (data?.values == null) return null;
            foreach (var v in data.values) if (v.key == key) return v.value;
            return null;
        }

        public static void SetValue(ConfigData data, string key, string value)
        {
            if (data.values == null) data.values = new List<ConfigValue>();
            foreach (var v in data.values)
            {
                if (v.key == key) { v.value = value; return; }
            }
            data.values.Add(new ConfigValue { key = key, value = value });
        }

        public static ModRegistry FindModRegistry(RegistryData registry, string modId)
        {
            if (registry?.mods == null) return null;
            foreach (var m in registry.mods) if (m.modId == modId) return m;
            return null;
        }

        public static ConfigEntry FindConfigEntry(RegistryData registry, string modId, string key)
        {
            var modReg = FindModRegistry(registry, modId);
            if (modReg?.configs == null) return null;
            foreach (var c in modReg.configs) if (c.key == key) return c;
            return null;
        }
    }
}
