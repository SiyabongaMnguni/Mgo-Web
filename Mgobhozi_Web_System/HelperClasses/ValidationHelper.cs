using Newtonsoft.Json.Linq;
using System;
using System.Configuration;
using System.Globalization;
using System.Text.RegularExpressions;
using System.Web.UI.WebControls;

namespace Mgobhozi_Web_System.HelperClasses
{
    /// <summary>
    /// Field-level validation per Mgobhozi Developer Security & Validation Reference, Section 1.
    /// Does NOT handle password hashing/encryption — that stays in PasswordHelper.
    /// All methods return true/false and set an out error message on failure.
    /// </summary>
    public static class ValidationHelper
    {
        // =====================================================
        // 1.1 / 1.2 — South African ID Number + Age Rules
        // =====================================================

        /// <summary>
        /// Validates a 13-digit SA ID number: format, real calendar date, Luhn checksum,
        /// gender cross-check against the dropdown, and age-based policy rules.
        /// Outputs the parsed Date of Birth and whether staff must confirm (66–74 age band).
        /// </summary>

        public static bool ValidateSAID(
            string id,
            string selectedGender,
            out DateTime dob,
            out string error)
        {
            dob = DateTime.MinValue;
            error = "";

            if (string.IsNullOrWhiteSpace(id))
            {
                error = "ID number is required.";
                return false;
            }

            id = id.Trim();

            if (!Regex.IsMatch(id, @"^\d{13}$"))
            {
                error = "ID number must contain exactly 13 digits.";
                return false;
            }

            int yy = int.Parse(id.Substring(0, 2));
            int mm = int.Parse(id.Substring(2, 2));
            int dd = int.Parse(id.Substring(4, 2));

            int century =
                yy <= DateTime.Today.Year % 100 ? 2000 : 1900;

            try
            {
                dob = new DateTime(century + yy, mm, dd);
            }
            catch (ArgumentOutOfRangeException)
            {
                error = "ID number contains an invalid date of birth.";
                return false;
            }

            if (dob.Date > DateTime.Today)
            {
                error = "Date of birth cannot be in the future.";
                return false;
            }

            // Validate the checksum using the existing
            // LuhnCheck method in ValidationHelper.
            if (!LuhnCheck(id))
            {
                error = "ID number failed checksum validation.";
                return false;
            }

            int genderSequence = int.Parse(id.Substring(6, 4));

            string idGender =
                genderSequence < 5000 ? "Female" : "Male";

            if (string.IsNullOrWhiteSpace(selectedGender))
            {
                error = "Please select a gender.";
                return false;
            }

            if (selectedGender != "Other" &&
                selectedGender != "Prefer not to say" &&
                !selectedGender.Equals(
                    idGender,
                    StringComparison.OrdinalIgnoreCase))
            {
                error =
                    "Selected gender does not match the " +
                    "marker encoded in the ID number.";

                return false;
            }

            int age = DateTime.Today.Year - dob.Year;

            if (dob.Date > DateTime.Today.AddYears(-age))
                age--;

            // Existing maximum registration age rule.
            if (age >= 75)
            {
                error =
                    "Registration is not permitted for " +
                    "applicants aged 75 and above.";

                return false;
            }

            // No staff confirmation required for ages 66-74.
            return true;
        }

        // Compatibility overload for existing forms that
        // still use the previous five-argument signature.
        public static bool ValidateSAID(
            string id,
            string selectedGender,
            out DateTime dob,
            out bool requiresConfirmation,
            out string error)
        {
            requiresConfirmation = false;

            return ValidateSAID(
                id,
                selectedGender,
                out dob,
                out error);
        }


        private static bool LuhnCheck(string id13)
        {
            int total = 0;
            for (int i = 0; i < 13; i++)
            {
                int d = id13[i] - '0';
                if (i % 2 == 1) { d *= 2; if (d > 9) d -= 9; }
                total += d;
            }
            return total % 10 == 0;
        }

       

