
using System;
using System.Data;
using Contensive.BaseClasses;

namespace Contensive.Addons.DevTools.Views {
    /// <summary>
    /// Background process addon that runs every 15 minutes (ProcessInterval=15).
    /// Checks if the Dev Tools collection has been installed for more than 4 hours.
    /// If so, it deletes all collection records and uninstalls itself.
    /// </summary>
    public class AutoUninstallProcessClass : AddonBaseClass {
        //
        public override object Execute(CPBaseClass cp) {
            try {
                //
                // -- look up the collection record by GUID to get its id and dateAdded
                int collectionId = 0;
                DateTime dateAdded = DateTime.MinValue;
                using (DataTable dt = cp.Db.ExecuteQuery(
                    $"SELECT id, dateAdded FROM ccaddoncollections WHERE ccguid='{Constants.guidCollection}'")) {
                    if (dt != null && dt.Rows.Count > 0) {
                        collectionId = Convert.ToInt32(dt.Rows[0]["id"]);
                        if (dt.Rows[0]["dateAdded"] != DBNull.Value) {
                            dateAdded = Convert.ToDateTime(dt.Rows[0]["dateAdded"]);
                        }
                    }
                }
                //
                // -- if collection not found, nothing to do (may already be deleted)
                if (collectionId == 0) {
                    return "";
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
                // -- expired: perform deletion in FK-safe order
                //
                // -- 1) delete all addon records belonging to this collection (includes this addon)
                cp.Content.Delete("Addons", $"collectionid={collectionId}");
                //
                // -- 2) delete the collection record itself (last)
                cp.Content.Delete("Add-on Collections", $"id={collectionId}");
                //
                return "";
            } catch (Exception ex) {
                cp.Site.ErrorReport(ex);
                return "";
            }
        }
    }
}
