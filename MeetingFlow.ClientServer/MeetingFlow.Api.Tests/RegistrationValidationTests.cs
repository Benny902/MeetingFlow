namespace MeetingFlow.Api.Tests;

public class RegistrationValidationTests
{
    [Fact(Skip = "Validation is not extracted yet")]
    public void Published_meeting_succeeds()
    {
        // var result = Validate("Published", 0, 100);
        // Assert.Equal("Accepted", result);
    }

    [Fact(Skip = "Validation is not extracted yet")]
    public void Draft_meeting_is_rejected()
    {
        // var result = Validate("Draft", 0, 100);
        // Assert.Equal("Rejected", result);
    }

    [Fact(Skip = "Validation is not extracted yet")]
    public void Full_meeting_is_rejected()
    {
        // var result = Validate("Published", 100, 100);
        // Assert.Equal("Rejected", result);
    }
}
