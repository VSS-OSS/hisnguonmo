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
using Microsoft.Win32;
using System;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.ComTypes;
using System.Text;

namespace HIS.Desktop.Plugins.Camera
{
    /// <summary>
    /// Soi DirectShow ở mức COM, không qua AForge: bản Windows, các filter codec chuẩn có khởi tạo được không,
    /// danh sách filter DirectShow đã đăng ký, và định dạng thật (MJPG/YUY2...) từng pin của webcam.
    /// Chỉ ghi log chẩn đoán.
    /// </summary>
    public class CameraDirectShowProbe
    {
        private static readonly Guid CLSID_SystemDeviceEnum = new Guid("62BE5D10-60EB-11d0-BD3B-00A0C911CE86");
        private static readonly Guid CLSID_VideoInputDeviceCategory = new Guid("860BB310-5D01-11d0-BD3B-00A0C911CE86");
        private static readonly Guid CLSID_LegacyAmFilterCategory = new Guid("083863F1-70DE-11d0-BD40-00A0C911CE86");
        private static readonly Guid IID_IBaseFilter = new Guid("56a86895-0ad4-11ce-b03a-0020af0ba770");
        private static readonly Guid IID_IPropertyBag = new Guid("55272A00-42CB-11CE-8135-00AA004BB851");

