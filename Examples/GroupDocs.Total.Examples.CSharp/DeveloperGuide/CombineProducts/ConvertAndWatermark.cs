namespace GroupDocs.Total.Examples.CSharp.DeveloperGuide.CombineProducts;

using System;
using Font = GroupDocs.Watermark.Watermarks.Font;
using GroupDocs.Conversion.Options.Convert;
using GroupDocs.Conversion;
using GroupDocs.Watermark.Common;
using GroupDocs.Watermark.Watermarks;
using GroupDocs.Watermark;

public static class ConvertAndWatermark
{
    public static void Run()
    {
        // Convert the Word document to PDF
        using (Converter converter = new Converter("contract.docx"))
        {
            converter.Convert("convert-and-watermark.pdf", new PdfConvertOptions());
        }

        // Add a watermark to the PDF
        using (Watermarker watermarker = new Watermarker("convert-and-watermark.pdf"))
        {
            TextWatermark watermark = new TextWatermark("CONFIDENTIAL", new Font("Arial", 42));

            watermark.ForegroundColor = Color.Red;
            watermark.Opacity = 0.4;
            watermark.RotateAngle = -45;
            watermark.HorizontalAlignment = HorizontalAlignment.Center;
            watermark.VerticalAlignment = VerticalAlignment.Center;

            watermarker.Add(watermark);
            watermarker.Save();
        }
    }
}
