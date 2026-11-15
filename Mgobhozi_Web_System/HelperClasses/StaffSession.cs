using System;
using System.Web;

public static class StaffSession
{
    private const string StaffIdKey = "StaffID";
    private const string FirstNameKey = "StaffFirstName";
    private const string LastNameKey = "StaffLastName";
    private const string UsernameKey = "StaffUsername";
    private const string RoleKey = "StaffRole";

    public static int StaffID
    {
        get => HttpContext.Current.Session[StaffIdKey] is int id ? id : 0;
        set => HttpContext.Current.Session[StaffIdKey] = value;
    }

    public static string FirstName
    {
        get => HttpContext.Current.Session[FirstNameKey] as string ?? string.Empty;
        set => HttpContext.Current.Session[FirstNameKey] = value;
    }

    public static string LastName
    {
        get => HttpContext.Current.Session[LastNameKey] as string ?? string.Empty;
        set => HttpContext.Current.Session[LastNameKey] = value;
    }

    public static string Username
    {
        get => HttpContext.Current.Session[UsernameKey] as string ?? string.Empty;
        set => HttpContext.Current.Session[UsernameKey] = value;
    }

    public static string Role
    {
        get => HttpContext.Current.Session[RoleKey] as string ?? string.Empty;
        set => HttpContext.Current.Session[RoleKey] = value;
    }

    public static string FullName => (FirstName + " " + LastName).Trim();

    public static bool IsLoggedIn => StaffID > 0;

    public static bool IsManager =>
        IsLoggedIn && string.Equals(Role, "Manager", StringComparison.OrdinalIgnoreCase);

    public static void SignIn(int staffId, string firstName, string lastName, string username, string role)
    {
        StaffID = staffId;
        FirstName = firstName;
        LastName = lastName;
        Username = username;
        Role = role;
    }

    public static void SignOut()
    {
        HttpContext.Current.Session.Clear();
        HttpContext.Current.Session.Abandon();
    }
}