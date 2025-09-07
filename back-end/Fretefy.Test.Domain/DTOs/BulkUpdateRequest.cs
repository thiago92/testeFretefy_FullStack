using System;
using System.Collections.Generic;

namespace Fretefy.Test.Domain.DTOs
{
    public class BulkUpdateRequest
    {
        public IEnumerable<Guid> Ids { get; set; }
    }
}