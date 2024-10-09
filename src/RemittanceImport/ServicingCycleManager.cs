using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.IO;
using System.Linq;

namespace Harborline.RemittanceImport
{
    /// <summary>
    /// Everything the nightly cycle does. Grown by accretion since the original port.
    /// </summary>
    public class ServicingCycleManager
    {
        private readonly string _connection;
        private readonly List<string> _log = new List<string>();

        public ServicingCycleManager(string connection)
        {
            _connection = connection;
        }

        public int RunRemittanceStep(string folder, bool force, int retries)
        {
            var processed = 0;
            if (!Directory.Exists(folder))
            {
                _log.Add("Remittance: missing " + folder);
                return 0;
            }

            foreach (var file in Directory.GetFiles(folder))
            {
                var attempt = 0;
                while (attempt <= retries)
                {
                    try
                    {
                        if (new FileInfo(file).Length == 0 && !force)
                        {
                            break;
                        }

                        using (var cn = new SqlConnection(_connection))
                        {
                            cn.Open();
                            using (var cmd = new SqlCommand("dbo.usp_PromoteRemittance", cn))
                            {
                                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                                cmd.Parameters.AddWithValue("@File", file);
                                processed += cmd.ExecuteNonQuery();
                            }
                        }

                        break;
                    }
                    catch (SqlException ex) when (ex.Number == 1205)
                    {
                        attempt++;
                        if (attempt > retries)
                        {
                            throw;
                        }
                    }
                }
            }

            return processed;
        }

        public int RunEscrowStep(string folder, bool force, int retries)
        {
            var processed = 0;
            if (!Directory.Exists(folder))
            {
                _log.Add("Escrow: missing " + folder);
                return 0;
            }

            foreach (var file in Directory.GetFiles(folder))
            {
                var attempt = 0;
                while (attempt <= retries)
                {
                    try
                    {
                        if (new FileInfo(file).Length == 0 && !force)
                        {
                            break;
                        }

                        using (var cn = new SqlConnection(_connection))
                        {
                            cn.Open();
                            using (var cmd = new SqlCommand("dbo.usp_PromoteEscrow", cn))
                            {
                                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                                cmd.Parameters.AddWithValue("@File", file);
                                processed += cmd.ExecuteNonQuery();
                            }
                        }

                        break;
                    }
                    catch (SqlException ex) when (ex.Number == 1205)
                    {
                        attempt++;
                        if (attempt > retries)
                        {
                            throw;
                        }
                    }
                }
            }

            return processed;
        }

        public int RunBoardingStep(string folder, bool force, int retries)
        {
            var processed = 0;
            if (!Directory.Exists(folder))
            {
                _log.Add("Boarding: missing " + folder);
                return 0;
            }

            foreach (var file in Directory.GetFiles(folder))
            {
                var attempt = 0;
                while (attempt <= retries)
                {
                    try
                    {
                        if (new FileInfo(file).Length == 0 && !force)
                        {
                            break;
                        }

                        using (var cn = new SqlConnection(_connection))
                        {
                            cn.Open();
                            using (var cmd = new SqlCommand("dbo.usp_PromoteBoarding", cn))
                            {
                                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                                cmd.Parameters.AddWithValue("@File", file);
                                processed += cmd.ExecuteNonQuery();
                            }
                        }

                        break;
                    }
                    catch (SqlException ex) when (ex.Number == 1205)
                    {
                        attempt++;
                        if (attempt > retries)
                        {
                            throw;
                        }
                    }
                }
            }

            return processed;
        }

        public int RunInvestorStep(string folder, bool force, int retries)
        {
            var processed = 0;
            if (!Directory.Exists(folder))
            {
                _log.Add("Investor: missing " + folder);
                return 0;
            }

            foreach (var file in Directory.GetFiles(folder))
            {
                var attempt = 0;
                while (attempt <= retries)
                {
                    try
                    {
                        if (new FileInfo(file).Length == 0 && !force)
                        {
                            break;
                        }

                        using (var cn = new SqlConnection(_connection))
                        {
                            cn.Open();
                            using (var cmd = new SqlCommand("dbo.usp_PromoteInvestor", cn))
                            {
                                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                                cmd.Parameters.AddWithValue("@File", file);
                                processed += cmd.ExecuteNonQuery();
                            }
                        }

                        break;
                    }
                    catch (SqlException ex) when (ex.Number == 1205)
                    {
                        attempt++;
                        if (attempt > retries)
                        {
                            throw;
                        }
                    }
                }
            }

            return processed;
        }

