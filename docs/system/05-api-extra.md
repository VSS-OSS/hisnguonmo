# Danh mục API bổ sung — URI ngoài kho dùng chung

> Phạm vi: 2884 URI `api/<controller>/<hành động>` client gọi nhưng không có trong chín kho định tuyến URI dùng chung · Nguồn chính: 449 lớp kho URI riêng của module (`*RequestUriStore.cs` ngoài `HIS/HIS.Desktop.ApiConsumer/`), chuỗi URI viết thẳng tại chỗ gọi · Mức xác minh: Một phần (bảng sinh tự động từ nguồn; kênh và lời gọi chỉ lấy được ở những chỗ gọi khớp mẫu; phần ngoại suy gắn `[Suy luận]`)

Số liệu là ảnh chụp ngày 28/10/2026. Bảng chi tiết nằm ở năm phụ lục; file này giải thích cách đọc, cách sinh lại và những gì rút ra được.

## 1. Mục đích và phạm vi

[05-api-catalog-his.md](05-api-catalog-his.md) và [05-api-catalog-others.md](05-api-catalog-others.md) chỉ phủ khoảng 630 URI trong kho dùng chung. Phần lớn URI client gọi nằm ngoài đó. File này cùng năm phụ lục liệt kê toàn bộ phần ngoài, để nhóm viết lại biết đủ các endpoint phải hỗ trợ.

| Phụ lục | Khoảng URI | Số URI |
|---|---|---|
| [05-api-extra-his-1.md](05-api-extra-his-1.md) — HIS phần 1/4 | `api/HisAccidentBodyPart/Changelock` … `api/HisEquipmentSet/Update` | 572 |
| [05-api-extra-his-2.md](05-api-extra-his-2.md) — HIS phần 2/4 | `api/HisEquipmentSetMaty/Get` … `api/HisMediRecord/UnStore` | 576 |
| [05-api-extra-his-3.md](05-api-extra-his-3.md) — HIS phần 3/4 | `api/HisMediRecordBorrow/Create` … `api/HisServiceHein/Update` | 573 |
| [05-api-extra-his-4.md](05-api-extra-his-4.md) — HIS phần 4/4 | `api/HisServiceMachine/CopyByMachine` … `api/HisWorkPlace/Update` | 560 |
| [05-api-extra-others.md](05-api-extra-others.md) — controller khác | `api/Account/Login` … `api/VvaVoiceCommand/Update` | 603 |
| **Tổng** | | **2884** |

Không thuộc phạm vi:

- Dữ liệu vào/ra và ý nghĩa nghiệp vụ của từng URI.
- URI có trong kho dùng chung (xem hai file danh mục ở trên).
- URI dựng bằng cách ghép chuỗi lúc chạy, hoặc URI viết thẳng mà chuỗi nằm ở dòng khác với tên lời gọi. Mẫu tìm kiếm không bắt được những trường hợp này (mục 3).

## 2. Khái niệm

| Cột trong phụ lục | Nghĩa |
|---|---|
| URI | Chuỗi đã chuẩn hóa: bỏ khoảng trắng và `/` ở đầu, giữ `api/`, tên controller, tên hành động; tên chỉ gồm chữ và số |
| Nguồn | `K`: có hằng trong kho URI riêng của module. `T`: viết thẳng tại chỗ gọi. `K+T`: cả hai |
| Kênh | Tên kênh backend ở tham số ngay sau URI, bỏ hậu tố `Consumer` (xem [04](04-backend-communication.md)). `?`: có chỗ gọi nhưng tham số kênh không phải tên kênh trực tiếp. `—`: không thấy chỗ gọi |
| Lời gọi | Tên phương thức gọi ở chỗ gọi (`Get`, `GetRO`, `Post`, `PostRO`, bản bất đồng bộ…). `—`: không xác định được |
| Số file | Số tệp mã nguồn chứa chuỗi URI hoặc dùng hằng tương ứng, kể cả tệp kho |
| Vị trí tiêu biểu | Chỗ gọi đầu tiên không bị chú thích (theo thứ tự đường dẫn); không có thì lấy chỗ dùng hằng; không có nữa thì lấy chỗ định nghĩa hằng |
| Hằng | Tên hằng trong kho riêng; `(+n)` nghĩa là còn n tên hằng khác cùng giá trị |
| Ghi chú | `hằng chưa thấy dùng`, `chỉ có trong dòng chú thích`, `khác hoa thường với … trong kho chung`, `mẫu đếm cắt ngắn; chuỗi thật …` |

