using Mgobhozi_Web_System.HelperClasses;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Mgobhozi_Web_System.Account
{
    public partial class Register : Page
    {
        private readonly string connectionString =
            ConfigurationManager.ConnectionStrings[
                "DefaultConnection"].ConnectionString;

        // Keep existing location options.
        // Extend these from a complete location source
        // before deploying to all South African members.
        private static readonly
            Dictionary<string, Dictionary<string, string[]>>
            Locations =
            new Dictionary<string,
                Dictionary<string, string[]>>
            {
                ["Eastern Cape"] =
                new Dictionary<string, string[]>
                {
                    ["Gqeberha"] = new[]
                    {
                        "Walmer", "Summerstrand", "Newton Park"
                    },
                    ["East London"] = new[]
                    {
                        "Vincent", "Nahoon", "Beacon Bay"
                    }
                },

                ["Free State"] =
                new Dictionary<string, string[]>
                {
                    ["Bloemfontein"] = new[]
                    {
                        "Westdene", "Brandwag",
                        "Langenhoven Park"
                    },
                    ["Welkom"] = new[]
                    {
                        "Doorn", "Dagbreek", "Riebeeckstad"
                    }
                },

                ["Gauteng"] =
                new Dictionary<string, string[]>
                {
                    ["Johannesburg"] = new[]
                    {
                        "Sandton", "Rosebank", "Soweto"
                    },
                    ["Pretoria"] = new[]
                    {
                        "Hatfield", "Centurion", "Brooklyn"
                    }
                },

                ["KwaZulu-Natal"] =
                new Dictionary<string, string[]>
                {
                    ["Durban"] = new[]
                    {
                        "Umhlanga", "Morningside", "Berea"
                    },
                    ["Pietermaritzburg"] = new[]
                    {
                        "Scottsville", "Hilton", "Wembley"
                    }
                },

                ["Limpopo"] =
                new Dictionary<string, string[]>
                {
                    ["Polokwane"] = new[]
                    {
                        "Bendor", "Fauna Park", "Flora Park"
                    },
                    ["Thohoyandou"] = new[]
                    {
                        "Block A", "Block B", "Block C"
                    }
                },

                ["Mpumalanga"] =
                new Dictionary<string, string[]>
                {
                    ["Mbombela"] = new[]
                    {
                        "Riverside", "West Acres", "Sonheuwel"
                    },
                    ["eMalahleni"] = new[]
                    {
                        "Reyno Ridge", "Hoeveld", "Model Park"
                    }
                },

                ["North West"] =
                new Dictionary<string, string[]>
                {
                    ["Rustenburg"] = new[]
                    {
                        "Cashan", "Waterfall East",
                        "Safari Gardens"
                    },
                    ["Mahikeng"] = new[]
                    {
                        "Golf View", "Riviera Park",
                        "Mmabatho"
                    }
                },

                ["Northern Cape"] =
                new Dictionary<string, string[]>
                {
                    ["Kimberley"] = new[]
                    {
                        "Hadison Park", "Kimdustria",
                        "Monument Heights"
                    },
                    ["Upington"] = new[]
                    {
                        "Rosedale", "Dallas", "Progress"
                    }
                },

                ["Western Cape"] =
                new Dictionary<string, string[]>
                {
                    ["Cape Town"] = new[]
                    {
                        "Sea Point", "Claremont",
                        "Bellville"
                    },
                    ["Stellenbosch"] = new[]
                    {
                        "Die Boord", "Dalsig",
                        "Paradyskloof"
                    }
                }
            };

        // =====================================================
        // INITIAL PAGE LOAD
        // =====================================================

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                ErrorPanel.Visible = false;
                ActivateHint.Visible = false;

                Reset(
                    CityDropDown,
                    "Select a province first");

                Reset(
                    SuburbDropDown,
                    "Select a city first");
            }
        }

        // =====================================================
        // PROVINCE / CITY / SUBURB
        // =====================================================

        protected void ProvinceDropDown_SelectedIndexChanged(
            object sender, EventArgs e)
        {
            ErrorPanel.Visible = false;

            Reset(
                SuburbDropDown,
                "Select a city first");

            string province =
                ProvinceDropDown.SelectedValue;

            Dictionary<string, string[]> cities;

            if (Locations.TryGetValue(
                province, out cities))
            {
                Fill(
                    CityDropDown,
                    "Select city",
                    cities.Keys);
            }
            else
            {
                Reset(
                    CityDropDown,
                    "Select a province first");
            }
        }

        protected void CityDropDown_SelectedIndexChanged(
            object sender, EventArgs e)
        {
            ErrorPanel.Visible = false;

            string province =
                ProvinceDropDown.SelectedValue;

            string city =
                CityDropDown.SelectedValue;

            Dictionary<string, string[]> cities;
            string[] suburbs;

            if (Locations.TryGetValue(
                province, out cities) &&
                cities.TryGetValue(
                    city, out suburbs))
            {
                Fill(
                    SuburbDropDown,
                    "Select suburb",
                    suburbs);
            }
            else
            {
                Reset(
                    SuburbDropDown,
                    "Select a city first");
            }
        }

        private static void Fill(
            DropDownList list,
            string prompt,
            IEnumerable<string> values)
        {
            list.Items.Clear();

            list.Items.Add(
                new ListItem(prompt, ""));

            foreach (string value in values)
            {
                list.Items.Add(
                    new ListItem(value, value));
            }

            list.Enabled = true;
        }

        private static void Reset(
            DropDownList list,
            string prompt)
        {
            list.Items.Clear();

            list.Items.Add(
                new ListItem(prompt, ""));

            list.Enabled = false;
        }

        // =====================================================
        // VALIDATE SELECTED LOCATION
        // =====================================================

        private bool ValidateLocation(out string error)
        {
            error = "";

            string province =
                ProvinceDropDown.SelectedValue;

            string city =
                CityDropDown.SelectedValue;

            string suburb =
                SuburbDropDown.SelectedValue;

            Dictionary<string, string[]> cities;
            string[] suburbs;

            if (string.IsNullOrWhiteSpace(province) ||
                !Locations.TryGetValue(
                    province, out cities))
            {
                error = "Please select a valid province.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(city) ||
                !cities.TryGetValue(city, out suburbs))
            {
                error = "Please select a valid city.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(suburb) ||
                !suburbs.Contains(suburb))
            {
                error = "Please select a valid suburb.";
                return false;
            }

            return true;
        }

        // =====================================================
        // VALIDATE ALL REGISTRATION DETAILS
        // =====================================================

        private bool ValidateRegistration(
            out RegistrationData data)
        {
            data = new RegistrationData();

            var errors = new StringBuilder();
            string error;

            data.FirstName = FirstName.Text.Trim();
            data.LastName = LastName.Text.Trim();
            data.Username = Username.Text.Trim();
            data.IDNumber = IDNumber.Text.Trim();
            data.Phone = PhoneNumber.Text.Trim();
            data.AltPhone =
                AlternativePhoneNumber.Text.Trim();
            data.Gender = Gender.SelectedValue;
            data.MaritalStatus =
                MaritalStatus.SelectedValue;
            data.Occupation =
                Occupation.SelectedValue;
            data.Province =
                ProvinceDropDown.SelectedValue;
            data.City =
                CityDropDown.SelectedValue;
            data.Suburb =
                SuburbDropDown.SelectedValue;
            data.StreetName = StreetName.Text.Trim();
            data.PostalCode = PostalCode.Text.Trim();

            if (!ValidationHelper.ValidateName(
                data.FirstName, "First name", out error))
                errors.AppendLine(error);

            if (!ValidationHelper.ValidateName(
                data.LastName, "Last name", out error))
                errors.AppendLine(error);

            // Username format.
            if (string.IsNullOrWhiteSpace(data.Username) ||
                !Regex.IsMatch(
                    data.Username,
                    @"^[A-Za-z0-9_]{3,20}$"))
            {
                errors.AppendLine(
                    "Username must be 3–20 characters " +
                    "and contain only letters, numbers " +
                    "and underscores.");
            }

            // Existing password policy.
            if (!ValidationHelper.ValidatePassword(
                Password.Text,
                ConfirmPassword.Text,
                data.Username,
                out error))
            {
                errors.AppendLine(error);
            }

            // Email validation and normalization.
            string normalizedEmail;

            if (!ValidationHelper.ValidateEmail(
                Email.Text,
                out normalizedEmail,
                out error))
            {
                errors.AppendLine(error);
            }
            else
            {
                data.Email = normalizedEmail;
            }

            // ID validation using existing applicant rules.
            DateTime idDob;

            bool validId =
                ValidationHelper.ValidateSAID(
                    data.IDNumber,
                    data.Gender,
                    out idDob,
                    out error);

            if (!validId)
            {
                errors.AppendLine(error);
            }

            // Compare the date selected by the user
            // with the date encoded in the ID.
            DateTime enteredDob;

            bool validEnteredDob =
                DateTime.TryParseExact(
                    DateOfBirth.Text,
                    "yyyy-MM-dd",
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None,
                    out enteredDob);

            if (!validEnteredDob)
            {
                errors.AppendLine(
                    "Please enter a valid date of birth.");
            }
            else
            {
                // FIX: this value was never copied into data before,
                // so every member was saved with DateOfBirth 0001-01-01.
                data.DateOfBirth = enteredDob.Date;

                if (validId &&
                    enteredDob.Date != idDob.Date)
                {
                    errors.AppendLine(
                        "Date of birth does not match " +
                        "the South African ID number.");
                }
            }

            // Require an explicit gender choice.
            // Existing SA ID helper checks Female/Male
            // against the ID-encoded marker.
            if (string.IsNullOrWhiteSpace(data.Gender))
            {
                errors.AppendLine(
                    "Please select a gender.");
            }

            if (string.IsNullOrWhiteSpace(
                data.MaritalStatus))
            {
                errors.AppendLine(
                    "Please select a marital status.");
            }

            if (string.IsNullOrWhiteSpace(
                data.Occupation))
            {
                errors.AppendLine(
                    "Please select an employment status.");
            }

            // Telephone validation.
            if (!ValidationHelper.ValidateSAPhone(
                data.Phone, true, out error))
            {
                errors.AppendLine(error);
            }

            if (!ValidationHelper.ValidateSAPhone(
                data.AltPhone, false, out error))
            {
                errors.AppendLine(
                    "Alternative phone: " + error);
            }

            if (!string.IsNullOrWhiteSpace(data.AltPhone) &&
                data.Phone == data.AltPhone)
            {
                errors.AppendLine(
                    "Alternative phone must be different " +
                    "from the primary phone number.");
            }

            // Location validation.
            if (!ValidateLocation(out error))
            {
                errors.AppendLine(error);
            }

            // Street validation.
            if (!ValidationHelper.ValidateStreetName(
                data.StreetName, out error))
            {
                errors.AppendLine(error);
            }

            if (!ValidationHelper.ValidatePositiveInteger(
                StreetNumber.Text,
                "Street number", out error))
            {
                errors.AppendLine(error);
            }
            else
            {
                data.StreetNumber =
                    int.Parse(StreetNumber.Text.Trim());
            }

            if (!ValidationHelper.ValidatePositiveInteger(
                HouseNumber.Text,
                "House number", out error))
            {
                errors.AppendLine(error);
            }
            else
            {
                data.HouseNumber =
                    int.Parse(HouseNumber.Text.Trim());
            }

            if (!ValidationHelper.ValidatePostalCode(
                data.PostalCode, out error))
            {
                errors.AppendLine(error);
            }

            // Income rule already present in your helper:
            // current minimum is R500.
            if (!ValidationHelper.ValidateAmount(
                AmountEarned.Text,
                "Amount earned",
                out error))
            {
                errors.AppendLine(error);
            }

            decimal income;

            if (!decimal.TryParse(
                AmountEarned.Text.Trim(),
                NumberStyles.AllowDecimalPoint,
                CultureInfo.InvariantCulture,
                out income) ||
                income < 500m ||
                decimal.Round(income, 2) != income ||
                income >= 10000000000000000m)
            {
                errors.AppendLine(
                    "Enter valid income of at least R500 " +
                    "with no more than two decimal places.");
            }
            else
            {
                data.Income = income;
            }

            // Existing credit rule: minimum 600.
            if (!ValidationHelper.ValidateCredit(
                CreditScore.Text,
                "Credit score",
                out error))
            {
                errors.AppendLine(error);
            }

            int credit;

            if (!int.TryParse(
                CreditScore.Text.Trim(), out credit) ||
                credit < 600)
            {
                errors.AppendLine(
                    "Enter a valid credit score of at least 600.");
            }
            else
            {
                data.CreditScore = credit;
            }

            if (errors.Length > 0)
            {
                ShowError(errors.ToString());
                return false;
            }

            return true;
        }

        // =====================================================
        // CHECK DUPLICATE MEMBER INFORMATION
        // =====================================================

        private string CheckExistingMember(
            SqlConnection conn,
            SqlTransaction transaction,
            RegistrationData data)
        {
            const string sql = @"
                SELECT TOP (1)
                    CASE
                        WHEN Username = @Username
                            THEN 'Username'
                        WHEN IDNumber = @IDNumber
                            THEN 'ID number'
                        WHEN EmailAddress = @Email
                            THEN 'Email address'
                        ELSE 'Registration'
                    END
                FROM MEMBER WITH (UPDLOCK, HOLDLOCK)
                WHERE Username = @Username
                   OR IDNumber = @IDNumber
                   OR EmailAddress = @Email;";

            using (var cmd = new SqlCommand(
                sql, conn, transaction))
            {
                cmd.Parameters.Add(
                    "@Username", SqlDbType.VarChar, 50)
                    .Value = data.Username;

                cmd.Parameters.Add(
                    "@IDNumber", SqlDbType.VarChar, 13)
                    .Value = data.IDNumber;

                cmd.Parameters.Add(
                    "@Email", SqlDbType.VarChar, 254)
                    .Value = data.Email;

                object result = cmd.ExecuteScalar();

                return result == null ||
                       result == DBNull.Value
                    ? null
                    : result.ToString();
            }
        }

        // =====================================================
        // REGISTER MEMBER
        // =====================================================

        protected void CreateUser_Click(
            object sender, EventArgs e)
        {
            ErrorPanel.Visible = false;
            ActivateHint.Visible = false;

            RegistrationData data;

            if (!ValidateRegistration(out data))
                return;

            bool registrationSaved = false;

            try
            {
                // Password is stored with the existing PasswordHelper
                // so it stays compatible with the login page.
                string storedPassword =
                    PasswordHelper.Encrypt(Password.Text);

                const string sql = @"
                    INSERT INTO MEMBER
                    (
                        FirstName,
                        LastName,
                        PhoneNumber,
                        EmailAddress,
                        DateJoined,
                        Income,
                        CreditScore,
                        Province,
                        Surburb,
                        StreetNumber,
                        HouseNumber,
                        IDNumber,
                        LifeStatus,
                        DateOfBirth,
                        DeathCertificateNumber,
                        StreetName,
                        Gender,
                        MaritalStatus,
                        Occupation,
                        City,
                        PostalCode,
                        MembershipStatus,
                        AlternativePhoneNumber,
                        DateUpdated,
                        Username,
                        Password
                    )
                    VALUES
                    (
                        @FirstName,
                        @LastName,
                        @PhoneNumber,
                        @EmailAddress,
                        @DateJoined,
                        @Income,
                        @CreditScore,
                        @Province,
                        @Surburb,
                        @StreetNumber,
                        @HouseNumber,
                        @IDNumber,
                        @LifeStatus,
                        @DateOfBirth,
                        NULL,
                        @StreetName,
                        @Gender,
                        @MaritalStatus,
                        @Occupation,
                        @City,
                        @PostalCode,
                        @MembershipStatus,
                        @AlternativePhoneNumber,
                        @DateUpdated,
                        @Username,
                        @Password
                    );";

                using (var conn =
                    new SqlConnection(connectionString))
                {
                    conn.Open();

                    using (var tx = conn.BeginTransaction(
                        IsolationLevel.Serializable))
                    {
                        try
                        {
                            string duplicate =
                                CheckExistingMember(
                                    conn, tx, data);

                            if (duplicate != null)
                            {
                                throw new InvalidOperationException(
                                    duplicate +
                                    " is already registered.");
                            }

                            using (var cmd =
                                new SqlCommand(sql, conn, tx))
                            {
                                AddMemberParameters(
                                    cmd, data, storedPassword);

                                if (cmd.ExecuteNonQuery() != 1)
                                {
                                    throw new InvalidOperationException(
                                        "Member registration failed.");
                                }
                            }

                            tx.Commit();
                            registrationSaved = true;
                        }
                        catch
                        {
                            tx.Rollback();
                            throw;
                        }
                    }
                }
            }
            catch (InvalidOperationException ex)
            {
                ShowError(ex.Message);

                // Branch members who already exist are pointed to activation
                ActivateHint.Visible =
                    ex.Message.StartsWith("ID number") ||
                    ex.Message.StartsWith("Email address");

                return;
            }
            catch (SqlException ex)
            {
                System.Diagnostics.Trace.TraceError(
                    "Member registration SQL error: " + ex);

                if (ex.Number == 2601 ||
                    ex.Number == 2627)
                {
                    ShowError(
                        "A member with the supplied username, " +
                        "ID number or email already exists.");
                    ActivateHint.Visible = true;
                }
                else
                {
                    ShowError(
                        "Registration could not be completed. " +
                        "Please try again.");
                }

                return;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError(
                    "Registration error: " + ex);

                ShowError(
                    "An unexpected error occurred. " +
                    "Please try again.");

                return;
            }

            if (!registrationSaved)
                return;

            // Email is sent only after the database
            // registration has completed successfully.
            try
            {
                string memberName =
                    data.FirstName + " " + data.LastName;

                bool sent =
                    HelperClasses.EmailService.SendWelcomeEmail(
                        data.Email,
                        memberName,
                        "PENDING",
                        "N/A",
                        DateTime.Today.ToString(
                            "dd MMM yyyy"));

                if (!sent)
                {
                    System.Diagnostics.Trace.TraceWarning(
                        "Welcome email failed: " +
                        HelperClasses.EmailService.LastError);
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError(
                    "Welcome email error: " + ex);
            }

            Response.Redirect(
                "~/Account/Login.aspx",
                false);

            Context.ApplicationInstance.CompleteRequest();
        }

        // =====================================================
        // DATABASE PARAMETERS
        // =====================================================

        private void AddMemberParameters(
            SqlCommand cmd,
            RegistrationData d,
            string storedPassword)
        {
            cmd.Parameters.Add("@FirstName",
                SqlDbType.VarChar, 50).Value = d.FirstName;

            cmd.Parameters.Add("@LastName",
                SqlDbType.VarChar, 50).Value = d.LastName;

            cmd.Parameters.Add("@PhoneNumber",
                SqlDbType.VarChar, 50).Value = d.Phone;

            cmd.Parameters.Add("@EmailAddress",
                SqlDbType.VarChar, 254).Value = d.Email;

            cmd.Parameters.Add("@DateJoined",
                SqlDbType.Date).Value = DateTime.Today;

            var income = cmd.Parameters.Add(
                "@Income", SqlDbType.Decimal);
            income.Precision = 18;
            income.Scale = 2;
            income.Value = d.Income;

            cmd.Parameters.Add("@CreditScore",
                SqlDbType.Int).Value = d.CreditScore;

            cmd.Parameters.Add("@Province",
                SqlDbType.VarChar, 50).Value = d.Province;

            // Keep the actual DB column spelling "Surburb".
            cmd.Parameters.Add("@Surburb",
                SqlDbType.VarChar, 50).Value = d.Suburb;

            cmd.Parameters.Add("@StreetNumber",
                SqlDbType.Int).Value = d.StreetNumber;

            cmd.Parameters.Add("@HouseNumber",
                SqlDbType.Int).Value = d.HouseNumber;

            cmd.Parameters.Add("@IDNumber",
                SqlDbType.VarChar, 13).Value = d.IDNumber;

            cmd.Parameters.Add("@LifeStatus",
                SqlDbType.Bit).Value = true;

            cmd.Parameters.Add("@DateOfBirth",
                SqlDbType.Date).Value = d.DateOfBirth;

            cmd.Parameters.Add("@StreetName",
                SqlDbType.VarChar, 100).Value = d.StreetName;

            cmd.Parameters.Add("@Gender",
                SqlDbType.VarChar, 50).Value = d.Gender;

            cmd.Parameters.Add("@MaritalStatus",
                SqlDbType.VarChar, 50).Value = d.MaritalStatus;

            cmd.Parameters.Add("@Occupation",
                SqlDbType.VarChar, 50).Value = d.Occupation;

            cmd.Parameters.Add("@City",
                SqlDbType.VarChar, 50).Value = d.City;

            cmd.Parameters.Add("@PostalCode",
                SqlDbType.VarChar, 50).Value = d.PostalCode;

            cmd.Parameters.Add("@MembershipStatus",
                SqlDbType.VarChar, 50).Value = "Active";

            cmd.Parameters.Add("@AlternativePhoneNumber",
                SqlDbType.VarChar, 50).Value =
                string.IsNullOrWhiteSpace(d.AltPhone)
                    ? (object)DBNull.Value
                    : d.AltPhone;

            cmd.Parameters.Add("@DateUpdated",
                SqlDbType.Date).Value = DateTime.Today;

            cmd.Parameters.Add("@Username",
                SqlDbType.VarChar, 50).Value = d.Username;

            cmd.Parameters.Add("@Password",
                SqlDbType.VarChar, 255).Value =
                storedPassword;
        }

        // =====================================================
        // SAFE ERROR DISPLAY
        // =====================================================

        private void ShowError(string message)
        {
            ErrorMessage.Text =
                HttpUtility.HtmlEncode(message)
                    .Replace("\r\n", "<br/>")
                    .Replace("\n", "<br/>");

            ErrorPanel.Visible = true;
        }

        // =====================================================
        // REGISTRATION DATA
        // =====================================================

        private sealed class RegistrationData
        {
            public string FirstName { get; set; }
            public string LastName { get; set; }
            public string Username { get; set; }
            public string Email { get; set; }
            public string IDNumber { get; set; }
            public DateTime DateOfBirth { get; set; }
            public string Gender { get; set; }
            public string MaritalStatus { get; set; }
            public string Occupation { get; set; }
            public string Phone { get; set; }
            public string AltPhone { get; set; }
            public string Province { get; set; }
            public string City { get; set; }
            public string Suburb { get; set; }
            public string StreetName { get; set; }
            public string PostalCode { get; set; }
            public int StreetNumber { get; set; }
            public int HouseNumber { get; set; }
            public decimal Income { get; set; }
            public int CreditScore { get; set; }
        }
    }
}