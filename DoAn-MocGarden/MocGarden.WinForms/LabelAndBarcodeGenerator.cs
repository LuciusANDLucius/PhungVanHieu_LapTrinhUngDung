/*
 * Ho ten sinh vien: Phung Van Hieu
 * Ma sinh vien: 2414110192
 * Mo ta: Thu vien sinh Ma QR (QRCoder), Ma vach 1D Code-128B chuan ISO/IEC 15417 va Tem nhan 3 mau nguon goc
 */
using QRCoder;
using System.Drawing.Drawing2D;
using System.Drawing.Printing;

namespace MocGarden.WinForms
{
    public static class LabelAndBarcodeGenerator
    {
        // Bang ma vach chuan ISO/IEC 15417 Code-128 (Values 0..106)
        private static readonly string[] Code128Patterns =
        {
            "11011001100","11001101100","11001100110","10010011000","10010001100","10001001100","10011001000","10011000100",
            "10001100100","11001001000","11001000100","11000100100","10110011100","10011011100","10011001110","10111001100",
            "10011101100","10011100110","11001110010","11001011100","11001001110","11011100100","11001110100","11101101110",
            "11101001100","11100101100","11100100110","11101100100","11100110100","11100110010","11011011000","11011000110",
            "11000110110","10100011000","10001011000","10001000110","10110001000","10001101000","10001100010","11010001000",
            "11000101000","11000100010","10110111000","10110001110","10001101110","10111011000","10111000110","10001110110",
            "11101110110","11010001110","11000101110","11011101000","11011100010","11011101110","11101011000","11101000110",
            "11100010110","11101101000","11101100010","11100011010","11101111010","11001000010","11110001010","10100110000",
            "10100001100","10010110000","10010000110","10000101100","10000100110","10110010000","10110000100","10011010000",
            "10011000010","10000110100","10000110010","11000010010","11001010000","11110111010","11000010100","10001111010",
            "10100111100","10010111100","10010011110","10111100100","10011110100","10011110010","11110100100","11110010100",
            "11110010010","11011011110","11011110110","11110110110","10101111000","10100011110","10001011110","10111101000",
            "10111100010","11110101000","11110100010","10111011110","10111101110","11101011110","11110101110","11010000100",
            "11010010000","11010011100","1100011101011"
        };

        public static Bitmap GenerateQrBitmap(string urlOrPayload, int pixelsPerModule = 8)
        {
            using var qrGenerator = new QRCodeGenerator();
            using var qrData = qrGenerator.CreateQrCode(urlOrPayload, QRCodeGenerator.ECCLevel.Q);
            using var pngQr = new PngByteQRCode(qrData);
            byte[] pngBytes = pngQr.GetGraphic(pixelsPerModule);
            using var ms = new MemoryStream(pngBytes);
            return new Bitmap(ms);
        }

        public static Bitmap GenerateCode128Bitmap(string code, int targetWidth = 310, int barHeight = 56)
        {
            string clean = string.IsNullOrWhiteSpace(code) ? "MOCGARDEN" : code.Trim();
            var bits = new List<char>();
            bits.AddRange("0000000000"); // Quiet zone

            int checksum = 104; // Start Code B
            bits.AddRange(Code128Patterns[104]);

            for (int i = 0; i < clean.Length; i++)
            {
                int ch = clean[i];
                if (ch < 32 || ch > 126) ch = '-';
                int val = ch - 32;
                checksum += val * (i + 1);
                bits.AddRange(Code128Patterns[val]);
            }

            int checkVal = checksum % 103;
            bits.AddRange(Code128Patterns[checkVal]);
            bits.AddRange(Code128Patterns[106]); // Stop pattern
            bits.AddRange("0000000000"); // Quiet zone

            int scale = Math.Max(1, targetWidth / bits.Count);
            int width = bits.Count * scale;
            int totalHeight = barHeight + 22;

            var bmp = new Bitmap(width, totalHeight);
            using var g = Graphics.FromImage(bmp);
            g.Clear(Color.White);

            for (int x = 0; x < bits.Count; x++)
            {
                if (bits[x] == '1')
                {
                    g.FillRectangle(Brushes.Black, x * scale, 2, scale, barHeight);
                }
            }

            using var font = new Font("Consolas", 9F, FontStyle.Bold);
            var sf = new StringFormat { Alignment = StringAlignment.Center };
            g.DrawString(clean, font, Brushes.Black, new RectangleF(0, barHeight + 3, width, 18), sf);
            return bmp;
        }

        /// <summary>
        /// Sinh Tem Nhan Hoan Chinh (Phan mau bao bi 3 nguon goc + Logo phap ly + PLU + QR Mobile + Barcode 1D)
        /// </summary>
        public static Bitmap RenderFullLabel(BatchVm batch, string scanCode, bool isShelfBoard)
        {
            var (themeColor, sourceBadge, legalLogo) = batch.SourceType switch
            {
                "SelfGrown_VietGAP" => (Color.FromArgb(22, 128, 72), "TỰ TRỒNG TRANG TRẠI MỘC GARDEN", "VIETGAP CERTIFIED"),
                "Domestic_Partner" => (Color.FromArgb(30, 100, 180), "NÔNG TRẠI ĐỐI TÁC TRUY XUẤT", batch.StandardName.ToUpperInvariant()),
                _ => (Color.FromArgb(108, 52, 131), "NHẬP KHẨU CHÍNH NGẠCH QUỐC TẾ", batch.StandardName.ToUpperInvariant())
            };

            string traceUrl = $"{EnterpriseSession.PublicTraceBaseUrl.TrimEnd('/')}/trace/{Uri.EscapeDataString(scanCode)}";

            var bmp = new Bitmap(620, 360);
            using var g = Graphics.FromImage(bmp);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Color.White);

