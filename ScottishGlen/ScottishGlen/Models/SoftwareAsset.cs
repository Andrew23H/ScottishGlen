using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScottishGlen.Models
{
    public class SoftwareAsset
    {
        public int SoftwareAssetId { get; set; }
        public string OSName { get; set; }
        public string Version { get; set; }
        public string Manufacturer { get; set; }
    }
}
