using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScottishGlen.Models
{
    public class AssetSoftwareLink
    {
        public int AssetId { get; set; }
        public int SoftwareAssetId { get; set; }
        public DateTime LinkDate { get; set; }
    }
}