## 3. Đặc tả hành vi

Tập URI được xác định như sau. Mọi phép so sánh đều phân biệt hoa thường.

1. **Tập kho chung:** URI trong các hằng công khai của chín kho dùng chung.
2. **Tập kho riêng:** URI trong mọi dòng khai báo hằng chuỗi của 449 lớp kho riêng, tính cả dòng bị chú thích.
3. **Tập viết thẳng:** URI là đối số đầu tiên của một lời gọi đọc/ghi, viết thẳng dạng chuỗi trên cùng dòng với tên lời gọi.
4. **Kết quả** = (2 ∪ 3) − 1: 2884 URI. Trong đó 1591 URI thuộc tập 2 và 1572 URI thuộc tập 3 (279 URI thuộc cả hai).
5. **Kênh và lời gọi:** với nguồn `T`, đọc từ chính chỗ gọi. Với nguồn `K`, đọc từ những chỗ dùng hằng nằm trong cùng dự án với kho.

Giới hạn của mẫu:

- Tên hành động chỉ lấy chữ và số, nên URI có `-` hoặc `_` bị cắt (ví dụ `api/v1/gui-don-thuoc` thành `api/v1/gui`). Có 5 dòng như vậy; cột Ghi chú ghi chuỗi thật.
- Chỗ gọi xuống dòng trước chuỗi URI, hoặc truyền URI qua biến, không có trong tập 3 và không có cột Lời gọi.
- Lời gọi thẳng trên đối tượng kênh (`<Kênh>.Get("…", tham số, bộ lọc)`) có kênh nằm trước tên lời gọi. Mẫu chỉ đọc đối số sau URI nên ghi kênh là `?`. Đây là nguồn chính của 7/13 URI "đi qua nhiều kênh" (mục 6.4) [Suy luận: cũng là nguồn chính của 48 URI có kênh `?`].

## 4. Contract dữ liệu / giao diện

### 4.1 Theo nguồn

| Nguồn | Số URI |
|---|---|
| Chỉ kho riêng (`K`) | 1312 |
| Chỉ viết thẳng (`T`) | 1293 |
| Cả hai (`K+T`) | 279 |

### 4.2 Theo kênh

Một URI có thể đi qua nhiều kênh, nên tổng của bảng lớn hơn 2884.

| Kênh | Số URI |
|---|---|
| Mos | 2116 |
| Lis | 120 |
| Sda | 74 |
| Emr | 61 |
| Sar | 54 |
| Acs | 49 |
| Tyt | 43 |
| Scn | 42 |
| Htc | 8 |
| Vva | 7 |
| Qcs | 5 |
| Hid | 4 |
| Mch | 4 |
| Aos | 1 |
| HidWrap | 1 |
| Pacs | 1 |
| Mrs | 1 |
| The | 1 |
| `?` (có chỗ gọi, tham số kênh không trực tiếp) | 48 |
| `—` (không thấy chỗ gọi) | 258 |

### 4.3 Nhóm cần chú ý

| Nhóm | Số URI | Ý nghĩa cho bản viết lại |
|---|---|---|
| Hằng chưa thấy dùng | 230 | Không cần chuyển nếu xác nhận đúng là không dùng |
| Chỉ có trong dòng chú thích | 28 | Không cần chuyển |
| Khác hoa thường với kho chung | 29 | Cùng endpoint, viết hoa khác (ví dụ `api/HisBhytWhiteList/Get` và `api/HisBhytWhitelist/Get`); chỉ đúng nếu backend không phân biệt hoa thường |
| Đi qua nhiều kênh | 13 | Đã rà từng URI (mục 6.4): 4 chỗ gọi sai kênh hoặc sai URI, 2 đoạn mã không chạy, 7 URI chỉ trông như nhiều kênh do giới hạn mẫu. Bản viết lại dùng kênh của backend sở hữu controller |
| Không xác định được lời gọi | 294 | Phải đọc chỗ gọi để biết đọc hay ghi |
| Mẫu đếm cắt ngắn | 5 | Dùng chuỗi thật ở cột Ghi chú |

