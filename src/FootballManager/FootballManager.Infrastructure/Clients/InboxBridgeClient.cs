using FootballManager.Application.Interfaces;
using FootballManager.Domain.Messages;
using FootballManager.Infrastructure.Constants;
using FootballManager.Infrastructure.Dtos.Messages;
using Mapster;

namespace FootballManager.Infrastructure.Clients;

// Reads the user's inbox through the plugin, a page at a time, as the portal lists it.
internal sealed class InboxBridgeClient(GameBridge bridge) : IInboxGameClient
{
    public async Task<Inbox> GetInboxAsync(
        bool unreadOnly, int skip, int take, bool includeArticles, CancellationToken cancellationToken = default)
    {
        var list = unreadOnly
            ? BridgeQuery.FromHuman().List(InboxConstants.UnreadMessages)
            : BridgeQuery.FromHuman()
                .List(InboxConstants.Messages)
                .Context(InboxConstants.Tab, InboxConstants.AllMessagesTab)
                .Context(InboxConstants.SearchText, string.Empty);

        var paths = includeArticles ? [.. InboxConstants.MessageProperties, InboxConstants.Article] : InboxConstants.MessageProperties;

        // A message without a sender (a news round-up) or a source (one not forwarded) leaves those out.
        var messages = bridge.GetListAsync<BridgeInboxMessageDto>(
            list.WithHumanAndTeam().Skip(skip).Take(take).Props(paths), cancellationToken, gapsExpected: true);
        var unread = bridge.GetRecordAsync<BridgeUnreadCountDto>(
            BridgeQuery.FromHuman().WithHumanAndTeam().Props([InboxConstants.UnreadCount]), cancellationToken);

        await Task.WhenAll(messages, unread);

        var read = await messages;
        var page = read.Items.Select(message => message.Values).ToList();

        // A staff-meeting message's body is only a heading: its advice is read from the meeting, one message at a time
        // (the meeting screen holds one kind and date at once, so reads side by side can answer for each other).
        var meetings = new Dictionary<int, List<StaffMeetingTopic>>();

        foreach (var message in page)
        {
            if (message.Id is { } id && message.StaffMeetingType() is { } type && !meetings.ContainsKey(id) &&
                await StaffMeetingAsync(id, type, cancellationToken) is { Count: > 0 } topics)
            {
                meetings[id] = topics;
            }
        }

        var result = page.Adapt<List<InboxMessage>>();

        foreach (var message in result)
        {
            message.StaffMeeting = meetings.GetValueOrDefault(message.Id);
        }

        return new Inbox
        {
            Total = read.Total ?? read.Count,
            Unread = (await unread).Values.Unread,
            Messages = result
        };
    }

    // The meeting's advice of the message's kind on the message's date. A meeting the game no longer holds reads as
    // no topics, and the message keeps its heading only.
    private async Task<List<StaffMeetingTopic>?> StaffMeetingAsync(int messageId, int type, CancellationToken cancellationToken)
    {
        try
        {
            var meeting = await bridge.GetRecordAsync<BridgeStaffMeetingDto>(
                BridgeQuery.FromHuman()
                    .WithHumanAndTeam()
                    .Context(InboxConstants.Tab, InboxConstants.AllMessagesTab)
                    .Context(InboxConstants.SearchText, string.Empty)
                    .Context(InboxConstants.AdviceDeliveryType, type)
                    .Ref(InboxConstants.MeetingDate, InboxConstants.MessageDate(messageId))
                    .Props([InboxConstants.StaffMeeting]),
                cancellationToken);

            return (meeting.Values.Topics ?? [])
                .Where(topic => !string.IsNullOrWhiteSpace(topic.Name))
                .Select(topic => new StaffMeetingTopic
                {
                    Name = topic.Name!.Trim(),
                    Intro = string.IsNullOrWhiteSpace(topic.Intro) ? null : topic.Intro.Trim(),
                    Suggestions = (topic.Suggestions ?? [])
                        .Where(suggestion => !string.IsNullOrWhiteSpace(suggestion.Text))
                        .Select(suggestion => new StaffMeetingSuggestion
                        {
                            Text = suggestion.Text!.Trim(),
                            Action = string.IsNullOrWhiteSpace(suggestion.Action) ? null : suggestion.Action.Trim(),
                            IsActioned = suggestion.IsActioned == true,
                            IsAcknowledged = suggestion.IsAcknowledged == true
                        })
                        .ToList()
                })
                .ToList();
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            return null;
        }
    }
}
