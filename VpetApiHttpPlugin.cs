using System;
using System.Windows;
using VPet_Simulator.Windows.Interface;

namespace VPet.Plugin.VpetAPI
{
    public sealed class VpetApiHttpPlugin : MainPlugin
    {
        public override string PluginName => "VpetAPI";

        private HttpControlServer? server;
        private PetMover? mover;
        private WorkCatalog? workCatalog;
        private VpetStateController? stateController;
        private LevelLimitAdjuster? levelLimitAdjuster;

        public VpetApiHttpPlugin(IMainWindow mainwin) : base(mainwin)
        {
        }

        public override void LoadPlugin()
        {
            // 标记插件已加载
            VpetApiService.MarkLoaded();
            
            // 初始化面板 UI 同步（替代 Harmony 补丁：兼容 .NET 10 宿主，避免与其他 mod 的 0Harmony 版本冲突）
            UIDataFaker.Initialize(() => MW.Main?.ToolBar, MW.Dispatcher);

            mover = new PetMover(MW);
            workCatalog = new WorkCatalog(MW);
            levelLimitAdjuster = new LevelLimitAdjuster(MW);
            stateController = new VpetStateController(MW, workCatalog, mover, levelLimitAdjuster);

            try
            {
                HttpControlServer? started = null;
                Exception? lastError = null;
                var startPort = ResolveStartPort();
                for (var candidate = startPort; candidate < startPort + PortScanRange; candidate++)
                {
                    var attempt = new HttpControlServer(stateController.HandleAsync, candidate);
                    try
                    {
                        attempt.Start();
                        started = attempt;
                        break;
                    }
                    catch (Exception ex)
                    {
                        lastError = ex;
                        try { attempt.Stop(); } catch { }
                    }
                }

                if (started == null)
                    throw lastError ?? new InvalidOperationException("没有可用端口");

                server = started;
                
                // 标记服务已启动
                VpetApiService.Start(server.Port);
                
                TryNotify($"VpetAPI HTTP 服务已启动：127.0.0.1:{server.Port}");
            }
            catch (Exception ex)
            {
                // 标记服务启动失败
                VpetApiService.MarkFailed(ex.Message);
                
                TryNotify($"VpetAPI HTTP 服务启动失败：{ex.Message}");
                try
                {
                    MW.Dispatcher.Invoke(() =>
                    {
                        MessageBox.Show(
                            $"VpetAPI HTTP 服务启动失败：{ex.Message}\n\n" +
                            $"已依次尝试端口 {ResolveStartPort()}-{ResolveStartPort() + PortScanRange - 1}，全部无法监听。",
                            "VpetAPI",
                            MessageBoxButton.OK,
                            MessageBoxImage.Warning);
                    });
                }
                catch
                {
                }
            }
        }

        ~VpetApiHttpPlugin()
        {
            try { server?.Stop(); } catch { }
            try { UIDataFaker.Uninitialize(); } catch { }
            try { VpetApiService.Stop(); } catch { }
        }

        private const int PortScanRange = 20;

        private static int ResolveStartPort()
        {
            var raw = Environment.GetEnvironmentVariable("VPETAPI_PORT");
            return int.TryParse(raw, out var port) && port > 0 && port <= 65535 ? port : 52814;
        }

        private void TryNotify(string text)
        {
            try { MW.Dispatcher.BeginInvoke(() => MW.Main.LabelDisplayShow(text, 5000)); } catch { }
        }
    }
}

