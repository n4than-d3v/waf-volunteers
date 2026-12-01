using Microsoft.EntityFrameworkCore;

namespace Api.Database.Entities.Account;

[Index(nameof(Username), IsUnique = true)]
public class Account : Entity
{
    #region Sign in details

    public string Username { get; private set; }
    public string Password { get; private set; }
    public AccountStatus Status { get; private set; }
    public AccountRoles Roles { get; private set; }
    public HomeCarerPermissions HomeCarerPermissions { get; private set; }
    public DateOnly? StartDate { get; private set; }

    #endregion

    #region Security

    public DateTime? LastLoggedIn { get; private set; }
    public string? UserAgent { get; private set; }

    public int FailedLoginAttempts { get; private set; }
    public DateTime? LockoutEnd { get; private set; }
    public DateTime? LastFailedLogin { get; private set; }

    #endregion

    #region Encrypted properties

    public string FirstName { get; private set; }
    public string LastName { get; private set; }
    public string Email { get; private set; }
    public string DateOfBirth { get; private set; }

    public int? BeaconId { get; private set; }
    public string BeaconInfo { get; private set; }

    public string[] Cars { get; private set; }

    public string PushSubscription { get; private set; }

    #endregion

    public string Salt { get; private set; }

    #region Constructors

    public Account() { }

    public Account(string username, string password, AccountStatus status, AccountRoles roles, HomeCarerPermissions homeCarerPermissions, DateTime? lastLoggedIn, string? userAgent, string firstName, string lastName, string email, string dateOfBirth, string pushSubscription, string salt)
    {
        Username = username;
        Password = password;
        Status = status;
        Roles = roles;
        HomeCarerPermissions = homeCarerPermissions;
        LastLoggedIn = lastLoggedIn;
        UserAgent = userAgent;
        FirstName = firstName;
        LastName = lastName;
        Email = email;
        DateOfBirth = dateOfBirth;
        BeaconId = null;
        BeaconInfo = string.Empty;
        Cars = [];
        PushSubscription = pushSubscription;
        Salt = salt;
    }

    public Account(string username, string password, AccountStatus status, AccountRoles roles, HomeCarerPermissions homeCarerPermissions, DateTime? lastLoggedIn, string? userAgent, string firstName, string lastName, string email, string dateOfBirth, int? beaconId, string beaconInfo, string[] cars, string pushSubscription, string salt)
    {
        Username = username;
        Password = password;
        Status = status;
        Roles = roles;
        HomeCarerPermissions = homeCarerPermissions;
        LastLoggedIn = lastLoggedIn;
        UserAgent = userAgent;
        FirstName = firstName;
        LastName = lastName;
        Email = email;
        DateOfBirth = dateOfBirth;
        BeaconId = beaconId;
        BeaconInfo = beaconInfo;
        Cars = cars;
        PushSubscription = pushSubscription;
        Salt = salt;
    }

    #endregion

    #region Behaviours

    #region Security

    private const int MaxFailedAttempts = 5;
    private const int LockMinutes = 15;

    public void LoginFailed(bool recordAttempt)
    {
        LastFailedLogin = DateTime.UtcNow;

        if (!recordAttempt) return;

        FailedLoginAttempts++;

        if (FailedLoginAttempts < MaxFailedAttempts) return;

        LockoutEnd = DateTime.UtcNow.AddMinutes(LockMinutes);
    }

    public void Login(string userAgent)
    {
        LastLoggedIn = DateTime.UtcNow;
        UserAgent = userAgent;

        FailedLoginAttempts = 0;
        LockoutEnd = null;
        LastFailedLogin = null;
    }

    public void ResetPassword(string password)
    {
        Password = password;
    }

    #endregion

    public void UpdateBeaconId(int beaconId)
    {
        BeaconId = beaconId;
    }

    public void SetDateOfBirth(string dateOfBirth)
    {
        DateOfBirth = dateOfBirth;
    }

    public void SetStartDate(DateOnly startDate)
    {
        StartDate = startDate;
    }

    public void UpdatePersonalDetails(string firstName, string lastName, string email, string beaconInfo, string[] cars)
    {
        FirstName = firstName;
        LastName = lastName;
        Email = email;
        BeaconInfo = beaconInfo;
        Cars = cars;
    }

    public void UpdatePersonalDetails(string firstName, string lastName, string email, string[] cars)
    {
        FirstName = firstName;
        LastName = lastName;
        Email = email;
        Cars = cars;
    }

    public void Subscribe(string pushSubscription)
    {
        PushSubscription = pushSubscription;
    }

    public void UpdateRoles(AccountRoles roles)
    {
        Roles = roles;
    }

    public void UpdateStatus(AccountStatus status)
    {
        Status = status;
    }

    public void UpdateHomeCarerPermissions(HomeCarerPermissions homeCarerPermissions)
    {
        HomeCarerPermissions = homeCarerPermissions;
    }

    #endregion
}

public enum AccountStatus
{
    Active = 0,
    Inactive = 1,
    OnHold = 2
}

[Flags]
public enum AccountRoles
{
    None = 0,

    BEACON_ANIMAL_HUSBANDRY = 1,
    BEACON_RECEPTIONIST = 2,
    BEACON_TEAM_LEADER = 4,
    BEACON_VET = 8,
    BEACON_VET_NURSE = 16,
    BEACON_AUXILIARY = 32,
    BEACON_WORK_EXPERIENCE = 64,
    BEACON_ORPHAN_FEEDER = 128,
    BEACON_RESCUER = 256,
    BEACON_CENTRE_MAINTENANCE = 512,
    BEACON_OFFICE_ADMIN = 1024,
    BEACON_HOUSE_KEEPER = 16384,

    APP_ADMIN = 2048,
    APP_CLOCKING = 4096,
    APP_BOARDS = 8192,
    APP_RECEPTION = 65536,

    CLOCKING_REGULAR = 32768
}

[Flags]
public enum HomeCarerPermissions
{
    None = 0,

    Foxes = 1,
    Badgers = 2,
    Pigeons = 4,
    Doves = 8,
    GardenBirds = 16,
    Rodents = 32,
    Hedgehogs = 64,
    Rabbits = 128,
    Swifts = 256
}
