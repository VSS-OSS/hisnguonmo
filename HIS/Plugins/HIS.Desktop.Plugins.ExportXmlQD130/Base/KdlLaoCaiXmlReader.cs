/* IVT
 * @Project : hisnguonmo
 * Copyright (C) 2026 INVENTEC
 *
 * This program is free software: you can redistribute it and/or modify
 * it under the terms of the GNU General Public License as published by
 * the Free Software Foundation, either version 3 of the License, or
 * (at your option) any later version.
 */
using Inventec.Common.Logging;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Xml.Linq;

namespace HIS.Desktop.Plugins.ExportXmlQD130.Base
{
    /// <summary>Cac ban ghi cua 1 data-type lay duoc tu 1 ho so.</summary>
    public class KdlLaoCaiTable
    {
        public string DataType { get; set; }
        public List<KdlLaoCaiRecord> Records { get; set; }
    }

    /// <summary>
    /// Viec TN-217: doi tep XML 130 do thu vien His.Bhyt.ExportXml.XML130 sinh (cung tep gui cong BHYT)
    /// thanh ban ghi Kho du lieu dung chung tinh Lao Cai. Ten the trong tep trung ten truong dac ta
    /// (da so tung the - 02_doi_chieu_15_bang_XML_voi_DLL.csv) nen lay theo ten; thu tu va truong thua
    /// (XML13 thua 5 the) do KdlLaoCaiWorker xep lai theo KdlLaoCaiSpec.
    ///
    /// Khoa IdBanGhi theo mau Postman v2.1 (&lt;Ma CSKCB&gt;_...):
    ///   MA_LK          : Check-in, XML1, XML6, XML10, XML11, XML13, XML14
    ///   MA_LK_STT      : XML2, XML3, XML4, XML5, XML15
    ///   MA_LK[_thu tu] : XML7 (1 tre: MA_LK; sinh nhieu: MA_LK_1, MA_LK_2...)
    ///   MA_LK_SO       : XML9
    ///   SO_BIEN_BAN    : XML12
    /// XML8 gui rieng (KdlLaoCaiWorker.PushAsync) nen bo qua o day.
    /// </summary>
    public static class KdlLaoCaiXmlReader
    {
        private enum KeyKind { MaLk, MaLkStt, MaLkThuTu, MaLkSo, SoBienBan }

        private class TableMap
        {
            public string DataType;
            public KeyKind Kind;
            public TableMap(string dataType, KeyKind kind) { this.DataType = dataType; this.Kind = kind; }
        }

        public const string DATA_TYPE_CHECKIN = "YT_kcb_checkin";

        private static readonly Dictionary<string, TableMap> MAP = new Dictionary<string, TableMap>(StringComparer.OrdinalIgnoreCase)
        {
            { "XML1", new TableMap("YT_kcb_tonghop", KeyKind.MaLk) },
            { "XML2", new TableMap("YT_kcb_thuoc", KeyKind.MaLkStt) },
            { "XML3", new TableMap("YT_kcb_dvkt_vtyt", KeyKind.MaLkStt) },
            { "XML4", new TableMap("YT_kcb_canlamsang", KeyKind.MaLkStt) },
            { "XML5", new TableMap("YT_kcb_dienbien", KeyKind.MaLkStt) },
            { "XML6", new TableMap("YT_kcb_hiv", KeyKind.MaLk) },
            { "XML7", new TableMap("YT_kcb_giayravien", KeyKind.MaLkThuTu) },
            { "XML9", new TableMap("YT_kcb_chungsinh", KeyKind.MaLkSo) },
            { "XML10", new TableMap("YT_kcb_nghiduongthai", KeyKind.MaLk) },
            { "XML11", new TableMap("YT_kcb_nghiviec_bhxh", KeyKind.MaLk) },
            { "XML12", new TableMap("YT_kcb_giamdinhyk", KeyKind.SoBienBan) },
            { "XML13", new TableMap("YT_kcb_chuyentuyen", KeyKind.MaLk) },
            { "XML14", new TableMap("YT_kcb_henkhamlai", KeyKind.MaLk) },
            { "XML15", new TableMap("YT_kcb_lao", KeyKind.MaLkStt) },
        };

