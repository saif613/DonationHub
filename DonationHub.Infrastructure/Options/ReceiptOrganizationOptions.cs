using System;
using System.Collections.Generic;
using System.Text;

namespace DonationHub.Infrastructure.Options
{
    public class ReceiptOrganizationOptions
    {
        public const string SectionName = "ReceiptOrganization";

        public string NameEn { get; set; } = "DonationHub Foundation";
        public string NameAr { get; set; } = "مؤسسة دونيشن هب";

        public string RegistrationNumber { get; set; } = "DEMO-REG-2026";

        public string AddressEn { get; set; } = "123 Charity Street, Cairo, Egypt";
        public string AddressAr { get; set; } = "١٢٣ شارع الخير، القاهرة، مصر";

        public string Email { get; set; } = "support@donationhub.example";
        public string Website { get; set; } = "www.donationhub.example";
    }
}
