/* IVT
 * @Project : hisnguonmo
 * Copyright (C) 2017 INVENTEC
 *
 * This program is free software: you can redistribute it and/or modify
 * it under the terms of the GNU General Public License as published by
 * the Free Software Foundation, either version 3 of the License, or
 * (at your option) any later version.
 *
 * This program is distributed in the hope that it will be useful,
 * but WITHOUT ANY WARRANTY; without even the implied warranty of
 * MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.See the
 * GNU General Public License for more details.
 *
 * You should have received a copy of the GNU General Public License
 * along with this program. If not, see <http://www.gnu.org/licenses/>.
 */
using AForge.Video.DirectShow;
using Inventec.Common.Logging;
using Microsoft.Win32;
using System;
using System.Management;
using System.Text;
using System.Windows.Forms;

namespace HIS.Desktop.Plugins.Camera
{
    /// <summary>
    /// Ghi log chẩn đoán môi trường camera của máy trạm khi mở form Camera:
    /// tiến trình, phiên làm việc, thiết bị DirectShow nhìn thấy (AForge + DirectX.Capture),
    /// đăng ký DirectShow trong registry 32/64-bit, quyền camera Windows, thiết bị PnP.
    /// Chỉ ghi log, không ảnh hưởng luồng xử lý.
    /// </summary>
    public class CameraDiagnostics
    {
        private const string VIDEO_INPUT_CATEGORY = "{860BB310-5D01-11D0-BD3B-00A0C911CE86}";
        private const string CONSENT_WEBCAM = @"Software\Microsoft\Windows\CurrentVersion\CapabilityAccessManager\ConsentStore\webcam";
        private const string POLICY_APP_PRIVACY = @"SOFTWARE\Policies\Microsoft\Windows\AppPrivacy";

        public static void Log(int connectionType)
        {
            StringBuilder sb = new StringBuilder();
            try
            {
                sb.AppendLine("===== CAMERA DIAGNOSTICS v6 =====");
                sb.AppendLine("Uptime (minutes since boot): " + (Environment.TickCount / 60000));
                sb.AppendLine("ConnectionType (1=SVideo/AForge, 2=Usb/DirectX.Capture): " + connectionType);
                AppendProcessInfo(sb);
                AppendAForgeDevices(sb);
                AppendDirectXCaptureDevices(sb);
                AppendRegistryCategory(sb, RegistryView.Registry32);
                AppendRegistryCategory(sb, RegistryView.Registry64);
                AppendPrivacySettings(sb);
                AppendPnpDevices(sb);
                CameraDirectShowProbe.Append(sb);
                CameraGraphProbe.Append(sb);
                sb.AppendLine("===== END CAMERA DIAGNOSTICS =====");
            }
            catch (Exception ex)
            {
                sb.AppendLine("Diagnostics error: " + ex);
            }
            LogSystem.Warn(sb.ToString());
        }

        private static void AppendProcessInfo(StringBuilder sb)
        {
            try
            {
                sb.AppendLine("OS: " + Environment.OSVersion + " | Is64BitOS=" + Environment.Is64BitOperatingSystem
                    + " | Is64BitProcess=" + Environment.Is64BitProcess
                    + " | CLR=" + Environment.Version);
                sb.AppendLine("Machine=" + Environment.MachineName + " | User=" + Environment.UserName
                    + " | TerminalServerSession=" + SystemInformation.TerminalServerSession
                    + " | UserInteractive=" + Environment.UserInteractive);
                sb.AppendLine("Exe: " + Application.ExecutablePath);
            }
            catch (Exception ex)
            {
                sb.AppendLine("ProcessInfo error: " + ex.Message);
            }
        }

        private static void AppendAForgeDevices(StringBuilder sb)
        {
            try
            {
                FilterInfoCollection devices = new FilterInfoCollection(FilterCategory.VideoInputDevice);
                sb.AppendLine("AForge VideoInputDevice count=" + devices.Count);
                for (int i = 0; i < devices.Count; i++)
                {
                    sb.AppendLine("  [" + i + "] " + devices[i].Name + " | " + devices[i].MonikerString);
                    AppendAForgeCapabilities(sb, devices[i].MonikerString);
                    AppendAForgeFrameTest(sb, devices[i].MonikerString);
                }
            }
            catch (Exception ex)
            {
                sb.AppendLine("AForge enumerate error: " + ex);
            }
        }

