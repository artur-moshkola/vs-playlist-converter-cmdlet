using System.Management.Automation;
using System.Text;
using System.Xml;

namespace MyPowerShellModule
{
    [Cmdlet(VerbsCommon.New, "Playlist")]
    public class NewPlaylistCommand : Cmdlet
    {
        private XmlWriter _writer;

        [Parameter(Mandatory = true, ValueFromPipeline = true)]
        public string? Item { get; set; }

        protected override void BeginProcessing()
        {
            var settings = new XmlWriterSettings()
            {
                Indent = true,
                OmitXmlDeclaration = true,
                Encoding = new UTF8Encoding(false)
            };

            _writer = XmlWriter.Create(new PipelineWriter(this), settings);

            _writer.WriteStartElement("Playlist");
            _writer.WriteAttributeString("Version", "2.0");

            _writer.WriteStartElement("Rule");
            _writer.WriteAttributeString("Name", "Includes");
            _writer.WriteAttributeString("Match", "Any");
        }

        protected override void ProcessRecord()
        {
            if (string.IsNullOrEmpty(Item))
                return;

            _writer.WriteStartElement("Rule");
            _writer.WriteAttributeString("Match", "Any");

            _writer.WriteStartElement("Property");
            _writer.WriteAttributeString("Name", "DisplayName");
            _writer.WriteAttributeString("Value", Item);
            _writer.WriteEndElement(); // Property

            _writer.WriteEndElement(); // Rule
        }

        protected override void EndProcessing()
        {
            _writer.WriteEndElement(); // Rule
            _writer.WriteEndElement(); // Playlist

            _writer.Flush();
            _writer.Close();
            _writer.Dispose();
        }

        protected override void StopProcessing()
        {
            _writer.Dispose();
        }
    }
}