using GLMS.Models.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace GLMS.Models
{
    public class Contract
    {
        public int ContractId { get; set; }

        [Required]
        public int ClientId { get; set; }
        public Client Client { get; set; }

        [Required]
        public DateTime StartDate { get; set; }

        [Required]
        public DateTime EndDate { get; set; }

        [Required]
        public ContractStatus Status { get; set; }

        public string ServiceLevel { get; set; }

        // File path for uploaded PDF
        public string SignedAgreementPath { get; set; }

        // Navigation property
        public ICollection<ServiceRequest> ServiceRequests { get; set; }
    }
}