        private static void AppendAForgeCapabilities(StringBuilder sb, string monikerString)
        {
            try
            {
                VideoCaptureDevice device = new VideoCaptureDevice(monikerString);
                VideoCapabilities[] caps = device.VideoCapabilities;
                sb.AppendLine("      capabilities=" + (caps == null ? 0 : caps.Length));
                if (caps != null)
                {
                    for (int i = 0; i < caps.Length && i < 5; i++)
                    {
                        sb.AppendLine("      " + caps[i].FrameSize.Width + "x" + caps[i].FrameSize.Height + " @" + caps[i].AverageFrameRate + "fps");
                    }
                }
            }
            catch (Exception ex)
            {
                sb.AppendLine("      capabilities error: " + ex.Message);
            }
        }

        /// <summary>
        /// Mo thiet bi that bang AForge, cho toi da 4 giay, dem so khung hinh nhan duoc va loi tra ve.
        /// </summary>
        private static void AppendAForgeFrameTest(StringBuilder sb, string monikerString)
        {
            AppendAForgeFrameTest(sb, monikerString, null);
            try
            {
                VideoCapabilities[] caps = new VideoCaptureDevice(monikerString).VideoCapabilities;
                if (caps != null)
                {
                    for (int i = 0; i < caps.Length && i < 5; i++)
                    {
                        AppendAForgeFrameTest(sb, monikerString, caps[i]);
                    }
                }
            }
            catch (Exception ex)
            {
                sb.AppendLine("      frame test per resolution error: " + ex.Message);
            }
        }

        private static void AppendAForgeFrameTest(StringBuilder sb, string monikerString, VideoCapabilities capability)
        {
            VideoCaptureDevice device = null;
            try
            {
                int frames = 0;
                string firstFrame = "";
                string error = "";
                string finished = "";
                device = new VideoCaptureDevice(monikerString);
                if (capability != null)
                {
                    device.VideoResolution = capability;
                }
                device.NewFrame += (s, e) =>
                {
                    frames++;
                    if (frames == 1 && e.Frame != null)
                    {
                        firstFrame = e.Frame.Width + "x" + e.Frame.Height + " " + e.Frame.PixelFormat;
                    }
                };
                device.VideoSourceError += (s, e) => { error = e.Description; };
                device.PlayingFinished += (s, e) => { finished = e.ToString(); };
                System.Diagnostics.Stopwatch watch = System.Diagnostics.Stopwatch.StartNew();
                device.Start();
                while (watch.ElapsedMilliseconds < 3000 && frames < 10 && String.IsNullOrEmpty(error) && String.IsNullOrEmpty(finished))
                {
                    System.Threading.Thread.Sleep(100);
                }
                long elapsed = watch.ElapsedMilliseconds;
                device.SignalToStop();
                device.WaitForStop();
                sb.AppendLine("      frame test " + (capability == null ? "default" : capability.FrameSize.Width + "x" + capability.FrameSize.Height) + ": frames=" + frames + " in " + elapsed + "ms | first=" + firstFrame
                    + " | error=" + error + " | finished=" + finished + " | bytesReceived=" + device.BytesReceived);
            }
            catch (Exception ex)
            {
                sb.AppendLine("      frame test error: " + ex);
                try { if (device != null && device.IsRunning) { device.SignalToStop(); device.WaitForStop(); } } catch { }
            }
        }

        private static void AppendDirectXCaptureDevices(StringBuilder sb)
        {
            try
            {
                Type filtersType = Type.GetType("DirectX.Capture.Filters, DirectX.Capture", false);
                if (filtersType == null)
                {
                    sb.AppendLine("DirectX.Capture: assembly not loaded");
                    return;
                }
                object filters = Activator.CreateInstance(filtersType);
                object videoInputs = filtersType.GetField("VideoInputDevices").GetValue(filters);
                int count = (int)videoInputs.GetType().GetProperty("Count").GetValue(videoInputs, null);
                sb.AppendLine("DirectX.Capture VideoInputDevices count=" + count);
                for (int i = 0; i < count; i++)
                {
                    object filter = videoInputs.GetType().GetProperty("Item").GetValue(videoInputs, new object[] { i });
                    sb.AppendLine("  [" + i + "] " + filter.GetType().GetField("Name").GetValue(filter)
                        + " | " + filter.GetType().GetField("MonikerString").GetValue(filter));
                }
            }
            catch (Exception ex)
            {
                sb.AppendLine("DirectX.Capture enumerate error: " + (ex.InnerException ?? ex).Message);
            }
        }

