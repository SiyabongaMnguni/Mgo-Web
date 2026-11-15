using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace Mgobhozi_Web_System.HelperClasses
{
    /// <summary>
    /// A plan change creates the new policy as "Scheduled" and keeps the old one "Active"
    /// until the day before the new one starts, so there is never a gap in cover.
    /// There is no background job, so this runs when a member signs in and when the
    /// Policy and Submit Claim pages load: it ends the replaced policy and activates
    /// the scheduled one once its start date has arrived.
    /// </summary>
    public static class PolicyLifecycle
    {
        public static void Refresh(int memberId)
        {
            try
            {
                string connStr = ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;

                using (var conn = new SqlConnection(connStr))
                {
                    conn.Open();
                    using (var tx = conn.BeginTransaction())
                    {
                        // 1. End the old policy once its replacement is due to start
                        using (var cmd = new SqlCommand(@"
                            UPDATE POLICY SET Status = 'Inactive'
                            WHERE MemberID = @MemberID
                              AND Status = 'Active'
                              AND ExiryDate < @Today
                              AND EXISTS (SELECT 1 FROM POLICY n
                                          WHERE n.MemberID = @MemberID
                                            AND n.Status = 'Scheduled'
                                            AND n.StartDate <= @Today)", conn, tx))
                        {
                            cmd.Parameters.Add("@MemberID", SqlDbType.Int).Value = memberId;
                            cmd.Parameters.Add("@Today", SqlDbType.Date).Value = DateTime.Today;
                            cmd.ExecuteNonQuery();
                        }

                        // 2. Activate the scheduled policy
                        using (var cmd = new SqlCommand(@"
                            UPDATE POLICY SET Status = 'Active'
                            WHERE MemberID = @MemberID
                              AND Status = 'Scheduled'
                              AND StartDate <= @Today", conn, tx))
                        {
                            cmd.Parameters.Add("@MemberID", SqlDbType.Int).Value = memberId;
                            cmd.Parameters.Add("@Today", SqlDbType.Date).Value = DateTime.Today;
                            cmd.ExecuteNonQuery();
                        }

                        tx.Commit();
                    }
                }
            }
            catch (Exception ex)
            {
                // Never stop a page from loading because of this housekeeping
                System.Diagnostics.Debug.WriteLine("PolicyLifecycle.Refresh failed: " + ex.Message);
            }
        }
    }
}