using DonationHub.Application.Common.Localization;
using DonationHub.Application.Features.Auth.Commands.Register;
using DonationHub.Application.Features.Campaigns.Commands.CreateCampaign;
using DonationHub.Application.UnitTests.Common.TestData;
using FluentValidation.TestHelper;
using Moq;
using System;
using System.Collections.Generic;
using System.Text;

namespace DonationHub.Application.UnitTests.Common.Validators
{   
    public class RegisterCommandValidatorTest
    {
        private readonly RegisterValidator _validator;

        public RegisterCommandValidatorTest()
        {
            var localizerMock = new Mock<IAppLocalizer>();

            localizerMock
                .Setup(x => x.Get(It.IsAny<string>()))
                .Returns((string key) => key);

            _validator = new RegisterValidator(localizerMock.Object);
        }

        private RegisterCommand CreateRegisterCommand()
        {
            return new RegisterCommand(
                Email: "test@example.com",
                FullName: "Test User",
                Password: "Abcdefgh1");
        }

        [Theory]
        [InlineData("Abc123")]
        [InlineData("abcdefgh1")]
        [InlineData("ABCDEFGH1")]
        [InlineData("Abcdefgh")]
        public void Validate_WhenPasswordDoesNotMeetPolicy_ShouldHaveValidationError(
            string password)
        {
            var command = CreateRegisterCommand() with
            {
                Password = password
            };

            var result = _validator.TestValidate(command);

            result.ShouldHaveValidationErrorFor(x => x.Password);
        }
    }
}