            // Khung vien phan mau 3 nguon goc
            using (var borderPen = new Pen(themeColor, 8))
            {
                g.DrawRectangle(borderPen, 4, 4, 612, 352);
            }

            // Header mau nhan dien
            using (var headerBrush = new SolidBrush(themeColor))
            {
                g.FillRectangle(headerBrush, 8, 8, 604, 56);
            }

            using var fBrand = new Font("Segoe UI", 13F, FontStyle.Bold);
            using var fSub = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            using var fProd = new Font("Segoe UI", 14.5F, FontStyle.Bold);
            using var fInfo = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            using var fInfoBold = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            using var fMono = new Font("Consolas", 8F, FontStyle.Bold);

            g.DrawString("MỘC GARDEN — " + (isShelfBoard ? "BẢNG THÔNG TIN LÔ TẠI KỆ TẦNG 1" : "TEM ĐỊNH DANH SỐ CHÍNH HÃNG"),
                fBrand, Brushes.White, 18, 12);
            g.DrawString($"{sourceBadge}  |  CHUẨN: {legalLogo}", fSub, Brushes.LightGoldenrodYellow, 18, 39);

            // Thong tin san pham ben trai
            g.DrawString(batch.ProductName, fProd, Brushes.Black, new RectangleF(18, 74, 380, 52));

            using (var priceBrush = new SolidBrush(themeColor))
            {
                g.DrawString($"Giá bán: {batch.UnitPrice:N0} đ / {batch.UnitName}",
                    new Font("Segoe UI", 12F, FontStyle.Bold), priceBrush, 18, 126);
            }

            g.DrawString($"• Mã Lô: {batch.BatchCode}   |   Chứng nhận: {batch.CertificateNo}", fInfo, Brushes.Black, 18, 156);
            g.DrawString($"• Ngày TH/Nhập: {batch.HarvestOrImportDate:dd/MM/yyyy}   |   HSD: {batch.ExpiryDate:dd/MM/yyyy}", fInfoBold, Brushes.DarkRed, 18, 178);

            string zoneText = batch.Tier2StorageZone == "DeepCold_Import" ? "Kho lạnh sâu 0-4°C" : "Kho mát VietGAP 5-12°C";
            string originExtra = !string.IsNullOrEmpty(batch.OriginCountry)
                ? $"Xuất xứ: {batch.OriginCountry} | Kiểm dịch: {batch.PhytosanitaryNo}"
                : $"Mã vùng trồng: {batch.GrowingAreaCode ?? batch.PlotCode} | {zoneText}";
            g.DrawString($"• {originExtra}", fInfo, Brushes.DimGray, 18, 200);

            if (!string.IsNullOrWhiteSpace(batch.PluCode))
            {
                string pluType = batch.PluCode.StartsWith("9") ? "ORGANIC (Đầu 9)" : "TIÊU CHUẨN IFPS";
                using var pluBrush = new SolidBrush(Color.FromArgb(245, 235, 255));
                g.FillRectangle(pluBrush, 18, 224, 240, 24);
                g.DrawString($"PLU: {batch.PluCode} — {pluType}", fInfoBold, Brushes.Indigo, 24, 227);
            }
            else
            {
                g.DrawString($"• Dấu mộc số QC ({batch.ApprovedByUsername}): {batch.DigitalStampHash}", fMono, Brushes.DarkGreen, 18, 228);
            }

            // Barcode 1D cho may quet HID Thu ngan
            using (var barcodeBmp = GenerateCode128Bitmap(scanCode, 350, 50))
            {
                g.DrawImage(barcodeBmp, 18, 262, 360, 74);
            }

            // QR Code ben phai cho dien thoai khach hang quet
            using (var qrBmp = GenerateQrBitmap(traceUrl, 7))
            {
                g.DrawRectangle(Pens.LightGray, 416, 76, 180, 180);
                g.DrawImage(qrBmp, 420, 80, 172, 172);
            }

            var sfCenter = new StringFormat { Alignment = StringAlignment.Center };
            g.DrawString("QUÉT CAMERA ĐIỆN THOẠI\nXEM CHỨNG TỪ & DẤU MỘC SỐ",
                new Font("Segoe UI", 8.2F, FontStyle.Bold), Brushes.DarkSlateGray,
                new RectangleF(406, 262, 200, 34), sfCenter);
            g.DrawString(scanCode, new Font("Consolas", 9.5F, FontStyle.Bold), Brushes.Black,
                new RectangleF(406, 300, 200, 22), sfCenter);

            return bmp;
        }

        public static void PreviewAndPrintLabel(Bitmap labelBitmap, Form owner)
        {
            using var printDoc = new PrintDocument();
            printDoc.PrintPage += (_, e) =>
            {
                if (e.Graphics != null)
                {
                    e.Graphics.DrawImage(labelBitmap, 40, 40, 520, 302);
                }
            };

            using var preview = new PrintPreviewDialog
            {
                Document = printDoc,
                Width = 900,
                Height = 650,
                StartPosition = FormStartPosition.CenterParent,
                Text = "Xem trước bản in Tem QR & Barcode - Mộc Garden"
            };
            preview.ShowDialog(owner);
        }
    }
}