        [ComImport, Guid("29840822-5B84-11D0-BD3B-00A0C911CE86"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
        private interface ICreateDevEnum
        {
            [PreserveSig]
            int CreateClassEnumerator([In] ref Guid type, out IEnumMoniker enumMoniker, int flags);
        }

        [ComImport, Guid("55272A00-42CB-11CE-8135-00AA004BB851"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
        private interface IPropertyBag
        {
            [PreserveSig]
            int Read([In, MarshalAs(UnmanagedType.LPWStr)] string propertyName, [In, Out, MarshalAs(UnmanagedType.Struct)] ref object pVar, [In] IntPtr pErrorLog);
            [PreserveSig]
            int Write([In, MarshalAs(UnmanagedType.LPWStr)] string propertyName, [In, MarshalAs(UnmanagedType.Struct)] ref object pVar);
        }

        [ComImport, Guid("56a86895-0ad4-11ce-b03a-0020af0ba770"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
        private interface IBaseFilter
        {
            [PreserveSig] int GetClassID(out Guid pClassID);
            [PreserveSig] int Stop();
            [PreserveSig] int Pause();
            [PreserveSig] int Run(long tStart);
            [PreserveSig] int GetState(int dwMilliSecsTimeout, out int filtState);
            [PreserveSig] int SetSyncSource(IntPtr pClock);
            [PreserveSig] int GetSyncSource(out IntPtr pClock);
            [PreserveSig] int EnumPins(out IEnumPins ppEnum);
            [PreserveSig] int FindPin([MarshalAs(UnmanagedType.LPWStr)] string id, out IPin ppPin);
            [PreserveSig] int QueryFilterInfo(IntPtr pInfo);
            [PreserveSig] int JoinFilterGraph(IntPtr pGraph, [MarshalAs(UnmanagedType.LPWStr)] string pName);
            [PreserveSig] int QueryVendorInfo([MarshalAs(UnmanagedType.LPWStr)] out string pVendorInfo);
        }

        [ComImport, Guid("56a86892-0ad4-11ce-b03a-0020af0ba770"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
        private interface IEnumPins
        {
            [PreserveSig] int Next(int cPins, [Out, MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 0)] IPin[] ppPins, IntPtr pcFetched);
            [PreserveSig] int Skip(int cPins);
            [PreserveSig] int Reset();
            [PreserveSig] int Clone(out IEnumPins ppEnum);
        }

        [ComImport, Guid("56a86891-0ad4-11ce-b03a-0020af0ba770"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
        private interface IPin
        {
            [PreserveSig] int Connect(IntPtr pReceivePin, IntPtr pmt);
            [PreserveSig] int ReceiveConnection(IntPtr pConnector, IntPtr pmt);
            [PreserveSig] int Disconnect();
            [PreserveSig] int ConnectedTo(out IntPtr ppPin);
            [PreserveSig] int ConnectionMediaType(IntPtr pmt);
            [PreserveSig] int QueryPinInfo(IntPtr pInfo);
            [PreserveSig] int QueryDirection(out int pPinDir);
            [PreserveSig] int QueryId([MarshalAs(UnmanagedType.LPWStr)] out string id);
            [PreserveSig] int QueryAccept(IntPtr pmt);
            [PreserveSig] int EnumMediaTypes(out IntPtr ppEnum);
            [PreserveSig] int QueryInternalConnections(IntPtr apPin, ref int nPin);
            [PreserveSig] int EndOfStream();
            [PreserveSig] int BeginFlush();
            [PreserveSig] int EndFlush();
            [PreserveSig] int NewSegment(long tStart, long tStop, double dRate);
        }

        [ComImport, Guid("C6E13340-30AC-11d0-A18C-00A0C9118956"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
        private interface IAMStreamConfig
        {
            [PreserveSig] int SetFormat(IntPtr pmt);
            [PreserveSig] int GetFormat(out IntPtr ppmt);
            [PreserveSig] int GetNumberOfCapabilities(out int piCount, out int piSize);
            [PreserveSig] int GetStreamCaps(int iIndex, out IntPtr ppmt, IntPtr pSCC);
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct AMMediaType
        {
            public Guid majorType;
            public Guid subType;
            public int fixedSizeSamples;
            public int temporalCompression;
            public int sampleSize;
            public Guid formatType;
            public IntPtr unkPtr;
            public int formatSize;
            public IntPtr formatPtr;
        }

        [DllImport("ole32.dll")]
        private static extern int CreateBindCtx(int reserved, out IBindCtx ppbc);

        public static void Append(StringBuilder sb)
        {
            AppendWindowsVersion(sb);
            AppendStandardFilters(sb);
            AppendDevicePinFormats(sb);
            AppendRegisteredFilters(sb);
        }

        private static void AppendWindowsVersion(StringBuilder sb)
        {
            try
            {
                using (RegistryKey key = Registry.LocalMachine.OpenSubKey(@"SOFTWARE\Microsoft\Windows NT\CurrentVersion"))
                {
                    if (key == null) return;
                    sb.AppendLine("Windows: " + key.GetValue("ProductName") + " | Edition=" + key.GetValue("EditionID")
                        + " | Version=" + (key.GetValue("DisplayVersion") ?? key.GetValue("ReleaseId"))
                        + " | Build=" + key.GetValue("CurrentBuild") + "." + key.GetValue("UBR"));
                }
            }
            catch (Exception ex)
            {
                sb.AppendLine("WindowsVersion error: " + ex.Message);
            }
        }

        private static void AppendStandardFilters(StringBuilder sb)
        {
            TryCreateFilter(sb, "MJPEG Decompressor", "301056D0-6DFF-11D2-9EEB-006008039E37");
            TryCreateFilter(sb, "AVI Decompressor", "CF49D4E0-1115-11CE-B03A-0020AF0BA770");
            TryCreateFilter(sb, "Color Space Converter", "1643E180-90F5-11CE-97D5-00AA0055595A");
            TryCreateFilter(sb, "Sample Grabber", "C1F400A0-3F08-11D3-9F0B-006008039E37");
            TryCreateFilter(sb, "Null Renderer", "C1F400A4-3F08-11D3-9F0B-006008039E37");
            TryCreateFilter(sb, "Filter Graph", "E436EBB3-524F-11CE-9F53-0020AF0BA770");
            TryCreateFilter(sb, "Capture Graph Builder2", "BF87B6E1-8C27-11D0-B3F0-00AA003761C5");
        }

        private static void TryCreateFilter(StringBuilder sb, string name, string clsid)
        {
            object instance = null;
            try
            {
                Type type = Type.GetTypeFromCLSID(new Guid(clsid));
                instance = Activator.CreateInstance(type);
                sb.AppendLine("Filter " + name + ": OK");
            }
            catch (Exception ex)
            {
                sb.AppendLine("Filter " + name + ": FAIL " + ex.Message);
            }
            finally
            {
                if (instance != null) Marshal.ReleaseComObject(instance);
            }
        }

        private static void AppendDevicePinFormats(StringBuilder sb)
        {
            try
            {
                ForEachMoniker(CLSID_VideoInputDeviceCategory, delegate(IMoniker moniker, string friendlyName)
                {
                    sb.AppendLine("Device pins of: " + friendlyName);
                    AppendPinFormats(sb, moniker);
                });
            }
            catch (Exception ex)
            {
                sb.AppendLine("DevicePinFormats error: " + ex.Message);
            }
        }

        private static void AppendPinFormats(StringBuilder sb, IMoniker moniker)
        {
            object filterObject = null;
            IEnumPins enumPins = null;
            try
            {
                IBindCtx bindCtx;
                CreateBindCtx(0, out bindCtx);
                Guid iid = IID_IBaseFilter;
                moniker.BindToObject(bindCtx, null, ref iid, out filterObject);
                Marshal.ReleaseComObject(bindCtx);
                IBaseFilter filter = (IBaseFilter)filterObject;
                int hr = filter.EnumPins(out enumPins);
                if (hr != 0 || enumPins == null)
                {
                    sb.AppendLine("  EnumPins hr=0x" + hr.ToString("X8"));
                    return;
                }
                IPin[] pins = new IPin[1];
                int pinIndex = 0;
                while (enumPins.Next(1, pins, IntPtr.Zero) == 0 && pins[0] != null)
                {
                    IPin pin = pins[0];
                    try
                    {
                        int direction;
                        pin.QueryDirection(out direction);
                        string id;
                        pin.QueryId(out id);
                        sb.AppendLine("  pin[" + pinIndex + "] " + id + " dir=" + (direction == 1 ? "OUT" : "IN"));
                        if (direction == 1)
                        {
                            AppendStreamCaps(sb, pin);
                        }
                    }
                    finally
                    {
                        Marshal.ReleaseComObject(pin);
                        pins[0] = null;
                    }
                    pinIndex++;
                }
            }
            catch (Exception ex)
            {
                sb.AppendLine("  PinFormats error: " + ex.Message);
            }
            finally
            {
                if (enumPins != null) Marshal.ReleaseComObject(enumPins);
                if (filterObject != null) Marshal.ReleaseComObject(filterObject);
            }
        }

        private static void AppendStreamCaps(StringBuilder sb, IPin pin)
        {
            IAMStreamConfig config = pin as IAMStreamConfig;
            if (config == null)
            {
                sb.AppendLine("      (no IAMStreamConfig)");
                return;
            }
            int count, size;
            int hr = config.GetNumberOfCapabilities(out count, out size);
            if (hr != 0)
            {
                sb.AppendLine("      GetNumberOfCapabilities hr=0x" + hr.ToString("X8"));
                return;
            }
            sb.AppendLine("      stream caps count=" + count);
            IntPtr scc = Marshal.AllocCoTaskMem(Math.Max(size, 128));
            try
            {
                for (int i = 0; i < count && i < 40; i++)
                {
                    IntPtr pmt;
                    hr = config.GetStreamCaps(i, out pmt, scc);
                    if (hr != 0 || pmt == IntPtr.Zero)
                    {
                        sb.AppendLine("      [" + i + "] GetStreamCaps hr=0x" + hr.ToString("X8"));
                        continue;
                    }
                    try
                    {
                        AMMediaType mt = (AMMediaType)Marshal.PtrToStructure(pmt, typeof(AMMediaType));
                        string dims = "";
                        if (mt.formatPtr != IntPtr.Zero && mt.formatSize >= 68)
                        {
                            int width = Marshal.ReadInt32(mt.formatPtr, 52);
                            int height = Marshal.ReadInt32(mt.formatPtr, 56);
                            short bits = Marshal.ReadInt16(mt.formatPtr, 62);
                            long avgTime = Marshal.ReadInt64(mt.formatPtr, 40);
                            dims = width + "x" + height + " " + bits + "bpp" + (avgTime > 0 ? " @" + (10000000 / avgTime) + "fps" : "");
                        }
                        sb.AppendLine("      [" + i + "] " + SubtypeName(mt.subType) + " " + dims + " sampleSize=" + mt.sampleSize);
                        if (mt.formatPtr != IntPtr.Zero) Marshal.FreeCoTaskMem(mt.formatPtr);
                        if (mt.unkPtr != IntPtr.Zero) Marshal.Release(mt.unkPtr);
                    }
                    finally
                    {
                        Marshal.FreeCoTaskMem(pmt);
                    }
                }
            }
            finally
            {
                Marshal.FreeCoTaskMem(scc);
            }
        }

        private static string SubtypeName(Guid subtype)
        {
            byte[] bytes = subtype.ToByteArray();
            // FOURCC subtypes: XXXXXXXX-0000-0010-8000-00AA00389B71
            if (bytes[4] == 0 && bytes[5] == 0 && bytes[6] == 0x10 && bytes[7] == 0 && bytes[8] == 0x80 && bytes[9] == 0
                && bytes[10] == 0 && bytes[11] == 0xAA && bytes[12] == 0 && bytes[13] == 0x38 && bytes[14] == 0x9B && bytes[15] == 0x71)
            {
                uint fourcc = BitConverter.ToUInt32(bytes, 0);
                switch (fourcc)
                {
                    case 0x00000000: return "RGB1";
                    case 0x00000001: return "RGB4";
                    case 0x00000002: return "RGB8";
                    case 0x00000003: return "RGB565";
                    case 0x00000004: return "RGB555";
                    case 0x00000005: return "RGB24";
                    case 0x00000006: return "RGB32";
                }
                char[] chars = new char[] { (char)bytes[0], (char)bytes[1], (char)bytes[2], (char)bytes[3] };
                return new string(chars);
            }
            if (subtype == new Guid("e436eb7d-524f-11ce-9f53-0020af0ba770")) return "RGB24";
            if (subtype == new Guid("e436eb7e-524f-11ce-9f53-0020af0ba770")) return "RGB32";
            return subtype.ToString();
        }

        private static void AppendRegisteredFilters(StringBuilder sb)
        {
            try
            {
                int count = 0;
                StringBuilder names = new StringBuilder();
                ForEachMoniker(CLSID_LegacyAmFilterCategory, delegate(IMoniker moniker, string friendlyName)
                {
                    count++;
                    names.Append(friendlyName).Append("; ");
                });
                sb.AppendLine("Registered DirectShow filters count=" + count);
                sb.AppendLine("  " + names);
            }
            catch (Exception ex)
            {
                sb.AppendLine("RegisteredFilters error: " + ex.Message);
            }
        }

        private static void ForEachMoniker(Guid category, Action<IMoniker, string> action)
        {
            object devEnumObject = null;
            IEnumMoniker enumMoniker = null;
            try
            {
                devEnumObject = Activator.CreateInstance(Type.GetTypeFromCLSID(CLSID_SystemDeviceEnum));
                ICreateDevEnum devEnum = (ICreateDevEnum)devEnumObject;
                int hr = devEnum.CreateClassEnumerator(ref category, out enumMoniker, 0);
                if (hr != 0 || enumMoniker == null)
                {
                    return;
                }
                IMoniker[] monikers = new IMoniker[1];
                IntPtr fetched = Marshal.AllocCoTaskMem(4);
                try
                {
                    while (enumMoniker.Next(1, monikers, fetched) == 0 && monikers[0] != null)
                    {
                        IMoniker moniker = monikers[0];
                        try
                        {
                            action(moniker, ReadFriendlyName(moniker));
                        }
                        finally
                        {
                            Marshal.ReleaseComObject(moniker);
                            monikers[0] = null;
                        }
                    }
                }
                finally
                {
                    Marshal.FreeCoTaskMem(fetched);
                }
            }
            finally
            {
                if (enumMoniker != null) Marshal.ReleaseComObject(enumMoniker);
                if (devEnumObject != null) Marshal.ReleaseComObject(devEnumObject);
            }
        }

        private static string ReadFriendlyName(IMoniker moniker)
        {
            object bagObject = null;
            try
            {
                Guid iid = IID_IPropertyBag;
                moniker.BindToStorage(null, null, ref iid, out bagObject);
                IPropertyBag bag = (IPropertyBag)bagObject;
                object value = null;
                bag.Read("FriendlyName", ref value, IntPtr.Zero);
                return Convert.ToString(value);
            }
            catch (Exception ex)
            {
                return "(name error: " + ex.Message + ")";
            }
            finally
            {
                if (bagObject != null) Marshal.ReleaseComObject(bagObject);
            }
        }
    }
}
