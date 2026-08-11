using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicDashboardApi.Core.Models
{
    public class AttachmentModel
    {
        public string FileName { get; set; } // Name of the attachment file
        public byte[] Content { get; set; }  // Content of the attachment as a byte array
        public string ContentType { get; set; } // MIME type of the attachment (e.g., "application/pdf", "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet")
    }
}