        /// <summary>Thu tu gui cac data-type cua 1 ho so (Check-in truoc, roi XML1..XML15).</summary>
        public static readonly string[] SEND_ORDER = new string[]
        {
            DATA_TYPE_CHECKIN, "YT_kcb_tonghop", "YT_kcb_thuoc", "YT_kcb_dvkt_vtyt", "YT_kcb_canlamsang",
            "YT_kcb_dienbien", "YT_kcb_hiv", "YT_kcb_giayravien", KdlLaoCaiWorker.DATA_TYPE, "YT_kcb_chungsinh",
            "YT_kcb_nghiduongthai", "YT_kcb_nghiviec_bhxh", "YT_kcb_giamdinhyk", "YT_kcb_chuyentuyen",
            "YT_kcb_henkhamlai", "YT_kcb_lao"
        };

        /// <summary>
        /// Doc tep giam dinh (GIAMDINHHS/.../FILEHOSO: LOAIHOSO + NOIDUNGFILE base64) do
        /// CreateXmlProcessor.Run*/RunXml12 tra ve. Tra cac bang co ban ghi (bo XML8).
        /// </summary>
        public static List<KdlLaoCaiTable> ReadGiamDinh(byte[] giamDinhXml, string maCoSo, string maDieuTri)
        {
            List<KdlLaoCaiTable> result = new List<KdlLaoCaiTable>();
            if (giamDinhXml == null || giamDinhXml.Length == 0) return result;

            XDocument doc = ParseXml(Encoding.UTF8.GetString(giamDinhXml));
            foreach (XElement file in doc.Descendants().Where(o => o.Name.LocalName == "FILEHOSO"))
            {
                string loai = ChildValue(file, "LOAIHOSO");
                string noiDung = ChildValue(file, "NOIDUNGFILE");
                TableMap map;
                if (string.IsNullOrWhiteSpace(loai) || !MAP.TryGetValue(loai.Trim(), out map)) continue;
                if (string.IsNullOrWhiteSpace(noiDung)) continue;

                string xml;
                try
                {
                    xml = Encoding.UTF8.GetString(Convert.FromBase64String(noiDung.Trim()));
                }
                catch (FormatException)
                {
                    //Phong khi thu vien doi sang luu noi dung chua ma hoa
                    xml = noiDung;
                }

                string keyField = map.Kind == KeyKind.SoBienBan ? "SO_BIEN_BAN" : "MA_LK";
                List<Dictionary<string, string>> rows = ReadRows(ParseXml(xml), keyField);
                KdlLaoCaiTable table = BuildTable(map, rows, maCoSo, maDieuTri);
                if (table != null) result.Add(table);
            }
            return result;
        }

        /// <summary>Doc tep Check-in QD 130 (DSACH_TRANG_THAI_KCB) do RunQd130CheckInPlus tra ve.</summary>
        public static KdlLaoCaiTable ReadCheckIn(byte[] checkInXml, string maCoSo, string maDieuTri)
        {
            if (checkInXml == null || checkInXml.Length == 0) return null;
            List<Dictionary<string, string>> rows = ReadRows(ParseXml(Encoding.UTF8.GetString(checkInXml)), "MA_LK");
            return BuildTable(new TableMap(DATA_TYPE_CHECKIN, KeyKind.MaLk), rows, maCoSo, maDieuTri);
        }

