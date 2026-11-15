using System;
using System.Net;
using BagsStore.Domain.Enums;

namespace BagsStore.Domain.Entities;

public class AuditLog
{
    public long Id {get; set;}
    public Guid? ActorAdminId {get; set;}
    public string? ActorEmail {get; set;}
    public string Action {get; set;} = "";
    public string EntityType {get; set;} = "";
    public string? EntityId {get; set;}
    public string? BeforeState {get; set;}
    public string? AfterState {get; set;}
    public IPAddress? IPAddress {get; set;}
    public string? UserAgent {get; set;}
    public DateTimeOffset CreatedAt {get; set;} = DateTimeOffset.UtcNow;

}

public class ImportBatch
{
    public Guid Id { get; set; } = Guid.CreateVersion7();
    public Guid AdminUserId { get; set; }
    public string FileName { get; set; } = "";
    public ImportBatchStatus Status { get; set; } = ImportBatchStatus.Validating;
    public int TotalRows { get; set; }
    public int ValidRows { get; set; }
    public int ErrorRows { get; set; }
    public string? ImagesObjectKey { get; set; }
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset? CommittedAt { get; set; }
}


public class ImportRow
{
    public Guid Id { get; set; } = Guid.CreateVersion7();
    public Guid BatchId { get; set; }
    public int RowNumber { get; set; }
    public string Raw { get; set; } = "{}";               // jsonb
    public ImportRowStatus Status { get; set; }
    public string Errors { get; set; } = "[]";            // jsonb
}