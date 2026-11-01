using System.Xml;
using System.Xml.Linq;
using System.Xml.Xsl;

namespace DormitoryApp.Services;

public static class XmlTransformService
{
    public static void TransformToHtml(XDocument source, string xslPath, Stream output)
    {
        var xslt = new XslCompiledTransform();
        xslt.Load(xslPath);

        using XmlReader reader = source.CreateReader();
        using XmlWriter writer = XmlWriter.Create(output, xslt.OutputSettings);
        xslt.Transform(reader, writer);
        writer.Flush();
    }
}
