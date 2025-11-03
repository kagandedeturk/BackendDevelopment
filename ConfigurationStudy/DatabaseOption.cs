using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ConfigurationStudy
{
    public class DatabaseOption
    {
        public const string SectionName = "Database";
        public string Type { get; set; } = string.Empty;
        public string ConnectionString { get; set; } = string.Empty;
    }

    public class DatabaseOptions
    {
        public const string SectionName = "Databases";
        public const string SystemDatabaseSectionName = "System";
        public const string AIDatabaseSectionName = "AI";
        public string Type { get; set; } = string.Empty;
        public string ConnectionString { get; set; } = string.Empty;
    }
}