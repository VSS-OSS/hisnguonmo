namespace HIS.Desktop.Plugins.HisService.ADO
{
    /// <summary>
    /// TK-609: item of combobox "Nhóm dv" (HIS_SERVICE.BED_AMOUNT_GROUP)
    /// </summary>
    public class BedAmountGroupADO
    {
        public long ID { get; set; }
        public string NAME { get; set; }

        public BedAmountGroupADO(long id, string name)
        {
            this.ID = id;
            this.NAME = name;
        }
    }
}
