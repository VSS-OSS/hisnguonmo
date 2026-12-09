/* IVT
 * @Project : hisnguonmo
 * Copyright (C) 2017 INVENTEC
 */
namespace HIS.Desktop.Plugins.ExecuteRoomV2.ADO
{
    /// <summary>
    /// Body of api/HisServiceReq/Start: the service request to start and the secretary
    /// working with the executor (both secretary fields are null when nobody is selected).
    /// Copy of HIS.Desktop.Plugins.ExecuteRoom\ADO\HisServiceReqStartSecretarySDO.cs.
    /// </summary>
    public class HisServiceReqStartSecretarySDO
    {
        public long ID { get; set; }
        public string SECRETARY_LOGINNAME { get; set; }
        public string SECRETARY_USERNAME { get; set; }
    }
}