        private static void AppendRegistryCategory(StringBuilder sb, RegistryView view)
        {
            try
            {
                using (RegistryKey root = RegistryKey.OpenBaseKey(RegistryHive.ClassesRoot, view))
                using (RegistryKey instance = root.OpenSubKey(@"CLSID\" + VIDEO_INPUT_CATEGORY + @"\Instance"))
                {
                    if (instance == null)
                    {
                        sb.AppendLine("Registry " + view + " VideoInputDevice\\Instance: (key not found)");
                        return;
                    }
                    string[] names = instance.GetSubKeyNames();
                    sb.AppendLine("Registry " + view + " VideoInputDevice\\Instance count=" + names.Length);
                    foreach (string name in names)
                    {
                        using (RegistryKey item = instance.OpenSubKey(name))
                        {
                            sb.AppendLine("  " + name + " | FriendlyName=" + (item == null ? "" : Convert.ToString(item.GetValue("FriendlyName")))
                                + " | DevicePath=" + (item == null ? "" : Convert.ToString(item.GetValue("DevicePath"))));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                sb.AppendLine("Registry " + view + " error: " + ex.Message);
            }
        }

        private static void AppendPrivacySettings(StringBuilder sb)
        {
            AppendRegistryValue(sb, Registry.CurrentUser, CONSENT_WEBCAM, "Value", "Privacy HKCU webcam (apps)");
            AppendRegistryValue(sb, Registry.CurrentUser, CONSENT_WEBCAM + @"\NonPackaged", "Value", "Privacy HKCU webcam\\NonPackaged (desktop apps)");
            AppendRegistryValue(sb, Registry.LocalMachine, CONSENT_WEBCAM, "Value", "Privacy HKLM webcam (device)");
            AppendRegistryValue(sb, Registry.LocalMachine, POLICY_APP_PRIVACY, "LetAppsAccessCamera", "Policy LetAppsAccessCamera");
            AppendRegistryValue(sb, Registry.LocalMachine, @"SOFTWARE\Microsoft\Windows Media Foundation\Platform", "EnableFrameServerMode", "FrameServer HKLM 64 EnableFrameServerMode");
            AppendRegistryValue(sb, Registry.LocalMachine, @"SOFTWARE\WOW6432Node\Microsoft\Windows Media Foundation\Platform", "EnableFrameServerMode", "FrameServer HKLM 32 EnableFrameServerMode");
            AppendRegistryValue(sb, Registry.LocalMachine, POLICY_APP_PRIVACY, "LetAppsAccessCamera_ForceDenyTheseApps", "Policy LetAppsAccessCamera_ForceDenyTheseApps");
        }

        private static void AppendRegistryValue(StringBuilder sb, RegistryKey hive, string path, string valueName, string label)
        {
            try
            {
                using (RegistryKey key = hive.OpenSubKey(path))
                {
                    object value = key == null ? null : key.GetValue(valueName);
                    string text = value == null ? "(not set)" : (value is string[] ? String.Join(";", (string[])value) : Convert.ToString(value));
                    sb.AppendLine(label + ": " + text);
                }
            }
            catch (Exception ex)
            {
                sb.AppendLine(label + " error: " + ex.Message);
            }
        }

        private static void AppendPnpDevices(StringBuilder sb)
        {
            try
            {
                string query = "SELECT Name, DeviceID, Status, Service, ConfigManagerErrorCode, PNPClass, Manufacturer FROM Win32_PnPEntity"
                    + " WHERE PNPClass = 'Camera' OR PNPClass = 'Image' OR Service = 'usbvideo'";
                using (ManagementObjectSearcher searcher = new ManagementObjectSearcher(query))
                using (ManagementObjectCollection items = searcher.Get())
                {
                    int count = 0;
                    foreach (ManagementObject item in items)
                    {
                        count++;
                        sb.AppendLine("  PnP: " + item["Name"] + " | Class=" + item["PNPClass"] + " | Service=" + item["Service"]
                            + " | Status=" + item["Status"] + " | ErrorCode=" + item["ConfigManagerErrorCode"]
                            + " | Manufacturer=" + item["Manufacturer"] + " | " + item["DeviceID"]);
                    }
                    sb.AppendLine("PnP camera/image devices count=" + count);
                }
            }
            catch (Exception ex)
            {
                sb.AppendLine("PnP enumerate error: " + ex.Message);
            }
        }
    }
}
