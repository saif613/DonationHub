using System;
using System.Collections.Generic;
using System.Text;

namespace DonationHub.Infrastructure.Options
{
    public class FileStorageOptions
    {
        public const string SectionName = "FileStorage";

        public string RootPath { get; set; } = "App_Data/Files";
    }
}