51 URI có tên controller bắt đầu bằng chữ thường. Một số nằm trong thư viện hóa đơn điện tử (`api/tt78/…`, `api/services/…`) và module liên thông đơn thuốc (`api/auth/…`, `api/v1/…`) [Suy luận: đây là API của nhà cung cấp ngoài, không phải backend HIS; xem [12](12-integrations.md)].

## 5. Quy tắc và bất biến

1. Không URI nào trong phụ lục có trong kho dùng chung (so sánh phân biệt hoa thường).
2. Mỗi URI xuất hiện đúng một lần trong năm phụ lục. Tổng số dòng là 2884, khớp số ở [05-api-catalog-his.md](05-api-catalog-his.md) mục 1.
3. Phụ lục được sắp theo URI, không phân biệt hoa thường, và cắt tại ranh giới controller.

## 6. Hiện thực hiện tại (C#)

### 6.1 Thành phần

| Thành phần | Vai trò |
|---|---|
| `HIS/HIS.Desktop.ApiConsumer/*RequestUriStore.cs` | Chín kho dùng chung (tập 1) |
| 449 lớp `*RequestUriStore` trong thư mục module | Kho riêng (tập 2): 425 lớp ở `HIS/Plugins/`, phần còn lại ở `UC/`, `Common/Inventec.Common/`, `Common/Inventec.Desktop/` |
| `HIS/HIS.Desktop.ApiConsumer/ApiConsumers.cs` | Lớp kênh dùng chung; 24 module khác có lớp `ApiConsumers` riêng |
| Lời gọi `BackendAdapter.Get/GetRO/Post/PostRO…` | Chỗ gọi (tập 3); xem [04](04-backend-communication.md) |

### 6.2 Mẫu nhận diện

- Định nghĩa hằng: `const string <TÊN> = "<khoảng trắng>/api/<controller>/<hành động>`.
- Chỗ gọi viết thẳng: `.<Lời gọi><kiểu>?("<khoảng trắng>/api/<controller>/<hành động>"`, rồi đọc tham số kế tiếp (có thể ở dòng sau) để lấy kênh.
- Chỗ dùng hằng: `<Lớp kho>.<TÊN>`, rồi đọc tham số kế tiếp để lấy kênh; lời gọi lấy từ `.<Lời gọi>(...(` đứng ngay trước.

### 6.3 Lệnh tái sinh

Chạy ở gốc repo. Bước 1 tạo năm tập URI (giống [05-api-catalog-his.md](05-api-catalog-his.md) mục 6.3, đổi thư mục tạm thành `$S`):

```bash
S=$(mktemp -d)
grep -rlE --include='*.cs' 'class \w*RequestUriStore' . | grep -v 'HIS/HIS.Desktop.ApiConsumer/' > $S/modstores.txt
grep -hE '^[[:space:]]*public const string' HIS/HIS.Desktop.ApiConsumer/*RequestUriStore.cs | grep -oE 'api/[A-Za-z0-9]+/[A-Za-z0-9]+' | sort -u > $S/central.txt
tr '\n' '\0' < $S/modstores.txt | xargs -0 grep -hoE 'const string \w+ *= *" */?api/[A-Za-z0-9]+/[A-Za-z0-9]+' | grep -oE 'api/[A-Za-z0-9]+/[A-Za-z0-9]+' | sort -u > $S/mod.txt
grep -rhoE --include='*.cs' '\.(Get|GetRO|Post|PostRO|GetAsync|PostAsync|GetZip|PostWithFile|GetROAsync|PostROAsync) *(<.+>)? *\( *" */?api/[A-Za-z0-9]+/[A-Za-z0-9]+"' . | grep -oE 'api/[A-Za-z0-9]+/[A-Za-z0-9]+' | sort -u > $S/inline.txt
sort -u $S/mod.txt $S/inline.txt | comm -23 - $S/central.txt > $S/all_out.txt
wc -l < $S/all_out.txt   # mong đợi 2884
```

