using CutNest.Core;
using Microsoft.Data.SqlClient;
using System.Data;
using System.Runtime.InteropServices;

namespace CutNest.Infrastructure.Sql
{    
    public static class GetQueue
    {
        // Gets a list of full paths to .o2* files that are queued for cutting based on the specified fabric, color, and amount.
        // The method connects to a SQL database, retrieves candidate parts with blank [status], filters and validates them,
        // and returns the valid .o2* file paths for further processing.
        // SQL → OffSetFile → full o2 path list → translator.
        // Step 1: open SQL connection, call stored proc, fill DataTable
        // Step 2: validate required columns, drop rows missing OffSetFile
        // Step 3: build full file paths, validate file exists, return up to amount
        public static IEnumerable<string> ByFabricAndColor(string fabric, // bind from UI 
                                                           string color, // bind from UI 
                                                           int amount)  // while testing user requested amount
        {
            // STEP1: Connect to SQL database and pull candidate queued parts (blank status only).
            amount = Math.Max(1, amount); // ensure at least 1 part is requested
            DataTable dt_all = new DataTable();
            try
            {
                using (var con = new SqlConnection(Properties.SqlSettings.Default.ConnectToLaserDev))
                using (var cmd = new SqlCommand("proc_GetQueueParts", con))
                using (var da = new SqlDataAdapter(cmd))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Fabric", (object?)NullIfEmpty(fabric) ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Color", (object?)NullIfEmpty(color) ?? DBNull.Value); // BLK = black, TGR = Tangerine, BUR = bureny,  ...
                    cmd.Parameters.AddWithValue("@Status", ""); // ONLY blank status is eligible (to be cut).
                    cmd.Parameters.AddWithValue("@Amount", amount); // max number of parts to retrieve. oversubscribe to get more parts if needed. later it will be removed so we can pull all parts and filter in memory those that not fit the cut window
                    con.Open(); // open the connection

                    var clientDB = con.Database;
                    using var dbCmd = new SqlCommand("SELECT DB_NAME();", con);
                    var serverDB = dbCmd.ExecuteScalar()?.ToString() ?? "";
                    if (!string.Equals(clientDB, serverDB, StringComparison.OrdinalIgnoreCase))
                    {
                        Dbg.Log($"[GetQueue] DB mismatch! Client='{clientDB}', Server='{serverDB}'. Aborting.");
                        return Array.Empty<string>();
                    }

                    da.Fill(dt_all); // this pulls the parts from SQL

                    if (dt_all.Rows.Count == 0)
                    {
                        Dbg.Log("[GetQueue] SQL returned 0 rows. Verify there are queued parts with status='' for the selected Fabric/Color and OffSetFile populated.");
                        return Array.Empty<string>();
                    }
                }
            }
            catch (PlatformNotSupportedException ex)
            {
                Dbg.Log($"[GetQueue] SqlClient PlatformNotSupported in host. Likely missing/blocked native deps (Microsoft.Data.SqlClient.SNI.dll) next to plugin output. {ex.GetType().Name}: {ex.Message}");
                return Array.Empty<string>();
            }
            catch (DllNotFoundException ex)
            {
                Dbg.Log($"[GetQueue] SqlClient native DLL not found. Ensure Microsoft.Data.SqlClient.SNI.dll is in the same folder as CutNest.AutoCADHost.dll. {ex.GetType().Name}: {ex.Message}");
                return Array.Empty<string>();
            }
            catch (Exception ex)
            {
                Dbg.Log(ex, "[GetQueue] Exception occurred while retrieving parts from SQL.");
                return Array.Empty<string>();
            }

            //STEP2: Ensure data tables are what we spect, we have parts to process, and filter out any parts that are not queued for cutting (status != "") but trace them to log them
            if (!dt_all.Columns.Contains("part_family")   ||
                !dt_all.Columns.Contains("serial")   ||
                !dt_all.Columns.Contains("part_num") ||
                !dt_all.Columns.Contains("color")    ||
                !dt_all.Columns.Contains("fabric")   ||
                !dt_all.Columns.Contains("status")   ||
                !dt_all.Columns.Contains("OffSetFile")) // proc returns .o2* offset file name
            {
                Dbg.Log("[GetQueue] SQL result is missing required columns. Aborting to avoid cutting non-queued parts.");
                return Array.Empty<string>();
            }

            int removedMissingOffsetName = 0;
            for (int i = dt_all.Rows.Count - 1; i >= 0; i--)
            {
                if (string.IsNullOrWhiteSpace(dt_all.Rows[i]["OffSetFile"].ToString()))
                {
                    removedMissingOffsetName++;
                    dt_all.Rows.RemoveAt(i); // drop rows missing OffSetFile to keep only blank status
                }
            }

            // STEP3: build full .o2* file paths from OffSetFile and protect downstream automation.
            const string offPartRoot = RootPaths.OFF_PART_ROOT;
            if (!Directory.Exists(offPartRoot))
            {
                Dbg.Log($"[GetQueue] OFF_PART root not found: '{offPartRoot}'. Aborting to protect downstream automation.");
                return Array.Empty<string>(); // return empty if root is invalid
            }
            Dbg.Log($"[GetQueue] Removed {removedMissingOffsetName} rows with blank OffSetFile.");

            int queuedTotal = 0;
            int skippedNonBlankStatus = 0;
            int skippedMissingFile = 0;
            var paths = new List<string>(capacity: Math.Min(dt_all.Rows.Count, amount)); // pre-size the result list to avoid unnecessary resizing, we will return at most 'amount' parts
            
            foreach (DataRow row in dt_all.Rows)
            {
                var partStatus = row["status"]?.ToString()?.Trim() ?? ""; // blank = queued/to be cut
                if (partStatus.Length != 0) { skippedNonBlankStatus++; continue; }

                queuedTotal++;

                var fileName = Path.GetFileName(row["OffSetFile"]?.ToString()?.Trim() ?? ""); // guard against path injection
                var fullPath = Path.Combine(offPartRoot, fileName);

                if (!File.Exists(fullPath)) 
                { 
                    skippedMissingFile++; 
                    Dbg.Log($"[GetQueue] Missing file '{fileName}' at '{fullPath}'. " +
                            $"Skipping part to protect downstream automation.");
                    continue;
                }

                paths.Add(fullPath);
                if (paths.Count >= amount) break; // stop if we have enough parts for the request
            }
            
            var missingTotal = removedMissingOffsetName + skippedMissingFile;
            Dbg.Log($"[GetQueue] Found {queuedTotal} queued (blank status)." +
                    $"Returned {paths.Count}. Missing/invalid files: {missingTotal}." +
                    $"Skipped non-blank status: {skippedNonBlankStatus}.");

            return paths;
        }

        static string? NullIfEmpty(string s) => 
            string.IsNullOrWhiteSpace(s) ? null : s.Trim();
    }
}