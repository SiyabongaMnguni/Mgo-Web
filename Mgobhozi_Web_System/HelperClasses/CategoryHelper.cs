using System;

namespace Mgobhozi_Web_System.HelperClasses
{
    /// <summary>
    /// Policy category rules, matching the desktop AddPolicy form:
    /// price and cover multipliers, category terms and conditions,
    /// and a suggested category for a plan name.
    /// </summary>
    public static class CategoryHelper
    {
        public static readonly string[] Categories =
            { "Individual", "Family", "Group", "Corporate", "Senior" };

        public static bool IsValidCategory(string category)
        {
            return Array.IndexOf(Categories, category ?? "") >= 0;
        }

        public static void GetMultipliers(string category, out decimal priceMultiplier, out decimal coverMultiplier)
        {
            switch (category)
            {
                case "Family": priceMultiplier = 1.35m; coverMultiplier = 1.40m; break;
                case "Group": priceMultiplier = 1.20m; coverMultiplier = 1.30m; break;
                case "Corporate": priceMultiplier = 1.15m; coverMultiplier = 1.25m; break;
                case "Senior": priceMultiplier = 1.50m; coverMultiplier = 0.80m; break;
                case "Individual":
                default: priceMultiplier = 1.00m; coverMultiplier = 1.00m; break;
            }
        }

        public static decimal AdjustPrice(decimal basePrice, string category)
        {
            decimal p, c;
            GetMultipliers(category, out p, out c);
            return Math.Round(basePrice * p, 2);
        }

        public static decimal AdjustCover(decimal baseCover, string category)
        {
            decimal p, c;
            GetMultipliers(category, out p, out c);
            return Math.Round(baseCover * c, 2);
        }

        /// <summary>
        /// Picks the category that best fits a plan name, used when a member
        /// clicks "Select this plan" on a recommendation.
        /// </summary>
        public static string SuggestCategory(string planName)
        {
            string n = (planName ?? "").ToLowerInvariant();

            if (n.Contains("senior")) return "Senior";
            if (n.Contains("corporate")) return "Corporate";
            if (n.Contains("group")) return "Group";
            if (n.Contains("family")) return "Family";
            return "Individual";
        }

        public static string GetTerms(string category)
        {
            const string line = "----------------------------------------";

            switch (category)
            {
                case "Individual":
                    return
                        "INDIVIDUAL COVER\n" + line + "\n\n" +
                        "1. Cover applies to the main member only.\n" +
                        "2. Monthly premium is due on or before the 1st of each month.\n" +
                        "3. A waiting period of 6 months applies before any claim can be submitted.\n" +
                        "4. The policy lapses after 3 consecutive missed premium payments.\n" +
                        "5. Claims must be submitted within 30 days of the member's passing.\n" +
                        "6. A certified death certificate is required for all claims.";

                case "Family":
                    return
                        "FAMILY COVER\n" + line + "\n\n" +
                        "1. Covers the main member and up to 3 registered dependants.\n" +
                        "2. Monthly premium is due on or before the 1st of each month.\n" +
                        "3. A waiting period of 6 months applies before any claim can be submitted.\n" +
                        "4. The policy lapses after 3 consecutive missed premium payments.\n" +
                        "5. Claims must be submitted within 30 days of the deceased's passing.\n" +
                        "6. Proof of relationship is required for all dependant claims.";

                case "Group":
                    return
                        "GROUP COVER\n" + line + "\n\n" +
                        "1. Covers a group of individuals under one policy.\n" +
                        "2. A minimum of 5 members is required to qualify.\n" +
                        "3. A waiting period of 3 months applies for group policies.\n" +
                        "4. The group administrator is responsible for updating the member list.\n" +
                        "5. Claims must be submitted within 30 days of the deceased's passing.\n" +
                        "6. Certified death certificate is required for all claims.";

                case "Corporate":
                    return
                        "CORPORATE COVER\n" + line + "\n\n" +
                        "1. Designed for companies and organisations.\n" +
                        "2. Each employee and up to 4 registered dependants are covered.\n" +
                        "3. Premiums are billed per employee per month.\n" +
                        "4. A minimum of 5 employees is required to qualify.\n" +
                        "5. A waiting period of 3 months applies for corporate policies.\n" +
                        "6. Termination of employment must be reported within 30 days.\n" +
                        "7. A signed corporate agreement is required before cover commences.";

                case "Senior":
                    return
                        "SENIOR COVER\n" + line + "\n\n" +
                        "1. Designed for members aged 60 years and above.\n" +
                        "2. The maximum entry age for this policy is 75 years.\n" +
                        "3. Monthly premium is due on or before the 1st of each month.\n" +
                        "4. A waiting period of 6 months applies before any claim can be submitted.\n" +
                        "5. The policy lapses after 2 consecutive missed premium payments.\n" +
                        "6. Proof of age and certified death certificate are required.";

                default:
                    return "";
            }
        }
    }
} 