Bước 2: lưu đoạn mã dưới đây thành `$S/gen_extra.py` rồi chạy `python3 -I $S/gen_extra.py $S docs/system > $S/stats.json`. Lệnh ghi đè năm phụ lục và in số liệu cho mục 1 và mục 4 ra `stats.json`.

```python
import collections, json, os, re, sys

S, OUT = sys.argv[1], sys.argv[2]
SNAP = "28/10/2026"


def rd(name):
    return [l.strip() for l in open(os.path.join(S, name), encoding="utf-8") if l.strip()]


all_out = rd("all_out.txt")
mod_set, inline_set, central = set(rd("mod.txt")), set(rd("inline.txt")), set(rd("central.txt"))
target = set(all_out)
central_ci = {u.lower(): u for u in central}
stores = {p[2:] if p.startswith("./") else p for p in rd("modstores.txt")}

METHODS = r"(Get|GetRO|Post|PostRO|GetAsync|PostAsync|GetZip|PostWithFile|GetROAsync|PostROAsync)"
re_lit = re.compile(r'"(\s*/?(api/[A-Za-z0-9]+/[A-Za-z0-9]+))([^"\s?]*)')
re_call = re.compile(r"\." + METHODS + r' *(?:<.+?>)? *\( *" */?(api/[A-Za-z0-9]+/[A-Za-z0-9]+)"')
re_arg = re.compile(r"\s*,\s*(\w+(?:\s*\.\s*\w+)*)")
re_def = re.compile(r'const string (\w+) *= *" */?(api/[A-Za-z0-9]+/[A-Za-z0-9]+)')
re_cls = re.compile(r"class (\w*RequestUriStore)")
re_use = re.compile(r"\b(\w*RequestUriStore)\.([A-Za-z0-9_]+)\b(?:\s*,\s*(\w+(?:\s*\.\s*\w+)*))?")
re_use_call = re.compile(r"\." + METHODS + r"\s*(?:<[^()]*?>)?\s*\(\s*(?:[\w.]+\.)?(\w*RequestUriStore)\.([A-Za-z0-9_]+)\b")

cs_files, proj_dirs = [], set()
for root, dirs, files in os.walk("."):
    for f in files:
        p = os.path.join(root, f)[2:]
        if f.endswith(".cs"):
            cs_files.append(p)
        elif f.endswith(".csproj"):
            proj_dirs.add(os.path.dirname(p))
cs_files.sort()


def module_root(path):
    d = os.path.dirname(path)
    while d and d not in proj_dirs:
        d = os.path.dirname(d)
    return d


def consumer(tok):
    if not tok:
        return None
    last = re.sub(r"\s+", "", tok).split(".")[-1]
    if last in ("ApiConsumers", "ApiConsumerStore"):
        return "?"
    m = re.match(r"(\w*?)Consumer\w*$", last)
    return (m.group(1)[:1].upper() + m.group(1)[1:] or "?") if m else "?"


def line_of(text, pos):
    return text.count("\n", 0, pos) + 1


def commented(line):
    return line.lstrip().startswith("//")


info = collections.defaultdict(lambda: {"defs": [], "calls": [], "files": set(), "uses": [], "full": set()})
store_defs = []
usages = collections.defaultdict(list)

for p in cs_files:
    text = open(p, encoding="utf-8", errors="replace").read()
    lines = text.split("\n")
    if "api/" in text:
        for i, ln in enumerate(lines, 1):
            for m in re_lit.finditer(ln):
                if m.group(2) in target and (m.group(3) == "" or re.match(r"[-_/][A-Za-z0-9{]", m.group(3))):
                    info[m.group(2)]["files"].add(p)
                    if m.group(3):
                        info[m.group(2)]["full"].add(m.group(1).strip() + m.group(3))
            for m in re_call.finditer(ln):
                if m.group(2) in target:
                    tail = ln[m.end():] + "\n" + (lines[i] if i < len(lines) else "")
                    a = re_arg.match(tail)
                    info[m.group(2)]["calls"].append((p, i, m.group(1), consumer(a.group(1) if a else None), commented(ln)))
    if p in stores:
        cm = re_cls.search(text)
        cls = cm.group(1) if cm else None
        for i, ln in enumerate(lines, 1):
            for m in re_def.finditer(ln):
                store_defs.append((m.group(2), p, i, m.group(1), commented(ln), cls, module_root(p)))
    if "RequestUriStore." in text:
        meth_at = {}
        for m in re_use_call.finditer(text):
            meth_at[(m.group(2), m.group(3), line_of(text, m.start(2)))] = m.group(1)
        for m in re_use.finditer(text):
            ln_no = line_of(text, m.start())
            ln = lines[ln_no - 1]
            usages[(m.group(1), m.group(2))].append(
                (p, ln_no, meth_at.get((m.group(1), m.group(2), ln_no)), consumer(m.group(3)), commented(ln)))

for uri, p, i, const, cmt, cls, root in store_defs:
    if uri not in target:
        continue
    d = info[uri]
    d["defs"].append((p, i, const, cmt))
    d["files"].add(p)
    for u in usages.get((cls, const), []):
        if root and (u[0] == root or u[0].startswith(root + "/")):
            d["uses"].append(u)
            d["files"].add(u[0])

stats = collections.Counter()
rows = []
for uri in sorted(all_out, key=lambda u: (u.lower(), u)):
    d = info[uri]
    src = "+".join(x for x, ok in (("K", uri in mod_set), ("T", uri in inline_set)) if ok)
    live_calls = [c for c in d["calls"] if not c[4]]
    live_uses = [u for u in d["uses"] if not u[4]]
    live_defs = [x for x in d["defs"] if not x[3]]
    chans = sorted({c[3] for c in live_calls if c[3]} | {u[3] for u in live_uses if u[3]})
    meths = sorted({c[2] for c in live_calls} | {u[2] for u in live_uses if u[2]})
    notes = []
    if not live_calls and not live_defs:
        notes.append("chỉ có trong dòng chú thích")
        stats["chu_thich"] += 1
    elif not live_calls and not live_uses:
        notes.append("hằng chưa thấy dùng")
        stats["chua_dung"] += 1
    if d["full"]:
        full = sorted(d["full"])
        notes.append("mẫu đếm cắt ngắn; chuỗi thật `%s`" % full[0] + (" (+%d)" % (len(full) - 1) if len(full) > 1 else ""))
        stats["cat_ngan"] += 1
    if uri.lower() in central_ci:
        notes.append("khác hoa thường với `%s` trong kho chung" % central_ci[uri.lower()])
        stats["hoa_thuong"] += 1
    if live_calls:
        loc = live_calls[0][:2]
    elif live_uses:
        loc = live_uses[0][:2]
    elif live_defs:
        loc = live_defs[0][:2]
    else:
        loc = (d["defs"] or d["calls"])[0][:2]
    consts = sorted({x[2] for x in (live_defs or d["defs"])})
    const_s = ("`%s`" % consts[0] + (" (+%d)" % (len(consts) - 1) if len(consts) > 1 else "")) if consts else ""
    chan_s = ", ".join(chans) if chans else ("?" if (live_calls or live_uses) else "—")
    stats["src_" + src] += 1
    for c in chan_s.split(", "):
        stats["chan_" + c] += 1
    controller = uri.split("/")[1]
    rows.append((controller, "| `%s` | %s | %s | %s | %d | `%s:%d` | %s | %s |" % (
        uri, src, chan_s, ", ".join(meths) or "—", len(d["files"]), loc[0], loc[1], const_s, "; ".join(notes))))

HEAD = "| URI | Nguồn | Kênh | Lời gọi | Số file | Vị trí tiêu biểu | Hằng | Ghi chú |\n|---|---|---|---|---|---|---|---|"


def chunk(items, parts):
    size = -(-len(items) // parts)
    out, cur = [], []
    for i, (ctl, row) in enumerate(items):
        if len(cur) >= size and ctl != items[i - 1][0] and len(out) < parts - 1:
            out.append(cur)
            cur = []
        cur.append((ctl, row))
    out.append(cur)
    return out


his = [r for r in rows if re.match(r"His[A-Z]", r[0])]
others = [r for r in rows if not re.match(r"His[A-Z]", r[0])]
groups = [("his-%d" % (i + 1), "HIS phần %d/4" % (i + 1), g) for i, g in enumerate(chunk(his, 4))]
groups.append(("others", "controller khác", others))

parts = []
for slug, label, g in groups:
    first, last = g[0][1].split("`")[1], g[-1][1].split("`")[1]
    name = "05-api-extra-%s.md" % slug
    body = [
        "# Phụ lục URI ngoài danh mục — %s" % label,
        "",
        "> Phạm vi: %d URI, từ `%s` đến `%s` · Nguồn: kho URI riêng của module và chuỗi URI viết thẳng tại chỗ gọi · Mức xác minh: Sinh tự động từ nguồn ngày %s; cột Kênh và Lời gọi chỉ lấy từ những chỗ gọi khớp mẫu tìm kiếm" % (len(g), first, last, SNAP),
        "",
        "Đây là phụ lục dữ liệu của [05-api-extra.md](05-api-extra.md). Ý nghĩa các cột, cách sinh lại và giới hạn xem ở file đó. Sắp theo URI, không phân biệt hoa thường.",
        "",
        "## Danh sách",
        "",
        HEAD,
    ] + [r for _, r in g]
    open(os.path.join(OUT, name), "w", encoding="utf-8").write("\n".join(body) + "\n")
    parts.append({"file": name, "label": label, "count": len(g), "first": first, "last": last})

prefix = collections.Counter(re.match(r"[A-Z][a-z]+", r[0]).group(0) if re.match(r"[A-Z][a-z]+", r[0]) else r[0] for r in rows)
json.dump({"total": len(rows), "parts": parts, "stats": stats, "prefix": prefix.most_common()},
          sys.stdout, ensure_ascii=False, indent=1)
```