        private static KdlLaoCaiTable BuildTable(TableMap map, List<Dictionary<string, string>> rows, string maCoSo, string maDieuTri)
        {
            if (rows == null || rows.Count == 0) return null;

            //Dong trung y het (XML15 thu vien lap 1 dong 2 lan) -> bo
            rows = DistinctRows(rows);

            //Bang theo STT: STT trung/thieu (XML15 thu vien gan STT = "15" co dinh) -> danh lai tu 1
            if (map.Kind == KeyKind.MaLkStt)
            {
                List<string> stts = rows.Select(o => Value(o, "STT")).ToList();
                if (stts.Any(string.IsNullOrWhiteSpace) || stts.Distinct().Count() != stts.Count)
                {
                    for (int i = 0; i < rows.Count; i++) rows[i]["STT"] = (i + 1).ToString();
                }
            }

            KdlLaoCaiTable table = new KdlLaoCaiTable { DataType = map.DataType, Records = new List<KdlLaoCaiRecord>() };
            HashSet<string> usedIds = new HashSet<string>(StringComparer.Ordinal);
            for (int i = 0; i < rows.Count; i++)
            {
                Dictionary<string, string> row = rows[i];
                string maLk = Value(row, "MA_LK");
                if (string.IsNullOrWhiteSpace(maLk)) maLk = maDieuTri ?? "";

                string id;
                switch (map.Kind)
                {
                    case KeyKind.MaLkStt:
                        id = maCoSo + "_" + maLk + "_" + Value(row, "STT");
                        break;
                    case KeyKind.MaLkThuTu:
                        id = rows.Count == 1 ? maCoSo + "_" + maLk : maCoSo + "_" + maLk + "_" + (i + 1);
                        break;
                    case KeyKind.MaLkSo:
                        string so = Value(row, "SO");
                        id = maCoSo + "_" + maLk + (string.IsNullOrWhiteSpace(so) ? "_" + (i + 1) : "_" + so.Trim());
                        break;
                    case KeyKind.SoBienBan:
                        string soBienBan = Value(row, "SO_BIEN_BAN");
                        id = maCoSo + "_" + (string.IsNullOrWhiteSpace(soBienBan) ? maLk : soBienBan.Trim());
                        break;
                    default:
                        id = maCoSo + "_" + maLk;
                        break;
                }

                //Kho tu choi ca lo neu 2 ban ghi NEW trung IdBanGhi -> them hau to thu tu
                if (!usedIds.Add(id))
                {
                    int n = 2;
                    while (!usedIds.Add(id + "_" + n)) n++;
                    LogSystem.Warn("KdlLaoCai - Trung IdBanGhi " + id + " (" + map.DataType + ", ho so " + maDieuTri + "), doi thanh " + id + "_" + n);
                    id = id + "_" + n;
                }

                KdlLaoCaiRecord rec = new KdlLaoCaiRecord();
                rec.IdBanGhi = id;
                foreach (KeyValuePair<string, string> kv in row) rec.Values[kv.Key] = kv.Value;
                table.Records.Add(rec);
            }
            return table;
        }

        /// <summary>
        /// Ban ghi = phan tu co the khoa (MA_LK / SO_BIEN_BAN) va moi the con deu la la (khong long nhau).
        /// Ap dung chung cho moi bang: XML1 (TONG_HOP la goc), XML2 (DSACH_CHI_TIET_THUOC/CHI_TIET_THUOC)...
        /// </summary>
        private static List<Dictionary<string, string>> ReadRows(XDocument doc, string keyField)
        {
            List<Dictionary<string, string>> rows = new List<Dictionary<string, string>>();
            foreach (XElement e in doc.Descendants())
            {
                if (!e.HasElements) continue;
                if (e.Elements().Any(c => c.HasElements)) continue;
                if (!e.Elements().Any(c => c.Name.LocalName == keyField)) continue;

                Dictionary<string, string> row = new Dictionary<string, string>(StringComparer.Ordinal);
                foreach (XElement c in e.Elements())
                {
                    string name = c.Name.LocalName;
                    if (!row.ContainsKey(name)) row[name] = c.Value;
                }
                rows.Add(row);
            }
            return rows;
        }

        private static List<Dictionary<string, string>> DistinctRows(List<Dictionary<string, string>> rows)
        {
            List<Dictionary<string, string>> result = new List<Dictionary<string, string>>();
            HashSet<string> seen = new HashSet<string>(StringComparer.Ordinal);
            foreach (Dictionary<string, string> row in rows)
            {
                string sig = string.Join("\u0001", row.OrderBy(o => o.Key, StringComparer.Ordinal).Select(o => o.Key + "\u0002" + o.Value));
                if (seen.Add(sig)) result.Add(row);
            }
            return result;
        }

        private static XDocument ParseXml(string xml)
        {
            //Tep co the mo dau bang BOM (U+FEFF) - XDocument.Parse khong nhan
            xml = (xml ?? "").TrimStart('﻿', ' ', '\r', '\n', '\t');
            return XDocument.Parse(xml);
        }

        private static string ChildValue(XElement e, string name)
        {
            XElement c = e.Elements().FirstOrDefault(o => o.Name.LocalName == name);
            return c != null ? c.Value : null;
        }

        private static string Value(Dictionary<string, string> row, string field)
        {
            string v;
            return row.TryGetValue(field, out v) ? v : null;
        }
    }
}
