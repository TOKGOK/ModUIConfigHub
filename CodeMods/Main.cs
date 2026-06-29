using UnityEngine;

namespace ModUIConfigHub
{
    /// <summary>
    /// ModUI 与配置中枢 V1.0.0
    /// 跨模组配置 API + 配置管理界面
    /// </summary>
    public class Main : SimpleModBehaviour
    {
        public override void OnModLoaded()
        {
            Log("V1.0.0 已加载");

            // 初始化存储层
            ConfigStorage.Initialize(ModFolder);

            // 初始化配置 API
            ConfigAPI.Initialize();

            // 初始化配置管理界面
            ConfigManagerUI.Instance.Show();
            Log("配置管理界面已就绪（按 F6 切换）");
        }

        public override void OnModUnloaded()
        {
            ConfigAPI.SaveAll();
            ConfigAPI.Shutdown();
            Log("已卸载");
        }

        private new void Log(string msg)
        {
            Debug.Log("[配置中枢] " + msg);
        }
    }
}
