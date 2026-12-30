# AGENTS.md

Guidance for AI agents (and people) working in the GroupDocs.Total for .NET examples.

## What this is

Runnable C# code for GroupDocs.Total for .NET, which puts the 14 GroupDocs document APIs into one package.

- `Examples/`: console examples, one class per task. Two projects share the code: `GroupDocs.Total.Examples.CSharp.Net` (`net8.0`) and `GroupDocs.Total.Examples.CSharp.Framework` (`net462`, Windows only)
- `Demos/`: two ASP.NET applications for .NET Framework 4.8, `MVC` and `WebForms`, each with its own README
- Docs: https://docs.groupdocs.com/total/net/

`Examples/` is generated from the documentation, the `net/` folder of https://github.com/groupdocs-total/GroupDocs.Total-Docs. Edit the docs, not the generated classes. A change here is overwritten on the next docs-to-code run.

## Packages

- .NET 6 and later: `GroupDocs.Total` (https://www.nuget.org/packages/GroupDocs.Total)
- .NET Framework 4.6.2 and later: `GroupDocs.Total.NETFramework` (https://www.nuget.org/packages/GroupDocs.Total.NETFramework)

The version is pinned in the two project files under `Examples/` and in `packages.config` of each demo.

## Commands

From the repository root, with the .NET 8 SDK:

```bash
# Run all examples
dotnet run --project Examples/GroupDocs.Total.Examples.CSharp.Net/GroupDocs.Total.Examples.CSharp.Net.csproj

# List their names, run a single one
dotnet run --project Examples/GroupDocs.Total.Examples.CSharp.Net/GroupDocs.Total.Examples.CSharp.Net.csproj -- --list
dotnet run --project Examples/GroupDocs.Total.Examples.CSharp.Net/GroupDocs.Total.Examples.CSharp.Net.csproj -- --example ViewerRenderToHtml
```

Results are written next to the executable, for example to `bin/Debug/net8.0/` in the project folder.

## License and expected errors

A license is optional. The runner reads the path of the license file from the environment variable `GROUPDOCS_LIC_PATH`. Temporary license: https://purchase.groupdocs.com/temporary-license/

A run of all examples ends with exit code 0 even when some of them fail, so look for `Error:` in the output. These errors are expected. Do not change code because of them:

- Without a license, `MetadataSanitize`, `SignatureSignWithText`, `SignatureSignWithQrCode`, `SignatureSearch` and `AnnotationHighlight` stop at the limits of evaluation mode.
- `LicenseFromFile`, `LicenseFromStream` and `LicenseEmbedded` look for `GroupDocs.Total.lic` next to the executable. `LicenseMetered` needs metered keys.
- On Linux, `ConvertAndWatermark` and the three `Watermark*` examples need the system packages listed in https://docs.groupdocs.com/total/net/running-in-docker/

## Writing code with GroupDocs.Total

- Each product keeps its own namespace: `GroupDocs.Conversion`, `GroupDocs.Viewer` and so on. Option classes are often one level deeper, such as `GroupDocs.Conversion.Options.Convert`.
- Products share type names (`Font`, `LoadOptions`, `FileType`, ...). A C# file that imports two products may need a `using` alias or the full type name (error CS0104): https://docs.groupdocs.com/total/net/developer-guide/combine-products/
- One call licenses all products: `GroupDocs.Total.License.SetLicense("GroupDocs.Total.lic")`. Make it before you use any other class.
- Do not add single-product packages such as `GroupDocs.Viewer` next to GroupDocs.Total. The same types would exist in two assemblies (error CS0433).
- `Merger.Save("merged.pdf")` writes to a folder `Output` next to the application. Include a folder in the path: `./merged.pdf`.
- .NET Framework projects need binding redirects: https://docs.groupdocs.com/total/net/installation/

## Do not

- Invent a format count. The formats depend on the product: https://docs.groupdocs.com/total/net/supported-document-formats/
- Commit license files.
- Edit Cloud product repositories or the MCP server from this repo. The MCP server has its own: https://github.com/groupdocs-total/GroupDocs.Total.Mcp
