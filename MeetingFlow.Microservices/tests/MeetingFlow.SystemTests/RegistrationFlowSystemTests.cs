using System.Net;
using System.Net.Http.Json;
using Xunit;

namespace MeetingFlow.SystemTests;

public sealed class RegistrationFlowSystemTests
{
    [Fact]
    public async Task Registration_is_saved_and_creates_a_notification()
    {
        using var gateway = CreateClient("GATEWAY_URL", "http://localhost:8080");
        using var notifications = CreateClient(
            "NOTIFICATIONS_URL",
            "http://localhost:5011");

        await WaitUntilHealthyAsync(gateway);
        await WaitUntilHealthyAsync(notifications);

        var meetings = await gateway.GetFromJsonAsync<List<Meeting>>("/meetings");
        var meeting = meetings?.FirstOrDefault(item => item.Status == "Published");
        Assert.NotNull(meeting);

        var unique = Guid.NewGuid().ToString("N");
        var attendeeResponse = await gateway.PostAsJsonAsync(
            "/attendees",
            new
            {
                fullName = "System Test Attendee",
                email = $"system-{unique}@example.com",
                phone = (string?)null,
                company = "MeetingFlow Tests"
            });

        Assert.Equal(HttpStatusCode.Created, attendeeResponse.StatusCode);
        var attendee = await attendeeResponse.Content
            .ReadFromJsonAsync<Attendee>();
        Assert.NotNull(attendee);

        var registrationResponse = await gateway.PostAsJsonAsync(
            "/registrations",
            new
            {
                meetingId = meeting.Id,
                attendeeId = attendee.Id,
                ticketType = "General"
            });

        Assert.Equal(HttpStatusCode.Created, registrationResponse.StatusCode);
        var created = await registrationResponse.Content
            .ReadFromJsonAsync<RegistrationResult>();
        Assert.NotNull(created);

        var registrations = await gateway
            .GetFromJsonAsync<List<RegistrationRecord>>(
                $"/registrations/by-meeting/{meeting.Id}");

        Assert.Contains(
            registrations ?? [],
            item => item.Id == created.Registration.Id
                && item.AttendeeId == attendee.Id);

        var notification = await WaitForNotificationAsync(
            notifications,
            attendee.Id,
            created.Registration.Id);

        Assert.NotNull(notification);
    }

    private static HttpClient CreateClient(string variable, string fallback)
    {
        var address = Environment.GetEnvironmentVariable(variable) ?? fallback;
        return new HttpClient { BaseAddress = new Uri(address) };
    }

    private static async Task WaitUntilHealthyAsync(HttpClient client)
    {
        for (var attempt = 0; attempt < 30; attempt++)
        {
            try
            {
                using var response = await client.GetAsync("/health");
                if (response.IsSuccessStatusCode) return;
            }
            catch (HttpRequestException)
            {
                // The container may still be starting.
            }

            await Task.Delay(1000);
        }

        throw new InvalidOperationException(
            $"Service at {client.BaseAddress} did not become healthy.");
    }

    private static async Task<NotificationRecord?> WaitForNotificationAsync(
        HttpClient client,
        Guid attendeeId,
        Guid registrationId)
    {
        for (var attempt = 0; attempt < 30; attempt++)
        {
            var items = await client
                .GetFromJsonAsync<List<NotificationRecord>>(
                    $"/notifications/by-attendee/{attendeeId}");

            var match = items?.FirstOrDefault(item =>
                item.Body.Contains(registrationId.ToString()));
            if (match is not null) return match;

            await Task.Delay(500);
        }

        return null;
    }

    private sealed record Meeting(Guid Id, string Status);
    private sealed record Attendee(Guid Id);
    private sealed record RegistrationRecord(
        Guid Id,
        Guid MeetingId,
        Guid AttendeeId);
    private sealed record RegistrationResult(RegistrationRecord Registration);
    private sealed record NotificationRecord(Guid AttendeeId, string Body);
}