        public static bool ValidateName(string name, string fieldLabel, out string error)
        {
            error = "";

            if (string.IsNullOrWhiteSpace(name))
            {
                error = fieldLabel + " is required.";
                return false;
            }

            string trimmed = name.Trim();

            if (trimmed.Length < 2)
            {
                error = fieldLabel + " must be at least 2 characters.";
                return false;
            }

            if (trimmed.Length > 50)
            {
                error = fieldLabel + " cannot exceed 50 characters.";
                return false;
            }

            // Letters (incl. Unicode for Zulu/Xhosa names), spaces, hyphens, apostrophes only
            if (!Regex.IsMatch(trimmed, @"^[\p{L}\s\-']+$"))
            {
                error = fieldLabel + " may only contain letters, spaces, hyphens, and apostrophes.";
                return false;
            }

            // Reject purely numeric (already covered above, but explicit per spec)
            if (Regex.IsMatch(trimmed, @"^\d+$"))
            {
                error = fieldLabel + " cannot be numeric only.";
                return false;
            }

            return true;
        }

        

        public static bool ValidateSAPhone(string raw, bool required, out string error)
        {
            error = "";

            if (string.IsNullOrWhiteSpace(raw))
            {
                if (required)
                {
                    error = "Phone number is required.";
                    return false;
                }
                return true; // optional field, empty is fine
            }

            string d = Regex.Replace(raw, @"[\s\-]", "");

            if (d.Length != 10 || !Regex.IsMatch(d, @"^\d{10}$"))
            {
                error = "Phone number must be exactly 10 digits.";
                return false;
            }

            if (!d.StartsWith("0"))
            {
                error = "Phone number must start with 0.";
                return false;
            }

            if (d.StartsWith("00"))
            {
                error = "Phone number prefix '00x' is not valid.";
                return false;
            }

            if (Regex.IsMatch(d, @"^(\d)\1{9}$"))
            {
                error = "Phone number cannot be all the same digit.";
                return false;
            }

            if (d == "0123456789" || d == "0987654321")
            {
                error = "Phone number appears to be a placeholder value.";
                return false;
            }

            return true;
        }

    

