namespace InstaDM.Core.Instagram;

public sealed record InstagramProfile(string Id, string Username);

public sealed record InstagramConversation(
    string Id,
    string ParticipantId,
    string Username,
    DateTimeOffset UpdatedAt)
{
    public string Initial => string.IsNullOrWhiteSpace(Username)
        ? "?"
        : Username[..1].ToUpperInvariant();

    public string UpdatedLabel => UpdatedAt == default
        ? " "
        : UpdatedAt.ToLocalTime().ToString("g");
}

public sealed record InstagramMessage(
    string Id,
    string Text,
    bool IsOutgoing,
    bool HasAttachments,
    DateTimeOffset CreatedAt)
{
    public string DisplayText => string.IsNullOrWhiteSpace(Text) && HasAttachments
        ? "Attachment"
        : Text;

    public string TimeLabel => CreatedAt == default
        ? ""
        : CreatedAt.ToLocalTime().ToString("t");
}
