using DonationHub.Application.Common.Interfaces;
using DonationHub.Application.Features.Donations.DTOs.Responses;
using DonationHub.Infrastructure.Options;
using Microsoft.Extensions.Options;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using System;
using System.Collections.Generic;
using System.Text;

namespace DonationHub.Infrastructure.Pdf
{
    public class QuestPdfReceiptGenerator : IReceiptPdfGenerator
    {
        private readonly ReceiptOrganizationOptions _organization;

        public QuestPdfReceiptGenerator(IOptions<ReceiptOrganizationOptions> options)
        {
            _organization = options.Value;
        }
        public Task<Stream> GenerateAsync(ReceiptDataResponseDto receiptData, CancellationToken ct = default)
        {
            ArgumentNullException.ThrowIfNull(receiptData);

            ct.ThrowIfCancellationRequested();

            var isArabic = string.Equals(
                receiptData.PreferredLanguage,
                "ar",
                StringComparison.OrdinalIgnoreCase);

            var document = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(40);
                    page.PageColor(Colors.White);

                    page.DefaultTextStyle(style => style
                    .FontFamily("Lato", "Noto Sans Arabic")
                    .FontSize(11)
                    .FontColor(Colors.Grey.Darken3));

                    if (isArabic)
                        page.ContentFromRightToLeft();
                    else
                        page.ContentFromLeftToRight();

                    page.Header().Element(header =>
                        ComposeHeader(header, isArabic));

                    page.Content()
                        .PaddingVertical(25)
                        .Column(column =>
                        {
                            column.Spacing(18);
                            
                            column.Item()
                                .AlignCenter()
                                .Text(isArabic ? "إيصال تبرع" : "DONATION RECEIPT")
                                .FontSize(22)
                                .Bold()
                                .FontColor(Colors.Blue.Darken2);

                            
                            column.Item()
                                .Border(1)
                                .BorderColor(Colors.Grey.Lighten2)
                                .Padding(20)
                                .Column(details =>
                                {
                                    details.Spacing(14);

                                    AddDetail(
                                        details,
                                        isArabic ? "رقم الإيصال" : "Receipt Number",
                                        receiptData.ReceiptNumber);

                                    AddDetail(
                                        details,
                                        isArabic ? "تاريخ التبرع" : "Transaction Date",
                                        receiptData.TransactionDate.ToString("yyyy-MM-dd"));

                                    AddDetail(
                                        details,
                                        isArabic ? "الحملة" : "Campaign",
                                        receiptData.CampaignTitle);

                                    AddDetail(
                                        details,
                                        isArabic ? "التصنيف" : "Category",
                                        receiptData.CategoryName);

                                    AddDetail(
                                        details,
                                        isArabic ? "اسم المتبرع" : "Donor Name",
                                        receiptData.DonorName);
                                });

                          
                            column.Item()
                                .Background(Colors.Blue.Lighten5)
                                .Padding(20)
                                .Column(amount =>
                                {
                                    amount.Spacing(8);

                                    amount.Item()
                                        .AlignCenter()
                                        .Text(isArabic
                                            ? "إجمالي التبرع"
                                            : "Donation Amount")
                                        .FontSize(13);

                                    amount.Item()
                                        .AlignCenter()
                                        .Text($"{receiptData.Amount:N2} {receiptData.Currency}")
                                        .FontSize(24)
                                        .Bold()
                                        .FontColor(Colors.Blue.Darken2);
                                });

                            
                            column.Item()
                                .PaddingTop(15)
                                .AlignCenter()
                                .Text(isArabic
                                    ? "شكرًا لمساهمتك ودعمك لهذه الحملة."
                                    : "Thank you for supporting this campaign.")
                                .FontSize(13)
                                .Bold();
                        });

                    page.Footer().Element(footer =>
                        ComposeFooter(footer, isArabic));
                });
            });

            var pdfStream = new MemoryStream();

            document.GeneratePdf(pdfStream);

            pdfStream.Position = 0;

            return Task.FromResult<Stream>(pdfStream);
        }

        private void ComposeHeader(
            IContainer container,
            bool isArabic)
        {
            container.Column(column =>
            {
                column.Item()
                    .AlignCenter()
                    .Text(isArabic
                        ? _organization.NameAr
                        : _organization.NameEn)
                    .FontSize(22)
                    .Bold()
                    .FontColor(Colors.Blue.Darken2);

                column.Item()
                    .AlignCenter()
                    .Text(isArabic
                        ? $"رقم التسجيل: {_organization.RegistrationNumber}"
                        : $"Registration No: {_organization.RegistrationNumber}")
                    .FontSize(9);

                column.Item()
                    .PaddingTop(10)
                    .LineHorizontal(1)
                    .LineColor(Colors.Grey.Lighten2);
            });
        }

        private void ComposeFooter(IContainer container, bool isArabic)
        {
            container.Column(column =>
            {
                column.Item()
                    .LineHorizontal(1)
                    .LineColor(Colors.Grey.Lighten2);

                column.Item()
                    .PaddingTop(8)
                    .AlignCenter()
                    .Text(isArabic
                        ? _organization.AddressAr
                        : _organization.AddressEn)
                    .FontSize(9);

                column.Item()
                    .AlignCenter()
                    .Text($"{_organization.Email} | {_organization.Website}")
                    .FontSize(9);
            });
        }

        private static void AddDetail(ColumnDescriptor column, string label, string value)
        {
            column.Item().Row(row =>
            {
                row.RelativeItem(1)
                    .Text(label)
                    .SemiBold();

                row.RelativeItem(2)
                    .Text(value);
            });
        }
    }
}

