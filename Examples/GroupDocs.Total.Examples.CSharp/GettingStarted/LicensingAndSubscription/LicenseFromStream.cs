namespace GroupDocs.Total.Examples.CSharp.GettingStarted.LicensingAndSubscription;

using System.IO;

public static class LicenseFromStream
{
    public static void Run()
    {
        string licensePath = "GroupDocs.Total.lic";

        // Set license for all products
        using (FileStream licenseStream = File.OpenRead(licensePath))
        {
            GroupDocs.Total.License.SetLicense(licenseStream);
        }

        // Or set license for specific products.
        // Open the file for each product, because the product closes the stream.
        using (FileStream licenseStream = File.OpenRead(licensePath))
        {
            GroupDocs.Viewer.License licenseViewer = new GroupDocs.Viewer.License();
            licenseViewer.SetLicense(licenseStream);
        }

        using (FileStream licenseStream = File.OpenRead(licensePath))
        {
            GroupDocs.Conversion.License licenseConversion = new GroupDocs.Conversion.License();
            licenseConversion.SetLicense(licenseStream);
        }
    }
}
