import os
import struct
import zlib

ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
PROJ = os.path.join(ROOT, "Lab2")
RES_DIR = os.path.join(PROJ, "Resources")
PROP_DIR = os.path.join(PROJ, "Properties")
os.makedirs(RES_DIR, exist_ok=True)
os.makedirs(PROP_DIR, exist_ok=True)

NAMES = [
    "search", "edit", "delete", "pictureIcon", "Menu", "user",
    "MenuThongKe", "MenuTrangChu", "MenuQuanLyTaiKhoan", "MenuLoaiPhong",
    "MenuQuanLyNhanVien", "MenuQuanLyKhachHang", "MenuPhong", "MenuTienNghi",
    "MenuQuanLyDichVu", "MenuSoDoPhong", "MenuDatPhong", "MenuDanhSachHoaDon",
    "DichVu", "TienNghi", "KhachHang", "NhanVien", "Phong", "Giuong",
    "details", "Add", "DangNhap",
]


def chunk(tag, data):
    return (struct.pack(">I", len(data)) + tag + data
            + struct.pack(">I", zlib.crc32(tag + data) & 0xFFFFFFFF))


def make_png(path, rgb):
    w = h = 32
    r, g, b = rgb
    raw = bytearray()
    for y in range(h):
        raw.append(0)  # filter type None
        for x in range(w):
            # rounded-corner-ish badge: transparent outside a 28x28 box
            alpha = 255
            if (x < 2 or x > 29) and (y < 2 or y > 29):
                alpha = 0
            raw.extend((r, g, b, alpha))
    png = b"\x89PNG\r\n\x1a\n"
    png += chunk(b"IHDR", struct.pack(">IIBBBBB", w, h, 8, 6, 0, 0, 0))
    png += chunk(b"IDAT", zlib.compress(bytes(raw), 9))
    png += chunk(b"IEND", b"")
    with open(path, "wb") as f:
        f.write(png)


palette = [
    (52, 152, 219), (46, 204, 113), (231, 76, 60), (155, 89, 182),
    (241, 196, 15), (230, 126, 34), (26, 188, 156), (52, 73, 94),
    (192, 57, 43), (22, 160, 133), (142, 68, 173), (211, 84, 0),
    (39, 174, 96), (41, 128, 185), (190, 50, 70), (127, 140, 141),
    (230, 145, 20), (75, 0, 130), (5, 150, 105), (255, 99, 132),
    (63, 195, 128), (100, 149, 237), (219, 112, 147), (72, 61, 139),
    (255, 127, 80), (60, 179, 113),
]

for i, name in enumerate(NAMES):
    make_png(os.path.join(RES_DIR, name + ".png"), palette[i % len(palette)])

