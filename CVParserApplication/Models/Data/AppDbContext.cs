using Microsoft.EntityFrameworkCore;
using System.Text.Json.Serialization;
using System;
using System.Text.Json;

namespace CVScreeningAPI.Models.Data
{
    using System.Text.Json.Serialization;

    public class StructuredResume
    {
        [JsonPropertyName("name")] public string name { get; set; } = "";
        [JsonPropertyName("designation")] public string designation { get; set; } = "";
        [JsonPropertyName("phone")] public string phone { get; set; } = "";
        [JsonPropertyName("email")] public string email { get; set; } = "";
        [JsonPropertyName("location")] public string location { get; set; } = "";
        [JsonPropertyName("linkedin")] public string linkedin { get; set; } = "";
        [JsonPropertyName("snapshot")] public string snapshot { get; set; } = "";
        [JsonPropertyName("skills")] public List<string> skills { get; set; } = new();
        [JsonPropertyName("experience")] public List<ExperienceEntry> experience { get; set; } = new();
        [JsonPropertyName("projects")] public List<ProjectEntry> projects { get; set; } = new();
        [JsonPropertyName("educations")] public List<EducationAndCertification> educations { get; set; } = new();
    }

    public class ExperienceEntry
    {
        [JsonPropertyName("company")] public string company { get; set; } = "";
        [JsonPropertyName("designation")] public string designation { get; set; } = "";
        [JsonPropertyName("location")] public string location { get; set; } = "";
        [JsonPropertyName("duration")] public string duration { get; set; } = "";
        [JsonPropertyName("points")] public List<string> points { get; set; } = new();
    }

    public class ProjectEntry
    {
        [JsonPropertyName("name")] public string name { get; set; } = "";
        [JsonPropertyName("duration")] public string duration { get; set; } = "";
        [JsonPropertyName("desc")] public string desc { get; set; } = "";
    }

    public class EducationAndCertification
    {
        [JsonPropertyName("degree")] public string degree { get; set; } = "";
        [JsonPropertyName("institute")] public string institute { get; set; } = "";

        [JsonPropertyName("year")] public string year { get; set; } = "";

    }

    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

  
        }
  
}