Kiểm tra tổng số dòng (mong đợi `2884`):

```bash
cat docs/system/05-api-extra-*.md | grep -c '^| `api'
```

### 6.4 Rà soát 13 URI đi qua nhiều kênh

Mỗi kênh đọc URL gốc từ một khóa cấu hình riêng: MOS `HIS/HIS.Desktop.LocalStorage.ConfigSystem/Load.cs:130`, SDA `:138`, SAR `:146`, SCN `:194`, HID `:98`, TYT `:106`, VVA `:66`; THE `UC/HIS.UC.FormType/Base/ConfigSystemStore.cs:126`. Kênh "đúng" dưới đây là kênh có khóa cấu hình của backend sở hữu controller, xác định theo tiền tố controller và namespace kiểu dữ liệu trả về. Client không cho biết backend MOS có route đó hay không, cũng không cho biết nơi triển khai có trỏ hai khóa về cùng máy chủ hay không (mục 8).

**Sai kênh hoặc sai URI (4 chỗ):**

| URI | Kênh đúng | Chỗ lệch | Mô tả |
|---|---|---|---|
| `api/HisAppointmentPeriod/Get` | Mos | `HIS/Plugins/HIS.Desktop.Plugins.HisAppointmentPeriod/HisAppointmentPeriod/frmHisAppointmentPeriod.cs:430` | `Loadcurrent` đọc lại một bản ghi `HIS_APPOINTMENT_PERIOD` qua Sda; lời gọi danh sách ở `:261` dùng Mos |
| `api/SarUserReportType/Get` | Sar | `HIS/Plugins/HIS.Desktop.Plugins.SarUserReportTypeImport/SarUserReportTypeImport/frmSarUserReportTypeImport.cs:119` | `LoadDataSarUserReportType` đọc `SAR_USER_REPORT_TYPE` qua Mos; bốn chỗ gọi khác dùng Sar |
| `api/ScnSurgery/Get` | Scn | `HIS/Plugins/HIS.Desktop.Plugins.ScnSurgery/ScnSurgery/frmScnSurgery.cs:633` | `LoadCurrent` đọc `SCN_SURGERY` qua Mos; `:322` và `:719` dùng Scn. Hằng chứa URI này tên là `MOSHIS_PROGRAM_GET` (`HIS/Plugins/HIS.Desktop.Plugins.ScnSurgery/HisRequestUriStore.cs:31`), dễ nhầm với hằng cùng tên của module chương trình |
| `api/TYTTuberculosis/Delete` | Tyt | `HIS/Plugins/HIS.Desktop.Plugins.HisPrepareApprove/frmHisPrepareApprove.cs:378` | Nút xóa phiếu dự trù gửi `prepareId` tới route xóa bệnh lao qua Mos. Mọi lời gọi khác của form là `api/HisPrepare…` qua Mos. Lỗi nằm ở URI, không ở kênh [Suy luận: chép nhầm; URI dự định là route xóa phiếu dự trù, nhưng client không có hằng hay chuỗi `api/HisPrepare/Delete`] |

**Mã không chạy (2 chỗ):**

| URI | Kênh đúng | Chỗ lệch | Vì sao không chạy |
|---|---|---|---|
| `api/SarPrintLog/Get` | Sar | `Common/Inventec.Desktop/Inventec.Desktop.Plugins.PrintLog/PrintLog/frmPrintLog.cs:771` | Ghi `Post` toàn bộ bản ghi vào route đọc, trong hàm `btnGDelete_ButtonClick` (`:762`). Hàm này không được gắn sự kiện; tệp thiết kế chỉ gắn `repositoryItembtnDeleteEnable_ButtonClick` (`Common/Inventec.Desktop/Inventec.Desktop.Plugins.PrintLog/PrintLog/frmPrintLog.Designer.cs:514`), hàm này gọi đúng `api/SarPrintLog/Delete` (`Common/Inventec.Desktop/Inventec.Desktop.Plugins.PrintLog/PrintLog/frmPrintLog.cs:1119`) |
| `api/TheBranch/Get` | The | `Common/Inventec.UC/Inventec.UC.Login/Mos/MosBranchGet.cs:51` | Gọi qua kênh Mos riêng của thư viện đăng nhập. Kênh này chỉ được khai báo (`Common/Inventec.UC/Inventec.UC.Login/Base/ApiConsumerStore.cs:29`) và kiểm tra rỗng (`Common/Inventec.UC/Inventec.UC.Login/Mos/MosBranchGet.cs:49`), không có chỗ gán; lớp `MosBranchGet` cũng không được tạo ở đâu ngoài tệp của nó. Chỗ gọi thật dùng kênh The (`UC/HIS.UC.FormType/Config/TheFormTypeConfig.cs:38`) |

**Chỉ trông như nhiều kênh (7 URI).** Chỗ có kênh `?` là lời gọi thẳng trên đối tượng kênh (mục 3, giới hạn của mẫu):

| URI | Kênh | Chỗ có kênh `?` và kênh thật |
|---|---|---|
| `api/HidHouseHoldRelation/Get` | Hid | `UC/HIS.UC.PlusInfo/Design/UCHouseHoldRelative.cs:154` dùng HidWrap |
| `api/HidPerson/Get` | Hid | `HIS/Plugins/HIS.Desktop.Plugins.RegisterV3/Register/ServiceRequestRegisterBehaviorBase__Check.cs:151` dùng HidWrap với `Post` lên route đọc |
| `api/SarPrintLog/Get` | Sar | `MPS/MPS.ProcessorBase/Core/AbstractProcessor.cs:1708` dùng kênh Sar riêng của tầng in, được gán bằng kênh Sar dùng chung (`HIS/HIS.Desktop/Modules/Login/frmLoadConfigSystem.cs:1158`) |
| `api/SarReport/Delete`, `/GetView`, `/Update` | Sar | `Common/Inventec.UC/Inventec.UC.CreateReport/Sar/SarReport/Delete/SarReportDeleteBehaviorDefault.cs:52`, `Common/Inventec.UC/Inventec.UC.CreateReport/Sar/SarReport/Get/SarReportGet.cs:57`, `Common/Inventec.UC/Inventec.UC.ListReports/Design/Template3/Template3Plus_Button.cs:310` dùng kênh Sar riêng của thư viện báo cáo, do màn hình chứa truyền vào [Suy luận: màn hình chứa truyền kênh Sar dùng chung; chưa lần tới chỗ truyền] |
| `api/SdaEventLog/Create` | Sda | Thư viện đăng nhập và đổi mật khẩu (`Common/Inventec.UC/Inventec.UC.Login/Sda/SdaEventLogCreate.cs:67`, `Common/Inventec.UC/Inventec.UC.ChangePassword/Sda/SdaEventLogCreate/SdaEventLogCreate.cs:96`) dùng kênh Sda riêng, do màn hình chứa truyền vào [Suy luận: là kênh Sda dùng chung] |
| `api/VvaVoiceCommand/Get` | Vva | `HIS/HIS.Desktop.Utility/VoiceCommandProcess.cs:45` gọi thẳng kênh Vva dùng chung |

Hid và HidWrap cùng trỏ tới backend HID nhưng đọc hai khóa cấu hình khác nhau: Hid đọc `KEY__HID_BASE_URI` (`HIS/HIS.Desktop.LocalStorage.ConfigSystem/Keys.cs:40`), còn HidWrap đọc khóa trong tệp cấu hình ứng dụng và đăng nhập bằng tài khoản riêng (`HIS/HIS.Desktop.ApiConsumer/ApiConsumers.cs:291`). Khi viết lại, chỉ nên giữ một kênh HID nếu hai cách xác thực không bắt buộc khác nhau.

Phụ lục `05-api-extra-his-1.md` liệt kê kênh `Hid, HidWrap` cho `api/HidPerson/Get`. Kênh này một phần lấy từ chú thích cuối dòng ở `HIS/Plugins/HIS.Desktop.Plugins.Register/Register/ServiceRequestRegisterBehaviorBase.cs:809` và `HIS/Plugins/HIS.Desktop.Plugins.RegisterV2/Register/ServiceRequestRegisterBehaviorBase__Check.cs:232`. Lời gọi thật ở hai dòng này dùng `api/HidPerson/Take`.

## 7. Điểm gắn nền tảng và lưu ý khi chuyển đổi

- **URI rải ở 449 kho và chuỗi viết thẳng.** Muốn đổi một endpoint phải sửa nhiều nơi. Bản viết lại nên gom mọi URI vào một danh mục theo kênh, sinh từ đặc tả backend nếu có.
- **URI đi qua nhiều kênh:** đã rà ở mục 6.4. Bản viết lại nên gắn mỗi controller với đúng một kênh theo tiền tố (`Sar…` vào SAR, `Scn…` vào SCN, `TYT…` vào TYT…), không để từng chỗ gọi tự chọn kênh. Có 3 chỗ đang gọi đúng route nhưng qua kênh khác (đọc lại bản ghi trong các form danh mục). Có 1 chỗ gọi nhầm route xóa của module khác. Không chép lại các hành vi này.
- **URI khác hoa thường.** Client đang chạy được với cả hai cách viết, nên rất có thể route backend không phân biệt hoa thường [Suy luận]. Bản viết lại nên thống nhất một cách viết.
- **`api/HidPerson/Get` và `api/SarPrintLog/Get`** được gọi bằng cả lời gọi đọc lẫn ghi. Hai cách gọi này dựng request khác nhau ([04](04-backend-communication.md)). Với `api/HidPerson/Get`, lời gọi ghi còn chạy (đăng ký phiên bản 3 gửi bộ lọc lên route đọc). Với `api/SarPrintLog/Get`, lời gọi ghi nằm trong đoạn mã không chạy (mục 6.4).

## 8. Câu hỏi mở / suy luận chưa xác minh

- Ba chỗ gọi sai kênh (mục 6.4) có thất bại lúc chạy không? Điều này phụ thuộc vào việc backend MOS/SDA có route đó, hoặc nơi triển khai trỏ hai khóa về cùng máy chủ. Cần thử trên môi trường thật.
- Nút xóa phiếu dự trù đang gọi `api/TYTTuberculosis/Delete` qua MOS thì backend trả gì, và route xóa phiếu dự trù đúng là gì?
- Backend có phân biệt hoa thường trong route không (cùng câu hỏi B3 ở [14](14-porting-guide.md))?
- 230 hằng chưa thấy dùng có thật sự không còn được gọi không (có thể được gọi bằng phản chiếu hoặc từ DLL dựng sẵn)?
- Còn bao nhiêu URI được dựng bằng ghép chuỗi lúc chạy, nằm ngoài mẫu tìm kiếm?
- [Suy luận] Các URI controller viết thường trong thư viện hóa đơn điện tử và liên thông đơn thuốc là API của nhà cung cấp ngoài.
