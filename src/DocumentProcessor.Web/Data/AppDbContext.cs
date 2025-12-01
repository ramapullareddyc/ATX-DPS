using Microsoft.EntityFrameworkCore;
using Npgsql.EntityFrameworkCore.PostgreSQL;
using DocumentProcessor.Web.Models;
using System;

namespace DocumentProcessor.Web.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    static AppDbContext()
    {
        AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);
    }

    public DbSet<Document> Documents { get; set; }

    protected override void OnModelCreating(ModelBuilder mb)
    {
        mb.Entity<Document>(e =>
        {
            // Table mapping with schema
            e.ToTable("documents", "bobsusedbookstore_dbo");
            
            // Key configuration
            e.HasKey(d => d.Id);
            
            // Column mappings with constraints
            e.Property(d => d.Id).HasColumnName("id");
            e.Property(d => d.FileName).HasColumnName("filename").IsRequired().HasMaxLength(500);
            e.Property(d => d.OriginalFileName).HasColumnName("originalfilename").IsRequired().HasMaxLength(500);
            e.Property(d => d.FileExtension).HasColumnName("fileextension").HasMaxLength(50);
            e.Property(d => d.FileSize).HasColumnName("filesize");
            e.Property(d => d.ContentType).HasColumnName("contenttype").HasMaxLength(100);
            e.Property(d => d.StoragePath).HasColumnName("storagepath").HasMaxLength(1000);
            e.Property(d => d.Source).HasColumnName("source");
            e.Property(d => d.Status).HasColumnName("status");
            e.Property(d => d.DocumentTypeName).HasColumnName("documenttypename").HasMaxLength(255);
            e.Property(d => d.DocumentTypeCategory).HasColumnName("documenttypecategory").HasMaxLength(100);
            e.Property(d => d.ProcessingStatus).HasColumnName("processingstatus").HasMaxLength(50);
            e.Property(d => d.ProcessingRetryCount).HasColumnName("processingretrycount");
            e.Property(d => d.ProcessingErrorMessage).HasColumnName("processingerrormessage").HasMaxLength(1000);
            e.Property(d => d.ExtractedText).HasColumnName("extractedtext");
            e.Property(d => d.Summary).HasColumnName("summary");
            e.Property(d => d.UploadedBy).HasColumnName("uploadedby").IsRequired().HasMaxLength(255);
            
            // Boolean property conversion for PostgreSQL compatibility
            e.Property(d => d.IsDeleted).HasColumnName("isdeleted").HasConversion<int>();
            
            // Indexes
            e.HasIndex(d => d.Status);
            e.HasIndex(d => d.IsDeleted);
            
            // Query filter
            e.HasQueryFilter(d => !d.IsDeleted);
        });
    }
}
