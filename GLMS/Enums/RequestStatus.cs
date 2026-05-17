using Microsoft.EntityFrameworkCore.Metadata.Conventions;
using Microsoft.EntityFrameworkCore.SqlServer.Query.Internal;
using System.Net.NetworkInformation;

namespace GLMS.Models.Enums
{
    public enum RequestStatus
    {
        Pending,
        Approved,
        Rejected
    }
}
