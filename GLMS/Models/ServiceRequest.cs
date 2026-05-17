using GLMS.Models.Enums;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace GLMS.Models
{
    public class ServiceRequest
    {
        public int ServiceRequestId { get; set; }

        [Required]
        public int ContractId { get; set; }

        public Contract Contract { get; set; }

        [Required]
        public string Description { get; set; }

        [Required]
        [Precision(18, 2)]
        public decimal CostUSD { get; set; }

        [Precision(18, 4)]
        public decimal ExchangeRate { get; set; }

        [Precision(18, 2)]
        public decimal CostZAR { get; set; }

        public RequestStatus Status { get; set; }
    }
}