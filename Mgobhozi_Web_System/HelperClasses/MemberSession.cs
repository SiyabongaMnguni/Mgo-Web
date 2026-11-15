using System.Web;

public static class MemberSession
{
    private const string MemberIdKey = "MemberID";
    private const string FirstNameKey = "MemberFirstName";
    private const string LastNameKey = "MemberLastName";
    private const string EmailKey = "MemberEmail";
    private const string UsernameKey = "MemberUsername";

    public static int MemberID
    {
        get => HttpContext.Current.Session[MemberIdKey] is int id ? id : 0;
        set => HttpContext.Current.Session[MemberIdKey] = value;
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

    public static string Email
    {
        get => HttpContext.Current.Session[EmailKey] as string ?? string.Empty;
        set => HttpContext.Current.Session[EmailKey] = value;
    }

    public static string Username
    {
        get => HttpContext.Current.Session[UsernameKey] as string ?? string.Empty;
        set => HttpContext.Current.Session[UsernameKey] = value;
    }

    public static bool IsLoggedIn => MemberID > 0;

    public static void SignIn(int memberId, string firstName, string lastName, string email, string username)
    {
        MemberID = memberId;
        FirstName = firstName;
        LastName = lastName;
        Email = email;
        Username = username;
    }

    public static void SignOut()
    {
        HttpContext.Current.Session.Clear();
        HttpContext.Current.Session.Abandon();
    }
}
