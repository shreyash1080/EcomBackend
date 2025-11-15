using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Core.Entities.Ecommerce.Data.OrdersDb;

[Table("OutboxEvents", Schema = "outbox")]
[Index("Status", "CreatedAt", Name = "IDX_Outbox_Status_CreatedAt")]
[Index("Status", "Retries", "CreatedAt", Name = "IX_Outbox_Pending")]
[Index("EventId", Name = "UQ_EventId", IsUnique = true)]
public partial class OutboxEvent
{
    [Key]
    public long Id { get; set; }

    public Guid EventId { get; set; }

    public DateTime CreatedAt { get; set; }

    [StringLength(100)]
    public string AggregateType { get; set; } = null!;

    [StringLength(100)]
    public string AggregateId { get; set; } = null!;

    [StringLength(100)]
    public string EventType { get; set; } = null!;

    public string Payload { get; set; } = null!;

    [StringLength(200)]
    public string Topic { get; set; } = null!;

    [StringLength(200)]
    public string? PartitionKey { get; set; }

    public byte Status { get; set; }

    public DateTime? SentAt { get; set; }

    public int Retries { get; set; }
}