# Resources.resx
resx = ['<?xml version="1.0" encoding="utf-8"?>',
        '<root>',
        '  <xsd:schema id="root" xmlns="" xmlns:xsd="http://www.w3.org/2001/XMLSchema" xmlns:msdata="urn:schemas-microsoft-com:xml-msdata">',
        '    <xsd:import namespace="http://www.w3.org/XML/1998/namespace" />',
        '    <xsd:element name="root" msdata:IsDataSet="true">',
        '      <xsd:complexType>',
        '        <xsd:choice maxOccurs="unbounded">',
        '          <xsd:element name="metadata">',
        '            <xsd:complexType>',
        '              <xsd:sequence>',
        '                <xsd:element name="value" type="xsd:string" minOccurs="0" />',
        '              </xsd:sequence>',
        '              <xsd:attribute name="name" use="required" type="xsd:string" />',
        '              <xsd:attribute name="type" type="xsd:string" />',
        '              <xsd:attribute name="mimetype" type="xsd:string" />',
        '              <xsd:attribute ref="xml:space" />',
        '            </xsd:complexType>',
        '          </xsd:element>',
        '          <xsd:element name="assembly">',
        '            <xsd:complexType>',
        '              <xsd:attribute name="alias" type="xsd:string" />',
        '              <xsd:attribute name="name" type="xsd:string" />',
        '            </xsd:complexType>',
        '          </xsd:element>',
        '          <xsd:element name="data">',
        '            <xsd:complexType>',
        '              <xsd:sequence>',
        '                <xsd:element name="value" type="xsd:string" minOccurs="0" msdata:Ordinal="1" />',
        '                <xsd:element name="comment" type="xsd:string" minOccurs="0" msdata:Ordinal="2" />',
        '              </xsd:sequence>',
        '              <xsd:attribute name="name" type="xsd:string" use="required" msdata:Ordinal="1" />',
        '              <xsd:attribute name="type" type="xsd:string" msdata:Ordinal="3" />',
        '              <xsd:attribute name="mimetype" type="xsd:string" msdata:Ordinal="4" />',
        '              <xsd:attribute ref="xml:space" />',
        '            </xsd:complexType>',
        '          </xsd:element>',
        '          <xsd:element name="resheader">',
        '            <xsd:complexType>',
        '              <xsd:sequence>',
        '                <xsd:element name="value" type="xsd:string" minOccurs="0" msdata:Ordinal="1" />',
        '              </xsd:sequence>',
        '              <xsd:attribute name="name" type="xsd:string" use="required" />',
        '            </xsd:complexType>',
        '          </xsd:element>',
        '        </xsd:choice>',
        '      </xsd:complexType>',
        '    </xsd:element>',
        '  </xsd:schema>',
        '  <resheader name="resmimetype"><value>text/microsoft-resx</value></resheader>',
        '  <resheader name="version"><value>2.0</value></resheader>',
        '  <resheader name="reader"><value>System.Resources.ResXResourceReader, System.Windows.Forms</value></resheader>',
        '  <resheader name="writer"><value>System.Resources.ResXResourceWriter, System.Windows.Forms</value></resheader>',
]
for name in NAMES:
    resx.append('  <data name="%s" type="System.Resources.ResXFileRef, System.Windows.Forms">' % name)
    resx.append('    <value>..\\Resources\\%s.png;System.Drawing.Bitmap, System.Drawing</value>' % name)
    resx.append('  </data>')
resx.append('</root>')
with open(os.path.join(PROP_DIR, "Resources.resx"), "w", encoding="utf-8") as f:
    f.write("\r\n".join(resx))

# Resources.Designer.cs
d = ['//------------------------------------------------------------------------------',
     '// <auto-generated>',
     '//     This code was generated by a tool.',
     '// </auto-generated>',
     '//------------------------------------------------------------------------------',
     '',
     'namespace HotelManagement.Properties {',
     '    using System;',
     '',
     '    [global::System.CodeDom.Compiler.GeneratedCodeAttribute("System.Resources.Tools.StronglyTypedResourceBuilder", "17.0.0.0")]',
     '    [global::System.Diagnostics.DebuggerNonUserCodeAttribute()]',
     '    [global::System.Runtime.CompilerServices.CompilerGeneratedAttribute()]',
     '    internal class Resources {',
     '',
     '        private static global::System.Resources.ResourceManager resourceMan;',
     '        private static global::System.Globalization.CultureInfo resourceCulture;',
     '',
     '        [global::System.Diagnostics.CodeAnalysis.SuppressMessageAttribute("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode")]',
     '        internal Resources() { }',
     '',
     '        internal static global::System.Resources.ResourceManager ResourceManager {',
     '            get {',
     '                if (object.ReferenceEquals(resourceMan, null)) {',
     '                    global::System.Resources.ResourceManager temp = new global::System.Resources.ResourceManager("HotelManagement.Properties.Resources", typeof(Resources).Assembly);',
     '                    resourceMan = temp;',
     '                }',
     '                return resourceMan;',
     '            }',
     '        }',
     '',
     '        internal static global::System.Globalization.CultureInfo Culture {',
     '            get { return resourceCulture; }',
     '            set { resourceCulture = value; }',
     '        }',
     '']
for name in NAMES:
    d += ['        internal static System.Drawing.Bitmap %s {' % name,
          '            get {',
          '                object obj = ResourceManager.GetObject("%s", resourceCulture);' % name,
          '                return ((System.Drawing.Bitmap)(obj));',
          '            }',
          '        }',
          '']
d += ['    }', '}', '']
with open(os.path.join(PROP_DIR, "Resources.Designer.cs"), "w", encoding="utf-8") as f:
    f.write("\r\n".join(d))

print("Generated", len(NAMES), "resources")