        public static bool ValidateEmail(string email, out string normalizedEmail, out string error)
        {
            error = "";
            normalizedEmail = "";

            if (string.IsNullOrWhiteSpace(email))
            {
                error = "Email is required.";
                return false;
            }

            string trimmed = email.Trim();

            if (trimmed.Length > 254)
            {
                error = "Email address is too long (maximum 254 characters).";
                return false;
            }

            if (Regex.IsMatch(trimmed, @"\s"))
            {
                error = "Email address cannot contain spaces.";
                return false;
            }

            if (!Regex.IsMatch(trimmed, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                error = "Please enter a valid email address.";
                return false;
            }

            normalizedEmail = trimmed.ToLowerInvariant();
            return true;
        }
        public static bool IsAvailableUsername(string username, out string error)
        {
            error = "";
            if (string.IsNullOrWhiteSpace(username))
            {
                error = "Username is required.";
                return false;
            }
            string trimmed = username.Trim();
            if (trimmed.Length < 3 || trimmed.Length > 20)
            {
                error = "Username must be between 3 and 20 characters.";
                return false;
            }
            if (!Regex.IsMatch(trimmed, @"^[a-zA-Z0-9_]+$"))
            {
                error = "Username may only contain letters, numbers, and underscores.";
                return false;
            }
            string connStr = ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;
            string query =
                "SELECT (SELECT COUNT(*) FROM MEMBER WHERE Username = @Username) + " +
                "       (SELECT COUNT(*) FROM STAFF  WHERE Username = @Username)";

            using (var conn = new System.Data.SqlClient.SqlConnection(connStr))
            using (var cmd = new System.Data.SqlClient.SqlCommand(query, conn))
            {
                cmd.Parameters.Add("@Username", System.Data.SqlDbType.VarChar, 50).Value = trimmed;
                conn.Open();

                if ((int)cmd.ExecuteScalar() > 0)
                {
                    error = "That username is already taken.";
                    return false;
                }
                return true;
            }


        }

        public static bool ValidateProvince(string province, out string error)
        {
            error = "";
            if (string.IsNullOrWhiteSpace(province))
            {
                error = "Province is required.";
                return false;
            }
            return true;
        }

        public static bool ValidateCity(string city, out string error)
        {
            error = "";

            if (string.IsNullOrWhiteSpace(city))
            {
                error = "City is required.";
                return false;
            }

            string trimmed = city.Trim();

            if (trimmed.Length < 2 || trimmed.Length > 80)
            {
                error = "City must be between 2 and 80 characters.";
                return false;
            }

            if (!Regex.IsMatch(trimmed, @"^[\p{L}\s]+$"))
            {
                error = "City may only contain letters and spaces.";
                return false;
            }

            return true;
        }

        public static bool ValidateStreetName(string streetName, out string error)
        {
            error = "";

            if (string.IsNullOrWhiteSpace(streetName))
            {
                error = "Street name is required.";
                return false;
            }

            string trimmed = streetName.Trim();

            if (trimmed.Length < 2)
            {
                error = "Street name must be at least 2 characters.";
                return false;
            }

            if (!Regex.IsMatch(trimmed, @"^[\p{L}0-9\s]+$"))
            {
                error = "Street name may only contain letters, numbers, and spaces.";
                return false;
            }

            return true;
        }

        public static bool ValidatePositiveInteger(string value, string fieldLabel, out string error)
        {
            error = "";

            if (string.IsNullOrWhiteSpace(value))
            {
                error = fieldLabel + " is required.";
                return false;
            }

            int parsed;
            if (!int.TryParse(value.Trim(), out parsed))
            {
                error = fieldLabel + " must be a whole number.";
                return false;
            }

            if (parsed < 1)
            {
                error = fieldLabel + " must be a positive number.";
                return false;
            }

            return true;
        }

        public static bool ValidatePostalCode(string postalCode, out string error)
        {
            error = "";

            if (string.IsNullOrWhiteSpace(postalCode))
            {
                error = "Postal code is required.";
                return false;
            }

            if (!Regex.IsMatch(postalCode.Trim(), @"^\d{4}$"))
            {
                error = "Postal code must be exactly 4 digits.";
                return false;
            }

            return true;
        }
       // add at the top


public static bool ValidateAmount(string value, string fieldLabel, out string error)
    {
        error = "";

        if (string.IsNullOrWhiteSpace(value))
        {
            error = fieldLabel + " is required.";
            return false;
        }

        decimal parsed;
        if (!decimal.TryParse(value.Trim(), NumberStyles.AllowDecimalPoint,
                CultureInfo.InvariantCulture, out parsed))
        {
            error = fieldLabel + " must be a valid number.";
            return false;
        }

        if (parsed < 500)
        {
            error = fieldLabel + " must be at least R500.";
            return false;
        }

        return true;
    }
    public static bool ValidateCredit(string credit, string fieldLabel, out string error)
        {
            error = "";

            if (string.IsNullOrWhiteSpace(credit))
            {
                error = fieldLabel + " is required.";
                return false;
            }

            int parsed;
            if (!int.TryParse(credit.Trim(), out parsed))
            {
                error = fieldLabel + " must be a whole number.";
                return false;
            }

            if (parsed < 600)
            {
                error = fieldLabel + " must be greater than 600.";
                return false;
            }

            return true; // ← fixed: valid input now correctly returns true
        }
        public static bool ValidatePassword(string password, string confirmPassword, string username, out string error)
        {
            error = "";

            if (string.IsNullOrEmpty(password))
            {
                error = "Password is required.";
                return false;
            }

            if (password.Length < 8 || password.Length > 18)
            {
                error = "Password must be between 8 and 18 characters.";
                return false;
            }

            if (Regex.IsMatch(password, @"\s"))
            {
                error = "Password cannot contain spaces.";
                return false;
            }

            if (!Regex.IsMatch(password, @"[A-Z]"))
            {
                error = "Password must contain at least one uppercase letter.";
                return false;
            }

            if (!Regex.IsMatch(password, @"[a-z]"))
            {
                error = "Password must contain at least one lowercase letter.";
                return false;
            }

            if (!Regex.IsMatch(password, @"\d"))
            {
                error = "Password must contain at least one number.";
                return false;
            }

            if (!Regex.IsMatch(password, @"[^A-Za-z0-9]"))
            {
                error = "Password must contain at least one special character (for example ! @ # $ %).";
                return false;
            }

            if (!string.IsNullOrWhiteSpace(username) &&
                password.IndexOf(username.Trim(), StringComparison.OrdinalIgnoreCase) >= 0)
            {
                error = "Password cannot contain your username.";
                return false;
            }

            if (confirmPassword != null && password != confirmPassword)
            {
                error = "Passwords do not match.";
                return false;
            }

            return true;
        }
    }
}