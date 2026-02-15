using FitForge.Core.Entities;
using FitForge.Core.Enums;

namespace FitForge.Web.Models.Admin;

public class UserRowViewModel
{
    public string Id { get; set; } = "";
    public string Email { get; set; } = "";
    public string? DisplayName { get; set; }
    public DateTime CreatedAt { get; set; }
    public UserProfile? Profile { get; set; }
    public SubscriptionTier Tier => Profile?.SubscriptionTier ?? SubscriptionTier.Free;
    public DateTime? SubscriptionExpiresAt => Profile?.SubscriptionExpiresAt;
}
