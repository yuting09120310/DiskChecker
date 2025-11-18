using isRock.LineBot;
using System;
using System.IO;
using System.Text;

public class DiskChecker
{
    public static void CheckDisks(string ip)
    {
        StringBuilder warnMsg = new StringBuilder();
        bool hasWarning = false;

        foreach (DriveInfo drive in DriveInfo.GetDrives())
        {
            if (!drive.IsReady) continue;

            long total = drive.TotalSize;
            long free = drive.TotalFreeSpace;
            long used = total - free;

            double freePercent = (free * 100.0) / total;

            double totalGB = total / 1024.0 / 1024.0 / 1024.0;
            double usedGB = used / 1024.0 / 1024.0 / 1024.0;
            double freeGB = free / 1024.0 / 1024.0 / 1024.0;

            string line = $"{drive.Name}/ {totalGB:0}GB // {usedGB:0}GB 使用中 (剩餘 {freeGB:0}GB, {freePercent:0}%)";

            if (freePercent < 10)
            {
                hasWarning = true;
                line += " ⚠️ 剩餘容量低於 10% ，請盡速清理 LOG 或大檔案";
            }

            warnMsg.AppendLine(line);
        }

        // 有異常才通知
        if (hasWarning)
        {
            TriggerNotifyHelper.Send(ip, warnMsg.ToString());
        }
    }

    public static class TriggerNotifyHelper
    {
        public static void Send(string targetAddress, string diskMessage)
        {
            string ChannelAccessToken = "PiNqmZPoNCATy/WBT05hL3xzNJoPcMb7o9GwTim4I/+ZrH6pcUeTOTJCpYCVPKkw3pQkfyP8Ijv7yn8CmiD4lrMH7ul7v3dsJYybxtx1nGO/Qvwf9YZGaIAktIpf4ynZckpcqBldE2ffFYg8NXwZUAdB04t89/1O/w1cDnyilFU=";

            Bot bot = new Bot(ChannelAccessToken);

            string header = $@"🚨 異常通知
🌐 服務位址：{targetAddress}
📄 詳細訊息：
";
            // 你的 LINE 使用者 ID
            string userId = "Cb1d7099bfff95cb26b1699d9ff9f4642";

            // LINE API 限制單則訊息長度為 5000 字元
            int maxMessageLength = 5000;
            
            string fullMessage = header + diskMessage;

            bot.PushMessage(userId, fullMessage);
        }
    }

    public static string GetLocalIP()
    {
        var host = System.Net.Dns.GetHostEntry(System.Net.Dns.GetHostName());
        foreach (var ip in host.AddressList)
        {
            if (ip.AddressFamily == System.Net.Sockets.AddressFamily.InterNetwork)
            {
                return ip.ToString();
            }
        }
        return "Unknown";
    }


    static void Main(string[] args)
    {
        string ip = GetLocalIP();
        DiskChecker.CheckDisks(ip);
    }
}
