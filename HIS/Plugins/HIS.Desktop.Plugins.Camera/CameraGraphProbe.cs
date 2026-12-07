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
using System;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.ComTypes;
using System.Text;

namespace HIS.Desktop.Plugins.Camera
{
    /// <summary>
    /// Dựng lại đồ thị DirectShow giống AForge.VideoCaptureDevice (source → SampleGrabber RGB24 → renderer)
    /// bằng COM riêng để ghi HRESULT từng bước (AddFilter, SetFormat, RenderStream, Run, có sample hay không),
    /// chạy vài kịch bản định dạng khác nhau. Chỉ ghi log chẩn đoán.
    /// </summary>
    public class CameraGraphProbe
    {
        private static readonly Guid CLSID_FilterGraph = new Guid("E436EBB3-524F-11CE-9F53-0020AF0BA770");
        private static readonly Guid CLSID_CaptureGraphBuilder2 = new Guid("BF87B6E1-8C27-11D0-B3F0-00AA003761C5");
        private static readonly Guid CLSID_SampleGrabber = new Guid("C1F400A0-3F08-11D3-9F0B-006008039E37");
        private static readonly Guid CLSID_SystemDeviceEnum = new Guid("62BE5D10-60EB-11d0-BD3B-00A0C911CE86");
        private static readonly Guid CLSID_VideoInputDeviceCategory = new Guid("860BB310-5D01-11d0-BD3B-00A0C911CE86");
        private static readonly Guid IID_IBaseFilter = new Guid("56a86895-0ad4-11ce-b03a-0020af0ba770");
        private static readonly Guid MEDIATYPE_Video = new Guid("73646976-0000-0010-8000-00AA00389B71");
        private static readonly Guid MEDIASUBTYPE_RGB24 = new Guid("e436eb7d-524f-11ce-9f53-0020af0ba770");
        private static readonly Guid PIN_CATEGORY_CAPTURE = new Guid("fb6c4281-0353-11d1-905f-0000c0cc16ba");