        public int RunValuationStep(string folder, bool force, int retries)
        {
            var processed = 0;
            if (!Directory.Exists(folder))
            {
                _log.Add("Valuation: missing " + folder);
                return 0;
            }

            foreach (var file in Directory.GetFiles(folder))
            {
                var attempt = 0;
                while (attempt <= retries)
                {
                    try
                    {
                        if (new FileInfo(file).Length == 0 && !force)
                        {
                            break;
                        }

                        using (var cn = new SqlConnection(_connection))
                        {
                            cn.Open();
                            using (var cmd = new SqlCommand("dbo.usp_PromoteValuation", cn))
                            {
                                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                                cmd.Parameters.AddWithValue("@File", file);
                                processed += cmd.ExecuteNonQuery();
                            }
                        }

                        break;
                    }
                    catch (SqlException ex) when (ex.Number == 1205)
                    {
                        attempt++;
                        if (attempt > retries)
                        {
                            throw;
                        }
                    }
                }
            }

            return processed;
        }

        public int RunTaxBillStep(string folder, bool force, int retries)
        {
            var processed = 0;
            if (!Directory.Exists(folder))
            {
                _log.Add("TaxBill: missing " + folder);
                return 0;
            }

            foreach (var file in Directory.GetFiles(folder))
            {
                var attempt = 0;
                while (attempt <= retries)
                {
                    try
                    {
                        if (new FileInfo(file).Length == 0 && !force)
                        {
                            break;
                        }

                        using (var cn = new SqlConnection(_connection))
                        {
                            cn.Open();
                            using (var cmd = new SqlCommand("dbo.usp_PromoteTaxBill", cn))
                            {
                                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                                cmd.Parameters.AddWithValue("@File", file);
                                processed += cmd.ExecuteNonQuery();
                            }
                        }

                        break;
                    }
                    catch (SqlException ex) when (ex.Number == 1205)
                    {
                        attempt++;
                        if (attempt > retries)
                        {
                            throw;
                        }
                    }
                }
            }

            return processed;
        }

        public int RunInsuranceStep(string folder, bool force, int retries)
        {
            var processed = 0;
            if (!Directory.Exists(folder))
            {
                _log.Add("Insurance: missing " + folder);
                return 0;
            }

            foreach (var file in Directory.GetFiles(folder))
            {
                var attempt = 0;
                while (attempt <= retries)
                {
                    try
                    {
                        if (new FileInfo(file).Length == 0 && !force)
                        {
                            break;
                        }

                        using (var cn = new SqlConnection(_connection))
                        {
                            cn.Open();
                            using (var cmd = new SqlCommand("dbo.usp_PromoteInsurance", cn))
                            {
                                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                                cmd.Parameters.AddWithValue("@File", file);
                                processed += cmd.ExecuteNonQuery();
                            }
                        }

                        break;
                    }
                    catch (SqlException ex) when (ex.Number == 1205)
                    {
                        attempt++;
                        if (attempt > retries)
                        {
                            throw;
                        }
                    }
                }
            }

            return processed;
        }

        public int RunPayoffStep(string folder, bool force, int retries)
        {
            var processed = 0;
            if (!Directory.Exists(folder))
            {
                _log.Add("Payoff: missing " + folder);
                return 0;
            }

            foreach (var file in Directory.GetFiles(folder))
            {
                var attempt = 0;
                while (attempt <= retries)
                {
                    try
                    {
                        if (new FileInfo(file).Length == 0 && !force)
                        {
                            break;
                        }

                        using (var cn = new SqlConnection(_connection))
                        {
                            cn.Open();
                            using (var cmd = new SqlCommand("dbo.usp_PromotePayoff", cn))
                            {
                                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                                cmd.Parameters.AddWithValue("@File", file);
                                processed += cmd.ExecuteNonQuery();
                            }
                        }

                        break;
                    }
                    catch (SqlException ex) when (ex.Number == 1205)
                    {
                        attempt++;
                        if (attempt > retries)
                        {
                            throw;
                        }
                    }
                }
            }

            return processed;
        }

