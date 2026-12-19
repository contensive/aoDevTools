
using System;
using System.Data;
using Contensive.BaseClasses;

namespace Contensive.Addons.DevTools.Views {
    /// <summary>
    /// Background process addon that runs every 15 minutes (ProcessInterval=15).
    /// Checks if the Dev Tools collection has been installed for more than 4 hours.
    /// If so, it uninstalls the entire collection via the platform API.
    /// </summary>
    public class AutoUninstallProcessClass : AddonBaseClass {
        //
        public override object Execute(CPBaseClass cp) {
            try {
                //
                // -- look up the collection record by GUID to get its dateAdded
                DateTime dateAdded = DateTime.MinValue;
                using (DataTable dt = cp.Db.ExecuteQuery(
                    $"SELECT dateAdded FROM ccaddoncollections WHERE ccguid='{Constants.guidCollection}'")) {
                    if (dt == null || dt.Rows.Count == 0) {
                        return "";
                    }
                    if (dt.Rows[0]["dateAdded"] != DBNull.Value) {
                        dateAdded = Convert.ToDateTime(dt.Rows[0]["dateAdded"]);
                    }
                }
                //
                // -- if dateAdded not set, skip this cycle
                if (dateAdded == DateTime.MinValue) {
                    return "";
                }
                //
                // -- check if expiration time has elapsed
                double hoursElapsed = (DateTime.Now - dateAdded).TotalHours;
                if (hoursElapsed < Constants.ExpirationHours) {
                    return "";
                }
                //
                // -- expired: uninstall the collection via the platform API
                string userError = "";
                cp.Addon.UninstallCollection(Constants.guidCollection, ref userError);
                //
                return "";
            } catch (Exception ex) {
                cp.Site.ErrorReport(ex);
                return "";
            }
        }
    }
}
