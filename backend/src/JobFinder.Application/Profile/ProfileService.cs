using System.ComponentModel.DataAnnotations;
using JobFinder.Application.Common;
using JobFinder.Application.Interfaces;
using JobFinder.Domain.Entities;

namespace JobFinder.Application.Profile;

public record PreferencesDto(
    [Range(0, 60)] decimal? ExperienceYears,
    [Required, MaxLength(10)] List<string> PreferredRoles,
    [Required, MaxLength(10)] List<string> PreferredLocations);

public interface IProfileService
{
    Task<PreferencesDto> GetAsync(int userId, CancellationToken ct = default);
    Task<PreferencesDto> UpdateAsync(int userId, PreferencesDto preferences, CancellationToken ct = default);
}

public class ProfileService(IUserRepository users, IUnitOfWork unitOfWork) : IProfileService
{
    public async Task<PreferencesDto> GetAsync(int userId, CancellationToken ct = default) => ToDto(await FindAsync(userId, ct));

    public async Task<PreferencesDto> UpdateAsync(int userId, PreferencesDto preferences, CancellationToken ct = default)
    {
        var user = await FindAsync(userId, ct);
        user.Profile ??= new UserProfile();
        user.Preference ??= new UserPreference();
        user.Profile.TotalExperienceYears = preferences.ExperienceYears;
        user.Preference.PreferredRoles = Clean(preferences.PreferredRoles);
        user.Preference.PreferredLocations = Clean(preferences.PreferredLocations);
        await unitOfWork.SaveChangesAsync(ct);
        return ToDto(user);
    }

    private async Task<User> FindAsync(int userId, CancellationToken ct) =>
        await users.GetWithPreferencesAsync(userId, ct) ?? throw new NotFoundException("User not found.");

    private static PreferencesDto ToDto(User user) => new(
        user.Profile?.TotalExperienceYears, user.Preference?.PreferredRoles ?? [], user.Preference?.PreferredLocations ?? []);

    private static List<string> Clean(IEnumerable<string> values) =>
        [.. values.Select(v => v.Trim()).Where(v => v.Length is > 0 and <= 100).Distinct(StringComparer.OrdinalIgnoreCase)];
}