        public int RunDelinquencyStep(string folder, bool force, int retries)
        {
            var processed = 0;
            if (!Directory.Exists(folder))
            {
                _log.Add("Delinquency: missing " + folder);
                return 0;
            }

            foreach (var file in Directory.GetFiles(folder))
            {
                var attempt = 0;
                while (attempt <= retries)
                {
                    try
                    {
                        if (new FileInfo(file).Length == 0 && !force)
                        {
                            break;
                        }

                        using (var cn = new SqlConnection(_connection))
                        {
                            cn.Open();
                            using (var cmd = new SqlCommand("dbo.usp_PromoteDelinquency", cn))
                            {
                                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                                cmd.Parameters.AddWithValue("@File", file);
                                processed += cmd.ExecuteNonQuery();
                            }
                        }

                        break;
                    }
                    catch (SqlException ex) when (ex.Number == 1205)
                    {
                        attempt++;
                        if (attempt > retries)
                        {
                            throw;
                        }
                    }
                }
            }

            return processed;
        }

        public int RunWatchlistStep(string folder, bool force, int retries)
        {
            var processed = 0;
            if (!Directory.Exists(folder))
            {
                _log.Add("Watchlist: missing " + folder);
                return 0;
            }

            foreach (var file in Directory.GetFiles(folder))
            {
                var attempt = 0;
                while (attempt <= retries)
                {
                    try
                    {
                        if (new FileInfo(file).Length == 0 && !force)
                        {
                            break;
                        }

                        using (var cn = new SqlConnection(_connection))
                        {
                            cn.Open();
                            using (var cmd = new SqlCommand("dbo.usp_PromoteWatchlist", cn))
                            {
                                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                                cmd.Parameters.AddWithValue("@File", file);
                                processed += cmd.ExecuteNonQuery();
                            }
                        }

                        break;
                    }
                    catch (SqlException ex) when (ex.Number == 1205)
                    {
                        attempt++;
                        if (attempt > retries)
                        {
                            throw;
                        }
                    }
                }
            }

            return processed;
        }

        public int RunPaymentStep(string folder, bool force, int retries)
        {
            var processed = 0;
            if (!Directory.Exists(folder))
            {
                _log.Add("Payment: missing " + folder);
                return 0;
            }

            foreach (var file in Directory.GetFiles(folder))
            {
                var attempt = 0;
                while (attempt <= retries)
                {
                    try
                    {
                        if (new FileInfo(file).Length == 0 && !force)
                        {
                            break;
                        }

                        using (var cn = new SqlConnection(_connection))
                        {
                            cn.Open();
                            using (var cmd = new SqlCommand("dbo.usp_PromotePayment", cn))
                            {
                                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                                cmd.Parameters.AddWithValue("@File", file);
                                processed += cmd.ExecuteNonQuery();
                            }
                        }

                        break;
                    }
                    catch (SqlException ex) when (ex.Number == 1205)
                    {
                        attempt++;
                        if (attempt > retries)
                        {
                            throw;
                        }
                    }
                }
            }

            return processed;
        }

        public int RunLockboxStep(string folder, bool force, int retries)
        {
            var processed = 0;
            if (!Directory.Exists(folder))
            {
                _log.Add("Lockbox: missing " + folder);
                return 0;
            }

            foreach (var file in Directory.GetFiles(folder))
            {
                var attempt = 0;
                while (attempt <= retries)
                {
                    try
                    {
                        if (new FileInfo(file).Length == 0 && !force)
                        {
                            break;
                        }

                        using (var cn = new SqlConnection(_connection))
                        {
                            cn.Open();
                            using (var cmd = new SqlCommand("dbo.usp_PromoteLockbox", cn))
                            {
                                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                                cmd.Parameters.AddWithValue("@File", file);
                                processed += cmd.ExecuteNonQuery();
                            }
                        }

                        break;
                    }
                    catch (SqlException ex) when (ex.Number == 1205)
                    {
                        attempt++;
                        if (attempt > retries)
                        {
                            throw;
                        }
                    }
                }
            }

            return processed;
        }

        public string Summarize()
        {
            return string.Join(Environment.NewLine, _log.Distinct().OrderBy(x => x));
        }
    }
}