        [ComImport, Guid("29840822-5B84-11D0-BD3B-00A0C911CE86"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
        private interface ICreateDevEnum
        {
            [PreserveSig]
            int CreateClassEnumerator([In] ref Guid type, out IEnumMoniker enumMoniker, int flags);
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
            [PreserveSig] int EnumPins(out IntPtr ppEnum);
            [PreserveSig] int FindPin([MarshalAs(UnmanagedType.LPWStr)] string id, out IPin ppPin);
            [PreserveSig] int QueryFilterInfo(IntPtr pInfo);
            [PreserveSig] int JoinFilterGraph(IntPtr pGraph, [MarshalAs(UnmanagedType.LPWStr)] string pName);
            [PreserveSig] int QueryVendorInfo([MarshalAs(UnmanagedType.LPWStr)] out string pVendorInfo);
        }

        [ComImport, Guid("56a86893-0ad4-11ce-b03a-0020af0ba770"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
        private interface IEnumFilters
        {
            [PreserveSig] int Next(int cFilters, [Out, MarshalAs(UnmanagedType.LPArray, SizeParamIndex = 0)] IBaseFilter[] ppFilter, IntPtr pcFetched);
            [PreserveSig] int Skip(int cFilters);
            [PreserveSig] int Reset();
            [PreserveSig] int Clone(out IEnumFilters ppEnum);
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

        [ComImport, Guid("56a868a9-0ad4-11ce-b03a-0020af0ba770"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
        private interface IGraphBuilder
        {
            // IFilterGraph
            [PreserveSig] int AddFilter(IBaseFilter pFilter, [MarshalAs(UnmanagedType.LPWStr)] string pName);
            [PreserveSig] int RemoveFilter(IBaseFilter pFilter);
            [PreserveSig] int EnumFilters(out IEnumFilters ppEnum);
            [PreserveSig] int FindFilterByName([MarshalAs(UnmanagedType.LPWStr)] string pName, out IBaseFilter ppFilter);
            [PreserveSig] int ConnectDirect(IPin ppinOut, IPin ppinIn, IntPtr pmt);
            [PreserveSig] int Reconnect(IPin ppin);
            [PreserveSig] int Disconnect(IPin ppin);
            [PreserveSig] int SetDefaultSyncSource();
            // IGraphBuilder
            [PreserveSig] int Connect(IPin ppinOut, IPin ppinIn);
            [PreserveSig] int Render(IPin ppinOut);
            [PreserveSig] int RenderFile([MarshalAs(UnmanagedType.LPWStr)] string lpcwstrFile, [MarshalAs(UnmanagedType.LPWStr)] string lpcwstrPlayList);
            [PreserveSig] int AddSourceFilter([MarshalAs(UnmanagedType.LPWStr)] string lpcwstrFileName, [MarshalAs(UnmanagedType.LPWStr)] string lpcwstrFilterName, out IBaseFilter ppFilter);
            [PreserveSig] int SetLogFile(IntPtr hFile);
            [PreserveSig] int Abort();
            [PreserveSig] int ShouldOperationContinue();
        }

        [ComImport, Guid("93E5A4E0-2D50-11d2-ABFA-00A0C9C6E38D"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
        private interface ICaptureGraphBuilder2
        {
            [PreserveSig] int SetFiltergraph(IGraphBuilder pfg);
            [PreserveSig] int GetFiltergraph(out IGraphBuilder ppfg);
            [PreserveSig] int SetOutputFileName(IntPtr pType, [MarshalAs(UnmanagedType.LPWStr)] string lpstrFile, out IBaseFilter ppf, out IntPtr ppSink);
            [PreserveSig] int FindInterface(IntPtr pCategory, IntPtr pType, IBaseFilter pf, ref Guid riid, out IntPtr ppint);
            [PreserveSig] int RenderStream(IntPtr pCategory, IntPtr pType, [MarshalAs(UnmanagedType.IUnknown)] object pSource, IBaseFilter pfCompressor, IBaseFilter pfRenderer);
            [PreserveSig] int ControlStream(IntPtr pCategory, IntPtr pType, IBaseFilter pFilter, IntPtr pstart, IntPtr pstop, short wStartCookie, short wStopCookie);
            [PreserveSig] int AllocCapFile([MarshalAs(UnmanagedType.LPWStr)] string lpstr, long dwlSize);
            [PreserveSig] int CopyCaptureFile([MarshalAs(UnmanagedType.LPWStr)] string lpwstrOld, [MarshalAs(UnmanagedType.LPWStr)] string lpwstrNew, int fAllowEscAbort, IntPtr pCallback);
            [PreserveSig] int FindPin([MarshalAs(UnmanagedType.IUnknown)] object pSource, int pindir, IntPtr pCategory, IntPtr pType, [MarshalAs(UnmanagedType.Bool)] bool fUnconnected, int num, out IPin ppPin);
        }

        [ComImport, Guid("6B652FFF-11FE-4fce-92AD-0266B5D7C78F"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
        private interface ISampleGrabber
        {
            [PreserveSig] int SetOneShot([MarshalAs(UnmanagedType.Bool)] bool oneShot);
            [PreserveSig] int SetMediaType(ref AMMediaType pmt);
            [PreserveSig] int GetConnectedMediaType(ref AMMediaType pmt);
            [PreserveSig] int SetBufferSamples([MarshalAs(UnmanagedType.Bool)] bool bufferThem);
            [PreserveSig] int GetCurrentBuffer(ref int pBufferSize, IntPtr pBuffer);
            [PreserveSig] int GetCurrentSample(out IntPtr ppSample);
            [PreserveSig] int SetCallback([MarshalAs(UnmanagedType.Interface)] object pCallback, int whichMethodToCallback);
        }

        [ComImport, Guid("56a868b1-0ad4-11ce-b03a-0020af0ba770"), InterfaceType(ComInterfaceType.InterfaceIsDual)]
        private interface IMediaControl
        {
            [PreserveSig] int Run();
            [PreserveSig] int Pause();
            [PreserveSig] int Stop();
            [PreserveSig] int GetState(int msTimeout, out int pfs);
            [PreserveSig] int RenderFile([MarshalAs(UnmanagedType.BStr)] string strFilename);
            [PreserveSig] int AddSourceFilter([MarshalAs(UnmanagedType.BStr)] string strFilename, [MarshalAs(UnmanagedType.IDispatch)] out object ppUnk);
            [PreserveSig] int get_FilterCollection([MarshalAs(UnmanagedType.IDispatch)] out object ppUnk);
            [PreserveSig] int get_RegFilterCollection([MarshalAs(UnmanagedType.IDispatch)] out object ppUnk);
            [PreserveSig] int StopWhenReady();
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
            try
            {
                IMoniker moniker = FindFirstVideoMoniker();
                if (moniker == null)
                {
                    sb.AppendLine("GraphProbe: no video input moniker");
                    return;
                }
                try
                {
                    RunScenario(sb, moniker, "A default (RGB24 grabber, no SetFormat)", null, 0, 0, true);
                    RunScenario(sb, moniker, "B SetFormat YUY2 640x480 + RGB24 grabber", "YUY2", 640, 480, true);
                    RunScenario(sb, moniker, "C SetFormat MJPG 640x480 + RGB24 grabber", "MJPG", 640, 480, true);
                    RunScenario(sb, moniker, "D SetFormat YUY2 640x480 + grabber any type", "YUY2", 640, 480, false);
                    RunScenario(sb, moniker, "E SetFormat YUY2 1280x720 + RGB24 grabber", "YUY2", 1280, 720, true);
                }
                finally
                {
                    Marshal.ReleaseComObject(moniker);
                }
            }
            catch (Exception ex)
            {
                sb.AppendLine("GraphProbe error: " + ex);
            }
        }

        private static void RunScenario(StringBuilder sb, IMoniker moniker, string label, string fourcc, int width, int height, bool restrictRgb24)
        {
            object graphObject = null, builderObject = null, grabberObject = null, sourceObject = null;
            IntPtr pCategory = IntPtr.Zero, pType = IntPtr.Zero;
            IPin capturePin = null;
            IMediaControl control = null;
            StringBuilder line = new StringBuilder();
            line.Append("Graph ").Append(label).Append(": ");
            try
            {
                graphObject = Activator.CreateInstance(Type.GetTypeFromCLSID(CLSID_FilterGraph));
                IGraphBuilder graph = (IGraphBuilder)graphObject;
                builderObject = Activator.CreateInstance(Type.GetTypeFromCLSID(CLSID_CaptureGraphBuilder2));
                ICaptureGraphBuilder2 builder = (ICaptureGraphBuilder2)builderObject;
                int hr = builder.SetFiltergraph(graph);
                line.Append("SetFiltergraph=").Append(Hex(hr));

                IBindCtx bindCtx;
                CreateBindCtx(0, out bindCtx);
                Guid iid = IID_IBaseFilter;
                moniker.BindToObject(bindCtx, null, ref iid, out sourceObject);
                Marshal.ReleaseComObject(bindCtx);
                IBaseFilter source = (IBaseFilter)sourceObject;
                hr = graph.AddFilter(source, "source");
                line.Append(" AddSource=").Append(Hex(hr));

                grabberObject = Activator.CreateInstance(Type.GetTypeFromCLSID(CLSID_SampleGrabber));
                ISampleGrabber grabber = (ISampleGrabber)grabberObject;
                IBaseFilter grabberFilter = (IBaseFilter)grabberObject;
                hr = graph.AddFilter(grabberFilter, "grabber");
                line.Append(" AddGrabber=").Append(Hex(hr));
                if (restrictRgb24)
                {
                    AMMediaType want = new AMMediaType();
                    want.majorType = MEDIATYPE_Video;
                    want.subType = MEDIASUBTYPE_RGB24;
                    hr = grabber.SetMediaType(ref want);
                    line.Append(" SetMediaType=").Append(Hex(hr));
                }
                grabber.SetBufferSamples(true);
                grabber.SetOneShot(false);

                pCategory = Marshal.AllocHGlobal(16);
                Marshal.StructureToPtr(PIN_CATEGORY_CAPTURE, pCategory, false);
                pType = Marshal.AllocHGlobal(16);
                Marshal.StructureToPtr(MEDIATYPE_Video, pType, false);

                if (fourcc != null)
                {
                    hr = builder.FindPin(sourceObject, 1, pCategory, pType, false, 0, out capturePin);
                    line.Append(" FindPin=").Append(Hex(hr));
                    if (hr == 0 && capturePin != null)
                    {
                        line.Append(" SetFormat=").Append(SetFormat(capturePin, fourcc, width, height));
                    }
                }

                hr = builder.RenderStream(pCategory, pType, sourceObject, null, grabberFilter);
                line.Append(" RenderStream=").Append(Hex(hr));

                AMMediaType connected = new AMMediaType();
                int hrMt = grabber.GetConnectedMediaType(ref connected);
                if (hrMt == 0)
                {
                    string dims = "";
                    if (connected.formatPtr != IntPtr.Zero && connected.formatSize >= 68)
                    {
                        dims = Marshal.ReadInt32(connected.formatPtr, 52) + "x" + Marshal.ReadInt32(connected.formatPtr, 56);
                        Marshal.FreeCoTaskMem(connected.formatPtr);
                    }
                    if (connected.unkPtr != IntPtr.Zero) Marshal.Release(connected.unkPtr);
                    line.Append(" grabberType=").Append(SubtypeName(connected.subType)).Append(" ").Append(dims);
                }
                else
                {
                    line.Append(" grabberType=none(").Append(Hex(hrMt)).Append(")");
                }
                line.Append(" chain=[").Append(ListFilters(graph)).Append("]");

                if (hr == 0 || hr == 1)
                {
                    control = (IMediaControl)graphObject;
                    hr = control.Run();
                    line.Append(" Run=").Append(Hex(hr));
                    int state;
                    int hrState = control.GetState(2000, out state);
                    line.Append(" State=").Append(state).Append("(").Append(Hex(hrState)).Append(")");
                    int size = 0;
                    int hrBuf = unchecked((int)0x80040227);
                    System.Diagnostics.Stopwatch watch = System.Diagnostics.Stopwatch.StartNew();
                    while (watch.ElapsedMilliseconds < 3000)
                    {
                        size = 0;
                        hrBuf = grabber.GetCurrentBuffer(ref size, IntPtr.Zero);
                        if (hrBuf == 0 && size > 0) break;
                        System.Threading.Thread.Sleep(100);
                    }
                    line.Append(" sample=").Append(hrBuf == 0 && size > 0 ? "YES " + size + "B after " + watch.ElapsedMilliseconds + "ms" : "NO (" + Hex(hrBuf) + ")");
                    control.Stop();
                }
            }
            catch (Exception ex)
            {
                line.Append(" EXCEPTION ").Append(ex.Message);
            }
            finally
            {
                try { if (control != null) control.Stop(); } catch { }
                if (capturePin != null) Marshal.ReleaseComObject(capturePin);
                if (pCategory != IntPtr.Zero) Marshal.FreeHGlobal(pCategory);
                if (pType != IntPtr.Zero) Marshal.FreeHGlobal(pType);
                if (grabberObject != null) Marshal.ReleaseComObject(grabberObject);
                if (sourceObject != null) Marshal.ReleaseComObject(sourceObject);
                if (builderObject != null) Marshal.ReleaseComObject(builderObject);
                if (graphObject != null) Marshal.ReleaseComObject(graphObject);
            }
            sb.AppendLine(line.ToString());
        }

        private static string SetFormat(IPin pin, string fourcc, int width, int height)
        {
            IAMStreamConfig config = pin as IAMStreamConfig;
            if (config == null) return "noIAMStreamConfig";
            int count, size;
            int hr = config.GetNumberOfCapabilities(out count, out size);
            if (hr != 0) return "caps " + Hex(hr);
            IntPtr scc = Marshal.AllocCoTaskMem(Math.Max(size, 128));
            try
            {
                for (int i = 0; i < count; i++)
                {
                    IntPtr pmt;
                    if (config.GetStreamCaps(i, out pmt, scc) != 0 || pmt == IntPtr.Zero) continue;
                    AMMediaType mt = (AMMediaType)Marshal.PtrToStructure(pmt, typeof(AMMediaType));
                    bool match = false;
                    if (mt.formatPtr != IntPtr.Zero && mt.formatSize >= 68)
                    {
                        match = SubtypeName(mt.subType) == fourcc
                            && Marshal.ReadInt32(mt.formatPtr, 52) == width
                            && Marshal.ReadInt32(mt.formatPtr, 56) == height;
                    }
                    string result = null;
                    if (match)
                    {
                        hr = config.SetFormat(pmt);
                        result = "[" + i + "] " + Hex(hr);
                    }
                    if (mt.formatPtr != IntPtr.Zero) Marshal.FreeCoTaskMem(mt.formatPtr);
                    if (mt.unkPtr != IntPtr.Zero) Marshal.Release(mt.unkPtr);
                    Marshal.FreeCoTaskMem(pmt);
                    if (result != null) return result;
                }
                return "noMatch";
            }
            finally
            {
                Marshal.FreeCoTaskMem(scc);
            }
        }

        private static string ListFilters(IGraphBuilder graph)
        {
            StringBuilder names = new StringBuilder();
            IEnumFilters enumFilters = null;
            try
            {
                if (graph.EnumFilters(out enumFilters) != 0 || enumFilters == null) return "?";
                IBaseFilter[] filters = new IBaseFilter[1];
                IntPtr info = Marshal.AllocHGlobal(272);
                try
                {
                    while (enumFilters.Next(1, filters, IntPtr.Zero) == 0 && filters[0] != null)
                    {
                        if (filters[0].QueryFilterInfo(info) == 0)
                        {
                            names.Append(Marshal.PtrToStringUni(info)).Append(" > ");
                            IntPtr pGraph = Marshal.ReadIntPtr(info, 256);
                            if (pGraph != IntPtr.Zero) Marshal.Release(pGraph);
                        }
                        Marshal.ReleaseComObject(filters[0]);
                        filters[0] = null;
                    }
                }
                finally
                {
                    Marshal.FreeHGlobal(info);
                }
            }
            catch (Exception ex)
            {
                names.Append("err ").Append(ex.Message);
            }
            finally
            {
                if (enumFilters != null) Marshal.ReleaseComObject(enumFilters);
            }
            return names.ToString();
        }

        private static IMoniker FindFirstVideoMoniker()
        {
            object devEnumObject = null;
            IEnumMoniker enumMoniker = null;
            try
            {
                devEnumObject = Activator.CreateInstance(Type.GetTypeFromCLSID(CLSID_SystemDeviceEnum));
                Guid category = CLSID_VideoInputDeviceCategory;
                int hr = ((ICreateDevEnum)devEnumObject).CreateClassEnumerator(ref category, out enumMoniker, 0);
                if (hr != 0 || enumMoniker == null) return null;
                IMoniker[] monikers = new IMoniker[1];
                IntPtr fetched = Marshal.AllocCoTaskMem(4);
                try
                {
                    if (enumMoniker.Next(1, monikers, fetched) == 0) return monikers[0];
                    return null;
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

        private static string SubtypeName(Guid subtype)
        {
            byte[] bytes = subtype.ToByteArray();
            if (bytes[4] == 0 && bytes[5] == 0 && bytes[6] == 0x10 && bytes[7] == 0 && bytes[8] == 0x80 && bytes[9] == 0
                && bytes[10] == 0 && bytes[11] == 0xAA && bytes[12] == 0 && bytes[13] == 0x38 && bytes[14] == 0x9B && bytes[15] == 0x71)
            {
                uint fourcc = BitConverter.ToUInt32(bytes, 0);
                if (fourcc < 0x100) return "RGBidx" + fourcc;
                return new string(new char[] { (char)bytes[0], (char)bytes[1], (char)bytes[2], (char)bytes[3] });
            }
            if (subtype == MEDIASUBTYPE_RGB24) return "RGB24";
            if (subtype == new Guid("e436eb7e-524f-11ce-9f53-0020af0ba770")) return "RGB32";
            return subtype.ToString();
        }

        private static string Hex(int hr)
        {
            return "0x" + hr.ToString("X8");
        }
    }
}
